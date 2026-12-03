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
    private Level _level = null!;
    private KeyboardState _previousKeyboard;
    private bool _showCollisionBounds;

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
        _level = new Level();
        _previousKeyboard = Keyboard.GetState();
        _player = new Player(_level.SpawnPosition, _level.Platforms, _previousKeyboard);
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

        if (keyboard.IsKeyDown(Keys.F3) && _previousKeyboard.IsKeyUp(Keys.F3))
            _showCollisionBounds = !_showCollisionBounds;

        _player.Update((float)gameTime.ElapsedGameTime.TotalSeconds, keyboard,
            _level.Platforms, _level.Width, _level.SpawnPosition);
        _previousKeyboard = keyboard;
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(new Color(8, 15, 32));
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _level.Draw(_spriteBatch, _pixel);
        _player.Draw(_spriteBatch, _pixel);
        if (_showCollisionBounds)
        {
            for (int i = 0; i < _level.Platforms.Count; i++)
                DrawBounds(_level.Platforms[i].Bounds, Color.Magenta);
            DrawBounds(_player.Bounds, _player.IsGrounded ? Color.Lime : Color.Orange);
        }
        _spriteBatch.End();
        base.Draw(gameTime);
    }

    private void DrawBounds(Rectangle bounds, Color color)
    {
        int thickness = Tuning.DebugOutlineThickness;
        _spriteBatch.Draw(_pixel, new Rectangle(bounds.Left, bounds.Top, bounds.Width, thickness), color);
        _spriteBatch.Draw(_pixel, new Rectangle(bounds.Left, bounds.Bottom - thickness, bounds.Width, thickness), color);
        _spriteBatch.Draw(_pixel, new Rectangle(bounds.Left, bounds.Top, thickness, bounds.Height), color);
        _spriteBatch.Draw(_pixel, new Rectangle(bounds.Right - thickness, bounds.Top, thickness, bounds.Height), color);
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
