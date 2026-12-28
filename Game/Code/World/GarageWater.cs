using Godot;
using static Bellflower.Shop;
namespace Bellflower;

public sealed partial class Garage
{
    internal double ClockFraction;
    Runoff? _runoff;
    void SyncWater(WashWater? water)
    {
        if(ReferenceEquals(_runoff?.Water,water))return;
        _runoff?.Floor.Free();
        _runoff=water==null?null:new Runoff(this,water);
    }

    // Keep the wet concrete separate from Auto, which is replaced when the
    // player changes cars, opens the paint shop or installs a part.
    sealed class Runoff
    {
        public readonly WashWater Water;
        public readonly Node3D Floor;
        readonly ShaderMaterial _tracks,_spots;
        readonly List<Drain> _drains=[];
        float _distance;
        public Runoff(Garage bay,WashWater water)
        {
            Water=water;
            Floor=Group(bay.Root,"WashWater");
            _distance=bay.DrivewayDistance;
            var model=Catalogue.Models[water.ModelId];
            var shader=Load<Shader>("Materials/WetFloor.gdshader");
            ShaderMaterial Surface(int priority) {
                var mat=new ShaderMaterial { Shader=shader,RenderPriority=priority };
                mat.SetShaderParameter("grain",Load<Texture2D>("Materials/Wear.png"));
                return mat;
            }
            _tracks=Surface(-4);
            _spots=Surface(-3);
            _spots.SetShaderParameter("pool",true);
            Vector3 Axle(bool rear) {
                double width=WheelTrim.Width(water.TireGrade,rear);
                return V(WheelTrim.TrackOffset(model,rear,width),rear?model.RearZ:model.FrontZ,
                    width*.092*model.Radius/.35);
            }
            var front=Axle(false);
            var rear=Axle(true);
            _tracks.SetShaderParameter("front",front);
            _tracks.SetShaderParameter("rear",rear);
            _tracks.SetShaderParameter("slicks",water.TireGrade==2);
            var lane=new PlaneMesh { Size=new(.66f,10) };
            var patch=new PlaneMesh { Size=new(.46f,.46f) };
            var bead=new SphereMesh { Radius=1,Height=2,RadialSegments=8,Rings=5 };
            var clear=new StandardMaterial3D { AlbedoColor=new(.38f,.52f,.59f,.76f),
                Transparency=BaseMaterial3D.TransparencyEnum.Alpha, Roughness=.045f, MetallicSpecular=1 };
            MeshInstance3D Add(Mesh mesh,Material material,Vector3 point) {
                var node=Render(Floor,mesh,material,point,false);
                node.Layers=2;
                node.GIMode=GeometryInstance3D.GIModeEnum.Disabled;
                return node;
            }
            void Outlet(double x,double z,double height,double start,double period,double size) {
                var point=V(x,.001,z);
                var spot=Add(patch,_spots,point);
                var drop=Add(bead,clear,point);
                spot.Visible=drop.Visible=false;
                _drains.Add(new(spot,drop,height,start,period,size));
            }
            // Runoff leaves the lower lip of each bumper and the sill ends.
            double side=model.Width*.0127, end=model.Length*.0127;
            foreach(int s in new[]{-1,1}) {
                Add(lane,_tracks,V(s*(front.X+rear.X)*.5,.001,2.4));
                Outlet(s*side*.73,-end+.078,.355,.41+s*.25,2.31+s*.54,.108);
                Outlet(s*side*.67,end-.082,.329,1.22-s*.69,2.84-s*.71,.099);
                Outlet(s*(side-.061),front.Y+.52,.234,1.52+s*.67,3.2+s*.6,.076);
                Outlet(s*(side-.067),rear.Y-.49,.238,2.63-s*.91,3.7-s*.48,.091);
            }
        }

        public void Update(Garage bay,double fraction)
        {
            // Only newly traversed concrete darkens. Driving away again
            // cannot retract the pair of prints left on the previous trip.
            _distance=Math.Min(_distance,bay.DrivewayDistance);
            double age=Water.Age+fraction;
            float remaining=(float)Math.Clamp(1-age/WashWater.Lifetime,0,1);
            _tracks.SetShaderParameter("travel",_distance);
            _tracks.SetShaderParameter("remaining",remaining);
            _spots.SetShaderParameter("remaining",remaining);
            bool parked=bay.Car.Id==Water.CarId && bay.DrivewayDistance==0 && bay.Car.WetSeconds>0;
            foreach(var drain in _drains)
                drain.Update(Water.DripTime+(parked?fraction:0),parked&&bay.Auto.Root.Visible,bay.Lift+bay.Auto.Lowered);
        }
    }

    sealed class Drain(MeshInstance3D spot,MeshInstance3D drop,double height,double start,double period,double size)
    {
        public void Update(double seconds,bool dripping,float lift)
        {
            // The gaps lengthen as the panel drains. The same clock drives
            // the falling bead, the impact ring and the growing damp spot.
            double head=height+lift;
            double flight=Math.Sqrt(2*head/9.81);
            double impact=start+flight;
            int count=0;
            double last=-10;
            while(impact<=seconds && impact<55) {
                last=impact;
                impact+=period+.82*count++;
            }
            double fall=seconds-(impact-flight);
            drop.Visible=dripping && impact<55 && fall>=0;
            if(drop.Visible) {
                double speed=9.81*fall;
                drop.Position=spot.Position+Up*(float)(head-speed*fall*.5);
                drop.Scale=V(.0042,.005+.005*speed,.0042);
            }
            spot.Visible=count>0;
            if(!spot.Visible)return;
            double since=seconds-last;
            double spread=1-Math.Exp(-.41*(count-Math.Exp(-since*17)));
            spot.SetInstanceShaderParameter("impact",new Vector2((float)(size*Math.Sqrt(spread)),dripping?(float)since:1));
        }
    }
}
