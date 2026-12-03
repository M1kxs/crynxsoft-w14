using Crynxsoft.Core;
using Crynxsoft.Physics;
using Crynxsoft.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Crynxsoft.Entities;

public sealed class Player
{
    private KeyboardState _previousKeyboard;

    public Vector2 Position { get; private set; }
    public Vector2 PreviousPosition { get; private set; }
    public Vector2 Velocity { get; private set; }
    public int Width => Tuning.PlayerWidth;
    public int Height => Tuning.PlayerHeight;
    public Rectangle Bounds => new((int)MathF.Floor(Position.X), (int)MathF.Floor(Position.Y), Width, Height);
    public bool IsGrounded { get; private set; }

    public Player(Vector2 spawnPosition, IReadOnlyList<Platform> platforms, KeyboardState initialKeyboard = default)
    {
        Position = PreviousPosition = spawnPosition;
        _previousKeyboard = initialKeyboard;
        IsGrounded = CollisionSystem.HasSupport(Position, Width, Height, platforms);
    }

    public void Update(float deltaSeconds, KeyboardState keyboard, IReadOnlyList<Platform> platforms,
        float worldWidth, Vector2 spawnPosition)
    {
        if (!float.IsFinite(deltaSeconds) || deltaSeconds < 0f)
            throw new ArgumentOutOfRangeException(nameof(deltaSeconds));

        PreviousPosition = Position;
        bool moveLeft = keyboard.IsKeyDown(Keys.A) || keyboard.IsKeyDown(Keys.Left);
        bool moveRight = keyboard.IsKeyDown(Keys.D) || keyboard.IsKeyDown(Keys.Right);
        int direction = (moveRight ? 1 : 0) - (moveLeft ? 1 : 0);
        Vector2 velocity = Velocity;
        velocity.X = direction * Tuning.PlayerMoveSpeed;

        Vector2 position = CollisionSystem.MoveHorizontal(Position, ref velocity,
            Width, Height, deltaSeconds, worldWidth, platforms);

        // Recheck support after horizontal movement: there is no coyote time at an edge.
        IsGrounded = velocity.Y >= 0f && CollisionSystem.HasSupport(position, Width, Height, platforms);
        bool jumpPressed = keyboard.IsKeyDown(Keys.Space) && _previousKeyboard.IsKeyUp(Keys.Space);
        if (jumpPressed && IsGrounded)
        {
            velocity.Y = -Tuning.PlayerJumpSpeed;
            IsGrounded = false;
        }

        if (!IsGrounded)
            velocity.Y = MathF.Min(velocity.Y + Tuning.Gravity * deltaSeconds, Tuning.MaxFallSpeed);

        position = CollisionSystem.MoveVertical(position, ref velocity, Width, Height, deltaSeconds, platforms);
        IsGrounded = velocity.Y >= 0f && CollisionSystem.HasSupport(position, Width, Height, platforms);
        Position = position;
        Velocity = velocity;
        _previousKeyboard = keyboard;

        if (Position.Y > Tuning.FallingRecoveryY)
        {
            Position = PreviousPosition = spawnPosition;
            Velocity = Vector2.Zero;
            IsGrounded = CollisionSystem.HasSupport(Position, Width, Height, platforms);
            // Keep keyboard history so a held jump cannot become a fresh press on recovery.
        }
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        spriteBatch.Draw(pixel, Bounds, Color.White);
    }
}
