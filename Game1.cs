using Crynxsoft.Core;
using Crynxsoft.Camera;
using Crynxsoft.Entities;
using Crynxsoft.Effects;
using Crynxsoft.World;
using Crynxsoft.Physics;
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
    private readonly SpeedTrail _speedTrail = new();
    private Camera2D _camera = null!;
    private bool _showCameraDebug;
    private bool _showDroneDebug;
    private DroneContactSystem _droneContacts = null!;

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
        _droneContacts = new DroneContactSystem(_level.Drones.Count);
        _previousKeyboard = Keyboard.GetState();
        _player = new Player(_level.SpawnPosition, _level.Platforms, _previousKeyboard);
        _camera = new Camera2D(_level.Bounds, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);
        _camera.Reset(_player.Center);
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
        if (keyboard.IsKeyDown(Keys.F4) && _previousKeyboard.IsKeyUp(Keys.F4))
            _showCameraDebug = !_showCameraDebug;
        if (keyboard.IsKeyDown(Keys.F5) && _previousKeyboard.IsKeyUp(Keys.F5))
            _showDroneDebug = !_showDroneDebug;

        _player.Update((float)gameTime.ElapsedGameTime.TotalSeconds, keyboard,
            _level.Platforms, _level.Width, _level.SpawnPosition);
        if (_player.WasRecoveredThisUpdate)
        {
            _level.ResetDrones();
            _droneContacts.Reset();
        }
        else
        {
            _level.UpdateDrones((float)gameTime.ElapsedGameTime.TotalSeconds);
            _droneContacts.Update((float)gameTime.ElapsedGameTime.TotalSeconds,
                _player.PreviousPosition, _player.Position, new Vector2(_player.Width, _player.Height), _level.Drones);
        }
        if (_player.WasRecoveredThisUpdate) _camera.Reset(_player.Center);
        else _camera.Update((float)gameTime.ElapsedGameTime.TotalSeconds, _player.Center,
            _player.Velocity.X, new Vector2(_player.Width, _player.Height));
        _speedTrail.Update((float)gameTime.ElapsedGameTime.TotalSeconds, _player);
        _previousKeyboard = keyboard;
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(new Color(8, 15, 32));
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: _camera.TransformMatrix);
        _level.Draw(_spriteBatch, _pixel);
        _level.DrawDrones(_spriteBatch, _pixel);
        _speedTrail.Draw(_spriteBatch, _pixel);
        _player.Draw(_spriteBatch, _pixel);
        if (_showCollisionBounds)
        {
            for (int i = 0; i < _level.Platforms.Count; i++)
                DrawBounds(_level.Platforms[i].Bounds, Color.Magenta);
            DrawBounds(_player.Bounds, _player.IsGrounded ? Color.Lime : Color.Orange);
        }
        if (_showDroneDebug)
            for (int i = 0; i < _level.Drones.Count; i++) _level.Drones[i].DrawDebug(_spriteBatch, _pixel);
        _spriteBatch.End();

        // HUD/debug bars stay fixed in screen space, independent of world scrolling.
        if (_showCollisionBounds || _showCameraDebug || _droneContacts.IndicatorRemainingSeconds > 0f)
        {
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            if (_showCollisionBounds)
            {
                DrawDebugBar(0, MathF.Abs(_player.Velocity.X) / Tuning.MaxRunSpeed,
                    _player.IsDashing ? Color.Cyan : Color.White);
                DrawDebugBar(1, 1f - _player.CooldownRemainingSeconds / Tuning.DashCooldown, Color.Cyan);
                DrawDebugBar(2, _player.AirDashesRemaining / (float)Tuning.MaxAirDashes,
                    _player.AirDashesRemaining > 0 ? Color.Lime : Color.Orange);
            }
            if (_showCameraDebug) DrawCameraDebug();
            if (_droneContacts.IndicatorRemainingSeconds > 0f)
                _spriteBatch.Draw(_pixel, Tuning.DroneContactIndicator, Tuning.DroneSensorColor);
            _spriteBatch.End();
        }
        base.Draw(gameTime);
    }

    private void DrawCameraDebug()
    {
        Vector2 zoneCorner = _camera.WorldToScreen(_camera.BaseFollowTarget + _camera.Anchor
            - new Vector2(Tuning.CameraDeadZoneWidth, Tuning.CameraDeadZoneHeight) * 0.5f);
        DrawBounds(new Rectangle((int)zoneCorner.X, (int)zoneCorner.Y,
            (int)Tuning.CameraDeadZoneWidth, (int)Tuning.CameraDeadZoneHeight), Color.Yellow);
        int size = Tuning.CameraDebugMarkerSize;
        Vector2 anchor = _camera.Anchor;
        _spriteBatch.Draw(_pixel, new Rectangle((int)anchor.X - size, (int)anchor.Y, size * 2, 1), Color.Cyan);
        _spriteBatch.Draw(_pixel, new Rectangle((int)anchor.X, (int)anchor.Y - size, 1, size * 2), Color.Cyan);
        Vector2 center = _camera.WorldToScreen(_player.Center);
        DrawBounds(new Rectangle((int)center.X - size / 2, (int)center.Y - size / 2, size, size), Color.White);
        Vector2 baseAnchor = _camera.WorldToScreen(_camera.BaseFollowTarget + anchor);
        float otherX = baseAnchor.X + _camera.LookAhead;
        _spriteBatch.Draw(_pixel, new Rectangle((int)MathF.Min(baseAnchor.X, otherX), (int)baseAnchor.Y,
            (int)MathF.Abs(_camera.LookAhead), Tuning.DebugOutlineThickness), Color.Orange);
    }

    private void DrawDebugBar(int row, float fraction, Color color)
    {
        var bounds = new Rectangle(Tuning.DebugBarX, Tuning.DebugBarY + row * Tuning.DebugBarSpacing,
            Tuning.DebugBarWidth, Tuning.DebugBarHeight);
        _spriteBatch.Draw(_pixel, bounds, Color.DarkSlateGray);
        bounds.Width = (int)(bounds.Width * Math.Clamp(fraction, 0f, 1f));
        _spriteBatch.Draw(_pixel, bounds, color);
        if (fraction <= 0f) DrawBounds(new Rectangle(Tuning.DebugBarX, bounds.Y,
            Tuning.DebugBarWidth, Tuning.DebugBarHeight), color);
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
