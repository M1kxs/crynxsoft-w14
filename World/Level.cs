using Crynxsoft.Core;
using Crynxsoft.Entities;
using Crynxsoft.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Crynxsoft.World;

public sealed class Level
{
    private readonly (LevelSection Section, int Y)[] _sectionSigns;
    private readonly Rectangle[] _dashTakeoffs;
    public LevelDefinition Definition { get; }
    public IReadOnlyList<Platform> Platforms { get; }
    public IReadOnlyList<PatrolDrone> Drones { get; }
    public GoalRelay Relay { get; }
    public Vector2 SpawnPosition => Definition.Spawn;
    public int Width => Definition.Width;
    public int Height => Definition.Height;
    public float DefeatThresholdY => Definition.DefeatThresholdY;
    public Rectangle Bounds => new(0, 0, Width, Height);
    public Level(LevelDefinition? definition = null)
    {
        Definition = definition ?? BlackoutDistrict.Definition;
        LevelValidator.ValidateOrThrow(Definition);
        _sectionSigns = Definition.Sections.Select(section => (section,
            Definition.Platforms.First(p => p.Bounds.X >= section.MinX && p.Bounds.X < section.MaxX).Bounds.Top - 200)).ToArray();
        _dashTakeoffs = Definition.Route.Where(link => link.Dash).Select(link => Definition.Platform(link.FromId)).ToArray();
        Platforms = Array.AsReadOnly(Definition.Platforms.Select(p => new Platform(p.Bounds,
            p.Bounds.Y == Tuning.GroundTop ? Color.DarkSlateGray : p.Bounds.Height <= 40 ? Color.SlateGray : Color.SteelBlue)).ToArray());
        Drones = Array.AsReadOnly(Definition.Drones.Select(d =>
            new PatrolDrone(d.Position, d.Direction, d.MinX, d.MaxX, Platforms, Width)).ToArray());
        Relay = new GoalRelay(Definition.RelayPosition);
    }
    public void UpdateDrones(float deltaSeconds)
    {
        for (int i = 0; i < Drones.Count; i++) Drones[i].Update(deltaSeconds, Platforms);
    }
    public void ResetDrones()
    {
        for (int i = 0; i < Drones.Count; i++) Drones[i].Reset();
    }
    public void DrawDrones(SpriteBatch batch, Texture2D pixel)
    {
        for (int i = 0; i < Drones.Count; i++) Drones[i].Draw(batch, pixel);
    }
    public void Draw(SpriteBatch batch, Texture2D pixel)
    {
        // Eighteen dim non-solid silhouettes; visual composition only.
        foreach (var (section, _) in _sectionSigns)
            for (int i = 0; i < 3; i++)
            {
                int x = section.MinX + 240 + i * (section.MaxX - section.MinX) / 3;
                int height = 240 + i * 64;
                batch.Draw(pixel, new Rectangle(x, Tuning.GroundTop - height, 180, height), new Color(13, 25, 42));
                batch.Draw(pixel, new Rectangle(x + 16, Tuning.GroundTop - height + 24, 6, 40), new Color(19, 46, 61));
            }
        for (int i = 0; i < Platforms.Count; i++) Platforms[i].Draw(batch, pixel);
        foreach (var (section, y) in _sectionSigns)
        {
            BitmapFont.Draw(batch, pixel, section.Name, section.MinX + 48, y, Tuning.UiMutedColor, 2);
            BitmapFont.Draw(batch, pixel, section.Guidance, section.MinX + 48, y + 28, Color.Cyan, 2);
            batch.Draw(pixel, new Rectangle(section.MinX + 48, y + 54, 72, 2), Color.Cyan);
        }
        foreach (Rectangle takeoff in _dashTakeoffs)
        {
            BitmapFont.Draw(batch, pixel, "RUN - JUMP - THEN SHIFT", takeoff.Right - 420, takeoff.Top - 112, Color.Cyan, 2);
        }
    }
}
