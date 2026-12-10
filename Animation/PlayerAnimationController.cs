using Crynxsoft.Core;

namespace Crynxsoft.Animation;

public enum PlayerPose { Idle, Running, Rising, Falling, Dashing, Landing }

/// <summary>Presentation state derived from the resolved player. Never drives movement.</summary>
public sealed class PlayerAnimationController
{
    private int _attempt;
    private bool _wasGrounded = true;
    private float _frameProgress;
    private float _landingRemaining;
    public PlayerPose Pose { get; private set; }
    public int Frame { get; private set; } = 8;

    public void Update(float seconds, GameSession session)
    {
        if (_attempt != session.AttemptNumber)
        {
            _attempt = session.AttemptNumber;
            _frameProgress = _landingRemaining = 0;
            _wasGrounded = session.Player.IsGrounded;
            Pose = PlayerPose.Idle;
            Frame = 8;
            return;
        }
        if (session.State != GameState.Playing) return;

        var player = session.Player;
        if (!_wasGrounded && player.IsGrounded) _landingRemaining = 0.10f;
        _wasGrounded = player.IsGrounded;
        _landingRemaining = MathF.Max(0, _landingRemaining - seconds);
        PlayerPose next;
        if (player.IsDashing) next = PlayerPose.Dashing;
        else if (!player.IsGrounded) next = player.Velocity.Y < 0 ? PlayerPose.Rising : PlayerPose.Falling;
        else if (_landingRemaining > 0) next = PlayerPose.Landing;
        else next = MathF.Abs(player.Velocity.X) > 35 ? PlayerPose.Running : PlayerPose.Idle;

        if (next != Pose) _frameProgress = 0;
        Pose = next;
        float frameRate = Pose == PlayerPose.Running
            ? Math.Clamp(MathF.Abs(player.Velocity.X) / 55f, 4f, 14f) : 2f;
        int frameCount = Pose == PlayerPose.Running ? 8 : 2;
        _frameProgress = (_frameProgress + seconds * frameRate) % frameCount;
        Frame = Pose switch
        {
            PlayerPose.Running => (int)_frameProgress,
            PlayerPose.Rising => 10,
            PlayerPose.Falling => 11,
            PlayerPose.Dashing => 12,
            PlayerPose.Landing => 13,
            _ => 8 + (int)_frameProgress
        };
    }
}
