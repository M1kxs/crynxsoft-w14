using Crynxsoft.Core;
using Crynxsoft.Physics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Crynxsoft.Entities;

public sealed class GoalRelay
{
    private readonly MotionPath _stationaryPath = new();
    public Rectangle Bounds { get; }
    public Rectangle ActivationBounds { get; }
    public bool IsActivated { get; private set; }

    public GoalRelay(Vector2 position)
    {
        if (!float.IsFinite(position.X) || !float.IsFinite(position.Y))
            throw new ArgumentOutOfRangeException(nameof(position));
        Bounds = new Rectangle((int)position.X, (int)position.Y, Tuning.GoalRelayWidth, Tuning.GoalRelayHeight);
        ActivationBounds = new Rectangle(Bounds.Center.X - Tuning.GoalRelayActivationWidth / 2,
            Bounds.Center.Y - Tuning.GoalRelayActivationHeight / 2,
            Tuning.GoalRelayActivationWidth, Tuning.GoalRelayActivationHeight);
        _stationaryPath.Reset(new Vector2(ActivationBounds.X, ActivationBounds.Y));
    }

    public bool HasContact(MotionPath playerPath, Vector2 playerSize, float seconds) =>
        !IsActivated && DroneContactSystem.HasContact(playerPath, playerSize, _stationaryPath,
            new Vector2(ActivationBounds.Width, ActivationBounds.Height), seconds);

    public bool Activate()
    {
        if (IsActivated) return false;
        IsActivated = true;
        return true;
    }

    public void Reset() => IsActivated = false;

    public void Draw(SpriteBatch batch, Texture2D pixel)
    {
        Color accent = IsActivated ? Tuning.RelayActivatedColor : Color.Cyan;
        batch.Draw(pixel, Bounds, Color.SlateGray);
        batch.Draw(pixel, new Rectangle(Bounds.X + Tuning.RelayFrameInset, Bounds.Y + Tuning.RelayFrameInset,
            Bounds.Width - Tuning.RelayFrameInset * 2, Bounds.Height - Tuning.RelayFrameInset * 2), Tuning.UiPanelColor);
        batch.Draw(pixel, ActivationBounds, accent * Tuning.RelayColumnOpacity);
        int cx = Bounds.Center.X, cy = Bounds.Center.Y, s = Tuning.RelaySymbolUnit;
        // Stepped lightning motif made with the shared pixel.
        batch.Draw(pixel, new Rectangle(cx, cy - s * 3, s, s * 3), accent);
        batch.Draw(pixel, new Rectangle(cx - s, cy - s, s * 3, s), accent);
        batch.Draw(pixel, new Rectangle(cx - s, cy, s, s * 3), accent);
        batch.Draw(pixel, new Rectangle(Bounds.X, Bounds.Bottom - Tuning.SurfaceAccentHeight,
            Bounds.Width, Tuning.SurfaceAccentHeight), accent);
    }
}
