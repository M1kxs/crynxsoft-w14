using Crynxsoft.Core;
using Crynxsoft.World;
using Microsoft.Xna.Framework;

namespace Crynxsoft.Physics;

/// <summary>Axis-separated movement-path checks for static solid rectangles.</summary>
public static class CollisionSystem
{
    public static Vector2 MoveHorizontal(Vector2 position, ref Vector2 velocity,
        int width, int height, float deltaSeconds, float worldWidth, IReadOnlyList<Platform> platforms)
    {
        float displacement = velocity.X * deltaSeconds;
        float targetX = Math.Clamp(position.X + displacement, 0f, worldWidth - width);
        bool blocked = targetX != position.X + displacement;

        for (int i = 0; i < platforms.Count; i++)
        {
            Rectangle bounds = platforms[i].Bounds;
            if (position.Y >= bounds.Bottom || position.Y + height <= bounds.Top)
                continue;

            // Compare the entire path, not just the destination rectangle. Keep the nearest face.
            if (displacement > 0f && position.X + width <= bounds.Left && targetX + width >= bounds.Left)
            {
                targetX = bounds.Left - width;
                blocked = true;
            }
            else if (displacement < 0f && position.X >= bounds.Right && targetX <= bounds.Right)
            {
                targetX = bounds.Right;
                blocked = true;
            }
        }

        position.X = targetX;
        if (blocked || (velocity.X < 0f && targetX == 0f)
            || (velocity.X > 0f && targetX == worldWidth - width))
            velocity.X = 0f;
        return position;
    }

    public static Vector2 MoveVertical(Vector2 position, ref Vector2 velocity,
        int width, int height, float deltaSeconds, IReadOnlyList<Platform> platforms)
    {
        float displacement = velocity.Y * deltaSeconds;
        float targetY = position.Y + displacement;
        bool blocked = false;

        for (int i = 0; i < platforms.Count; i++)
        {
            Rectangle bounds = platforms[i].Bounds;
            if (position.X >= bounds.Right || position.X + width <= bounds.Left)
                continue;

            if (displacement > 0f && position.Y + height <= bounds.Top && targetY + height >= bounds.Top)
            {
                targetY = bounds.Top - height;
                blocked = true;
            }
            else if (displacement < 0f && position.Y >= bounds.Bottom && targetY <= bounds.Bottom)
            {
                targetY = bounds.Bottom;
                blocked = true;
            }
        }

        position.Y = targetY;
        if (blocked)
            velocity.Y = 0f;
        return position;
    }

    /// <summary>Find the connected, coplanar support under the complete body, without allocating a map.</summary>
    public static bool TryGetSupportSpan(Vector2 position, int width, int height,
        float probeDepth, float seamTolerance, IReadOnlyList<Platform> platforms,
        out float left, out float right, out float surfaceY)
    {
        left = right = surfaceY = 0f;
        float feet = position.Y + height;
        bool found = false;
        for (int i = 0; i < platforms.Count; i++)
        {
            Rectangle bounds = platforms[i].Bounds;
            if (bounds.Top >= feet - Tuning.CollisionContactTolerance && bounds.Top <= feet + probeDepth
                && position.X >= bounds.Left - seamTolerance && position.X < bounds.Right)
            {
                left = bounds.Left;
                right = bounds.Right;
                surfaceY = bounds.Top;
                found = true;
                break;
            }
        }
        if (!found) return false;

        // Each expanding pass incorporates at least one of the finite platform intervals.
        // Abutting rectangles (and numerical seams <= tolerance) form one supported surface.
        for (int pass = 0; pass < platforms.Count; pass++)
        {
            bool expanded = false;
            for (int i = 0; i < platforms.Count; i++)
            {
                Rectangle bounds = platforms[i].Bounds;
                if (MathF.Abs(bounds.Top - surfaceY) > Tuning.CollisionContactTolerance
                    || bounds.Left > right + seamTolerance || bounds.Right < left - seamTolerance)
                    continue;
                float nextLeft = MathF.Min(left, bounds.Left);
                float nextRight = MathF.Max(right, bounds.Right);
                expanded |= nextLeft != left || nextRight != right;
                left = nextLeft;
                right = nextRight;
            }
            if (!expanded) break;
        }
        return position.X >= left - seamTolerance && position.X + width <= right + seamTolerance;
    }

    public static bool OverlapsSolid(Vector2 position, int width, int height, IReadOnlyList<Platform> platforms)
    {
        for (int i = 0; i < platforms.Count; i++)
        {
            Rectangle bounds = platforms[i].Bounds;
            if (position.X < bounds.Right && position.X + width > bounds.Left
                && position.Y < bounds.Bottom && position.Y + height > bounds.Top)
                return true;
        }
        return false;
    }

    public static bool HasSupport(Vector2 position, int width, int height, IReadOnlyList<Platform> platforms)
    {
        for (int i = 0; i < platforms.Count; i++)
        {
            Rectangle bounds = platforms[i].Bounds;
            if (position.X < bounds.Right && position.X + width > bounds.Left
                && MathF.Abs(position.Y + height - bounds.Top) <= Tuning.CollisionContactTolerance)
                return true;
        }
        return false;
    }
}
