using Crynxsoft.Core;
using Crynxsoft.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

internal static class SessionRouteChecks
{
    private const float Step = 1f / 60f;
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    private static void Near(float actual, float expected, string message) => Require(MathF.Abs(actual - expected) < 0.1f, message);
    public static void Run()
    {
        var session = new GameSession(DevelopmentLevelFixture.Create());
        var level = session.Level;
        var player = session.Player;
        var camera = session.Camera;
        float minimumCameraY = camera.Position.Y;
        int updates = 0;
        void Tick(KeyboardState keyboard)
        {
            session.Update(Step, keyboard);
            Require(session.State != GameState.Defeat, $"Live route defeated: {session.DefeatReason}, update {updates}, player {player.Position}, drone A {level.Drones[0].Position}, B {level.Drones[1].Position}, C {level.Drones[2].Position}");
            Require(player.Position.Y <= DevelopmentLevelFixture.Definition.DefeatThresholdY, $"Route fell out of world at update {updates}");

            minimumCameraY = MathF.Min(minimumCameraY, camera.Position.Y);
            updates++;
            Vector2 screen = camera.WorldToScreen(player.Center);
            Require(screen.X >= 16 && screen.X <= 1264 && screen.Y >= 32 && screen.Y <= 688,
                $"Player became invisible during route at {player.Position}");
            foreach (Platform platform in level.Platforms)
            {
                Rectangle b = platform.Bounds;
                bool overlap = player.Position.X + player.Width > b.Left + 0.002f && player.Position.X < b.Right - 0.002f
                    && player.Position.Y + player.Height > b.Top + 0.002f && player.Position.Y < b.Bottom - 0.002f;
                Require(!overlap, $"Route penetrated solid {b} at {player.Position}");
            }
        }
        void MoveTo(float x)
        {
            bool bypassing = false, airborne = false;
            for (int frame = 0; frame < 1800; frame++)
            {
                float desired = Math.Clamp((x - player.Position.X) * 4f, -320f, 320f);
                int direction = MathF.Abs(desired - player.Velocity.X) < 15f ? 0 : Math.Sign(desired - player.Velocity.X);
                bool avoid = player.Velocity.X > 0 && player.IsGrounded && level.Drones.Any(drone =>
                    MathF.Abs(player.Position.Y + player.Height - drone.Position.Y - drone.Height) < 0.1f
                    && drone.Position.X - player.Position.X >= 70 && drone.Position.X - player.Position.X <= 180
                    && x > drone.Position.X + drone.Width);
                if (avoid) bypassing = true;
                Tick(bypassing ? (airborne ? new KeyboardState(Keys.D) : new KeyboardState(Keys.D, Keys.Space))
                    : direction == 0 ? new KeyboardState() : new KeyboardState(direction > 0 ? Keys.D : Keys.A));
                if (bypassing && !player.IsGrounded) airborne = true;
                if (airborne && player.IsGrounded) { bypassing = false; airborne = false; }
                if (session.State == GameState.Victory) return;
                if (MathF.Abs(x - player.Position.X) < 5f && MathF.Abs(player.Velocity.X) <= 40f && player.IsGrounded) return;
            }
            throw new InvalidOperationException($"Could not settle at X{x}; current {player.Position}");
        }
        void RunTo(float x)
        {
            for (int frame = 0; frame < 1200; frame++)
            {
                Tick(new KeyboardState(Keys.D));
                if (player.Position.X >= x && player.IsGrounded) return;
            }
            throw new InvalidOperationException($"Could not reach launch X{x}");
        }
        void JumpTo(Rectangle target, bool keepRunning = false, bool dash = false, bool allowObstacleBypass = false)
        {
            Require(player.IsGrounded, "Each route jump must begin on real support");
            float desiredX = target.Center.X - player.Width * 0.5f;
            for (int frame = 0; frame < 180; frame++)
            {
                float desiredSpeed = Math.Clamp((desiredX - player.Position.X) * 4f, -320f, 320f);
                int direction = keepRunning ? 1 : MathF.Abs(desiredSpeed - player.Velocity.X) < 15f
                    ? 0 : Math.Sign(desiredSpeed - player.Velocity.X);
                var keys = new List<Keys>(); // Test driver only; production updates allocate no such lists.
                if (direction != 0) keys.Add(direction > 0 ? Keys.D : Keys.A);
                if (frame == 0) keys.Add(Keys.Space);
                if (dash && frame == 12) keys.Add(Keys.LeftShift);
                Tick(new KeyboardState(keys.ToArray()));
                if (frame > 0 && player.IsGrounded)
                {
                    // Clearing the thin obstacle to its far-side ground is also a valid bypass.
                    if (allowObstacleBypass && player.Position.X >= target.Right
                        && MathF.Abs(player.Position.Y + player.Height - 1120) < 0.1f)
                    {
                        Console.WriteLine($"WORLD ROUTE: cleared obstacle and landed {player.Position}");
                        return;
                    }
                    Near(player.Position.Y + player.Height, target.Top, "Route landing elevation");
                    Require(player.Position.X < target.Right && player.Position.X + player.Width > target.Left,
                        $"Wrong landing rectangle at {player.Position}; intended {target}");
                    Console.WriteLine($"WORLD ROUTE: landed ({player.Position.X:F2},{player.Position.Y:F2}) on {target}");
                    return;
                }
            }
            throw new InvalidOperationException($"No landing on {target}");
        }

        // One player instance from actual spawn throughout; no teleport/reset between sections.
        RunTo(1600);
        JumpTo(new Rectangle(1760, 1120, 840, 80), keepRunning: true);
        MoveTo(2800); RunTo(3100);
        JumpTo(new Rectangle(3440, 1120, 660, 80), keepRunning: true);
        MoveTo(4300); RunTo(4500);
        JumpTo(new Rectangle(4980, 1120, 420, 80), keepRunning: true, dash: true);
        MoveTo(5140);
        JumpTo(new Rectangle(5200, 1024, 8, 96), keepRunning: true, allowObstacleBypass: true);
        MoveTo(5400);
        foreach (int index in new[] { 16, 17, 18, 19, 20, 21, 22, 24, 25, 26 })
        {
            Rectangle target = level.Platforms[index].Bounds;
            if (index == 18)
            {
                // Observe C from the previous safe step, then time the ascent as it patrols away.
                int waited = 0;
                while (!(level.Drones[2].Direction > 0 && level.Drones[2].Position.X <= 5860) && waited++ < 180)
                    Tick(new KeyboardState());
                Require(waited < 180, "Elevated patrol must present an avoidance window");
            }
            JumpTo(target);
            // On C's occupied step, jump onward from the safe landing rather than walking into its patrol.
            if (index != 18) MoveTo(target.Center.X - player.Width * 0.5f);
        }
        MoveTo(7520); MoveTo(7648);
        for (int i = 0; i < 120; i++) Tick(new KeyboardState());
        Require(minimumCameraY < 400, "Ascending route must demonstrate meaningful vertical scrolling");
        Require(session.State == GameState.Victory && session.Relay.IsActivated && session.AttemptNumber == 1, "One uninterrupted attempt must activate the relay");
        Console.WriteLine($"WORLD ROUTE: {updates} updates, minimum camera Y={minimumCameraY:F2}, final player {player.Position}");
    }
}
