using Crynxsoft.Core;
using Crynxsoft.Entities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Crynxsoft.World;

public sealed class Level
{
    public IReadOnlyList<Platform> Platforms { get; }
    public IReadOnlyList<PatrolDrone> Drones { get; }
    public GoalRelay Relay { get; }
    public Vector2 SpawnPosition { get; } = new(Tuning.PlayerSpawnX, Tuning.PlayerSpawnY);
    public int Width => Tuning.WorldWidth;
    public int Height => Tuning.WorldHeight;
    public Rectangle Bounds => new(0, 0, Width, Height);

    public Level()
    {
        var platforms = new Platform[Tuning.LevelGeometry.Count];
        for (int i = 0; i < platforms.Length; i++)
        {
            Rectangle bounds = Tuning.LevelGeometry[i];
            Color color = bounds.Y == Tuning.GroundTop ? Color.DarkSlateGray
                : bounds.Height == Tuning.ElevatedPlatformHeight ? Color.SlateGray : Color.SteelBlue;
            platforms[i] = new Platform(bounds, color);
        }
        Platforms = Array.AsReadOnly(platforms);
        var drones = new PatrolDrone[Tuning.DroneSpawns.Count];
        for (int i = 0; i < drones.Length; i++)
        {
            var spawn = Tuning.DroneSpawns[i];
            drones[i] = new PatrolDrone(spawn.Position, spawn.Direction, spawn.MinX, spawn.MaxX, Platforms, Width);
        }
        Drones = Array.AsReadOnly(drones);
        Relay = new GoalRelay(new Vector2(Width - Tuning.GoalRelayWorldEdgeMargin - Tuning.GoalRelayWidth,
            Tuning.GroundTop - Tuning.GoalRelayHeight));
        if (!Bounds.Contains(Relay.Bounds)
            || Physics.CollisionSystem.OverlapsSolid(new Vector2(Relay.Bounds.X, Relay.Bounds.Y),
                Relay.Bounds.Width, Relay.Bounds.Height, Platforms)
            || !Physics.CollisionSystem.TryGetSupportSpan(new Vector2(Relay.Bounds.X, Relay.Bounds.Y),
                Relay.Bounds.Width, Relay.Bounds.Height, Tuning.DroneSupportProbeDepth,
                Tuning.DroneBoundaryTolerance, Platforms, out _, out _, out _))
            throw new InvalidOperationException("Relay needs valid world bounds and complete solid support.");
    }

    public void UpdateDrones(float deltaSeconds)
    {
        for (int i = 0; i < Drones.Count; i++) Drones[i].Update(deltaSeconds, Platforms);
    }

    public void ResetDrones()
    {
        for (int i = 0; i < Drones.Count; i++) Drones[i].Reset();
    }

    public void DrawDrones(SpriteBatch spriteBatch, Texture2D pixel)
    {
        for (int i = 0; i < Drones.Count; i++) Drones[i].Draw(spriteBatch, pixel);
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        for (int i = 0; i < Platforms.Count; i++)
            Platforms[i].Draw(spriteBatch, pixel);
    }
}
