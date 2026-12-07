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
    private bool _dashConsumedAirAllowance;

    public Vector2 Position { get; private set; }
    public Vector2 Center => Position + new Vector2(Width * 0.5f, Height * 0.5f);
    public Vector2 PreviousPosition { get; private set; }
    public MotionPath ContactPath { get; } = new();
    public Vector2 Velocity { get; private set; }
    public int Width => Tuning.PlayerWidth;
    public int Height => Tuning.PlayerHeight;
    public Rectangle Bounds => new((int)MathF.Floor(Position.X), (int)MathF.Floor(Position.Y), Width, Height);
    public bool IsGrounded { get; private set; }
    public bool IsDashing { get; private set; }
    public int FacingDirection { get; private set; } = Tuning.DefaultFacingDirection;
    public int DashDirection { get; private set; } = Tuning.DefaultFacingDirection;
    public float DashRemainingSeconds { get; private set; }
    public float CooldownRemainingSeconds { get; private set; }
    public int AirDashesRemaining { get; private set; } = Tuning.MaxAirDashes;
    public bool WasResetThisUpdate { get; private set; }

    public Player(Vector2 spawnPosition, IReadOnlyList<Platform> platforms, KeyboardState initialKeyboard = default)
    {
        Position = PreviousPosition = spawnPosition;
        ContactPath.Reset(spawnPosition);
        _previousKeyboard = initialKeyboard;
        RefreshSupport(platforms);
    }

    // The spawn argument is retained for existing simulation fixtures; only explicit Reset uses a spawn.
    public void Update(float deltaSeconds, KeyboardState keyboard, IReadOnlyList<Platform> platforms,
        float worldWidth, Vector2 spawnPosition)
    {
        if (!float.IsFinite(deltaSeconds) || deltaSeconds < 0f)
            throw new ArgumentOutOfRangeException(nameof(deltaSeconds));

        PreviousPosition = Position;
        ContactPath.Reset(Position, deltaSeconds);
        WasResetThisUpdate = false;
        RefreshSupport(platforms);
        int direction = (keyboard.IsKeyDown(Keys.D) || keyboard.IsKeyDown(Keys.Right) ? 1 : 0)
            - (keyboard.IsKeyDown(Keys.A) || keyboard.IsKeyDown(Keys.Left) ? 1 : 0);
        if (direction != 0) FacingDirection = direction;
        bool jumpPressed = keyboard.IsKeyDown(Keys.Space) && _previousKeyboard.IsKeyUp(Keys.Space);
        bool dashPressed = ShiftDown(keyboard) && !ShiftDown(_previousKeyboard);
        bool ignoreJump = IsDashing;
        if (dashPressed && !IsDashing && CooldownRemainingSeconds == 0f
            && (IsGrounded || AirDashesRemaining > 0))
        {
            IsDashing = true;
            ignoreJump = true;
            DashDirection = direction == 0 ? FacingDirection : direction;
            DashRemainingSeconds = Tuning.DashDuration;
            Velocity = new Vector2(DashDirection * Tuning.DashSpeed, 0f);
            _dashConsumedAirAllowance = false;
            CountAirDash();
        }

        float ordinaryTime = deltaSeconds;
        if (IsDashing)
        {
            float dashTime = MathF.Min(deltaSeconds, DashRemainingSeconds);
            Vector2 dashVelocity = new(DashDirection * Tuning.DashSpeed, 0f);
            Vector2 beforeDash = Position;
            Position = CollisionSystem.MoveHorizontal(Position, ref dashVelocity,
                Width, Height, dashTime, worldWidth, platforms);
            bool blocked = dashVelocity.X == 0f;
            // A blocked sweep reports the exact contact position; use travel time to resume gravity.
            float consumedTime = blocked ? MathF.Min(dashTime,
                MathF.Abs(Position.X - beforeDash.X) / Tuning.DashSpeed) : dashTime;
            ContactPath.AppendHorizontal(Position, consumedTime, Position.X - beforeDash.X);
            DashRemainingSeconds = MathF.Max(0f, DashRemainingSeconds - consumedTime);
            Velocity = dashVelocity;
            RefreshSupport(platforms);
            CountAirDash();
            ordinaryTime = MathF.Max(0f, deltaSeconds - consumedTime);
            if (blocked || DashRemainingSeconds <= Tuning.TimerTolerance)
            {
                IsDashing = false;
                DashRemainingSeconds = 0f;
                CooldownRemainingSeconds = Tuning.DashCooldown;
                Velocity = new Vector2(blocked ? 0f : DashDirection * Tuning.MaxRunSpeed
                    * Tuning.DashExitSpeedMultiplier, 0f);
            }
            else ordinaryTime = 0f;
        }

        if (!IsDashing)
        {
            if (ordinaryTime > 0f)
                MoveOrdinary(ordinaryTime, direction, jumpPressed && !ignoreJump, platforms, worldWidth);
            CooldownRemainingSeconds = MathF.Max(0f, CooldownRemainingSeconds - ordinaryTime);
            if (CooldownRemainingSeconds <= Tuning.TimerTolerance) CooldownRemainingSeconds = 0f;
        }
        _previousKeyboard = keyboard;

        // Falling is now a GameSession defeat condition. Reset is explicit, never automatic.
    }

    public void Reset(Vector2 spawnPosition, IReadOnlyList<Platform> platforms, KeyboardState keyboard = default)
    {
        Position = PreviousPosition = spawnPosition;
        ContactPath.Reset(spawnPosition);
        Velocity = Vector2.Zero;
        IsDashing = false;
        DashRemainingSeconds = CooldownRemainingSeconds = 0f;
        AirDashesRemaining = Tuning.MaxAirDashes;
        FacingDirection = DashDirection = Tuning.DefaultFacingDirection;
        _dashConsumedAirAllowance = false;
        WasResetThisUpdate = true;
        _previousKeyboard = keyboard;
        RefreshSupport(platforms);
    }

    private static bool ShiftDown(KeyboardState keyboard) =>
        keyboard.IsKeyDown(Keys.LeftShift) || keyboard.IsKeyDown(Keys.RightShift);

    private void RefreshSupport(IReadOnlyList<Platform> platforms)
    {
        IsGrounded = Velocity.Y >= 0f && CollisionSystem.HasSupport(Position, Width, Height, platforms);
        if (IsGrounded)
        {
            AirDashesRemaining = Tuning.MaxAirDashes;
            _dashConsumedAirAllowance = false;
        }
    }

    private void CountAirDash()
    {
        if (!IsGrounded && !_dashConsumedAirAllowance)
        {
            AirDashesRemaining = Math.Max(0, AirDashesRemaining - 1);
            _dashConsumedAirAllowance = true;
        }
    }

    private void MoveOrdinary(float seconds, int direction, bool jumpPressed,
        IReadOnlyList<Platform> platforms, float worldWidth)
    {
        float phaseStart = ContactPath.Elapsed;
        float startY = Position.Y;
        bool groundedAtStart = IsGrounded;
        float acceleration = groundedAtStart ? Tuning.GroundAcceleration : Tuning.AirAcceleration;
        float deceleration = groundedAtStart ? Tuning.GroundDeceleration : Tuning.AirDeceleration;
        float braking = groundedAtStart ? Tuning.DirectionChangeDeceleration : Tuning.AirDirectionChangeDeceleration;
        float remaining = seconds;
        if (direction != 0 && Velocity.X * direction < 0f)
        {
            float brakeTime = MathF.Min(remaining, MathF.Abs(Velocity.X) / braking);
            MoveHorizontalToward(0f, braking, brakeTime, platforms, worldWidth);
            remaining -= brakeTime;
        }
        if (remaining > 0f)
            MoveHorizontalToward(direction * Tuning.MaxRunSpeed,
                direction == 0 ? deceleration : acceleration, remaining, platforms, worldWidth);

        // Check the resolved position before allowing a jump; no coyote time is added.
        RefreshSupport(platforms);
        Vector2 velocity = Velocity;
        if (jumpPressed && IsGrounded)
        {
            velocity.Y = -Tuning.PlayerJumpSpeed;
            IsGrounded = false;
        }
        if (!IsGrounded)
            velocity.Y = MathF.Min(velocity.Y + Tuning.Gravity * seconds, Tuning.MaxFallSpeed);
        float verticalSpeed = velocity.Y;
        Position = CollisionSystem.MoveVertical(Position, ref velocity, Width, Height, seconds, platforms);
        ContactPath.ApplyVertical(phaseStart, seconds, startY, Position.Y, verticalSpeed);
        Velocity = velocity;
        RefreshSupport(platforms);
    }

    private void MoveHorizontalToward(float target, float rate, float seconds,
        IReadOnlyList<Platform> platforms, float worldWidth)
    {
        float start = Velocity.X;
        float timeToTarget = MathF.Abs(target - start) / rate;
        float acceleratingTime = MathF.Min(seconds, timeToTarget);
        float end = timeToTarget <= seconds ? target
            : start + MathF.Sign(target - start) * rate * acceleratingTime;
        // Integrate each linear velocity segment so acceleration distance does not depend on frame count.
        float displacement = (start + end) * 0.5f * acceleratingTime + end * (seconds - acceleratingTime);
        Vector2 sweepVelocity = new(seconds > 0f ? displacement / seconds : 0f, Velocity.Y);
        Position = CollisionSystem.MoveHorizontal(Position, ref sweepVelocity,
            Width, Height, seconds, worldWidth, platforms);
        ContactPath.AppendHorizontal(Position, seconds, displacement);
        Velocity = new Vector2(displacement != 0f && sweepVelocity.X == 0f ? 0f : end, Velocity.Y);
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel) => spriteBatch.Draw(pixel, Bounds, Color.White);
}
