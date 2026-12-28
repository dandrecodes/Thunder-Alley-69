using Godot;
using static Bellflower.Shop;
using static System.Math;
namespace Bellflower;

// Emit in strip coordinates so smoke stays behind when the car moves.
// One draw for both lanes, with a bounded number of independent billows.
internal sealed class BurnoutSmoke : IDisposable
{
    readonly record struct Puff(Vector3 Start,Vector3 Drift,float Born,float Seed,float Power);
    readonly List<Puff> _cloud=[];
    readonly Random _random=new(1969);
    readonly MultiMesh _batch;
    readonly float _interval;
    float _time, _next;
    readonly NoiseTexture2D _noise=new() {
        Width=512,Height=512,Seamless=true,
        Noise=new FastNoiseLite{Frequency=.021f,FractalOctaves=5}
    };

    public BurnoutSmoke(Roadway world)
    {
        _interval=world.Quality switch {0=>.083f,1=>.061f,_=>.046f};
        var mat=new ShaderMaterial{Shader=Load<Shader>("Materials/TireSmoke.gdshader")};
        mat.SetShaderParameter("eddies",_noise);
        mat.SetShaderParameter("evening",world.Light==Light.Night);
        _batch=new MultiMesh {
            TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,UseCustomData=true,
            Mesh=new QuadMesh{Material=mat},InstanceCount=384,VisibleInstanceCount=0
        };
        world.Root.Add(new MultiMeshInstance3D {
            // Share the mirror-visible layer with the rival. Keep it out of the road probes.
            Name="Tire smoke",Multimesh=_batch,Layers=4,
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off
        });
    }
    public void Dispose()
    {
        _batch.Dispose();
        _noise.Dispose();
    }

    void Emit(RaceVehicle vehicle,float born)
    {
        var car=vehicle.State;
        if(!car.Rolling||car.Failed||car.Spin<.09)return;
        float strength=(float)Clamp(Sqrt(car.Spin)*(.38+car.TireHeat*1.38),0,1);
        for(int i=2;i<4;i++) {
            var wheel=vehicle.Model.Wheels[i].Position;
            var at=V(car.Side+wheel.X,.115,wheel.Z-car.Position+.083);
            float seed=_random.NextSingle();
            var drift=V(Sign(wheel.X)*(.39+seed*1.23),.16+_random.NextSingle()*1.13,.57+_random.NextSingle()*1.7);
            _cloud.Add(new(at,drift,born,seed,strength));
        }
    }
    public void Update(double dt,RaceVehicle player,RaceVehicle rival)
    {
        if(!player.State.Rolling && _cloud.Count==0)return;
        if(player.State.Approach==0)return;
        _time+=(float)dt;
        while(_next<_time) {
            Emit(player,_next); Emit(rival,_next);
            _next+=_interval;
        }
        int count=0;
        for(int i=0;i<_cloud.Count;i++) {
            var p=_cloud[i];
            float age=_time-p.Born;
            float life=age/(2.72f+p.Seed*1.26f);
            if(life>=1)continue;
            _cloud[count]=p;
            float spread=1-Mathf.Exp(-age*1.57f);
            var pos=p.Start+p.Drift*spread+V(.28*age,.205*age*age,.37*age);
            float size=.47f+spread*(1.22f+p.Power*.57f)+age*(.68f+p.Seed*.54f);
            float alpha=p.Power*(1-life*life)*(_interval*8.7f);
            _batch.SetInstanceTransform(count,new Transform3D(Basis.Identity.Scaled(Vector3.One*size),pos));
            _batch.SetInstanceCustomData(count++,new Color(age,p.Seed*6.28f,p.Seed*1.9f-.95f,alpha));
        }
        _cloud.RemoveRange(count,_cloud.Count-count);
        _batch.VisibleInstanceCount=count;
    }
}
