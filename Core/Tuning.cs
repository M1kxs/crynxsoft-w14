using Microsoft.Xna.Framework;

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
    public const int WorldWidth = WindowWidth;
    public const int WorldHeight = WindowHeight;
    public const float FallingRecoveryY = WorldHeight + PlayerHeight * 2;
    public const float CollisionContactTolerance = 0.001f;
    public const int SurfaceAccentHeight = 2;
    public const int DebugOutlineThickness = 1;

    // Temporary level layout data, kept separate from movement tuning above.
    public static readonly Rectangle StartingGround = new(0, GroundTop, 360, GroundHeight);
    public static readonly Rectangle CentralGround = new(460, GroundTop, 380, GroundHeight);
    public static readonly Rectangle FinalGround = new(940, GroundTop, 340, GroundHeight);
    public static readonly Rectangle ElevatedPlatformA = new(170, 560, 150, 24);
    public static readonly Rectangle ElevatedPlatformB = new(360, 480, 150, 24);
    public static readonly Rectangle ElevatedPlatformC = new(550, 400, 150, 24);
    public static readonly Rectangle ElevatedPlatformD = new(740, 320, 150, 24);
    public static readonly Rectangle ElevatedPlatformE = new(950, 480, 180, 24);
    public static readonly Rectangle SolidObstacle = new(780, 544, 40, 96);
}
