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
    public const int GroundTop = 1120;
    public const float PlayerSpawnY = GroundTop - PlayerHeight;
    public const int WorldWidth = 7680;
    public const int WorldHeight = 1440;
    public const float DefeatThresholdMargin = PlayerHeight * 2;
    public const float DefeatThresholdY = WorldHeight + DefeatThresholdMargin;
    // Historical fixture coordinate retained; crossing it no longer respawns the player.
    public const float FallingRecoveryY = DefeatThresholdY;
    public const int GoalRelayWidth = 96;
    public const int GoalRelayHeight = 160;
    public const int GoalRelayActivationWidth = 80;
    public const int GoalRelayActivationHeight = 120;
    public const int GoalRelayWorldEdgeMargin = 160;
    public const float ResultOverlayOpacity = 0.78f;
    public const int HudMargin = 24;
    public const float ObjectiveHintDuration = 5f;
    public const int InitialAttemptNumber = 1;
    public const int RelayFrameInset = 6;
    public const int RelaySymbolUnit = 8;
    public const float RelayColumnOpacity = 0.3f;
    public static readonly Color RelayActivatedColor = Color.LightGreen;
    public static readonly Color UiPanelColor = new(14, 29, 47);
    public static readonly Color UiMutedColor = new(170, 190, 210);
    public const int UiSmallScale = 2;
    public const int UiMediumScale = 3;
    public const int UiLargeScale = 4;
    public const int UiTimeScale = 5;
    public static readonly Rectangle ObjectivePanel = new(HudMargin, HudMargin, 480, 104);
    public static readonly Rectangle TimerPanel = new(WindowWidth - HudMargin - 220, HudMargin, 220, 104);
    public static readonly Rectangle ControlsPanel = new(HudMargin, WindowHeight - HudMargin - 36, WindowWidth - HudMargin * 2, 36);
    public static readonly Rectangle HintPanel = new(360, 144, 560, 72);
    public static readonly Rectangle ResultPanel = new(260, 160, 760, 400);
    public const float CollisionContactTolerance = 0.001f;
    public const int SurfaceAccentHeight = 2;
    public const int DebugOutlineThickness = 1;
    public const int ElevatedPlatformHeight = 24;

    public const float CameraFollowSharpnessX = 8f;
    public const float CameraFollowSharpnessY = 5f;
    public const float CameraDeadZoneWidth = 160f;
    public const float CameraDeadZoneHeight = 120f;
    public const float CameraLookAheadMax = 280f;
    public const float CameraLookAheadTime = 0.30f;
    public const float CameraLookAheadSharpness = 10f;
    public const float CameraLookAheadMinSpeed = 80f;
    public const float CameraHorizontalAnchor = 0.45f;
    public const float CameraVerticalAnchor = 0.55f;
    public const float CameraSafeMarginX = 64f;
    public const float CameraSafeMarginY = 48f;
    public const int CameraDebugMarkerSize = 8;

    public const int DroneWidth = 48;
    public const int DroneHeight = 40;
    public const float DronePatrolSpeed = 150f;
    public const float DroneObstacleProbeDistance = 12f;
    public const float DroneEdgeProbeDistance = 10f;
    public const float DroneSupportProbeDepth = 4f;
    public const float DroneBoundaryTolerance = 0.1f;
    public const float DroneContactIndicatorDuration = 0.20f;
    public const int DroneArmourInset = 4;
    public const int DronePanelWidth = 6;
    public const int DroneSensorWidth = 12;
    public const int DroneSensorHeight = 6;
    public const int DroneAccentHeight = 2;
    public const int DroneDebugProbeWidth = 2;
    public const int DroneDebugOffset = 8;
    public const int DroneDirectionMarkerLength = 14;
    public static readonly Color DroneBodyColor = new(28, 38, 53);
    public static readonly Color DroneOutlineColor = Color.SlateGray;
    public static readonly Color DronePanelColor = Color.Silver;
    public static readonly Color DroneSensorColor = Color.Crimson;
    public static readonly Color DroneDebugBoundsColor = Color.Red;
    public static readonly Rectangle DroneContactIndicator = new(WindowWidth - 116, 16, 100, 8);

    // Positions/ranges are level data. Every tuple produces an independent drone instance.
    public static IReadOnlyList<(Vector2 Position, int Direction, float MinX, float MaxX)> DroneSpawns { get; }
        = Array.AsReadOnly(new[]
        {
            (new Vector2(2050, GroundTop - DroneHeight), 1, 1980f, 2240f),
            (new Vector2(3760, GroundTop - DroneHeight), -1, 3600f, 4000f),
            (new Vector2(5900, 872 - DroneHeight), 1, 5840f, 5972f)
        });

    // Explicit, hand-authored development layout. Camera movement never changes this data.
    public static IReadOnlyList<Rectangle> LevelGeometry { get; } = Array.AsReadOnly(new[]
    {
        // A: acceleration corridor and optional steps.
        new Rectangle(0, GroundTop, 1200, GroundHeight),
        new Rectangle(600, 1032, 180, 24),
        new Rectangle(840, 952, 180, 24),
        // B: precision platforms and a moderate ground gap.
        new Rectangle(1200, GroundTop, 460, GroundHeight),
        new Rectangle(1760, GroundTop, 840, GroundHeight),
        new Rectangle(1260, 1032, 180, 24),
        new Rectangle(1480, 952, 180, 24),
        new Rectangle(1700, 872, 180, 24),
        new Rectangle(1920, 872, 180, 24),
        new Rectangle(2300, 1032, 180, 24),
        // C: long approaches around a 240px gap.
        new Rectangle(2600, GroundTop, 600, GroundHeight),
        new Rectangle(3440, GroundTop, 660, GroundHeight),
        // D: 360px dash gap and a thin, jumpable solid obstacle.
        new Rectangle(4100, GroundTop, 520, GroundHeight),
        new Rectangle(4980, GroundTop, 420, GroundHeight),
        new Rectangle(5200, 1024, 8, 96),
        // E: ground fallback plus a reachable ascending route.
        new Rectangle(5400, GroundTop, 1400, GroundHeight),
        new Rectangle(5480, 1032, 180, 24),
        new Rectangle(5660, 952, 180, 24),
        new Rectangle(5840, 872, 180, 24),
        new Rectangle(6020, 792, 180, 24),
        new Rectangle(6200, 712, 180, 24),
        new Rectangle(6380, 632, 180, 24),
        new Rectangle(6560, 552, 180, 24),
        // F: safe descending steps and boundary stopping area.
        new Rectangle(6800, GroundTop, 880, GroundHeight),
        new Rectangle(6800, 712, 180, 24),
        new Rectangle(7020, 872, 180, 24),
        new Rectangle(7240, 1032, 180, 24)
    });
}
