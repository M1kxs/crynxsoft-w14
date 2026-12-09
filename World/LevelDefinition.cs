using Crynxsoft.Core;
using Microsoft.Xna.Framework;

namespace Crynxsoft.World;

public sealed record PlatformDefinition(string Id, Rectangle Bounds);
public sealed record DroneDefinition(string Id, Vector2 Position, int Direction, float MinX, float MaxX);
public sealed record TraversalLink(string FromId, string ToId, bool Dash = false);

/// <summary>One immutable hand-authored configuration, shared by simulation, rendering and checks.</summary>
public sealed class LevelDefinition
{
    public string Name { get; }
    public int Width { get; }
    public int Height { get; }
    public Vector2 Spawn { get; }
    public Vector2 RelayPosition { get; }
    public float DefeatThresholdY => Height + Tuning.DefeatThresholdMargin;
    public IReadOnlyList<PlatformDefinition> Platforms { get; }
    public IReadOnlyList<DroneDefinition> Drones { get; }
    public IReadOnlyList<LevelSection> Sections { get; }
    public IReadOnlyList<TraversalLink> Route { get; }

    public LevelDefinition(string name, int width, int height, Vector2 spawn, Vector2 relayPosition,
        IEnumerable<PlatformDefinition> platforms, IEnumerable<DroneDefinition> drones,
        IEnumerable<LevelSection>? sections = null, IEnumerable<TraversalLink>? route = null)
    {
        Name = name; Width = width; Height = height; Spawn = spawn; RelayPosition = relayPosition;
        Platforms = Array.AsReadOnly(platforms.ToArray());
        Drones = Array.AsReadOnly(drones.ToArray());
        Sections = Array.AsReadOnly((sections ?? Array.Empty<LevelSection>()).ToArray());
        Route = Array.AsReadOnly((route ?? Array.Empty<TraversalLink>()).ToArray());
    }

    public Rectangle Platform(string id) => Platforms.First(p => p.Id == id).Bounds;
}
