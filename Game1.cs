using Crynxsoft.Core;
using Crynxsoft.Camera;
using Crynxsoft.Entities;
using Crynxsoft.Effects;
using Crynxsoft.World;
using Crynxsoft.Physics;
using Crynxsoft.UI;
using Crynxsoft.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Crynxsoft;

public sealed class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;
    private Texture2D _pixel = null!;
    private GameSession _session = null!;
    private Player _player => _session.Player;
    private Level _level => _session.Level;
    private IllustratedHud _hud = null!;
    private SceneRenderer _scene = null!;
    private readonly VisualReview? _review;
    private KeyboardState _previousKeyboard;
    private bool _showCollisionBounds;
    private SpeedTrail _speedTrail => _session.Trails;
    private Camera2D _camera => _session.Camera;
    private bool _showCameraDebug;
    private bool _showDroneDebug;
    private DroneContactSystem _droneContacts => _session.Contacts;

    public Game1(VisualReview? review = null)
    {
        _review = review;
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = Tuning.WindowWidth,
            PreferredBackBufferHeight = Tuning.WindowHeight,
            IsFullScreen = false,
            SynchronizeWithVerticalRetrace = review is null
        };
        Window.Title = "Crynxsoft";
        Content.RootDirectory = "Content";
        Window.AllowUserResizing = false;
        IsMouseVisible = true;
        IsFixedTimeStep = review is null;
        TargetElapsedTime = TimeSpan.FromSeconds(1d / Tuning.UpdatesPerSecond);
    }

    protected override void Initialize()
    {
        _graphics.ApplyChanges();
        _previousKeyboard = Keyboard.GetState();
        _session = new GameSession(initialKeyboard: _previousKeyboard);
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
        var assets = new GameAssets(Content);
        _scene = new SceneRenderer(assets, _level);
        _hud = new IllustratedHud(assets.Font);
    }

    protected override void Update(GameTime gameTime)
    {
        KeyboardState liveKeyboard = Keyboard.GetState();
        KeyboardState keyboard = _review?.NextKeyboard() ?? liveKeyboard;
        if (keyboard.IsKeyDown(Keys.Escape) || liveKeyboard.IsKeyDown(Keys.Escape))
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
        if (keyboard.IsKeyDown(Keys.F2) && _previousKeyboard.IsKeyUp(Keys.F2))
            _scene.ReducedEffects = !_scene.ReducedEffects;

        float seconds = _review is null ? (float)gameTime.ElapsedGameTime.TotalSeconds : 1f / 60;
        _session.Update(seconds, keyboard);
        _scene.Update(seconds, _session);
        _previousKeyboard = keyboard;
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _review?.BeginRender();
        GraphicsDevice.Clear(new Color(8, 15, 32));
        _scene.DrawBackground(_spriteBatch, _session);
        _scene.DrawWorld(_spriteBatch, _session);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: _camera.TransformMatrix);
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
            if (_showDroneDebug && _droneContacts.IndicatorRemainingSeconds > 0f)
                _spriteBatch.Draw(_pixel, Tuning.DroneContactIndicator, Tuning.DroneSensorColor);
            _spriteBatch.End();
        }
        _hud.Draw(_spriteBatch, _pixel, _session, _scene.ReducedEffects);
        base.Draw(gameTime);
        if (_review?.AfterDraw(GraphicsDevice, _session, _scene.Animation.Pose) == true) Exit();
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
        var bounds = new Rectangle(Tuning.DebugBarX, Tuning.ObjectivePanel.Bottom + Tuning.HudMargin + row * Tuning.DebugBarSpacing,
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
