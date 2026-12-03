using Crynxsoft.Core;
using Crynxsoft.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Crynxsoft.Entities;

public sealed class Player
{
    private KeyboardState _previousKeyboard;

    public Vector2 Position { get; private set; }
    public Vector2 Velocity { get; private set; }
    public int Width => Tuning.PlayerWidth;
    public int Height => Tuning.PlayerHeight;
    public Rectangle Bounds => new((int)MathF.Floor(Position.X), (int)MathF.Floor(Position.Y), Width, Height);
    public bool IsGrounded { get; private set; }

    public Player(Vector2 spawnPosition, Platform ground, KeyboardState initialKeyboard = default)
    {
        Position = spawnPosition;
        _previousKeyboard = initialKeyboard;
        IsGrounded = IsSupportedBy(ground.Bounds);
    }

    public void Update(float deltaSeconds, KeyboardState keyboard, Platform ground)
    {
        bool moveLeft = keyboard.IsKeyDown(Keys.A) || keyboard.IsKeyDown(Keys.Left);
        bool moveRight = keyboard.IsKeyDown(Keys.D) || keyboard.IsKeyDown(Keys.Right);
        int direction = (moveRight ? 1 : 0) - (moveLeft ? 1 : 0);
        Vector2 velocity = Velocity;
        velocity.X = direction * Tuning.PlayerMoveSpeed;

        bool jumpPressed = keyboard.IsKeyDown(Keys.Space) && _previousKeyboard.IsKeyUp(Keys.Space);
        if (jumpPressed && IsGrounded)
        {
            velocity.Y = -Tuning.PlayerJumpSpeed;
            IsGrounded = false;
        }

        if (!IsGrounded)
            velocity.Y = MathF.Min(velocity.Y + Tuning.Gravity * deltaSeconds, Tuning.MaxFallSpeed);

        Vector2 previousPosition = Position;
        Vector2 nextPosition = Position + velocity * deltaSeconds;
        nextPosition.X = Math.Clamp(nextPosition.X, 0f, Tuning.WindowWidth - Width);

        Rectangle groundBounds = ground.Bounds;
        bool overlapsHorizontally = nextPosition.X < groundBounds.Right && nextPosition.X + Width > groundBounds.Left;
        // Sweeping the feet across the ground top avoids tunnelling and integer rounding jitter.
        bool landed = velocity.Y >= 0f && overlapsHorizontally
            && previousPosition.Y + Height <= groundBounds.Top
            && nextPosition.Y + Height >= groundBounds.Top;

        IsGrounded = landed;
        if (landed)
        {
            nextPosition.Y = groundBounds.Top - Height;
            velocity.Y = 0f;
        }

        Position = nextPosition;
        Velocity = velocity;
        _previousKeyboard = keyboard;
    }

    private bool IsSupportedBy(Rectangle groundBounds) =>
        Position.Y + Height == groundBounds.Top
        && Position.X < groundBounds.Right
        && Position.X + Width > groundBounds.Left;

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        spriteBatch.Draw(pixel, Bounds, Color.White);
    }
}
