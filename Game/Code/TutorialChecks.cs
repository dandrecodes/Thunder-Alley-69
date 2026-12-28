using Godot;

namespace Bellflower;

public partial class Main
{
    // Runs against a dedicated preview save and preference file.
    void TutorialChecks()
    {
        _scriptedRun=false;
        void See(string id,string suffix="") => Step("Tip-"+id+suffix,()=>{
            Expect(_tip?.Id==id,$"Expected {id}, saw {_tip?.Id??"no tip"}");
            Expect(_buttons.Count==2 && _turn==null && _shortcuts.Count==0 && !CanOrbit,"Only tutorial controls active");
        },4);
        void Read(string id) {See(id);KeyShot(Key.Enter);}
        void Clear(Page screen) => Step("",()=>Expect(_tip==null&&_screen==screen,"Expected "+screen+" without a tip"),3);
        Step("Title",wait:14);
        KeyShot(Key.Enter);
        See("first-car");
        KeyShot(Key.E);
        KeyShot(Key.F2);
        KeyShot(Key.Pagedown);
        Step("",()=>Expect(!_radioOpen&&_sheet==0&&_screen==Page.Ledger&&_tip?.Id=="first-car","No input behind tutorial"));
        PadPress(JoyButton.A);
        Clear(Page.Ledger);
        KeyShot(Key.Escape);
        KeyShot(Key.Enter);
        Clear(Page.Ledger);
        KeyShot(Key.E);
        See("seller");
        KeyShot(Key.Escape);
        Clear(Page.Seller);
        KeyShot(Key.I);
        KeyShot(Key.O);
        Read("price");
        KeyShot(Key.E);
        See("garage");
        int stoppedAt=0;
        Step("",()=>stoppedAt=_game.ClockSeconds,105);
        Step("",()=>Expect(_game.ClockSeconds==stoppedAt,"Garage clock paused while reading"));
        KeyShot(Key.Enter);
        Step("",()=>{
            var loaded=_store.Load();
            Expect(loaded!=null&&loaded.SeenTips.SetEquals(_game.SeenTips)&&loaded.Active?.Id==Owned.Id,"Save and restore tutorial progress");
            _game=loaded!;
            Home();
        });
        Clear(Page.Garage);
        KeyShot(Key.Y);
        Read("clock");
        KeyShot(Key.Escape);
        KeyShot(Key.F2);
        Read("radio");
        KeyShot(Key.Escape);
        Clear(Page.Garage);
        KeyShot(Key.B);
        Read("bench");
        KeyShot(Key.S);
        Read("parts");
        KeyShot(Key.Escape);
        Clear(Page.Bench);
        KeyShot(Key.T);
        Read("tune");
        KeyShot(Key.Escape);
        KeyShot(Key.V);
        Read("wall");
        KeyShot(Key.D);
        Read("service-wall");
        KeyShot(Key.D);
        Read("rack");
        KeyShot(Key.Escape);
        KeyShot(Key.M);
        Read("map");
        KeyShot(Key.Key1);
        Read("course");
        KeyShot(Key.P);
        Read("practice");
        KeyShot(Key.S);KeyShot(Key.S);
        See("clutch-lesson");
        Click("Maybe later");
        KeyShot(Key.S);
        Step("",()=>Expect(_tutorials&&Options.Shifts==ShiftMode.Assisted&&_tip==null,"Decline coaching without disabling tips"));
        KeyShot(Key.H,"Entry-Manual-Launch");
        Step("",()=>Expect(!Options.LaunchAssist && Options.Shifts==ShiftMode.Assisted,"Manual launch with assisted shifts"));
        KeyShot(Key.H);
        KeyShot(Key.Enter);
        See("launch");
        Hold(Key.W,18);
        Lift(Key.W);
        Step("",()=>Expect(_race is {IsStaged:false,Clock:0}&&Input.MouseMode==Input.MouseModeEnum.Visible,"No staging under tutorial"));
        PadPress(JoyButton.A);
        Clear(Page.Run);
        Step("",()=>Expect(Input.MouseMode==Input.MouseModeEnum.Hidden,"Restore driving cursor"));
        Hold(Key.W,12);
        Until("launch after tip",()=>_race!.IsStaged&&_race.Clock>.1,100);
        Lift(Key.W);
        KeyShot(Key.Escape);
        Read("pause");
        KeyShot(Key.Q);
        Clear(Page.Board);
        KeyShot(Key.Escape);
        KeyShot(Key.G);
        Clear(Page.Garage);
        KeyShot(Key.P);
        See("paint");
        Click("I know what to do");
        Clear(Page.Paint);
        Step("",()=>{
            using var settings=new ConfigFile();
            Expect(!_tutorials&&settings.Load(TutorialFile)==Error.Ok&&!settings.GetValue("guide","enabled",true).AsBool(),"Tutorial opt-out stored");
        });
        KeyShot(Key.Escape);
        KeyShot(Key.F);
        Clear(Page.Fleet);
        Step("",Title);
        KeyShot(Key.O,"Settings-Off");
        Click("Launch assist","Settings-Launch");
        Step("",()=>Expect(!Options.LaunchAssist && Options.Shifts==ShiftMode.Assisted,"Launch assist independent of shifts"));
        Click("Launch assist");
        Click("Tutorials","Settings-On");
        Step("",()=>Expect(_tutorials,"Settings enabled tutorials"));
        KeyShot(Key.Enter);
        KeyShot(Key.Enter);
        Clear(Page.Garage);
        KeyShot(Key.F);
        Read("fleet");
        Step("",Title);
        KeyShot(Key.O);
        Click("Replay tips");
        KeyShot(Key.Enter);
        KeyShot(Key.Enter);
        See("garage","-replay");
        PadPress(JoyButton.DpadLeft);
        PadPress(JoyButton.A);
        Step("",()=>{
            Expect(!_tutorials&&_tip==null,"Gamepad opt-out");
            SetTutorials(true);
        });
        Step("",Title);
        KeyShot(Key.N);
        Click("Start over");
        See("first-car","-restart");
        KeyShot(Key.Enter);
        Step("",()=>{
            Expect(_game.SeenTips.SetEquals(["first-car"]),"New career has its own progress");
            GD.Print("TEST Tutorial progression, input isolation, clock, launch safety, save, disable, replay and new career passed");
        });
    }
}
