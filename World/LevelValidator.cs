using Crynxsoft.Core;
using Crynxsoft.Entities;
using Crynxsoft.Physics;
using Microsoft.Xna.Framework;

namespace Crynxsoft.World;

public sealed record LevelValidationResult(IReadOnlyList<string> Errors, IReadOnlyList<string> Warnings)
{
    public bool IsValid => Errors.Count == 0;
}

public static class LevelValidator
{
    public static LevelValidationResult Validate(LevelDefinition definition)
    {
        var errors = new List<string>();
        var warnings = new List<string>();
        Rectangle world = new(0, 0, definition.Width, definition.Height);
        if (definition.Width < Tuning.PlayerWidth || definition.Height < Tuning.PlayerHeight)
            errors.Add("World dimensions must contain the player.");
        if (!float.IsFinite(definition.DefeatThresholdY) || definition.DefeatThresholdY <= definition.Height)
            errors.Add("Defeat threshold must lie below world bottom.");
        var ids = new HashSet<string>();
        for (int i = 0; i < definition.Platforms.Count; i++)
        {
            var p = definition.Platforms[i];
            if (!ids.Add(p.Id)) errors.Add($"Duplicate platform ID: {p.Id}.");
            if (p.Bounds.Width <= 0 || p.Bounds.Height <= 0 || !world.Contains(p.Bounds))
                errors.Add($"Invalid platform bounds: {p.Id}.");
            for (int j = 0; j < i; j++)
            {
                var other = definition.Platforms[j];
                if (p.Bounds == other.Bounds) errors.Add($"Duplicate geometry: {p.Id}/{other.Id}.");
                else if (p.Bounds.Intersects(other.Bounds)) warnings.Add($"Review solid intersection: {p.Id}/{other.Id}.");
            }
        }
        if (errors.Count != 0) return new(errors.AsReadOnly(), warnings.AsReadOnly());
        var solids = definition.Platforms.Select(p => new Platform(p.Bounds)).ToArray();
        bool ClearSupported(Vector2 position, int width, int height) =>
            float.IsFinite(position.X) && float.IsFinite(position.Y)
            && position.X >= 0 && position.Y >= 0 && position.X + width <= definition.Width && position.Y + height <= definition.Height
            && !CollisionSystem.OverlapsSolid(position, width, height, solids)
            && CollisionSystem.TryGetSupportSpan(position, width, height, Tuning.DroneSupportProbeDepth, Tuning.DroneBoundaryTolerance,
                solids, out _, out _, out float surface) && MathF.Abs(position.Y + height - surface) <= Tuning.CollisionContactTolerance;
        if (!ClearSupported(definition.Spawn, Tuning.PlayerWidth, Tuning.PlayerHeight)) errors.Add("Player spawn must be clear and fully supported.");
        ids.Clear();
        foreach (var d in definition.Drones)
        {
            if (!ids.Add(d.Id)) errors.Add($"Duplicate drone ID: {d.Id}.");
            if (!float.IsFinite(d.MinX) || !float.IsFinite(d.MaxX) || d.MinX > d.MaxX
                || d.MinX < 0 || d.MaxX + Tuning.DroneWidth > definition.Width || d.Position.X < d.MinX || d.Position.X > d.MaxX
                || d.Direction is not (-1 or 1) || !ClearSupported(d.Position, Tuning.DroneWidth, Tuning.DroneHeight))
            { errors.Add($"Invalid drone: {d.Id}."); continue; }
            CollisionSystem.TryGetSupportSpan(d.Position, Tuning.DroneWidth, Tuning.DroneHeight, Tuning.DroneSupportProbeDepth,
                Tuning.DroneBoundaryTolerance, solids, out float left, out float right, out _);
            if (d.MinX < left || d.MaxX + Tuning.DroneWidth > right
                || CollisionSystem.OverlapsSolid(new Vector2(d.MinX, d.Position.Y),
                    (int)MathF.Ceiling(d.MaxX - d.MinX) + Tuning.DroneWidth, Tuning.DroneHeight, solids))
                errors.Add($"Unsupported or obstructed patrol range: {d.Id}.");
            if (DroneContactSystem.Overlaps(definition.Spawn, new Vector2(Tuning.PlayerWidth, Tuning.PlayerHeight),
                d.Position, new Vector2(Tuning.DroneWidth, Tuning.DroneHeight))) errors.Add("Spawn overlaps a drone.");
        }
        if (!ClearSupported(definition.RelayPosition, Tuning.GoalRelayWidth, Tuning.GoalRelayHeight)) errors.Add("Relay must be clear and fully supported.");
        else
        {
            var relay = new GoalRelay(definition.RelayPosition);
            if (DroneContactSystem.Overlaps(definition.Spawn, new Vector2(Tuning.PlayerWidth, Tuning.PlayerHeight),
                new Vector2(relay.ActivationBounds.X, relay.ActivationBounds.Y),
                new Vector2(relay.ActivationBounds.Width, relay.ActivationBounds.Height))) errors.Add("Spawn activates relay.");
        }
        int end = 0;
        foreach (var section in definition.Sections)
        {
            if (section.MinX != end || section.MaxX <= section.MinX || section.MaxX > definition.Width)
                errors.Add("Sections must be ordered and cover the world without gaps.");
            if (!definition.Platforms.Any(p => p.Bounds.X >= section.MinX && p.Bounds.X < section.MaxX))
                errors.Add("Each named section requires a platform for its guidance sign.");
            end = section.MaxX;
        }
        if (definition.Sections.Count > 0 && end != definition.Width) errors.Add("Sections do not reach world end.");
        foreach (var link in definition.Route)
            if (!definition.Platforms.Any(p => p.Id == link.FromId) || !definition.Platforms.Any(p => p.Id == link.ToId))
                errors.Add("Traversal metadata references an unknown platform.");
        // Structural validity is intentionally not a reachability proof.
        return new(errors.AsReadOnly(), warnings.AsReadOnly());
    }

    public static void ValidateOrThrow(LevelDefinition definition)
    {
        var result = Validate(definition);
        if (!result.IsValid) throw new ArgumentException(string.Join(" ", result.Errors), nameof(definition));
    }
}
