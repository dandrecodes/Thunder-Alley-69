using Godot;
using static Bellflower.Shop;
namespace Bellflower;

// Development-only views inside the service bay and through its open door.
public static class RoofReview
{
    static readonly (Vector3 From,Vector3 To,float Lens)[] Looks=[
        (V(.88,2.18,-.72),V(-4.39,1.966,-.72),57),
        (V(-1.659,2.35,2.096),V(-4.311,2.443,-.83),39),
        (V(-2.511,2.09,-3.847),V(-4.26,2.5,-.87),45),
        (V(-1.737,2.26,.549),V(-4.424,2.307,2.604),37),
        (V(-1.865,2.419,-3.422),V(-3.206,2.708,-5.873),39),
        (V(.416,1.316,1.767),V(-.966,3.442,-.551),70),
        (V(-2.149,1.612,-3.657),V(-3.958,1.041,-4.739),32),
        (V(-.832,2.042,1.864),V(-1.789,2.236,4.234),26),
        (V(3.67,1.62,-.48),V(26,1.92,-2.05),25),
        (V(3.22,1.54,.2),V(28,2.35,11.25),23),
        (V(1.2,1.67,-1.81),V(26,.89,-1.55),29)
    ];
    public static int Count=>Looks.Length;
    public static void Angle(Garage bay,int index)
    {
        var space=bay.Root.Named<Node3D>("Driveway")!;
        var (eye,center,lens)=Looks[index];
        bay.Camera.GlobalPosition=space.ToGlobal(eye);
        bay.Camera.LookAt(space.ToGlobal(center));
        bay.Camera.Fov=lens;
        if(center.X>20 && bay.Camera.Attributes is CameraAttributesPractical focus)
            focus.DofBlurFarEnabled=false;
    }
    public static int Check(Garage bay)
    {
        var space=bay.Root.Named<Node3D>("Driveway")!;
        var room=space.Named<Node3D>("Shop")!;
        var roof=room.Named<Node3D>("Trusses")!;
        var lights=room.Named<Node3D>("Pendants")!;
        var yard=space.Named<Node3D>("Outside")!;
        var members=Walk(roof).OfType<MeshInstance3D>().ToArray();
        int issues=0;
        var local=space.GlobalTransform.AffineInverse();
        Aabb InRoom(GeometryInstance3D n)=>local*n.GlobalTransform*n.GetAabb();
        var deck=roof.Named<MeshInstance3D>("Roof deck")!;
        var underside=InRoom(deck).Position.Y;
        var highest=members.Where(m=>m!=deck).Max(m=>InRoom(m).End.Y);
        if(Math.Abs(highest-underside)>.001f) {
            GD.Print($"COLLISION top chords at {highest:F4} m, roof at {underside:F4} m");
            issues++;
        }
        var studs=room.Named<Node3D>("Service wall studs")!;
        var desk=space.Named<Node3D>("Accounts desk")!;
        var deskEdge=Walk(desk).OfType<MeshInstance3D>().Min(n=>InRoom(n).Position.X);
        var studEdge=Walk(studs).OfType<MeshInstance3D>().Max(n=>InRoom(n).End.X);
        var footing=InRoom(room.Named<MeshInstance3D>("Service wall footing")!).End.X;
        if(deskEdge<Math.Max(studEdge,footing)) {GD.Print("COLLISION desk against service wall");issues++;}
        GD.Print($"CLEARANCE chords {(underside-highest)*1000:F1} mm from roof / desk {(deskEdge-studEdge)*1000:F1} mm from studs / {(deskEdge-footing)*1000:F1} mm from footing");
        // A single batch can span opposite walls. Test each piece so the empty
        // volume between the fixtures doesn't count as a roof intersection.
        static IEnumerable<(GeometryInstance3D Node,Transform3D Pose,Aabb Box)> Pieces(GeometryInstance3D node)
        {
            var pose=node.GlobalTransform;
            if(node is MultiMeshInstance3D { Multimesh: { } batch }) {
                var bounds=batch.Mesh.GetAabb();
                int count=batch.VisibleInstanceCount<0?batch.InstanceCount:batch.VisibleInstanceCount;
                for(int i=0;i<count;i++)yield return (node,pose*batch.GetInstanceTransform(i),bounds);
            } else yield return (node,pose,node.GetAabb());
        }
        var fixtures=Walk(space).OfType<GeometryInstance3D>()
            .Where(n=>n.IsVisibleInTree()&&!yard.IsAncestorOf(n)&&(!room.IsAncestorOf(n)||lights.IsAncestorOf(n)))
            .SelectMany(Pieces).Where(f=>(local*f.Pose*f.Box).End.Y>2.07).ToArray();
        foreach(var (obj,pose,bounds) in fixtures) {
            var inRoom=local*pose*bounds;
            foreach(var strut in members) {
                // The test uses a conservative oriented box including trim and
                // all text. Face contact is allowed where a light is hung.
                var region=local*strut.GlobalTransform*strut.GetAabb();
                if(!region.Grow(-.001f).Intersects(inRoom))continue;
                var rel=strut.GlobalTransform.AffineInverse()*pose;
                if(!strut.GetAabb().Grow(-.001f).Intersects(rel*bounds))continue;
                var p=inRoom.GetCenter();
                GD.Print($"COLLISION {obj.GetParent().Name}/{obj.Name} at {p} touches {strut.Name} at {(local*strut.GlobalTransform).Origin}");
                issues++;
            }
        }
        GD.Print($"FRAMING {members.Length} timbers and roof surfaces / {fixtures.Length} high fixtures / {issues} potential intersections");
        return issues;
    }
}
