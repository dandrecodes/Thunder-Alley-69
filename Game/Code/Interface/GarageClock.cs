using Godot;
namespace Bellflower;

public partial class Main
{
    double _clockTick;
    Viewpoint _clockReturn;
    void TickGarageClock(double delta)
    {
        if((_game.Minutes==Career.LastCall && _game.GarageWater==null && !_game.Cars.Any(c=>c.WetSeconds>0)) || (!_qa&&!GetWindow().HasFocus()))return;
        _clockTick+=delta;
        int whole=(int)_clockTick;
        _garage!.ClockFraction=_clockTick-whole;
        if(whole==0)return;
        _clockTick-=whole;
        var before=_game.Minutes;
        _game.TickClock(whole);
        _garage!.SyncTime(_game);
        if(before==_game.Minutes)return;
        if(before<1440&&_game.Minutes>=1440)_garage.ShopHistory(_game);
        Save();
    }
    void OpenClock()
    {
        var bay=_garage!;
        _clockReturn=bay.View;
        bay.Select(Viewpoint.Clock);
        bay.Update(0,true);
        _focus="";ResetBindings();
    }
    void CloseClock()
    {
        var bay=_garage!;
        if(_clockReturn==Viewpoint.Outside)bay.Reset();
        else bay.Select(_clockReturn);
        bay.Update(0,true);
        _focus="";ResetBindings();
    }
    void WaitUntil(int minute)
    {
        if(!_game.SkipTo(minute))return;
        Save();
        Home();
    }
    void DrawClock()
    {
        Fade(R(713,0,887,900),true,0,.88);
        Fill(R(954,33,611,834),Coal,9,12);
        Text(_game.Stamp,997,78,23,Gold,Type,525);
        Text(_game.Time,993,110,79,Cream,Bold,520);
        var now=_game.Minutes;
        bool late=now>=Career.LastCall;
        var status=late?"Last call   /   You can still race until you turn in.":
            now>=1440?"After midnight   /   The morning paper can wait.":
            _game.Period==DayPeriod.Night?"Night   /   The strip is open under the lights.":
            _game.Period==DayPeriod.Sunset?"Sunset   /   The lights are coming on.":
            "The crowd meets at the Orbit at 7:30 PM.";
        Text(status,998,216,23,Faint,Medium,523);
        RuleAt(997,270,523);
        if(now<Career.Sunset) {
            Button(R(996,309,525,61),"Skip to evening     /     6:00 PM",()=>WaitUntil(Career.Sunset),Key.E,true);
        } else {
            Button(R(996,309,525,61),"Visit the Orbit Drive-In",Orbit,Key.O,true);
        }
        if(now<Career.Dark)
            Button(R(996,386,525,61),"Skip to night     /     8:30 PM",()=>WaitUntil(Career.Dark),Key.N);
        else
            Button(R(996,386,525,61),"Choose a course",City,Key.M);
        int rest=late?30:Math.Min(30,Career.LastCall-now);
        Button(R(996,463,525,61),late?"Let the car cool":$"Let the car cool     /     {rest} min",()=>{
            _game.Spend(rest);Save();Home();
        },Key.W);
        if(Owned.Fitted.ContainsKey(Slot.Cooling)) {
            string Temp(int minutes) {
                double water=Drive.StartingWater(Owned,minutes);
                return Options.Metric?$"{water:0} °C":$"{water*1.8+32:0} °F";
            }
            string estimate=Temp(0)==Temp(rest)?"The engine has cooled down.":
                $"Coolant at the line    {Temp(0)} now    /    {Temp(rest)} after a break";
            Text(estimate,998,541,20,Faint,Medium,522);
        }
        RuleAt(997,585,523);
        Button(R(996,609,525,61),"Sleep until 8:00 AM",SleepUntilMorning,Key.R);
        Paragraph("Get the next Ledger and check for buyer calls. Circle any ads you want to keep before you turn in.",998,688,520,22,Faint,Body,3);
        BackButton(CloseClock,_clockReturn==Viewpoint.ToolWall?"Back to the bench":"Back to the car",996,785,525);
    }
}
