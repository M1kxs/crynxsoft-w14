using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Crynxsoft.Rendering;

/// <summary>References to textures owned by the game's ContentManager.</summary>
public sealed class GameAssets
{
    public Texture2D Player { get; }
    public Texture2D Drone { get; }
    public Texture2D Relay { get; }
    public Texture2D Platforms { get; }
    public Texture2D Layers { get; }
    public Texture2D Effects { get; }
    public Texture2D[] Backgrounds { get; }
    public SpriteFont Font { get; }

    public GameAssets(ContentManager content)
    {
        Player = content.Load<Texture2D>("Textures/player");
        Drone = content.Load<Texture2D>("Textures/drone");
        Relay = content.Load<Texture2D>("Textures/relay");
        Platforms = content.Load<Texture2D>("Textures/platforms");
        Layers = content.Load<Texture2D>("Textures/layers");
        Effects = content.Load<Texture2D>("Textures/effects");
        Backgrounds = new Texture2D[6];
        for (int i = 0; i < Backgrounds.Length; i++)
            Backgrounds[i] = content.Load<Texture2D>($"Textures/section{i + 1}");
        Font = content.Load<SpriteFont>("Fonts/Interface");
    }
}
