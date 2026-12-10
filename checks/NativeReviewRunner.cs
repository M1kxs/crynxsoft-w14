using Crynxsoft;
using Crynxsoft.Core;
using Crynxsoft.Rendering;
using Microsoft.Xna.Framework.Input;

internal static class NativeReviewRunner
{
    public static void Run(string directory, bool alignment = false)
    {
        var inputs = new List<KeyboardState>();
        int floorPrefix = 0, dronePrefix = 0;
        BlackoutRouteChecks.Run(false, (keys, session) =>
        {
            inputs.Add(keys);
            var player = session.Player;
            if (floorPrefix == 0 && player.IsGrounded && player.Position.X > 610 && player.Position.X < 700
                && player.Position.Y == 1056) floorPrefix = inputs.Count;
            if (dronePrefix == 0 && player.IsGrounded && player.Position.X > 4600 && player.Position.X < 4700)
                dronePrefix = inputs.Count;
        });
        if (floorPrefix == 0 || dronePrefix == 0) throw new InvalidOperationException("Replay observation prefixes unavailable");
        var successful = inputs.ToArray();
        inputs.Add(new KeyboardState(Keys.R)); inputs.Add(new KeyboardState());
        inputs.AddRange(successful.Take(dronePrefix));
        for (int i = 0; i < 360; i++) inputs.Add(new KeyboardState(Keys.D));
        inputs.Add(new KeyboardState(Keys.R)); inputs.Add(new KeyboardState());
        inputs.AddRange(successful.Take(floorPrefix));
        for (int i = 0; i < 360; i++) inputs.Add(new KeyboardState(Keys.D));

        var verify = new GameSession();
        bool victory = false, enemyDefeat = false, fallDefeat = false;
        foreach (var keys in inputs)
        {
            verify.Update(1f / 60, keys);
            victory |= verify.State == GameState.Victory;
            enemyDefeat |= verify.DefeatReason == DefeatReason.DroneContact;
            fallDefeat |= verify.DefeatReason == DefeatReason.FallenOutOfWorld;
        }
        if (!victory || !enemyDefeat || !fallDefeat || verify.AttemptNumber != 3)
            throw new InvalidOperationException("Replay must genuinely reach victory, enemy defeat, falling defeat and two restarts");
        if (alignment)
        {
            inputs = inputs.Take(300).ToList();
            inputs[3] = new KeyboardState(inputs[3].GetPressedKeys().Concat(new[] { Keys.F3, Keys.F4, Keys.F5 }).ToArray());
        }
        Directory.CreateDirectory(directory);
        File.WriteAllLines(Path.Combine(directory, "recorded-inputs.txt"),
            inputs.Select(keys => string.Join(',', keys.GetPressedKeys())));
        using var game = new Game1(new VisualReview(inputs, directory));
        game.Run();
    }
}
