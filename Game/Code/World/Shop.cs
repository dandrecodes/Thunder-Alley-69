using Godot;

namespace Bellflower;

public static class Shop
{
    public static readonly Vector3 Up=Vector3.Up, Z=Vector3.Back, X=Vector3.Right;
    public static float Rad(double angle) => (float)(angle*Math.PI/180);
    public static Color ColorOf(string html)=>Color.FromHtml(html);
    public static Vector3 V(double x,double y,double z)=>new((float)x,(float)y,(float)z);
    public static T Add<T>(this Node parent,T child) where T:Node { parent.AddChild(child);return child; }
    public static Node3D Group(Node parent,string name,Vector3 pos=default)=>parent.Add(new Node3D{Name=name,Position=pos});
    public static IEnumerable<Node> Walk(Node n)
    {
        yield return n;
        foreach (var c in n.GetChildren()) foreach(var child in Walk(c)) yield return child;
    }
    public static T? Named<T>(this Node parent,string id) where T:Node => parent.FindChild(id,true,false) as T;
    // Keep shared mesh templates and shaders. Scene materials own their textures,
    // so the loader can reclaim them once the last scene releases them.
    static readonly HashSet<string> Pending=[],UnavailableTextures=[];
    public static void Stream(params string[] names)
    {
        foreach(var name in names) {
            string path="res://Assets/"+name;
            if(!UnavailableTextures.Contains(path) && !Pending.Contains(path) && !ResourceLoader.HasCached(path) &&
                ResourceLoader.LoadThreadedRequest(path)==Error.Ok)Pending.Add(path);
        }
    }
    public static void DrainStream()
    {
        foreach(string path in Pending)ResourceLoader.LoadThreadedGet(path);
        Pending.Clear();
    }
    static readonly Dictionary<string,Resource> Assets=new(StringComparer.Ordinal);
    // A missing illustration or panorama must not block input or saving.
    // As with Load, consume any request the previous scene started.
    public static Texture2D? OptionalTexture(string path)
    {
        string uri="res://Assets/"+path;
        if(UnavailableTextures.Contains(uri))return null;
        var texture=Pending.Remove(uri)?ResourceLoader.LoadThreadedGet(uri) as Texture2D:
            ResourceLoader.Exists(uri)?ResourceLoader.Load(uri) as Texture2D:null;
        if(texture==null)UnavailableTextures.Add(uri);
        return texture;
    }
    public static T Load<T>(string path) where T:Resource
    {
        if (!Assets.TryGetValue(path,out var asset)) {
            string uri="res://Assets/"+path;
            asset=(Pending.Remove(uri)?ResourceLoader.LoadThreadedGet(uri) as T:GD.Load<T>(uri)) ?? throw new InvalidOperationException($"Missing asset {path}.");
            if(asset is not Texture2D || path is "Materials/Satin.png" or "Materials/Hide.png" or "Materials/Cast.png" or "Materials/Wear.png" or "Materials/PanelEdges.png")Assets.Add(path,asset);
        }
        return (T)asset;
    }
    // Reuse the small tiled maps across all the parts in every assembly.
    public static Texture2D SurfaceMap(string type)
    {
        var path=$"Materials/{type}.png";
        var map=Load<Texture2D>(path);
        Assets.TryAdd(path,map);
        return map;
    }
    static readonly HashSet<string> Prepared=[];
    public static void ReleaseAssets() { Wardrobe.Clear();DrainStream();UnavailableTextures.Clear();Prepared.Clear();Assets.Clear(); }
    public static Font Typeface(string name)=>Load<Font>("Fonts/"+name+".ttf");
    public static Node3D Scene(Node parent,string path)=>parent.Add(Instance(path));
    public static Node3D Instance(string path)
    {
        var scene=Load<PackedScene>(path).Instantiate<Node3D>();
        // The imported meshes share their base materials. Set up untextured
        // surfaces once, before fitting the individual paint and wear layers.
        if(Prepared.Add(path)) {
            bool vehicle=path.StartsWith("Cars/",StringComparison.Ordinal);
            foreach(var node in Walk(scene).OfType<MeshInstance3D>()) {
                if(node.Mesh is not Mesh mesh)continue;
                for(int i=0;i<mesh.GetSurfaceCount();i++)
                    if(mesh.SurfaceGetMaterial(i) is StandardMaterial3D mat)
                        SurfaceDetail(mat,vehicle:vehicle);
            }
        }
        return scene;
    }

    // Packed linear data from SurfaceMaps.py and PartMaps.py. Keep authored UVs on mapped
    // assets. Object-space projections follow moving doors, props and trim.
    public static StandardMaterial3D SurfaceDetail(StandardMaterial3D mat,bool keepUV=false,bool vehicle=false)
    {
        if(mat.ShadingMode==BaseMaterial3D.ShadingModeEnum.Unshaded ||
           mat.Transparency!=BaseMaterial3D.TransparencyEnum.Disabled ||
           mat.EmissionEnabled || mat.NormalTexture!=null || mat.RoughnessTexture!=null ||
           mat.MetallicTexture!=null || mat.AOTexture!=null ||
           (mat.AlbedoTexture!=null && !keepUV) || mat.ResourceName is "Shadow" or "Glass")return mat;
        bool soft=keepUV || mat.ResourceName is "Cabin" or "Weave" or "Leather" or "Seat";
        bool smooth=mat.Metallic>.4f || mat.Roughness<.48f;
        string type=soft?"Hide":smooth?"Satin":"Cast";
        bool woven=vehicle && mat.ResourceName is "Weave" or "Wicker" or "Belt";
        bool rubber=vehicle && mat.ResourceName is "Seal" or "Tyre" or "Tread" or "Wire";
        if(!keepUV && (woven||rubber))type=woven?"WovenCord":"Vulcanized";
        var map=SurfaceMap(type);
        mat.NormalEnabled=true;
        mat.NormalTexture=map;
        mat.NormalScale=keepUV?.053f:woven?.55f:rubber?.34f:soft?.28f:smooth?.118f:.235f;
        if(!keepUV && (woven||rubber))mat.Roughness=Mathf.Min(1,mat.Roughness/.70f);
        mat.RoughnessTexture=map;
        mat.RoughnessTextureChannel=BaseMaterial3D.TextureChannel.Blue;
        mat.TextureFilter=BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic;
        if(!keepUV) {
            mat.Uv1Triplanar=true;
            mat.Uv1TriplanarSharpness=4;
            mat.Uv1Scale=Vector3.One*(woven?5.6f:rubber?3.4f:soft?3.4f:smooth?1.95f:.83f);
        }
        return mat;
    }

    public static StandardMaterial3D WindowGlass(Color tint,float roughness)
    {
        var map=Load<Texture2D>("Materials/Satin.png");
        return new() {
            AlbedoColor=tint,Transparency=BaseMaterial3D.TransparencyEnum.Alpha,
            CullMode=BaseMaterial3D.CullModeEnum.Disabled,Roughness=roughness,
            NormalEnabled=true,NormalTexture=map,NormalScale=.023f,
            RoughnessTexture=map,RoughnessTextureChannel=BaseMaterial3D.TextureChannel.Blue
        };
    }

    public static ShaderMaterial Pegboard()
    {
        var board=new ShaderMaterial{Shader=Load<Shader>("Materials/Pegboard.gdshader")};
        board.SetShaderParameter("wood",Load<Texture2D>("Materials/plywood_Diffuse.jpg"));
        board.SetShaderParameter("grain",Load<Texture2D>("Materials/plywood_nor_gl.jpg"));
        board.SetShaderParameter("finish",Load<Texture2D>("Materials/plywood_Rough.jpg"));
        return board;
    }

    public static StandardMaterial3D ColorMat(string color,float rough=.68f,float metal=0)
        => SurfaceDetail(new(){ AlbedoColor=ColorOf(color), Roughness=rough, Metallic=metal });
    public static StandardMaterial3D Glow(string color,float energy=1)
        => new(){ AlbedoColor=ColorOf(color)*.6f,EmissionEnabled=true,Emission=ColorOf(color),EmissionEnergyMultiplier=energy,Roughness=.32f };
    public static StandardMaterial3D Map(string name,double meters=2,string tint="ffffff",bool world=true)
    {
        var folder="Materials/"+name+"_";
        float s=1/(float)meters;
        return new(){AlbedoColor=ColorOf(tint),AlbedoTexture=Load<Texture2D>(folder+"Diffuse.jpg"),
            NormalEnabled=true,NormalTexture=Load<Texture2D>(folder+"nor_gl.jpg"),NormalScale=.68f,
            RoughnessTexture=Load<Texture2D>(folder+"Rough.jpg"),RoughnessTextureChannel=BaseMaterial3D.TextureChannel.Red,
            Uv1Triplanar=true,Uv1WorldTriplanar=world,Uv1TriplanarSharpness=5,Uv1Scale=Vector3.One*s,
            TextureFilter=BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic };
    }
    static string[]? _panelIds;
    public static Vector2 WearOffset(uint seed)=>new((seed & 65535)/65536f,(seed >> 16)/65536f);
    public static Vector2 PaintOffset(Car car)
    {
        // License plates survive reloads and paint previews. Don't use the
        // process-specific string hash or move the scars with the camera.
        uint seed=0;
        foreach(char c in car.Plate)seed=unchecked(seed*131+c);
        return WearOffset(seed);
    }
    public static ShaderMaterial Paint(string color,Car car,Vector3 offset,float exposure,bool roof=false,bool plain=false)
    {
        ShaderMaterial mat=new(){Shader=Load<Shader>("Materials/CoachPaint.gdshader")};
        _panelIds??=Godot.FileAccess.GetFileAsString("res://Assets/PanelEdges.txt")
            .Split('\n',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries);
        mat.SetShaderParameter("micro",Load<Texture2D>("Materials/Satin.png"));
        mat.SetShaderParameter("panel_index",Array.IndexOf(_panelIds,car.ModelId));
        mat.SetShaderParameter("edges",Load<Texture2D>("Materials/PanelEdges.png"));
        mat.SetShaderParameter("wear_map",Load<Texture2D>("Materials/Wear.png"));
        mat.SetShaderParameter("variation",PaintOffset(car));
        mat.SetShaderParameter("axles",new Vector2((float)car.Model.FrontZ,(float)car.Model.RearZ));
        mat.SetShaderParameter("half_length",(float)car.Model.Length*.0127f);
        mat.SetShaderParameter("fiberglass",car.ModelId is "corvette" or "avanti");
        mat.SetShaderParameter("vinyl",roof&&car.ModelId=="charger"&&car.Roof==car.Model.Roof&&car.Finish!=car.Roof);
        var pigment=ColorOf(color);
        float flake=plain||roof||pigment.V<.19f||pigment.V>.94f?.04f:
            pigment.B>pigment.R||pigment.G>pigment.R?.9f:.36f;
        mat.SetShaderParameter("flakes",flake);
        mat.SetShaderParameter("enamel",pigment);
        mat.SetShaderParameter("stripe",ColorOf(car.Livery==3?"191d1d":car.Livery==5?car.Roof:"f4e7cb"));
        mat.SetShaderParameter("wear",(float)Math.Clamp(car.Patina,0,1));
        mat.SetShaderParameter("exposure",exposure);
        mat.SetShaderParameter("scheme",plain || roof && car.Livery!=1?0:car.Livery);
        if(car.Livery==2 && !plain && !roof) {
            // Side stripe start, end and height in the closed body's local frame.
            // The early Fords have detached wings. Stop at the ends of the cab.
            var model=car.Model;
            var band=model.Shape switch {
                "rod" or "buck"=>V(-.388,.486,.425),
                "truck"=>V(model.FrontZ+.465,model.RearZ-.465,.605),
                "fat"=>V(-.478,.478,.492),
                _=>V(model.FrontZ+.461,model.RearZ-.455,model.Id switch {
                    "nova" or "starliner" or "signet"=>.352,
                    "comet" or "gs" or "gp"=>.518,
                    "barracuda" or "442" or "fairlane"=>.467,
                    "riviera"=>.615,
                    _=>.417
                })
            };
            mat.SetShaderParameter("side_band",band);
        }
        mat.SetShaderParameter("offset",offset);
        mat.SetShaderParameter("gloss",color=="767477"?.12f:1f);
        return mat;
    }
    public static MeshInstance3D Render(Node parent, Mesh mesh,Material? mat,Vector3 p,bool shadow=true)
        =>parent.Add(new MeshInstance3D{Mesh=mesh,MaterialOverride=mat,Position=p,CastShadow=shadow?GeometryInstance3D.ShadowCastingSetting.On:GeometryInstance3D.ShadowCastingSetting.Off});
    public static MeshInstance3D Box(Node parent,Material mat,Vector3 center,Vector3 size,bool shadow=true)
        =>Render(parent,new BoxMesh{Size=size},mat,center,shadow);
    public static MeshInstance3D Tube(Node parent,Material mat,Vector3 a,Vector3 b,double radius,int sides=12,bool shadow=true,double taper=1)
    {
        var axis=b-a;
        var obj=Render(parent,new CylinderMesh{TopRadius=(float)(radius*taper),BottomRadius=(float)radius,Height=Math.Max(.00001f,axis.Length()),
            RadialSegments=sides,Rings=0},mat,(a+b)*.5f,shadow);
        if(axis.LengthSquared()>.00001f) obj.Quaternion=new Quaternion(Vector3.Up,axis.Normalized());
        return obj;
    }
    public static MeshInstance3D Ball(Node parent,Material mat,Vector3 center,Vector3 radius,int segments=16,bool shadow=true)
    {
        var obj=Render(parent,new SphereMesh{Radius=1,Height=2,RadialSegments=segments,Rings=Math.Max(4,segments/2)},mat,center,shadow);
        obj.Scale=radius;return obj;
    }
    public static MeshInstance3D Quad(Node parent,Material mat,Vector3 pos,double w,double h,double yaw=0,bool shadow=false)
    {
        var obj=Render(parent,new QuadMesh{Size=new((float)w,(float)h)},mat,pos,shadow);
        obj.Rotation=V(0,yaw,0);return obj;
    }
    public static Label3D Sign(Node parent,string text,Vector3 pos,double height,string color,string font="BarlowCondensed-Bold",
        double yaw=0,bool lit=false,int pixels=80)
    {
        return parent.Add(new Label3D{
            Text=text,Font=Typeface(font),FontSize=pixels,PixelSize=(float)(height/pixels),Position=pos,
            Rotation=V(0,yaw,0),Modulate=ColorOf(color),Shaded=!lit,DoubleSided=false,OutlineSize=0,
            TextureFilter=BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic,
            AlphaCut=Label3D.AlphaCutMode.Disabled,RenderPriority=2
        });
    }
    public static Node3D Prop(Node parent,string name,Vector3 floor,double height,double yaw=0)
    {
        var root=Group(parent,name,floor);
        var mesh=Scene(root,$"Props/{name}/{name}.gltf");
        Aabb? bounds=null;
        foreach(var mi in Walk(mesh).OfType<MeshInstance3D>()) {
            var box = root.GlobalTransform.AffineInverse() * mi.GlobalTransform * mi.GetAabb();
            bounds=bounds?.Merge(box)??box;
        }
        if (bounds is Aabb b && b.Size.Y>0) {
            mesh.Position-=b.GetCenter()-Up*b.Size.Y*.5f;
            root.Scale=Vector3.One*(float)height/b.Size.Y;
        }
        root.Rotation=V(0,yaw,0); return root;
    }
    public static OmniLight3D Bulb(Node parent, Vector3 pos,string color,double energy,double range,bool shadow=false)
        =>parent.Add(new OmniLight3D{Position=pos,LightColor=ColorOf(color),LightEnergy=(float)energy,OmniRange=(float)range,
                LightVolumetricFogEnergy=.44f,OmniAttenuation=1.24f,ShadowEnabled=shadow,ShadowBias=.055f,ShadowNormalBias=1.1f,LightSize=.09f});
    public static SpotLight3D Spot(Node parent,Vector3 pos,Vector3 at,string color,double intensity,double range,double angle,bool shadow=false)
    {
        var light=parent.Add(new SpotLight3D{Position=pos,LightColor=ColorOf(color),LightEnergy=(float)intensity,SpotRange=(float)range,
            LightVolumetricFogEnergy=.61f,SpotAngle=(float)angle,SpotAttenuation=.84f,SpotAngleAttenuation=.85f,ShadowEnabled=shadow,ShadowBias=.045f,
            ShadowNormalBias=.75f,LightSize=.09f});
        light.Basis=Basis.LookingAt(at-pos,Math.Abs((at-pos).Normalized().Y)>.99?Z:Up);
        return light;
    }
}
