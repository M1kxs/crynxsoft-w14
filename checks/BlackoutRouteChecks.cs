using Crynxsoft.Core;
using Crynxsoft.Entities;
using Crynxsoft.Physics;
using Crynxsoft.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

// Test-only prescribed route driver, not production navigation or an AI agent.
internal static class BlackoutRouteChecks
{
    private const float Step = 1f / 60;
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    private static KeyboardState Steer(Player p, float speed, bool jump = false, bool dash = false)
    {
        var keys = new List<Keys>();
        if (p.Velocity.X < speed - 8) keys.Add(Keys.D);
        else if (p.Velocity.X > speed + 20) keys.Add(Keys.A);
        if (jump) keys.Add(Keys.Space);
        if (dash) keys.Add(Keys.LeftShift);
        return new KeyboardState(keys.ToArray());
    }
    public static void Run(bool cautious, Action<KeyboardState, GameSession>? onInput = null)
    {
        var s = new GameSession(); var level = s.Level; var p = s.Player;
        int frames = 0, waitFrames = 0, jumps = 0, dashes = 0, section = -1;
        void Tick(KeyboardState keys)
        {
            s.Update(Step, keys); frames++;
            onInput?.Invoke(keys, s);
            Require(s.State != GameState.Defeat, $"route {(cautious ? "cautious" : "momentum")} defeated {s.DefeatReason}, frame {frames}, player {p.Position}");
            Require(!CollisionSystem.OverlapsSolid(p.Position, p.Width, p.Height, level.Platforms), $"solid penetration {p.Position}");
            Vector2 screen = s.Camera.WorldToScreen(p.Center);
            Require(screen.X >= 16 && screen.X <= 1264 && screen.Y >= 32 && screen.Y <= 688, $"route player invisible {p.Position}");
            int current = level.Definition.Sections.ToList().FindIndex(x => p.Position.X >= x.MinX && p.Position.X < x.MaxX);
            if (current > section) { section = current; Console.WriteLine($"ROUTE {(cautious ? "CAUTIOUS" : "MOMENTUM")}: section {section + 1} at {s.ElapsedSeconds:F3}s"); }
        }
        void Settle(float x)
        {
            for (int i = 0; i < 900; i++)
            {
                Tick(Steer(p, Math.Clamp((x - p.Position.X) * 4, -320, 320)));
                if (s.State == GameState.Victory) return;
                if (MathF.Abs(x - p.Position.X) < 6 && MathF.Abs(p.Velocity.X) <= 40 && p.IsGrounded)
                {
                    while (p.Velocity.X != 0) Tick(new KeyboardState());
                    return;
                }
            }
            throw new InvalidOperationException($"cannot settle X{x}, actual {p.Position}");
        }
        void RunTo(float x)
        {
            for (int i = 0; i < 900; i++)
            {
                Tick(new KeyboardState(Keys.D));
                if (s.State == GameState.Victory || (p.Position.X >= x && p.IsGrounded)) return;
            }
            throw new InvalidOperationException("cannot run to " + x);
        }
        void JumpTo(Rectangle target, bool dash = false, bool precision = false)
        {
            Require(p.IsGrounded, "route jump begins grounded"); jumps++; if (dash) dashes++;
            bool descending = target.Top > p.Position.Y + 64;
            for (int i = 0; i < 180; i++)
            {
                float speed = precision ? Math.Clamp((target.Center.X - 16 - p.Position.X) * 4, -360, 360)
                    : descending ? 360 : 720;
                Tick(Steer(p, speed, i == 0, dash && i == 20));
                if (i > 0 && p.IsGrounded)
                {
                    Require(MathF.Abs(p.Position.Y + 64 - target.Top) < 0.1f && p.Position.X >= target.Left - 0.1f
                        && p.Position.X + 32 <= target.Right + 0.1f, $"wrong route landing {p.Position}, target {target}");
                    return;
                }
            }
            throw new InvalidOperationException("no route landing " + target);
        }
        // A bounded local rehearsal chooses a safe patrol phase for one prescribed maneuver.
        // It uses real Player/PatrolDrone/contact code in isolated copies; the live session is
        // never teleported, reset, paused, or changed. Every accepted key is replayed through it.
        List<KeyboardState>? Rehearse(PatrolDrone live, Rectangle surface, int speed)
        {
            var trial = new Player(p.Position, level.Platforms);
            var drone = new PatrolDrone(live.Position, live.Direction, live.PatrolMinX, live.PatrolMaxX, level.Platforms, level.Width);
            var contacts = new DroneContactSystem(1); var drones = new[] { drone };
            var replay = new List<KeyboardState>(); int warm = speed / 40;
            bool landed = false;
            for (int i = 0; i < 240; i++)
            {
                KeyboardState keys = i < warm ? new KeyboardState(Keys.D)
                    : !landed ? Steer(trial, speed, i == warm) : new KeyboardState(Keys.D);
                trial.Update(Step, keys, level.Platforms, level.Width, level.SpawnPosition);
                drone.Update(Step, level.Platforms); contacts.Update(Step, trial, drones); replay.Add(keys);
                if (contacts.HasContactThisUpdate || trial.Position.Y > surface.Top) return null;
                if (i > warm && trial.IsGrounded) landed = true;
                if (landed && trial.Position.X >= surface.Right - 60)
                    return trial.Position.X + 32 <= surface.Right ? replay : null;
            }
            return null;
        }
        // Introduce the 64px hurdle on the first safe floor.
        Settle(220); JumpTo(level.Definition.Platform("P04"), precision: true);
        Settle(450); Settle(620); // Step off the hurdle onto the same first floor at controlled speed.
        for (int i = 0; i < 60 && !p.IsGrounded; i++) Tick(new KeyboardState());
        foreach (var link in level.Definition.Route)
        {
            Console.WriteLine($"ROUTE: beginning {link.FromId}->{link.ToId} at {p.Position}");
            Rectangle source = level.Definition.Platform(link.FromId), target = level.Definition.Platform(link.ToId);
            int gap = target.Left - source.Right;
            var drone = level.Drones.FirstOrDefault(d => d.PatrolMinX >= source.Left && d.PatrolMaxX + 48 <= source.Right
                && MathF.Abs(d.Position.Y + 40 - source.Top) < 0.1f);
            if (drone is not null)
            {
                Settle(drone.PatrolMinX - 160);
                int speed = link.FromId is "P13" or "P19" or "P24" ? 400 : 480;
                if (link.FromId == "P17") speed = 520;
                List<KeyboardState>? replay = null;
                int waiting = 0;
                while (waiting < 300 && (replay = Rehearse(drone, source, speed)) is null)
                { Tick(new KeyboardState()); waiting++; waitFrames++; }
                Require(replay is not null, $"No prescribed patrol window on {link.FromId}, player {p.Position}, drone {drone.Position}");
                foreach (var keys in replay!) Tick(keys);
                jumps++;
                Console.WriteLine($"ROUTE: cleared patrol on {link.FromId}, waited {waiting / 60f:F3}s, launch {p.Position.X:F2} speed {p.Velocity.X:F2}");
            }
            else if (gap > 0)
            {
                int speed = target.Top > source.Top ? 360 : cautious && gap < 250 && target.Top == source.Top ? 480 : 720;
                float approach = speed * speed / (2 * 2400f);
                Settle(source.Right - 60 - approach);
                int warm = speed / 40;
                for (int i = 0; i < warm; i++) Tick(new KeyboardState(Keys.D));
            }
            if (gap <= 0) { RunTo(target.Left + 80); Settle(target.Left + 120); }
            else
            {
                JumpTo(target, link.Dash);
                while (p.Velocity.X != 0) Tick(new KeyboardState());
                Require(p.IsGrounded && p.Position.X + 32 <= target.Right, "safe route braking support");
            }
            if (cautious) for (int i = 0; i < 18; i++) Tick(new KeyboardState());
        }
        RunTo(20760);
        Require(s.State == GameState.Victory && s.Relay.IsActivated && s.AttemptNumber == 1, "uninterrupted actual-session victory");
        double finish = s.ElapsedSeconds; Vector2 final = p.Position;
        for (int i = 0; i < 120; i++) Tick(new KeyboardState(Keys.D, Keys.Space, Keys.LeftShift));
        Require(s.ElapsedSeconds == finish && p.Position == final, "victory freezes actual simulation");
        Console.WriteLine($"ROUTE RESULT {(cautious ? "CAUTIOUS" : "MOMENTUM")}: simulated {finish:F3}s, {jumps} jumps, {dashes} dashes, {waitFrames / 60f:F3}s patrol waiting. NOT a human duration measurement.");
    }
}
