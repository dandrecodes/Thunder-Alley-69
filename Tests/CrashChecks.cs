using System.Text.Json.Nodes;
using Bellflower;
using static Bellflower.ImpactZone;
using static System.Math;

static class CrashChecks
{
    static Car Stock(string id="mustang") => Car.Create(Catalogue.Models[id]);
    static Drive Road(Car? car=null,bool wear=true) => new(car??Stock(),Course.Get(Route.Foundry),0,wear);
    static Drive IntoRail(Car car,int sign,double angle,double speed,bool wear=true)
    {
        var d=Road(car,wear);
        d.Stage(new(.15),1);d.Leave(0);
        d.Position=110;d.Gear=Min(3,d.Setup.Gears.Length);d.Speed=speed;d.Heading=sign*angle;
        d.Side=sign*(d.Track.Width-car.Model.Width*.0127-.17);
        d.Tick(new(.14),Race.Step,ShiftMode.Manual);
        return d;
    }
    static (Drive Back,Drive Ahead) Bump(double speed,double gap=0,double escape=0)
    {
        var a=Road();var b=Road();
        a.Position=60;b.Position=a.Position+(a.Car.Model.Length+b.Car.Model.Length)*.0127*.963;
        a.Side=-gap*.5;b.Side=gap*.5;
        a.Speed=18+speed;b.Speed=18;
        a.Yaw=escape;
        Collisions.Resolve(a,b,true);
        return (a,b);
    }

    public static void Run(Action<bool,string> check)
    {
        foreach(var model in Catalogue.Models.Values) {
            var left=IntoRail(Car.Create(model),-1,.42,26);
            var right=IntoRail(Car.Create(model),1,.42,26);
            check(left.LastZone==LeftFront&&right.LastZone==RightFront&&left.Scrapes==1&&right.Scrapes==1,
                model.Id+" mirror front wall impacts");
            check(Abs(left.Panels[LeftFront]-right.Panels[RightFront])<.002&&right.Panels.Count==1&&
                right.Panels.Fender>.45&&right.Panels.Fender<=1,model.Id+" equal severity without opposite dents");
            check(right.Car[Slot.Wheels].Damage>.04&&right.Car[Slot.Shocks].Damage>.02&&
                right.Car[Slot.Exhaust].Damage==0&&right.Car[Slot.Axle].Damage==0,
                model.Id+" corner loads its wheel and suspension");
            check(right.Speed<25&&right.RoadGrip<right.Setup.CornerGrip&&double.IsFinite(right.Yaw),
                model.Id+" fender rub affects grip and speed");
            var slide=Road(Car.Create(model));
            slide.Side=-4;slide.Speed=27;slide.Heading=.13;slide.Yaw=1.2;
            slide.Contact(6);
            check(slide.LastZone==LeftRear&&slide.Car[Slot.Axle].Damage>0&&slide.Car[Slot.Cooling].Damage==0,
                model.Id+" tail-first slide");
        }
        var wall=IntoRail(Stock(),1,.45,28);
        double metal=wall.Panels[RightFront],wheel=wall.Car[Slot.Wheels].Health;
        wall.Contact(17);
        check(wall.Scrapes==1&&metal==wall.Panels[RightFront]&&wheel==wall.Car[Slot.Wheels].Health,"no repeat for the same impact");
        var glancing=IntoRail(Stock(),1,.02,28);
        check(glancing.LastZone==RightDoor&&glancing.Panels[RightDoor] is >0 and <.2&&glancing.Panels.Price()<10,
            "parallel rub scuffs a door");
        for(int i=0;i<80;i++)glancing.Strike(RightDoor,.65,31);
        check(glancing.Panels[RightDoor]<.2&&glancing.Car.Fitted.Values.All(p=>p.Damage==0),"scrapes alone cannot crush a door");
        glancing.Strike(RightDoor,17,0);
        check(glancing.Panels[RightDoor]==1&&glancing.Car.Fitted.Values.All(p=>p.Damage==0),"door dent spares mechanical parts");
        var low=Road();
        low.Strike(LeftFront,.06,.2);
        check(low.Panels.Count==0&&low.Scrapes==0,"ignore a stationary nudge");
        low.Strike(LeftFront,4,10);
        check(low.Panels[LeftFront]>.2&&low.Panels[LeftFront]<metal,"normal impact severity");
        double loss=low.Panels[LeftFront];
        low.Strike(LeftFront,1,0);
        check(low.Panels[LeftFront]==loss,"lesser scrape cannot fix a dent");
        var (back,ahead)=Bump(21);
        check(back.LastZone==Front&&ahead.LastZone==Rear&&back.Panels.Count==1&&ahead.Panels.Count==1,"rear-end damage on both cars");
        check(back.Car[Slot.Cooling].Damage>.28&&back.Car[Slot.Exhaust].Damage==0&&
            ahead.Car[Slot.Exhaust].Damage>.24&&ahead.Car[Slot.Axle].Damage>0&&ahead.Car[Slot.Cooling].Damage==0,
            "front cooling and rear exhaust");
        check(back.Speed<ahead.Speed&&Abs(back.Speed+ahead.Speed-57)<.001&&
            Abs(back.Yaw)<1e-6&&Abs(ahead.Yaw)<1e-6,"centered collision separates and shares momentum");
        var (corner,quarter)=Bump(18,1.05);
        check(corner.LastZone==RightFront&&quarter.LastZone==LeftRear&&
            Abs(corner.Yaw)>.01&&Abs(quarter.Yaw)>.01,"offset contact turns both cars");
        var (slow,fast)=Bump(-8);
        check(slow.Scrapes==0&&fast.Scrapes==0,"separating cars take no new damage");
        var a=Road();var b=Road();
        a.Speed=b.Speed=30;
        b.Side=1.65;
        check(Collisions.Resolve(a,b,true)&&a.Scrapes==0&&b.Scrapes==0,"same speed has no relative impact");
        a.Speed=33;b.Speed=20;b.Side=1.65;
        check(Collisions.Resolve(a,b,true)&&a.LastZone==RightDoor&&b.LastZone==LeftDoor&&
            a.Panels[RightDoor] is >0 and <.2,"paint exchange on passing cars");
        b.Side=1.65;
        Collisions.Resolve(a,b,false);
        check(a.Scrapes==1&&b.Scrapes==1,"sustained car contact counted once");
        b.Position=23;
        check(!Collisions.Resolve(a,b,true),"separated vehicles");
        var fragile=Road();
        fragile.Car[Slot.Cooling].Wear=.76;
        fragile.Strike(Front,14,0);
        check(fragile.Failed&&!fragile.Car.Running&&fragile.Reason.Contains("collision")&&
            fragile.Car[Slot.Cooling].Health==0,"hard crash can break a worn part");
        var clean=Road(wear:false);var blocked=Road(wear:false);
        blocked.Strike(Front,16,0);
        foreach(var d in new[]{clean,blocked}) {
            d.Leave(0);d.Gear=3;d.Water=94;
            for(int tick=0;tick<400;tick++) {
                d.Speed=25;d.Tick(new(.25),Race.Step,ShiftMode.Manual);
            }
        }
        check(blocked.Water>clean.Water+.5&&blocked.Accel<clean.Accel,"blocked grille affects cooling and drag immediately");
        double Corner(ImpactZone? zone) {
            var d=Road(wear:false);
            if(zone is {} z)d.Strike(z,16,0);
            d.Leave(0);d.Gear=3;
            for(int i=0;i<75;i++) {
                d.Speed=22;
                d.Tick(new(.21),Race.Step,ShiftMode.Manual);
            }
            for(int i=0;i<120;i++) {
                d.Speed=22;
                d.Tick(new(.21,Steer:.87),Race.Step,ShiftMode.Manual);
            }
            check(d.Scrapes==(zone==null?0:1)&&double.IsFinite(d.Yaw),"controlled axle test");
            return d.Heading*180/PI;
        }
        double front=Corner(LeftFront),stock=Corner(null),rear=Corner(LeftRear);
        Console.WriteLine($"Impact test, same turn / front {front:F2} / stock {stock:F2} / rear {rear:F2} degrees");
        check(front<stock-.25&&rear>stock+.25,"front damage pushes wide and rear damage increases rotation");
        var worn=Stock();
        worn[Slot.Wheels].Wear=.9;
        var broken=IntoRail(worn,1,.45,30);
        check(broken.Failed&&broken.Reason.Contains("collision"),"run preserves the collision cause");
        CheckRace(check);
        CheckRepair(check);
        Console.WriteLine("Crash zones passed on "+Catalogue.Models.Count+" cars");
    }

    static Career Game()
    {
        var game=Career.New(14);
        var car=Stock();
        game.Cars.Add(car);
        game.ActiveId=car.Id;
        return game;
    }

    static void CheckRace(Action<bool,string> check)
    {
        var game=Game();
        var car=game.Active!;
        car.Panels.Strike(LeftDoor,.31);
        int cash=game.Cash,clock=game.ClockSeconds;
        var test=game.Start(game.Solo(Route.Foundry,true));
        var d=test.Player;
        d.Strike(Front,17,3);
        d.Finished=true;
        var slip=game.Complete(test);
        check(d.Panels.Count==2&&d.Panels[Front]>.96&&slip.Notes.Contains("Practice"),"show practice hits");
        check(car.Panels.Count==1&&car.Panels[LeftDoor]==.31&&car.Fitted.Values.All(p=>p.Damage==0)&&
            game.Cash==cash&&game.ClockSeconds==clock,"keep prior damage only after practice");
        var race=game.Start(new(){Kind=RaceKind.Street,Opponent=1,Route=Route.Foundry});
        var a=race.Player;var b=race.Other!;
        race.Stage();
        a.Leave(0);b.Leave(0);
        a.Speed=29;b.Speed=9;
        a.Side=b.Side=0;
        a.Position=31;b.Position=31+(a.Car.Model.Length+b.Car.Model.Length)*.0127*.972;
        race.Tick(new(.23),ShiftMode.Manual,false,false);
        check(a.LastZone==Front&&b.LastZone==Rear&&a.Scrapes==1&&b.Scrapes==1,"race contact routed to both drivers");
        check(a.Car.Panels[Front]>.35&&b.Car.Panels[Rear]>.35,"career race hits kept");
        race.Abandon();game.Complete(race);
        check(car.Panels[Front]>.35&&game.Rivals[1].Car.Panels[Rear]>.35,"no free repair on withdrawal");

        var drag=Game().Start(new(){Kind=RaceKind.HeadsUp,Opponent=1,Route=Route.Harbor});
        a=drag.Player;b=drag.Other!;
        drag.Stage();
        a.Leave(0);b.Leave(0);
        a.Speed=35;b.Speed=16;
        a.Side=b.Side=b.Lane;
        a.Position=55;b.Position=55+(a.Car.Model.Length+b.Car.Model.Length)*.0127*.971;
        drag.Tick(new(.2),ShiftMode.Manual,false,false);
        check(a.Red&&a.Reason=="Crossed the centerline"&&a.Panels[Front]>0&&b.Panels[Rear]>0,
            "drag collision preserves the lane violation");
    }

    static void CheckRepair(Action<bool,string> check)
    {
        var game=Game();
        var car=game.Active!;
        var d=Road(car);
        int clean=car.SalePrice;
        d.Strike(RightDoor,7,5);
        var body=car.Panels;
        check(clean-car.SalePrice==body.Price(),"dent reduces resale");
        d.Strike(Rear,12,0);
        double health=car[Slot.Exhaust].Health;
        int quote=body.Price();
        var trial=car.Preview();
        trial.Panels.Straighten(null);
        check(trial.Panels.Count==0&&body.Count==2&&body.Worst==Rear,"preview isolates actual car");
        check(game.Wash()==""&&game.Service()==""&&body.Price()==quote,"wash and service keep dents");
        string savePath=Path.Combine(AppContext.BaseDirectory,"fixtures","crash-"+Guid.NewGuid().ToString("N")+".json");
        var store=new GarageStore(savePath);
        try {
            store.Write(game);
            var restored=store.Load()!.Active!;
            check(restored.Panels.Levels.SequenceEqual(body.Levels)&&restored[Slot.Exhaust].Health==health,"save and restore");
            var legacy=JsonNode.Parse(File.ReadAllText(savePath))!;
            legacy["Cars"]![0]!.AsObject().Remove("Panels");
            File.WriteAllText(savePath,legacy.ToJsonString());
            check(store.Load()?.Active?.Panels.Count==0,"legacy career without panels");
        } finally {
            File.Delete(savePath);File.Delete(store.Backup);
        }
        int time=game.ClockSeconds;
        game.Cash=body.Price(RightDoor);
        check(game.RepairBody(null)!=""&&game.Cash==body.Price(RightDoor)&&game.ClockSeconds==time&&body.Price()==quote,
            "unaffordable quote preserves time and cash");
        check(game.RepairBody(Front)!=""&&game.ClockSeconds==time,"skip intact panel");
        int duration=body.Minutes(RightDoor);
        check(game.RepairBody(RightDoor)==""&&game.Cash==0&&game.ClockSeconds==time+duration*60&&
            body.Count==1&&body.Worst==Rear,"individual panel price and time");
        body.Strike(LeftRear,.34);
        game.Cash=body.Price()+17;time=game.ClockSeconds;duration=body.Minutes();
        check(game.RepairBody(null)==""&&game.Cash==17&&game.ClockSeconds==time+duration*60&&body.Count==0&&
            car[Slot.Exhaust].Health==health,"all panels leave mechanical damage");
        foreach(var values in new[]{new double[7],new double[9],new double[]{0,0,0,0,0,0,0,1.01},
            new double[]{0,0,0,0,0,-.1,0,0},new double[]{double.NaN,0,0,0,0,0,0,0}}) {
            car.Panels=new(){Levels=values};
            bool rejected=false;
            try{GarageStore.Validate(game);}catch(InvalidDataException){rejected=true;}
            check(rejected,"reject invalid crash data");
        }
    }
}
