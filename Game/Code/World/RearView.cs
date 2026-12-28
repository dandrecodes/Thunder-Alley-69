using Godot;
using static Bellflower.Shop;
namespace Bellflower;

public sealed class RearView
{
    readonly CarModel _car;
    readonly SubViewport _viewport;
    readonly Camera3D _camera;
    readonly MeshInstance3D _glass;
    double _wait;
    public bool Active=>_glass.Visible;
    internal float DriverX(Vector3 at)=>1-_camera.UnprojectPosition(at).X/_viewport.Size.X;
    internal Image ReadImage()=>_viewport.GetTexture().GetImage();
    public RearView(CarModel car,int quality,Light light=Light.Day)
    {
        _car=car;
        // Reuse the live World3D. Layer 2 contains the driver's own car including this mirror.
        _viewport=car.Body.Add(new SubViewport {
            Name="Behind",Size=quality==2?new Vector2I(576,180):new Vector2I(384,120),
            PositionalShadowAtlasSize=0,UseOcclusionCulling=true,MeshLodThreshold=4.4f,Disable3D=false,RenderTargetUpdateMode=SubViewport.UpdateMode.Disabled
        });
        // Match the scene's exposure without running a second set of full resolution effects.
        var world=car.Root.GetWorld3D().Environment;
        var rear=(Godot.Environment)world.Duplicate();
        rear.SsrEnabled=false;
        rear.SsaoEnabled=false;
        rear.SsilEnabled=false;
        rear.SdfgiEnabled=false;
        rear.VolumetricFogEnabled=false;
        if(light==Light.Night) {
            rear.BackgroundMode=Godot.Environment.BGMode.Color;
            rear.BackgroundEnergyMultiplier=.064f;
            rear.BackgroundColor=ColorOf("7589ad");
            rear.FogSkyAffect=0;
            rear.GlowIntensity=.246f;
        }
        _camera=_viewport.Add(new Camera3D{
            Current=true,Near=.141f,Far=178,Fov=18.4f,CullMask=1u|4u,Environment=rear
        });
        var material=new ShaderMaterial{Shader=Load<Shader>("Materials/Silvered.gdshader")};
        material.SetShaderParameter("rear",_viewport.GetTexture());
        _glass=Quad(car.Nodes["InsideMirror"],material,V(0,0,.0019),.197,.061,-.09);
        _glass.Layers=2;_glass.Visible=false;
    }
    public void MatchGarage(Godot.Environment world)
    {
        var rear=_camera.Environment;
        rear.AmbientLightColor=world.AmbientLightColor;
        rear.AmbientLightEnergy=world.AmbientLightEnergy;
        rear.AmbientLightSkyContribution=world.AmbientLightSkyContribution;
        rear.FogLightColor=world.FogLightColor;
        rear.FogLightEnergy=world.FogLightEnergy;
        rear.FogDensity=world.FogDensity;
        rear.GlowIntensity=world.GlowIntensity;
    }
    public void Update(bool on,double dt=0,bool nearby=true)
    {
        if(on!=Active) {
            _glass.Visible=on;
            _wait=0;
            if(!on)_viewport.RenderTargetUpdateMode=SubViewport.UpdateMode.Disabled;
        }
        if(!on)return;
        _wait-=dt;
        if(dt>0 && _wait>.0001)return;
        double period=nearby?1.0/60:1.0/30;
        _wait=period+Math.Clamp(_wait,-period*.49,0);
        _viewport.RenderTargetUpdateMode=SubViewport.UpdateMode.Once;
        Vector3 back=_car.Root.GlobalBasis.Z.Normalized();
        Vector3 up=_car.Root.GlobalBasis.Y.Normalized();
        _camera.GlobalTransform=new Transform3D(Basis.LookingAt(back-up*.055f,up),_glass.GlobalPosition+back*.62f);
    }
}
