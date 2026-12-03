using Crynxsoft.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Crynxsoft.World;

public sealed class Platform
{
    public Rectangle Bounds { get; }
    public Color PlaceholderColor { get; }

    public Platform(Rectangle bounds, Color? placeholderColor = null)
    {
        Bounds = bounds;
        PlaceholderColor = placeholderColor ?? Color.DarkSlateGray;
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        spriteBatch.Draw(pixel, Bounds, PlaceholderColor);
        spriteBatch.Draw(pixel, new Rectangle(Bounds.X, Bounds.Y, Bounds.Width,
            Math.Min(Tuning.SurfaceAccentHeight, Bounds.Height)), Color.Cyan);
    }
}
