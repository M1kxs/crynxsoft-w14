using Crynxsoft.Camera;
using Crynxsoft.Core;
using Crynxsoft.Effects;
using Crynxsoft.Entities;
using Crynxsoft.Physics;
using Crynxsoft.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

internal static class DroneContactChecks
{
    private const float Step = 1f / 60f;
    private static readonly Vector2 PlayerSize = new(32, 64);
    private static readonly Platform[] Floor = { new(new Rectangle(0, 300, 1000, 40)) };
    private static PatrolDrone Drone(float x = 200, float speed = 0) =>
        new(new Vector2(x, 260), 1, 100, 700, Floor, 1000, speed);
    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
    private static void Update(DroneContactSystem system, PatrolDrone drone, Vector2 previous, Vector2 current,
        float seconds = Step) => system.Update(seconds, previous, current, PlayerSize, new[] { drone });

    public static int Run(string[] args)
    {
        var cases = new (string Name, Action Run)[]
        {
            ("Reversal excursion is not lost between endpoints", ReversalExcursion),
            ("Solid wall occludes the resolved dash path", WallOcclusion),
            ("Moving drone stop uses the shared update clock", MovingStop),
            ("Resolved running and falling contact at supported rates", RunningAndFalling),
            ("Player overlap begins contact", Overlap),
            ("Nearby and exact-edge touch are not contact", NoFalseContact),
            ("High-speed transient crossing", FastCrossing),
            ("Moving drone contact uses relative movement", MovingDrone),
            ("Equal parallel movement stays separated", Parallel),
            ("Vertical jumping path contact", Vertical),
            ("Real dash has no contact immunity", RealDash),
            ("Begin continue end and reentry remain stable", EventStability),
            ("Independent per-drone contact states", Independent),
            ("Contact indicator expires and reset clears", Indicator),
            ("Explicit reset clears drones contact camera and trails", Recovery),
            ("Placed drones admit a jumping avoidance route", Avoidance),
            ("Elevated drone admits a jumping avoidance route", ElevatedAvoidance)
        };
        string? filter = args.FirstOrDefault(x => x.StartsWith("--filter="))?[9..];
        int passed = 0, failed = 0, skipped = 0;
        foreach (var test in cases)
        {
            if (filter is not null && !test.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)) { skipped++; continue; }
            try { test.Run(); Console.WriteLine("PASS: " + test.Name); passed++; }
            catch (Exception error) { Console.WriteLine($"FAIL: {test.Name}: {error.Message}"); failed++; }
        }
        Console.WriteLine($"Drone contact cases: {passed} passed, {failed} failed, {skipped} not executed.");
        return failed == 0 && passed > 0 ? 0 : 1;
    }
    private static void UpdatePlayer(DroneContactSystem system, Player player, PatrolDrone drone, float seconds) =>
        system.Update(seconds, player, new[] { drone });

    private static void ReversalExcursion()
    {
        var player = new Player(new Vector2(120, 236), Floor);
        var atTurn = new Player(new Vector2(120, 236), Floor);
        player.Update(Step, new KeyboardState(Keys.D), Floor, 1000, new Vector2(120, 236));
        atTurn.Update(Step, new KeyboardState(Keys.D), Floor, 1000, new Vector2(120, 236));
        var drone = Drone(x: 152.5f);
        Vector2 start = player.Position;
        atTurn.Update(player.Velocity.X / Tuning.DirectionChangeDeceleration,
            new KeyboardState(Keys.A), Floor, 1000, new Vector2(120, 236));
        player.Update(Step, new KeyboardState(Keys.A), Floor, 1000, new Vector2(120, 236));
        drone.Update(Step, Floor);
        Require(start.X + 32 < 152.5f && player.Position.X + 32 < 152.5f,
            "Regression fixture must have separated update endpoints");
        Require(atTurn.Position.X + 32 > 152.5f, "Production braking excursion must genuinely overlap");
        var system = new DroneContactSystem(1);
        UpdatePlayer(system, player, drone, Step);
        Require(system.GetState(0).Began && system.GetState(0).Ended,
            "Reversing player must report the intermediate contact despite separated endpoints");
    }

    private static void RunningAndFalling()
    {
        foreach (int rate in new[] { 30, 60, 120 })
        {
            float dt = 1f / rate;
            var running = new Player(new Vector2(100, 236), Floor);
            var movingDrone = Drone(x: 300, speed: 150);
            var runningContacts = new DroneContactSystem(1);
            bool runningHit = false;
            for (int i = 0; i < rate; i++)
            {
                running.Update(dt, new KeyboardState(Keys.D), Floor, 1000, new Vector2(100, 236));
                movingDrone.Update(dt, Floor);
                UpdatePlayer(runningContacts, running, movingDrone, dt);
                runningHit |= runningContacts.AnyContactBegan;
            }
            Require(runningHit && running.Position.X > movingDrone.Position.X + movingDrone.Width,
                "Real accelerating/running player must cross a moving drone and report contact");
            var falling = new Player(new Vector2(210, 100), Floor);
            var stationary = Drone();
            var fallingContacts = new DroneContactSystem(1);
            bool fallingHit = false;
            for (int i = 0; i < rate; i++)
            {
                falling.Update(dt, new KeyboardState(), Floor, 1000, new Vector2(210, 236));
                stationary.Update(dt, Floor);
                UpdatePlayer(fallingContacts, falling, stationary, dt);
                fallingHit |= fallingContacts.AnyContactBegan;
            }
            Require(fallingHit && falling.IsGrounded && !falling.WasResetThisUpdate,
                "Real falling movement must contact the drone and land without recovery");
        }
    }

    private static void Overlap()
    {
        var d = Drone(); var system = new DroneContactSystem(1);
        Update(system, d, new Vector2(210, 240), new Vector2(210, 240));
        Require(system.GetState(0).Began && system.GetState(0).IsOverlapping && system.AnyContactBegan,
            "Actual gameplay overlap must begin contact");
    }

    private static void WallOcclusion()
    {
        var solids = new[] { Floor[0], new Platform(new Rectangle(200, 100, 8, 200)) };
        var player = new Player(new Vector2(120, 236), solids);
        var drone = new PatrolDrone(new Vector2(260, 260), 1, 240, 700, solids, 1000, 0);
        player.Update(0.16f, new KeyboardState(Keys.LeftShift), solids, 1000, new Vector2(120, 236));
        drone.Update(0.16f, solids);
        Require(player.Position.X == 168 && !player.IsDashing, "Actual dash must stop at the solid wall");
        var system = new DroneContactSystem(1);
        UpdatePlayer(system, player, drone, 0.16f);
        Require(!system.HasContactThisUpdate, "Resolved path must never contact a drone behind the blocking wall");
        for (float time = 0f; time <= 0.16f; time += 0.001f)
            Require(player.ContactPath.PositionAt(time).X <= 168, "Trace must contain resolved positions, not intended penetration");
    }

    private static void MovingStop()
    {
        var player = new Player(new Vector2(257, 236), Floor);
        var drone = new PatrolDrone(new Vector2(200, 260), 1, 100, 210, Floor, 1000);
        player.Update(0.2f, new KeyboardState(Keys.Space), Floor, 1000, new Vector2(257, 236));
        drone.Update(0.2f, Floor);
        Require(drone.Position.X == 210 && drone.Direction == -1, "Drone must reach its limit early and hold");
        Require(!DroneContactSystem.HasContact(player.PreviousPosition, player.Position, PlayerSize,
            drone.PreviousPosition, drone.Position, new Vector2(48, 40)),
            "Fixture must distinguish actual early arrival from one whole-update endpoint line");
        var system = new DroneContactSystem(1);
        UpdatePlayer(system, player, drone, 0.2f);
        Require(system.GetState(0).Began && system.GetState(0).Ended,
            "Early drone arrival must contact the jumping player before vertical separation");
    }
    private static void NoFalseContact()
    {
        var d = Drone(); var system = new DroneContactSystem(1);
        foreach (Vector2 position in new[] { new Vector2(167.99f, 240), new Vector2(168, 240), new Vector2(200, 196) })
        {
            Update(system, d, position, position);
            Require(!system.HasContactThisUpdate, "Proximity and exact boundary touch are not positive-area overlap");
        }
        Update(system, d, new Vector2(100, 240), new Vector2(168, 240));
        Require(!system.HasContactThisUpdate, "First exact touching at interval end is not interior contact");
        Update(system, d, new Vector2(100, 196), new Vector2(400, 196));
        Require(!system.HasContactThisUpdate, "A grazing path along the top is not overlap");
    }
    private static void FastCrossing()
    {
        var d = Drone(); var system = new DroneContactSystem(1);
        Update(system, d, new Vector2(100, 240), new Vector2(400, 240));
        DroneContactState state = system.GetState(0);
        Require(state.Began && state.Ended && state.CrossedThisUpdate && !state.IsOverlapping,
            "Fast crossing must report transient begin/end despite separated final rectangles");
    }
    private static void MovingDrone()
    {
        var d = Drone(speed: 150); d.Update(1f, Floor);
        var system = new DroneContactSystem(1);
        Update(system, d, new Vector2(300, 240), new Vector2(300, 240), 1f);
        Require(system.HasContactThisUpdate && !system.GetState(0).IsOverlapping,
            "Drone crossing a stationary player must be detected even when final bounds separate");
    }
    private static void Parallel()
    {
        var d = Drone(speed: 150); d.Update(1f, Floor);
        var system = new DroneContactSystem(1);
        Update(system, d, new Vector2(100, 240), new Vector2(250, 240), 1f);
        Require(!system.HasContactThisUpdate, "Separated bodies moving together must not make contact");
    }
    private static void Vertical()
    {
        var d = Drone(); var system = new DroneContactSystem(1);
        Update(system, d, new Vector2(210, 360), new Vector2(210, 180));
        Require(system.GetState(0).Began && system.GetState(0).Ended, "Vertical jump crossing must register");
    }
    private static void RealDash()
    {
        var d = Drone(speed: 150);
        var p = new Player(new Vector2(120, 236), Floor);
        p.Update(0.16f, new KeyboardState(Keys.LeftShift), Floor, 1000, new Vector2(120, 236));
        d.Update(0.16f, Floor);
        Require(!DroneContactSystem.Overlaps(p.Position, PlayerSize, d.Position, new Vector2(48, 40)),
            "Dash fixture must finish beyond drone");
        var system = new DroneContactSystem(1);
        UpdatePlayer(system, p, d, 0.16f);
        Require(system.HasContactThisUpdate && system.GetState(0).Began, "Actual dash must not bypass contact");
    }
    private static void EventStability()
    {
        var d = Drone(); var system = new DroneContactSystem(1);
        Vector2 overlapping = new(210, 240), separated = new(500, 240);
        Update(system, d, overlapping, overlapping);
        Require(system.GetState(0).Began, "First overlap begins");
        for (int i = 0; i < 30; i++)
        {
            Update(system, d, overlapping, overlapping);
            Require(!system.GetState(0).Began && system.GetState(0).Continuing && !system.GetState(0).Ended,
                "Continuous overlap must not repeatedly begin");
        }
        Update(system, d, overlapping, separated);
        Require(system.GetState(0).Ended && !system.GetState(0).Began, "Separation ends current overlap");
        Update(system, d, separated, separated);
        Require(!system.GetState(0).Ended && !system.GetState(0).Began, "End event must not repeat");
        Update(system, d, separated, overlapping);
        Require(system.GetState(0).Began, "Reentry can begin a new contact");
    }
    private static void Independent()
    {
        var drones = new[] { Drone(), Drone(x: 500) };
        var system = new DroneContactSystem(2);
        system.Update(Step, new Vector2(210, 240), new Vector2(210, 240), PlayerSize, drones);
        Require(system.GetState(0).Began && !system.GetState(1).Began, "Contact histories are instance-local");
    }
    private static void Indicator()
    {
        var d = Drone(); var system = new DroneContactSystem(1);
        Update(system, d, new Vector2(100, 240), new Vector2(400, 240));
        Require(MathF.Abs(system.IndicatorRemainingSeconds - 0.20f) < 0.001f, "Contact indicator starts for 0.20 seconds");
        Update(system, d, new Vector2(400, 240), new Vector2(400, 240), 0.3f);
        Require(system.IndicatorRemainingSeconds == 0, "Indicator expires without going negative");
        Update(system, d, new Vector2(210, 240), new Vector2(210, 240));
        system.Reset();
        Require(system.GetState(0) == default && !system.AnyContactBegan && system.IndicatorRemainingSeconds == 0,
            "Reset clears history and feedback");
    }
    private static void Recovery()
    {
        var level = DevelopmentLevelFixture.Create(); var system = new DroneContactSystem(level.Drones.Count);
        PatrolDrone[] identities = level.Drones.ToArray();
        level.UpdateDrones(1f);
        Vector2 contact = level.Drones[0].Position;
        system.Update(Step, contact, contact, PlayerSize, level.Drones);
        Require(system.HasContactThisUpdate, "Fixture needs previous contact");
        var camera = new Camera2D(level.Bounds, 1280, 720); camera.Reset(new Vector2(6000, 500));
        var trail = new SpeedTrail();
        var running = new Player(new Vector2(200, Tuning.PlayerSpawnY), level.Platforms);
        running.Update(0.03f, new KeyboardState(Keys.LeftShift), level.Platforms, level.Width, level.SpawnPosition);
        trail.Update(0.03f, running);
        Require(trail.Count > 0, "Fixture needs previous speed effects");
        var p = new Player(new Vector2(6500, DevelopmentLevelFixture.Definition.DefeatThresholdY + 1), level.Platforms);
        p.Update(Step, new KeyboardState(Keys.LeftShift), level.Platforms, level.Width, level.SpawnPosition);
        Require(p.Position.Y > DevelopmentLevelFixture.Definition.DefeatThresholdY, "Falling cannot auto-respawn");
        p.Reset(level.SpawnPosition, level.Platforms, new KeyboardState(Keys.LeftShift));
        Require(p.WasResetThisUpdate, "Explicit reset must occur");
        if (p.WasResetThisUpdate) { level.ResetDrones(); system.Reset(); camera.Reset(p.Center); }
        trail.Update(Step, p);
        Require(!system.HasContactThisUpdate && !system.AnyContactBegan && system.IndicatorRemainingSeconds == 0,
            "Recovery must not sweep contacts across the spawn teleport");
        Require(trail.Count == 0 && camera.LookAhead == 0 && p.Position == level.SpawnPosition,
            "Player, trails and camera recover together");
        Require(p.ContactPath.Count == 1 && p.ContactPath.PositionAt(0f) == level.SpawnPosition
            && p.ContactPath.PositionAt(Step) == level.SpawnPosition, "Recovery clears the previous contact path");
        for (int i = 0; i < 3; i++) Require(ReferenceEquals(identities[i], level.Drones[i])
            && level.Drones[i].Position == DevelopmentLevelFixture.Definition.Drones[i].Position, "Recovery preserves and resets original drones");
    }
    private static void ElevatedAvoidance()
    {
        var level = DevelopmentLevelFixture.Create();
        PatrolDrone drone = level.Drones[2];
        // Fixture starts on the actual elevated support, beside (not inside) the drone.
        var player = new Player(new Vector2(5850, 808), level.Platforms);
        var system = new DroneContactSystem(1);
        var drones = new[] { drone };
        Require(player.IsGrounded, "Elevated route starts on actual foot support");
        for (int frame = 0; frame < 120; frame++)
        {
            player.Update(Step, frame == 0 ? new KeyboardState(Keys.D, Keys.Space)
                : new KeyboardState(Keys.D), level.Platforms, level.Width, level.SpawnPosition);
            drone.Update(Step, level.Platforms);
            system.Update(Step, player, drones);
            Require(!system.HasContactThisUpdate && player.Position.Y <= DevelopmentLevelFixture.Definition.DefeatThresholdY,
                "Elevated jumping route must avoid contact and recovery");
            if (frame > 0 && player.IsGrounded)
            {
                Require(player.Position.X > drone.Position.X + drone.Width
                    && MathF.Abs(player.Position.Y + player.Height - 792) < 0.1f,
                    "Elevated route must bypass the drone and land on the next step");
                Console.WriteLine($"ELEVATED AVOIDANCE: landed {player.Position}; drone {drone.Position}.");
                return;
            }
        }
        throw new InvalidOperationException("Elevated avoidance route did not land");
    }

    private static void Avoidance()
    {
        // Verify simple, real-controller avoidance for the two ground placements.
        foreach (int index in new[] { 0, 1 })
        {
            var level = DevelopmentLevelFixture.Create();
            PatrolDrone drone = level.Drones[index];
            var p = new Player(new Vector2(drone.Position.X - 300, Tuning.PlayerSpawnY), level.Platforms);
            var system = new DroneContactSystem(1);
            var drones = new[] { drone };
            void Tick(KeyboardState keyboard)
            {
                p.Update(Step, keyboard, level.Platforms, level.Width, level.SpawnPosition);
                drone.Update(Step, level.Platforms);
                system.Update(Step, p, drones);
                Require(!system.HasContactThisUpdate && p.Position.Y <= DevelopmentLevelFixture.Definition.DefeatThresholdY, "Avoidance route must not touch or recover");
            }
            for (int i = 0; i < 18; i++) Tick(new KeyboardState(Keys.D));
            Tick(new KeyboardState(Keys.D, Keys.Space));
            for (int i = 0; i < 120 && !p.IsGrounded; i++) Tick(new KeyboardState(Keys.D));
            Require(p.IsGrounded && p.Position.X > drone.Position.X + drone.Width,
                "Ground placement must admit an ordinary running-jump bypass");
        }
    }
}
