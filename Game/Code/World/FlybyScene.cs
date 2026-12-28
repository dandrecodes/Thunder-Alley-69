using Godot;
using static Bellflower.Shop;
using static System.Math;

namespace Bellflower;

internal enum Backdrop { Neon, Port, Pacific, Canyon, Service, Home }

internal enum FlybyAngle { Low, Wide, Pan }

internal readonly record struct FlybyShot(Backdrop Set,FlybyAngle Angle,Light Light,DayPeriod Period)
{
    public bool Wide=>Angle==FlybyAngle.Wide;
    public bool Pan=>Angle==FlybyAngle.Pan;
    public int Direction=>Wide?-1:1;
    public double Duration=>Pan?4:3.5;
    public static IEnumerable<FlybyAngle> Angles(Backdrop set)
    {
        // Stagger the first visits so a trip to the diner and the race after it
        // don't always have the same composition.
        if(set is Backdrop.Neon or Backdrop.Canyon)yield return FlybyAngle.Pan;
        yield return FlybyAngle.Low;
        if(set is Backdrop.Port or Backdrop.Pacific)yield return FlybyAngle.Pan;
        yield return FlybyAngle.Wide;
    }
    public Route Route=>Set switch {
        Backdrop.Port=>Route.Foundry,Backdrop.Pacific=>Route.Bluff,Backdrop.Canyon=>Route.Canyon,_=>Route.Boulevard
    };
    public int Bank=>Set is Backdrop.Service or Backdrop.Canyon?-1:1;
    public double Station=>Pan?Set switch {
        Backdrop.Neon=>26, Backdrop.Port=>31, Backdrop.Pacific=>49, _=>208
    }:Set switch {
        Backdrop.Neon=>Wide?36:24,Backdrop.Port=>Wide?34:28,Backdrop.Service=>Wide?37:21,
        Backdrop.Home=>Wide?42:23,Backdrop.Pacific=>Wide?59:37,_=>Wide?189:131
    };
    public double Lane=>Direction*Course.Get(Route).Lane;
    // Horizontal separation from the listener to the centre of this lane.
    public double Gap=>Pan?Course.Get(Route).Width-Bank*Lane+(Set==Backdrop.Canyon?.04:.59):
        Abs(Bank*(Route is Route.Bluff or Route.Canyon?7.19:9.24)-Lane);
    public double Lead=>Pan?0:Gap*(Wide?(Set==Backdrop.Pacific?.68:.81):Set==Backdrop.Home?.57:.29);
}

// One immutable motion curve for the animator and the 48 kHz sound renderer.
internal readonly record struct PassMotion(double Speed,double Rpm,double Radius,int Gear)
{
    internal const double Crossing=1.78;
    public static PassMotion For(Dyno setup,FlybyShot shot)
    {
        var set=shot.Set;
        double speed=Clamp(15+setup.Horsepower*.047,17,30)*(set==Backdrop.Home?.78:set==Backdrop.Canyon?.86:1);
        if(shot.Pan)speed=Clamp(speed*1.13,24,33);
        double unit=setup.Axle*60/(Tau*setup.Radius);
        speed=Min(speed,setup.Redline*.83/unit);
        int gear=Array.FindIndex(setup.Gears,g=>speed*unit*g<setup.Redline*.81);
        if(gear<0)gear=setup.Gears.Length-1;
        return new(speed,speed*unit*setup.Gears[gear],setup.Radius,gear+1);
    }
    public double Distance(double time) {
        double t=time-Crossing;
        return t*(Speed+.33*t);
    }
    public double Velocity(double time)=>Speed+.66*(time-Crossing);
    public double Revs(double time)=>Rpm*Velocity(time)/Speed;
    public static double Gas(double t)=>.71-.29*Clamp((t-2.13)*2,0,1);
}

internal sealed class FlybyScene
{
    readonly Roadway _world;
    readonly FlybyShot _shot;
    readonly Camera3D _lens;
    readonly CarModel _model;
    readonly TailEffects _effects;
    readonly PassMotion _motion;
    public readonly double FocusTime;
    public bool Wet=>_world.Air.Wet;

    public FlybyScene(Node3D parent,Car car,FlybyShot shot,PassMotion motion,int quality)
    {
        _shot=shot;_motion=motion;
        _world=new Roadway(parent,new Entry{Route=shot.Route,Light=shot.Light,StartPeriod=shot.Period},quality,shot);
        var root=_world.Root;
        double d=shot.Station;
        double gap=shot.Gap;
        bool coast=shot.Set==Backdrop.Pacific;
        double height=coast?(shot.Wide?5.8:2.7):shot.Wide?2.13:shot.Set==Backdrop.Home?1.85:.86;
        if(shot.Pan)height=shot.Set switch {
            Backdrop.Port=>.56, Backdrop.Neon=>1.04, Backdrop.Pacific=>1.55, _=>1.37
        };
        double lead=shot.Lead;
        FocusTime=PassMotion.Crossing-2*lead/(motion.Speed+Sqrt(motion.Speed*motion.Speed-1.32*lead));
        var eye=_world.At(d,shot.Lane+shot.Bank*gap,height);
        double target=shot.Set switch {
            Backdrop.Neon when shot.Wide=>3.05, Backdrop.Service when !shot.Wide=>2.31,
            Backdrop.Port=>shot.Wide?2.42:1.65,Backdrop.Home=>1.6,
            Backdrop.Pacific=>shot.Wide?2.01:1.37,_=>shot.Wide?1.65:1.24
        };
        var aim=_world.At(d-shot.Direction*lead,shot.Lane,target);
        double span=shot.Wide?(shot.Set==Backdrop.Neon?24:18):14;
        _lens=root.Add(new Camera3D {
            Current=true,Position=eye,Environment=_world.Sky,Near=.12f,Far=2320,
            Fov=(float)Clamp(360/PI*Atan(span*.28125/eye.DistanceTo(aim)),27,67)
        });
        _lens.LookAt(aim,Up);
        MotionBlur.Attach(_lens,quality);
        if(quality>0)root.Add(new ReflectionProbe {
            Position=_world.At(d,shot.Lane,1.43),Size=V(33,12,59),MaxDistance=95,
            CullMask=1,ReflectionMask=2,Intensity=.92f,UpdateMode=ReflectionProbe.UpdateModeEnum.Once
        });
        _model=new CarModel(root,car,quality==2,shot.Light!=Light.Day||Wet);
        new Wheelman(_model,true,shot.Light,Wet).Pose(false);
        foreach(var node in Walk(_model.Root).OfType<GeometryInstance3D>())node.Layers=2;
        foreach(var lamp in _model.Beams) {
            lamp.LightCullMask=1;
            lamp.ShadowCasterMask=quality>0?1u:0u;
        }
        foreach(var lamp in _model.RearLights)lamp.LightCullMask=1;
        _effects=new TailEffects(_model,quality,true,Wet);
        Frame(0,0);
    }

    public void Frame(double t,double dt)
    {
        double travel=_motion.Distance(t);
        var p=_world.SurfaceAt(_shot.Station+travel*_shot.Direction,_shot.Lane);
        if(_shot.Pan)PanCamera(travel);
        var yaw=new Basis(Up,(float)(-p.Heading+(_shot.Direction<0?PI:0)));
        _model.Root.Transform=new(yaw*new Basis(X,(float)Atan(p.Slope*_shot.Direction)),V(p.X,p.Y+.002,p.Z));
        float lift=(float)(.0018*Sin(travel*1.18)+.0024*Sin(travel*.56));
        float roll=(float)Clamp(p.Curvature*_shot.Direction*_motion.Speed*_motion.Speed*.005,-.045,.045);
        _model.Deflect(lift,roll);
        _model.Animate((float)(travel/_motion.Radius%Tau),(float)(p.Curvature*_shot.Direction*2.81),roll,lift,
            (float)_motion.Revs(t),(float)(_motion.Velocity(t)/.44704),175,false,dt,
            tailExposure:_shot.Pan?1+.65f*Mathf.SmoothStep(2,17,(float)travel):1);
        _effects.Pass(_motion.Revs(t),PassMotion.Gas(t),_motion.Velocity(t));
        _world.Air.Update(_lens,dt);
        _world.AnimateRoadside(t);
    }

    void PanCamera(double travel)
    {
        // A planted tripod. Ease the pan through broadside so the car crosses
        // the frame, then stop following at the crest and hold on the road.
        double gap=_shot.Gap;
        double along=travel*(1-.26*Exp(-travel*travel/130));
        if(along>21)along=21+10*Tanh((along-21)/10);
        double close=gap*gap/(gap*gap+travel*travel*.34);
        var target=_world.At(_shot.Station+along*_shot.Direction,_shot.Lane,1.02+.12*close);
        _lens.LookAt(target,Up);
        // Widen near the tripod to leave room around long cars and trucks.
        double width=Max(8.9,_model.Car.Model.Length*.0254*1.93);
        double nearest=360/PI*Atan(.28125*width/gap);
        _lens.Fov=(float)(26+(nearest-26)*Sqrt(close));
    }
}
