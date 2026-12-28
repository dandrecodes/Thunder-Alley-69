using Godot;
using static Bellflower.Shop;

namespace Bellflower;

// The engine lives in body space. The running gear is scaled separately in
// all three axes. Fit the two together in meters before going to gear space.
readonly record struct EngineMount(double Scale,double Z)
{
    public static EngineMount For(Model m,double belt)
    {
        double scale=Math.Min(.985,Math.Min(m.Width*.0127/.863,(belt-.018)/1.02));
        if(m.Year<1942)scale*=m.Year<1935?.785:.909;
        double z=Math.Max(m.FrontZ,m.Length*-.0127+(m.Id=="tbird"?.995:.795)*scale);
        if(m.Id=="f100")z=m.FrontZ+.072;
        if(m.Year<1942)z=Math.Max(m.FrontZ+.16,m.Length*-.0127+.657*scale+.344);
        return new(scale,z);
    }

    // A loose system on the cart can be previewed without a car in the scene.
    public static EngineMount For(Model? m)
    {
        if(m==null)return new(1,-1.4);
        var body=Load<PackedScene>("Cars/"+m.Id+".glb").Instantiate<Node3D>();
        try {return For(m,body.Named<Node3D>("Hood")!.Position.Y+.031);}
        finally {body.Free();}
    }
}

static partial class ExhaustFit
{
    public readonly record struct Ring(Vector3 Center,float Radius);
    static Vector3 GearScale(Model? m)=>m==null?Vector3.One:V(m.Width*.0127/.94,m.Radius/.35,m.Wheelbase*.0254/2.80);
    static Vector3 GearCenter(Model? m)=>m==null?Vector3.Zero:Z*(float)((m.FrontZ+m.RearZ)*.5);

    // A run consists of tangent-matched bends. Each end seats inside a flange,
    // a clamp, or a branch of the same exhaust. The QA sweep uses these rings.
    static void Bend(List<Ring> run,Vector3 b,Vector3 c,Vector3 end,float radius,int steps=10)
    {
        var a=run[^1];
        for(int i=1;i<=steps;i++) {
            float f=(float)i/steps;
            run.Add(new(a.Center.BezierInterpolate(b,c,end,f),Mathf.Lerp(a.Radius,radius,f)));
        }
    }

    public static List<List<Ring>> Runs(Model? model,EngineMount motor,float drop,bool inline,bool tubes,bool dual)
    {
        List<List<Ring>> runs=[];
        var scale=GearScale(model);
        var center=GearCenter(model);
        var origin=V(0,drop,motor.Z);
        float size=(float)motor.Scale;
        float radius=.030f*scale.X;
        var first=center+scale*V(.42,.271,-.61+FirstShift(model));
        var second=center+scale*V(.42,.248,-.32);
        Vector3 Bank(Vector3 p,int s)=>new(p.X*s,p.Y,p.Z);
        // The face is 13 mm aft of the collector datum in mill.py. The
        // inline engines use a single right-hand outlet with both manifolds.
        var flange=origin+size*(tubes&&!inline?V(.437,.271,.631):V(.408,.288,.428));
        List<Ring> Branch(int s) {
            var p=Bank(flange,s);
            List<Ring> run=[new(p,.033f*size)];
            runs.Add(run);
            return run;
        }
        void Hangers(List<Ring> run,int s) {
            var a=Bank(first,s);
            var b=Bank(second,s);
            var start=run[^1].Center;
            float lead=(a.Z-start.Z)*.39f;
            Bend(run,start+Z*lead,a-Z*lead,a,radius);
            float tail=(b.Z-a.Z)*.32f;
            Bend(run,a+Z*tail,b-Z*tail,b,radius,5);
        }
        if(!inline)Hangers(Branch(-1),-1);
        var right=Branch(1);
        if(dual)Hangers(right,1);
        if(inline) {
            // Split an optional second pipe on the manifold side. The main
            // run crosses under the bellhousing before the left clamp.
            if(dual) {
                right=[right[2]];
                runs.Add(right);
            }
            float low=Math.Min(.179f,.227f*size+drop-.034f);
            var p=right[0].Center;
            var q=V(.169,low,first.Z-.123);
            var r=V(-.205,low,first.Z-.117);
            float width=.022f*scale.X;
            Bend(right,p+Z*.054f,q+X*.076f,q,width);
            Bend(right,q-X*.095f,r+X*.095f,r,width,5);
            var left=Bank(first,-1);
            Bend(right,r-X*.102f,left-Z*.092f,left,radius);
            var rear=Bank(second,-1);
            Bend(right,left+Z*.051f,rear-Z*.052f,rear,radius,5);
        } else if(!dual) {
            // Join a single system with a swept Y past the second clamp.
            // The crossing sits under the transmission, ahead of the muffler.
            var p=right[0].Center;
            var a=V(first.X,Math.Min(first.Y,p.Y+.018f),first.Z);
            float low=Math.Min(.185f,.266f*size+drop-.037f);
            float width=.024f*scale.X;
            var b=V(.192,low,center.Z-.335f*scale.Z);
            var c=V(-.177,low,center.Z-.257f*scale.Z);
            var end=center+scale*V(-.408,.24,-.145);
            float lead=(a.Z-p.Z)*.46f;
            Bend(right,p+Z*lead,a-Z*lead,a,width);
            Bend(right,a+Z*.105f,b+X*.129f-Z*.024f,b,width);
            Bend(right,b-X*.112f+Z*.020f,c+X*.11f-Z*.024f,c,width,6);
            Bend(right,c-X*.115f+Z*.021f,end+X*.068f-Z*.078f,end,width);
        }
        return runs;
    }

    public static MeshInstance3D Connect(Node3D pipe,Model? model,EngineMount motor,float drop,bool inline,bool tubes,bool dual)
    {
        var scale=GearScale(model);
        var center=GearCenter(model);
        var mesh=pipe.Named<MeshInstance3D>("Downpipes");
        if(mesh==null)mesh=pipe.Add(new MeshInstance3D{Name="Downpipes"});
        using var surface=new SurfaceTool();
        surface.Begin(Mesh.PrimitiveType.Triangles);
        const int sides=14;
        int index=0;
        foreach(var run in Runs(model,motor,drop,inline,tubes,dual)) {
            var across=X;
            for(int i=0;i<run.Count;i++) {
                var ring=run[i];
                var tangent=(run[Math.Min(i+1,run.Count-1)].Center-run[Math.Max(0,i-1)].Center).Normalized();
                across=across.Slide(tangent).Normalized();
                var up=tangent.Cross(across);
                for(int j=0;j<sides;j++) {
                    float angle=Mathf.Tau*j/sides;
                    var normal=across*Mathf.Cos(angle)+up*Mathf.Sin(angle);
                    surface.SetNormal((normal*scale).Normalized());
                    surface.AddVertex((ring.Center+normal*ring.Radius-center)/scale);
                    if(i==0)continue;
                    int a=index+j,b=index+(j+1)%sides;
                    surface.AddIndex(a-sides); surface.AddIndex(a); surface.AddIndex(b);
                    surface.AddIndex(a-sides); surface.AddIndex(b); surface.AddIndex(b-sides);
                }
                index+=sides;
            }
        }
        var body=pipe.GetChildren().OfType<MeshInstance3D>().First(m=>m!=mesh);
        var nickel=Enumerable.Range(0,body.Mesh.GetSurfaceCount()).Select(body.Mesh.SurfaceGetMaterial)
            .First(mat=>mat.ResourceName=="Nickel");
        surface.SetMaterial(nickel);
        mesh.Mesh=surface.Commit();
        return mesh;
    }
}
