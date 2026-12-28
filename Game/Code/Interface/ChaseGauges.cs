using Godot;
using static Bellflower.Shop;
using static System.Math;
namespace Bellflower;

public partial class Main
{
    static readonly Color DialInk=ColorOf("fff0cf"),DialRed=ColorOf("ff5434"),DialDark=ColorOf("111212");
    static readonly Color LampOff=ColorOf("552a13"),DialTrim=ColorOf("655f50"),DialInset=ColorOf("090a09"),NeedleEdge=ColorOf("ff9763"),NeedleCap=ColorOf("393735");
    static readonly Vector2 SpeedCenter=new(1233,762),TachCenter=new(1470,762),GearCenter=new(1351,836);
    const double SweepStart=145*PI/180, SweepSpan=250*PI/180;
    static Vector2 DialVector(double fraction)=>Vector2.FromAngle((float)(SweepStart+SweepSpan*Clamp(fraction,0,1)));

    void ChaseGauges(Drive car)
    {
        // Keep both faces stationary through the run, including during overrev.
        var speed=Speed(car.Mph);
        int thousands=Max(5,(int)Ceiling(car.Setup.Limit/1000));
        double rpmScale=1000.0*thousands;
        var face=Art("Instrument");
        DrawTextureRect(face,R(SpeedCenter.X-116,SpeedCenter.Y-116,232,232),false);
        DrawTextureRect(face,R(TachCenter.X-116,TachCenter.Y-116,232,232),false);

        int divisions=Options.Metric?10:9,step=Options.Metric?30:20;
        DialScale(SpeedCenter,divisions,step,Options.Metric?6:4);
        DialScale(TachCenter,thousands,1,5,car.Setup.Redline/rpmScale);
        var marker=DialVector(car.BestShift/rpmScale);
        var edge=marker.Orthogonal()*4.7f;
        DrawColoredPolygon([TachCenter+marker*77,TachCenter+marker*91+edge,TachCenter+marker*91-edge],Amber);

        DialReading(SpeedCenter,Cap(SpeedUnit),speed,false);
        DialReading(TachCenter,"RPM × 1000",car.Rpm,car.Rpm>=car.Setup.Redline);
        Pointer(SpeedCenter,speed/(divisions*step));
        Pointer(TachCenter,car.Rpm/rpmScale);

        bool shift=car.Started && car.Gear<car.Setup.Gears.Length && car.Rpm>=car.BestShift*.967;
        DrawTextureRect(face,R(GearCenter.X-49,GearCenter.Y-49,98,98),false);
        DialText("GEAR",GearCenter+P(0,-17),16,shift?Amber:DialInk);
        DialText(car.Gear.ToString(),GearCenter+P(0,10),44,car.ShiftTime>.02?Gold:White);
        Vector2 lamp=GearCenter+P(0,-43);
        DrawCircle(lamp,11,DialDark,true,-1,true);
        DrawCircle(lamp,9,Dim,true,-1,true);
        DrawCircle(lamp,7,shift?Amber:LampOff,true,-1,true);
        if(shift) {
            DrawCircle(lamp,16,Opacity(Amber,.18));
            DrawCircle(lamp,4,White);
        }
        DrawCircle(lamp+P(-2,-3),1.8f,Opacity(White,.59));
    }

    void DialText(string text,Vector2 center,int size,Color ink)
    {
        var font=Family(Bold);
        float baseline=(font.GetAscent(size)-font.GetDescent(size))*.5f;
        DrawString(font,center+P(-50,baseline),text,HorizontalAlignment.Center,100,size,ink);
    }

    void DialScale(Vector2 center,int divisions,int step,int minor,double redline=2)
    {
        if(redline<1)
            DrawArc(center,82,(float)(SweepStart+redline*SweepSpan),(float)(SweepStart+SweepSpan),42,DialRed,10,true);
        int count=divisions*minor;
        for(int i=0;i<=count;i++) {
            double mark=(double)i/count;
            Vector2 unit=DialVector(mark);
            bool major=i%minor==0;
            float inner=major?71:(i*2)%minor==0?75:80;
            DrawLine(center+unit*inner,center+unit*87,mark>=redline?White:DialInk,major?3:1.35f,true);
            if(major)DialText((i/minor*step).ToString(),center+unit*57,step==1?21:18,DialInk);
        }
    }

    void DialReading(Vector2 center,string unit,double value,bool over)
    {
        DialText(unit,center+P(0,25),16,DialInk);
        // A recessed counter keeps the exact reading visible between ticks.
        Fill(R(center.X-32,center.Y+41,64,31),DialTrim,4);
        Fill(R(center.X-31,center.Y+42,62,29),DialInset,3);
        DialText(value.ToString("0"),center+P(0,56),24,over?DialRed:White);
    }

    void Pointer(Vector2 center,double fraction)
    {
        var hand=DialVector(fraction);
        var side=hand.Orthogonal();
        var tip=center+hand*82;
        var tail=center-hand*14;
        DrawLine(tail+P(1,2),tip+P(1,2),Opacity(Colors.Black,.68),4,true);
        DrawColoredPolygon([tail+side*3,tip+side*.8f,tip-side*.8f,tail-side*3],DialRed);
        DrawLine(center+side,tip,NeedleEdge,1,true);
        DrawCircle(center,10,DialDark,true,-1,true);
        DrawCircle(center,8,Dim,true,-1,true);
        DrawCircle(center,6,NeedleCap,true,-1,true);
        DrawArc(center,7,(float)PI,5.86f,18,White,1.5f,true);
    }
}
