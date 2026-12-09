using Crynxsoft.Camera;
using Crynxsoft.Core;
using Crynxsoft.Entities;
using Crynxsoft.Physics;
using Crynxsoft.World;
using Microsoft.Xna.Framework;

internal static class PatrolDroneChecks
{
    private const float Step = 1f / 60f;
    private static readonly Platform[] Floor = { new(new Rectangle(0, 300, 1000, 40)) };
    private static PatrolDrone Drone(float x = 150, int direction = 1, float minimum = 100, float maximum = 300,
        IReadOnlyList<Platform>? solids = null, float? speed = null) =>
        new(new Vector2(x, 260), direction, minimum, maximum, solids ?? Floor, 1000, speed);
    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
    private static void Near(float actual, float expected, string message, float tolerance = 0.02f) =>
        Require(MathF.Abs(actual - expected) <= tolerance, $"{message}; expected {expected}, actual {actual}");
    private static void Frames(PatrolDrone drone, int frames, IReadOnlyList<Platform>? solids = null)
    {
        for (int i = 0; i < frames; i++) drone.Update(Step, solids ?? Floor);
    }

    public static int Run(string[] args)
    {
        var cases = new (string Name, Action Run)[]
        {
            ("Autonomous right movement", Autonomous),
            ("Movement speed is nonzero and time based", Speed),
            ("Right patrol boundary reversal", RightBoundary),
            ("Left patrol boundary reversal", LeftBoundary),
            ("Complete patrol cycle production defaults", CompleteCycle),
            ("Right-side obstacle reaction", RightObstacle),
            ("Left-side obstacle reaction", LeftObstacle),
            ("Right platform edge reaction", RightEdge),
            ("Left platform edge reaction", LeftEdge),
            ("Adjoining platform seam stays traversable", Seam),
            ("Both directions blocked remain stable", BothBlocked),
            ("Independent instances and reset isolation", Independent),
            ("Reset restores configured state", Reset),
            ("Large update boundary safety", LargeBoundary),
            ("Large update cannot skip a gap", LargeGap),
            ("Zero speed and zero range are valid stationary states", Stationary),
            ("Invalid configurations fail explicitly", InvalidConfiguration),
            ("Ceiling and floor are not horizontal walls", Ceiling),
            ("Distant lower platform is not support", DistantSupport),
            ("Configurable dimensions and speed", Dimensions),
            ("Time-based travel at 30 60 120 updates", UpdateRates),
            ("Off-screen drones continue independently", Offscreen),
            ("Level reset preserves drone identities and count", LevelReset),
            ("Configured level patrols remain supported", Placements)
        };
        string? filter = args.FirstOrDefault(x => x.StartsWith("--filter="))?[9..];
        int passed = 0, failed = 0, skipped = 0;
        foreach (var test in cases)
        {
            if (filter is not null && !test.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)) { skipped++; continue; }
            try { test.Run(); Console.WriteLine("PASS: " + test.Name); passed++; }
            catch (Exception error) { Console.WriteLine($"FAIL: {test.Name}: {error.Message}"); failed++; }
        }
        Console.WriteLine($"Patrol cases: {passed} passed, {failed} failed, {skipped} not executed.");
        return failed == 0 && passed > 0 ? 0 : 1;
    }

    private static void Autonomous()
    {
        var drone = Drone(); Frames(drone, 10);
        Require(drone.Position.X > 150 && drone.Direction == 1, "Must move autonomously without player input");
        Require(drone.Position.X >= 100 && drone.Position.X <= 300, "Must stay in patrol range");
    }
    private static void Speed()
    {
        var drone = Drone(x: 100, minimum: 50, maximum: 700);
        Frames(drone, 60);
        Near(drone.Position.X, 250, "One second must produce 150 pixels of travel");
    }
    private static void RightBoundary()
    {
        var drone = Drone(x: 299);
        drone.Update(Step, Floor);
        Near(drone.Position.X, 300, "Must clamp to maximum left-edge X");
        Require(drone.Direction == -1 && drone.Reason == PatrolReason.PatrolBoundary, "Must reverse at right endpoint");
        drone.Update(Step, Floor);
        Require(drone.Position.X < 300, "Must leave right endpoint on next update");
    }
    private static void LeftBoundary()
    {
        var drone = Drone(x: 100.5f, direction: -1);
        drone.Update(Step, Floor);
        Near(drone.Position.X, 100, "Must clamp to minimum left-edge X");
        Require(drone.Direction == 1, "Must reverse at left endpoint");
        drone.Update(Step, Floor);
        Require(drone.Position.X > 100, "Must leave left endpoint");
    }
    private static void CompleteCycle()
    {
        // Deliberately omit a speed override: this must exercise production DronePatrolSpeed.
        var drone = Drone();
        float distance = 0, maximumDeparture = 0;
        bool rightReversal = false, leftReversal = false;
        for (int i = 0; i < 600; i++) // Fixed 10 seconds, independent of the value under mutation.
        {
            Vector2 previous = drone.Position;
            int direction = drone.Direction;
            drone.Update(Step, Floor);
            distance += MathF.Abs(drone.Position.X - previous.X);
            maximumDeparture = MathF.Max(maximumDeparture, MathF.Abs(drone.Position.X - 150));
            Require(drone.Position.X >= 99.99f && drone.Position.X <= 300.01f, "Cycle must never exceed permitted patrol limits");
            rightReversal |= direction == 1 && drone.Direction == -1 && MathF.Abs(drone.Position.X - 300) <= 0.11f;
            leftReversal |= direction == -1 && drone.Direction == 1 && MathF.Abs(drone.Position.X - 100) <= 0.11f;
        }
        Require(maximumDeparture > 50, "Drone must move away from its starting position");
        Require(distance >= 400, "Complete cycle must contain observable travel in both directions");
        Require(rightReversal, "Drone must reach and reverse at right endpoint");
        Require(leftReversal, "Drone must reach and reverse at left endpoint");
        Console.WriteLine($"PATROL CYCLE: travelled {distance:F2}px; both endpoint reversals observed; all positions in [100,300].");
    }
    private static void RightObstacle()
    {
        var solids = new[] { Floor[0], new Platform(new Rectangle(350, 200, 20, 100)) };
        var drone = Drone(x: 250, maximum: 600, solids: solids);
        bool reacted = false;
        for (int i = 0; i < 180; i++)
        {
            drone.Update(Step, solids);
            Require(drone.Position.X + drone.Width <= 350, "Right obstacle must never be penetrated");
            reacted |= drone.Reason == PatrolReason.Obstacle && drone.Direction == -1;
        }
        Require(reacted, "Right obstacle must trigger reversal");
    }
    private static void LeftObstacle()
    {
        var solids = new[] { Floor[0], new Platform(new Rectangle(200, 200, 20, 100)) };
        var drone = Drone(x: 300, direction: -1, maximum: 600, solids: solids);
        bool reacted = false;
        for (int i = 0; i < 180; i++)
        {
            drone.Update(Step, solids);
            Require(drone.Position.X >= 220, "Left obstacle must never be penetrated");
            reacted |= drone.Reason == PatrolReason.Obstacle && drone.Direction == 1;
        }
        Require(reacted, "Left obstacle must trigger reversal");
    }
    private static void RightEdge()
    {
        var solids = new[] { new Platform(new Rectangle(0, 300, 300, 24)) };
        var drone = Drone(x: 150, minimum: 20, maximum: 500, solids: solids);
        bool reacted = false;
        for (int i = 0; i < 180; i++)
        {
            drone.Update(Step, solids);
            Require(drone.Position.X + drone.Width <= 300, "Full drone body must remain supported");
            reacted |= drone.Reason == PatrolReason.PlatformEdge && drone.Direction == -1;
        }
        Require(reacted, "Right edge must be sensed before unsupported movement");
    }
    private static void LeftEdge()
    {
        var solids = new[] { new Platform(new Rectangle(200, 300, 400, 24)) };
        var drone = Drone(x: 350, direction: -1, minimum: 0, maximum: 500, solids: solids);
        bool reacted = false;
        for (int i = 0; i < 180; i++)
        {
            drone.Update(Step, solids);
            Require(drone.Position.X >= 200, "Must not leave left platform edge");
            reacted |= drone.Reason == PatrolReason.PlatformEdge && drone.Direction == 1;
        }
        Require(reacted, "Left edge must trigger reversal");
    }
    private static void Seam()
    {
        var solids = new[] { new Platform(new Rectangle(0, 300, 200, 24)), new Platform(new Rectangle(200, 300, 800, 24)) };
        var drone = Drone(maximum: 600, solids: solids);
        for (int i = 0; i < 60; i++)
        {
            drone.Update(Step, solids);
            Require(drone.Direction == 1 && drone.Reason != PatrolReason.PlatformEdge, "An adjoining seam must not turn drone");
        }
        Near(drone.Position.X, 300, "Drone crosses seam at ordinary patrol speed");
    }
    private static void BothBlocked()
    {
        var solids = new List<Platform> { Floor[0], new(new Rectangle(180, 200, 20, 100)), new(new Rectangle(248, 200, 20, 100)) };
        var drone = Drone(x: 200, maximum: 600, solids: solids);
        for (int i = 0; i < 120; i++)
        {
            drone.Update(Step, solids);
            Require(drone.Position.X == 200 && drone.Direction == 1 && drone.Action == PatrolAction.Stationary,
                "Trapped drone must stay still without toggling");
        }
        solids.RemoveAt(2);
        drone.Update(Step, solids);
        Require(drone.Position.X > 200, "Current percepts must allow movement after obstacle removal");
    }
    private static void Independent()
    {
        var first = Drone();
        var second = Drone(x: 699, minimum: 500, maximum: 700);
        first.Update(Step, Floor); second.Update(Step, Floor);
        Require(first.Direction == 1 && second.Direction == -1, "Reversals must be instance-local");
        Vector2 position = first.Position;
        second.Reset();
        Require(first.Position == position && first.Direction == 1, "Resetting another instance cannot mutate first");
    }
    private static void Reset()
    {
        var drone = Drone(); drone.Update(2f, Floor);
        Require(drone.Direction == -1 && drone.Position.X != 150, "Fixture needs actual movement/reversal");
        drone.Reset();
        Require(drone.Position == new Vector2(150, 260) && drone.PreviousPosition == drone.Position
            && drone.Direction == 1 && drone.Velocity == Vector2.Zero, "Reset restores full initial locomotion state");
        drone.Update(Step, Floor); Require(drone.Position.X > 150, "Patrol resumes after reset");
    }
    private static void LargeBoundary()
    {
        var drone = Drone(); drone.Update(10f, Floor);
        Near(drone.Position.X, 300, "Large displacement stops at first boundary; unused time discarded");
        Require(drone.Direction == -1, "Large update reverses once");
        drone.Update(Step, Floor); Require(drone.Position.X < 300, "Drone must not get stuck after large update");
    }
    private static void LargeGap()
    {
        var solids = new[] { new Platform(new Rectangle(0, 300, 300, 24)), new Platform(new Rectangle(400, 300, 500, 24)) };
        var drone = Drone(x: 200, maximum: 700, solids: solids);
        drone.Update(2f, solids);
        Near(drone.Position.X, 242, "Full path must stop before gap, not jump to support on far side");
        Require(drone.Direction == -1 && drone.Reason == PatrolReason.PlatformEdge, "Gap must trigger edge response");
    }
    private static void Stationary()
    {
        foreach (PatrolDrone drone in new[] { Drone(speed: 0), Drone(minimum: 150, maximum: 150) })
        {
            for (int i = 0; i < 120; i++) drone.Update(1f, Floor);
            Require(drone.Position == new Vector2(150, 260) && drone.Direction == 1
                && drone.Velocity == Vector2.Zero, "Stationary configurations must remain finite and stable");
        }
    }
    private static void InvalidConfiguration()
    {
        void Invalid(Action create, string message)
        {
            bool threw = false;
            try { create(); } catch (ArgumentException) { threw = true; }
            Require(threw, message);
        }
        Invalid(() => Drone(minimum: 301), "Invalid min/max must be rejected");
        Invalid(() => Drone(x: 50), "Out-of-range initial position must be rejected");
        Invalid(() => Drone(speed: -1), "Negative speed rejected");
        Invalid(() => Drone(speed: float.NaN), "Nonfinite speed rejected");
        Invalid(() => Drone(direction: 0), "Invalid direction rejected");
        Invalid(() => new PatrolDrone(new Vector2(150, 260), 1, 100, 300, Floor, 1000, width: 0), "Zero width rejected");
        Invalid(() => new PatrolDrone(new Vector2(150, 260), 1, 100, 300, Floor, 1000, height: 0), "Zero height rejected");
        Invalid(() => new PatrolDrone(new Vector2(150, 259), 1, 100, 300, Floor, 1000), "Spawn cannot float above support");
        var shortFloor = new[] { new Platform(new Rectangle(0, 300, 300, 24)) };
        Invalid(() => Drone(x: 280, solids: shortFloor), "Partial initial support rejected");
        var wall = new[] { Floor[0], new Platform(new Rectangle(140, 200, 50, 100)) };
        Invalid(() => Drone(solids: wall), "Overlapping solid spawn rejected");
        Invalid(() => new PatrolDrone(new Vector2(float.NaN, 260), 1, 100, 300, Floor, 1000), "Nonfinite spawn rejected");
    }
    private static void Ceiling()
    {
        var solids = new[] { Floor[0], new Platform(new Rectangle(0, 230, 1000, 30)) };
        var drone = Drone(maximum: 600, solids: solids);
        Frames(drone, 60, solids);
        Near(drone.Position.X, 300, "Touching ceiling and supporting floor are not walls");
    }
    private static void DistantSupport()
    {
        var solids = new[] { new Platform(new Rectangle(0, 300, 300, 24)), new Platform(new Rectangle(300, 600, 500, 24)) };
        var drone = Drone(x: 200, maximum: 700, solids: solids);
        drone.Update(2, solids);
        Near(drone.Position.X, 242, "Platform far below cannot extend coplanar support");
    }
    private static void Dimensions()
    {
        var drone = new PatrolDrone(new Vector2(150, 270), 1, 100, 600, Floor, 1000,
            movementSpeed: 75, width: 60, height: 30);
        Frames(drone, 60);
        Require(drone.Width == 60 && drone.Height == 30, "Dimensions must be instance configuration");
        Near(drone.Position.X, 225, "Instance speed override");
    }
    private static void UpdateRates()
    {
        foreach (int rate in new[] { 30, 60, 120 })
        {
            var drone = Drone(x: 100, minimum: 50, maximum: 700);
            for (int i = 0; i < rate; i++) drone.Update(1f / rate, Floor);
            Near(drone.Position.X, 250, "One-second travel away from reversal at every update rate");
        }
    }
    private static void Offscreen()
    {
        var level = DevelopmentLevelFixture.Create();
        var camera = new Camera2D(level.Bounds, 1280, 720);
        camera.Reset(level.SpawnPosition + new Vector2(16, 32));
        Vector2 first = level.Drones[0].Position;
        Require(camera.WorldToScreen(first).X > 1280, "Fixture drone must begin off-screen");
        level.UpdateDrones(1f);
        Require(level.Drones[0].Position != first, "Off-screen drone must continue updating");
    }
    private static void LevelReset()
    {
        var level = DevelopmentLevelFixture.Create();
        PatrolDrone[] identities = level.Drones.ToArray();
        level.UpdateDrones(1f);
        for (int reset = 0; reset < 100; reset++) level.ResetDrones();
        Require(level.Drones.Count == 3, "Recovery must not duplicate drones");
        for (int i = 0; i < 3; i++)
            Require(ReferenceEquals(identities[i], level.Drones[i])
                && level.Drones[i].Position == DevelopmentLevelFixture.Definition.Drones[i].Position
                && level.Drones[i].Direction == DevelopmentLevelFixture.Definition.Drones[i].Direction,
                "Level reset must reuse each original instance and configuration");
    }
    private static void Placements()
    {
        var level = DevelopmentLevelFixture.Create();
        bool edgeReversed = false;
        for (int frame = 0; frame < 3600; frame++)
        {
            level.UpdateDrones(Step);
            foreach (PatrolDrone drone in level.Drones)
            {
                Require(drone.Position.X >= drone.PatrolMinX - 0.001f && drone.Position.X <= drone.PatrolMaxX + 0.001f,
                    "Level drone left configured patrol area");
                Require(!CollisionSystem.OverlapsSolid(drone.Position, drone.Width, drone.Height, level.Platforms), "Level drone penetrated solid");
                Require(CollisionSystem.TryGetSupportSpan(drone.Position, drone.Width, drone.Height, 4, 0.1f,
                    level.Platforms, out _, out _, out _), "Level drone lost complete support");
            }
            edgeReversed |= level.Drones[2].Action == PatrolAction.Reverse && level.Drones[2].Reason == PatrolReason.PlatformEdge;
        }
        Require(edgeReversed, "Elevated placement must actually demonstrate edge sensing");
    }
}
