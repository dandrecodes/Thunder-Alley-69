using Godot;
namespace Bellflower;

public partial class Main
{
    void WashChecks()
    {
        _game.Opened=true;
        var id=_args.FirstOrDefault(Catalogue.Models.ContainsKey)??"charger";
        var car=Car.Create(Catalogue.Models[id]);
        _game.Cars.Add(car);_game.ActiveId=car.Id;
        car.Patina=id=="210"?.78:.17;
        car.RoadDirt=0;
        Home();
        var bay=_garage!;
        var paint=Finishes(bay.Auto.Body,"CoachPaint").First();
        Vector2 Film()=>paint.GetShaderParameter("road_film").AsVector2();
        Step("01-Clean",()=>Expect(_game.GarageWater==null,"Dry garage before wash"),24);
        Step("02-FirstRace",()=>car.PickUpDirt(402));
        Step("03-Dirty",()=>{
            Expect(Film().X is >.15f and <.2f,"First run film");
            for(int i=0;i<7;i++)car.PickUpDirt(1500);
        });
        KeyShot(Key.W,"04-Offer");
        KeyShot(Key.Escape);
        Step("",()=>Expect(_wash==null && car.RoadDirt>.8,"Cancel keeps dirt"));
        Click("Wash");
        int before=0;
        Step("",()=>before=_game.ClockSeconds,1);
        Click("Wash car","",1);
        if(_args.Contains("--film")) {WashFilm(bay);return;}
        Until("reversing",()=>bay.DrivewayDistance>2);
        Step("05-Reverse",()=>Expect(Film().X>.8,"Leaving dirty"),2);
        Until("off screen",()=>_wash!.Elapsed>=WashTrip.Out);
        Step("06-Away",()=>{
            Expect(!bay.Camera.IsPositionInFrustum(bay.Auto.Root.Position-Vector3.Back*(float)(car.Model.Length*.0127)),"Front bumper clears view");
        },2);
        Until("time jump",()=>car.WetSeconds>0);
        Step("07-Wash",()=>Expect(_game.ClockSeconds==before+1800 && bay.DisplaySeconds==_game.ClockSeconds,"Wash time"),3);
        Until("driving back",()=>bay.DrivewayDistance<2.6);
        Step("08-Return",()=>Expect(Film()==Vector2.Down,"Returning clean and wet"),3);
        Until("parked",()=>_wash==null);
        Step("09-Wet",()=>{
            Expect(bay.Auto.Root.Position==Vector3.Zero && car.RoadDirt==0 && car.WetSeconds>0,"Parked wet");
            var saved=_store.Load()!.Active!;
            Expect(saved.RoadDirt==0&&saved.WetSeconds>0&&saved.Patina==car.Patina,"Saved rinse");
            Expect(_game.GarageWater?.CarId==car.Id,"Wet floor belongs to the returning car");
        },12);
        Node3D Water()=>bay.Root.GetNode<Node3D>("WashWater");
        bool Falling()=>Water().GetChildren().OfType<MeshInstance3D>().Any(m=>m.Mesh is SphereMesh && m.Visible);
        Until("a falling bead",Falling,420);
        Step("09a-Drip",()=>{bay.Yaw=.56f;bay.Elevation=.046f;bay.Distance=.85f;},3);
        Step("09b-Tracks",()=>{
            TickGarageClock(6);
            bay.Yaw=2.68f;bay.Elevation=.47f;bay.Distance=1.19f;
        });
        Step("09c-Spots",()=>{
            Expect(Water().GetChildren().OfType<MeshInstance3D>().Count(m=>m.Mesh is PlaneMesh&&m.Visible)>2,"Water collects on floor");
            bay.Reset();
        });
        Step("10-Drying",()=>TickGarageClock(Car.DrySeconds/2));
        Step("10a-Tracks",()=>{bay.Yaw=2.68f;bay.Elevation=.47f;bay.Distance=1.19f;});
        Step("10b-LastMoisture",()=>{
            Expect(Film().Y is >.30f and <.61f,"Partly dry");
            TickGarageClock(42);
        });
        Step("11-Dry",()=>{
            Expect(Film()==Vector2.Zero&&!Falling()&&Water().Visible,"Tracks outlast drips");
            TickGarageClock(Car.DrySeconds);
            bay.Reset();
        });
        Step("",()=>{Expect(Film()==Vector2.Zero&&_game.GarageWater==null&&!bay.Root.HasNode("WashWater"),"Floor dried");car.RoadDirt=.7;});
        KeyShot(Key.W);
        Step("",()=>before=_game.ClockSeconds,1);
        Click("Wash car","",2);
        Stroke(Key.Space);
        Step("",()=>Expect(_wash==null&&car.RoadDirt==0&&_game.ClockSeconds-before is >=1800 and <=1801&&Water().Visible,"Skip charges time once and leaves tracks"));
        Step("",()=>{Options.TravelCinematics=false;car.RoadDirt=.7;});
        KeyShot(Key.W);
        Click("Wash car");
        Step("",()=>{
            Expect(_wash==null&&car.RoadDirt==0&&bay.DrivewayDistance==0&&Water().Visible,"Travel cinematics off");
            GD.Print("TEST Wash, return, clock, save, drips, tyre tracks, drying, cancel and skip on ",id);
        });
    }

    // Capture the actual return, a sill close-up and accelerated drying.
    // Run with --wash --film and a fixed 30 fps.
    void WashFilm(Garage bay)
    {
        int frame=0;
        void Shot()=>Capture($"Water-{frame++:D4}");
        Until("wash return",()=>_wash!.Elapsed>=WashTrip.Return+.43);
        Until("parking",()=>{Shot();return _wash==null;});
        Step("",()=>{bay.Yaw=.93f;bay.Elevation=.15f;},5);
        Until("wet car",()=>{Shot();return _tick>=38;});
        Until("dripping",()=>{
            var camera=bay.Camera;
            var sill=Shop.V(bay.Car.Model.Width*.0127-.061,.13,bay.Car.Model.FrontZ+.52);
            camera.GlobalPosition=sill+Shop.V(.96,.20,.39);
            camera.Fov=34;
            camera.LookAt(sill+Shop.V(0,0,-.17),Vector3.Up);
            if(_tick>3)Shot();
            return _tick>=124;
        });
        Step("",()=>{bay.Yaw=2.68f;bay.Elevation=.47f;bay.Distance=1.19f;},5);
        Until("dry floor",()=>{
            Shot();
            if(_tick>19)TickGarageClock(1.22);
            return _tick>=125;
        });
    }
}
