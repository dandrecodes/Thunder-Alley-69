using Godot;
using static Bellflower.Shop;
namespace Bellflower;

// Reproducible model proofs for the local art review. Never touches a career.
public partial class ArtReview : Node
{
    CarModel model=null!;
    Camera3D camera=null!;
    string[] ids=[];
    string file="";
    Node3D root=null!;
    int tick;
    int index;
    string folder="";
    int frame;
    bool all;
    bool glazing,windows,ad,panels,dash,seams,lamps,details,trim,elevations,close,finish;
    PipeReview? pipes;
    int dashFlags;
    int collisions;
    IEnumerator<int>? assemblies;
    public override void _Ready()
    {
        string[] args=OS.GetCmdlineUserArgs();
        folder=ProjectSettings.GlobalizePath("res://../QA/Fleet");
        System.IO.Directory.CreateDirectory(folder);
        ids=args.Where(a=>Catalogue.Models.ContainsKey(a)).ToArray();
        if(ids.Length==0)ids=Catalogue.Models.Keys.ToArray();
        all=args.Contains("--angles"); ad=args.Contains("--print");panels=args.Contains("--panels");dash=args.Contains("--dash");
        seams=args.Contains("--seams");
        trim=args.Contains("--trim");
        close=args.Contains("--close");
        finish=args.Contains("--finish");
        elevations=args.Contains("--elevations");
        lamps=args.Contains("--lamps");
        details=args.Contains("--details");
        if(args.Contains("--collectors")) {
            EngineReview.ExportCollectors(ids);
            GetTree().Quit();
            return;
        }
        glazing=args.Contains("--glazing");
        windows=args.Contains("--windows");
        if(details)ids=ids.Where(id=>id is "210" or "charger" or "mustang" or "rambler").ToArray();
        if(ids.Length==0){GetTree().Quit();return;}
        root=Group(this,"Studio");
        camera=root.Add(new Camera3D{Near=.012f,Far=280,Fov=32,Current=true});
        var world=Atmosphere.Sky(root,lamps?Light.Night:Light.Day,!lamps);
        world.BackgroundMode=Godot.Environment.BGMode.Color;
        world.BackgroundColor=ColorOf(lamps?"151b29":"a19f99"); world.AmbientLightEnergy=lamps?1.5f:.73f;
        world.BackgroundEnergyMultiplier=.72f; world.TonemapExposure=1.05f;
        world.SsaoIntensity=1.4f;
        var sun=Atmosphere.Sun(root,V(.56,-.72,.53),lamps?"bdd6ff":"fffaf1",lamps?.29f:1.39f);
        sun.LightAngularDistance=4;
        Spot(root,V(-2.3,3.8,1.36),V(0,0,0),"d2e3ff",lamps?.45:2.3,7,56);
        if(args.Contains("--pipes"))pipes=new(args,root,world);
        else if (ad) {
            GetViewport().TransparentBg=true;
            world.SsrEnabled=false; world.AdjustmentSaturation=0; world.AdjustmentContrast=1.19f;
            var d="res://Assets/Illustrations/Autos";DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(d));
            folder=ProjectSettings.GlobalizePath(d);
        } else Box(root,Map("concrete_floor_worn_02",4,"918e87"),V(0,-.06,0),V(144,.12,144));
        var mode=args.FirstOrDefault(x=>x is "--fit" or "--tuned" or "--boost");
        if(mode!=null)assemblies=EngineReview.Run(root,ids,mode[2..]).GetEnumerator();
        else Next();
    }
    void Next()
    {
        file=ids[index];
        var c=pipes?.Build(Catalogue.Models[file])??Car.Create(Catalogue.Models[file]);c.Patina=.31;
        if(details) {
            c.Patina=.12;
            if(file=="210")c.Livery=5;
        }
        if(trim) {
            c.Livery=file=="210"?5:2;
            c.Scoop=true;
        }
        if(finish)c.Livery=4;
        model=new(root,c,true,lamps,!ad);
        if (file=="210" && all) GD.Print(model.Summary," nodes ",model.Nodes.Count," marks ",model.Marks.Count," eye ",model.Driver);
        double length=c.Model.Length*.0254;
        double h=c.Model.Height*.0254;
        float fov=(float)(21.8*length/4.95+2.85);
        if(pipes!=null)pipes.Aim(model,camera,0);
        else if(glazing)Glazing(0);
        else if(windows)Window(0);
        else if(details)Detail(0);
        else if(close)
            Aim(V(1.72,model.Belt+1.18,model.EngineZ-1.55),V(0,model.Belt-.046,model.EngineZ+.041),34);
        else if(finish) {
            model.Pose(door:.38f);
            Aim(V(-4.7,1.27,1.4),V(-.52,h*.48,.05),fov);
        }
        else if (ad) Aim(V(-12.45,2.13,-7.96),V(0,h*.48,-.141),(float)(length*2.62));
        else if (elevations) {
            Aim(V(0,1.01,length*.5+4),V(0,h*.493,length*.5),(float)(h*15.15));
        }
        else if (trim) {
            Aim(V(-4.21,1.09,-.725),V(-.412,h*.475,-.07),fov*.97f);
        }
        else if (seams) {
            model.Pose(door:.86f);
            Aim(V(-5.22,2.06,3.68),V(-.18,h*.48,.057),fov*1.16f);
        }
        else if(lamps) Aim(V(0,1.10,-length*.5-4),V(0,h*.5,-length*.5),20);
        else Aim(V(-4.37,1.458,-6.14),V(0,h*.499,-.328),fov);
        frame=0;tick=0;
    }
    void Aim(Vector3 from,Vector3 to,float f) {camera.Position=from;camera.LookAt(to);camera.Fov=f;}
    // Fixed viewpoints keep the trim in register across model revisions.
    void Glazing(int shot)
    {
        double length=model.Model.Length*.0254, half=model.Model.Width*.0127;
        double y=(model.Belt+model.Model.Height*.0254)*.5;
        double z=length*(file is "deluxe" or "willys" or "f100" ? -.108 : -.058);
        bool right=shot%2==1;
        float open=shot is 2 or 3 ? .55f : 0;
        model.Pose(door:right?0:open,passenger:right?open:0,trunk:shot==6 ? .65f : 0);
        double side=right?1:-1;
        if(shot<4)
            Aim(V(side*(half+1.52),y+.034,z-.17),V(side*half*.88,y,z),32);
        else if(shot==4)
            Aim(V(-.31,y+.79,-length*.5-.92),V(0,y,z-.28),28);
        else {
            double lampY=model.Belt-.186;
            if(model.Nodes.TryGetValue(right?"TailRight":"TailLeft",out var lamp))
                lampY=lamp.GlobalPosition.Y;
            Aim(V(side*1.19,lampY+.24,length*.5+1.39),V(side*half*.62,lampY,length*.5-.10),32);
        }
    }
    void Window(int shot)
    {
        bool right=shot%2==1;
        float open=shot is 2 or 3?.55f:0;
        model.Pose(door:right?0:open,passenger:right?open:0);
        double length=model.Model.Length*.0254, width=model.Model.Width*.0127;
        bool wagon=file is "tempest" or "f85" or "delivery";
        if(shot==4) {
            Aim(V(.42,1.85,length*.5+2.1),V(0,model.Belt+.22,length*(wagon?.405:.22)),wagon?38:28);
            return;
        }
        double side=right?1:-1, z=length*(wagon?.20:.135), y=(model.Belt+model.Model.Height*.0254)*.5;
        Aim(V(side*(width+(wagon?1.98:1.42)),y+.018,z-.08),V(side*width*.88,y,z),30);
    }
    void Detail(int shot)
    {
        if(file=="rambler") {
            bool right=shot>=2;
            float side=right?1:-1;
            float open=shot%2==0?0:.5f;
            model.Pose(door:right?0:open,passenger:right?open:0);
            Aim(V(side*1.945,1.124,.53),V(side*.78,1.111,.562),32);
            return;
        }
        if(file=="mustang") {
            model.Pose();
            if(shot==0)Aim(V(0,.963,.454),V(0,.735,-.437),51);
            if(shot is 1 or 2) {
                float side=shot==1?-1:1;
                model.Pose(door:1,passenger:1);
                var panel=model.Nodes[side<0?"DoorLeft":"DoorRight"].GlobalTransform;
                var center=panel*V(-side*.122,-.045,.662);
                Aim(center+panel.Basis*V(-side*.927,.136,.042),center,46);
            }
            if(shot==3)Aim(V(-.369,.847,-.368),V(-.360,.736,-.539),46);
            if(shot==4)Aim(V(-.184,.692,.025),V(-.019,.662,-.493),42);
            return;
        }
        if(file=="210") {
            if(shot==0)Aim(V(-5.98,1.16,-.752),V(-.665,1.169,-.74),10.5f);
            if(shot==1)Aim(V(-2.87,1.43,1.51),V(-.826,1.013,.642),25);
            if(shot==2)Aim(V(-4,.435,-1.61),V(-.72,.469,-1.56),21);
            if(shot==3)Aim(V(-2.18,1.19,-3.03),V(-.716,.736,-2.321),27);
            if(shot>=4) {
                if(shot==6) {
                    var boosted=BenchBuild.Create(model.Model,model.Car.Engine,3);
                    model.Root.Free();
                    model=new(root,boosted);
                }
                // Inspect the actual installed drive with the radiator removed.
                var motor=model.Motor!;
                foreach(var m in Walk(model.Root).OfType<MeshInstance3D>())
                    if(!motor.IsAncestorOf(m))m.Visible=false;
                model.Show("Radiator",false);
                model.Show("Fan",shot==7);
                model.Show("Utilities",false);
                void Look(Vector3 at,Vector3 to,float fov)=>Aim(motor.ToGlobal(at),motor.ToGlobal(to),fov);
                if(shot==4)Look(V(-.34,.65,-1.15),V(-.118,.539,-.415),31);
                if(shot==5)Look(V(-.447,.626,-.607),V(-.285,.593,-.412),29);
                if(shot==6)Look(V(-.44,.774,-1.31),V(-.09,.644,-.46),39);
                if(shot==7)Look(V(.802,.729,-.86),V(0,.644,-.452),41);
            }
        } else {
            if(shot==0)Aim(V(-2.89,1.77,3.5),V(-.35,1.055,1.41),22);
            if(shot==1)Aim(V(-3.44,.548,.646),V(-.76,.48,-.107),27);
            if(shot==2)Aim(V(-1.69,1.50,2.10),V(-.833,.936,1.912),31);
        }
    }
    void CheckDash()
    {
        // Project the lid seam and lock from both the inspection and driving
        // positions. Keep the right edge away from the crop and the lower HUD.
        void Check(string view,float limit) {
            var size=GetViewport().GetVisibleRect().Size;
            float right=0,bottom=0;
            foreach(var id in new[]{"GloveLeft","GloveRight","GloveLatch"}) {
                var point=model.Nodes[id].GlobalPosition;
                var uv=camera.UnprojectPosition(point)/size;
                right=Math.Max(right,uv.X);bottom=Math.Max(bottom,uv.Y);
                if(camera.IsPositionBehind(point)||uv.X<.03||uv.Y<.065||uv.X>limit||uv.Y>.899) {
                    GD.Print($"CROPPED {file} {view} {id} {uv}");
                    dashFlags++;
                }
            }
            GD.Print($"DASH {file} {view} right {right:F3} bottom {bottom:F3}");
        }
        Aim(model.DashEye,model.DashEye+CarModel.DashDirection,CarModel.DashFov);
        Check("garage",.944f);
        camera.Position=model.Driver+CarModel.RoadEyeOffset;
        camera.Rotation=V(CarModel.RoadPitch,CarModel.RoadYaw,0);
        camera.Fov=CarModel.RoadFov;
        Check("driving",.976f);
        var bulkhead=model.At("Bulkhead");
        var kit=model.Nodes["FirewallParts"];
        float end=float.NegativeInfinity;
        foreach(var mesh in Walk(kit).OfType<MeshInstance3D>()) {
            var bounds=model.Root.GlobalTransform.AffineInverse()*mesh.GlobalTransform*mesh.GetAabb();
            end=Math.Max(end,bounds.End.Z);
        }
        float gap=bulkhead.Z-end;
        GD.Print($"WIRING {file} clearance {gap*1000:F1} mm");
        if(!model.Nodes.ContainsKey("Bulkhead")||!float.IsFinite(end)||gap<.005f) {
            GD.Print($"INTERFERENCE {file} / wiring extends to {end:F3}, firewall at {bulkhead.Z:F3}");
            dashFlags++;
        }
    }
    public override void _Process(double delta)
    {
        if(assemblies!=null) {
            if(assemblies.MoveNext())collisions+=assemblies.Current;
            else {
                assemblies.Dispose();
                assemblies=null;
                SetProcess(false);
                GetTree().Quit(collisions>0?1:0);
            }
            return;
        }
        if(dash) {
            CheckDash();
            model.Root.Free();
            if(++index<ids.Length)Next();
            else {
                GD.Print($"DASH REVIEW {2*ids.Length} cockpit views / {dashFlags} issues");
                GetTree().Quit(dashFlags>0?1:0);
            }
            return;
        }
        if(panels){
            collisions+=PanelReview.Check(model);
            model.Root.Free();
            if(++index<ids.Length)Next();
            else {
                GD.Print($"PANEL REVIEW {ids.Length} cars / {collisions} flagged parts");
                GetTree().Quit(collisions>0?1:0);
            }
            return;
        }
        if(++tick<(index==0&&frame==0?14:4))return;
        tick=0;
        string[] angles=glazing?["vent-l","vent-r","vent-l-open","vent-r-open","screen","lamp-r","lamp-l-open"]:
            windows?["window-l","window-r","window-l-open","window-r-open","backlight"]:pipes!=null?pipes.Shots:details?(file=="rambler"?["quarter-l","quarter-l-open","quarter-r","quarter-r-open"]:file=="mustang"?["dash","card-l","card-r","dials","radio"]:file=="210"?["windshield","quarter","arch","headlight","belt","pulley","blower-belt","fan"]:["sail","rocker","filler"]):
            trim?["stripe","ajar","scoop"]:
            close?["cowl","well","seat"]:
            finish?["doorpaint","tailband","twins"]:
            elevations?["back","face","tails","headon"]:
            seams?["open","passenger","lids"]:
            lamps?["headlamps","running","brakes"]:
            ["front","rear","side","motor","cockpit","wheel","nose"];
        var pic=GetViewport().GetTexture().GetImage();
        var path=ad?$"{folder}/{file}.png":$"{folder}/{file}-{angles[frame]}.png";
        var result=pic.SavePng(path);
        pic.Dispose();
        if(result!=Error.Ok) GD.PushError("Could not save proof "+path);
        frame++;
        double y=model.Model.Height*.0127;
        float fov=(float)(21.8*model.Model.Length*.0254/4.95+2.85);
        if(ad || (!all && !glazing && !windows && !details && !elevations && frame==3) || frame==angles.Length) {
            GD.Print("REVIEWED ",file);
            model.Root.QueueFree();
            if(++index>=ids.Length) {GetTree().Quit();return;}
            Next(); return;
        }
        if(pipes!=null){pipes.Aim(model,camera,frame);return;}
        if(glazing){Glazing(frame);return;}
        if(windows){Window(frame);return;}
        if(details){Detail(frame);return;}
        if(close) {
            var deck=model.Model.Length*.0127;
            if(frame==1) {
                model.Pose(trunk:1);
                Aim(V(-1.22,2.23,deck+1.68),V(0,.739,deck-.61),37);
            } else {
                model.Pose(door:1,passenger:1);
                Aim(V(-2.32,y+.53,model.Driver.Z-.469),V(.046,y+.035,model.Driver.Z+.26),39);
            }
            return;
        }
        if(finish) {
            var c=model.Car;
            model.Root.Free();
            c.Livery=frame==1?3:1;
            model=new(root,c);
            var end=model.Model.Length*.0127;
            if(frame==1)Aim(V(-3.71,1.98,end+2.52),V(0,y,end-.78),fov);
            else Aim(V(-2.42,2.317,-end-3.95),V(0,y,-.582),fov*1.19f);
            return;
        }
        if(elevations) {
            double end=model.Model.Length*.0127;
            if(frame==1)Aim(V(-1.62,1.04,-end-3.82),V(0,y*.945,-end+.24),(float)(y*32));
            else if(frame==2)Aim(V(-1.45,1.14,end+3.85),V(0,y*.956,end-.21),(float)(y*32));
            else Aim(V(0,1.01,-end-4),V(0,y*.986,-end),(float)(y*30.3));
            return;
        }
        if(trim) {
            if(frame==1) {
                model.Pose(door:.29f);
                Aim(V(-4.52,1.49,1.32),V(-.682,y,.005),fov*.93f);
            } else {
                model.Pose();
                Aim(V(-2.57,1.70,-model.Model.Length*.0127-2.04),V(0,model.Belt-.06,model.EngineZ),fov*1.17f);
            }
            return;
        }
        if(seams) {
            if(frame==1) {
                model.Pose(passenger:.53f);
                Aim(V(5.6,1.48,-2.37),V(.22,y,-.119),fov*1.18f);
            } else {
                model.Pose(hood:1,trunk:1);
                Aim(V(-5.89,2.47,3.28),V(0,y+.21,.052),fov*1.27f);
            }
            return;
        }
        if(lamps) {
            Aim(V(0,1.14,model.Model.Length*.0127+4),V(0,y,model.Model.Length*.0127),20);
            model.Animate(0,0,0,0,0,0,0,frame==2,0);
            return;
        }
        if(frame==1) Aim(V(-3.88,1.6,6.22),V(0,y,.354),fov);
        if(frame==2) Aim(V(-18,.93,0),V(0,y,0),(float)(model.Model.Length*.0254*2.105));
        if(frame==3) { model.Pose(1); model.Appearance(null,true); Aim(V(-.33,1.93,model.EngineZ-1.113),V(0,model.Belt-.254,model.EngineZ),37); }
        if(frame==4) { model.Pose(); Aim(model.DashEye,model.DashEye+CarModel.DashDirection,CarModel.DashFov); }
        if(frame==5) Aim(V(-1.79,.43,model.Model.FrontZ-.27),V(-.765,.416,model.Model.FrontZ),47);
        if(frame==6) Aim(V(0,1.16,-6.33),V(0,y,-.85),23);
    }
}
