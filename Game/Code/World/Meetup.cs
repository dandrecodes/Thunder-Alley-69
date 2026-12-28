using Godot;
using static Bellflower.Shop;
namespace Bellflower;

public sealed class Meetup
{
    public readonly Node3D Root;
    public readonly Camera3D Camera;
    public readonly DayPeriod Period;
    public readonly int Visit;
    internal Car? Featured=>_hero?.Car;
    CarModel? _hero;
    double _elapsed;
    readonly Conditions _air;
    internal bool Raining=>_air.Wet;
    public static void Evening(Godot.Environment env)
    {
        env.AmbientLightColor=ColorOf("566e99");
        env.AmbientLightSkyContribution=.37f;env.AmbientLightEnergy=.633f;
        env.BackgroundEnergyMultiplier=.064f;
        env.FogEnabled=true;env.FogDensity=.0028f;env.FogSkyAffect=.27f;
        env.FogLightColor=ColorOf("2a3548");env.FogLightEnergy=.54f;
        env.TonemapExposure=.873f;
        env.GlowIntensity=.365f;
        env.AdjustmentContrast=1.014f;env.AdjustmentSaturation=.99f;
    }
    public Meetup(Node parent,Career c)
    {
        Root=Group(parent,"Orbit");
        Camera=Root.Add(new Camera3D{Name="AtTheDiner",Fov=38.6f,Near=.04f,Far=398,Current=true});
        Period=c.Period;
        Visit=c.OrbitVisits;
        _revRandom=new Random(unchecked(c.MarketSeed*397+Visit*7919+3541));
        _arrivalsToRev=_revRandom.Next(1,11);
        bool night=Period==DayPeriod.Night,gold=Period==DayPeriod.Sunset;
        var sky=Atmosphere.Sky(Root,c.CurrentLight,false,c.Options.Quality);
        if(night)Evening(sky);
        else {
            sky.BackgroundEnergyMultiplier=gold?.49f:.82f;
            sky.AmbientLightEnergy=gold?.48f:.7f;
            if(gold) {
                sky.AmbientLightSkyContribution=.56f;
                sky.AmbientLightColor=ColorOf("bca3c7");
                sky.FogEnabled=true;
                sky.FogDensity=.0027f;
                sky.FogSkyAffect=.13f;
                sky.FogLightColor=ColorOf("dc815f");
                sky.FogLightEnergy=.47f;
            }
            sky.TonemapExposure=gold?.87f:.94f;
        }
        MotionBlur.Attach(Camera,c.Options.Quality);
        if(night)Atmosphere.Sun(Root,V(.17,-.67,-.86),"b7d2ff",.175f,45);
        else if(gold)Atmosphere.Sun(Root,V(.764,-.235,-.68),"ffad6a",1.55f,85);
        else Atmosphere.Sun(Root,Period==DayPeriod.Morning?V(.62,-.56,-.58):V(-.31,-1,-.63),"fff0de",2.45f,85);
        var paving=Map("asphalt_02",7.934,"b7aba0");paving.Roughness=.692f;
        _air=new(Root,sky,c.Options.Quality);
        _air.Dampen(paving);
        Box(Root,paving,V(0,-.079,0),V(294,.15,272));
        Venues.Diner(Root,V(-6.112,0,-23.716),.134);
        Venues.Skyline(Root,default,night,62);
        Venues.Streetlamp(Root,V(-9.68,0,2.598),.41f,night||gold,true);
        Venues.Streetlamp(Root,V(10.306,0,-3.01),2.91f,night||gold);
        Venues.Streetlamp(Root,V(-16.431,0,-12.647),.03f,night||gold);
        var leaves=Scenery.Foliage();
        var palms=new[]{Neighborhood.Palm(1541,14.672f),Neighborhood.Palm(715,11.721f),Neighborhood.Palm(153,17.35f)};
        for(int i=0;i<23;i++) {
            var obj=Render(Root,palms[i%3],leaves,V(-50+4.755*i,0,-28.52-10.3*Math.Sin(i*.831)));
            obj.Rotation=V(0,i*.741,0);
        }
        for(int i=0;i<8;i++) {
            var point=V((i%2==0?-1:1)*(18.428+i*.455),0,-19+i*4.72);
            Render(Root,palms[i%3],leaves,point);
            Bulb(Root,point+V(.053,1.059,.351),"ffb56e",.852,7.711);
        }
        var stalls=new[]{-12.46,-8.381,5.62,9.101};
        var parking=new Random(unchecked(Visit*733+c.MarketSeed));
        var cars=new DriveIn(c).ParkedCars();
        for(int i=0;i<cars.Length;i++) {
            var parked=new CarModel(Root,cars[i],false,false,false);
            parked.Root.Position=V(stalls[i],.002,-13.9+parking.NextDouble()*.55);
            parked.Root.Rotation=V(0,(parking.Next(3)==0?0:Math.PI)+parking.NextDouble()*.36-.18,0);
        }
        Scenery customers=new();Random rand=new(27);
        foreach(double x in new[]{-6.343,2.28,2.986,-5.42,-6.158,10.476})Venues.Figure(customers,V(x,.22,-20.927+rand.NextDouble()*1.5),rand);
        customers.Build(Root);
        // Warm light from the lot with a cooler fill from the diner.
        Spot(Root,V(-3.831,5.117,4.781),V(-1,.78,-.4),"ffddbd",night?2.859:.38,11.694,51,night&&c.Options.Quality>0);
        Spot(Root,V(4.462,4.006,-1.359),V(-1,.78,.1),"dfe6fb",night?2.419:1.1,9.373,55);
        Bulb(Root,V(-2.59,1.374,-3.242),"ff3829",1.57,5.111);
        if(c.Options.Quality>0)Root.Add(new ReflectionProbe{
            Position=V(0,1.809,0),Size=V(18,7.66,16.48),Intensity=1.08f,MaxDistance=69,
            EnableShadows=c.Options.Quality==2,CullMask=1,UpdateMode=ReflectionProbe.UpdateModeEnum.Once});
        StaticGeometry.Batch(Root);
        _work=Spot(Root,Up*3,Vector3.Zero,"fff1d5",4,4,57);
        _work.LightCullMask=2;
        _work.Hide();
    }

    CarModel? _player;
    VisitorMotion? _guest;
    readonly SpotLight3D _work;
    static readonly string[] Shirts=["6091aa","b24338","b99860","496d83","8a3f37","74a493",
        "c19a65","ad6f52","b4a891","bf765a","627b89","619598","542f35"];
    const double Arrival=1.94, Goodbye=1.48, Exit=1.73, Gap=.72;
    readonly Random _revRandom;
    int _arrivalsToRev;
    int _visitor=-1;
    double _time,_passedAt,_revAt=double.NegativeInfinity;
    float _revStart,_revLift;
    internal float EngineVolumeDb=>_inspect?-9+7*_revLift:-14-(float)Distance*1.4f;
    bool _inspect;
    internal int Next {get;private set;}=-1;
    internal bool Passing=>Next>=0;
    internal bool Gone=>Passing&&_time>=_passedAt+Goodbye+Exit;
    internal bool Ready=>Gone&&_time>=_passedAt+Goodbye+Exit+Gap;
    internal bool Parked=>_time>=Arrival&&!Passing;
    internal bool Inspecting=>_inspect;
    internal float Hood=>_hero?.Hood??0;
    internal int Angle;
    internal Dyno? Setup {get;private set;}
    internal double Rpm,Gas,Distance;
    internal bool AtWindow=>_time>=Arrival-.3;

    // Both drivers have rolled down their windows. Keep paint, chrome,
    // quarter glass and vent dividers on the same door mesh.
    static void OpenWindow(CarModel car)
    {
        foreach(var mesh in Walk(car.Nodes["DoorLeft"]).OfType<MeshInstance3D>())
            for(int i=0;i<mesh.Mesh.GetSurfaceCount();i++)
                if(mesh.Mesh.SurfaceGetMaterial(i)?.ResourceName=="Glass")
                    mesh.SetSurfaceOverrideMaterial(i,new StandardMaterial3D {
                        Transparency=BaseMaterial3D.TransparencyEnum.Alpha,AlbedoColor=Colors.Transparent });
    }

    internal void Show(Car car,int id,Car player,bool inspect,bool resume)
    {
        bool change=_hero?.Car!=car||_visitor!=id;
        if(change) {
            if(_hero!=null){_hero.Root.Hide();_hero.Root.QueueFree();}
            _hero=new CarModel(Root,car,id>=0,Period is DayPeriod.Sunset or DayPeriod.Night);
            foreach(var m in Walk(_hero.Root).OfType<VisualInstance3D>())m.Layers=2;
            foreach(var beam in _hero.Beams)beam.LightCullMask=beam.ShadowCasterMask=1;
            _visitor=id;
            _guest=null;
            Setup=null;
            if(id>=0) {
                OpenWindow(_hero);
                _guest=new VisitorMotion(_hero.Root,id,ColorOf(Shirts[DriveIn.Style(id)]));
                var fill=Bulb(_hero.Root,_hero.Driver+V(-.5,.26,-.43),"ffe1bb",.47,1.25);
                fill.LightCullMask=2;fill.LightSpecular=.25f;
                Setup=new Dyno(car);
            }
        }
        if(id>=0&&_player?.Car!=player) {
            if(_player!=null){_player.Root.Hide();_player.Root.QueueFree();}
            _player=new CarModel(Root,player,false);
            _player.Root.Rotation=V(0,-Math.PI/2,0);
            OpenWindow(_player);
            foreach(var m in Walk(_player.Root).OfType<VisualInstance3D>())m.Layers=4;
        }
        if(_player!=null)_player.Root.Visible=id>=0&&!inspect;
        if(change)_time=0;
        if(resume||inspect)_time=Math.Max(Arrival+1.5,_time);
        Next=-1;
        _inspect=inspect;
        _revAt=double.NegativeInfinity;
        _revStart=_revLift=0;
        // Count fresh arrivals only. Space the blips out so they can't
        // cluster, and keep this randomness independent of career events.
        if(change&&id>=0&&!inspect&&!resume&&--_arrivalsToRev==0) {
            _revAt=Arrival+.06+.12*_revRandom.NextDouble();
            _arrivalsToRev=_revRandom.Next(7,14);
        }
        Angle=0;
        _work.Visible=inspect;
        _hero!.Root.Show();
        _hero.Pose(inspect?.25f:0);
        Update(0);
    }

    public void Reply(bool accepted)=>_guest?.Reply(_time,accepted);
    internal void Rev()
    {
        if(!_inspect||_time-_revAt<=1.25)return;
        // A second request can catch the engine on its way back to idle.
        _revStart=_revLift;
        _revAt=_time;
    }
    internal void Pass(int next)
    {
        if(Passing)return;
        Next=next;
        if(_time<_revAt)_revAt=double.NegativeInfinity;
        _passedAt=Math.Max(_time,Arrival);
        _guest?.Reply(_passedAt,false);
    }

    public void Update(double dt)
    {
        _elapsed+=dt;
        _time+=dt;
        if(_hero==null)return;
        if(_guest==null) {
            _hero.Root.Position=V(-1.827,.001,-.038);
            _hero.Root.Rotation=V(0,Math.PI+.893,0);
            Camera.SetPerspective(38.6f,.04f,398);
            Camera.Position=V(.217+.177*Math.Sin(_elapsed*.107),1.192,7.672);
            Camera.LookAt(V(.217,1.199,0));
        } else {
            PullAlongside(_hero,_guest,dt);
            if(_inspect)EngineView(_hero,dt);
            else WindowView(_player!);
        }
        _air.Update(Camera,dt);
    }

    void PullAlongside(CarModel car,VisitorMotion driver,double dt)
    {
        double approach=Math.Max(0,1-_time/Arrival);
        double farewell=Passing?_time-_passedAt:-1;
        double exit=Math.Clamp(farewell-Goodbye,0,Exit);
        // Integrate along a common lane. Wheel travel, pitching under
        // braking and the exhaust note all use this same motion.
        double advance=2.75*exit*exit-6.45*approach*approach;
        double speed=5.5*exit+12.9*approach/Arrival;
        double pitch=.012*Math.Min(1,approach*6)-.019*Math.Min(1,exit*3);
        car.Root.Position=V(-1.8-advance,.001,-.65);
        car.Root.Rotation=V(0,Math.PI/2,0);
        car.Root.Visible=!Gone;
        Distance=Math.Abs(advance);
        // Keep the arrival blip short. With the hood open the driver gives
        // a stronger pull, then lifts off and lets the revs fall naturally.
        float rev=(float)(_time-_revAt)*(_inspect?1:1.45f);
        _revLift=_inspect
            ? Mathf.Lerp(_revStart,1,Mathf.SmoothStep(0,.46f,rev))*(1-Mathf.SmoothStep(.73f,1.92f,rev))
            : Mathf.SmoothStep(.04f,.42f,rev)*(1-Mathf.SmoothStep(.5f,1.64f,rev));
        double blip=rev<0?0:_inspect
            ? .90*(1-Mathf.SmoothStep(.48f,.75f,rev))
            : .54*(1-Mathf.SmoothStep(.31f,.53f,rev));
        Gas=exit>0?.31:blip;
        double peak=_inspect?Setup!.Redline*.88:Math.Min(3480,Setup!.Redline*.68);
        Rpm=Setup.Idle+speed*(exit>0?164:53)+_revLift*(peak-Setup.Idle);
        car.Animate((float)(advance/car.Model.Radius),0,0,(float)pitch,(float)Rpm,(float)(speed*2.237),173,
            approach is >0 and <.68,dt,Setup,Gas);
        float attention=Mathf.SmoothStep(1.22f,1.94f,(float)_time)*(1-Mathf.SmoothStep(.94f,1.5f,(float)farewell));
        bool speaking=Passing?farewell is >=0 and <1:_time is >1.78 and <3.3;
        driver.Drive(car,_time,attention,speaking?1:0);
    }

    void WindowView(CarModel player)
    {
        // Lean toward the open window. The early coupes' racing eye is
        // behind the B pillar, and the Thunderbird has a deep roof rail.
        var lean=player.Model.Id switch {
            "deluxe" or "willys"=>V(-.108,-.034,-.312),
            "tbird"=>V(-.188,-.082,-.145),
            "f100"=>V(-.17,-.069,-.082),
            "buick"=>V(-.094,-.042,.115),
            "f85" or "tempest" or "avanti"=>V(-.15,-.045,-.095),
            "comet" or "gto" or "442" or "torino" or "cyclone"=>V(-.119,-.045,-.08),
            "nova" or "chevelle" or "riviera" or "javelin"=>V(-.081,-.045,-.077),
            _=>V(-.072,-.045,-.034)
        };
        var eye=player.Driver+lean;
        player.Root.Position=V(-1.8,.001,3.85)-player.Root.Basis*V(eye.X,0,eye.Z);
        Camera.Position=player.Root.Transform*eye;
        const float near=.025f;
        // Shift the projection toward the offer panel instead of yawing
        // the lens, so both wheels keep the same size at the window.
        Camera.SetFrustum(1.52f*near,new Vector2(.555f,-.105f)*near,near,398);
        Camera.Rotation=Vector3.Zero;
    }

    void EngineView(CarModel car,double dt)
    {
        car.Pose(Math.Min(1,car.Hood+(float)dt*2.3f));
        var focus=V(0,car.Lowered+.78*car.EngineScale,car.EngineZ);
        var offset=Angle switch {
            1=>V(-.92,1.01,-.65),2=>V(.92,1.01,-.65),_=>V(0,1.39,-1.16)
        };
        Camera.SetPerspective(49,.035f,398);
        Camera.Position=car.Root.Transform*(focus+offset);
        Camera.LookAt(car.Root.Transform*focus);
        Camera.RotateObjectLocal(Up,-.293f);
        _work.Position=car.Root.Transform*(focus+V(-.48,1.86,-.68));
        _work.LookAt(car.Root.Transform*focus);
    }
}
