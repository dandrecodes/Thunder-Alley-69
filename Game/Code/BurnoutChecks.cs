using Godot;
namespace Bellflower;

public partial class Main
{
    void BurnoutChecks()
    {
        _scriptedRun=false;
        _game.Opened=true;
        Options.TravelCinematics=false;
        Options.AdaptiveResolution=false;
        Options.Quality=_args.Contains("--low")?0:_args.Contains("--ultra")?2:1;
        ApplyOptions();
        var id=_args.FirstOrDefault(Catalogue.Models.ContainsKey)??"charger";
        var car=Car.Create(Catalogue.Models[id]);
        _game.Cars.Add(car);_game.ActiveId=car.Id;
        car.Patina=.09;
        if(id=="charger")car.Finish=car.Roof="c13a19";
        Home();
        Step("",wait:10);
        KeyShot(Key.M);
        KeyShot(Key.Key1,"01-Board",20);
        KeyShot(Key.B,"02-Entry",12);
        Step("",()=>Expect(_screen==Page.Entry && _event.Kind==RaceKind.Burnout,"Burnout entry"));
        if(_args.Contains("--sunset"))KeyShot(Key.L);
        KeyShot(Key.Enter,"03-Apron",32);
        Until("paired burnout",()=>_screen==Page.Run && _race!.Preparing);
        Hold(Key.W);
        Until("wheelspin",()=>_race!.Player.Approach>.95);
        Step("04-Smoke",wait:2);
        Until("warm tires",()=>_race!.Player.TireHeat>=.84);
        Step("05-Lift",()=>Expect(_race!.Clock==0 && _race.Other!.TireHeat>0,"Separate clock and rival burnout"),3);
        Lift(Key.W);
        Until("coast",()=>_race!.Player.Approach>3.25);
        Step("06-Roll",()=>Expect(_race!.Player.Lifted,"Lift to stage"),2);
        Stroke(Key.Escape);
        double stopped=0;
        Step("",()=>{Expect(_screen==Page.Pause,"Pause");stopped=_race!.Player.Approach;});
        Step("",()=>Expect(stopped==_race!.Player.Approach,"Paused approach"));
        Stroke(Key.Escape);
        Stroke(Key.C);
        Step("06-Cockpit",()=>Expect(_track!.Cabin,"Burnout cockpit"),6);
        Stroke(Key.C);
        Hold(Key.W);
        Until("staging",()=>_race!.Clock>.08);
        Step("07-Staged",()=>Expect(_race!.Player.Position==0 && _race.Other!.Position==0 && !_race.Player.Started,"Standing start"),4);
        Until("green",()=>_race!.Player.Started);
        Step("08-Green",()=>Expect(!_race!.Player.Red && _race.Player.LaunchGrip>1,"Warm launch"),6);
        Step("",()=>{_scriptedRun=true;AdvanceTo(70);},1);
        Lift(Key.W);
        Until("time slip",()=>_screen==Page.Finish);
        Step("09-Slip",()=>{
            var slip=_store.Load()!.Slips[0];
            Expect(slip.Kind==RaceKind.Burnout && slip.Valid && slip.BurnoutHeat is >=Drive.Warm and <=Drive.Hot,"Burnout result");
            GD.Print($"TEST Burnout {id} / heat {slip.BurnoutHeat:F3} vs {slip.TheirBurnoutHeat:F3} / ET {slip.ET:F3} vs {slip.TheirTime:F3}");
        });
        KeyShot(Key.E,"10-Rematch",18);
        Step("",()=>Expect(_screen==Page.Entry && _event.Kind==RaceKind.Burnout,"Burnout rematch"));
        KeyShot(Key.Escape);
        Step("",()=>Expect(_screen==Page.Board,"Leave rematch on Harbor board"));
    }
}
