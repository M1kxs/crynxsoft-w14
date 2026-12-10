using System.Diagnostics;
using Crynxsoft;
using Crynxsoft.Core;
using Crynxsoft.Rendering;
using Microsoft.Xna.Framework.Input;

// Test-only scripted recording driver. Uses unmodified Game1 and real production inputs.
// This is a demonstration, not a human playtest or a new-player duration measurement.
internal static class GameplayDemoRunner
{
    public static void Run(string directory)
    {
        var momentum = new List<KeyboardState>();
        int floorPrefix = 0, dronePrefix = 0;
        BlackoutRouteChecks.Run(false, (keys, session) =>
        {
            momentum.Add(keys);
            var p = session.Player;
            if (floorPrefix == 0 && p.IsGrounded && p.Position.X > 610 && p.Position.X < 700 && p.Position.Y == 1056)
                floorPrefix = momentum.Count;
            if (dronePrefix == 0 && p.IsGrounded && p.Position.X > 4600 && p.Position.X < 4700)
                dronePrefix = momentum.Count;
        });
        if (floorPrefix == 0 || dronePrefix == 0) throw new InvalidOperationException("Missing demo prefixes");
        var cautious = new List<KeyboardState>();
        BlackoutRouteChecks.Run(true, (keys, _) => cautious.Add(keys));
        var inputs = new List<KeyboardState>();
        void Hold(int frames) { for (int i = 0; i < frames; i++) inputs.Add(new KeyboardState()); }
        void Restart() { inputs.Add(new KeyboardState(Keys.R)); inputs.Add(new KeyboardState()); }
        void WalkOff(int prefix)
        {
            inputs.AddRange(momentum.Take(prefix));
            for (int i = 0; i < 360; i++) inputs.Add(new KeyboardState(Keys.D));
            Hold(180);
        }
        Hold(300); Restart();
        WalkOff(floorPrefix); Restart();
        WalkOff(dronePrefix); Restart();
        inputs.AddRange(cautious);
        Hold(600);
        // Keep the real result visible long enough to finish the continuous capture.
        while (inputs.Count < 8400) inputs.Add(new KeyboardState());

        var verify = new GameSession();
        bool fall = false, enemy = false, victory = false;
        var transitions = new List<string>();
        GameState prior = verify.State;
        int attempt = verify.AttemptNumber;
        for (int i = 0; i < inputs.Count; i++)
        {
            verify.Update(1f / 60, inputs[i]);
            fall |= verify.DefeatReason == DefeatReason.FallenOutOfWorld;
            enemy |= verify.DefeatReason == DefeatReason.DroneContact;
            victory |= verify.State == GameState.Victory;
            if (verify.State != prior || verify.AttemptNumber != attempt)
                transitions.Add($"{i / 60d:F3}s: {verify.State}, {verify.DefeatReason}, attempt {verify.AttemptNumber}");
            prior = verify.State; attempt = verify.AttemptNumber;
        }
        if (!fall || !enemy || !victory || verify.State != GameState.Victory || verify.AttemptNumber != 4)
            throw new InvalidOperationException("Demo must reach both defeats, restart and finish with victory");
        Directory.CreateDirectory(directory);
        File.WriteAllLines(Path.Combine(directory, "demo-timeline.txt"), transitions);
        File.WriteAllLines(Path.Combine(directory, "recorded-inputs.txt"),
            inputs.Select(keys => string.Join(',', keys.GetPressedKeys())));
        using var game = new Game1(new VisualReview(inputs, directory));
        game.IsFixedTimeStep = true;
        game.TargetElapsedTime = TimeSpan.FromSeconds(1d / 60);
        var clock = Stopwatch.StartNew();
        game.Run();
        File.WriteAllText(Path.Combine(directory, "demo-provenance.txt"),
            $"Scripted demonstration through actual Game1. {inputs.Count} inputs at 60 updates/sec.\n" +
            $"Prescribed simulation duration {inputs.Count / 60d:F3}s; actual game.Run wall time {clock.Elapsed.TotalSeconds:F3}s.\n" +
            "Normal-speed fixed timestep; no teleport, outcome injection, video retiming or edited gameplay cuts.\n" +
            "This is not human playtesting or evidence of new-player completion time.\n");
    }
}
