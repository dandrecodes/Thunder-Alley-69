using Godot;
using static Bellflower.Shop;

namespace Bellflower;

// Bend the sign in its own plane. All measurements are in metres from
// the center of the metal cabinet, with the glass facing local +Z.
internal sealed class AlamedaNeon
{
    // Each run belongs to one vertex color and one light-map channel.
    enum Circuit { Letters, Wings, LooseE }
    readonly ShaderMaterial[] _surfaces;
    static readonly StringName ContactPower="contact_power";
    public Vector3 Transformer {get;}
    public float Contact {get;private set;}=1;
    float _untilDip=7.1f+Random.Shared.NextSingle()*1.6f;
    float _duration=.405f;
    bool _sputter=true;

    public void Tick(float dt)
    {
        _untilDip-=dt;
        if(_untilDip>0)return;

        // A loose contact briefly breaks, sometimes catching once on the
        // way back. Drive the tube, enamel glow and puddles together.
        float t=-_untilDip/_duration;
        float drop=Mathf.SmoothStep(0,.09f,t)*(1-Mathf.SmoothStep(.68f,1,t));
        if(_sputter)
            drop*=1-.38f*Mathf.SmoothStep(.35f,.48f,t)*(1-Mathf.SmoothStep(.48f,.63f,t));
        if(t>=1) {
            _untilDip=13+Random.Shared.NextSingle()*18;
            _duration=.265f+Random.Shared.NextSingle()*.19f;
            _sputter=Random.Shared.Next(3)==0;
        }
        float power=1-.997f*drop;
        if(power==Contact)return;
        Contact=power;
        foreach(var surface in _surfaces)surface.SetShaderParameter(ContactPower,power);
    }

    public float BuzzAt(Vector3 listener)
    {
        // The transformer sits about three metres above eye level. The
        // other tubes keep drawing current while that one drops out.
        float near=1-Mathf.SmoothStep(2.9f,11.7f,listener.DistanceTo(Transformer));
        return near*near*(.76f+.24f*Contact);
    }

    const int Scale=128,Width=8*Scale,Height=2*Scale;
    const float Falloff=.36f;
    static (Mesh Glass,Mesh Hardware,Texture2D Light)? _pattern;

    public AlamedaNeon(Node3D sign,ShaderMaterial board,ShaderMaterial neon,ShaderMaterial ground)
    {
        _surfaces=[board,neon,ground];
        Transformer=sign.ToGlobal(V(.64,.32,-.1));
        var pattern=_pattern??=Bend();
        board.SetShaderParameter("tube_light",pattern.Light);
        ground.SetShaderParameter("tube_light",pattern.Light);
        ground.SetShaderParameter("sign_center",sign.GlobalPosition+Z*.104f);
        Render(sign,pattern.Hardware,Scenery.Finish(),default,false).Name="Neon sockets";
        Render(sign,pattern.Glass,neon,default,false).Name="Alameda neon";
    }

    static (Mesh,Mesh,Texture2D) Bend()
    {
        var hardware=new Scenery();
        var glass=new Scenery();
        var light=new byte[Width*Height*3];
        var ceramic=ColorOf("c7b48a");
        var rubber=ColorOf("362923");
        var steel=ColorOf("735144");

        void Run(Vector2[] outline,Circuit circuit=Circuit.Letters,bool closed=false,float bend=.058f)
        {
            var path=RoundBends(outline,closed,bend);
            bool wings=circuit==Circuit.Wings;
            var color=circuit switch {Circuit.Wings=>Colors.Green,Circuit.LooseE=>Colors.Blue,_=>Colors.Red};
            float radius=wings?.018f:.022f;
            float z=wings?.091f:.104f;
            Vector3 Center(Vector2 p)=>new(p.X,p.Y,z);
            float elbow=radius*1.32f;
            void Socket(Vector2 p,bool end) {
                var a=Center(p);
                var b=new Vector3(p.X,p.Y,.023f);
                hardware.Rod(b,b+Z*.011f,end?.036:.023,steel,10);
                var collar=a-Z*elbow;
                hardware.Rod(b+Z*.01f,end?collar-Z*.012f:a-Z*radius,end?.024:.011,ceramic,8);
                if(end)hardware.Rod(collar-Z*.013f,collar+Z*.002f,.028,rubber,10);
            }

            // Turn the tube through 90 degrees into each porcelain socket.
            // Start at the collar and finish tangent to the straight section.
            Vector3 Return(Vector2 p,Vector2 next) {
                Socket(p,true);
                var dir=(next-p).Normalized();
                var along=new Vector3(dir.X,dir.Y,0);
                var axis=Left(dir,dir);
                var center=Center(p)+elbow*(along-Z);
                var side=-along;
                for(int k=1;k<=4;k++) {
                    float a=Mathf.Pi*k/8;
                    var normal=Z*Mathf.Sin(a)-along*Mathf.Cos(a);
                    Join(glass,color,radius,center+elbow*side,axis,side,center+elbow*normal,axis,normal);
                    side=normal;
                }
                return center+Z*elbow;
            }

            int count=path.Count;
            float free=0;
            for(int i=0;i<(closed?count:count-1);i++) {
                var a=path[i];
                var b=path[(i+1)%count];
                float length=a.DistanceTo(b);
                if(free+length>.56f) {
                    Socket(a.Lerp(b,.5f),false);
                    free=length*.5f;
                } else free+=length;
                Spill(light,a,b,(int)circuit);
                Vector2 before=!closed&&i==0?a:path[(i+count-1)%count];
                Vector2 after=!closed&&i==count-2?b:path[(i+2)%count];
                var u=Left(a-before,b-a);
                var v=Left(b-a,after-b);
                var c=!closed&&i==0?Return(a,b):Center(a);
                var d=!closed&&i==count-2?Return(b,a):Center(b);
                Join(glass,color,radius,c,u,Z,d,v,Z);
            }
        }

        Vector2 P(float x,float y)=>new(x+.18f*(y-.35f),y);
        void A(float x) {
            Run([P(x,0),P(x+.199f,.71f),P(x+.261f,.71f),P(x+.46f,0)],bend:.054f);
            Run([P(x+.087f,.217f),P(x+.373f,.217f)]);
        }
        A(-2.12f);
        Run([P(-1.45f,.71f),P(-1.45f,0),P(-1.104f,0)]);
        A(-.928f);
        Run([P(-.272f,0),P(-.272f,.775f),P(0,.292f),P(.272f,.775f),P(.272f,0)],bend:.028f);
        Run([P(.836f,.71f),P(.48f,.71f),P(.48f,0),P(.836f,0)],Circuit.LooseE);
        Run([P(.51f,.362f),P(.783f,.362f)],Circuit.LooseE);
        Run([P(1.025f,0),P(1.025f,.71f),P(1.24f,.71f),P(1.395f,.647f),
            P(1.466f,.517f),P(1.466f,.19f),P(1.395f,.06f),P(1.24f,0)],closed:true,bend:.119f);
        A(1.66f);

        // Mirrored starbursts and three swept speed lines at each end.
        foreach(int s in new[]{-1,1}) {
            Vector2 Wing(float x,float y)=>new(s*x,.352f+y);
            Run([Wing(2.625f,.442f),Wing(2.687f,.077f),Wing(2.99f,0),Wing(2.687f,-.077f),
                Wing(2.625f,-.442f),Wing(2.563f,-.077f),Wing(2.26f,0),Wing(2.563f,.077f)],
                Circuit.Wings,closed:true,bend:.022f);
            for(int k=-1;k<=1;k++)
                Run([Wing(3.006f-Math.Abs(k)*.131f,k*.149f),Wing(3.651f+k*.119f,k*.149f)],Circuit.Wings);
        }
        using var image=Image.CreateFromData(Width,Height,false,Image.Format.Rgb8,light);
        image.GenerateMipmaps();
        return (glass.Make(),hardware.Make(),ImageTexture.CreateFromImage(image));
    }

    // Connect two circular cross sections with smooth normals.
    static void Join(Scenery glass,Color color,float radius,
        Vector3 c,Vector3 u,Vector3 v,Vector3 d,Vector3 s,Vector3 t)
    {
        const int sides=12;
        var l=u;var r=s;
        for(int j=1;j<=sides;j++) {
            var (sin,cos)=MathF.SinCos(Mathf.Tau*j/sides);
            var left=u*cos+v*sin;
            var right=s*cos+t*sin;
            glass.Terrain(c+l*radius,c+left*radius,d+right*radius,d+r*radius,
                l,left,right,r,color);
            l=left;r=right;
        }
    }

    static Vector3 Left(Vector2 before,Vector2 after)
    {
        var t=(before.Normalized()+after.Normalized()).Normalized();
        return new(-t.Y,t.X,0);
    }

    static List<Vector2> RoundBends(Vector2[] points,bool closed,float radius)
    {
        var path=new List<Vector2>();
        int n=points.Length;
        for(int i=0;i<n;i++) {
            var p=points[i];
            if(!closed&&(i==0||i==n-1)) {path.Add(p);continue;}
            var incoming=p-points[(i+n-1)%n];
            var outgoing=points[(i+1)%n]-p;
            float turn=incoming.AngleTo(outgoing);
            float slope=Mathf.Tan(turn*.5f);
            float available=.48f*Math.Min(incoming.Length(),outgoing.Length());
            float cut=Math.Min(available,radius*Math.Abs(slope));
            var dir=incoming.Normalized();
            var start=p-dir*cut;
            var pivot=start+new Vector2(-dir.Y,dir.X)*(cut/slope);
            for(int j=0;j<=6;j++)
                path.Add(pivot+(start-pivot).Rotated(turn*j/6));
        }
        return path;
    }

    // Bake both colors of reflected light in the same coordinates as the
    // actual tube runs. No per-letter lights or per-frame texture updates.
    static void Spill(byte[] light,Vector2 a,Vector2 b,int channel)
    {
        Vector2 offset=new(Width/2f-.5f,Height/2f-.5f);
        a=a*Scale+offset;
        b=b*Scale+offset;
        var dir=b-a;
        var slope=dir/dir.LengthSquared();
        const float reach=Falloff*Scale;
        int x0=Math.Max(0,(int)(Math.Min(a.X,b.X)-reach));
        int x1=Math.Min(Width-1,(int)(Math.Max(a.X,b.X)+reach));
        int y0=Math.Max(0,(int)(Math.Min(a.Y,b.Y)-reach));
        int y1=Math.Min(Height-1,(int)(Math.Max(a.Y,b.Y)+reach));
        for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++) {
            var delta=new Vector2(x,y)-a;
            float t=Math.Clamp(delta.Dot(slope),0,1);
            float fade=1-(delta-t*dir).Length()/reach;
            int at=3*(x+y*Width)+channel;
            if(fade*255>light[at])light[at]=(byte)(fade*255);
        }
    }
}
