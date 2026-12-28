using Godot;
using static Bellflower.Shop;

namespace Bellflower;

// Project the actual imported upper skin onto a 6 mm grid in the car's
// horizontal plane. Compare that surface with the visible mechanical parts
// underneath. The check is a development aid, never part of gameplay.
static class PanelReview
{
    const float Pitch=.006f;
    static IEnumerable<MeshInstance3D> Pieces(Node? root) =>
        root==null?[]:Walk(root).OfType<MeshInstance3D>().Where(m=>m.Mesh!=null&&m.IsVisibleInTree());

    static string GroupOf(MeshInstance3D piece)=>piece.GetParent().Name.ToString();

    public static int Check(CarModel car,bool engineOnly=false)
    {
        int issues=0;
        var body=Pieces(car.Body).ToArray();
        Scan("Hood",Pieces(car.Motor).Concat(body.Where(m=>GroupOf(m) is "Frame" or "NoseBrace" or "Apron")));
        if(!engineOnly&&car.Model.Shape is not ("wagon" or "truck" or "ute" or "panel" or "buck"))
            Scan("Trunk",body.Where(m=>GroupOf(m) is "Boot" or "Frame" or "Tank"));
        return issues;

        void Scan(string name,IEnumerable<MeshInstance3D> parts)
        {
            var panel=body.Where(m=>GroupOf(m)==name || name=="Hood" &&
                (GroupOf(m) is "HoodSkin" or "BlowerHood" or "BlowerCowl" or "Scoop")).ToArray();
            if(panel.Length==0)throw new InvalidOperationException($"Missing {name} on {car.Model.Id}");
            var bounds=panel.Select(m=>m.GlobalTransform*m.GetAabb()).Aggregate((a,b)=>a.Merge(b));
            int width=(int)Math.Ceiling(bounds.Size.X/Pitch)+1,depth=(int)Math.Ceiling(bounds.Size.Z/Pitch)+1;
            float[] heights=new float[width*depth];
            int written=0;
            foreach(var p in panel) Project(p,true);
            if(written<50)throw new InvalidOperationException($"Could not sample {name} on {car.Model.Id}");
            foreach(var p in parts) Project(p,false);

            void Project(MeshInstance3D p,bool writing)
            {
                var xf=p.GlobalTransform;
                if(!writing) {
                    var box=xf*p.GetAabb();
                    if(box.End.Y<bounds.Position.Y || box.End.X<bounds.Position.X || box.Position.X>bounds.End.X ||
                        box.End.Z<bounds.Position.Z || box.Position.Z>bounds.End.Z)return;
                }
                xf.Origin-=bounds.Position;
                var vertices=p.Mesh.GetFaces();
                float worst=0,sx=0,sz=0;
                int points=0;
                for(int i=0;i+2<vertices.Length;i+=3) {
                    var a=xf*vertices[i];var b=xf*vertices[i+1];var c=xf*vertices[i+2];
                    if(!writing&&a.Y<=0&&b.Y<=0&&c.Y<=0)continue;
                    int x0=Math.Max(0,(int)Math.Ceiling(Math.Min(a.X,Math.Min(b.X,c.X))/Pitch));
                    int x1=Math.Min(width-1,(int)Math.Floor(Math.Max(a.X,Math.Max(b.X,c.X))/Pitch));
                    int z0=Math.Max(0,(int)Math.Ceiling(Math.Min(a.Z,Math.Min(b.Z,c.Z))/Pitch));
                    int z1=Math.Min(depth-1,(int)Math.Floor(Math.Max(a.Z,Math.Max(b.Z,c.Z))/Pitch));
                    if(x1<x0 || z1<z0)continue;
                    b-=a;c-=a;
                    float det=b.X*c.Z-c.X*b.Z;
                    // A vertical return is not a roof over the compartment.
                    if(Math.Abs(det)<1e-10 || writing&&Math.Abs(det)<.30f*b.Cross(c).Length())continue;
                    for(int z=z0;z<=z1;z++)for(int x=x0;x<=x1;x++) {
                        float dx=x*Pitch-a.X,dz=z*Pitch-a.Z;
                        float u=(dx*c.Z-dz*c.X)/det,v=(dz*b.X-dx*b.Z)/det;
                        if(u<0||v<0||u+v>1)continue;
                        int index=z*width+x;
                        float y=a.Y+u*b.Y+v*c.Y;
                        if(writing) {
                            if(y>heights[index]){heights[index]=y;written++;}
                        } else if(heights[index]>0 && y>heights[index]+.003f) {
                            points++;
                            if(y-heights[index]>worst) {
                                worst=y-heights[index];sx=x*Pitch+bounds.Position.X;sz=z*Pitch+bounds.Position.Z;
                            }
                        }
                    }
                }
                if(!writing&&points>2) {
                    GD.Print($"PANEL {car.Model.Id} {name} / {GroupOf(p)} {worst*1000:F1} mm / x {sx:F3} z {sz:F3} / {points} samples");
                    issues++;
                }
            }
        }
    }
}
