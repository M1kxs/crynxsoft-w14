using Crynxsoft.Camera;
using Crynxsoft.Core;
using Crynxsoft.Entities;
using Crynxsoft.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

internal static class CameraChecks
{
    private const float Step = 1f / 60f;
    private static readonly Vector2 PlayerSize = new(32, 64);
    private static readonly Vector2 Center = new(1576, 596);
    private static Camera2D Create()
    {
        var camera = new Camera2D(new Rectangle(0, 0, 7680, 1440), 1280, 720);
        camera.Reset(Center); // Expected top-left is exactly (1000,200).
        return camera;
    }
    private static void Tick(Camera2D camera, Vector2 center, float speed = 0, float seconds = Step) =>
        camera.Update(seconds, center, speed, PlayerSize);
    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
    private static void Near(float actual, float expected, string message, float tolerance = 0.02f) =>
        Require(MathF.Abs(actual - expected) <= tolerance, $"{message}; expected {expected}, actual {actual}");
    private static void Visible(Camera2D camera, Vector2 center)
    {
        Vector2 screen = camera.WorldToScreen(center);
        Require(screen.X >= 16 && screen.X <= 1264 && screen.Y >= 32 && screen.Y <= 688,
            $"Player bounds left viewport; screen center {screen}");
    }

    public static int Run(string[] args)
    {
        var cases = new (string Name, Action Run)[]
        {
            ("Camera initialization", Initialization),
            ("Horizontal tracking", Horizontal),
            ("Persistent horizontal dead zone", HorizontalDeadZone),
            ("Vertical dead zone and tracking", VerticalDeadZone),
            ("Smooth tracking does not overshoot", Smooth),
            ("Fixed-target smoothing at 30 60 120 updates", Rates),
            ("Positive velocity lookahead", PositiveLook),
            ("Negative velocity lookahead", NegativeLook),
            ("Lookahead caps both directions", LookCap),
            ("Lookahead settles without oscillation", LookRecovery),
            ("Direction reversal does not snap lookahead", Reversal),
            ("Left world boundary", LeftBoundary),
            ("Right world boundary", RightBoundary),
            ("Vertical world boundaries", VerticalBoundaries),
            ("Small world top-left alignment", SmallWorld),
            ("World-to-screen conversion", WorldToScreen),
            ("Screen-to-world conversion", ScreenToWorld),
            ("Coordinate round trip", RoundTrip),
            ("Transform matches conversions", MatrixConversion),
            ("Immediate camera recovery", Reset),
            ("Visibility safeguard and world clamp", Safeguard),
            ("Dash-speed tracking remains visible", DashVisibility),
            ("Interrupted dash lookahead returns toward zero", BlockedDash),
            ("Stationary camera remains stable", Stable),
            ("Nonzero world origin", OffsetWorld)
        };
        string? filter = args.FirstOrDefault(x => x.StartsWith("--filter="))?[9..];
        int passed = 0, failed = 0, skipped = 0;
        foreach (var test in cases)
        {
            if (filter is not null && !test.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)) { skipped++; continue; }
            try { test.Run(); Console.WriteLine("PASS: " + test.Name); passed++; }
            catch (Exception error) { Console.WriteLine($"FAIL: {test.Name}: {error.Message}"); failed++; }
        }
        Console.WriteLine($"Camera cases: {passed} passed, {failed} failed, {skipped} not executed.");
        return failed == 0 && passed > 0 ? 0 : 1;
    }

    private static void Initialization()
    {
        var camera = Create();
        camera.Reset(new Vector2(136, 1088));
        Near(camera.Position.X, 0, "Spawn camera X");
        Near(camera.Position.Y, 692, "Spawn camera Y");
        Visible(camera, new Vector2(136, 1088));
    }
    private static void Horizontal()
    {
        var c = Create();
        Tick(c, new Vector2(1800, 596));
        Near(c.BaseFollowTarget.X, 1144, "Outside dead zone updates persistent target");
        Require(c.Position.X > 1000 && c.Position.X < 1144, "Camera must follow smoothly");
    }
    private static void HorizontalDeadZone()
    {
        var c = Create();
        for (int i = 0; i < 300; i++) Tick(c, new Vector2(1600, 596));
        Near(c.BaseFollowTarget.X, 1000, "Inside dead zone must preserve base");
        Near(c.Position.X, 1000, "No feedback drift");
        Tick(c, new Vector2(1700, 596));
        Require(c.BaseFollowTarget.X > 1000, "Crossing dead zone must track");
    }
    private static void VerticalDeadZone()
    {
        var c = Create();
        Tick(c, new Vector2(1576, 640));
        Near(c.BaseFollowTarget.Y, 200, "Small vertical motion is ignored");
        Tick(c, new Vector2(1576, 720));
        Near(c.BaseFollowTarget.Y, 264, "Vertical target after dead-zone crossing");
        Require(c.Position.Y > 200 && c.Position.Y < 264, "Vertical tracking is smoothed");
    }
    private static void Smooth()
    {
        var c = Create();
        float previous = c.Position.X;
        for (int i = 0; i < 120; i++)
        {
            Tick(c, new Vector2(1800, 596));
            Require(c.Position.X >= previous && c.Position.X <= 1144, "Smoothing must approach without overshoot");
            previous = c.Position.X;
        }
        Near(c.Position.X, 1144, "Must converge");
    }
    private static void Rates()
    {
        float? result = null;
        foreach (int rate in new[] { 30, 60, 120 })
        {
            var c = Create();
            for (int i = 0; i < rate; i++) Tick(c, new Vector2(1800, 596), 0, 1f / rate);
            if (result.HasValue) Near(c.Position.X, result.Value, "Equal elapsed time, isolated fixed target");
            result = c.Position.X;
        }
    }
    private static void PositiveLook()
    {
        var c = Create(); Tick(c, Center, 720);
        Near(c.TargetLookAhead, 216, "Running lookahead target");
        Require(c.LookAhead > 0 && c.LookAhead < 216, "Lookahead must smooth toward target");
    }
    private static void NegativeLook()
    {
        var c = Create(); Tick(c, Center, -720);
        Near(c.TargetLookAhead, -216, "Left running lookahead target");
        Require(c.LookAhead < 0 && c.LookAhead > -216, "Left lookahead must smooth");
    }
    private static void LookCap()
    {
        foreach (int sign in new[] { -1, 1 })
        {
            var c = Create();
            for (int i = 0; i < 120; i++) Tick(c, Center, sign * 1500);
            Near(c.TargetLookAhead, sign * 280, "Dash target must cap");
            Require(MathF.Abs(c.LookAhead) <= 280, "Current lookahead must remain capped");
        }
    }
    private static void LookRecovery()
    {
        var c = Create();
        for (int i = 0; i < 60; i++) Tick(c, Center, 720);
        float previous = c.LookAhead;
        for (int i = 0; i < 120; i++)
        {
            Tick(c, Center);
            Require(c.LookAhead >= 0 && c.LookAhead <= previous, "Lookahead must decay without oscillation");
            previous = c.LookAhead;
        }
        Near(c.LookAhead, 0, "Lookahead settles to rest");
        Tick(c, Center, 79);
        Near(c.TargetLookAhead, 0, "Below minimum speed has no target lookahead");
    }
    private static void Reversal()
    {
        var c = Create(); for (int i = 0; i < 60; i++) Tick(c, Center, 720);
        Tick(c, Center, -720);
        Require(c.LookAhead > 0 && c.TargetLookAhead < 0, "Direction change must not instantly flip offset");
    }
    private static void LeftBoundary()
    {
        var c = Create(); c.Reset(new Vector2(16, 500));
        for (int i = 0; i < 60; i++) Tick(c, new Vector2(16, 500), -1500);
        Near(c.Position.X, 0, "Left clamp with negative lookahead");
    }
    private static void RightBoundary()
    {
        var c = Create(); c.Reset(new Vector2(7664, 800));
        for (int i = 0; i < 60; i++) Tick(c, new Vector2(7664, 800), 1500);
        Near(c.Position.X, 6400, "7680-wide world minus 1280 viewport must clamp to 6400");
        Require(c.VisibleWorldBounds.Right <= 7680, "Visible bounds must not extend past right world edge");
    }
    private static void VerticalBoundaries()
    {
        var c = Create(); c.Reset(new Vector2(4000, 10));
        Tick(c, new Vector2(4000, 10)); Near(c.Position.Y, 0, "Top clamp");
        c.Reset(new Vector2(4000, 1430)); Tick(c, new Vector2(4000, 1430));
        Near(c.Position.Y, 720, "Bottom clamp");
    }
    private static void SmallWorld()
    {
        var c = new Camera2D(new Rectangle(20, 30, 640, 360), 1280, 720);
        c.Reset(new Vector2(600, 300));
        for (int i = 0; i < 60; i++) Tick(c, new Vector2(600, 300), 1500);
        Require(c.Position == new Vector2(20, 30), "Smaller world stays aligned to top-left");
    }
    private static void WorldToScreen()
    {
        Vector2 result = Create().WorldToScreen(new Vector2(1200, 350));
        Require(result == new Vector2(200, 150), "Expected world-to-screen (200,150)");
    }
    private static void ScreenToWorld()
    {
        Vector2 result = Create().ScreenToWorld(new Vector2(200, 150));
        Require(result == new Vector2(1200, 350), "Expected screen-to-world (1200,350)");
    }
    private static void RoundTrip()
    {
        var c = Create(); Vector2 original = new(3000.375f, 900.875f);
        Vector2 result = c.ScreenToWorld(c.WorldToScreen(original));
        Near(result.X, original.X, "X round trip"); Near(result.Y, original.Y, "Y round trip");
    }
    private static void MatrixConversion()
    {
        var c = Create(); Vector2 world = new(1200.25f, 350.5f);
        Vector2 result = Vector2.Transform(world, c.TransformMatrix);
        Require(result == c.WorldToScreen(world), "Matrix and conversion must apply exactly one translation");
    }
    private static void Reset()
    {
        var c = Create(); c.Reset(new Vector2(6000, 800)); Tick(c, new Vector2(6000, 800), 1500);
        Require(c.LookAhead > 0, "Reset fixture needs existing lookahead");
        c.Reset(new Vector2(136, 1088));
        Require(c.LookAhead == 0 && c.TargetLookAhead == 0 && c.Position == c.BaseFollowTarget,
            "Reset must immediately clear both offsets and base lag");
        Near(c.Position.X, 0, "Recovered X"); Near(c.Position.Y, 692, "Recovered Y");
    }
    private static void Safeguard()
    {
        var c = Create(); Vector2 center = new(3500, 1000);
        Tick(c, center, 1500, 0.001f);
        Visible(c, center);
        Require(c.Position.X >= 0 && c.Position.X <= 6400 && c.Position.Y >= 0 && c.Position.Y <= 720,
            "Visibility correction must respect world bounds");
    }
    private static void DashVisibility()
    {
        var c = Create(); Vector2 center = Center;
        for (int i = 0; i < 180; i++)
        {
            center.X += 25;
            Tick(c, center, 1500);
            Visible(c, center);
        }
    }
    private static void BlockedDash()
    {
        var solids = new[] { new Platform(new Rectangle(0, 1120, 7680, 80)),
            new Platform(new Rectangle(3200, 1024, 8, 96)) };
        var p = new Player(new Vector2(3000, 1056), solids);
        var c = new Camera2D(new Rectangle(0, 0, 7680, 1440), 1280, 720);
        c.Reset(p.Center);
        Tick(c, p.Center, 1500);
        Require(c.LookAhead > 0, "Fixture requires previous forward lookahead");
        p.Update(0.16f, new KeyboardState(Keys.LeftShift), solids, 7680, new Vector2(120, 1056));
        Require(!p.IsDashing && p.Velocity.X == 0, "Actual dash must be blocked by fixture wall");
        float previous = c.LookAhead;
        for (int i = 0; i < 120; i++)
        {
            Tick(c, p.Center, p.Velocity.X);
            Require(c.LookAhead >= 0 && c.LookAhead <= previous, "Resolved zero velocity must decay lookahead");
            previous = c.LookAhead;
        }
        Near(c.LookAhead, 0, "Blocked direction must not persist");
        Near(c.TargetLookAhead, 0, "Use resolved velocity rather than input/dash intent");
    }
    private static void Stable()
    {
        var c = Create();
        for (int i = 0; i < 3600; i++) Tick(c, Center);
        Require(c.Position == new Vector2(1000, 200) && c.BaseFollowTarget == c.Position,
            "Stationary target must not jitter or drift");
    }
    private static void OffsetWorld()
    {
        var c = new Camera2D(new Rectangle(20, 30, 7680, 1440), 1280, 720);
        c.Reset(new Vector2(7700, 1470));
        Require(c.Position == new Vector2(6420, 750), "Clamp includes world origin");
    }
}
