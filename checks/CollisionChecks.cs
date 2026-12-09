using Crynxsoft.Core;
using Crynxsoft.Entities;
using Crynxsoft.Physics;
using Crynxsoft.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

internal static class CollisionChecks
{
    private const int FixtureWorldWidth = 1280;
    private const float Step = 1f / Tuning.UpdatesPerSecond;
    private const float Tolerance = 0.002f;
    private static readonly KeyboardState Idle = new();

    public static int Run(string[] args)
    {
        var tests = new (string Name, Action Run)[]
        {
            ("Falling onto platform", FallingOntoPlatform),
            ("Right-side obstruction", RightSideObstruction),
            ("Left-side obstruction", LeftSideObstruction),
            ("Ceiling collision", CeilingCollision),
            ("Walking off edge", WalkingOffEdge),
            ("Standing stability", StandingStability),
            ("Large displacement thin solids", LargeDisplacement),
            ("Falling through gap", FallingThroughGap),
            ("Nearest horizontal surface independent of order", NearestHorizontal),
            ("Nearest vertical surface independent of order", NearestVertical),
            ("Side contact is not support", SideContact),
            ("Fractional movement precision", FractionalPrecision),
            ("Support requires foot overlap", FootOverlap),
            ("No jump after support loss", NoEdgeJump),
            ("Ceiling does not restore jump", CeilingDoesNotRestoreJump),
            ("Explicit reset preserves held Space after falling", Recovery),
            ("Horizontal world boundaries cancel velocity", WorldBoundaries),
            ("Thin underside blocks large upward movement", ThinUnderside),
            ("Level route is traversable without teleporting", TraverseLevel),
            ("No unrelated platform snap", NoUnrelatedSnap)
        };

        string? filter = args.FirstOrDefault(arg => arg.StartsWith("--filter="))?["--filter=".Length..];
        int passed = 0;
        int failed = 0;
        int notExecuted = 0;
        foreach (var test in tests)
        {
            if (filter is not null && !test.Name.Contains(filter, StringComparison.OrdinalIgnoreCase))
            {
                notExecuted++;
                continue;
            }
            try
            {
                test.Run();
                Console.WriteLine("PASS: " + test.Name);
                passed++;
            }
            catch (Exception exception)
            {
                Console.WriteLine($"FAIL: {test.Name}: {exception.Message}");
                failed++;
            }
        }
        Console.WriteLine($"Collision cases: {passed} passed, {failed} failed, {notExecuted} not executed.");
        return failed == 0 && passed > 0 ? 0 : 1;
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void Near(float actual, float expected, string message) =>
        Require(MathF.Abs(actual - expected) <= Tolerance, $"{message}; expected {expected}, actual {actual}");

    private static Platform Solid(int x, int y, int width, int height) => new(new Rectangle(x, y, width, height));

    private static Vector2 Horizontal(Vector2 position, ref Vector2 velocity, IReadOnlyList<Platform> solids,
        float deltaSeconds = 1f) => CollisionSystem.MoveHorizontal(position, ref velocity,
            Tuning.PlayerWidth, Tuning.PlayerHeight, deltaSeconds, FixtureWorldWidth, solids);

    private static Vector2 Vertical(Vector2 position, ref Vector2 velocity, IReadOnlyList<Platform> solids,
        float deltaSeconds = 1f) => CollisionSystem.MoveVertical(position, ref velocity,
            Tuning.PlayerWidth, Tuning.PlayerHeight, deltaSeconds, solids);

    private static bool Supported(Vector2 position, IReadOnlyList<Platform> solids) =>
        CollisionSystem.HasSupport(position, Tuning.PlayerWidth, Tuning.PlayerHeight, solids);

    private static void FallingOntoPlatform()
    {
        var solids = new[] { Solid(80, 300, 160, 24) };
        var velocity = new Vector2(0, 900);
        Vector2 position = Vertical(new Vector2(100, 100), ref velocity, solids);
        Near(position.Y, 236, "Feet must align exactly with the surface");
        Near(velocity.Y, 0, "Landing cancels downward velocity");
        Require(Supported(position, solids), "Landing must establish support");
        var player = new Player(new Vector2(100, 100), solids);
        player.Update(1f, Idle, solids, FixtureWorldWidth, new Vector2(100, 236));
        Require(player.IsGrounded, "Player integration must become grounded");
    }

    private static void RightSideObstruction()
    {
        var solids = new[] { Solid(200, 100, 40, 200) };
        var velocity = new Vector2(320, 0);
        Vector2 position = Horizontal(new Vector2(100, 150), ref velocity, solids);
        Near(position.X, 168, "Right edge must meet wall left");
        Near(velocity.X, 0, "Blocked horizontal velocity must clear");
        Require(!Supported(position, solids), "Wall must not ground player");
    }

    private static void LeftSideObstruction()
    {
        var solids = new[] { Solid(200, 100, 40, 200) };
        var velocity = new Vector2(-320, 0);
        Vector2 position = Horizontal(new Vector2(400, 150), ref velocity, solids);
        Near(position.X, 240, "Left edge must meet wall right");
        Near(velocity.X, 0, "Left collision cancels horizontal velocity");
    }

    private static void CeilingCollision()
    {
        var solids = new[] { Solid(80, 100, 160, 24) };
        var velocity = new Vector2(0, -650);
        Vector2 position = Vertical(new Vector2(100, 200), ref velocity, solids);
        Near(position.Y, 124, "Head must meet underside");
        Near(velocity.Y, 0, "Ceiling cancels upward velocity");
        Require(!Supported(position, solids), "Ceiling is not foot support");
    }

    private static void WalkingOffEdge()
    {
        var solids = new[] { Solid(0, 300, 100, 24) };
        var spawn = new Vector2(99.75f, 236);
        var player = new Player(spawn, solids);
        Require(player.IsGrounded, "One pixel of overlap should support feet");
        player.Update(Step, new KeyboardState(Keys.D), solids, FixtureWorldWidth, spawn);
        Require(!player.IsGrounded && player.Velocity.Y > 0, "Support must disappear in departure update");
        Require(player.Position.Y > spawn.Y, "Gravity must move player downward immediately");
    }

    private static void StandingStability()
    {
        var solids = new[] { Solid(80, 300, 160, 24) };
        var spawn = new Vector2(100.375f, 236);
        var player = new Player(spawn, solids);
        for (int i = 0; i < 3600; i++)
        {
            player.Update(Step, Idle, solids, FixtureWorldWidth, spawn);
            Require(player.IsGrounded, "Grounded state must not flicker");
            Near(player.Position.Y, 236, "Standing feet must not drift");
        }
        Near(player.Position.X, 100.375f, "Fractional standing X must survive");
    }

    private static void LargeDisplacement()
    {
        var solids = new[] { Solid(200, 0, 1, 600) };
        var velocity = new Vector2(20000, 0);
        Vector2 position = Horizontal(new Vector2(0, 200), ref velocity, solids);
        Near(position.X, 168, "20000-pixel displacement must not cross one-pixel wall");
        velocity = new Vector2(-20000, 0);
        position = Horizontal(new Vector2(900, 200), ref velocity, solids);
        Near(position.X, 201, "Large left displacement must stop at thin wall right face");
        solids = new[] { Solid(0, 300, 400, 1) };
        velocity = new Vector2(0, 20000);
        position = Vertical(new Vector2(100, 0), ref velocity, solids);
        Near(position.Y, 236, "20000-pixel displacement must not cross one-pixel floor");
    }

    private static void FallingThroughGap()
    {
        var solids = new[] { Solid(0, 300, 100, 24), Solid(180, 300, 100, 24) };
        var velocity = new Vector2(0, 500);
        Vector2 position = Vertical(new Vector2(120, 100), ref velocity, solids);
        Near(position.Y, 600, "Empty gap must not contain invisible floor");
        Near(velocity.Y, 500, "Gap must not cancel fall velocity");
        Require(!Supported(position, solids), "Gap cannot support player");
    }

    private static void NearestHorizontal()
    {
        var near = Solid(200, 0, 20, 600);
        var far = Solid(500, 0, 20, 600);
        foreach (var solids in new[] { new[] { near, far }, new[] { far, near } })
        {
            var velocity = new Vector2(1000, 0);
            Vector2 position = Horizontal(new Vector2(0, 100), ref velocity, solids);
            Near(position.X, 168, "Right movement must pick nearest wall regardless of list order");
            velocity.X = -1000;
            position = Horizontal(new Vector2(900, 100), ref velocity, solids);
            Near(position.X, 520, "Left movement must pick nearest wall regardless of list order");
        }
    }

    private static void NearestVertical()
    {
        var upper = Solid(0, 200, 400, 10);
        var lower = Solid(0, 400, 400, 10);
        foreach (var solids in new[] { new[] { upper, lower }, new[] { lower, upper } })
        {
            var velocity = new Vector2(0, 1000);
            Vector2 position = Vertical(new Vector2(100, 0), ref velocity, solids);
            Near(position.Y, 136, "Fall must pick highest crossed platform");
            velocity.Y = -1000;
            position = Vertical(new Vector2(100, 600), ref velocity, solids);
            Near(position.Y, 410, "Rise must pick lowest crossed underside");
        }
    }

    private static void SideContact()
    {
        var solids = new[] { Solid(200, 0, 40, 600) };
        var player = new Player(new Vector2(168, 300), solids);
        player.Update(Step, new KeyboardState(Keys.D, Keys.Space), solids, FixtureWorldWidth, Vector2.Zero);
        Require(!player.IsGrounded && player.Velocity.Y > 0, "Wall contact must not allow wall jump");
        Near(player.Position.X, 168, "Player must stay against wall");
    }

    private static void FractionalPrecision()
    {
        var solids = Array.Empty<Platform>();
        var velocity = new Vector2(0.125f, 0.125f);
        Vector2 position = new(100.25f, 100.25f);
        for (int i = 0; i < 8; i++)
        {
            position = Horizontal(position, ref velocity, solids);
            position = Vertical(position, ref velocity, solids);
        }
        Near(position.X, 101.25f, "Horizontal fractions must accumulate");
        Near(position.Y, 101.25f, "Vertical fractions must accumulate");
    }

    private static void FootOverlap()
    {
        var solids = new[] { Solid(100, 300, 100, 24) };
        Require(!Supported(new Vector2(68, 236), solids), "Touching left corner is not support");
        Require(!Supported(new Vector2(200, 236), solids), "Touching right corner is not support");
        Require(Supported(new Vector2(68.25f, 236), solids), "Fractional foot overlap supports player");
        Require(!Supported(new Vector2(100, 235), solids), "One-pixel air gap is not support");
        Require(!Supported(new Vector2(100, 237), solids), "Penetration must not be hidden as support");
    }

    private static void NoEdgeJump()
    {
        var solids = new[] { Solid(0, 300, 100, 24) };
        var spawn = new Vector2(99.75f, 236);
        var player = new Player(spawn, solids);
        player.Update(Step, new KeyboardState(Keys.D, Keys.Space), solids, FixtureWorldWidth, spawn);
        Require(!player.IsGrounded && player.Velocity.Y > 0, "No coyote jump after moving off support");
    }

    private static void CeilingDoesNotRestoreJump()
    {
        var solids = new[] { Solid(0, 300, 300, 24), Solid(80, 150, 100, 24) };
        var spawn = new Vector2(100, 236);
        var player = new Player(spawn, solids);
        player.Update(Step, new KeyboardState(Keys.Space), solids, FixtureWorldWidth, spawn);
        bool hitCeiling = false;
        for (int i = 0; i < 30; i++)
        {
            player.Update(Step, Idle, solids, FixtureWorldWidth, spawn);
            if (MathF.Abs(player.Position.Y - 174) <= Tolerance && player.Velocity.Y == 0)
            {
                hitCeiling = true;
                break;
            }
        }
        Require(hitCeiling, "Jump must actually reach the fixture ceiling");
        Require(!player.IsGrounded, "Ceiling hit must not ground player");
        player.Update(Step, new KeyboardState(Keys.Space), solids, FixtureWorldWidth, spawn);
        Require(player.Velocity.Y > 0, "Fresh Space after ceiling hit must not jump");
    }

    private static void Recovery()
    {
        var level = DevelopmentLevelFixture.Create();
        var player = new Player(new Vector2(390, DevelopmentLevelFixture.Definition.DefeatThresholdY - 1), level.Platforms);
        player.Update(Step, new KeyboardState(Keys.D, Keys.Space), level.Platforms, level.Width, level.SpawnPosition);
        // Falling no longer teleports; the production reset is explicit.
        for (int i = 0; i < 120 && player.Position.Y <= DevelopmentLevelFixture.Definition.DefeatThresholdY; i++)
            player.Update(Step, new KeyboardState(Keys.D, Keys.Space), level.Platforms, level.Width, level.SpawnPosition);
        Require(player.Position.Y > DevelopmentLevelFixture.Definition.DefeatThresholdY && !player.WasResetThisUpdate, "Falling must not auto-respawn");
        player.Reset(level.SpawnPosition, level.Platforms, new KeyboardState(Keys.Space));
        Require(player.Position == level.SpawnPosition, "Explicit reset restores exact spawn");
        Require(player.PreviousPosition == level.SpawnPosition, "Recovery must reset previous position");
        Require(player.Velocity == Vector2.Zero && player.IsGrounded, "Recovery must clear both velocities and recalculate support");
        player.Update(Step, new KeyboardState(Keys.Space), level.Platforms, level.Width, level.SpawnPosition);
        Require(player.IsGrounded, "Held Space cannot auto-jump after recovery");
        player.Update(Step, Idle, level.Platforms, level.Width, level.SpawnPosition);
        player.Update(Step, new KeyboardState(Keys.Space), level.Platforms, level.Width, level.SpawnPosition);
        Require(player.Velocity.Y < 0 && !player.IsGrounded, "Player can jump again after release");
    }

    private static void WorldBoundaries()
    {
        var solids = Array.Empty<Platform>();
        var velocity = new Vector2(-1000, 0);
        Vector2 position = Horizontal(new Vector2(100, 100), ref velocity, solids);
        Near(position.X, 0, "Left world edge");
        Near(velocity.X, 0, "Blocked left velocity");
        velocity.X = 10000;
        position = Horizontal(position, ref velocity, solids);
        Near(position.X, 1248, "Right world edge");
        Near(velocity.X, 0, "Blocked right velocity");
    }

    private static void ThinUnderside()
    {
        var solids = new[] { Solid(0, 100, 400, 1) };
        var velocity = new Vector2(0, -20000);
        Vector2 position = Vertical(new Vector2(100, 500), ref velocity, solids);
        Near(position.Y, 101, "Large upward displacement must stop below one-pixel ceiling");
        Near(velocity.Y, 0, "Thin ceiling cancels upward velocity");
    }

    private static void TraverseLevel()
    {
        var platforms = new[] { Solid(0, 640, 360, 80), Solid(460, 640, 380, 80),
            Solid(1080, 640, 200, 80), Solid(170, 552, 150, 24), Solid(360, 480, 150, 24),
            Solid(550, 400, 150, 24), Solid(740, 320, 150, 24), Solid(950, 480, 180, 24),
            Solid(780, 544, 40, 96) };
        var spawn = new Vector2(120, 576);
        var player = new Player(spawn, platforms);
        var targets = new[] { platforms[3].Bounds, platforms[4].Bounds, platforms[5].Bounds,
            platforms[6].Bounds, platforms[7].Bounds };
        foreach (Rectangle target in targets)
        {
            Require(player.IsGrounded, "Each route jump must begin on actual support");
            float desiredX = target.Center.X - Tuning.PlayerWidth / 2f;
            bool landed = false;
            for (int frame = 0; frame < 120; frame++)
            {
                // A route driver, not a second movement simulation: steer toward each platform
                // and brake before its centre. Actual position/velocity always come from Player.
                float desiredSpeed = Math.Clamp((desiredX - player.Position.X) * 4f, -320f, 320f);
                int direction = MathF.Abs(desiredSpeed - player.Velocity.X) < 15f ? 0
                    : Math.Sign(desiredSpeed - player.Velocity.X);
                Keys movementKey = direction > 0 ? Keys.D : Keys.A;
                KeyboardState keyboard = frame == 0
                    ? (direction != 0 ? new KeyboardState(movementKey, Keys.Space) : new KeyboardState(Keys.Space))
                    : (direction != 0 ? new KeyboardState(movementKey) : Idle);
                player.Update(Step, keyboard, platforms, FixtureWorldWidth, spawn);
                RequireNoPenetration(player, platforms);
                if (frame > 0 && player.IsGrounded)
                {
                    Near(player.Position.Y + player.Height, target.Top, "Route must land on intended elevation");
                    Require(player.Position.X < target.Right && player.Position.X + player.Width > target.Left,
                        "Route must land on intended rectangle");
                    landed = true;
                    Console.WriteLine($"ROUTE: landed at ({player.Position.X:F2}, {player.Position.Y:F2}), surface y={target.Top}");
                    break;
                }
            }
            Require(landed, "Route failed to land within two seconds");
            // Momentum means landing at a platform edge is no longer a safe launch point.
            // Walk toward its centre and settle before the next jump, without setting position.
            bool settled = false;
            for (int frame = 0; frame < 180; frame++)
            {
                float desiredSpeed = Math.Clamp((desiredX - player.Position.X) * 4f, -160f, 160f);
                int direction = MathF.Abs(desiredSpeed - player.Velocity.X) < 15f ? 0
                    : Math.Sign(desiredSpeed - player.Velocity.X);
                KeyboardState keyboard = direction == 0 ? Idle
                    : new KeyboardState(direction > 0 ? Keys.D : Keys.A);
                player.Update(Step, keyboard, platforms, FixtureWorldWidth, spawn);
                RequireNoPenetration(player, platforms);
                Require(player.IsGrounded, "Route must stay on platform while preparing its next jump");
                if (MathF.Abs(desiredX - player.Position.X) < 5f && MathF.Abs(player.Velocity.X) <= 40f)
                {
                    settled = true;
                    break;
                }
            }
            Require(settled, "Route driver failed to settle on launch platform");
        }

        // Walk off E to the final ground; no teleports or direct position assignments.
        for (int i = 0; i < 120; i++)
        {
            player.Update(Step, new KeyboardState(Keys.D), platforms, FixtureWorldWidth, spawn);
            RequireNoPenetration(player, platforms);
        }
        Near(player.Position.Y + player.Height, 640, "Route ends on final ground");
        Require(player.IsGrounded && player.Position.X >= 1080, "Final ground must be reached without recovery");
    }

    private static void RequireNoPenetration(Player player, IReadOnlyList<Platform> solids)
    {
        foreach (Platform solid in solids)
        {
            Rectangle bounds = solid.Bounds;
            bool penetrates = player.Position.X + player.Width > bounds.Left + Tolerance
                && player.Position.X < bounds.Right - Tolerance
                && player.Position.Y + player.Height > bounds.Top + Tolerance
                && player.Position.Y < bounds.Bottom - Tolerance;
            Require(!penetrates, $"Player penetrated solid {bounds}");
        }
    }

    private static void NoUnrelatedSnap()
    {
        var solids = new[] { Solid(500, 200, 100, 24), Solid(0, 500, 100, 24) };
        var velocity = new Vector2(0, 200);
        Vector2 position = Vertical(new Vector2(200, 100), ref velocity, solids);
        Near(position.Y, 300, "Remote platforms must not attract or snap the player");
    }
}
