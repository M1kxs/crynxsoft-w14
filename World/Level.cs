using Crynxsoft.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Crynxsoft.World;

public sealed class Level
{
    public IReadOnlyList<Platform> Platforms { get; }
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
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        for (int i = 0; i < Platforms.Count; i++)
            Platforms[i].Draw(spriteBatch, pixel);
    }
}
