using Godot;
namespace Bellflower;

public partial class Main
{
    void CheckRenderer(Camera3D camera)
    {
        bool high=Options.Quality>0 && RenderingServer.GetCurrentRenderingMethod()=="forward_plus";
        var env=camera.GetWorld3D().Environment;
        Expect(GetViewport().UseTaa==high && (camera.Compositor?.CompositorEffects.FirstOrDefault() is MotionBlur)==high,
            "Camera effects do not match the detail setting");
        Expect(env.Sky!=null && env.ReflectedLightSource==Godot.Environment.ReflectionSource.Sky &&
            env.SsrEnabled==high && env.SsaoEnabled==high && env.SsilEnabled==(high && Options.Quality==2),
            "Scene lighting does not match the detail setting");
        Expect(env.GlowEnabled && env.TonemapMode==Godot.Environment.ToneMapper.Aces && env.FogEnabled,
            "Missing tone mapping, glow or fog");
    }

    // Run with --disable-vsync. Avoid pixel readback, the editor and screenshots during sampling.
    void FrameChecks()
    {
        _game.Opened=true;_game.Buy(_game.Ads[0]);
        Options.Quality=_args.Contains("--low")?0:_args.Contains("--ultra")?2:1;
        Options.AdaptiveResolution=_args.Contains("--adaptive");
        CloseShop();ApplyOptions();Home();
        Step("",()=>{
            CheckRenderer(_garage!.Camera);
            using var target=GetViewport().GetTexture().GetImage();
            GD.Print("METRIC Rendered ",target.GetSize()," / window ",GetWindow().Size," / viewport ",GetViewportRect().Size," / texture ",GetViewport().GetTexture().GetSize());
        },3);
        if(_args.Contains("--scale-test")) {
            var viewport=GetViewport();
            var test=new FrameBudget();
            Step("Reduced",()=>{
                test.Configure(viewport,true,Options.Quality);
                test.Sample(36,.03);
                Expect(viewport.Scaling3DScale==1,"Single frame changed resolution");
                for(int i=0;i<240;i++)test.Sample(24,.024);
                float reduced=viewport.Scaling3DScale;
                Expect(reduced>=.69 && reduced<.91,"Scale limits failed");
                GD.Print("TEST Reduced 3D scale ",reduced);
            },16);
            Step("Recovered",()=>{
                for(int i=0;i<720;i++)test.Sample(7,.016);
                Expect(viewport.Scaling3DScale==1,"Scale recovery failed");
                test.Configure(viewport,false,Options.Quality);
                GD.Print("TEST Full resolution restored");
            },16);
            return;
        }
        int frames=_args.Contains("--brief")?115:361;
        void Sample(string label,Action? frame=null) {
            List<float> samples=new(frames);
            int worstCount=0;
            ulong prev=0;
            Step("",wait:51);
            Until(label,()=>{
                frame?.Invoke();
                ulong now=Time.GetTicksUsec();
                if(prev>0)samples.Add((now-prev)*.001f);
                prev=now;
                if(samples.Count<frames)return false;
                var draws=RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame);
                var tris=RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame);
                samples.Sort();
                worstCount=samples.Count(t=>t>16.667);
                GD.Print($"PERF {label} {GetWindow().Size} Q{Options.Quality} | {frames} frames, avg {1000/samples.Average():F1} fps, median {samples[frames/2]:F2} ms, p95 {samples[(int)(.95*frames)]:F2} ms, p99 {samples[(int)(.99*frames)]:F2} ms, >16.67 {worstCount} | {draws} draws, {tris} triangles, scale {GetViewport().Scaling3DScale:F2}");
                return true;
            });
        }
        Sample("garage");
        if(!_args.Contains("--road")) {
            Step("",()=>_garage!.Spinning=true,2);
            Sample("orbit",()=>_garage!.Yaw+=3.419f/frames);
            Step("",()=>{_garage!.Select(Viewpoint.Carburetor,null,true);_garage.Update(0,true);},2);
            Sample("under hood");
        }
        foreach(var route in new[]{Route.Harbor,Route.Boulevard,Route.Bluff,Route.Canyon,Route.Foundry}) {
            if(_args.Contains("--garage"))break;
            if(_args.Contains("--brief") && route is Route.Canyon or Route.Foundry)continue;
            Step("",()=>{
                _event=_game.Enter(1,route:route);_event.Light=Light.Night;
                Options.Cockpit=false;StartRun();
            },18);
            Step("",()=>{
                CheckRenderer(_track!.Camera);
                AdvanceTo(6.75);
            },3);
            void Move() {
                var race=_race!;
                for(int j=0;j<2;j++)race.Tick(new(1),ShiftMode.Assisted,false,false,!race.Event.Course.Drag);
            }
            Sample(route+" chase",Move);
            Step("",()=>Press(Key.C),9);
            Sample(route+" cabin",Move);
            Step("",()=>{LeaveRoad();SetPage(Page.Book);},2);
        }
    }
}
