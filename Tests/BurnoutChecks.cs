using Bellflower;

static class BurnoutChecks
{
    public static void Run(Action<bool,string> check)
    {
        var strip=Course.Get(Route.Harbor);
        double earliest=10,latest=0;
        foreach(var model in Catalogue.Models.Values) {
            var car=Car.Create(model);
            foreach(bool slick in new[]{false,true}) {
                if(slick)car.Fitted[Slot.Tires]=Part.Create(car.Shop(Slot.Tires).Single(t=>t.Key=="slick"));
                var driver=new Drive(car,strip,0,false);
                driver.BeginBurnout();
                while(driver.Rolling && driver.TireHeat<Drive.Warm)driver.RollBurnout(1,Race.Step);
                earliest=Math.Min(earliest,driver.Approach);
                latest=Math.Max(latest,driver.Approach);
                check(driver.TireHeat>=Drive.Warm && !driver.Lifted,"Warm up "+model.Id+" slicks="+slick);
                while(driver.Rolling)driver.RollBurnout(0,Race.Step);
                check(driver.LaunchGrip>1 && driver.WheelTurn>driver.FrontWheelTurn &&
                    driver.Position==0 && driver.Speed==0 && driver.Spin==0,"Stage "+model.Id);
            }
        }
        Career NewCareer() {
            var game=Career.New(14);
            var car=Car.Create(Catalogue.Models["charger"]);
            game.Cars.Add(car);
            game.ActiveId=car.Id;
            return game;
        }
        var regular=NewCareer();
        check(!regular.Start(regular.Enter(0)).Preparing && regular.Enter(8).Bracket,"Existing starts");
        check(regular.Blocked(new(){Kind=RaceKind.Burnout,Route=Route.Bluff,Opponent=1})!="","Strip only");
        for(int driver=0;driver<12;driver++) {
            var entry=regular.Burnout(driver);
            check(entry.Kind==RaceKind.Burnout && !entry.Ladder && !entry.Bracket && entry.Dial==0
                && entry.RivalDial==0 && entry.Stake>0 && entry.Prize>0,"Heads-up stakes");
        }
        (Slip Slip,double Grip,double Wear) RunPass(double target,bool jump=false) {
            var game=NewCareer();
            var e=game.Burnout(0);
            var race=game.Start(e);
            var p=race.Player;
            double wear=p.Car[Slot.Tires].Wear;
            race.Tick(new(1),ShiftMode.Assisted,false,false);
            check(p.Position==-Drive.RunUp && p.Approach==0,"Wait for input");
            race.Stage();
            for(int i=0;i<900 && race.Preparing;i++)
                race.Tick(new(p.TireHeat<target?1:0),ShiftMode.Assisted,false,true);
            check(!race.Preparing && race.Clock==0 && p.Position==0 && p.Elapsed==0 &&
                !p.Started && p.SpinSeconds==0 && race.Other is {Position:0,TireHeat:>0},"Separate timing");
            double grip=p.LaunchGrip;
            wear=p.Car[Slot.Tires].Wear-wear;
            for(int i=0;i<7200&&!race.PlayerDone;i++)race.Tick(new(1),ShiftMode.Assisted,false,jump&&i<45);
            check(p.Finished && p.LaunchGrip==1,"Grip fades after launch");
            int cash=game.Cash, time=game.Minutes;
            var slip=game.Complete(race);
            check(slip.Valid!=jump && slip.Won!=jump && game.Cash==cash+(jump?-e.Stake:e.Prize) &&
                game.Minutes==time+15 && game.Standings.Sum()==0 && slip.BurnoutHeat==p.TireHeat &&
                slip.TheirBurnoutHeat==race.Other!.TireHeat,"Red light, stakes and slip");
            return (slip,grip,wear);
        }
        var cold=RunPass(.1); var warm=RunPass(.91); var hot=RunPass(10);
        RunPass(.93,true);
        check(cold.Grip<warm.Grip && hot.Grip<1 && warm.Wear<hot.Wear && cold.Wear<warm.Wear,
            "Temperature and wear");
        check(warm.Slip.Sixty<cold.Slip.Sixty && warm.Slip.Sixty<hot.Slip.Sixty,"60-foot effect");
        var quit=NewCareer();
        var run=quit.Start(quit.Burnout(8));
        run.Stage();
        for(int i=0;i<140;i++)run.Tick(new(1),ShiftMode.Assisted,false,false);
        run.Abandon();
        check(quit.Complete(run).Change==-run.Event.Stake && quit.Races==1,"Withdrawal during burnout");
        Console.WriteLine($"Burnout / street and slicks warm in {earliest:F2}–{latest:F2}s / Charger 60 ft cold {cold.Slip.Sixty:F3}, warm {warm.Slip.Sixty:F3}, hot {hot.Slip.Sixty:F3}");
    }
}
