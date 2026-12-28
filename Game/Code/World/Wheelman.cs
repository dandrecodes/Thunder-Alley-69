using Godot;
using static Bellflower.Shop;
using static System.Math;
namespace Bellflower;

public sealed class Wheelman
{
    readonly CarModel _car;
    internal readonly Node3D DriverRoot;
    readonly Vector3 _hub;
    readonly Skeleton3D _rig;
    readonly MeshInstance3D[] _exterior;
    readonly Joint _head;
    readonly Joint[] _shoulder=new Joint[2], _elbow=new Joint[2], _wrist=new Joint[2];
    readonly OmniLight3D? _dash;
    readonly List<(MeshInstance3D Mesh,int Surface,Material Exterior)> _glass=[];
    ShaderMaterial? _inside;
    bool _inCabin;
    static readonly Vector3 Shaft=V(0,.318,.948).Normalized();
    // The exported hand pose is tangent to the wheel at nine and three.
    static readonly Vector3 ReferenceHub=V(0,-.370,-.397);

    readonly struct Joint(Skeleton3D rig,int index)
    {
        public readonly Transform3D Rest=rig.GetBoneGlobalRest(index);
        public Vector3 Origin=>Rest.Origin;
        public void Move(Vector3 origin,Basis rotation)=>
            rig.SetBoneGlobalPose(index,new Transform3D(rotation*Rest.Basis,origin));
        public void Aim(Vector3 from,Vector3 to,Joint end)
        {
            var bind=end.Origin-Origin;
            var dir=to-from;
            var q=new Basis(new Quaternion(bind.Normalized(),dir.Normalized()));
            Move(from,q.Scaled(Vector3.One*(dir.Length()/bind.Length())));
        }
    }

    public Wheelman(CarModel car,bool hero,Light light,bool rain=false,bool exteriorOnly=false)
    {
        _car=car;
        var eye=car.Body.ToLocal(car.Nodes["DriverEye"].GlobalPosition);
        var kit=DriverRoot=Scene(car.Body,"World/Driver.glb");
        kit.Position=eye;
        _hub=car.Body.ToLocal(car.Nodes["Steering"].GlobalPosition)-eye;
        _rig=Walk(kit).OfType<Skeleton3D>().Single();
        var meshes=Walk(kit).OfType<MeshInstance3D>().ToArray();
        _exterior=meshes.Where(m=>m.Name!="Arms"&&m.Name!="Watch").ToArray();
        if(!meshes.Any(m=>m.Name=="Arms"))throw new InvalidOperationException("Missing driver arms.");
        var suit=Wardrobe.Driver(hero);
        foreach(var m in meshes) {
            m.ExtraCullMargin=.45f;
            if(m.Name.ToString() is "Arms" or "Face" or "Jeans" or "Clothes" or "Shoes") {
                m.SetSurfaceOverrideMaterial(0,suit);
                continue;
            }
            if(m.GetActiveMaterial(0) is not StandardMaterial3D source)continue;
            var mat=(StandardMaterial3D)source.Duplicate();
            if(m.Name=="Brow")mat.AlbedoColor=ColorOf("997464");
            if(m.Name!="Brow"&&m.Name!="Lash"&&mat.Transparency!=BaseMaterial3D.TransparencyEnum.Disabled) {
                mat.Transparency=BaseMaterial3D.TransparencyEnum.AlphaScissor;
                mat.AlphaScissorThreshold=m.Name=="Hair"?.33f:.51f;
            }
            m.SetSurfaceOverrideMaterial(0,mat);
        }
        Joint Get(string name)=>new(_rig,_rig.FindBone(name));
        _head=Get("Head");
        for(int j=0;j<2;j++) {
            string side=j==0?"L":"R";
            _shoulder[j]=Get("Shoulder"+side);
            _elbow[j]=Get("Elbow"+side);
            _wrist[j]=Get("Grip"+side);
        }
        if(hero && !exteriorOnly) {
            if(car.Nodes.TryGetValue("Windshield",out var front)) {
                foreach(var pane in Walk(front).OfType<MeshInstance3D>())
                    for(int i=0;i<pane.Mesh.GetSurfaceCount();i++)
                        if(pane.Mesh.SurfaceGetMaterial(i)?.ResourceName=="Glass")
                            _glass.Add((pane,i,pane.GetActiveMaterial(i)));
                if(_glass.Count>0) {
                    var pane=_glass[0];
                    _inside=car.Glass("Windshield",pane.Mesh,pane.Surface,inside:true);
                    _inside.SetShaderParameter("rain",rain);
                    _inside.SetShaderParameter("daylight",light==Light.Night?.09f:light==Light.Sunset?.54f:1f);
                }
            }
            car.Instruments();
            if(light!=Light.Day) {
                _dash=Bulb(car.Body,eye+_hub+V(.049,.116,.176),"ffcb86",.099,.813);
                _dash.LightCullMask=2;
                _dash.LightSpecular=.02f;
                _dash.OmniAttenuation=.523f;
            }
        }
        Pose(false);
    }

    public void Pose(bool cabin)
    {
        foreach(var m in _exterior)m.Visible=!cabin;
        if(_inCabin!=cabin) {
            _inCabin=cabin;
            foreach(var pane in _glass)
                pane.Mesh.SetSurfaceOverrideMaterial(pane.Surface,cabin?_inside:pane.Exterior);
        }
        if(_dash!=null)_dash.Visible=cabin;
        // Follow normal steering exactly. Feed the rim through the palms
        // near full lock without wrapping around at +/- pi.
        float angle=_car.SteeringAngle;
        float turn=Abs(angle)<.55f?angle:Sign(angle)*(.55f+.34f*Mathf.Tanh((Abs(angle)-.55f)/.34f));
        _head.Move(_head.Origin,new Basis(Up,turn*.22f));
        for(int j=0;j<2;j++) {
            int side=j*2-1;
            var rotate=new Basis(Shaft,side*.374f+turn);
            var wrist=_hub+rotate*(_wrist[j].Origin-ReferenceHub);
            var shoulder=_shoulder[j].Origin;
            var reach=wrist-shoulder;
            var axis=reach.Normalized();
            var pole=V(side*.306,-1,.13).Slide(axis).Normalized();
            float upper=(_elbow[j].Origin-shoulder).Length();
            float forearm=(_wrist[j].Origin-_elbow[j].Origin).Length();
            float d=reach.Length();
            float projected=(d*d+upper*upper-forearm*forearm)/(2*d);
            var elbow=shoulder+axis*projected+pole*Mathf.Sqrt(Max(0,upper*upper-projected*projected));
            _shoulder[j].Aim(shoulder,elbow,_elbow[j]);
            _elbow[j].Aim(elbow,wrist,_wrist[j]);
            _wrist[j].Move(wrist,rotate);
        }
    }
}
