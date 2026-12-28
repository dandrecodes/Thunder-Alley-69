using Godot;
using static Bellflower.Shop;
namespace Bellflower;

// Repeatable views using the same steering pivot, camera and poses as a race.
public partial class DriverReview : Node
{
    string[] ids=[];
    Node3D stage=null!;
    Camera3D camera=null!;
    CarModel model=null!;
    Wheelman driver=null!;
    string folder="";
    int car,frame,tick;
    readonly string[] views=["road","hands","left","right","profile","face","through","turn","opposite","lock","reach","fingers","spectators","visitors"];
    public override void _Ready()
    {
        var args=OS.GetCmdlineUserArgs();
        ids=args.Where(Catalogue.Models.ContainsKey).ToArray();
        if(ids.Length==0)ids=["210"];
        folder=System.Environment.GetEnvironmentVariable("BELLFLOWER_CAPTURE")??ProjectSettings.GlobalizePath("res://../QA/Cast/Current");
        System.IO.Directory.CreateDirectory(folder);
        stage=Group(this,"Stage");
        if(args.Contains("--sweep")) {SetProcess(false);Sweep();return;}
        camera=stage.Add(new Camera3D{Near=.009f,Far=100,Current=true});
        var world=Atmosphere.Sky(stage,Light.Day,true);
        world.BackgroundMode=Godot.Environment.BGMode.Color;
        world.BackgroundColor=ColorOf("777874");
        world.AmbientLightEnergy=.762f;
        world.SsaoIntensity=1.7f;
        Atmosphere.Sun(stage,V(.34,-.75,.49),"fff6d8",1.78f,20).LightAngularDistance=4;
        Spot(stage,V(-1.52,2.1,.24),V(0,1.2,-.32),"e1ecff",1.32,5,65);
        Next();
    }
    void Sweep()
    {
        try {
            float worst=0,largestStep=0,stretch=0;
            int poses=0;
            var shaft=V(0,.318,.948).Normalized();
            foreach(var id in Catalogue.Models.Keys) {
                model=new(stage,Car.Create(Catalogue.Models[id]),false,false);
                driver=new(model,true,Light.Day);
                var rig=Walk(model.Body).OfType<Skeleton3D>().Single();
                var hub=rig.ToLocal(model.Nodes["Steering"].GlobalPosition);
                var left=new Vector3[2];
                for(int step=-41;step<=41;step++) {
                    model.Animate(0,step*.01f,0,0,1500,0,80,false,0);
                    driver.Pose((step&1)==0);
                    for(int j=0;j<2;j++) {
                        string key=j==0?"L":"R";
                        int index=rig.FindBone("Grip"+key);
                        var delta=rig.GetBoneGlobalPose(index)*rig.GetBoneGlobalRest(index).AffineInverse();
                        var center=delta*V((2*j-1)*.198,-.370,-.397);
                        float error=Mathf.Abs(center.DistanceTo(hub)-.198f)+Mathf.Abs((center-hub).Dot(shaft));
                        float shift=step==-41?0:left[j].DistanceTo(center);
                        left[j]=center;
                        var elbow=rig.GetBoneGlobalPose(rig.FindBone("Elbow"+key));
                        var upper=rig.GetBoneGlobalPose(rig.FindBone("Shoulder"+key));
                        float scale=Mathf.Max(elbow.Basis.Scale.Y,upper.Basis.Scale.Y);
                        if(!delta.IsFinite()||!elbow.IsFinite()||!upper.IsFinite()||error>.001f||shift>.022f||scale>1.17f)
                            throw new Exception($"{id} at {step} hand {key}, error {error} step {shift} scale {scale}");
                        worst=Mathf.Max(worst,error);
                        stretch=Mathf.Max(stretch,scale);
                        largestStep=Mathf.Max(largestStep,shift);
                    }
                    poses++;
                }
                model.Root.Free();
            }
            GD.Print($"DRIVER SWEEP {Catalogue.Models.Count} models, {poses} poses, max rim error {worst*1000:F4} mm, largest step {largestStep*1000:F2} mm, max arm scale {stretch:F3}");
            GetTree().Quit();
        }
        catch(Exception ex) { GD.PushError(ex.ToString());GetTree().Quit(1); }
    }
    void Next()
    {
        model=new(stage,Car.Create(Catalogue.Models[ids[car]]),false,false);
        driver=new(model,true,Light.Day);
        frame=0;
        View();
    }
    void View()
    {
        var eye=model.Driver;
        var hub=model.Nodes["Steering"].GlobalPosition;
        var angle=frame switch{7=>.085f,8=>-.085f,9=>.41f,10=>-.2f,_=>0};
        model.Animate(0,angle,0,0,1500,0,80,false,0);
        bool outside=frame is 4 or 5 or 6 or 10 or 11;
        driver.Pose(!outside);
        model.Nodes["DoorLeft"].Visible=true;
        model.Pose(door:frame is 4 or 5 or 10?1:0);
        void Aim(Vector3 from,Vector3 to,float f){camera.Position=from;camera.LookAt(to);camera.Fov=f;}
        switch(frame) {
            case 0:
                camera.Position=eye+CarModel.RoadEyeOffset;
                camera.Rotation=V(CarModel.RoadPitch,CarModel.RoadYaw,0);
                camera.Fov=CarModel.RoadFov;
                break;
            case 1: case 7: case 8: case 9:
                Aim(eye+V(0,-.068,.024),hub,51);break;
            case 2: case 3:
                int sign=frame==2?-1:1;
                Aim(hub+V(.079*sign,.193,.29),hub+V(.182*sign,.055,.043),37);break;
            case 4: case 10:
                model.Nodes["DoorLeft"].Visible=false;
                Aim(eye+V(-.967,-.123,-.13),eye+V(.08,-.247,-.149),46);break;
            case 5:Aim(eye+V(-.402,.004,-.303),eye+V(0,-.034,.026),34);break;
            case 6:Aim(eye+V(-.579,.086,-2.091),eye+V(.088,-.109,0),23);break;
            case 11:Aim(hub+V(.388,.141,-.075),hub+V(.19,.065,.02),36);break;
            case 13:
                for(int i=0;i<3;i++) {
                    var visitor=new VisitorMotion(stage,new[]{0,1,4}[i],ColorOf(new[]{"6091aa","b24338","74a493"}[i]));
                    visitor.Pose(V((i-1)*.71,1.76-visitor.Height,2.21),-1.09,visitor.Arrival+1.44);
                }
                Aim(V(0,1.54,3.99),V(0,1.28,2.21),36);break;
            case 12:
                model.Root.Visible=false;
                Scenery scene=new();
                Random rng=new(34);
                for(int i=-3;i<=3;i++)Venues.Figure(scene,V(i*.746,0,0),rng,1.71+.08*Math.Sin(i*2),i>1,i*.168);
                scene.Build(stage);
                Box(stage,ColorMat("73716b"),V(0,-.071,0),V(19,.14,12));
                Aim(V(.14,1.33,4.87),V(0,.893,0),36);break;
        }
    }
    public override void _Process(double delta)
    {
        if(++tick<(frame==0?18:4))return;
        tick=0;
        using var pic=GetViewport().GetTexture().GetImage();
        if(pic.SavePng($"{folder}/{ids[car]}-{views[frame]}.png")!=Error.Ok)throw new Exception("Cannot save driver view");
        // The crowd and drive-in cast are independent of the current vehicle.
        if(++frame<views.Length && (car==ids.Length-1||frame<12))View();
        else {
            GD.Print($"DRIVER REVIEW {ids[car]}");
            model.Root.Free();
            if(++car==ids.Length)GetTree().Quit();else Next();
        }
    }
}
