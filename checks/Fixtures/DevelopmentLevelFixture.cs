using Crynxsoft.World;
using Microsoft.Xna.Framework;

// Exact frozen Phase07 technical configuration, isolated from the default playable level.
internal static class DevelopmentLevelFixture
{
    public static LevelDefinition Definition { get; } = new("DEVELOPMENT FIXTURE", 7680, 1440,
        new Vector2(120, 1056), new Vector2(7424, 960),
        new[]
        {
            new PlatformDefinition("DEV01", new Rectangle(0, 1120, 1200, 80)),
            new PlatformDefinition("DEV02", new Rectangle(600, 1032, 180, 24)),
            new PlatformDefinition("DEV03", new Rectangle(840, 952, 180, 24)),
            new PlatformDefinition("DEV04", new Rectangle(1200, 1120, 460, 80)),
            new PlatformDefinition("DEV05", new Rectangle(1760, 1120, 840, 80)),
            new PlatformDefinition("DEV06", new Rectangle(1260, 1032, 180, 24)),
            new PlatformDefinition("DEV07", new Rectangle(1480, 952, 180, 24)),
            new PlatformDefinition("DEV08", new Rectangle(1700, 872, 180, 24)),
            new PlatformDefinition("DEV09", new Rectangle(1920, 872, 180, 24)),
            new PlatformDefinition("DEV10", new Rectangle(2300, 1032, 180, 24)),
            new PlatformDefinition("DEV11", new Rectangle(2600, 1120, 600, 80)),
            new PlatformDefinition("DEV12", new Rectangle(3440, 1120, 660, 80)),
            new PlatformDefinition("DEV13", new Rectangle(4100, 1120, 520, 80)),
            new PlatformDefinition("DEV14", new Rectangle(4980, 1120, 420, 80)),
            new PlatformDefinition("DEV15", new Rectangle(5200, 1024, 8, 96)),
            new PlatformDefinition("DEV16", new Rectangle(5400, 1120, 1400, 80)),
            new PlatformDefinition("DEV17", new Rectangle(5480, 1032, 180, 24)),
            new PlatformDefinition("DEV18", new Rectangle(5660, 952, 180, 24)),
            new PlatformDefinition("DEV19", new Rectangle(5840, 872, 180, 24)),
            new PlatformDefinition("DEV20", new Rectangle(6020, 792, 180, 24)),
            new PlatformDefinition("DEV21", new Rectangle(6200, 712, 180, 24)),
            new PlatformDefinition("DEV22", new Rectangle(6380, 632, 180, 24)),
            new PlatformDefinition("DEV23", new Rectangle(6560, 552, 180, 24)),
            new PlatformDefinition("DEV24", new Rectangle(6800, 1120, 880, 80)),
            new PlatformDefinition("DEV25", new Rectangle(6800, 712, 180, 24)),
            new PlatformDefinition("DEV26", new Rectangle(7020, 872, 180, 24)),
            new PlatformDefinition("DEV27", new Rectangle(7240, 1032, 180, 24)),
        },
        new[]
        {
            new DroneDefinition("A",new Vector2(2050,1080),1,1980,2240),
            new DroneDefinition("B",new Vector2(3760,1080),-1,3600,4000),
            new DroneDefinition("C",new Vector2(5900,832),1,5840,5972)
        });
    public static Level Create() => new(Definition);
}