using Crynxsoft.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Crynxsoft.UI;

public sealed class GameplayHud
{
    private long _lastSecond = -1;
    private int _lastAttempt = -1;
    private string _time = "", _attempt = "";

    public static string FormatTime(double seconds, bool precise)
    {
        var value = TimeSpan.FromSeconds(seconds);
        return precise ? $"{(long)value.TotalMinutes:00}:{value.Seconds:00}.{value.Milliseconds:000}"
            : $"{(long)value.TotalMinutes:00}:{value.Seconds:00}";
    }

    public void Draw(SpriteBatch batch, Texture2D pixel, GameSession session)
    {
        long second = (long)session.ElapsedSeconds;
        if (second != _lastSecond) { _lastSecond = second; _time = FormatTime(session.ElapsedSeconds, false); }
        if (_lastAttempt != session.AttemptNumber) { _lastAttempt = session.AttemptNumber; _attempt = $"ATTEMPT {session.AttemptNumber:00}"; }
        batch.Draw(pixel, Tuning.ObjectivePanel, Tuning.UiPanelColor * 0.94f);
        batch.Draw(pixel, Tuning.TimerPanel, Tuning.UiPanelColor * 0.94f);
        batch.Draw(pixel, Tuning.ControlsPanel, Tuning.UiPanelColor * 0.94f);
        int left = Tuning.HudMargin + 12, right = Tuning.TimerPanel.X + 12;
        Text("CRYNXSOFT", left, 36, Color.White, Tuning.UiMediumScale);
        Text(session.Level.Definition.Name == "BLACKOUT DISTRICT" ? "LEVEL 01 - BLACKOUT DISTRICT" : "DEVELOPMENT FIXTURE",
            left, 70, Tuning.UiMutedColor);
        Text("OBJECTIVE", left, 98, Color.Cyan);
        Text("REACH THE EMERGENCY ENERGY RELAY.", left, 126, Tuning.UiMutedColor);
        Text("TIME", right, 36, Tuning.UiMutedColor);
        Text(_time, right, 62, Color.White, Tuning.UiMediumScale);
        Text(_attempt, right, 102, Tuning.UiMutedColor);
        Text("A/D ARROWS MOVE  SPACE JUMP  SHIFT DASH  R RESTART  ESC EXIT", left, Tuning.ControlsPanel.Y + 10, Tuning.UiMutedColor);
        string dash = session.Player.IsDashing ? "DASH ACTIVE"
            : session.Player.CooldownRemainingSeconds > 0 ? "DASH COOLDOWN"
            : !session.Player.IsGrounded && session.Player.AirDashesRemaining == 0 ? "AIR DASH USED" : "DASH READY";
        Text(dash, Tuning.ControlsPanel.Right - BitmapFont.Measure(dash, 2) - 12,
            Tuning.ControlsPanel.Y + 10, Color.Cyan);
        if (session.ShowObjectiveHint)
        {
            batch.Draw(pixel, Tuning.HintPanel, Tuning.UiPanelColor * 0.94f);
            BitmapFont.Center(batch, pixel, "EMERGENCY PROTOCOL", Tuning.HintPanel.Center.X, 186, Color.Cyan, 2);
            BitmapFont.Center(batch, pixel, "AVOID SENTINELS. FALLING ENDS ATTEMPT.", Tuning.HintPanel.Center.X, 220, Color.White, 2);
        }
        void Text(string text, int x, int y, Color color, int scale = Tuning.UiSmallScale) =>
            BitmapFont.Draw(batch, pixel, text, x, y, color, scale);
    }
}
