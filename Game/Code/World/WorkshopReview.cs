using Godot;
using static Bellflower.Shop;
namespace Bellflower;

public partial class WorkshopReview : Node
{
    Garage space=null!;
    string folder="";
    int shot,tick;
    bool roof; int collisions;
    public override void _Ready()
    {
        var args=OS.GetCmdlineUserArgs();
        string id=args.FirstOrDefault(Catalogue.Models.ContainsKey)??"210";
        var car=id=="210"?Career.New(14).Ads[0].Car!:Car.Create(Catalogue.Models[id]);
        folder=ProjectSettings.GlobalizePath("res://../QA/Workshop");
        System.IO.Directory.CreateDirectory(folder);
        space=new Garage(this,car,args.Contains("--high")?2:1);
        GD.Print("WORKROOM ",car.Model.Title," lights ",Walk(space.Root).OfType<Light3D>().Count()," parts ",Walk(space.Root).OfType<MeshInstance3D>().Count());
        roof=args.Contains("--framing");
        if(roof)collisions=RoofReview.Check(space);
        var driveway=space.Root.Named<Node3D>("Driveway")!;
        var center=driveway.ToGlobal(V(4.61,0,-.282));
        var normal=driveway.GlobalBasis*X;
        float drift=normal.Cross(Z).Length();
        double gap=3.51-Math.Abs(center.X)-Catalogue.Models.Values.Max(m=>m.Width*.0127);
        if(drift>.0001 || gap<.4 || normal.Dot(Z)<0)GD.PushError("Car is not lined up with the driveway.");
        GD.Print("EXIT garage center ",center,"  direction ",normal,"  minimum clearance ",gap);
    }
    public override void _Process(double delta)
    {
        space.Update(delta,true);
        if(roof)RoofReview.Angle(space,shot);
        if(++tick<(shot==0?28:7))return;
        tick=0;
        using var pic=GetViewport().GetTexture().GetImage();
        string file=roof?$"{folder}/Wall-{shot:00}.png":$"{folder}/{space.Car.ModelId}-{shot:00}.png";
        if(pic.SavePng(file)!=Error.Ok)GD.PushError(file);
        GD.Print("WORKSHOP ",shot," fps ",Engine.GetFramesPerSecond()," triangles ",RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame));
        if(roof){
            if(++shot==RoofReview.Count)GetTree().Quit(collisions==0?0:1);
            return;
        }
        switch(++shot) {
            case 1: space.Hood=true;space.Door=true;break;
            case 2: space.Select(Viewpoint.Engine);break;
            case 3: space.Select(Viewpoint.Carburetor,null,true);break;
            case 4: space.Select(Viewpoint.FrontWheel);break;
            case 5: space.Select(Viewpoint.Gearbox);break;
            case 6: space.Select(Viewpoint.RearAxle);break;
            case 7: space.Select(Viewpoint.Exhaust);break;
            case 8: space.Select(Viewpoint.Trunk);break;
            case 9: space.Select(Viewpoint.Cabin);break;
            case 10: space.Reset();space.Yaw=-2.29f;break;
            case 11: space.Yaw=1.61f;break;
            case 12: space.Reset();space.Offset=-.275f;space.Framing=1.24f;break;
            case 13: space.Reset();space.Yaw=-.99f;space.Elevation=-.053f;space.Distance=.845f;break;
            case 14: space.Reset();space.Yaw=-.413f;space.Elevation=.409f;space.Distance=1.214f;break;
            case 15: space.Reset();space.Yaw=-1.812f;space.Elevation=-.038f;space.Distance=1.16f;break;
            case 16: space.Reset();space.Yaw=.03f;space.Distance=1.7f;break;
            case 17: space.Reset();space.Yaw=3.11f;space.Distance=1.36f;break;
            default:GetTree().Quit();break;
        }
    }
}
