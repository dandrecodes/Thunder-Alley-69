using Godot;
using static Bellflower.Shop;
namespace Bellflower;

// Collect flat-shaded solids into one surface. Local +Z faces the viewer.
// Cars, doors, street furniture and lamps that move stay separate.
public sealed class Scenery
{
    readonly List<Vector3> points=new(256), normals=new(256);
    readonly List<Color> colors=new(256);
    readonly List<Vector2> uv=new(256);
    readonly List<int> indices=new(384);
    public int Count => points.Count;
    public static StandardMaterial3D Finish(bool glow=false,bool doubleSided=false) => SurfaceDetail(new() {
        VertexColorUseAsAlbedo=true, VertexColorIsSrgb=true, Roughness=.72f,
        CullMode=doubleSided ? BaseMaterial3D.CullModeEnum.Disabled : BaseMaterial3D.CullModeEnum.Back,
        ShadingMode=glow?BaseMaterial3D.ShadingModeEnum.Unshaded:BaseMaterial3D.ShadingModeEnum.PerPixel
    });
    public static ShaderMaterial Foliage(bool low=false)
    {
        var leaves=new ShaderMaterial {Shader=Load<Shader>("Materials/Wind.gdshader")};
        leaves.SetShaderParameter("low",low);
        leaves.SetShaderParameter("grain",Load<Texture2D>("Materials/Cast.png"));
        return leaves;
    }
    // Batch each pose once per road section. Instances share the imported
    // geometry and its distance LODs. Only the shirt dye varies per person.
    readonly Dictionary<string,List<(Transform3D Pose,Color Dye)>> _people=new();
    public void Spectator(string shape,Transform3D pose,Color dye)
    {
        if(!_people.TryGetValue(shape,out var row))_people[shape]=row=[];
        row.Add((pose,dye.SrgbToLinear()));
    }
    void Crowd(Node parent,bool shadow)
    {
        var cast=Load<PackedScene>("World/Bystanders.glb").Instantiate<Node3D>();
        foreach(var (name,row) in _people) {
            var mesh=cast.Named<MeshInstance3D>(name)!.Mesh;
            var fabric=Wardrobe.Crowd(name[^1]-'0');
            var batch=new MultiMesh {
                TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,Mesh=mesh,
                UseCustomData=true,InstanceCount=row.Count
            };
            for(int i=0;i<row.Count;i++) {
                batch.SetInstanceTransform(i,row[i].Pose);
                var tint=row[i].Dye;
                // Derive style from the placement without consuming course RNG.
                var p=row[i].Pose.Origin;
                tint.A=Mathf.PosMod(Mathf.FloorToInt(p.X*43+p.Z*17),6)/5f;
                batch.SetInstanceCustomData(i,tint);
            }
            parent.AddChild(new MultiMeshInstance3D {
                Name=name,Multimesh=batch,MaterialOverride=fabric,LodBias=.52f,
                CastShadow=shadow?GeometryInstance3D.ShadowCastingSetting.On:GeometryInstance3D.ShadowCastingSetting.Off
            });
        }
        cast.Free();
    }
    public MeshInstance3D? Build(Node parent,Material? mat=null,bool shadow=true)
    {
        if(_people.Count!=0)Crowd(parent,shadow);
        if(Count==0)return null;
        return Render(parent,Make(),mat??Finish(),default,shadow);
    }
    public ArrayMesh Make()
    {
        // Keep native buffers alive through the mesh upload. A race or yard
        // builds many surfaces in succession, so release each one promptly.
        using Godot.Collections.Array data=new();
        data.Resize((int)Mesh.ArrayType.Max);
        data[(int)Mesh.ArrayType.Vertex]=points.ToArray();
        data[(int)Mesh.ArrayType.Normal]=normals.ToArray();
        data[(int)Mesh.ArrayType.TexUV]=uv.ToArray();
        data[(int)Mesh.ArrayType.Color]=colors.ToArray();
        data[(int)Mesh.ArrayType.Index]=indices.ToArray();
        var mesh=new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,data);
        return mesh;
    }
    void Put(Vector3 point, Vector3 normal,Color color,float u,float v)
    {
        points.Add(point); normals.Add(normal); colors.Add(color); uv.Add(new(u,v));
    }
    public void Triangle(Vector3 a, Vector3 b, Vector3 c, Color color)
    {
        int i=Count;
        var n=(b-a).Cross(c-a).Normalized();
        Put(a,n,color,0,1);Put(b,n,color,1,1);Put(c,n,color,.5f,0);
        indices.Add(i);indices.Add(i+2);indices.Add(i+1);
    }
    public void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color color,Vector3? normal=null,float w=1,float h=1)
    {
        int i=Count;
        var n=normal??(b-a).Cross(d-a).Normalized();
        Put(a,n,color,0,h);Put(b,n,color,w,h);Put(c,n,color,w,0);Put(d,n,color,0,0);
        indices.Add(i);indices.Add(i+2);indices.Add(i+1);
        indices.Add(i);indices.Add(i+3);indices.Add(i+2);
    }
    public void Terrain(Vector3 p,Vector3 q,Vector3 r,Vector3 s,Vector3 n,Vector3 m,Vector3 k,Vector3 l,Color tint)
    {
        int i=Count;
        Put(p,n,tint,0,1);Put(q,m,tint,1,1);Put(r,k,tint,1,0);Put(s,l,tint,0,0);
        indices.Add(i);indices.Add(i+2);indices.Add(i+1);
        indices.Add(i);indices.Add(i+3);indices.Add(i+2);
    }
    public void Panel(Vector3 center,Vector3 right,Vector3 up,Color color)
    {
        var r=right*.5f; var u=up*.5f;
        Face(center-r-u,center+r-u,center+r+u,center-r+u,color);
    }
    public void Solid(Vector3 p,Vector3 size,Color color,double yaw=0)
    {
        var side=X.Rotated(Up,(float)yaw);var front=Z.Rotated(Up,(float)yaw);
        Solid(p,side*size.X,Up*size.Y,front*size.Z,color);
    }
    public void Solid(Vector3 p,Vector3 a,Vector3 b,Vector3 c,Color color)
    {
        Panel(p+c*.5f,a,b,color); Panel(p-c*.5f,-a,b,color);
        Panel(p+a*.5f,-c,b,color); Panel(p-a*.5f,c,b,color);
        Panel(p+b*.5f,a,-c,color); Panel(p-b*.5f,a,c,color);
    }
    public void Rod(Vector3 from, Vector3 to, double radius,Color color, int sides=6, double taper=1)
    {
        Vector3 dir=(to-from).Normalized(); if(dir==default)return;
        Vector3 right=dir.Cross(Math.Abs(dir.Y)>.95f?Z:Up).Normalized()*(float)radius;
        Vector3 first=right;
        for(int k=1;k<=sides;k++){
            Vector3 r=first.Rotated(dir,Mathf.Tau*k/sides);
            Face(from+right,from+r,to+r*(float)taper,to+right*(float)taper,color);
            Triangle(to,to+right*(float)taper,to+r*(float)taper,color);
            right=r;
        }
    }
}

public static class Neighborhood
{
    public static ArrayMesh Palm(int seed,float height=1,int detail=1,bool feathered=false)
    {
        Random random=new(seed);
        Scenery tree=new();
        float Noise(double r)=>(float)((random.NextDouble()*2-1)*r);
        var drift=V(Noise(1.04),0,Noise(1.01));
        Vector3 Stem(double t)=>drift*(float)Math.Sin(t*1.5)+Up*(float)(t*height);
        int bands=feathered?(detail>0?54:12):(detail>0?36:7);
        for(int i=0;i<bands;i++){
            float t=i/(float)bands;
            tree.Rod(Stem(t),Stem((i+1)/(double)bands),.162+.12*Math.Pow(1-t,4)+.07*Math.Pow(t,5),ColorOf("796655")*(1+Noise(.134)),detail>0?9:6,.91);
        }
        var head=Stem(1);
        for(int i=0;i<(detail>0?43:24);i++) {
            float t=i/(detail>0?43f:24f);
            Vector3 dir=Z.Rotated(Up,(float)(i*2.399+Noise(.15)));
            Vector3 side=Up.Cross(dir);
            bool falling=t<(feathered?.158:.21);
            float len=(falling&&feathered?1.88f:2.78f)+Noise(.49);
            float pitch=(float)(t*1.89-.5+Noise(.16));
            Color leaf=ColorOf(falling?"755434":t>.79?"6a773f":"3f5527")*(1+Noise(.27));
            Vector3 StemAt(double f) {
                double angle=pitch-f*(falling?.7:.65);
                return head+dir*(float)(len*f*Math.Cos(angle))+Up*(float)(len*f*Math.Sin(angle));
            }
            tree.Rod(head,StemAt(.27),.042,ColorOf("706136"),4,.36);
            int count=feathered?(detail>0?23:11):(detail>0?19:6);
            float width=.41f+Noise(.09);
            for(int k=0;k<count;k++) {
                double a=.115+k*.885/count, b=.115+(k+1)*.885/count;
                double next=.115+(k+1.4)*.885/count;
                Vector3 Edge(double f,int s)=>StemAt(f+.078)+((float)Math.Pow(Math.Max(0,Math.Sin(f*Math.PI)),.64f)*width*(side*s-Up*(.57f+Noise(.3))));
                for(int s=-1;s<=1;s+=2) {
                    var color=leaf*(1+Noise(.13));
                    if(feathered) {
                        // Each blade opens from a full-width root to a split tip.
                        double halfway=(a+b)*.5;
                        var mid=StemAt(halfway);
                        var tip=mid+(Edge(halfway,s)-mid)*(.97f+Noise(.19));
                        var end=(StemAt(b)-StemAt(a))*(.196f+Noise(.102));
                        tree.Face(StemAt(a),StemAt(b),tip+end,tip-end,color);
                        continue;
                    }
                    if(s==1)tree.Face(StemAt(a),StemAt(b),Edge(Math.Min(next,1),s),Edge(a,s),color);
                    else tree.Face(StemAt(b),StemAt(a),Edge(a,s),Edge(Math.Min(next,1),s),color);
                }
            }
        }
        return tree.Make();
    }

    public static void Bungalow(Node3D parent,Vector3 p,double yaw,string paint,int porch=-1,List<ShaderMaterial>? windows=null)
    {
        var house=Group(parent,"Bungalow",p);house.Rotation=V(0,yaw,0);
        var street=porch>=0?new BungalowFinish(paint,porch):null;
        var body=street?.Walls ?? Map("white_plaster_02",3,paint);
        var wood=Map("brown_planks_04",2.6,"eee5d6");
        var roof=street?.Roof ?? Map("roof_tiles",2.4,"957e6b");
        var trim=ColorMat("fffff5");
        var glass=ColorMat("516167",.12f,.32f);
        StaticGeometry.Block(house,V(0,1.55,-3.15),V(10.53,2.96,6.09));
        Box(house,body,V(0,1.55,-3.15),V(10.72,3.1,6.3));
        for(int s=-1;s<=1;s+=2) {
            Box(house,roof,V(s*2.85,3.51,-3.16),V(5.98,.25,7.45)).Rotation=V(0,0,-s*.24);
            Box(house,trim,V(s*2.85,3.51,.601),V(6,.29,.135)).Rotation=V(0,0,-s*.24);
            Box(house,trim,V(5.3*s,1.51,.032),V(.16,2.99,.055));
        }
        Scenery gable=new();
        gable.Triangle(V(-5.36,2.80,.01),V(5.36,2.80,.01),V(0,4.13,.01),street==null?ColorOf(paint):Colors.White);
        gable.Build(house,street?.Gable);
        Box(house,trim,V(0,2.76,.035),V(10.88,.088,.09));
        foreach(float x in new[]{-3.09f,1.77f,3.84f}) {
            float w=x<0?3.12f:1.34f;
            Box(house,trim,V(x,1.62,.031),V(w+.22,1.58,.135));
            if(street==null)Box(house,glass,V(x,1.62,.118),V(w,1.39,.057));
            else street.Pane(x,w);
            Box(house,trim,V(x,1.62,.156),V(.047,1.39,.04));
            Box(house,trim,V(x,1.62,.156),V(w,.047,.04));
        }
        Box(house,trim,V(-.335,1.215,.063),V(1.24,2.43,.21));
        Box(house,wood,V(-.335,1.156,.18),V(1.04,2.29,.08));
        Box(house,trim,V(-.335,.101,.53),V(1.98,.21,1.17));
        Box(house,body,V(3.23,3.78,-2.8),V(.95,1.829,.74));
        if(street==null)return;
        var ivory=ColorOf("eee3cf");
        var iron=ColorOf("383531");
        var muted=ColorOf("a89982");
        var accent=street.Accent;
        var outside=new Scenery();
        var brick=street.Brick;
        Box(house,brick,V(3.23,4.139,-2.8),V(.978,1.426,.773));
        outside.Solid(V(3.23,4.849,-2.8),V(1.136,.131,.905),muted);
        outside.Solid(V(3.23,4.968,-2.8),V(.737,.148,.537),iron);
        outside.Solid(V(0,3.452,.052),V(1.013,.492,.064),ivory);
        for(int i=0;i<6;i++)outside.Solid(V(0,3.292+i*.065,.09),V(.894,.033,.04),iron);
        double port=porch%2==0?1.584:2.341;
        double corner=porch%2==0?0:1.122;
        outside.Solid(V(corner-.342,.104,.968),V(port*2.09,.21,1.936),muted);
        outside.Solid(V(corner-.342,2.611,.959),V(port*2.27,.226,2.371),ivory);
        for(int i=0;i<6;i++)
            outside.Solid(V(corner-.342,2.726+i*.053,1.032-i*.171),V(port*2.25,.074,2.064-i*.338),accent);
        for(int s=-1;s<=1;s+=2){
            var post=V(corner-.342+s*(port-.183),0,1.619);
            outside.Solid(post+Up*.491f,V(.352,.76,.351),muted);
            outside.Solid(post+Up*.875f,V(.429,.092,.426),ivory);
            outside.Solid(post+Up*1.686f,V(.156,1.741,.156),ivory);
        }
        outside.Solid(V(-.335,1.244,.226),V(.983,2.198,.038),accent);
        outside.Solid(V(-.335,1.821,.253),V(.794,.714,.033),iron);
        outside.Solid(V(-.335,1.821,.272),V(.034,.715,.036),muted);
        outside.Solid(V(-.335,1.821,.272),V(.803,.034,.036),muted);
        outside.Rod(V(-.713,1.034,.266),V(-.713,1.034,.338),.054,ColorOf("d1b87b"));
        outside.Solid(V(.573,1.716,.163),V(.18,.354,.19),iron);
        outside.Solid(V(.573,1.716,.184),V(.203,.256,.19),ColorOf("d8c58f"));
        foreach(float x in new[]{-3.09f,1.77f,3.84f}) {
            float width=x<0?3.12f:1.34f;
            outside.Solid(V(x,.805,.142),V(width+.401,.11,.283),ivory);
            for(int j=0;j<(porch%2==0?11:6);j++)
                outside.Solid(V(x,2.277-.081*j,.149),V(width-.03,.032,.012),muted*.79f);
            for(int s=-1;s<=1;s+=2) {
                double xl=x+s*(width*.5+.259);
                outside.Solid(V(xl,1.619,.092),V(.326,1.576,.126),accent);
                for(int j=0;j<13;j++)outside.Solid(V(xl,.982+j*.104,.168),V(.266,.054,.047),accent*.718f);
            }
        }
        // Rabbit-ear era rooftop television aerial.
        var top=V(-2.16,5.732,-1.847);
        outside.Rod(top-Up*2.26f,top,.023,iron);
        outside.Rod(top-Z*.93f,top+Z*.93f,.017,iron);
        for(int i=-4;i<=4;i++) {
            var arm=X*(.92f+i*.049f);
            outside.Rod(top+Z*i*.21f-arm,top+Z*i*.21f+arm,.012,iron,4);
        }
        street.Fit(house,outside,port,corner,windows);
        outside.Build(house,street.Woodwork);
    }
}
