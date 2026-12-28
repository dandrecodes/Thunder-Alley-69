using Godot;
using static Bellflower.Shop;

namespace Bellflower;

// The anchors in automobiles.py include the bracket tilt. Build each sheet,
// pressed legends, hardware and validation decal as a single opaque surface.
static class NumberPlate
{
    sealed record Die(Vector3[] Points,int[] Triangles);
    static readonly Dictionary<string,Die> Dies=ReadDies();

    static Dictionary<string,Die> ReadDies()
    {
        Dictionary<string,Die> dies=[];
        foreach(string row in Godot.FileAccess.GetFileAsString("res://Assets/PlateDies.txt")
                    .Split('\n',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries)) {
            var fields=row.Split('|');
            var xyz=Array.ConvertAll(fields[1].Split(' '),int.Parse);
            var points=new Vector3[xyz.Length/3];
            for(int i=0;i<points.Length;i++)points[i]=V(xyz[3*i]*.01,xyz[3*i+1]*.01,xyz[3*i+2]);
            dies.Add(fields[0],new(points,Array.ConvertAll(fields[2].Split(' '),int.Parse)));
        }
        return dies;
    }

    public static ShaderMaterial Mount(Node3D anchor,Car car,bool rear,int year,bool close)
    {
        // Coordinates on the sheet in mm, from its centre. UV carries the
        // finish and the shoulder height, independent of the lighting.
        const int Black=0,Gold=1,Steel=2,Paper=3,Ink=4;
        List<Vector3> points=[];
        List<Vector3> normals=[];
        List<Vector2> finish=[];
        List<int> indices=[];
        void Press(string name,double x,double y,double z,double height,int surface,double sx=1,double sy=1)
        {
            var die=Dies[name];
            int start=points.Count;
            foreach(var v in die.Points) {
                points.Add(V((x+v.X*sx)*.001,(y+v.Y*sy)*.001,(z+height*v.Z)*.001));
                normals.Add(Vector3.Zero);
                finish.Add(new(surface,v.Z));
            }
            for(int i=0;i<die.Triangles.Length;i+=3) {
                int a=start+die.Triangles[i],b=start+die.Triangles[i+1],c=start+die.Triangles[i+2];
                if(height==0 && (finish[a].Y+finish[b].Y+finish[c].Y)<3)continue;
                var n=(points[c]-points[a]).Cross(points[b]-points[a]).Normalized();
                normals[a]+=n;normals[b]+=n;normals[c]+=n;
                indices.Add(a);indices.Add(b);indices.Add(c);
            }
        }
        void Legend(string text,double x,double y,double z,double advance,double sx,double sy,double height,int surface)
        {
            double left=x-(text.Length-1)*advance*.5;
            for(int i=0;i<text.Length;i++)Press(text[i].ToString(),left+i*advance,y,z,height,surface,sx,sy);
        }

        Press("steel",0,0,0,0,Black);
        if(close)Press("rim",0,0,.01,1.1,Black);
        if(close)foreach(int side in new[]{-1,1}) {
            Press("well",side*120,52,.02,.78,Black);
            foreach(int row in new[]{-1,1}) {
                double x=88.9*side,y=60.325*row;
                Press("slot",x,y,.06,0,Ink);
                Press("washer",x,y,.13,1,Steel);
                Press("bolt",x,y,1.16,2.2,Steel);
                Press("cut",x,y,3.43,0,Ink);
                Press("cut",x,y,3.44,0,Ink,.17,5);
            }
        }
        const string state="CALiFORNiA";
        double heading=-74;
        foreach(char letter in state) {
            bool narrow=letter=='i';
            double advance=narrow?7:16.75;
            Press(letter.ToString(),heading+advance/2,52,.02,close?1.24:0,Gold,.34,.255);
            heading+=advance;
        }
        string number=car.Plate.Replace(" ","");
        bool commercial=Registration.Commercial(car.Model);
        // Half spaces divide ABC 123 or A 12 345, with a narrower pitch on trucks.
        for(int i=0;i<number.Length;i++) {
            double x=commercial ? -118+i*43+(i>=1?10:0)+(i>=3?11:0) : -117+i*44+(i>=3?14:0);
            Press(number[i].ToString(),x,-10,.02,close?1.86:0,Gold);
        }
        uint seed=0;
        foreach(char ch in number)seed=unchecked(seed*131+ch);
        if(rear)Press("decal",120,52,.21,0,Paper);
        if(rear && close) {
            Legend("CALIFORNIA",120,60,.34,3,.061,.043,0,Ink);
            Legend("19",106.5,52,.34,7,.15,.165,0,Ink);
            Legend("69",133.5,52,.34,7,.15,.165,0,Ink);
            Press("seal",120,52,.34,0,Ink);
            Press("star",120,52,.34,0,Ink);
            Legend((seed%10000000).ToString("D7"),120,44,.34,3.65,.068,.045,0,Ink);
        } else if(close) {
            // The unpainted base-year stamp remains visible on the front.
            Legend("63",120,52,.01,13,.25,.22,.9,Black);
        }
        for(int i=0;i<normals.Count;i++)
            normals[i]=normals[i].LengthSquared()>0 ? normals[i].Normalized() : Vector3.Back;
        using Godot.Collections.Array data=new();
        data.Resize((int)Mesh.ArrayType.Max);
        data[(int)Mesh.ArrayType.Vertex]=points.ToArray();
        data[(int)Mesh.ArrayType.Normal]=normals.ToArray();
        data[(int)Mesh.ArrayType.TexUV]=finish.ToArray();
        data[(int)Mesh.ArrayType.Index]=indices.ToArray();
        // Keep the material with the car so road film can change in place.
        using var mesh=new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,data);
        var material=new ShaderMaterial{Shader=Load<Shader>("Materials/Plate.gdshader")};
        material.SetShaderParameter("wear_map",Load<Texture2D>("Materials/Wear.png"));
        // Even a 1929 pickup received new plates in 1963.
        float age=Math.Clamp((year-Math.Max(car.Model.Year,1963))/6f,0,1);
        float wear=age*(.13f+.87f*(float)Math.Clamp(car.Patina,0,1));
        uint sideSeed=unchecked(seed*2654435761u+(rear?0u:1974213785u));
        material.SetShaderParameter("wear",wear);
        material.SetShaderParameter("variation",WearOffset(sideSeed));
        material.SetShaderParameter("bend",(sideSeed%4)==0 ? wear*.005f : 0f);
        // Clear the cast mounting studs on the backing by 0.4 mm.
        var panel=Render(anchor,mesh,material,V(0,0,rear?.0027:-.0027),false);
        panel.Name="Registration";
        if(!rear)panel.Rotation=V(0,Math.PI,0);
        return material;
    }
}
