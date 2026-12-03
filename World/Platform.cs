using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Crynxsoft.World;

public sealed class Platform
{
    public Rectangle Bounds { get; }

    public Platform(Rectangle bounds)
    {
        Bounds = bounds;
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        spriteBatch.Draw(pixel, Bounds, Color.DarkSlateGray);
    }
}
