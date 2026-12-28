using Godot;
using static Bellflower.Shop;
namespace Bellflower;

// Weather belongs to the view. Its clock and settings never enter the driving model.
internal sealed class Conditions
{
    readonly Godot.Environment _env;
    readonly DirectionalLight3D? _sun;
    readonly MultiMeshInstance3D? _rain;
    readonly List<Decal> _clouds=[];
    readonly float _base;
    readonly bool _garage;
    public readonly bool Wet;

    public Conditions(Node3D root,Godot.Environment env,int quality,bool showers=false,bool garage=false)
    {
        _env=env;_base=env.TonemapExposure;_garage=garage;
        _sun=Walk(root).OfType<DirectionalLight3D>().FirstOrDefault();
        Wet=(root.GetTree().CurrentScene as Main)?.Weather switch {1=>false,2=>true,_=>showers};
        if(!garage && _sun!=null && _sun.LightEnergy>1 && quality>0) {
            var texture=new NoiseTexture2D {
                Width=256,Height=256,Seamless=true,
                Noise=new FastNoiseLite {Frequency=.016f,FractalOctaves=4},
                ColorRamp=new Gradient {Colors=[new Color(0,0,0,0),new Color(0,0,0,.24f)]}
            };
            for(int i=0;i<4;i++)_clouds.Add(root.Add(new Decal {
                TextureAlbedo=texture,Size=V(432,78,432),CullMask=7,
                NormalFade=.58f,AlbedoMix=Wet?.95f:.66f
            }));
        }
        if(!Wet)return;
        if(!garage) {
            env.FogDensity*=1.68f;env.FogSkyAffect=.58f;
            env.BackgroundEnergyMultiplier*=.76f;
            if(_sun!=null)_sun.LightEnergy*=.64f;
        }
        var mat=new ShaderMaterial{Shader=Load<Shader>("Materials/Rain.gdshader")};
        mat.SetShaderParameter("yard",garage);
        int count=quality switch {0=>480,1=>1100,_=>1800};
        var field=new MultiMesh {
            TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,
            Mesh=new QuadMesh {Material=mat},InstanceCount=count,
            CustomAabb=new Aabb(V(-17,-9,-17),V(34,18,34))
        };
        for(int i=0;i<count;i++)field.SetInstanceTransform(i,Transform3D.Identity);
        _rain=root.Add(new MultiMeshInstance3D {
            Multimesh=field,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,
            GIMode=GeometryInstance3D.GIModeEnum.Disabled,Layers=8
        });
    }
    public void Dampen(StandardMaterial3D ground)
    {
        if(!Wet)return;
        ground.AlbedoColor*=new Color(.73f,.76f,.81f);
        // The garage uses a bright indoor environment for polished chrome.
        // Scatter that reflection on the rough aggregate outside the door.
        if(_garage) {
            ground.Roughness=.71f;
            ground.MetallicSpecular=.28f;
            return;
        }
        ground.Roughness=.29f;
        ground.ClearcoatEnabled=true;ground.Clearcoat=.48f;ground.ClearcoatRoughness=.17f;
    }
    public void Update(Camera3D camera,double dt,bool cabin=false)
    {
        var eye=camera.GlobalPosition;
        if(_rain!=null)_rain.Position=_garage?V(0,3,20):eye;
        if(_clouds.Count>0) {
            // Use fixed world cells, with periodic wrapping outside the near field.
            float wind=Time.GetTicksMsec()*.00176f;
            float x=wind+Mathf.Floor((eye.X-wind)/432)*432;
            float z=Mathf.Floor(eye.Z/432)*432;
            for(int i=0;i<4;i++)_clouds[i].Position=V(x+i%2*432,eye.Y,z+i/2*432);
        }
        float light=_garage?-camera.GlobalBasis.Z.Z:_sun==null?0:-camera.GlobalBasis.Z.Dot(_sun.GlobalBasis.Z);
        float target=_base*(1+(cabin?.052f:0)-.078f*Mathf.SmoothStep(.42f,.97f,light));
        _env.TonemapExposure=Mathf.Lerp(_env.TonemapExposure,target,dt==0?1:1-Mathf.Exp(-2.7f*(float)dt));
    }
}
