using Crynxsoft.Core;
using Microsoft.Xna.Framework;

namespace Crynxsoft.World;

public static class BlackoutDistrict
{
    public static LevelDefinition Definition { get; } = Create();
    private static LevelDefinition Create()
    {
        var platforms = new[]
        {
            P("P01",0,1120,800,80), P("P02",940,1120,620,80), P("P03",1720,1120,680,80),
            P("P04",360,1056,200,64), // Hurdle on safe introductory ground.
            P("P05",2400,1120,520,80), P("P06",3080,1040,380,40), P("P07",3620,960,480,40),
            P("P08",4260,960,800,40), P("P09",5220,1040,360,40), P("P10",5740,1120,260,80),
            P("P11",6000,1120,700,80), P("P12",7000,1120,700,80), P("P13",8260,1120,900,80),
            P("P14",9380,1056,420,40), P("P15",10000,1120,400,80),
            P("P16",10400,1120,720,80), P("P17",11320,1040,860,40), P("P18",12380,960,700,40),
            P("P19",13280,1040,900,40), P("P20",14380,1120,420,80),
            P("P21",14800,1120,680,80), P("P22",16040,1120,900,80), P("P23",17140,1040,600,40),
            P("P24",17900,960,640,40), P("P25",18700,1040,700,40),
            P("P26",19400,1120,440,80), P("P27",19840,1120,1160,80)
        };
        var main = platforms.Where(p => p.Id != "P04").ToArray();
        var route = new TraversalLink[main.Length - 1];
        for (int i = 0; i < route.Length; i++)
            route[i] = new(main[i].Id, main[i + 1].Id, main[i].Id is "P12" or "P21");
        return new LevelDefinition("BLACKOUT DISTRICT", Tuning.WorldWidth, Tuning.WorldHeight,
            new Vector2(120, 1056), new Vector2(20744, 960), platforms,
            new[]
            {
                D("D1",4790,920,1,4720,4860), D("D2",8960,1080,-1,8860,9040),
                D("D3",10840,1080,1,10720,10920), D("D4",11800,1000,-1,11700,11940),
                D("D5",13960,1000,1,13880,14080), D("D6",16640,1080,-1,16580,16780),
                D("D7",18360,920,1,18300,18440)
            },
            new[]
            {
                new LevelSection("EMERGENCY DEPARTURE",0,2400,1,"MOVE - JUMP - SHIFT DASH"),
                new LevelSection("INDUSTRIAL ROOFTOPS",2400,6000,2,"SECURITY PATROL AHEAD"),
                new LevelSection("COLLAPSED INFRASTRUCTURE",6000,10400,3,"RUN - JUMP - THEN DASH"),
                new LevelSection("RESTRICTED SECURITY SECTOR",10400,14800,4,"OBSERVE - TIME YOUR JUMP"),
                new LevelSection("ENERGY RELAY APPROACH",14800,19400,5,"RUN - JUMP - THEN DASH"),
                new LevelSection("EMERGENCY RELAY STATION",19400,21000,1,"REACH THE ENERGY RELAY")
            }, route);
    }
    private static PlatformDefinition P(string id, int x, int y, int width, int height) => new(id, new Rectangle(x, y, width, height));
    private static DroneDefinition D(string id, int x, int y, int direction, int min, int max) => new(id, new Vector2(x, y), direction, min, max);
}
