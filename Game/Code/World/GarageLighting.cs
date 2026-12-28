using Godot;
using static Bellflower.Shop;
namespace Bellflower;

public sealed partial class Garage
{
    public DayPeriod Period { get; private set; }
    readonly Godot.Environment _environment;
    readonly ShaderMaterial _sky;
    readonly DirectionalLight3D _sun;
    readonly ReflectionProbe? _probe;
    SpotLight3D _windowLight=null!;
    readonly List<Light3D> _lamps=[];
    readonly List<ShaderMaterial> _windows=[],_horizon=[];
    readonly StandardMaterial3D _porchGlass=Glow("ffce86",0),_fluorescent=Glow("deefff",0);

    void SetPeriod(DayPeriod period)
    {
        Period=period;
        bool dark=period==DayPeriod.Night, amber=period==DayPeriod.Sunset;
        var (direction,tint,energy,light)=period switch {
            DayPeriod.Morning => (V(-1,-.53,.64),"fff1dc",3.05f,Light.Day),
            DayPeriod.Afternoon => (V(-1,-1.17,-.43),"ffdfb1",3.48f,Light.Day),
            DayPeriod.Sunset => (V(-1,-.21,-.27),"ff9546",2.51f,Light.Sunset),
            _ => (V(-.33,-.67,.65),"8eafff",.13f,Light.Night)
        };
        _sun.Basis=Basis.LookingAt(direction.Normalized(),Up);
        _sun.LightColor=ColorOf(tint);
        _sun.LightEnergy=energy*(_air.Wet?.67f:1);
        _windowLight.LightEnergy=dark?0:amber?1.6f:3.67f;
        _windowLight.LightColor=ColorOf(amber?"ffab60":"ffdd9e");
        var env=_environment;
        // A shift can change the light during Save. Keep the previous sky
        // texture if the next one is unavailable and still update the lamps.
        if(Atmosphere.Panorama(light) is {} panorama)
            _sky.SetShaderParameter("daylight",panorama);
        _sky.SetShaderParameter("night",dark);
        _sky.SetShaderParameter("sunset",amber);
        env.AmbientLightColor=ColorOf(dark?"819ed6":amber?"ffc691":"e5d8cb");
        env.AmbientLightEnergy=dark?.238f:amber?.401f:.481f;
        env.AmbientLightSkyContribution=dark?.48f:.81f;
        env.FogLightColor=ColorOf(dark?"344668":amber?"ffa564":"e2d9c8");
        env.FogLightEnergy=dark?.54f:1.39f;
        env.FogDensity=dark?.0022f:amber?.0015f:.00073f;
        env.GlowIntensity=dark?.32f:amber?.24f:.165f;
        _mirror?.MatchGarage(env);
        foreach(var lamp in _lamps)lamp.Visible=dark||amber;
        _porchGlass.EmissionEnergyMultiplier=dark?4.1f:amber?2.2f:0;
        _fluorescent.EmissionEnergyMultiplier=dark?4.45f:amber?2.6f:0;
        foreach(var windows in _windows)windows.SetShaderParameter("lamps",dark?1f:amber?.58f:0f);
        foreach(var surface in _horizon)surface.SetShaderParameter("sky_tint",
            dark?V(.028,.054,.12):amber?V(1.18,.59,.46):Vector3.One);
        // Refresh the static cubemap only on a change of light.
        if(_probe!=null) {
            _probe.UpdateMode=ReflectionProbe.UpdateModeEnum.Always;
            _probe.UpdateMode=ReflectionProbe.UpdateModeEnum.Once;
        }
    }

    void ShopLights(Node3D wall,double chord)
    {
        // The fixtures attach to the bottom chords, clear of the open door.
        var enamel=ColorMat("ded8c4",.38f,.33f);
        foreach(double z in new[]{-2d,1d}) {
            var housing=V(-.363,chord-.042,z);
            Box(wall,enamel,housing,V(1.29,.084,.23));
            foreach(int side in new[]{-1,1}) {
                Box(wall,enamel,housing+V(side*.619,-.076,0),V(.038,.072,.206));
                var axis=housing+V(0,-.077,side*.051);
                Tube(wall,_fluorescent,axis-X*.601f,axis+X*.601f,.021,12,false);
            }
            var point=housing-Up*.13f;
            var lamp=Spot(wall,point,point-Up*2,"d5e9ff",1.54,5.38,64);
            // The visible tubes already reflect in the glass. A second large
            // specular highlight from the invisible fill would wash out the cab.
            lamp.LightSize=.16f;
            lamp.LightSpecular=.014f;
            _lamps.Add(lamp);
        }
    }
    void StreetLight(Node3D yard,Vector3 pole)
    {
        var neck=pole+V(-.12,5.44,0);
        var arm=neck+V(-.83,.64,0);
        var head=arm-X*.908f;
        Tube(yard,_metal,neck,arm,.038);
        Tube(yard,_metal,arm,head,.038);
        Box(yard,_metal,head,V(.591,.131,.288));
        Box(yard,_porchGlass,head-Up*.088f,V(.458,.065,.22),false);
        _lamps.Add(Spot(yard,head-Up*.132f,head+V(-2.4,-6,0),"ffbe79",8.75,13.6,53));
    }
}
