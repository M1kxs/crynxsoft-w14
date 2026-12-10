using Crynxsoft.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Crynxsoft.UI;

public sealed class IllustratedHud
{
    private readonly SpriteFont _font;
    private long _lastSecond = -1;
    private string _time = "00:00";
    private int _attempt = -1;
    private string _attemptText = "";
    private double? _lastFinal;
    private string _finalTime = "";
    private static readonly Color Muted = new(172, 190, 207);
    private static readonly Color Cyan = new(67, 210, 232);

    public IllustratedHud(SpriteFont font) => _font = font;

    public void Draw(SpriteBatch batch, Texture2D pixel, GameSession session, bool reduced)
    {
        if (_lastSecond != (long)session.ElapsedSeconds)
        {
            _lastSecond = (long)session.ElapsedSeconds;
            _time = GameplayHud.FormatTime(session.ElapsedSeconds, false);
        }
        if (_attempt != session.AttemptNumber)
        {
            _attempt = session.AttemptNumber;
            _attemptText = $"ATTEMPT {_attempt:00}";
        }
        batch.Begin(samplerState: SamplerState.LinearClamp);
        Panel(24, 24, 338, 83);
        Text("CRYNXSOFT", 38, 30, Color.White, 0.9f);
        Text("BLACKOUT DISTRICT", 38, 62, Muted, 0.55f);
        Panel(1062, 24, 194, 83);
        Text(_time, 1078, 28, Color.White, 1.05f);
        Text(_attemptText, 1078, 65, Muted, 0.5f);
        Text("REACH THE EMERGENCY ENERGY RELAY", 38, 116, Color.White, 0.5f);
        Panel(24, 662, 800, 34);
        Text("A/D  MOVE     SPACE  JUMP     SHIFT  DASH     R  RESTART     ESC  EXIT", 36, 669, Muted, 0.47f);
        Panel(996, 662, 260, 34);
        string dash = session.Player.IsDashing ? "DASH ACTIVE"
            : session.Player.CooldownRemainingSeconds > 0 ? "DASH RECHARGING"
            : session.Player.AirDashesRemaining == 0 && !session.Player.IsGrounded ? "AIR DASH USED" : "DASH READY";
        Text(dash, 1012, 669, Cyan, 0.5f);
        Text(reduced ? "F2  REDUCED EFFECTS" : "F2  FULL EFFECTS", 1012, 635, Muted, 0.4f);
        if (session.ShowObjectiveHint)
        {
            Panel(392, 156, 496, 68);
            Center("EMERGENCY PROTOCOL", 164, Cyan, 0.65f);
            Center("Avoid Sentinel contact. Falling ends the attempt.", 195, Color.White, 0.5f);
        }
        if (session.State != GameState.Playing)
        {
            bool won = session.State == GameState.Victory;
            Color accent = won ? Cyan : new Color(255, 83, 109);
            batch.Draw(pixel, new Rectangle(0, 0, 1280, 720), Color.Black * 0.68f);
            Panel(336, 184, 608, 352);
            batch.Draw(pixel, new Rectangle(336, 184, 608, 2), accent);
            Center("CRYNXSOFT", 208, Muted, 0.6f);
            Center(won ? "MISSION COMPLETE" : "MISSION FAILED", 247, accent, 1.25f);
            string reason = won ? "Emergency relay activated. City power stabilized."
                : session.DefeatReason == DefeatReason.DroneContact ? "Sentinel security contact detected."
                : "Traversal route lost.";
            Center(reason, 306, Color.White, 0.58f);
            Center(won ? "COMPLETION TIME" : "SURVIVAL TIME", 356, Muted, 0.47f);
            if (_lastFinal != session.FinalSeconds)
            {
                _lastFinal = session.FinalSeconds;
                _finalTime = GameplayHud.FormatTime(session.FinalSeconds ?? 0, true);
            }
            Center(_finalTime, 382, Color.White, 1.4f);
            Center(_attemptText, 440, Muted, 0.5f);
            Center("R  RESTART                         ESC  EXIT", 491, accent, 0.55f);
        }
        batch.End();

        void Panel(int x, int y, int width, int height) =>
            batch.Draw(pixel, new Rectangle(x, y, width, height), new Color(8, 17, 29) * 0.86f);
        void Text(string value, int x, int y, Color colour, float scale) =>
            batch.DrawString(_font, value, new Vector2(x, y), colour, 0, Vector2.Zero, scale, SpriteEffects.None, 0);
        void Center(string value, int y, Color colour, float scale) =>
            batch.DrawString(_font, value, new Vector2(640 - _font.MeasureString(value).X * scale * 0.5f, y),
                colour, 0, Vector2.Zero, scale, SpriteEffects.None, 0);
    }
}
