using static System.Math;

namespace Bellflower;

public enum Route { Harbor, Boulevard, Bluff, Canyon, Foundry }
public enum RaceKind { HeadsUp, Bracket, Street, Practice, TimeTrial, Invitational, PinkSlip, Burnout }
public enum Light { Night, Sunset, Day }
public readonly record struct Bend(double Start, double End, double Radius);
public readonly record struct RoadPoint(double X, double Y, double Z, double Heading, double Curvature, double Slope)
{
    public RoadPoint Offset(double side) => this with { X = X + Cos(Heading)*side, Z = Z + Sin(Heading)*side };
}

public sealed class Course
{
    public static readonly Course[] All = [
        new(Route.Harbor, "Harbor Dragway", "Standing quarter", "Stage on the line. Leave on green.", 402.336, 9, []),
        new(Route.Boulevard, "Bellflower Boulevard", "Downtown sprint", "A broad right after the diner leads to a sweeping left.", 1220, 8.0,
            [new(192,376,322),new(455,660,-283),new(755,902,-329),new(944,1090,258)]),
        new(Route.Bluff, "Bluff Run", "Coast road", "Watch the ocean side. The bluff tightens at the second bend.", 1870, 6.4,
            [new(148,345,-238),new(410,560,135),new(590,686,195),new(735,958,-186),new(1010,1238,-284),
             new(1260,1432,131),new(1480,1660,230),new(1694,1808,-215)]),
        new(Route.Canyon, "Canyon Road", "Hill climb", "Brake before each hairpin. Let the car settle between turns.", 2240, 5.8,
            [new(138,270,-120),new(312,443,76),new(498,659,151),new(684,842,-81),new(858,978,-196),
             new(1068,1200,62),new(1275,1454,-148),new(1499,1668,-94),new(1710,1830,79),new(1870,2026,120),new(2049,2160,-152)]),
        new(Route.Foundry, "Foundry District", "Industrial mile", "Two fast straights. Leave room to brake at the rail yard.", 1609.344, 7.6,
            [new(411,562,112),new(650,802,-113),new(1182,1320,-199),new(1356,1501,210)])
    ];
    public static Course Get(Route route) => All[(int)route];
    public readonly Route Route;
    public readonly string Name, Style, Tip;
    public readonly double Length, Width;
    public readonly Bend[] Bends;
    public bool Drag => Route == Route.Harbor;
    public string Distance => Drag ? "¼ mile" : $"{Length / 1609.344:0.00} mi";
    public double Lane => Drag ? (Width-.5)*.5 : Width * .38;
    const int Origin = 160;
    readonly RoadPoint[] _road;
    Course(Route route, string name, string style, string tip, double length, double width, Bend[] bends)
    {
        Route = route; Name = name; Style = style; Tip = tip; Length = length; Width = width; Bends = bends;
        _road = new RoadPoint[Origin+(int)length+601];
        double x=0, y=0, z=Origin, theta=0;
        for(int i=0; i<_road.Length; i++) {
            double s = i-Origin;
            double k = 0;
            foreach (var b in bends) {
                if (s < b.Start || s > b.End) continue;
                var u = Clamp(Min(s-b.Start,b.End-s)/26,0,1);
                k = u*u*(3-2*u) / b.Radius;
            }
            double gradient = route switch {
                Route.Canyon => .034 + .043*Sin(s/99) - .021*Cos(s/58),
                Route.Bluff => .028*Sin(s/112) + .017*Sin(s/53),
                Route.Foundry => .008*Sin(s/92),
                _ => 0
            };
            _road[i] = new(x,y,z,theta,k,gradient);
            theta+=k; x+=Sin(theta); z-=Cos(theta); y+=gradient;
        }
    }
    public RoadPoint At(double s, double side = 0)
    {
        double position = Clamp(s+Origin,0,_road.Length-1.01);
        int i = (int)position; double t=position-i;
        var a=_road[i]; var b=_road[i+1];
        return new RoadPoint(a.X+(b.X-a.X)*t, a.Y+(b.Y-a.Y)*t, a.Z+(b.Z-a.Z)*t,
            a.Heading+(b.Heading-a.Heading)*t, a.Curvature+(b.Curvature-a.Curvature)*t, a.Slope+(b.Slope-a.Slope)*t).Offset(side);
    }
    public Bend? NextBend(double s)
    {
        foreach (var b in Bends) if (b.End > s) return b;
        return null;
    }
}
