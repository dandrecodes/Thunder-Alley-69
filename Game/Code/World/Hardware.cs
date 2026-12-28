using Godot;
using static System.Math;
using static Bellflower.Shop;
namespace Bellflower;

// The shelf, the seller and the speed shop all use the same component meshes.
// Large assemblies are taken from the rigs that go into a car.
public sealed class Hardware
{
    public readonly Node3D Pivot;
    public readonly Spec Item;
    public readonly Vector3 Size;
    public double Diameter=>Max(Size.X,Max(Size.Y,Size.Z));
    readonly Dictionary<(Slot Slot,string Name),ShaderMaterial> _coats=[];
    readonly Part? _piece;
    readonly Car? _owner;
    public Hardware(Node3D parent,Spec part,Part? piece=null,Car? owner=null)
    {
        Item=part;
        _piece=piece;
        _owner=owner;
        Pivot=Group(parent,"Display");
        var rig=Group(Pivot,"Piece");
        double turn=0,roll=0;
        EngineSpec? spec=part.Slot==Slot.Block?Catalogue.Engines[part.Key]:
            Catalogue.Engines.Values.FirstOrDefault(e=>e.Id==part.Fit||e.Family==part.Fit);
        string layout=spec?.Layout switch {"I4"=>"Four","I6"=>"Six",_=>spec?.Early==true?"Flathead":"V8"};
        bool inline=layout is "Four" or "Six";
        int count=spec?.Cylinders??8;
        void Add(string kind,params string[] names)
        {
            var source=Instance("Cars/"+kind+".glb");
            foreach(var name in names) {
                var obj=source.Named<Node3D>(name)??throw new InvalidDataException(kind+" does not have "+name);
                MoveTo(obj,rig);
            }
            source.Free();
        }
        void Loose(string name)=>Add("LooseParts",name);
        void Power(params string[] names)=>Add(layout,names);
        void Underbody(params string[] names)=>Add("RunningGear",names);
        static string Throat(string fit)=>fit switch {"1"=>"SingleBarrel","2"=>"TwoBarrel","6"=>"ThreeDeuces","8"=>"DualQuads",_=>"FourBarrel"};
        int grade=part.Grade;
        switch(part.Slot) {
            case Slot.Block:
                Power("Crankcase","TimingLid","Banks","Rockers","Manifold","Ports"+spec!.Barrels,
                    "Ignition","Plugs","Leads","Manifolds","DriveBelt","Fan",Throat(spec.Barrels.ToString()));
                if(!inline)Power("ManifoldsR");
                if(spec.Barrels<6)Power("Air","WingNut");
                turn=PI;break;
            case Slot.Pistons:Loose("PistonSet");if(grade==2)Loose("Dome");break;
            case Slot.Heads:Loose("CylinderHead");break;
            case Slot.Cam:Loose("Camshaft");break;
            case Slot.Intake:
                Power("Manifold",part.Key=="blower"?"Blower":"Ports"+(int)part.Value);
                turn=PI/2;break;
            case Slot.Carb:Power(Throat(part.Fit));turn=part.Fit is "8" or "6"?PI/2:PI;break;
            case Slot.Cleaner:Power(grade==1?"AirChrome":"Air","WingNut");break;
            case Slot.Ignition:Loose("Distributor");roll=PI/2;break;
            case Slot.Plugs:Loose("Plugs"+count);break;
            case Slot.Headers:
                string bank=grade==0?"Manifolds":"Headers";
                if(inline) {
                    Power(bank);
                    rig.Named<Node3D>(bank)!.Rotation=V(0,0,-PI/2);
                    turn=PI/2;
                    break;
                }
                Power(bank,bank+"R");
                for(int side=-1;side<=1;side+=2) {
                    var pipes=rig.Named<Node3D>(side>0?bank+"R":bank)!;
                    pipes.Rotation=V(0,0,-side*PI/2);
                    pipes.Position=V(-side*.163,0,0);
                }
                turn=PI/2;break;
            case Slot.Cooling:
                Power("Radiator");
                // The parts counter displays the tank with its bare necks.
                rig.Named<Node3D>("UpperHose")!.Free();
                rig.Named<Node3D>("LowerHose")!.Free();
                break;
            case Slot.Clutch:Loose(part.Value==1?"Converter":grade==1?"RacePlate":"StreetPlate");break;
            case Slot.Gearbox:Underbody("Transmission");turn=PI*.689;break;
            case Slot.Axle:Loose("RearGear");break;
            case Slot.Diff:Loose("Carrier");break;
            case Slot.Exhaust:
                Underbody("LeftPipe");
                if(grade>0)Underbody("RightPipe");
                // Only show one bend on the loose part. Use the owner's
                // outlet shape on the cart, or a straight tip in the shop.
                ExhaustFit.Fit(_owner?.Model,key=>rig.Named<Node3D>(key),loose:true);
                ExhaustFit.Connect(rig.Named<Node3D>("LeftPipe")!,_owner?.Model,EngineMount.For(_owner?.Model),
                    _owner?.Grade(Slot.Springs)==1?-.0381f:0,_owner?.Engine.Cylinders<8,_owner?.Grade(Slot.Headers)>0,grade>0);
                turn=PI/2;
                break;
            case Slot.Brakes:Add("Wheel",grade==2?"Disc":"Drum");roll=PI/2;break;
            case Slot.Wheels:
                Add("Wheel",WheelTrim.Rims(part));
                roll=PI/2;break;
            case Slot.Tires:
                Add("Wheel",WheelTrim.Rubber(part));roll=PI/2;
                rig.Scale=V(WheelTrim.Width(part,true),1,1);break;
            case Slot.Shocks:Loose("Shocks");break;
            case Slot.Springs:
                if(part.Fit==Model.FordPickup) {
                    Underbody("TruckLeaves"); turn=PI/2;
                    if(grade==1)rig.Scale=V(1,.869,1);
                } else {Loose("Springs");if(grade==1)rig.Scale=V(.867,1,1);}
                break;
            case Slot.Bars:
                if(grade==2){Underbody("Traction");turn=PI*.5;}
                else if(grade==1){Underbody("AntiRoll");turn=PI;}
                else Loose("Links");
                break;
            default:throw new ArgumentOutOfRangeException(nameof(part));
        }
        rig.Rotation=V(0,turn,roll);
        var frame=Pivot.GlobalTransform.AffineInverse();
        Aabb? bounds=null;
        foreach(var mesh in Walk(rig).OfType<MeshInstance3D>()) {
            var local=(frame*mesh.GlobalTransform)*mesh.GetAabb();
            bounds=bounds?.Merge(local)??local;
            string node=mesh.GetParent().Name.ToString();
            Slot slot=part.Slot==Slot.Block?PartFinish.Assembly(node):part.Slot;
            for(int j=0;j<mesh.Mesh.GetSurfaceCount();j++) {
                if(mesh.Mesh.SurfaceGetMaterial(j) is not StandardMaterial3D mat)continue;
                if(mat.ResourceName=="Shadow")continue;
                var key=(slot,mat.ResourceName);
                if(!_coats.TryGetValue(key,out var coat)) {
                    var component=slot==part.Slot?part:Source(slot)?.Spec;
                    var rim=node=="Steel"&&part.Fit==Model.FordPickup?owner?.Finish??"ac2521":null;
                    coat=PartFinish.Component(mat,slot,component,spec,rim,slot==Slot.Wheels&&owner?.Blackout==true,
                        loose:part.Slot!=Slot.Block);
                    _coats[key]=coat;
                }
                mesh.SetSurfaceOverrideMaterial(j,coat);
            }
        }
        if(bounds is not Aabb box)throw new InvalidDataException(part.Id+" has no geometry.");
        rig.Position=-box.GetCenter();
        Size=box.Size;
        RefreshWear();
    }
    Part? Source(Slot slot)
    {
        if(slot==Item.Slot||_piece==null)return _piece;
        if(_owner!=null)return _owner.Fitted.GetValueOrDefault(slot)??_piece;
        // A used crate engine can contain parts with different histories.
        if(!_piece.Visible)return _piece;
        return _piece.Attached.FirstOrDefault(p=>p.Slot==slot)??_piece;
    }
    public void RefreshWear()
    {
        int year=PartFinish.CalendarYear(Pivot);
        foreach(var (key,coat) in _coats)PartFinish.Apply(coat,Source(key.Slot),year);
    }
    public void Stand(Vector3 where,double maxWidth,double angle=0)
    {
        float size=(float)Min(1,maxWidth/Diameter);
        Pivot.Scale=Vector3.One*size;
        Pivot.Position=where+Up*(Size.Y*size*.501f);
        Pivot.Rotation=V(0,angle,0);
    }
    public static void MoveTo(Node3D node,Node3D parent)
    {
        foreach(var n in Walk(node))n.Owner=null;
        node.GetParent().RemoveChild(node);
        parent.AddChild(node);
    }
    public static void Tool(Node3D parent,string name,Vector3 at,double angle=0,double scale=1)
    {
        var source=Instance("Cars/LooseParts.glb");
        var tool=source.Named<Node3D>(name)!;
        MoveTo(tool,parent);source.Free();
        tool.Rotation=V(0,angle,0);tool.Scale=Vector3.One*(float)scale;tool.Position=at;
    }
}
