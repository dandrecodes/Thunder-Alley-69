using Godot;
using static Bellflower.Shop;
using static System.Math;
namespace Bellflower;

public sealed class RaceView
{
    public readonly Roadway World;
    public readonly RaceVehicle Player;
    public readonly RaceVehicle? Other;
    public readonly Camera3D Camera;
    public readonly Race Race;
    public bool Cabin {get;private set;}
    readonly BurnoutSmoke? _smoke;
    double _time;
    float _yaw,_lean,_pitch;
    readonly ReflectionProbe[] _probes=[];
    readonly int _spacing;
    int _lastSection=-1;
    public readonly RearView? Mirror;
    public RaceView(Node parent,Race race,Preferences options)
    {
        Race=race;
        World=new(parent,race.Event,options.Quality);
        Camera=World.Root.Add(new Camera3D{Name="Driver camera",Current=true,Fov=52,Near=.046f,Far=2210});
        MotionBlur.Attach(Camera,options.Quality);
        Player=RaceVehicle.AddTo(World,race.Player,true);
        if(race.Other!=null)Other=RaceVehicle.AddTo(World,race.Other,false);
        if(race.Preparing && Other!=null) {
            _smoke=new BurnoutSmoke(World);
            World.SetTirePaths(Player,Other);
        }
        if(options.Quality>0) {
            Mirror=new RearView(Player.Model,options.Quality,race.Event.Light);
            // Capture the surroundings ahead, never the cars themselves. Two
            // overlapping volumes follow the road without a cubemap per frame.
            _spacing=options.Quality==2?36:52;
            _probes=new ReflectionProbe[2];
            for(int i=0;i<_probes.Length;i++) {
                _probes[i]=World.Root.Add(new ReflectionProbe {
                    Size=V(38,22,_spacing+18),BlendDistance=9,Intensity=.94f,MaxDistance=94,
                    MeshLodThreshold=options.Quality==2?2:4,EnableShadows=false,
                    CullMask=1,ReflectionMask=2|4,UpdateMode=ReflectionProbe.UpdateModeEnum.Once
                });
            }
        }
        _yaw=World.Angle(0);
        World.Cull(0,true);
        Update(0,options);
    }
    void Reflections(double distance)
    {
        if(_probes.Length==0)return;
        // Recycle the trailing probe only once the car is clear of its blend region.
        int section=Max(0,(int)Floor((distance+_spacing*.5-13)/_spacing));
        if(section==_lastSection)return;
        _lastSection=section;
        for(int index=section;index<=section+1;index++) {
            int d=index*_spacing;
            var probe=_probes[index%2];
            var center=World.At(d,0,2.15);
            if(probe.Position!=center)
                probe.Transform=new Transform3D(new Basis(Up,World.Angle(d)),center);
        }
    }
    // Preserve the elapsed time at the stripe. Only the rendered car travels on.
    // Step it on the same clock as the rigid body, including in slow frames.
    public void RollOut(double dt)
    {
        if(Player.State.Finished)Player.Coast+=dt*Player.State.Speed;
        if(Other is {State.Finished:true})Other.Coast+=dt*Other.State.Speed;
    }
    public void Update(double dt,Preferences settings)
    {
        _time+=dt;
        var player=Race.Player;
        var d=player.Position+Player.Coast;
        Reflections(d);
        Cabin=settings.Cockpit;
        World.Update(Race);
        Player.Update(dt,Cabin);
        Other?.Update(dt,false);
        _smoke?.Update(dt,Player,Other!);
        if(Other!=null)Other.Visible=Other.State.Position+Other.Coast>d-(Cabin&&Mirror!=null?106:34);
        Mirror?.Update(Cabin,dt,Other!=null && Abs(Other.State.Position-d)<42);
        var pt=World.Road.At(d);
        float motion=settings.Shakes?1:0;
        double speed=Min(1,player.Mph/115);
        var yaw=World.Angle(d)-(float)player.Heading;
        float factor=dt==0?1:(float)Min(1,dt*9.9);
        float sway=(float)player.LatG*motion;
        // Track the driven line through a slide so the driver can see the
        // rear swing out. The cockpit continues to point along the chassis.
        float path=World.Angle(d)-(float)(player.Heading+player.BodySlip)*.75f;
        _yaw=Mathf.LerpAngle(_yaw,path,factor);
        _lean=Mathf.Lerp(_lean,sway*.338f,factor);
        _pitch=Mathf.Lerp(_pitch,(float)(Atan(pt.Slope)+motion*player.Accel*.001045),factor);
        double vibration=motion*(player.Slip*.004+Max(0,.27-(player.Elapsed-player.LastImpact))*(.022+.148*player.ImpactStrength));
        double shake=vibration*Sin(_time*146);
        if(Cabin) {
            var eye=Player.Model.Nodes["DriverEye"].GlobalPosition;
            Camera.Position=eye+Player.Basis*(CarModel.RoadEyeOffset+Up*(float)shake);
            Camera.Fov=(float)(CarModel.RoadFov+speed*1.52*motion);
            Camera.Near=.027f;
            Camera.Rotation=V(_pitch+CarModel.RoadPitch,yaw+CarModel.RoadYaw,_lean*.025);
        } else if(player.Rolling && player.Approach<5.05) {
            // Track the driver's side from the guardrail, then cut back to
            // the normal launch view before the starter lights the tree.
            float pan=Mathf.SmoothStep(0,5.05f,(float)player.Approach);
            float length=(float)(player.Car.Model.Length*.0254);
            Camera.Position=Player.GlobalPosition+V(-4.69,.86+pan*.56,-5.64+pan*6.5);
            Camera.Fov=35+Mathf.Clamp(length-4.6f,-.5f,1)*6+pan*16;
            Camera.Near=.085f;
            Camera.LookAt(Player.GlobalPosition+V(0,.68,.13+pan*.16),Up);
        } else {
            // Keep enough road above the roof for the next warning sign.
            double length=player.Car.Model.Length*.0254;
            double height=player.Car.Model.Height*.0254;
            float follow=(float)(6.776+(length-4.8)*.359+speed*.297*motion);
            float level=(float)(2.102+(height-1.44)*.348+shake-follow*Tan(_pitch));
            var arm=Z.Rotated(Up,_yaw);
            Camera.Position=Player.GlobalPosition+arm*follow+X.Rotated(Up,_yaw)*_lean+Up*level;
            Camera.Fov=(float)(47.81+speed*3.611*motion);
            if(World.Road.Drag) {
                // Frame both staged cars, then settle behind the player as they accelerate.
                float launch=Other==null?0:1-Mathf.SmoothStep(5,93,(float)d);
                Camera.Position+=V(2.78*launch,.33+.29*launch,.45+2.46*launch);
                Camera.Fov+=3.2f+3.6f*launch;
            }
            Camera.Near=.169f;
            Camera.Rotation=V(_pitch-.106,_yaw+_lean*.051,0);
        }
        World.Air.Update(Camera,dt,Cabin);
    }
    public void Release()
    {
        Player.Model.ReleaseImpacts();
        Other?.Model.ReleaseImpacts();
        World.Root.Free();
        _smoke?.Dispose();
    }
}
