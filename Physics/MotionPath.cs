using Microsoft.Xna.Framework;

namespace Crynxsoft.Physics;

/// <summary>Bounded contact-only trace of one update; never drives gameplay movement.</summary>
public sealed class MotionPath
{
    // Existing control flow has at most dash + two horizontal portions + vertical stop.
    // Extra capacity allows stop/hold points without allocating during updates.
    private const int Capacity = 16;
    private readonly Point[] _points = new Point[Capacity];
    private readonly record struct Point(float Time, Vector2 Position);
    public int Count { get; private set; }
    public float Duration { get; private set; }
    public float Elapsed => _points[Count - 1].Time;

    public void Reset(Vector2 position, float duration = 0f)
    {
        Count = 1;
        Duration = duration;
        _points[0] = new Point(0f, position);
    }

    public Vector2 PositionAt(float time)
    {
        for (int i = 1; i < Count; i++)
        {
            if (time > _points[i].Time) continue;
            Point from = _points[i - 1], to = _points[i];
            return Vector2.Lerp(from.Position, to.Position,
                Math.Clamp((time - from.Time) / (to.Time - from.Time), 0f, 1f));
        }
        return _points[Count - 1].Position;
    }

    public float NextTime(float after, float maximum)
    {
        for (int i = 1; i < Count; i++)
            if (_points[i].Time > after) return MathF.Min(maximum, _points[i].Time);
        return maximum;
    }

    public void AppendHorizontal(Vector2 end, float seconds, float intendedDisplacement)
    {
        if (seconds <= 0f) return;
        Point start = _points[Count - 1];
        float fraction = intendedDisplacement == 0f ? 1f
            : Math.Clamp(MathF.Abs((end.X - start.Position.X) / intendedDisplacement), 0f, 1f);
        // Clipped movement reaches its resolved face then holds, never sweeps through a wall.
        // Within an accelerating portion this arrival time uses average displacement.
        if (fraction < 1f)
        {
            if (fraction > 0f) Add(start.Time + seconds * fraction, end);
            Add(start.Time + seconds, end);
        }
        else Add(start.Time + seconds, end);
    }

    public void ApplyVertical(float startTime, float seconds, float startY, float endY, float velocityY)
    {
        float stopTime = velocityY == 0f ? 0f : Math.Clamp((endY - startY) / velocityY, 0f, seconds);
        float stop = startTime + stopTime;
        // A landing/ceiling arrival must be a breakpoint shared by horizontal interpolation.
        if (stop > startTime && stop < startTime + seconds) Insert(stop, PositionAt(stop));
        for (int i = 0; i < Count; i++)
        {
            Point point = _points[i];
            if (point.Time < startTime) continue;
            float elapsed = Math.Clamp(point.Time - startTime, 0f, stopTime);
            Vector2 position = point.Position;
            position.Y = point.Time >= stop ? endY : startY + velocityY * elapsed;
            _points[i] = point with { Position = position };
        }
    }

    private void Add(float time, Vector2 position)
    {
        if (Count == Capacity) throw new InvalidOperationException("Contact path capacity exceeded.");
        _points[Count++] = new Point(time, position);
    }

    private void Insert(float time, Vector2 position)
    {
        for (int i = 0; i < Count; i++)
        {
            if (_points[i].Time == time) return;
            if (_points[i].Time < time) continue;
            if (Count == Capacity) throw new InvalidOperationException("Contact path capacity exceeded.");
            Array.Copy(_points, i, _points, i + 1, Count - i);
            _points[i] = new Point(time, position);
            Count++;
            return;
        }
        Add(time, position);
    }
}
