using Godot;
using static Bellflower.Shop;
namespace Bellflower;

public partial class Main
{
    readonly record struct Stop(string Label,string Note,Vector2 At,Key Key,bool Race=false);
    readonly Stop[] _places=[
        new("Home garage","Work on your car or switch keys.",new(591,411),Key.G),
        new("Orbit Drive-In","Meet drivers from 7:30 PM. Go straight there anytime.",new(476,527),Key.O),
        new("Bellflower Speed Shop","Buy new parts that fit your car.",new(717,510),Key.S),
        new("Alameda Auto Wrecking","Pull parts in the yard or buy a project car.",new(303,391),Key.Y),
        new("Fairgrounds","Weekend swap meet. New stock each morning.",new(782,263),Key.F),
        new("Harbor Dragway","Quarter-mile drags, burnouts, brackets and time trials.",new(666,691),Key.Key1,true),
        new("Bellflower Boulevard","Sprint past the neon on the boulevard.",new(756,391),Key.Key2,true),
        new("Bluff Run","Watch the tight right-handers above the water.",new(179,552),Key.Key3,true),
        new("Canyon Road","Brake early for the hairpins.",new(421,225),Key.Key4,true),
        new("Foundry District","An industrial mile through the port.",new(396,653),Key.Key5,true)
    ];
    int _place=1;
    void City()
    {
        if(_game.Active==null){Ledger();return;}
        SetPage(Page.City);_garage?.Root.Hide();
    }
    void Visit(int i)
    {
        _place=i;
        switch(i) {
            case 0:Home();break;
            case 1:Orbit();break;
            case 2:Store();break;
            case 3:Market(Source.Yard);break;
            case 4:Market(Source.Swap);break;
            default:CourseBoard((Route)(i-5));break;
        }
    }
    void DrawCity()
    {
        var red=ColorOf("a02d1d");var blue=ColorOf("1d5b60");
        var line=Opacity(ColorOf("7e6749"),.43);
        var map=R(0,0,1055,900);
        var paper=Art("Ledger");
        DrawTextureRectRegion(paper,map,new Rect2(paper.GetSize()*P(.15,.032),paper.GetSize()*P(.651,.942)));
        void Road(Vector2[] route,Color c,float width)
        {
            DrawPolyline(route,Opacity(Rule,.6),width+3,true);
            DrawPolyline(route,c,width,true);
        }
        // A folded, fictional strip map. The course polylines identify the five venues.
        Random rand=new(124);
        for(int i=0;i<38;i++) {
            float start=171+rand.Next(107);
            var x=51+i*26;
            DrawLine(P(x,start),P(x,743+rand.Next(62)),line,i%6==0?2.2f:1,true);
        }
        for(int i=0;i<29;i++){
            var y=195+i*22;
            DrawLine(P(26+rand.Next(87),y),P(1033,y),line,i%4==0?2.35f:1f,true);
        }
        for(int i=0;i<17;i++) {
            Vector2[] heights=new Vector2[47];
            for(int n=0;n<heights.Length;n++)
                heights[n]=P(18+13*n,187+i*8.7+35*Math.Sin(n*.171)+27*Math.Sin(n*.136+i*.13)+17*Math.Cos(n*.73-i*.06));
            DrawPolyline(heights,Opacity(blue,.196),2.1f,true);
        }
        Vector2[] coast=[P(-1,314),P(82,418),P(97,513),P(154,586),P(185,654),P(232,692),P(257,763),
            P(367,781),P(441,755),P(497,766),P(562,815),P(642,797),P(661,771),P(693,796),P(701,814),
            P(782,825),P(843,857),P(979,868),P(1052,893),P(1052,904),P(-1,904)];
        DrawColoredPolygon(coast,ColorOf("6a9fa2"));
        DrawPolyline(coast,blue,3,true);
        for(int j=0;j<5;j++) DrawPolyline(coast.Select(a=>a+P(-9-j*6,8+j*6)).ToArray(),Opacity(White,.27/(1+j*.27)),1.35f,true);
        for(int j=0;j<6;j++) DrawRect(R(310+31*j,735-(j%2)*16,19,59),ColorOf("ceb998"));
        var pike=ColorOf("e6c577");var way=ColorOf("fceac3");
        Road([P(47,299),P(265,343),P(471,330),P(591,343),P(765,321),P(1033,313)],way,6);
        Road([P(207,174),P(296,367),P(451,476),P(570,475),P(794,579),P(1014,611)],pike,10);
        Road([P(543,197),P(563,298),P(590,412),P(601,573),P(591,726),P(607,793)],way,7);
        Road([P(839,178),P(781,264),P(731,312),P(714,467),P(749,589),P(851,715),P(910,823)],pike,9);
        Road([P(181,552),P(257,606),P(396,653),P(512,688),P(712,681),P(991,704)],way,7);
        Road([P(224,438),P(319,482),P(453,525),P(700,511),P(1034,482)],way,6);
        Road([P(485,320),P(476,527),P(408,573),P(398,672)],way,6);
        Color course=ColorOf("ba4832");
        Road([P(578,691),P(834,691)],course,6);
        Road([P(643,423),P(702,391),P(768,391),P(875,429),P(954,431)],course,5);
        Road([P(141,426),P(145,499),P(179,552),P(211,569),P(201,596),P(232,640),P(283,664)],course,5);
        Road([P(276,261),P(316,271),P(327,211),P(366,205),P(385,240),P(421,225),P(472,254),P(477,290)],course,5);
        Road([P(313,547),P(368,568),P(396,584),P(396,653),P(426,675),P(503,680)],course,5);
        Fill(R(38,26,832,132),ColorOf("eddabc"),3);
        Text("Bellflower",51,18,83,blue,Script,443);
        Text("AND VICINITY",426,68,27,Ink,Bold,335);
        Text("SOUTHERN CALIFORNIA      /      MOTORIST’S GUIDE     •     1969 EDITION",58,117,21,red,Bold,751);
        RuleAt(51,158,969,blue,3);RuleAt(51,164,969,blue,1);
        Text("N",965,54,28,blue,Bold);
        DrawColoredPolygon([P(971,81),P(958,135),P(971,120),P(984,135)],blue);
        DrawColoredPolygon([P(971,81),P(971,120),P(984,135)],Ink);
        Text("Pacific",50,711,36,Opacity(White,.843),Italic);Text("Ocean",88,757,36,Opacity(White,.843),Italic);
        Text("L O N G   B E A C H",530,744,17,Ink,Bold);
        Text("N O R W A L K",853,267,15,Rule,Bold);
        Text("D O W N E Y",563,229,15,Rule,Bold);
        Text("S A N   P E D R O",267,704,15,Rule,Bold);
        Text("A R T E S I A",852,530,15,Rule,Bold);
        int selected=_place;
        for(int i=0;i<_places.Length;i++) {
            int n=i;
            var stop=_places[i];
            float x=stop.At.X,y=stop.At.Y;
            var box=R(x-31,y-35,Math.Min(245,Width(stop.Label,22,Bold)+78),65);
            bool hot=Hit(box,"Map "+stop.Label,()=>Visit(n),stop.Key);
            if(hot)selected=i;
            // The labels sit on a cream knockout so roads never cross the type.
            var label=stop.Label switch {"Bellflower Speed Shop"=>"Speed Shop","Alameda Auto Wrecking"=>"Wrecking yard","Bellflower Boulevard"=>"Bellflower Blvd",_=>stop.Label};
            var area=R(x+11,y-19,Width(label,21,Bold)+30,38);
            Fill(area,hot?Dark:ColorOf("f9e9cb"),4,3);
            DrawCircle(stop.At,24,Ink);DrawCircle(stop.At,22,Cream);DrawCircle(stop.At,19,stop.Race?red:blue);
            Centered((i+1).ToString(),x-17,y-15,34,23,Cream,Bold);
            Text(label,x+31,y-14,21,hot?Cream:Ink,Bold);
        }
        Fill(R(382,823,645,49),Panel,5,3);
        Text(_places[selected].Note,401,834,21,Cream,Medium,604);
        Fill(R(1052,0,548,900),Dark);Bar(1052,0,900,Amber,4);
        Text(_game.ShortDate+"   "+_game.Time,1089,38,21,Cream,Type,289);
        Right(Money(_game.Cash),1370,23,193,36,Amber,Bold);
        Text("Around town",1088,82,26,Gold,Bold);
        for(int i=0;i<_places.Length;i++) {
            int n=i;var p=_places[i];
            if(i==5)Text("Race courses",1088,404,26,Gold,Bold);
            float y=i<5?126+i*52:445+(i-5)*52;
            var box=R(1084,y,480,48);
            bool hot=Hit(box,p.Label,()=>Visit(n),p.Key);
            if(hot||selected==n) {
                selected=n;
                Fill(box,Active,5);
            } else RuleAt(1092,y+47,460);
            Text(Pad(i+1),1097,y+11,20,Faint,Bold);
            Text(p.Label,1145,y+8,24,Cream,Medium,292);
            if(i==1&&Listings(Source.Trunk).Length>0)Right("OFFER",1422,y+12,76,17,Gold,Bold);
            if(i==4&&!_game.Weekend)Right("CLOSED",1422,y+12,76,17,Dim,Bold);
            Right(ShortKey(p.Key),1505,y+11,43,20,Faint,Bold);
        }
        Button(R(1088,733,230,53),"Time slips",Book,Key.L);
        Button(R(1331,733,230,53),"Newspaper",Ledger,Key.N);
        Button(R(1088,800,230,53),"Next morning",SleepUntilMorning,Key.R);
        Button(R(1331,800,230,53),"Work  +"+Money(_game.JobPay),StartShift,Key.W);
        BackButton(Home,"Garage",27,824,191);
    }
}
