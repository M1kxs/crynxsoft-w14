using Crynxsoft.Camera;
using Crynxsoft.Core;
using Crynxsoft.Effects;
using Crynxsoft.Entities;
using Crynxsoft.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

internal static class WorldTraversalChecks
{
    private const float Step = 1f / 60f;
    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
    private static void Near(float actual, float expected, string message) =>
        Require(MathF.Abs(actual - expected) < 0.1f, $"{message}; expected {expected}, actual {actual}");

    public static int Run(string[] args)
    {
        var cases = new (string Name, Action Run)[]
        {
            ("Expanded geometry stays in world bounds", Geometry),
            ("Player crosses viewport and reaches world boundary", PlayerWorldBounds),
            ("Continuous six-section route and vertical scrolling", Traverse),
            ("Explicit reset of camera trails and player", Recovery)
        };
        string? filter = args.FirstOrDefault(x => x.StartsWith("--filter="))?[9..];
        int passed = 0, failed = 0, skipped = 0;
        foreach (var test in cases)
        {
            if (filter is not null && !test.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)) { skipped++; continue; }
            try { test.Run(); Console.WriteLine("PASS: " + test.Name); passed++; }
            catch (Exception error) { Console.WriteLine($"FAIL: {test.Name}: {error.Message}"); failed++; }
        }
        Console.WriteLine($"World cases: {passed} passed, {failed} failed, {skipped} not executed.");
        return failed == 0 && passed > 0 ? 0 : 1;
    }
    private static void Geometry()
    {
        var level = DevelopmentLevelFixture.Create();
        Require(level.Width == 7680 && level.Height == 1440 && level.Platforms.Count == 27,
            "Expected explicit six-section fixture dimensions and geometry count");
        foreach (Platform platform in level.Platforms)
            Require(level.Bounds.Contains(platform.Bounds), "Solid extends outside world");
    }
    private static void PlayerWorldBounds()
    {
        var level = DevelopmentLevelFixture.Create();
        var openFloor = new[] { new Platform(new Rectangle(0, 1120, 7680, 80)) };
        var p = new Player(level.SpawnPosition, openFloor);
        var reference = new Player(level.SpawnPosition, openFloor);
        var camera = new Camera2D(level.Bounds, 1280, 720); camera.Reset(p.Center);
        for (int i = 0; i < 1000; i++)
        {
            var keys = new KeyboardState(Keys.D);
            p.Update(Step, keys, openFloor, level.Width, level.SpawnPosition);
            reference.Update(Step, keys, openFloor, level.Width, level.SpawnPosition);
            camera.Update(Step, p.Center, p.Velocity.X, new Vector2(p.Width, p.Height));
            Require(p.Position == reference.Position && p.Velocity == reference.Velocity,
                "Camera must not change player simulation");
            if (i == 119) Require(p.Position.X > 1280, "Player must travel past old screen boundary");
        }
        Near(p.Position.X, 7648, "Player right edge clamps to 7680, not viewport width");
        Near(camera.Position.X, 6400, "Camera right boundary at end of traversal");
    }
    private static void Recovery()
    {
        var level = DevelopmentLevelFixture.Create();
        var camera = new Camera2D(level.Bounds, 1280, 720);
        camera.Reset(new Vector2(6500, 500));
        camera.Update(Step, new Vector2(6500, 500), 1500, new Vector2(32, 64));
        var trail = new SpeedTrail();
        var p = new Player(new Vector2(6500, 100), level.Platforms);
        p.Update(0.03f, new KeyboardState(Keys.LeftShift), level.Platforms, level.Width, level.SpawnPosition);
        trail.Update(0.03f, p);
        Require(trail.Count > 0 && camera.LookAhead > 0, "Fixture requires live effects and displaced camera");
        // Component reset coverage retained; SessionChecks exercises the authoritative coordinator.
        p = new Player(new Vector2(6500, DevelopmentLevelFixture.Definition.DefeatThresholdY + 1), level.Platforms);
        p.Update(Step, new KeyboardState(Keys.LeftShift), level.Platforms, level.Width, level.SpawnPosition);
        Require(p.Position.Y > DevelopmentLevelFixture.Definition.DefeatThresholdY, "Falling must remain out of world until restart");
        p.Reset(level.SpawnPosition, level.Platforms, new KeyboardState(Keys.LeftShift));
        Require(p.WasResetThisUpdate, "Explicit reset must occur");
        if (p.WasResetThisUpdate) camera.Reset(p.Center);
        trail.Update(Step, p);
        Require(p.Position == level.SpawnPosition && p.Velocity == Vector2.Zero && !p.IsDashing,
            "Movement must reset");
        Require(trail.Count == 0 && camera.LookAhead == 0 && camera.TargetLookAhead == 0,
            "Trail and camera offsets must reset immediately");
        Near(camera.Position.X, 0, "Camera resets to spawn area in same update");
        Near(camera.Position.Y, 692, "Camera reset Y");
    }
    private static void Traverse()
    {
        var level = DevelopmentLevelFixture.Create();
        var player = new Player(level.SpawnPosition, level.Platforms);
        var camera = new Camera2D(level.Bounds, 1280, 720); camera.Reset(player.Center);
        float minimumCameraY = camera.Position.Y;
        int updates = 0;
        void Tick(KeyboardState keyboard)
        {
            player.Update(Step, keyboard, level.Platforms, level.Width, level.SpawnPosition);
            Require(player.Position.Y <= DevelopmentLevelFixture.Definition.DefeatThresholdY, $"Route fell out of world at update {updates}");
            camera.Update(Step, player.Center, player.Velocity.X, new Vector2(player.Width, player.Height));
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
            for (int frame = 0; frame < 1800; frame++)
            {
                float desired = Math.Clamp((x - player.Position.X) * 4f, -320f, 320f);
                int direction = MathF.Abs(desired - player.Velocity.X) < 15f ? 0 : Math.Sign(desired - player.Velocity.X);
                Tick(direction == 0 ? new KeyboardState() : new KeyboardState(direction > 0 ? Keys.D : Keys.A));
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
            JumpTo(target);
            MoveTo(target.Center.X - player.Width * 0.5f);
        }
        MoveTo(7520); MoveTo(7648);
        for (int i = 0; i < 120; i++) Tick(new KeyboardState());
        Require(minimumCameraY < 400, "Ascending route must demonstrate meaningful vertical scrolling");
        Near(camera.Position.X, 6400, "Continuous route reaches right camera limit");
        Console.WriteLine($"WORLD ROUTE: {updates} updates, minimum camera Y={minimumCameraY:F2}, final player {player.Position}");
    }
}
