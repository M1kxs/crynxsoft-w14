using Crynxsoft.Core;
using Crynxsoft.Physics;
using Crynxsoft.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Crynxsoft.Entities;

public enum PatrolAction { Stationary, MoveLeft, MoveRight, Reverse }
public enum PatrolReason { None, PatrolBoundary, Obstacle, PlatformEdge, BothDirectionsBlocked, ZeroSpeed, ZeroRange }

/// <summary>Sentinel-01: current percepts plus explicit condition-action rules; no player tracking.</summary>
public sealed class PatrolDrone
{
    private readonly Vector2 _initialPosition;
    private readonly int _initialDirection;
    private readonly float _worldWidth;

    public Vector2 Position { get; private set; }
    public Vector2 PreviousPosition { get; private set; }
    public MotionPath ContactPath { get; } = new();
    public Vector2 Velocity { get; private set; }
    public int Direction { get; private set; }
    public int Width { get; }
    public int Height { get; }
    public float PatrolMinX { get; }
    public float PatrolMaxX { get; }
    public float MovementSpeed { get; }
    public PatrolAction Action { get; private set; }
    public PatrolReason Reason { get; private set; }
    public Rectangle Bounds => new((int)MathF.Floor(Position.X), (int)MathF.Floor(Position.Y), Width, Height);
    public Rectangle ObstacleProbeBounds => new(Direction > 0 ? Bounds.Right : Bounds.Left - (int)Tuning.DroneObstacleProbeDistance,
        Bounds.Top, (int)Tuning.DroneObstacleProbeDistance, Height);
    public Rectangle SupportProbeBounds => new((int)MathF.Floor(Direction > 0
        ? Position.X + Width + Tuning.DroneEdgeProbeDistance : Position.X - Tuning.DroneEdgeProbeDistance)
        - Tuning.DroneDebugProbeWidth / 2, Bounds.Bottom, Tuning.DroneDebugProbeWidth, (int)Tuning.DroneSupportProbeDepth);

    public PatrolDrone(Vector2 initialPosition, int initialDirection, float patrolMinX, float patrolMaxX,
        IReadOnlyList<Platform> platforms, float worldWidth, float? movementSpeed = null,
        int width = Tuning.DroneWidth, int height = Tuning.DroneHeight)
    {
        ArgumentNullException.ThrowIfNull(platforms);
        float speed = movementSpeed ?? Tuning.DronePatrolSpeed;
        if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(width));
        if (!float.IsFinite(worldWidth) || worldWidth < width) throw new ArgumentOutOfRangeException(nameof(worldWidth));
        if (!float.IsFinite(speed) || speed < 0f) throw new ArgumentOutOfRangeException(nameof(movementSpeed));
        if (initialDirection != -1 && initialDirection != 1) throw new ArgumentOutOfRangeException(nameof(initialDirection));
        if (!float.IsFinite(patrolMinX) || !float.IsFinite(patrolMaxX)
            || patrolMinX < 0f || patrolMaxX > worldWidth - width || patrolMinX > patrolMaxX)
            throw new ArgumentOutOfRangeException(nameof(patrolMinX));
        if (!float.IsFinite(initialPosition.X) || !float.IsFinite(initialPosition.Y)
            || initialPosition.X < patrolMinX || initialPosition.X > patrolMaxX)
            throw new ArgumentOutOfRangeException(nameof(initialPosition));
        if (CollisionSystem.OverlapsSolid(initialPosition, width, height, platforms))
            throw new ArgumentException("Drone spawn intersects solid geometry.", nameof(initialPosition));
        if (!CollisionSystem.TryGetSupportSpan(initialPosition, width, height, Tuning.DroneSupportProbeDepth,
                Tuning.DroneBoundaryTolerance, platforms, out _, out _, out float surfaceY)
            || MathF.Abs(initialPosition.Y + height - surfaceY) > Tuning.CollisionContactTolerance)
            throw new ArgumentException("Drone spawn requires complete, coplanar foot support.", nameof(initialPosition));

        _initialPosition = initialPosition;
        _initialDirection = initialDirection;
        _worldWidth = worldWidth;
        Width = width;
        Height = height;
        PatrolMinX = patrolMinX;
        PatrolMaxX = patrolMaxX;
        MovementSpeed = speed;
        Reset();
    }

    public void Reset()
    {
        Position = PreviousPosition = _initialPosition;
        ContactPath.Reset(Position);
        Direction = _initialDirection;
        Velocity = Vector2.Zero;
        Action = PatrolAction.Stationary;
        Reason = PatrolReason.None;
    }

    public void Update(float deltaSeconds, IReadOnlyList<Platform> platforms)
    {
        ArgumentNullException.ThrowIfNull(platforms);
        if (!float.IsFinite(deltaSeconds) || deltaSeconds < 0f)
            throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
        PreviousPosition = Position;
        ContactPath.Reset(Position, deltaSeconds);
        Velocity = Vector2.Zero;
        Action = PatrolAction.Stationary;
        Reason = PatrolReason.None;
        if (MovementSpeed == 0f) { Reason = PatrolReason.ZeroSpeed; return; }
        if (PatrolMaxX == PatrolMinX) { Reason = PatrolReason.ZeroRange; return; }
        if (deltaSeconds == 0f) return;
        if (!CollisionSystem.TryGetSupportSpan(Position, Width, Height, Tuning.DroneSupportProbeDepth,
            Tuning.DroneBoundaryTolerance, platforms, out float supportLeft, out float supportRight, out _))
        {
            Reason = PatrolReason.PlatformEdge;
            return;
        }

        float requestedDistance = MovementSpeed * deltaSeconds;
        float available = AvailableDistance(Direction, requestedDistance, supportLeft, supportRight, platforms,
            out PatrolReason stopReason);
        bool reversed = false;
        if (available <= Tuning.DroneBoundaryTolerance)
        {
            float opposite = AvailableDistance(-Direction, requestedDistance, supportLeft, supportRight, platforms, out _);
            if (opposite <= Tuning.DroneBoundaryTolerance)
            {
                Reason = PatrolReason.BothDirectionsBlocked;
                return; // Keep direction stable until one direction becomes available.
            }
            Direction = -Direction;
            Reason = stopReason;
            available = opposite;
            reversed = true;
        }

        float distance = MathF.Min(requestedDistance, available);
        Vector2 movement = new(Direction * distance / deltaSeconds, 0f);
        Position = CollisionSystem.MoveHorizontal(Position, ref movement, Width, Height,
            deltaSeconds, _worldWidth, platforms);
        Position = new Vector2(Math.Clamp(Position.X, PatrolMinX, PatrolMaxX), Position.Y);
        float travelTime = MathF.Min(deltaSeconds, MathF.Abs(Position.X - PreviousPosition.X) / MovementSpeed);
        ContactPath.AppendHorizontal(Position, travelTime, Position.X - PreviousPosition.X);
        bool reachedLimit = distance >= available - Tuning.DroneBoundaryTolerance || movement.X == 0f;
        Action = reversed ? PatrolAction.Reverse : Direction > 0 ? PatrolAction.MoveRight : PatrolAction.MoveLeft;
        Velocity = reachedLimit ? Vector2.Zero : new Vector2(Direction * MovementSpeed, 0f);
        if (reachedLimit && !reversed)
        {
            Reason = stopReason;
            if (AvailableDistance(-Direction, requestedDistance, supportLeft, supportRight, platforms, out _)
                > Tuning.DroneBoundaryTolerance)
            {
                Direction = -Direction;
                Action = PatrolAction.Reverse;
            }
            else
            {
                Action = PatrolAction.Stationary;
                Reason = PatrolReason.BothDirectionsBlocked;
            }
        }
        // Unused time at the first limit is intentionally discarded: at most one reversal per update.
    }

    private float AvailableDistance(int direction, float requestedDistance, float supportLeft, float supportRight,
        IReadOnlyList<Platform> platforms, out PatrolReason reason)
    {
        float distance = MathF.Max(0f, direction > 0 ? PatrolMaxX - Position.X : Position.X - PatrolMinX);
        reason = PatrolReason.PatrolBoundary;
        float queryDistance = MathF.Min(distance, requestedDistance) + Tuning.DroneObstacleProbeDistance;
        Vector2 probeVelocity = new(direction * queryDistance, 0f);
        Vector2 probeEnd = CollisionSystem.MoveHorizontal(Position, ref probeVelocity,
            Width, Height, 1f, _worldWidth, platforms);
        if (probeVelocity.X == 0f)
        {
            float wallDistance = MathF.Max(0f, MathF.Abs(probeEnd.X - Position.X) - Tuning.DroneObstacleProbeDistance);
            if (wallDistance < distance) { distance = wallDistance; reason = PatrolReason.Obstacle; }
        }
        float supportedDistance = MathF.Max(0f, direction > 0
            ? supportRight - Width - Position.X - Tuning.DroneEdgeProbeDistance
            : Position.X - supportLeft - Tuning.DroneEdgeProbeDistance);
        if (supportedDistance < distance) { distance = supportedDistance; reason = PatrolReason.PlatformEdge; }
        return distance;
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        Rectangle bounds = Bounds;
        int inset = Math.Min(Tuning.DroneArmourInset, (Math.Min(Width, Height) - 1) / 2);
        spriteBatch.Draw(pixel, bounds, Tuning.DroneOutlineColor);
        spriteBatch.Draw(pixel, new Rectangle(bounds.X + inset, bounds.Y + inset,
            Width - inset * 2, Height - inset * 2), Tuning.DroneBodyColor);
        int panelWidth = Math.Min(Tuning.DronePanelWidth, Width);
        spriteBatch.Draw(pixel, new Rectangle(bounds.Left, bounds.Top + inset, panelWidth, Height - inset * 2), Tuning.DronePanelColor);
        spriteBatch.Draw(pixel, new Rectangle(bounds.Right - panelWidth, bounds.Top + inset, panelWidth, Height - inset * 2), Tuning.DronePanelColor);
        int sensorWidth = Math.Min(Tuning.DroneSensorWidth, Width - inset * 2);
        int sensorHeight = Math.Min(Tuning.DroneSensorHeight, Height - inset * 2);
        spriteBatch.Draw(pixel, new Rectangle(Direction > 0 ? bounds.Right - inset - sensorWidth : bounds.Left + inset,
            bounds.Top + (Height - sensorHeight) / 2, sensorWidth, sensorHeight), Tuning.DroneSensorColor);
        int accentHeight = Math.Min(Tuning.DroneAccentHeight, Height);
        spriteBatch.Draw(pixel, new Rectangle(bounds.Left + inset, bounds.Bottom - accentHeight,
            Width - inset * 2, accentHeight), Color.Cyan);
    }

    public void DrawDebug(SpriteBatch spriteBatch, Texture2D pixel)
    {
        Outline(Bounds, Tuning.DroneDebugBoundsColor);
        Outline(ObstacleProbeBounds, Color.Orange);
        Outline(SupportProbeBounds, Color.Cyan);
        int y = Bounds.Bottom + Tuning.DroneDebugOffset;
        spriteBatch.Draw(pixel, new Rectangle((int)PatrolMinX, y,
            Math.Max(1, (int)(PatrolMaxX - PatrolMinX)), Tuning.DebugOutlineThickness), Color.Yellow);
        int centerX = Bounds.Center.X;
        int endX = centerX + Direction * Tuning.DroneDirectionMarkerLength;
        spriteBatch.Draw(pixel, new Rectangle(Math.Min(centerX, endX), Bounds.Top - Tuning.DroneDebugOffset,
            Math.Abs(endX - centerX), Tuning.DebugOutlineThickness), Color.Cyan);
        spriteBatch.Draw(pixel, new Rectangle(endX, Bounds.Top - Tuning.DroneDebugOffset - Tuning.DroneDebugProbeWidth,
            Tuning.DebugOutlineThickness, Tuning.DroneDebugProbeWidth * 2), Color.Cyan);

        void Outline(Rectangle b, Color color)
        {
            int thickness = Tuning.DebugOutlineThickness;
            spriteBatch.Draw(pixel, new Rectangle(b.Left, b.Top, b.Width, thickness), color);
            spriteBatch.Draw(pixel, new Rectangle(b.Left, b.Bottom - thickness, b.Width, thickness), color);
            spriteBatch.Draw(pixel, new Rectangle(b.Left, b.Top, thickness, b.Height), color);
            spriteBatch.Draw(pixel, new Rectangle(b.Right - thickness, b.Top, thickness, b.Height), color);
        }
    }
}
