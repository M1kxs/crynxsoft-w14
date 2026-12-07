using Microsoft.Xna.Framework;

namespace Crynxsoft.Core;

public static class Tuning
{
    public const int WindowWidth = 1280;
    public const int WindowHeight = 720;
    public const int UpdatesPerSecond = 60;
    public const int PlayerWidth = 32;
    public const int PlayerHeight = 64;
    public const float MaxRunSpeed = 720f;
    public const float GroundAcceleration = 2400f;
    public const float GroundDeceleration = 3000f;
    public const float DirectionChangeDeceleration = 4200f;
    public const float AirAcceleration = 1200f;
    public const float AirDeceleration = 350f;
    public const float AirDirectionChangeDeceleration = 1800f;
    public const float DashSpeed = 1500f;
    public const float DashDuration = 0.16f;
    public const float DashCooldown = 0.85f;
    public const float DashExitSpeedMultiplier = 1f;
    public const int MaxAirDashes = 1;
    public const int DefaultFacingDirection = 1;
    public const float TimerTolerance = 0.000001f;
    public const float SpeedTrailThreshold = 480f;
    public const float TrailSpawnInterval = 0.025f;
    public const float TrailLifetime = 0.18f;
    public const int MaxTrailCount = 12;
    public const float TrailInitialOpacity = 0.35f;
    public const float DashTrailOpacityMultiplier = 1.8f;
    public const int DebugBarX = 16;
    public const int DebugBarY = 16;
    public const int DebugBarWidth = 160;
    public const int DebugBarHeight = 8;
    public const int DebugBarSpacing = 14;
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
    public static readonly Rectangle FinalGround = new(1080, GroundTop, 200, GroundHeight);
    public static readonly Rectangle ElevatedPlatformA = new(170, 552, 150, 24);
    public static readonly Rectangle ElevatedPlatformB = new(360, 480, 150, 24);
    public static readonly Rectangle ElevatedPlatformC = new(550, 400, 150, 24);
    public static readonly Rectangle ElevatedPlatformD = new(740, 320, 150, 24);
    public static readonly Rectangle ElevatedPlatformE = new(950, 480, 180, 24);
    public static readonly Rectangle SolidObstacle = new(780, 544, 40, 96);
}
