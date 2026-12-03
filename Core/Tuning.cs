namespace Crynxsoft.Core;

public static class Tuning
{
    public const int WindowWidth = 1280;
    public const int WindowHeight = 720;
    public const int UpdatesPerSecond = 60;
    public const int PlayerWidth = 32;
    public const int PlayerHeight = 64;
    public const float PlayerMoveSpeed = 320f;
    public const float PlayerJumpSpeed = 650f;
    public const float Gravity = 1800f;
    public const float MaxFallSpeed = 1000f;
    public const float PlayerSpawnX = 120f;
    public const int GroundHeight = 80;
    public const int GroundTop = WindowHeight - GroundHeight;
    public const float PlayerSpawnY = GroundTop - PlayerHeight;
}
