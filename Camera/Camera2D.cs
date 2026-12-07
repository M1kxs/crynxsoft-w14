using Crynxsoft.Core;
using Microsoft.Xna.Framework;

namespace Crynxsoft.Camera;

/// <summary>Translation-only camera. Position is the top-left visible world coordinate.</summary>
public sealed class Camera2D
{
    public Rectangle WorldBounds { get; }
    public int ViewportWidth { get; }
    public int ViewportHeight { get; }
    public Vector2 Position { get; private set; }
    public Vector2 BaseFollowTarget { get; private set; }
    public float LookAhead { get; private set; }
    public float TargetLookAhead { get; private set; }
    public Vector2 Anchor => new(ViewportWidth * Tuning.CameraHorizontalAnchor,
        ViewportHeight * Tuning.CameraVerticalAnchor);
    public Matrix TransformMatrix => Matrix.CreateTranslation(new Vector3(-Position, 0f));
    public Rectangle VisibleWorldBounds => new((int)MathF.Floor(Position.X), (int)MathF.Floor(Position.Y),
        (int)MathF.Ceiling(Position.X + ViewportWidth) - (int)MathF.Floor(Position.X),
        (int)MathF.Ceiling(Position.Y + ViewportHeight) - (int)MathF.Floor(Position.Y));

    public Camera2D(Rectangle worldBounds, int viewportWidth, int viewportHeight)
    {
        if (worldBounds.Width <= 0 || worldBounds.Height <= 0)
            throw new ArgumentOutOfRangeException(nameof(worldBounds));
        if (viewportWidth <= 0 || viewportHeight <= 0)
            throw new ArgumentOutOfRangeException(nameof(viewportWidth));
        WorldBounds = worldBounds;
        ViewportWidth = viewportWidth;
        ViewportHeight = viewportHeight;
        Position = BaseFollowTarget = new Vector2(worldBounds.Left, worldBounds.Top);
    }

    public void Reset(Vector2 playerCenter)
    {
        BaseFollowTarget = ClampToWorld(playerCenter - Anchor);
        Position = BaseFollowTarget;
        LookAhead = TargetLookAhead = 0f;
    }

    public void Update(float deltaSeconds, Vector2 playerCenter, float velocityX, Vector2 playerSize)
    {
        if (!float.IsFinite(deltaSeconds) || deltaSeconds < 0f)
            throw new ArgumentOutOfRangeException(nameof(deltaSeconds));

        Vector2 baseTarget = BaseFollowTarget;
        Vector2 offset = playerCenter - (baseTarget + Anchor);
        float halfWidth = Tuning.CameraDeadZoneWidth * 0.5f;
        float halfHeight = Tuning.CameraDeadZoneHeight * 0.5f;
        if (offset.X > halfWidth) baseTarget.X += offset.X - halfWidth;
        else if (offset.X < -halfWidth) baseTarget.X += offset.X + halfWidth;
        if (offset.Y > halfHeight) baseTarget.Y += offset.Y - halfHeight;
        else if (offset.Y < -halfHeight) baseTarget.Y += offset.Y + halfHeight;
        // The persistent target uses its own dead zone, never feedback from smoothed Position.
        BaseFollowTarget = ClampToWorld(baseTarget);

        TargetLookAhead = MathF.Abs(velocityX) < Tuning.CameraLookAheadMinSpeed ? 0f
            : Math.Clamp(velocityX * Tuning.CameraLookAheadTime,
                -Tuning.CameraLookAheadMax, Tuning.CameraLookAheadMax);
        LookAhead = MathHelper.Lerp(LookAhead, TargetLookAhead,
            1f - MathF.Exp(-Tuning.CameraLookAheadSharpness * deltaSeconds));
        Vector2 target = ClampToWorld(BaseFollowTarget + new Vector2(LookAhead, 0f));
        Vector2 smoothed = new(
            MathHelper.Lerp(Position.X, target.X, 1f - MathF.Exp(-Tuning.CameraFollowSharpnessX * deltaSeconds)),
            MathHelper.Lerp(Position.Y, target.Y, 1f - MathF.Exp(-Tuning.CameraFollowSharpnessY * deltaSeconds)));
        Position = ClampToWorld(KeepPlayerVisible(smoothed, playerCenter, playerSize));
    }

    private Vector2 ClampToWorld(Vector2 position)
    {
        float maximumX = MathF.Max(WorldBounds.Left, WorldBounds.Right - ViewportWidth);
        float maximumY = MathF.Max(WorldBounds.Top, WorldBounds.Bottom - ViewportHeight);
        return new Vector2(Math.Clamp(position.X, WorldBounds.Left, maximumX),
            Math.Clamp(position.Y, WorldBounds.Top, maximumY));
    }

    private Vector2 KeepPlayerVisible(Vector2 position, Vector2 center, Vector2 size)
    {
        Vector2 halfSize = size * 0.5f;
        float marginX = MathF.Min(Tuning.CameraSafeMarginX, MathF.Max(0f, (ViewportWidth - size.X) * 0.5f));
        float marginY = MathF.Min(Tuning.CameraSafeMarginY, MathF.Max(0f, (ViewportHeight - size.Y) * 0.5f));
        if (size.X <= ViewportWidth)
        {
            position.X = MathF.Max(position.X, center.X + halfSize.X - ViewportWidth + marginX);
            position.X = MathF.Min(position.X, center.X - halfSize.X - marginX);
        }
        if (size.Y <= ViewportHeight)
        {
            position.Y = MathF.Max(position.Y, center.Y + halfSize.Y - ViewportHeight + marginY);
            position.Y = MathF.Min(position.Y, center.Y - halfSize.Y - marginY);
        }
        // At world edges safe margins may be impossible; world bounds take precedence.
        return position;
    }

    public Vector2 WorldToScreen(Vector2 worldPosition) => worldPosition - Position;
    public Vector2 ScreenToWorld(Vector2 screenPosition) => screenPosition + Position;
}
