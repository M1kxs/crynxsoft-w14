using Crynxsoft.Core;
using Crynxsoft.Effects;
using Crynxsoft.Entities;
using Crynxsoft.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

internal static class SpeedsterChecks
{
    private const float Step = 1f / 60f;
    private const float Tolerance = 0.015f;
    private const float TestWorldWidth = 10000;
    private static readonly KeyboardState Idle = new();
    private static readonly KeyboardState Right = new(Keys.D);
    private static readonly KeyboardState Left = new(Keys.A);
    private static readonly KeyboardState Dash = new(Keys.LeftShift);
    private static readonly Vector2 Spawn = new(120, 236);
    private static readonly Platform[] Floor = { new(new Rectangle(0, 300, 10000, 32)) };

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
    private static void Near(float actual, float expected, string message, float tolerance = Tolerance) =>
        Require(MathF.Abs(actual - expected) <= tolerance, $"{message}; expected {expected}, actual {actual}");
    private static Player Grounded() => new(Spawn, Floor);
    private static void Tick(Player player, float seconds, KeyboardState keys,
        IReadOnlyList<Platform>? solids = null) => player.Update(seconds, keys, solids ?? Floor, TestWorldWidth, Spawn);
    private static void Frames(Player player, int frames, KeyboardState keys, IReadOnlyList<Platform>? solids = null)
    {
        for (int i = 0; i < frames; i++) Tick(player, Step, keys, solids);
    }
    private static Player Running()
    {
        var player = Grounded();
        Frames(player, 18, Right);
        return player;
    }

    public static int Run(string[] args)
    {
        var cases = new (string Name, Action Run)[]
        {
            ("Progressive acceleration", Acceleration),
            ("Maximum running speed", MaximumSpeed),
            ("Ground deceleration", Deceleration),
            ("Directional braking", Braking),
            ("Opposite input is neutral while moving", OpposingInput),
            ("Momentum jump and air control", Momentum),
            ("Air deceleration preserves more momentum", AirDeceleration),
            ("Air acceleration uses airborne rate", AirAcceleration),
            ("Dash activation and both Shift keys", Activation),
            ("Dash duration and exact displacement", Duration),
            ("Partial update at dash expiry", PartialExpiry),
            ("Cooldown rejects immediate grounded retry", Cooldown),
            ("Held Shift and cooldown input are not queued", HeldShift),
            ("Air dash restriction and landing refill", AirLimit),
            ("Ground dash leaving ledge consumes allowance", LedgeDash),
            ("Air wall contact does not refill allowance", AirWall),
            ("Dash suspends and resumes gravity", DashGravity),
            ("Dash collision both directions", DashWall),
            ("Maximum running collision", RunWall),
            ("Dash cannot tunnel through thin wall", ThinWall),
            ("Dash world boundary interruption", DashBoundary),
            ("Dash direction locked while facing updates", Facing),
            ("Jump ignored during active dash", NoDashJump),
            ("Explicit reset clears dash and effects", Recovery),
            ("Movement at 30 60 120 updates", UpdateRates),
            ("Dash timing at 30 60 120 updates", DashRates),
            ("Trail threshold fade expiry and capacity", TrailLifetime),
            ("Visual effects cannot change movement", EffectsIndependent),
            ("Running jump travels farther", RunningJump)
        };
        string? filter = args.FirstOrDefault(x => x.StartsWith("--filter="))?[9..];
        int passed = 0, failed = 0, skipped = 0;
        foreach (var test in cases)
        {
            if (filter is not null && !test.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)) { skipped++; continue; }
            try { test.Run(); Console.WriteLine("PASS: " + test.Name); passed++; }
            catch (Exception error) { Console.WriteLine($"FAIL: {test.Name}: {error.Message}"); failed++; }
        }
        Console.WriteLine($"Speedster cases: {passed} passed, {failed} failed, {skipped} not executed.");
        return failed == 0 && passed > 0 ? 0 : 1;
    }

    private static void Acceleration()
    {
        var p = Grounded();
        Tick(p, Step, Right);
        Require(p.Velocity.X > 0 && p.Velocity.X < Tuning.MaxRunSpeed, "Must not instantly reach cap");
        float first = p.Velocity.X;
        Tick(p, Step, Right);
        Require(p.Velocity.X > first && p.Position.X > Spawn.X, "Speed and position must increase");
    }
    private static void MaximumSpeed()
    {
        var p = Grounded();
        for (int i = 0; i < 120; i++)
        {
            Tick(p, Step, Right);
            Require(p.Velocity.X <= Tuning.MaxRunSpeed + Tolerance, "Ordinary speed must stay capped");
        }
        Near(p.Velocity.X, 720, "Configured maximum speed");
    }
    private static void Deceleration()
    {
        var p = Running();
        Tick(p, Step, Idle);
        Require(p.Velocity.X > 0 && p.Velocity.X < 720, "Release must brake gradually");
        for (int i = 0; i < 60; i++) { Tick(p, Step, Idle); Require(p.Velocity.X >= 0, "Must not reverse past zero"); }
        Near(p.Velocity.X, 0, "Must stop");
    }
    private static void Braking()
    {
        var p = Running();
        Tick(p, Step, Left);
        Require(p.Velocity.X > 0 && p.Velocity.X < 720, "Opposite input must brake before reversing");
        Frames(p, 40, Left);
        Require(p.Velocity.X < 0, "Must eventually accelerate left");
    }
    private static void OpposingInput()
    {
        var p = Running();
        var neutral = Running();
        Tick(p, Step, new KeyboardState(Keys.A, Keys.Right));
        Tick(neutral, Step, Idle);
        Near(p.Velocity.X, neutral.Velocity.X, "Opposite keys are neutral, not a forced stop");
        Require(p.FacingDirection == 1, "Neutral must preserve facing");
    }
    private static void Momentum()
    {
        var p = Running();
        Tick(p, Step, new KeyboardState(Keys.D, Keys.Space));
        Near(p.Velocity.X, 720, "Jump must preserve running velocity");
        Require(!p.IsGrounded && p.Velocity.Y < 0, "Must jump");
        float before = p.Velocity.X;
        Tick(p, Step, Left);
        Near(p.Velocity.X, before - 30, "Air reversal uses air braking");
    }
    private static void AirDeceleration()
    {
        var ground = Running();
        var air = Running();
        Tick(air, Step, new KeyboardState(Keys.D, Keys.Space));
        Tick(air, Step, Idle);
        Tick(ground, Step, Idle);
        Require(air.Velocity.X > ground.Velocity.X, "Air release must retain more speed");
        Near(air.Velocity.X, 720 - 350f / 60f, "Air deceleration value");
    }
    private static void AirAcceleration()
    {
        var p = new Player(new Vector2(120, -1000), Array.Empty<Platform>());
        Tick(p, Step, Right, Array.Empty<Platform>());
        Near(p.Velocity.X, 20, "Air acceleration must use 1200 px/s squared");
    }
    private static void Activation()
    {
        foreach (Keys key in new[] { Keys.LeftShift, Keys.RightShift })
        {
            var p = Grounded();
            Tick(p, 0, new KeyboardState(key));
            Require(p.IsDashing && p.DashDirection == 1, "Fresh Shift begins facing dash");
            Near(p.Velocity.X, 1500, "Dash speed");
            Near(p.Velocity.Y, 0, "Dash clears vertical velocity");
            Near(p.DashRemainingSeconds, 0.16f, "Duration initialized");
        }
    }
    private static void Duration()
    {
        var p = Grounded();
        Tick(p, 0.1f, Dash);
        Require(p.IsDashing, "Dash must remain active before expiry");
        Tick(p, 0.06f, Dash);
        Require(!p.IsDashing && p.CooldownRemainingSeconds > 0, "Expiry starts cooldown");
        Near(p.Position.X, 360, "Full dash travels 240 pixels on an open path");
        Near(p.Velocity.X, 720, "Exit velocity is controlled running speed");
    }
    private static void PartialExpiry()
    {
        var p = Grounded();
        Tick(p, 0.1f, new KeyboardState(Keys.D, Keys.LeftShift));
        Tick(p, 0.1f, Right);
        Near(p.Position.X, 388.8f, "Only 0.06s of second update is at dash speed");
        Near(p.CooldownRemainingSeconds, 0.81f, "Cooldown consumes only post-dash time");
    }
    private static void Cooldown()
    {
        var p = Grounded();
        Tick(p, 0.16f, Dash);
        Tick(p, 0.001f, Idle);
        Tick(p, 0, Dash);
        Require(!p.IsDashing, "Immediate second grounded dash must be rejected");
        Tick(p, 1f, Idle);
        Near(p.CooldownRemainingSeconds, 0, "Cooldown clamps at zero");
        Tick(p, 0, Dash);
        Require(p.IsDashing, "New press after cooldown must activate");
    }
    private static void HeldShift()
    {
        var p = Grounded();
        Frames(p, 100, Dash);
        Require(!p.IsDashing && p.CooldownRemainingSeconds == 0, "Held Shift cannot repeat after cooldown");
        Tick(p, Step, Idle);
        Tick(p, Step, Dash);
        Require(p.IsDashing, "Release and press restores activation");
        p = Grounded();
        Tick(p, 0.16f, Dash);
        Tick(p, Step, Idle);
        Tick(p, Step, Dash);
        Frames(p, 100, Dash);
        Require(!p.IsDashing, "Cooldown press cannot queue a future activation");
    }
    private static void AirLimit()
    {
        var solids = new[] { new Platform(new Rectangle(0, -500, 10000, 32)) };
        var p = new Player(new Vector2(120, -2000), solids);
        Tick(p, 0.16f, Dash, solids);
        Require(p.AirDashesRemaining == 0, "Air dash must consume allowance");
        Tick(p, 0.9f, Idle, solids);
        Tick(p, 0, Dash, solids);
        Require(!p.IsDashing, "Cooldown expiry alone must not restore air allowance");
        Tick(p, 1f, Idle, solids);
        Require(p.IsGrounded && p.AirDashesRemaining == 1, "Real landing restores allowance");
    }
    private static void LedgeDash()
    {
        var solids = new[] { new Platform(new Rectangle(0, -1000, 100, 24)) };
        var p = new Player(new Vector2(90, -1064), solids);
        Tick(p, 0.02f, Dash, solids);
        Require(p.IsDashing && !p.IsGrounded && p.AirDashesRemaining == 0, "Ground dash leaving ledge consumes air dash");
    }
    private static void AirWall()
    {
        var solids = new[] { new Platform(new Rectangle(200, -1000, 20, 200)) };
        var p = new Player(new Vector2(120, -950), solids);
        Tick(p, 0.16f, Dash, solids);
        Require(!p.IsDashing && !p.IsGrounded && p.AirDashesRemaining == 0,
            "Air wall interruption must not refill allowance");
    }
    private static void DashGravity()
    {
        var solids = Array.Empty<Platform>();
        var p = new Player(new Vector2(120, -1000), solids);
        Tick(p, Step, Idle, solids);
        float startY = p.Position.Y;
        Tick(p, 0.1f, Dash, solids);
        Near(p.Position.Y, startY, "Dash keeps airborne Y fixed");
        Near(p.Velocity.Y, 0, "Gravity is suspended while active");
        Tick(p, 0.1f, Idle, solids);
        Require(!p.IsDashing && p.Velocity.Y > 0 && p.Position.Y > startY,
            "Gravity resumes in post-dash portion of update");
    }
    private static void DashWall()
    {
        var solids = new[] { Floor[0], new Platform(new Rectangle(300, 100, 40, 200)) };
        var p = Grounded();
        Tick(p, 0.16f, new KeyboardState(Keys.D, Keys.LeftShift), solids);
        Near(p.Position.X, 268, "Right dash stops at wall");
        Require(!p.IsDashing && p.Velocity.X == 0 && p.CooldownRemainingSeconds > 0, "Blocked dash must cancel without restoring exit speed");
        p = new Player(new Vector2(400, 236), solids);
        Tick(p, 0.16f, new KeyboardState(Keys.A, Keys.LeftShift), solids);
        Near(p.Position.X, 340, "Left dash stops at wall");
        Require(!p.IsDashing && p.Velocity.X == 0, "Left blocked dash must stop");
    }
    private static void RunWall()
    {
        var solids = new[] { Floor[0], new Platform(new Rectangle(500, 100, 1, 200)) };
        var p = Grounded();
        Frames(p, 60, Right, solids);
        Near(p.Position.X, 468, "Maximum running speed cannot pass one-pixel wall");
        Near(p.Velocity.X, 0, "Running wall contact cancels velocity");
    }
    private static void ThinWall()
    {
        var solids = new[] { Floor[0], new Platform(new Rectangle(200, 100, 1, 200)) };
        var p = Grounded();
        Tick(p, 0.16f, Dash, solids);
        Near(p.Position.X, 168, "Long dash displacement cannot pass thin wall");
        Require(!p.IsDashing && p.Velocity.X == 0, "Thin wall cancels dash");
    }
    private static void DashBoundary()
    {
        var p = new Player(new Vector2(1200, 236), Floor);
        p.Update(0.16f, new KeyboardState(Keys.D, Keys.LeftShift), Floor, 1280, Spawn);
        Near(p.Position.X, 1248, "Right world boundary");
        Require(!p.IsDashing && p.Velocity.X == 0 && p.CooldownRemainingSeconds > 0, "Boundary cancels dash");
        p = new Player(new Vector2(20, 236), Floor);
        p.Update(0.16f, new KeyboardState(Keys.A, Keys.RightShift), Floor, 1280, Spawn);
        Near(p.Position.X, 0, "Left world boundary");
        Require(!p.IsDashing && p.Velocity.X == 0, "Left boundary cancels dash");
    }
    private static void Facing()
    {
        var p = Grounded();
        Tick(p, Step, Left);
        Tick(p, 0, new KeyboardState(Keys.A, Keys.D, Keys.LeftShift));
        Require(p.DashDirection == -1, "Opposing keys dash toward previous facing");
        Tick(p, 0.01f, Right);
        Require(p.DashDirection == -1 && p.Velocity.X == -1500 && p.FacingDirection == 1,
            "Dash remains locked despite new directional input");
    }
    private static void NoDashJump()
    {
        var p = Grounded();
        Tick(p, 0.02f, new KeyboardState(Keys.LeftShift, Keys.Space));
        Require(p.IsDashing && p.Velocity.Y == 0, "Jump cannot override dash");
        Tick(p, 0.2f, new KeyboardState(Keys.LeftShift, Keys.Space));
        Require(p.IsGrounded && p.Velocity.Y == 0, "Held jump cannot queue at dash expiry");
    }
    private static void Recovery()
    {
        var p = new Player(new Vector2(120, DevelopmentLevelFixture.Definition.DefeatThresholdY + 1), Array.Empty<Platform>());
        var trail = new SpeedTrail();
        var running = Running();
        trail.Update(0.03f, running);
        Require(trail.Count > 0, "Recovery fixture must have historical effects");
        Tick(p, 0.03f, new KeyboardState(Keys.A, Keys.LeftShift));
        Require(p.Position.Y > DevelopmentLevelFixture.Definition.DefeatThresholdY, "Falling cannot auto-recover");
        p.Reset(Spawn, Floor, new KeyboardState(Keys.A, Keys.LeftShift));
        trail.Update(0.03f, p);
        Require(p.WasResetThisUpdate && p.Position == Spawn && p.Velocity == Vector2.Zero, "Recovery resets position/velocity");
        Require(!p.IsDashing && p.DashRemainingSeconds == 0 && p.CooldownRemainingSeconds == 0
            && p.AirDashesRemaining == 1 && p.FacingDirection == 1, "Recovery resets all dash/facing state");
        Require(trail.Count == 0, "Recovery must clear trails");
        Tick(p, Step, Dash);
        Require(!p.IsDashing, "Held Shift cannot restart dash after recovery");
    }
    private static void UpdateRates()
    {
        float? expectedX = null;
        foreach (int rate in new[] { 30, 60, 120 })
        {
            var p = Grounded();
            for (int i = 0; i < rate / 2; i++) Tick(p, 1f / rate, Right);
            for (int i = 0; i < rate / 2; i++) Tick(p, 1f / rate, Left);
            Near(p.Velocity.X, -720, "Reversal eventually reaches target at every rate");
            if (expectedX.HasValue) Near(p.Position.X, expectedX.Value, "Integrated acceleration/braking distance", 0.1f);
            expectedX = p.Position.X;
        }
    }
    private static void DashRates()
    {
        foreach (int rate in new[] { 30, 60, 120 })
        {
            var p = Grounded();
            for (int i = 0; i < rate / 5; i++) Tick(p, 1f / rate, new KeyboardState(Keys.D, Keys.LeftShift));
            Near(p.Position.X, 388.8f, "Dash/ordinary time split across update rates", 0.1f);
            Near(p.CooldownRemainingSeconds, 0.81f, "Cooldown elapsed time across rates");
        }
    }
    private static void TrailLifetime()
    {
        var trail = new SpeedTrail();
        var p = Grounded();
        trail.Update(0.03f, p);
        Require(trail.Count == 0, "No trail while stationary");
        p = Running();
        trail.Update(0.03f, p);
        Require(trail.Count == 1, "Trail appears above threshold");
        float opacity = trail.GetOpacity(0);
        var stationary = Grounded();
        trail.Update(0.05f, stationary);
        Require(trail.Count == 1 && trail.GetOpacity(0) < opacity, "Afterimage must fade");
        trail.Update(0.2f, stationary);
        Require(trail.Count == 0, "Expired afterimages removed");
        for (int i = 0; i < 1000; i++) { trail.Update(Step, p); Require(trail.Count <= 12, "Trail stays bounded"); }
        trail.Clear();
        Require(trail.Count == 0, "Clear removes all afterimages");
    }
    private static void EffectsIndependent()
    {
        var p = Running();
        var reference = Running();
        var trail = new SpeedTrail();
        for (int i = 0; i < 60; i++)
        {
            Tick(p, Step, Right);
            Tick(reference, Step, Right);
            trail.Update(Step, p);
        }
        Require(p.Position == reference.Position && p.Velocity == reference.Velocity,
            "Effects must never alter position or velocity");
    }
    private static void RunningJump()
    {
        var running = Running();
        var stationary = Grounded();
        float start = running.Position.X;
        Tick(running, Step, new KeyboardState(Keys.D, Keys.Space));
        Tick(stationary, Step, new KeyboardState(Keys.Space));
        float FollowJump(Player player)
        {
            float highest = player.Position.Y;
            for (int i = 0; i < 120 && !player.IsGrounded; i++)
            {
                Tick(player, Step, Idle);
                Require(player.Position.Y <= DevelopmentLevelFixture.Definition.DefeatThresholdY, "Jump fixture must land without recovery");
                highest = MathF.Min(highest, player.Position.Y);
            }
            Require(player.IsGrounded, "Jump must actually land within the fixture duration");
            Near(player.Position.Y, 236, "Jump lands on the original floor");
            return 236 - highest;
        }
        float runningRise = FollowJump(running), stationaryRise = FollowJump(stationary);
        Near(stationaryRise, 112, "Expected configured 60Hz jump rise", 0.1f);
        Near(runningRise, stationaryRise, "Running momentum must not increase jump height");
        Require(running.Position.X - start > 100 && stationary.Position.X == Spawn.X, "Running jump must travel farther");
    }
}
