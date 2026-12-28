using Godot;
namespace Bellflower;

public partial class Main
{
    Fn? _untilStep;
    delegate bool Fn();
    string _waiting="";
    void Until(string why,Fn ready,int maxFrames=4200)
        =>Step("",()=>{_waiting=why;_untilStep=ready;},maxFrames);
    // Inject events into Godot only. No OS keyboard, mouse or gamepad events are sent.
    static void SendKey(Key key,bool pressed)
        =>Input.ParseInputEvent(new InputEventKey{Pressed=pressed,Keycode=key,PhysicalKeycode=key});
    void Hold(Key key,int frames=2)=>Step("",()=>SendKey(key,true),frames);
    void Lift(Key key,int frames=2)=>Step("",()=>SendKey(key,false),frames);
    void Stroke(Key key){Hold(key);Lift(key);}
    void PadPress(JoyButton key) {
        Step("",()=>Input.ParseInputEvent(new InputEventJoypadButton{ButtonIndex=key,Pressed=true}),3);
        Step("",()=>Input.ParseInputEvent(new InputEventJoypadButton{ButtonIndex=key,Pressed=false}),3);
    }
    void AutomaticChecks()
    {
        _game.Opened=true;_game.Buy(_game.Ads[0]);
        Owned.Fitted[Slot.Gearbox]=Part.Create(Owned.Shop(Slot.Gearbox).Single(p=>p.Key=="R"));
        Owned.Fitted[Slot.Clutch]=Part.Create(Owned.Shop(Slot.Clutch).Single(p=>p.Key=="stall"));
        Options.Shifts=ShiftMode.Clutch;
        Home();
        Step("",()=>Propose(_game.Solo(Route.Harbor,true)),25);
        Until("automatic entry",()=>_screen==Page.Entry);
        KeyShot(Key.H,"Race-Auto");
        Step("",()=>Expect(!Options.LaunchAssist && Options.Shifts==ShiftMode.Clutch,"Automatic preserves shift preference"));
        KeyShot(Key.Enter);
        Until("automatic start",()=>_screen==Page.Run);
        void ButtonA(bool down)=>Step("",()=>Input.ParseInputEvent(new InputEventJoypadButton{Device=PadId,ButtonIndex=JoyButton.A,Pressed=down}),4);
        ButtonA(true);
        Hold(Key.W);
        Until("staging on the button",()=>_race!.IsStaged && _race.LaunchHeld,500);
        Until("green in race automatic",()=>_race!.Timer>.25,4500);
        Step("Auto-Held",()=>Expect(_race!.LaunchHeld&&!_race.Player.Started,"Hold the automatic on the button"));
        ButtonA(false);
        Until("automatic shift",()=>_race!.Player.Gear>=2,3000);
        Step("Auto-Shift",()=>{
            var d=_race!.Player;
            Expect(d.Setup.Automatic && d.Reaction>.25 && d.BadShifts==0,"Automatic shifts with manual start");
            GD.Print($"TEST Automatic gamepad launch, reaction {d.Reaction:F3}, gear {d.Gear}");
        });
        Lift(Key.W);Stroke(Key.Escape);Stroke(Key.Q);
        Until("practice exit",()=>_screen==Page.Orbit);
    }
    void LiveChecks()
    {
        _game.Opened=true;_game.Buy(_game.Ads[0]);
        Home();
        Step("",wait:16);
        int day=_game.Day,money=_game.Cash;
        double start=Owned.Odometer,condition=Owned[Slot.Tires].Health;
        double pause=0;
        Step("",()=>{
            _event=_game.Enter(0,true);Options.Shifts=ShiftMode.Assisted;
            StartRun();
        },24);
        Hold(Key.W);
        Until("the countdown",()=>_race!.IsStaged&&_race.Clock>.76,1100);
        Stroke(Key.C);
        Step("Input-Cockpit",()=>{
            Expect(_track!.Cabin&&_engine.Streaming&&_foe.Streaming,"Cockpit key or audio");
            Expect(Held(Key.W),"Throttle released");
        },5);
        Until("the first shift",()=>_race!.Player.Gear>=2&&_race.Player.Position>88);
        Stroke(Key.Escape);
        Step("Input-Pause",()=>{Expect(_screen==Page.Pause,"Pause");pause=_race!.Clock;},28);
        Step("",()=>Expect(_race!.Clock==pause,"Paused physics advanced"),1);
        PadPress(JoyButton.Start);
        PadPress(JoyButton.Y);
        Step("Input-Running",()=>{
            Expect(_screen==Page.Run&&!_track!.Cabin,"Gamepad resume and chase view");
            Expect(_race!.Player.Gear>1 && _race.Player.Mph>=33,"Shifts with the throttle held");
        },3);
        Until("finish",()=>_race!.Player.Finished,12000);
        Step("Input-Win",()=>{
            var race=_race!;
            Expect(race.Other is {Finished:false},"Rival jumped to the line");
            GD.Print($"TEST Player crossed at {race.Player.Mph:F1} mph ahead by {race.Player.Position-race.Other!.Position:F2} m");
        },2);
        Lift(Key.W);
        Until("the time slip",()=>_screen==Page.Finish);
        Step("Input-Slip",()=>{
            Expect(_lastSlip is {Won:true,ET:>16 and <22,TheirTime:>19},"First race result");
            Expect(_game.Races==1&&_game.Day==day&&_game.Time=="8:45 PM"&&_game.Cash==money+_event.Prize,"Cash and return time");
            Expect(Owned.Odometer>=start+.25-1e-5&&Owned[Slot.Tires].Health<condition,"Car wear");
            Expect(_store.Load()!.Slips.Count==1,"Save after racing");
            GD.Print($"TEST Input via Godot, clutch assist, two gamepad buttons, pause, { _lastSlip!.ET:F3} s at {_lastSlip.MPH:F1} mph, {Owned.Odometer-start:F3} miles");
            day=_game.Day;money=_game.Cash;condition=Owned[Slot.Tires].Health;start=Owned.Odometer;
        });
        // A clutch miss and a successful shift. Steering and brake pressures are sampled on a real bend.
        Step("",()=>{
            Options.Shifts=ShiftMode.Clutch;
            Options.LaunchAssist=false;
            _event=_game.Solo(Route.Boulevard,true);
            StartRun();
        },20);
        Hold(Key.Shift);Hold(Key.W);
        Until("holding the clutch past green",()=>_race!.Timer>.24);
        Step("Input-Launch",()=>Expect(_race!.LaunchHeld&&!_race.Player.Started,"Clutch held at the line"));
        Lift(Key.Shift);
        Until("the boulevard",()=>_race!.Player.Mph>24);
        Step("",()=>Expect(_race!.Player.Reaction>.24&&!_race.Player.Red,"Clutch release reaction"));
        Stroke(Key.E);
        Until("a missed shift",()=>_race!.Player.BadShifts>0&&_race.Player.ShiftTime<=0);
        Hold(Key.Shift);Stroke(Key.E);Lift(Key.Shift);
        Until("a clutch shift",()=>_race!.Player.Gear==2);
        Hold(Key.D);
        Until("steer right",()=>_race!.Player.Side>.33);
        Lift(Key.D);
        double mph=0;
        Step("Input-Right",()=>{mph=_race!.Player.Mph;Expect(_race.Player.Steer>0||_race.Player.Heading>0,"Right turn");},3);
        Lift(Key.W);Hold(Key.S);
        Until("braking",()=>_race!.Player.Mph<mph-4&&_race.Player.Braking>.9);
        Step("Input-Brake",()=>Expect(_race!.Player.BrakeHeat>0,"Braking heat"),6);
        Lift(Key.S);Stroke(Key.Escape);Stroke(Key.Q);
        Until("leaving free practice",()=>_screen==Page.Orbit);
        Step("",()=>{
            Expect(_game.Cash==money&&_game.Day==day&&_game.Races==1,"Practice changed career");
            Expect(Owned.Odometer==start&&Owned[Slot.Tires].Health==condition,"Practice changed wear");
            GD.Print("TEST Manual clutch, missed shift, steering, braking and no practice wear");
            Options.Shifts=ShiftMode.Assisted;
            Options.LaunchAssist=true;
            _event=_game.Enter(8,true);
            StartRun();
        },27);
        Hold(Key.Space);Hold(Key.W);
        Until("staging a manual launch",()=>_race!.Clock>1.2);
        Lift(Key.Space);
        Until("a red light",()=>_race!.Player.Red,120);
        Step("Input-Foul",()=>Expect(_event.Bracket&&_race!.Player.Reason=="Left before green","Bracket foul"));
        Lift(Key.W);Stroke(Key.Escape);Stroke(Key.Q);
        Until("the withdrawal dialog",()=>_dialog!=null,120);
        Step("Input-Withdraw",()=>Expect(_game.Cash==money,"Charged early"));
        // Choosing Cancel must leave the run untouched.
        Stroke(Key.Escape);
        Step("",()=>Expect(_screen==Page.Pause&&_dialog==null,"Withdrawal cancel"));
        Stroke(Key.Q);Stroke(Key.Right);Stroke(Key.Enter);
        Until("the forfeited result",()=>_screen==Page.Finish,120);
        Step("Input-Forfeit",()=>{
            Expect(_game.Races==2&&_game.Cash==money-_event.Stake&&_game.Day==day&&_game.Time=="9:00 PM","Withdrawal payout and time");
            Expect(_store.Load()!.Slips.Count==2,"Forfeit save");
            GD.Print("TEST Bracket, manual launch, early foul, withdrawal, calendar and reload");
        });
        Stroke(Key.G);
        Until("returning to garage",()=>_screen==Page.Garage,130);
    }
}
