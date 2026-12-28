using Godot;
using static Bellflower.Shop;
using static System.Math;

namespace Bellflower;

// Drive integrates tire, motor and contact forces in road coordinates at 120 Hz.
// Project its pose into Jolt without applying a second gravity or wheel model.
public partial class RaceVehicle : RigidBody3D
{
    public CarModel Model {get; private set;}=null!;
    public Drive State {get; private set;}=null!;
    Roadway _track=null!;
    TailEffects _effects=null!;
    Wheelman _driver=null!;
    float _roll,_lift,_rollRate,_pitchRate;
    // Damped body response, integrated independently of the driving model.
    static void Suspension(ref float value,ref float rate,float target,double delta,float damping)
    {
        for(double remaining=Min(.1,delta);remaining>0;remaining-=1.0/120) {
            float dt=(float)Min(remaining,1.0/120);
            rate+=((target-value)*142-damping*rate)*dt;
            value+=rate*dt;
        }
    }
    public double Coast {get;set;}
    public static RaceVehicle AddTo(Roadway scene,Drive car,bool player)
    {
        var body=new RaceVehicle {
            Name=player?"Player":"Challenger",State=car,_track=scene,
            CustomIntegrator=true,GravityScale=0,CanSleep=false,CollisionLayer=0,CollisionMask=0,
            Mass=(float)car.Setup.Mass
        };
        body.Transform=body.Pose();
        scene.Root.AddChild(body);
        body.Add(new CollisionShape3D{Shape=new BoxShape3D{Size=V(car.Car.Model.Width*.0254,1.06,car.Car.Model.Length*.0254)},Position=Up*.681f});
        body.Model=new CarModel(body,car.Car,false,scene.Light!=Light.Day);
        body.Model.PrepareImpacts();
        body._driver=new Wheelman(body.Model,player,scene.Light,scene.Air.Wet);
        foreach(var mesh in Walk(body.Model.Root).OfType<GeometryInstance3D>())mesh.Layers=player?2u:4u;
        body._effects=new(body.Model,scene.Quality,true,scene.Air.Wet);
        foreach(var bulb in body.Model.Beams) {
            uint opponent=player?4u:2u;
            bulb.LightCullMask=1u|opponent;
            // Projectors require shadows. Only Ultra adds track geometry to the player's casters.
            bulb.ShadowCasterMask=scene.Quality==0?0u:player && scene.Quality==2?bulb.LightCullMask:opponent;
        }
        foreach(var bulb in body.Model.RearLights)bulb.LightCullMask=1;
        return body;
    }
    Transform3D Pose()
    {
        var car=State;
        double d=car.Position+Coast;
        var p=car.Track.At(d,car.Side);
        double grade=Atan(p.Slope*Cos(car.Heading));
        return new(new Basis(Up,(float)(-p.Heading-car.Heading))*new Basis(X,(float)grade),V(p.X,p.Y+.002,p.Z));
    }
    public override void _IntegrateForces(PhysicsDirectBodyState3D state)
    {
        if(_track==null)return;
        state.Transform=Pose();
        state.LinearVelocity=Vector3.Zero;
        state.AngularVelocity=Vector3.Zero;
    }
    public void Update(double delta,bool inCabin)
    {
        var car=State;
        Model.ShowDamage(car.Panels,racing:true);
        var s=car.Setup;
        float damping=(float)Clamp(15*s.YawResponse*s.Roll,10,20);
        Suspension(ref _roll,ref _rollRate,(float)Clamp(car.LatG*.15*s.CgHeight*s.Roll,-.083,.083),delta,damping);
        double pitch=car.Car.Grade(Slot.Springs)==0?.0049:.0033;
        Suspension(ref _lift,ref _pitchRate,(float)Clamp(car.Accel*pitch,-.041,.041),delta,damping);
        Model.Deflect(_lift,_roll);
        Model.Animate((float)((car.WheelTurn+Coast/car.Setup.Radius)%Tau),(float)car.TireAngle,_roll,_lift,
            (float)car.Rpm,(float)car.Mph,(float)car.Water,car.Braking>.14,delta,
            frontTurns:(float)((car.FrontWheelTurn+Coast/s.Radius)%Tau),turnPerMetre:(float)(car.TurnAngle/s.Radius));
        if(inCabin)Model.SetMileage(car.Position);
        _driver.Pose(inCabin);
        Model.BrakeGlow(car.BrakeHeat);
        _effects.Run(car);
    }
}
