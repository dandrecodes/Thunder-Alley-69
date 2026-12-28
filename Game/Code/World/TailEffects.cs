using Godot;
using static Bellflower.Shop;
namespace Bellflower;

internal sealed class TailEffects
{
    readonly List<GpuParticles3D> _pipes=[],_tires=[],_fronts=[];
    readonly List<MeshInstance3D> _heat=[];
    readonly bool _wet;
    readonly CarModel _model;

    public TailEffects(CarModel model,int quality,bool road,bool wet)
    {
        _model=model;
        _wet=wet;
        if(quality==0)return;
        if(model.Car.Fitted.ContainsKey(Slot.Exhaust)) {
            for(int side=-1;side<=(model.Car.Grade(Slot.Exhaust)>0?1:-1);side+=2) {
                var tip=ExhaustFit.Mouth(model.Model,side);
                _pipes.Add(Plume(model.Chassis,tip,true,quality));
                var heat=model.Chassis.Add(new MeshInstance3D {
                    Position=tip+V(0,.055,.29),
                    Mesh=new QuadMesh{Size=new(.34f,.31f),Material=new ShaderMaterial {
                        Shader=Load<Shader>("Materials/Heat.gdshader")}},
                    Layers=8,Visible=false,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off
                });
                _heat.Add(heat);
            }
        }
        if(!road)return;
        for(int i=wet?2:0;i<=3;i++) {
            var wheel=model.Wheels[i].Position;
            (i<2?_fronts:_tires).Add(Plume(model.Root,V(wheel.X,.07,wheel.Z+.126),false,quality));
        }
    }
    static GpuParticles3D Plume(Node3D parent,Vector3 at,bool tail,int quality)
    {
        var fade=new GradientTexture1D {Gradient=new Gradient {
            Colors=[new Color(1,1,1,0),Colors.White,new Color(1,1,1,0)],Offsets=[0,.18f,1]}};
        var motion=new ParticleProcessMaterial {
            Direction=Z,Spread=tail?17:29,Gravity=V(.18,tail?.92:1.3,0),
            InitialVelocityMin=tail?.62f:1.2f,InitialVelocityMax=tail?1.9f:3.6f,
            ScaleMin=tail?.14f:.36f,ScaleMax=tail?.36f:.87f,ColorRamp=fade,
            DampingMin=.18f,DampingMax=.47f
        };
        return parent.Add(new GpuParticles3D {
            Position=at,Emitting=false,LocalCoords=false,FixedFps=0,
            Lifetime=tail?.54:.78,Amount=(tail?7:22)*quality,ProcessMaterial=motion,
            VisibilityAabb=new Aabb(V(-8,-2,-50),V(16,8,100)),Layers=8,
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,
            DrawPass1=new QuadMesh {Material=new ShaderMaterial{Shader=Load<Shader>("Materials/Mist.gdshader")}}
        });
    }
    static void Emit(GpuParticles3D p,double amount,Color tint)
    {
        bool active=amount>.025;
        if(p.Emitting!=active)p.Emitting=active;
        if(!active)return;
        p.AmountRatio=(float)Math.Clamp(.2+amount,.2,1);
        tint.A*=(float)Math.Min(1,amount);
        ((ParticleProcessMaterial)p.ProcessMaterial).Color=tint;
    }
    public void Engine(double rpm,double gas)
    {
        bool on=rpm>300 && _model.Car.Fitted.ContainsKey(Slot.Exhaust);
        foreach(var pipe in _pipes)Emit(pipe,on?.32+gas*.67:0,new Color(.65f,.68f,.71f,.19f));
        foreach(var heat in _heat)heat.Visible=on && rpm>1950;
    }
    public void Pass(double rpm,double throttle,double speed)
    {
        Engine(rpm,throttle);
        if(_wet)foreach(var tire in _tires)Emit(tire,speed/41,new Color(.76f,.79f,.83f,.235f));
    }
    public void Run(Drive drive)
    {
        Engine(drive.Rpm,drive.Gas);
        double motion=Math.Clamp((drive.Speed-5)/12,0,1);
        double slip=Math.Max(drive.Spin-.07,(drive.RearSlide-.24)*motion*.72);
        foreach(var tire in _fronts)
            Emit(tire,(drive.FrontSlide-.42)*motion*.48,new Color(.74f,.75f,.76f,.34f));
        foreach(var tire in _tires) {
            double edge=Math.Abs(drive.Side+tire.Position.X)-drive.Track.Width+.68;
            bool dust=!drive.Track.Drag && edge>0 && slip<.22 && !_wet;
            double amount=_wet?drive.Speed/41:dust?edge*drive.Speed*.088:slip*1.68;
            Emit(tire,amount,dust?new Color(.68f,.49f,.32f,.32f):
                new Color(.76f,.79f,.83f,_wet?.235f:.49f));
        }
    }
}
