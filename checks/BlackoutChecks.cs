using Crynxsoft.Camera;
using Crynxsoft.Core;
using Crynxsoft.Entities;
using Crynxsoft.Physics;
using Crynxsoft.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

internal static class BlackoutChecks
{
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    public static int Run(string[] args)
    {
        var cases = new (string Name, Action Run)[]
        {
            ("Blackout default structural validation and safe spawn",Structure),
            ("Invalid level definitions are rejected meaningfully",InvalidDefinitions),
            ("Intentional solid intersections are diagnostic warnings",Intersections),
            ("Seven independent patrols remain supported",Patrols),
            ("Every mandatory crossing lands and stops at supported rates",Crossings),
            ("Far-coordinate collision and final camera clamps",FarCoordinates),
            ("Final-world defeat victory and authoritative restart",SessionLoop),
            ("Complete momentum route through seven live patrols",()=>BlackoutRouteChecks.Run(false)),
            ("Complete cautious route through seven live patrols",()=>BlackoutRouteChecks.Run(true))
        };
        string? filter = args.FirstOrDefault(x => x.StartsWith("--filter="))?[9..];
        int passed = 0, failed = 0, skipped = 0;
        foreach (var test in cases)
        {
            if (filter is not null && !test.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)) { skipped++; continue; }
            try { test.Run(); Console.WriteLine("PASS: " + test.Name); passed++; }
            catch (Exception e) { Console.WriteLine($"FAIL: {test.Name}: {e.Message}"); failed++; }
        }
        Console.WriteLine($"Blackout cases: {passed} passed, {failed} failed, {skipped} not executed.");
        return failed == 0 && passed > 0 ? 0 : 1;
    }
    private static void Structure()
    {
        var level = new Level(); var d = level.Definition;
        var result = LevelValidator.Validate(d);
        Require(d.Name == "BLACKOUT DISTRICT" && level.Width == 21000 && level.Height == 1800, "Default final world identity");
        Require(result.IsValid && result.Warnings.Count == 0, string.Join(" ", result.Errors.Concat(result.Warnings)));
        Require(level.Platforms.Count == 27 && level.Drones.Count == 7 && d.Sections.Count == 6, "Approved configuration counts");
        Require(level.SpawnPosition == new Vector2(120, 1056) && level.DefeatThresholdY == 1928, "Final spawn/threshold");
        Require(level.Relay.Bounds == new Rectangle(20744, 960, 96, 160), "Final relay placement");
        Require(level.Relay.ActivationBounds == new Rectangle(20752, 980, 80, 120), "Final activation bounds");
        var s = new GameSession(); s.Update(0, new KeyboardState());
        Require(s.State == GameState.Playing && !s.Contacts.HasContactThisUpdate && !s.Relay.IsActivated, "Safe default attempt");
        Require(d.Sections.Select(x => x.Difficulty).SequenceEqual(new[] { 1, 2, 3, 4, 5, 1 }), "Intended progression metadata");
    }
    private static LevelDefinition Changed(int? width = null, Vector2? spawn = null, Vector2? relay = null,
        IEnumerable<PlatformDefinition>? platforms = null, IEnumerable<DroneDefinition>? drones = null)
    {
        var d = BlackoutDistrict.Definition;
        return new(d.Name, width ?? d.Width, d.Height, spawn ?? d.Spawn, relay ?? d.RelayPosition,
            platforms ?? d.Platforms, drones ?? d.Drones, d.Sections, d.Route);
    }
    private static void InvalidDefinitions()
    {
        var d = BlackoutDistrict.Definition;
        var bad = new[]
        {
            Changed(width:0),Changed(spawn:new Vector2(-1,1056)),Changed(spawn:new Vector2(120,1100)),
            Changed(spawn:new Vector2(4790,896)),Changed(relay:new Vector2(20950,960)),
            Changed(platforms:d.Platforms.Select((p,i)=>i==0?p with {Bounds=new Rectangle(0,1120,0,80)}:p)),
            Changed(platforms:d.Platforms.Append(d.Platforms[0] with {Id="DUP"})),
            Changed(drones:d.Drones.Select((v,i)=>i==0?v with {MinX=v.MaxX+1}:v)),
            Changed(drones:d.Drones.Select((v,i)=>i==0?v with {MaxX=5100}:v))
        };
        foreach (var candidate in bad) Require(!LevelValidator.Validate(candidate).IsValid, "Validator must reject invalid production-derived fixture");
    }
    private static void Intersections()
    {
        var d = BlackoutDistrict.Definition;
        var candidate = Changed(platforms: d.Platforms.Append(new PlatformDefinition("INTERSECTION", new Rectangle(100, 1180, 100, 80))));
        var result = LevelValidator.Validate(candidate);
        Require(result.IsValid && result.Warnings.Count > 0, "Review intersections without rejecting all intentional overlap");
    }
    private static void Patrols()
    {
        var level = new Level(); var original = level.Drones.ToArray(); var starts = original.Select(d => d.Position).ToArray();
        var movement = new float[original.Length]; var reversals = new bool[original.Length];
        for (int frame = 0; frame < 3600; frame++)
        {
            for (int i = 0; i < original.Length; i++)
            {
                var d = original[i]; var before = d.Position; int direction = d.Direction;
                d.Update(1f / 60, level.Platforms);
                movement[i] += MathF.Abs(d.Position.X - before.X);
                reversals[i] |= direction != d.Direction;
                Require(d.Position.X >= d.PatrolMinX - 0.01f && d.Position.X <= d.PatrolMaxX + 0.01f, "Patrol bounds");
                Require(!CollisionSystem.OverlapsSolid(d.Position, d.Width, d.Height, level.Platforms)
                    && CollisionSystem.TryGetSupportSpan(d.Position, d.Width, d.Height, 4, 0.1f, level.Platforms, out _, out _, out _), "Whole patrol supported/clear");
            }
        }
        for (int i = 0; i < original.Length; i++) Require(movement[i] > 300 && reversals[i], "Each real drone moves and reverses");
        level.ResetDrones();
        for (int i = 0; i < original.Length; i++) Require(ReferenceEquals(original[i], level.Drones[i]) && level.Drones[i].Position == starts[i], "Stable reset identities");
    }
    private static void Crossings()
    {
        var level = new Level(); float smallestStopRoom = float.MaxValue;
        foreach (int rate in new[] { 30, 60, 120 })
            foreach (var link in level.Definition.Route)
                foreach (int launchOffset in new[] { -12, 0, 12 })
                    foreach (int timingOffset in link.Dash ? new[] { -1, 0, 1 } : new[] { 0 })
                    {
                        Rectangle from = level.Definition.Platform(link.FromId), to = level.Definition.Platform(link.ToId);
                        int gap = to.Left - from.Right;
                        if (gap <= 0) continue;
                        int speed = to.Top > from.Top ? 360 : 720;
                        int warmup = (int)Math.Round(speed / 2400f * rate);
                        float warmSeconds = warmup / (float)rate;
                        float approach = 1200 * warmSeconds * warmSeconds;
                        Vector2 start = new(from.Right - 60 - approach + launchOffset, from.Top - 64);
                        var p = new Player(start, level.Platforms);
                        var camera = new Camera2D(level.Bounds, 1280, 720); camera.Reset(p.Center);
                        for (int i = 0; i < warmup; i++)
                        {
                            p.Update(1f / rate, new KeyboardState(Keys.D), level.Platforms, level.Width, level.SpawnPosition);
                            camera.Update(1f / rate, p.Center, p.Velocity.X, new Vector2(32, 64));
                        }
                        Vector2 visibleTarget = camera.WorldToScreen(new Vector2(to.Left, to.Top));
                        Require(visibleTarget.X >= 0 && visibleTarget.X < 1280 && visibleTarget.Y >= 0 && visibleTarget.Y < 720,
                            $"{link.FromId}->{link.ToId} landing must be visible before takeoff at {rate}Hz: {visibleTarget}");
                        bool landed = false;
                        for (int frame = 0; frame < rate * 3; frame++)
                        {
                            var keys = new List<Keys>();
                            if (to.Top <= from.Top || p.Velocity.X < speed) keys.Add(Keys.D);
                            if (frame == 0) keys.Add(Keys.Space);
                            if (link.Dash && frame == (int)Math.Round(rate / 3d) + timingOffset) keys.Add(Keys.LeftShift);
                            p.Update(1f / rate, new KeyboardState(keys.ToArray()), level.Platforms, level.Width, level.SpawnPosition);
                            if (frame > 0 && p.IsGrounded)
                            {
                                Require(MathF.Abs(p.Position.Y + 64 - to.Top) < 0.02f && p.Position.X >= to.Left - 0.02f
                                    && p.Position.X + 32 <= to.Right + 0.02f, $"{link.FromId}->{link.ToId} landing at {rate}Hz: {p.Position}");
                                landed = true; break;
                            }
                        }
                        Require(landed, $"{link.FromId}->{link.ToId} must land at {rate}Hz");
                        for (int i = 0; i < rate && p.Velocity.X != 0; i++)
                            p.Update(1f / rate, new KeyboardState(), level.Platforms, level.Width, level.SpawnPosition);
                        Require(p.IsGrounded && p.Position.X >= to.Left - 0.02f && p.Position.X + 32 <= to.Right + 0.02f,
                            $"{link.FromId}->{link.ToId} needs safe braking room at {rate}Hz: {p.Position}");
                        smallestStopRoom = MathF.Min(smallestStopRoom, to.Right - p.Position.X - 32);
                    }
        Console.WriteLine($"FINAL CROSSINGS: all positive-gap route links landed/stopped at 30/60/120Hz, launch +/-12px and dash +/-1 update; minimum forward room after stopping={smallestStopRoom:F2}px.");
    }
    private static void FarCoordinates()
    {
        var level = new Level(); var velocity = new Vector2(1500, 0);
        var solids = new[] { new Platform(new Rectangle(20000, 900, 8, 220)) };
        Vector2 position = CollisionSystem.MoveHorizontal(new Vector2(19800, 1056), ref velocity, 32, 64, 0.16f, level.Width, solids);
        Require(position.X == 19968 && velocity.X == 0, "Far-coordinate thin wall");
        var camera = new Camera2D(level.Bounds, 1280, 720); camera.Reset(new Vector2(20984, 1768));
        Require(camera.Position == new Vector2(19720, 1080), "Final world camera limits");
    }
    private static void SessionLoop()
    {
        var s = new GameSession(); var player = s.Player; var drones = s.Level.Drones.ToArray(); var relay = s.Relay;
        s.Player.Reset(new Vector2(8050, 1928), s.Level.Platforms);
        s.Update(0, new KeyboardState()); Require(s.State == GameState.Playing, "Threshold touch not defeat");
        s.Update(1f / 60, new KeyboardState());
        Require(s.State == GameState.Defeat && s.DefeatReason == DefeatReason.FallenOutOfWorld && s.Player.Position.Y > 1928, "Final level falling defeat");
        s.Update(1f / 60, new KeyboardState(Keys.R));
        Require(s.Player.Position == new Vector2(120, 1056) && s.Camera.Position == new Vector2(0, 692) && s.AttemptNumber == 2, "Final-world R restart");
        var d = s.Level.Drones[0];
        s.Player.Reset(new Vector2(d.Position.X, d.Position.Y + d.Height - 64), s.Level.Platforms);
        s.Update(1f / 60, new KeyboardState());
        Require(s.State == GameState.Defeat && s.DefeatReason == DefeatReason.DroneContact, "Final-world real contact defeat");
        s.RestartLevel();
        s.Player.Reset(new Vector2(20740, 1056), s.Level.Platforms); s.Update(1f / 60, new KeyboardState());
        Require(s.State == GameState.Victory && s.Relay.IsActivated, "Final relay wins");
        s.RestartLevel();
        Require(ReferenceEquals(player, s.Player) && ReferenceEquals(relay, s.Relay) && !s.Relay.IsActivated
            && s.ElapsedSeconds == 0 && s.FinalSeconds is null && s.Trails.Count == 0 && !s.Contacts.HasContactThisUpdate, "Final restart state");
        for (int i = 0; i < drones.Length; i++) Require(ReferenceEquals(drones[i], s.Level.Drones[i])
            && drones[i].Position == s.Level.Definition.Drones[i].Position, "All seven original drones reset");
    }
}
