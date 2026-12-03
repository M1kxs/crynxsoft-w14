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

    public Level()
    {
        // The collection is built once. Collision updates only read these static solids.
        Platforms = Array.AsReadOnly(new[]
        {
            new Platform(Tuning.StartingGround),
            new Platform(Tuning.CentralGround),
            new Platform(Tuning.FinalGround),
            new Platform(Tuning.ElevatedPlatformA, Color.SlateGray),
            new Platform(Tuning.ElevatedPlatformB, Color.SlateGray),
            new Platform(Tuning.ElevatedPlatformC, Color.SlateGray),
            new Platform(Tuning.ElevatedPlatformD, Color.SlateGray),
            new Platform(Tuning.ElevatedPlatformE, Color.SlateGray),
            new Platform(Tuning.SolidObstacle, Color.SteelBlue)
        });
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        for (int i = 0; i < Platforms.Count; i++)
            Platforms[i].Draw(spriteBatch, pixel);
    }
}
