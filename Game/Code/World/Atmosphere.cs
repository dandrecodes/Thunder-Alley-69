using Godot;
using Env=Godot.Environment;
using static Bellflower.Shop;
namespace Bellflower;

public static class Atmosphere
{
    public static void Configure(Viewport viewport,int quality)
    {
        bool temporal=quality>0 && RenderingServer.GetCurrentRenderingMethod()=="forward_plus";
        viewport.UseOcclusionCulling=true;
        viewport.MeshLodThreshold=quality switch {0=>2.7f,2=>.92f,_=>1.52f};
        viewport.UseTaa=temporal;
        viewport.ScreenSpaceAA=temporal?Viewport.ScreenSpaceAAEnum.Disabled:Viewport.ScreenSpaceAAEnum.Fxaa;
        viewport.UseDebanding=quality>0;
        if(RenderingServer.GetCurrentRenderingMethod()!="forward_plus")return;
        bool ultra=quality==2;
        var shadows=quality switch {
            0=>RenderingServer.ShadowQuality.SoftLow,2=>RenderingServer.ShadowQuality.SoftHigh,
            _=>RenderingServer.ShadowQuality.SoftMedium
        };
        RenderingServer.DirectionalSoftShadowFilterSetQuality(shadows);
        RenderingServer.PositionalSoftShadowFilterSetQuality(shadows);
        RenderingServer.EnvironmentSetSsaoQuality(ultra?RenderingServer.EnvironmentSsaoQuality.High:
            RenderingServer.EnvironmentSsaoQuality.Medium,!ultra,.5f,2,33,128);
    }

    static string SkyPath(Light light)=>light switch {
        Light.Night=>"World/qwantani_night_puresky.hdr",Light.Sunset=>"World/evening_road_01_puresky.hdr",_=>"World/kloppenheim_05.hdr"
    };
    public static void StreamSky(Light light)
    {
        var path=SkyPath(light);
        if(ResourceLoader.Exists("res://Assets/"+path))Stream(path);
    }
    internal static Texture2D? Panorama(Light light)=>OptionalTexture(SkyPath(light));
    public static Env Sky(Node3D stage,Light light,bool inside=false,int quality=1,bool world=true)
    {
        bool night=light==Light.Night, gold=light==Light.Sunset;
        bool high=quality>0 && RenderingServer.GetCurrentRenderingMethod()=="forward_plus";
        bool ultra=high && quality==2;
        // An outdoor part inspection can follow a shift into the evening.
        // Reuse the daytime clouds if the evening panorama is unavailable.
        var panorama=inside?Load<Texture2D>("World/small_workshop.hdr"):Panorama(light)??Load<Texture2D>(SkyPath(Light.Day));
        var sky=new Sky { SkyMaterial=new PanoramaSkyMaterial{ Panorama=panorama,Filter=true },
            RadianceSize=ultra?Godot.Sky.RadianceSizeEnum.Size512:Godot.Sky.RadianceSizeEnum.Size256, ProcessMode=Godot.Sky.ProcessModeEnum.Quality };
        if(gold&&!inside) {
            var dusk=new ShaderMaterial{Shader=Load<Shader>("Materials/Daylight.gdshader")};
            dusk.SetShaderParameter("workshop",false);
            dusk.SetShaderParameter("sunset",true);
            dusk.SetShaderParameter("daylight",panorama);
            sky.SkyMaterial=dusk;
        }
        var env=new Env {
            Sky=sky,BackgroundMode=Env.BGMode.Sky,BackgroundEnergyMultiplier=inside?.79f:night?1.1f:1.03f,
            AmbientLightSource=Env.AmbientSource.Sky,AmbientLightEnergy=inside?.79f:night?1.5f:.9f,
            AmbientLightSkyContribution=inside?.81f:night?.43f:.84f,
            AmbientLightColor=ColorOf(inside?"e9dbce":night?"66749b":"e0dede"),
            ReflectedLightSource=Env.ReflectionSource.Sky,
            TonemapMode=Env.ToneMapper.Aces,TonemapExposure=1.04f,TonemapWhite=7.2f,
            SsaoEnabled=high,SsaoIntensity=2.13f,SsaoRadius=inside?.48f:.66f,SsaoPower=1.62f,
            SsaoDetail=2.1f,SsaoLightAffect=.32f,SsaoSharpness=.935f,
            SsilEnabled=ultra,SsilRadius=inside?1.25f:2.1f,SsilIntensity=.86f,
            SsrEnabled=high,SsrMaxSteps=ultra?88:44,SsrFadeIn=.18f,SsrFadeOut=2.4f,
            SsrDepthTolerance=inside?.075f:.16f,
            FogAerialPerspective=inside?.035f:night?.12f:.32f,
            FogSunScatter=inside?.025f:night?.035f:gold?.22f:.11f,
            // Keep local light shafts short. Distance fog covers the horizon.
            VolumetricFogEnabled=high,VolumetricFogDensity=inside?.0013f:night?.0021f:gold?.00135f:.00058f,
            VolumetricFogLength=inside?18:night?57:72,VolumetricFogSkyAffect=.16f,
            VolumetricFogAmbientInject=.16f,VolumetricFogGIInject=.34f,
            VolumetricFogAnisotropy=.46f,VolumetricFogTemporalReprojectionAmount=inside?.84f:.58f,
            GlowEnabled=true,GlowIntensity=night?.32f:.165f,GlowStrength=.96f,GlowBloom=0,
            GlowHdrThreshold=night?1.03f:1.34f,GlowHdrScale=1.65f,
            GlowBlendMode=Env.GlowBlendModeEnum.Additive,
            AdjustmentEnabled=true,AdjustmentBrightness=1,AdjustmentContrast=1.055f,AdjustmentSaturation=1.05f
        };
        // Concentrate the halo around highlights. Keep the wide levels faint.
        env.SetGlowLevel(0,0);
        env.SetGlowLevel(1,.36f);
        env.SetGlowLevel(2,.46f);
        env.SetGlowLevel(3,.21f);
        env.SetGlowLevel(4,.08f);
        env.SetGlowLevel(5,0);
        env.SetGlowLevel(6,0);
        if(world)stage.Add(new WorldEnvironment{Environment=env});
        return env;
    }
    // The workshop fits two small SDF cascades. On the road the camera
    // traverses kilometres, so use screen-space bounce and the moving probes.
    public static void WorkshopBounce(Env env,Node3D building,int quality)
    {
        if(quality<2 || !env.SsilEnabled)return;
        foreach(var surface in Walk(building).OfType<GeometryInstance3D>())
            if(surface is not Label3D && surface.IsVisibleInTree())
                surface.GIMode=GeometryInstance3D.GIModeEnum.Static;
        env.SdfgiCascades=2;
        env.SdfgiMinCellSize=.125f;
        env.SdfgiReadSkyLight=false;
        env.SdfgiUseOcclusion=true;
        env.SdfgiEnergy=.32f;
        env.SdfgiBounceFeedback=.36f;
        env.SdfgiEnabled=true;
    }
    public static DirectionalLight3D Sun(Node3D parent,Vector3 direction,string tint="ffebca",float energy=2.2f,float distance=26)
    {
        var sun=parent.Add(new DirectionalLight3D{LightColor=ColorOf(tint),LightEnergy=energy,ShadowEnabled=true,
            LightVolumetricFogEnergy=.48f,DirectionalShadowMaxDistance=distance,
            DirectionalShadowSplit1=.065f,DirectionalShadowSplit2=.197f,DirectionalShadowSplit3=.47f,ShadowBias=.018f,ShadowNormalBias=.57f,LightAngularDistance=.62f,
            ShadowBlur=1.28f,DirectionalShadowBlendSplits=true});
        sun.Basis=Basis.LookingAt(direction.Normalized(),Up);return sun;
    }
}
