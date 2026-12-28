using Godot;
using static Bellflower.Shop;
using static System.Math;
namespace Bellflower;

// One metre cross-sections share the centerline used by the tire and steering model.
// Static structures are batched by section. Only nearby sections need real lamps.
public sealed partial class Roadway
{
    public readonly Course Road;
    public readonly Node3D Root;
    public readonly Light Light;
    public readonly Godot.Environment Sky;
    public readonly int Quality;
    readonly bool _night,_urban,_coast;
    readonly double _w;
    readonly Random _rng;
    readonly List<(float Center,Node3D Root)> _cells=[];
    readonly List<(float Where,Light3D Lamp)> _lights=[];
    readonly Material _color=Scenery.Finish(),_leaves=Scenery.Finish(false,true),_lit=Scenery.Finish(true,true);
    readonly StandardMaterial3D _roadEdge,_earth,_rock;
    internal readonly Conditions Air;
    readonly ShaderMaterial _surface;
    readonly Material _fronds=Scenery.Foliage();
    readonly Material _brush=Scenery.Foliage(true);
    readonly ArrayMesh[] _palms,_farPalms;
    readonly List<Transform3D>[] _groves=[[],[],[],[]];
    readonly Color _concrete=ColorOf("a59c91"),_yellow=ColorOf("e39c28"),_iron=ColorOf("666667"),
        _wine=ColorOf("883831"), _shadow=ColorOf("222227"), _porcelain=ColorOf("f6eccb");
    readonly Color[] _walls=[ColorOf("d6b78e"),ColorOf("b4b4a4"),ColorOf("a2b5ae"),ColorOf("8d6a5e"),ColorOf("e2cc9e")];
    public Vector3 At(double d,double side=0,double up=0)
    {
        var p=SurfaceAt(d,side);return V(p.X,p.Y+up,p.Z);
    }
    public Vector3 Across(double d)=>X.Rotated(Up,Angle(d));
    public Vector3 Ahead(double d)=>Vector3.Forward.Rotated(Up,Angle(d));
    public float Angle(double d)=>(float)-Road.At(d).Heading;
    double Roll(double min,double max)=>_rng.NextDouble()*(max-min)+min;
    Color Wall()=>_walls[_rng.Next(_walls.Length)];
    public Roadway(Node parent,Entry entry,int quality):this(parent,entry,quality,null) {}
    internal Roadway(Node parent,Entry entry,int quality,FlybyShot? shot)
    {
        Road=entry.Course;Light=entry.Light;Quality=quality;
        _night=Light==Light.Night;_w=Road.Width;
        _urban=Road.Route is Route.Boulevard or Route.Foundry;
        _coast=Road.Route==Route.Bluff;
        _rng=new(175+(int)Road.Route*251);
        Root=Group(parent,Road.Route.ToString());
        Sky=Atmosphere.Sky(Root,Light,false,quality,shot==null);
        Lighting(entry.StartPeriod);
        _earth=Map(Road.Drag?"dry_ground_01":"rock_ground_02",6.367,"aa936f");
        _rock=Map("dry_ground_01",4.421,"d6bb8a");
        _roadEdge=Map(_urban?"concrete_pavement":Road.Drag?"asphalt_02":"dry_ground_01",4.376,_urban?"bdb7a8":Road.Drag?"857b73":"a69881");
        _palms=Enumerable.Range(0,4).Select(i=>Neighborhood.Palm(303+77*i,new[]{10.4f,13.6f,15.04f,8.937f}[i],i==3||quality==0?0:1,shot!=null&&quality>0)).ToArray();
        _farPalms=quality==0?_palms:Enumerable.Range(0,4).Select(i=>Neighborhood.Palm(303+77*i,new[]{10.4f,13.6f,15.04f,8.937f}[i],0)).ToArray();
        _surface=new ShaderMaterial {Shader=Load<Shader>("Materials/Pavement.gdshader")};
        _surface.SetShaderParameter("distress",Load<Texture2D>("Materials/RoadWear.png"));
        _surface.SetShaderParameter("asphalt",Load<Texture2D>("Materials/asphalt_02_Diffuse.jpg"));
        _surface.SetShaderParameter("repairs",Load<Texture2D>("Materials/worn_asphalt_Diffuse.jpg"));
        _surface.SetShaderParameter("normal_tex",Load<Texture2D>("Materials/asphalt_02_nor_gl.jpg"));
        _surface.SetShaderParameter("gloss",Load<Texture2D>("Materials/asphalt_02_Rough.jpg"));
        _surface.SetShaderParameter("width_m",(float)_w);_surface.SetShaderParameter("finish_m",(float)Road.Length);
        _surface.SetShaderParameter("road",(int)Road.Route);_surface.SetShaderParameter("rubber",.825f);
        _surface.SetShaderParameter("polished",Road.Drag?.364f:_urban?.421f:.508f);
        if(_urban||Road.Drag)StockTraffic();
        _surface.SetShaderParameter("lane_m",(float)Road.Lane);
        if(shot is {} view) {
            if(view.Pan)_pass=view;
            Roadside(view);
        } else {
            for(int a=-96;a<Road.Length+(_coast?478:249);a+=96) Section(a,a+96);
            switch(Road.Route) {
                case Route.Harbor:
                    Strip();
                    if(entry.Kind==RaceKind.Burnout)BurnoutApron();
                    break;
                case Route.Boulevard: Downtown();break;
                case Route.Foundry: Harbor();break;
                case Route.Canyon: Hills();break;
                case Route.Bluff: Shore();break;
            }
            Finish();
        }
        Air=new(Root,Sky,quality,_night && (_coast || Road.Route==Route.Foundry));
        if(Air.Wet) {
            _surface.SetShaderParameter("wetness",1f);
            Air.Dampen(_roadEdge);
        }
        if(shot==null)Cull(0,true);
    }
    void Lighting(DayPeriod period)
    {
        if(_night) {
            Meetup.Evening(Sky);
            Sky.FogDensity=Road.Drag?.00186f:.00211f;
            Sky.FogLightColor=ColorOf("334467");
            Sky.AmbientLightColor=ColorOf("7184ab");Sky.SkyRotation=V(0,.86,0);
            Sky.GlowIntensity=.31f;
            Atmosphere.Sun(Root,V(.74,-.66,-.798),"d1dcff",_coast?.467f:.365f,97);
            // Broad moonlight and the diffuse return off the pavement on the two moving bodies.
            _bounce=Root.Add(new DirectionalLight3D {
                LightColor=ColorOf("e8edff"),LightEnergy=_coast?.402f:_urban?.291f:.26f,
                LightSpecular=.42f,LightCullMask=2u|4u,ShadowEnabled=false
            });
        } else {
            bool golden=Light==Light.Sunset;
            Sky.BackgroundEnergyMultiplier=golden?.696f:.82f;
            Sky.FogEnabled=true;Sky.FogDensity=golden?.00297f:.001662f;Sky.FogSkyAffect=.278f;
            Sky.FogLightColor=ColorOf(golden?"c7a588":"c1cde2");Sky.FogLightEnergy=.851f;
            Sky.AmbientLightEnergy=golden?.62f:.718f;
            Sky.TonemapExposure=golden?.992f:.921f;
            Sky.SkyRotation=V(0,golden?1.375:.43,0);
            bool afternoon=period==DayPeriod.Afternoon;
            var sun=Atmosphere.Sun(Root,golden?V(.828,-.341,.633):afternoon?V(-.65,-1,.451):V(.745,-.72,.539),
                golden?"ffcc92":afternoon?"ffe2ba":"fff0dd",golden?2.53f:2.39f,154);
            sun.LightAngularDistance=golden?1.01f:.691f;
        }
        if(Quality==0)Sky.SsrEnabled=false;
    }
    DirectionalLight3D? _bounce;
    double _lastCull=-1000;
    public void Cull(double d,bool force=false)
    {
        if(!force&&Abs(d-_lastCull)<7)return;
        _lastCull=d;
        float range=Quality==0?328:Quality==1?485:619;
        foreach(var a in _cells)a.Root.Visible=a.Center>d-116&&(Road.Drag||a.Center<d+range);
        foreach(var l in _lights)l.Lamp.Visible=l.Where>d-37&&l.Where<d+(Quality==0?116:238);
    }
    public void Update(Race race)
    {
        Cull(race.Player.Position);
        if(_bounce!=null)_bounce.Basis=Basis.LookingAt(V(.47,-.426,-1).Rotated(Up,Angle(race.Player.Position)).Normalized(),Up);
        if(Road.Drag)TreeState(race);
        if(race.Preparing && race.Other!=null)
            _surface.SetShaderParameter("rubber_end",new Vector2((float)race.Player.RubberEnd,(float)race.Other.RubberEnd));
    }
    void Pavement(Node3D cell,int from,int to)
    {
        int n=(to-from+1)*2;
        Vector3[] vertices=new Vector3[n],normals=new Vector3[n];
        float[] tangent=new float[n*4];
        Vector2[] uv=new Vector2[n];
        int[] indices=new int[(to-from)*6];
        for(int d=from;d<=to;d++) {
            int index=(d-from)*2;var p=SurfaceAt(d);double a=p.Heading;
            Vector3 normal=V(-Sin(a)*p.Slope,1,Cos(a)*p.Slope).Normalized();
            for(int i=0;i<2;i++) {
                int k=index+i;double x=i==0?-_w:_w;
                vertices[k]=At(d,x);normals[k]=normal;uv[k]=new((float)x,d);
                tangent[k*4]=(float)Cos(a);tangent[k*4+2]=(float)Sin(a);tangent[k*4+3]=1;
            }
            if(d==to)continue;
            int j=(d-from)*6;
            indices[j]=index;indices[j+1]=index+3;indices[j+2]=index+1;
            indices[j+3]=index;indices[j+4]=index+2;indices[j+5]=index+3;
        }
        var mesh=new ArrayMesh();
        using Godot.Collections.Array arrays=new();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex]=vertices;arrays[(int)Mesh.ArrayType.Normal]=normals;
        arrays[(int)Mesh.ArrayType.Tangent]=tangent;arrays[(int)Mesh.ArrayType.TexUV]=uv;
        arrays[(int)Mesh.ArrayType.Index]=indices;
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays);
        Render(cell,mesh,_surface,default,false);
    }
    void Section(int a,int b,bool roadside=false)
    {
        var cell=Group(Root,"S"+(a+96));_cells.Add(((a+b)*.5f,cell));
        Pavement(cell,a,b);
        Scenery trim=new(),bulbs=new(),sidewalk=new(),terrain=new(),rock=new(),flora=new();
        for(int side=-1;side<=1;side+=2) {
            for(int d=a;d<b;d+=2) {
                var p=At(d,side*_w,-.008);var q=At(d+2,side*_w,-.008);
                double shoulder=_urban?6.33:Road.Drag?4.63:1.631;
                double elevation=_urban?.121:Road.Drag?-.04:-.08;
                var outer=At(d,side*(_w+shoulder),elevation);
                var next=At(d+2,side*(_w+shoulder),elevation);
                Vector3 left=p,right=q;
                if(_urban) {
                    left+=Up*.128f;right+=Up*.128f;
                    if(side==1)trim.Face(p,q,right,left,_concrete);
                    else trim.Face(q,p,left,right,_concrete);
                    trim.Rod(left,right,.052,_concrete,5);
                }
                if(side>0)sidewalk.Face(left,outer,next,right,Colors.White,Up);
                else sidewalk.Face(outer,left,right,next,Colors.White,Up);
                if(_urban||Road.Drag) {
                    var far=At(d,side*76,-.66);var farNext=At(d+2,side*76,-.66);
                    if(side>0)terrain.Face(outer,far,farNext,next,Colors.White,Up);
                    else terrain.Face(far,outer,next,farNext,Colors.White,Up);
                }
                if(!Road.Drag&&d%8==0) {
                    var peg=At(d,side*.237,.014);
                    bulbs.Solid(peg,V(.085,.029,.131),_yellow,Angle(d));
                }
            }
            if(_urban && roadside)continue;
            if(_urban)UrbanBlock(cell,trim,bulbs,side,a,b);
            else if(Road.Drag)DragBlock(cell,trim,bulbs,side,a,b);
            else Ridge(cell,trim,bulbs,terrain,rock,flora,side,a,b);
        }
        Plant(cell);
        trim.Build(cell,_color);bulbs.Build(cell,_lit,false);var scrub=flora.Build(cell,_brush,Quality>0);
        if(scrub!=null)scrub.VisibilityRangeEnd=Quality==2?290:215;
        sidewalk.Build(cell,_roadEdge,false);
        var horizon=_coast?Root:cell;
        terrain.Build(horizon,_earth);
        rock.Build(horizon,_rock);
    }
    void Plant(Node3D cell)
    {
        for(int i=0;i<_groves.Length;i++) {
            var trees=_groves[i];
            if(trees.Count==0)continue;
            float limit=Quality==2?165:112;
            if(Quality>0)StaticGeometry.Instances(cell,_palms[i],_fronds,trees,true).VisibilityRangeEnd=limit;
            StaticGeometry.Instances(cell,_farPalms[i],_fronds,trees,false).VisibilityRangeBegin=Quality==0?0:limit;
            trees.Clear();
        }

    }
    void Flood(Node3D cell,double d,Vector3 spot,Vector3 aim,string color,double energy,double reach,double angle,bool key=true)
    {
        if(!_night)return;
        var l=Spot(cell,spot,aim,color,energy,reach,angle);
        l.LightVolumetricFogEnergy=1.38f;
        if(key && Quality==2 && spot.Y-aim.Y>4) {
            l.ShadowEnabled=true;
            // Keep a filtered edge without a blocker search per floodlight.
            l.LightSize=0;
            l.ShadowBlur=1.43f;
            l.DistanceFadeShadow=19;
            l.ShadowCasterMask=2|4;
        }
        l.DistanceFadeEnabled=true;l.DistanceFadeBegin=121;l.DistanceFadeLength=26;
        _lights.Add(((float)d,l));
    }
    void Local(Node3D cell,double d,Vector3 p,string color,double energy,double reach)
    {
        if(!_night)return;
        var l=Bulb(cell,p,color,energy,reach);
        l.DistanceFadeEnabled=true;l.DistanceFadeBegin=93;l.DistanceFadeLength=41;
        _lights.Add(((float)d,l));
    }
    void Palm(Node3D parent,double d,double side,double lift=.14)
    {
        int i=_rng.Next(_palms.Length);
        var basis=new Basis(Up,(float)Roll(0,Tau)).Scaled(Vector3.One*(float)Roll(.74,1.24));
        _groves[i].Add(new Transform3D(basis,At(d,side,lift)));
    }
    void Lamp(Node3D cell,Scenery trim,Scenery lit,int side,double d,string tint="ffebc8",bool small=false)
    {
        double x=side*(_w+(small?1.48:.972));
        double h=small?6.209:8.248;
        Vector3 P(double dx,double y)=>At(d,x-side*dx,y);
        trim.Rod(P(0,-.24),P(0,h-.43),.107,_iron,8,.48);
        trim.Rod(P(0,0),P(0,.767),.16,_iron,8,.84);
        trim.Rod(P(0,h-.53),P(.682,h-.153),.055,_iron,6);
        trim.Rod(P(.682,h-.153),P(2.672,h),.047,_iron,6);
        trim.Rod(P(0,h-1.21),P(1.61,h-.097),.03,_iron,6);
        trim.Solid(P(2.755,h),V(.971,.192,.396),_iron,Angle(d));
        lit.Solid(P(2.774,h-.129),V(.762,.107,.306),ColorOf(tint),Angle(d));
        if(_night) {
            var dot=Ball(cell,Glow(tint,6.22f),P(2.774,h-.142),V(.38,.113,.155),8,false);
            dot.Rotation=V(0,Angle(d),0);
            Flood(cell,d,P(2.695,h-.29),P(5.181,.08),tint,small?8.17:12.31,small?20.49:23.73,65);
        }
    }
}
