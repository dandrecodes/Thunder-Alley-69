using Godot;
using static Bellflower.Shop;
namespace Bellflower;

static class StaticGeometry
{
    public static void Block(Node parent,Vector3 center,Vector3 size,double yaw=0)
    {
        parent.AddChild(new OccluderInstance3D {
            Position=center,Rotation=V(0,yaw,0),Occluder=new BoxOccluder3D {Size=size}
        });
    }

    public static MultiMeshInstance3D Instances(Node parent,Mesh mesh,Material material,
        List<Transform3D> poses,bool shadows)
    {
        var batch=new MultiMesh {TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,
            Mesh=mesh,InstanceCount=poses.Count};
        for(int i=0;i<poses.Count;i++)batch.SetInstanceTransform(i,poses[i]);
        return parent.Add(new MultiMeshInstance3D {Multimesh=batch,MaterialOverride=material,
            CastShadow=shadows?GeometryInstance3D.ShadowCastingSetting.On:GeometryInstance3D.ShadowCastingSetting.Off});
    }

    // Only anonymous procedural solids. Keep each batch on its original parent
    // so wall visibility, assembly transforms and light layers remain independent.
    public static void Batch(Node root)
    {
        var groups=new Dictionary<(Node Parent,Material Mat,bool Shadow,int Sides),List<MeshInstance3D>>();
        foreach(var m in Walk(root).OfType<MeshInstance3D>()) {
            if(m.Mesh is not (BoxMesh or CylinderMesh) || !m.Visible || m.GetChildCount()!=0 ||
               m.Layers!=1 || m.Name.ToString().StartsWith('@')==false ||
               m.MaterialOverride is not StandardMaterial3D mat ||
               mat.Transparency!=BaseMaterial3D.TransparencyEnum.Disabled ||
               mat.AlbedoTexture!=null && !mat.Uv1WorldTriplanar)continue;
            var parent=m.GetParent();
            if(parent.Name.ToString() is "Trusses" or "Service wall studs" or "Pendants" or "Accounts desk" or "Calendar")continue;
            int sides=0;
            if(m.Mesh is CylinderMesh tube) {
                if(tube.TopRadius!=tube.BottomRadius || tube.Rings!=0)continue;
                sides=tube.RadialSegments;
            }
            var key=(parent,(Material)mat,m.CastShadow!=GeometryInstance3D.ShadowCastingSetting.Off,sides);
            if(!groups.TryGetValue(key,out var row))groups[key]=row=[];
            row.Add(m);
        }
        foreach(var (key,row) in groups) {
            if(row.Count<4)continue;
            var transforms=new List<Transform3D>(row.Count);
            foreach(var item in row) {
                var size=item.Mesh is BoxMesh box?box.Size:item.Mesh.GetAabb().Size;
                if(item.Mesh is CylinderMesh c)size=V(2*c.TopRadius,c.Height,2*c.TopRadius);
                transforms.Add(item.Transform.ScaledLocal(size));
            }
            Mesh unit=key.Sides==0?new BoxMesh {Size=Vector3.One}:
                new CylinderMesh{Height=1,TopRadius=.5f,BottomRadius=.5f,Rings=0,RadialSegments=key.Sides};
            Instances(key.Parent,unit,key.Mat,transforms,key.Shadow);
            foreach(var item in row)item.Free();
        }
    }
}
