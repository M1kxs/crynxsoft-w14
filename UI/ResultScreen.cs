using Crynxsoft.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Crynxsoft.UI;

public sealed class ResultScreen
{
    private int _lastAttempt;
    private double? _lastFinal;
    private string _time = "", _attempt = "";
    public void Draw(SpriteBatch batch, Texture2D pixel, GameSession session)
    {
        if (session.State == GameState.Playing) return;
        bool victory = session.State == GameState.Victory;
        Color accent = victory ? Color.Cyan : Color.LightCoral;
        if (_lastAttempt != session.AttemptNumber || _lastFinal != session.FinalSeconds)
        {
            _lastAttempt = session.AttemptNumber; _lastFinal = session.FinalSeconds;
            _time = GameplayHud.FormatTime(session.FinalSeconds ?? 0, true);
            _attempt = $"ATTEMPT {session.AttemptNumber:00}";
        }
        batch.Draw(pixel, new Rectangle(0, 0, Tuning.WindowWidth, Tuning.WindowHeight), Color.Black * Tuning.ResultOverlayOpacity);
        Rectangle panel = Tuning.ResultPanel;
        batch.Draw(pixel, panel, Tuning.UiPanelColor);
        batch.Draw(pixel, new Rectangle(panel.X, panel.Y, panel.Width, 3), accent);
        Center("CRYNXSOFT", 186, Tuning.UiMutedColor, 3);
        Center(victory ? "MISSION COMPLETE" : "MISSION FAILED", 232, accent, Tuning.UiLargeScale);
        Center(victory ? "EMERGENCY RELAY ACTIVATED." : session.DefeatReason == DefeatReason.DroneContact
            ? "SENTINEL SECURITY CONTACT DETECTED." : "TRAVERSAL ROUTE LOST.", 296, Color.White, 2);
        Center(victory ? "CITY POWER NETWORK STABILIZED." : "RETRY THE TRAVERSAL ROUTE.", 326, Tuning.UiMutedColor, 2);
        Center(victory ? "COMPLETION TIME" : "SURVIVAL TIME", 372, Tuning.UiMutedColor, 2);
        Center(_time, 404, Color.White, Tuning.UiTimeScale);
        Center(_attempt, 456, Tuning.UiMutedColor, 2);
        Center(victory ? "R - RESTART     ESC - EXIT" : "R - RETRY     ESC - EXIT", 512, accent, 2);
        void Center(string text, int y, Color color, int scale) =>
            BitmapFont.Center(batch, pixel, text, panel.Center.X, y, color, scale);
    }
}
