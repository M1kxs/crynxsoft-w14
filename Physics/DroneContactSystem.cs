using Crynxsoft.Core;
using Crynxsoft.Entities;
using Microsoft.Xna.Framework;

namespace Crynxsoft.Physics;

public readonly record struct DroneContactState(bool Began, bool Continuing, bool Ended,
    bool IsOverlapping, bool CrossedThisUpdate);

/// <summary>Contact history is separate from the reflex agent's environmental decision rules.</summary>
public sealed class DroneContactSystem
{
    private readonly DroneContactState[] _states;
    public int Count => _states.Length;
    public bool HasContactThisUpdate { get; private set; }
    public bool AnyContactBegan { get; private set; }
    public float IndicatorRemainingSeconds { get; private set; }

    public DroneContactSystem(int droneCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(droneCount);
        _states = new DroneContactState[droneCount];
    }

    public DroneContactState GetState(int index) => _states[index];

    public void Reset()
    {
        Array.Clear(_states);
        HasContactThisUpdate = AnyContactBegan = false;
        IndicatorRemainingSeconds = 0f;
    }

    public void Update(float deltaSeconds, Player player, IReadOnlyList<PatrolDrone> drones) =>
        Update(deltaSeconds, player.PreviousPosition, player.Position,
            new Vector2(player.Width, player.Height), drones, player.ContactPath);

    // Endpoint overload remains useful for explicitly linear fixtures/callers.
    public void Update(float deltaSeconds, Vector2 playerPrevious, Vector2 playerPosition, Vector2 playerSize,
        IReadOnlyList<PatrolDrone> drones, MotionPath? playerPath = null)
    {
        if (!float.IsFinite(deltaSeconds) || deltaSeconds < 0f)
            throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
        ArgumentNullException.ThrowIfNull(drones);
        if (drones.Count != Count) throw new ArgumentException("Contact tracking requires a stable drone collection.", nameof(drones));
        HasContactThisUpdate = AnyContactBegan = false;
        for (int i = 0; i < Count; i++)
        {
            PatrolDrone drone = drones[i];
            Vector2 size = new(drone.Width, drone.Height);
            bool wasOverlapping = _states[i].IsOverlapping;
            bool overlapping = Overlaps(playerPosition, playerSize, drone.Position, size);
            bool crossed = playerPath is null
                ? HasContact(playerPrevious, playerPosition, playerSize, drone.PreviousPosition, drone.Position, size)
                : HasContact(playerPath, playerSize, drone.ContactPath, size, deltaSeconds);
            bool began = !wasOverlapping && (overlapping || crossed);
            bool ended = (wasOverlapping || began) && !overlapping;
            _states[i] = new DroneContactState(began, wasOverlapping && overlapping, ended, overlapping, crossed);
            HasContactThisUpdate |= overlapping || crossed;
            AnyContactBegan |= began;
        }
        IndicatorRemainingSeconds = HasContactThisUpdate ? Tuning.DroneContactIndicatorDuration
            : MathF.Max(0f, IndicatorRemainingSeconds - deltaSeconds);
    }

    public static bool Overlaps(Vector2 a, Vector2 sizeA, Vector2 b, Vector2 sizeB) =>
        a.X < b.X + sizeB.X && a.X + sizeA.X > b.X
        && a.Y < b.Y + sizeB.Y && a.Y + sizeA.Y > b.Y;

    /// <summary>Merge both traces' time boundaries, then sweep each shared linear interval.</summary>
    public static bool HasContact(MotionPath pathA, Vector2 sizeA, MotionPath pathB, Vector2 sizeB, float seconds)
    {
        float time = 0f;
        if (Overlaps(pathA.PositionAt(0f), sizeA, pathB.PositionAt(0f), sizeB)) return true;
        for (int interval = 0; time < seconds && interval <= pathA.Count + pathB.Count; interval++)
        {
            float next = MathF.Min(pathA.NextTime(time, seconds), pathB.NextTime(time, seconds));
            if (HasContact(pathA.PositionAt(time), pathA.PositionAt(next), sizeA,
                pathB.PositionAt(time), pathB.PositionAt(next), sizeB)) return true;
            time = next;
        }
        return false;
    }

    /// <summary>Relative swept AABB, assuming linear movement between each body's update endpoints.</summary>
    public static bool HasContact(Vector2 previousA, Vector2 currentA, Vector2 sizeA,
        Vector2 previousB, Vector2 currentB, Vector2 sizeB)
    {
        Vector2 start = previousA - previousB;
        Vector2 displacement = (currentA - previousA) - (currentB - previousB);
        float enter = 0f;
        float exit = 1f;
        return Axis(start.X, displacement.X, -sizeA.X, sizeB.X, ref enter, ref exit)
            && Axis(start.Y, displacement.Y, -sizeA.Y, sizeB.Y, ref enter, ref exit)
            && enter < exit && exit > 0f && enter < 1f;
    }

    private static bool Axis(float start, float displacement, float minimum, float maximum,
        ref float enter, ref float exit)
    {
        if (displacement == 0f) return start > minimum && start < maximum;
        float first = (minimum - start) / displacement;
        float second = (maximum - start) / displacement;
        enter = MathF.Max(enter, MathF.Min(first, second));
        exit = MathF.Min(exit, MathF.Max(first, second));
        return enter < exit;
    }
}
