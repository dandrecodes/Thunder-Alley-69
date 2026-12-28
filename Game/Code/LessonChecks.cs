using Godot;
using Outcome = Bellflower.ClutchLesson.Outcome;

namespace Bellflower;

public partial class Main
{
    void LessonChecks()
    {
        _game.Opened=true;
        _game.Buy(_game.Ads[0]);
        Home();
        var terms=new DriveIn(_game).Quote(0,Route.Boulevard,25);
        int cash=_game.Cash, slips=_game.Slips.Count;
        double wear=Owned[Slot.Clutch].Health, clock=0;
        Step("",()=>CourseBoard(Route.Harbor),20);
        Step("Course",()=>Expect(_screen==Page.Board,"Harbor course board"));
        KeyShot(Key.K,"Offer");
        KeyShot(Key.Escape);
        Step("",()=>{Expect(_lesson==null && _tip==null && _screen==Page.Board,"Cancel lesson");Propose(terms);});
        Step("Entry",()=>{clock=_game.ClockSeconds;Expect(_event==terms,"Hold street offer");});
        KeyShot(Key.K);
        Click("Start lesson","Stage",20);
        Hold(Key.W,12);
        Step("",()=>Expect(!_race!.IsStaged,"Wait for clutch"));
        Hold(Key.Shift);
        Until("lesson tree",()=>_race!.Clock>1.6);
        Step("Tree");
        Lift(Key.Shift);Lift(Key.W);
        Until("red light feedback",()=>_screen==Page.Pause);
        Step("Foul",()=>Expect(_lesson!.Result==Outcome.RedLight,"Red light"));
        KeyShot(Key.Enter,"Retry",18);
        Hold(Key.Shift);Hold(Key.W);
        Until("green",()=>_race!.Timer>.12);
        Step("Green");
        Lift(Key.Shift);
        Until("guided shift point",()=>_lesson!.AtMark,6000);
        double rpm=0;
        Step("Mark",()=>rpm=_race!.Player.Rpm,25);
        Step("",()=>Expect(_race!.Player.Rpm==rpm,"Hold shift point"));
        Hold(Key.Shift);
        Step("Clutch");
        Stroke(Key.E);
        Step("Second",()=>Expect(_race!.Player.Gear==2,"Second gear"));
        Lift(Key.Shift);Lift(Key.W);
        Until("shift feedback",()=>_screen==Page.Pause);
        Step("Clean",()=>Expect(_lesson!.Result==Outcome.Clean,"Clean shift"));
        KeyShot(Key.Enter,"RealTime",20);
        Step("",()=>Expect(!_lesson!.Guided,"Unguided retry"));
        Stroke(Key.Escape);
        Step("Pause",()=>Expect(_screen==Page.Pause,"Pause lesson"));
        Stroke(Key.Q);
        Until("return to original offer",()=>_screen==Page.Entry);
        Step("Return",()=>{
            Expect(_event==terms&&_event.Stake==25&&_event.Route==Route.Boulevard&&_lesson==null,"Keep race terms");
            Expect(_game.Cash==cash&&_game.ClockSeconds==clock&&_game.Slips.Count==slips&&Owned[Slot.Clutch].Health==wear,"No career cost");
            Expect(Options.Shifts==ShiftMode.Assisted && Options.LaunchAssist,"Keep assists");
            GD.Print("TEST Guided clutch, red light, clean shift, retry, pause and preserved race offer");
        });
        Step("",()=>{
            var trial=_game.Solo(Route.Harbor,true);
            _event=trial;
            _race=_game.Start(trial);
            _race.Stage();
            for(int i=0;i<8000&&!_race.PlayerDone;i++)_race.Tick(new(1),ShiftMode.Assisted,false,false);
            EndRun();
        });
        Step("Slip");
        KeyShot(Key.K);
        Click("Start lesson",wait:20);
        Stroke(Key.Escape);Stroke(Key.Q);
        Until("original slip",()=>_screen==Page.Finish);
        Step("Slip-Return",()=>Expect(_lesson==null&&_lastSlip!.Valid&&_game.Slips.Count==slips,"Practice slip preserved"));
        Step("",()=>{
            Owned.Fitted[Slot.Gearbox]=Part.Create(Owned.Shop(Slot.Gearbox).Single(p=>p.Key=="A"));
            Owned.Fitted[Slot.Clutch]=Part.Create(Owned.Shop(Slot.Clutch).Single(p=>p.Key=="fluid"));
            CourseBoard(Route.Harbor);
        },20);
        KeyShot(Key.K,"Loaner-Offer");
        Click("Start lesson",wait:15);
        void Clutch(bool down)=>Step("",()=>Input.ParseInputEvent(new InputEventJoypadButton{Device=PadId,ButtonIndex=JoyButton.X,Pressed=down}),5);
        Hold(Key.W);
        Clutch(true);
        Until("loaner green",()=>_race!.Timer>.12);
        Clutch(false);
        Until("loaner shift point",()=>_lesson!.AtMark,6000);
        Clutch(true);
        Step("Pad-Shift",()=>Expect(_lesson!.Loaner&&_pad&&_lesson.ClutchDown,"Controller clutch"));
        PadPress(JoyButton.RightShoulder);
        Clutch(false);Lift(Key.W);
        Until("controller result",()=>_screen==Page.Pause);
        Step("",()=>Expect(_lesson!.Result==Outcome.Clean,"Pad shift"));
        Stroke(Key.Q);
        Until("return to Harbor",()=>_screen==Page.Board);
        Step("",()=>Expect(Owned.Auto && _lesson==null && _game.Cars.Count==1,"Keep automatic"));
    }
}
