using Crynxsoft.Core;
using Crynxsoft.Entities;
using Crynxsoft.Physics;
using Crynxsoft.UI;
using Crynxsoft.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

internal static class SessionChecks
{
    private const float Step = 1f / 60f;
    private static readonly KeyboardState Idle = new();
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    private static void Near(double actual, double expected, string message) =>
        Require(Math.Abs(actual - expected) < 0.001, $"{message}; expected {expected}, actual {actual}");

    public static int Run(string[] args)
    {
        var cases = new (string Name, Action Run)[]
        {
            ("Initial session and relay configuration", Initial),
            ("Complete live-session route reaches relay", SessionRouteChecks.Run),
            ("Real relay contact wins once", Victory),
            ("Real drone contact defeats without relay activation", DroneDefeat),
            ("Falling defeats without automatic respawn", Falling),
            ("Terminal states reject invalid transitions", TerminalTransitions),
            ("Relay exact-edge and decorative proximity do not activate", RelaySeparation),
            ("Actual dash crossing activates relay", FastRelay),
            ("Obstructed dash cannot activate relay", ObstructedRelay),
            ("Defeat wins simultaneous events deterministically", Priority),
            ("Timer advances only in playing at supported rates", Timer),
            ("Authoritative restart restores player position", RestartPosition),
            ("Restart restores all movement and world state", ComprehensiveReset),
            ("Restart from each state increments exactly once", RestartStates),
            ("Held restart and gameplay keys are not new presses", HeldInput),
            ("Terminal coordinator freezes every simulated system", Freeze),
            ("Repeated restart reuses original entities", Repeated),
            ("Time formatting and objective hint", Presentation)
        };
        string? filter = args.FirstOrDefault(x => x.StartsWith("--filter="))?[9..];
        int passed = 0, failed = 0, skipped = 0;
        foreach (var test in cases)
        {
            if (filter is not null && !test.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)) { skipped++; continue; }
            try { test.Run(); Console.WriteLine("PASS: " + test.Name); passed++; }
            catch (Exception error) { Console.WriteLine($"FAIL: {test.Name}: {error.Message}"); failed++; }
        }
        Console.WriteLine($"Session cases: {passed} passed, {failed} failed, {skipped} not executed.");
        return failed == 0 && passed > 0 ? 0 : 1;
    }

    private static void Initial()
    {
        var s = new GameSession(DevelopmentLevelFixture.Create());
        Require(s.State == GameState.Playing && s.DefeatReason == DefeatReason.None && s.ElapsedSeconds == 0
            && s.FinalSeconds is null && s.AttemptNumber == 1, "Initial attempt state");
        Require(s.Level.Platforms.Count == 27 && s.Level.Drones.Count == 3, "Preserve original world");
        Require(s.Relay.Bounds == new Rectangle(7424, 960, 96, 160)
            && s.Relay.ActivationBounds == new Rectangle(7432, 980, 80, 120), "Source-independent relay placement");
        Require(!CollisionSystem.OverlapsSolid(new Vector2(7424, 960), 96, 160, s.Level.Platforms), "Relay clear of solids");
    }
    private static void Win(GameSession s)
    {
        s.Player.Reset(new Vector2(7420, 1056), s.Level.Platforms);
        s.Update(Step, Idle);
        Require(s.State == GameState.Victory, "Production player/relay contact must win");
    }
    private static void Victory()
    {
        var s = new GameSession(DevelopmentLevelFixture.Create()); Win(s);
        Require(s.Relay.IsActivated && s.DefeatReason == DefeatReason.None && s.FinalSeconds > 0, "Win result");
        Require(!s.Relay.Activate(), "Relay activates once");
    }
    private static void DroneDefeat()
    {
        var s = new GameSession(DevelopmentLevelFixture.Create());
        s.Player.Reset(new Vector2(2050, 1056), s.Level.Platforms);
        s.Update(Step, new KeyboardState(Keys.LeftShift));
        Require(s.Contacts.HasContactThisUpdate && s.State == GameState.Defeat
            && s.DefeatReason == DefeatReason.DroneContact && !s.Relay.IsActivated, "Real dash contact defeats");
    }
    private static void Falling()
    {
        var s = new GameSession(DevelopmentLevelFixture.Create());
        Require(DevelopmentLevelFixture.Definition.DefeatThresholdY == 1568, "Retain existing top-edge threshold");
        s.Player.Reset(new Vector2(1655, 1568), s.Level.Platforms);
        s.Update(0, Idle);
        Require(s.State == GameState.Playing, "Exactly touching threshold is not defeat");
        s.Update(Step, Idle);
        Require(s.State == GameState.Defeat && s.DefeatReason == DefeatReason.FallenOutOfWorld
            && s.Player.Position.Y > 1568 && s.Player.Position != s.Level.SpawnPosition, "Fall stays at failure position");
    }
    private static void TerminalTransitions()
    {
        var won = new GameSession(DevelopmentLevelFixture.Create()); Win(won);
        Require(!won.ResolveTerminalConditions(true, true, true) && won.State == GameState.Victory, "Victory is stable");
        var lost = new GameSession(DevelopmentLevelFixture.Create()); lost.ResolveTerminalConditions(true, false, false);
        Require(!lost.ResolveTerminalConditions(false, false, true) && lost.State == GameState.Defeat
            && !lost.Relay.IsActivated, "Defeat rejects victory");
    }
    private static readonly Platform[] Floor = { new(new Rectangle(0, 300, 1000, 40)) };
    private static void RelaySeparation()
    {
        var relay = new GoalRelay(new Vector2(300, 140));
        foreach (float x in new[] { 260f, 268f, 276f })
        {
            var p = new Player(new Vector2(x, 236), Floor);
            Require(!relay.HasContact(p.ContactPath, new Vector2(32, 64), 0), "Nearby/decorative/exact-edge touch is not activation");
        }
    }
    private static void FastRelay()
    {
        var relay = new GoalRelay(new Vector2(300, 140));
        var p = new Player(new Vector2(240, 236), Floor);
        p.Update(0.16f, new KeyboardState(Keys.LeftShift), Floor, 1000, new Vector2(120, 236));
        Require(p.Position.X > relay.ActivationBounds.Right, "Fixture must finish past activation region");
        Require(relay.HasContact(p.ContactPath, new Vector2(32, 64), 0.16f), "Resolved dash crossing activates");
    }
    private static void ObstructedRelay()
    {
        var solids = new[] { Floor[0], new Platform(new Rectangle(200, 100, 8, 200)) };
        var p = new Player(new Vector2(120, 236), solids);
        var relay = new GoalRelay(new Vector2(300, 140));
        p.Update(0.16f, new KeyboardState(Keys.LeftShift), solids, 1000, new Vector2(120, 236));
        Require(p.Position.X == 168 && !relay.HasContact(p.ContactPath, new Vector2(32, 64), 0.16f),
            "Wall-blocked intended dash cannot activate relay behind it");
    }
    private static void Priority()
    {
        foreach (var condition in new[] { (true, false), (false, true), (true, true) })
        {
            var s = new GameSession(DevelopmentLevelFixture.Create());
            Require(s.ResolveTerminalConditions(condition.Item1, condition.Item2, true), "One accepted transition");
            Require(s.State == GameState.Defeat && !s.Relay.IsActivated, "Defeat takes priority over relay");
            Require(s.DefeatReason == (condition.Item1 ? DefeatReason.DroneContact : DefeatReason.FallenOutOfWorld),
                "Drone contact takes priority over falling when both are detected");
        }
    }
    private static void Timer()
    {
        foreach (int rate in new[] { 30, 60, 120 })
        {
            var s = new GameSession(DevelopmentLevelFixture.Create());
            for (int i = 0; i < rate * 2; i++) s.Update(1f / rate, Idle);
            Near(s.ElapsedSeconds, 2, "Two seconds of simulation");
            s.ResolveTerminalConditions(false, true, false);
            double elapsed = s.ElapsedSeconds;
            s.Update(2, Idle); Near(s.ElapsedSeconds, elapsed, "Defeat freezes time");
            s.RestartLevel(); Win(s); elapsed = s.ElapsedSeconds;
            s.Update(2, Idle); Near(s.ElapsedSeconds, elapsed, "Victory freezes time");
        }
    }
    private static void RestartPosition()
    {
        var s = new GameSession(DevelopmentLevelFixture.Create());
        s.Update(0.1f, new KeyboardState(Keys.D, Keys.LeftShift));
        Require(s.Player.Position.X > 120, "Fixture needs real displacement");
        s.RestartLevel();
        Require(s.Player.Position == new Vector2(120, 1056)
            && s.Player.PreviousPosition == new Vector2(120, 1056), "Restart must restore exact player spawn");
    }
    private static void ComprehensiveReset()
    {
        var s = new GameSession(DevelopmentLevelFixture.Create());
        s.Update(0.1f, new KeyboardState(Keys.D, Keys.LeftShift));
        Require(s.Player.IsDashing && s.Trails.Count > 0, "Live dash and effects fixture");
        s.Camera.Reset(new Vector2(6500, 500)); s.Camera.Update(Step, new Vector2(6500, 500), 1500, new Vector2(32, 64));
        s.Contacts.Update(Step, s.Level.Drones[0].Position, s.Level.Drones[0].Position, new Vector2(32, 64), s.Level.Drones);
        s.ResolveTerminalConditions(false, false, true);
        s.RestartLevel(new KeyboardState(Keys.R, Keys.Space, Keys.LeftShift));
        Require(s.State == GameState.Playing && s.DefeatReason == DefeatReason.None && s.ElapsedSeconds == 0
            && s.FinalSeconds is null && s.AttemptNumber == 2 && !s.Relay.IsActivated, "Session and relay reset");
        Require(s.Player.Position == new Vector2(120, 1056) && s.Player.Velocity == Vector2.Zero
            && s.Player.IsGrounded && !s.Player.IsDashing && s.Player.DashRemainingSeconds == 0
            && s.Player.CooldownRemainingSeconds == 0 && s.Player.AirDashesRemaining == 1
            && s.Player.FacingDirection == 1 && s.Player.DashDirection == 1, "All player state reset");
        Require(s.Camera.Position == new Vector2(0, 692) && s.Camera.LookAhead == 0
            && s.Camera.TargetLookAhead == 0 && s.Camera.BaseFollowTarget == s.Camera.Position, "Immediate camera reset");
        Require(s.Trails.Count == 0 && !s.Contacts.HasContactThisUpdate && s.Contacts.IndicatorRemainingSeconds == 0
            && s.Player.ContactPath.Count == 1, "Clear effects and contact traces");
        for (int i = 0; i < 3; i++)
            Require(s.Level.Drones[i].Position == DevelopmentLevelFixture.Definition.Drones[i].Position
                && s.Level.Drones[i].Direction == DevelopmentLevelFixture.Definition.Drones[i].Direction
                && s.Contacts.GetState(i) == default, "Drone and contact state reset");
    }
    private static void RestartStates()
    {
        foreach (GameState state in Enum.GetValues<GameState>())
        {
            var s = new GameSession(DevelopmentLevelFixture.Create());
            if (state == GameState.Victory) Win(s);
            if (state == GameState.Defeat) s.ResolveTerminalConditions(true, false, false);
            s.Update(Step, new KeyboardState(Keys.R));
            Require(s.State == GameState.Playing && s.AttemptNumber == 2 && s.ElapsedSeconds == 0, "R restarts each state exactly once");
        }
    }
    private static void HeldInput()
    {
        var s = new GameSession(DevelopmentLevelFixture.Create());
        var held = new KeyboardState(Keys.R, Keys.Space, Keys.LeftShift);
        for (int i = 0; i < 120; i++) s.Update(Step, held);
        Require(s.AttemptNumber == 2 && s.Player.IsGrounded && !s.Player.IsDashing, "Held R/Space/Shift cannot repeat");
        s.Update(Step, Idle); s.Update(Step, new KeyboardState(Keys.Space));
        Require(!s.Player.IsGrounded && s.Player.Velocity.Y < 0, "Released jump can activate again");
    }
    private static void Freeze()
    {
        foreach (bool victory in new[] { false, true })
        {
            var s = new GameSession(DevelopmentLevelFixture.Create());
            s.Update(0.03f, new KeyboardState(Keys.LeftShift));
            s.ResolveTerminalConditions(!victory, false, victory);
            var position = s.Player.Position; var camera = s.Camera.Position; var drone = s.Level.Drones[0].Position;
            float dash = s.Player.DashRemainingSeconds, opacity = s.Trails.GetOpacity(0);
            double time = s.ElapsedSeconds;
            for (int i = 0; i < 120; i++) s.Update(Step, new KeyboardState(Keys.A, Keys.Space, Keys.LeftShift));
            Require(s.Player.Position == position && s.Level.Drones[0].Position == drone && s.Camera.Position == camera
                && s.Player.DashRemainingSeconds == dash && s.ElapsedSeconds == time
                && s.Trails.GetOpacity(0) == opacity, "Actual coordinator freezes movement, timers, camera and effects");
        }
    }
    private static void Repeated()
    {
        var s = new GameSession(DevelopmentLevelFixture.Create()); var player = s.Player; var level = s.Level; var relay = s.Relay;
        var drones = s.Level.Drones.ToArray();
        for (int i = 0; i < 100; i++)
        {
            s.Update(Step, new KeyboardState(Keys.D));
            s.ResolveTerminalConditions(true, false, true);
            s.RestartLevel();
            s.Update(Step, Idle);
            Require(s.State == GameState.Playing && s.AttemptNumber == i + 2 && s.Level.Drones.Count == 3
                && ReferenceEquals(player, s.Player) && ReferenceEquals(level, s.Level) && ReferenceEquals(relay, s.Relay),
                "No duplicated entities or stale defeat across attempts");
            for (int j = 0; j < 3; j++) Require(ReferenceEquals(drones[j], s.Level.Drones[j]), "Stable drone identity");
        }
    }
    private static void Presentation()
    {
        Require(GameplayHud.FormatTime(134.38, true) == "02:14.380", "Precise time format");
        Require(GameplayHud.FormatTime(65, false) == "01:05", "HUD time format");
        var s = new GameSession(DevelopmentLevelFixture.Create()); Require(s.ShowObjectiveHint, "Introduction initially visible");
        s.Update(5, Idle); Require(!s.ShowObjectiveHint, "Hint ends after five simulated seconds");
        s.RestartLevel(); Require(s.ShowObjectiveHint, "Hint returns for new attempt");
    }
}
