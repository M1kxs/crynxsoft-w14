using Crynxsoft.Core;
using Crynxsoft.Entities;
using Crynxsoft.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Crynxsoft;

public sealed class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;
    private Texture2D _pixel = null!;
    private Player _player = null!;
    private Platform _ground = null!;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = Tuning.WindowWidth,
            PreferredBackBufferHeight = Tuning.WindowHeight,
            IsFullScreen = false,
            SynchronizeWithVerticalRetrace = true
        };
        Window.Title = "Crynxsoft";
        Window.AllowUserResizing = false;
        IsMouseVisible = true;
        IsFixedTimeStep = true;
        TargetElapsedTime = TimeSpan.FromSeconds(1d / Tuning.UpdatesPerSecond);
    }

    protected override void Initialize()
    {
        _graphics.ApplyChanges();
        _ground = new Platform(new Rectangle(0, Tuning.GroundTop, Tuning.WindowWidth, Tuning.GroundHeight));
        _player = new Player(new Vector2(Tuning.PlayerSpawnX, Tuning.PlayerSpawnY), _ground, Keyboard.GetState());
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    protected override void Update(GameTime gameTime)
    {
        KeyboardState keyboard = Keyboard.GetState();
        if (keyboard.IsKeyDown(Keys.Escape))
        {
            Exit();
            return;
        }

        _player.Update((float)gameTime.ElapsedGameTime.TotalSeconds, keyboard, _ground);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(new Color(8, 15, 32));
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _ground.Draw(_spriteBatch, _pixel);
        _player.Draw(_spriteBatch, _pixel);
        _spriteBatch.End();
        base.Draw(gameTime);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _pixel?.Dispose();
            _spriteBatch?.Dispose();
        }
        base.Dispose(disposing);
    }
}
