using Godot;
using static System.Math;
namespace Bellflower;

public partial class Main
{
    // Use the normal player, cameras, audio, hints and race clock. Drive at
    // fixed intervals so the same maneuver can be reviewed at any frame rate.
    void HandlingChecks()
    {
        _game.Opened=true;
        Options.Weather=_args.Contains("--wet")?2:1;
        Options.Shifts=ShiftMode.Manual;
        Options.Volume=65;
        if(_args.Contains("--film"))Options.AdaptiveResolution=false;
        if(_args.Contains("--ultra"))Options.Quality=2;
        if(_args.Contains("--low"))Options.Quality=0;
        ApplyOptions();
        bool tires=false;
        _sounds.Played+=cue=>{if(cue==Cue.TireSqueal&&_sounds.Playing(cue))tires=true;};
        void Run(string id,Route route,double mph,double position)
        {
            Step("",()=>{
                if(_race!=null)LeaveRoad();
                var car=Car.Create(Catalogue.Models[id]);
                _game.Cars.Add(car);
                _game.ActiveId=car.Id;
                _event=_game.Solo(route,true);
                _event.Light=_args.Contains("--day")?Light.Day:Light.Night;
                Options.Cockpit=false;
                Options.Hints=true;
                StartRun();
            },28);
            Until("practice start",()=>_screen==Page.Run&&_race!=null);
            Step("",()=>{
                var race=_race!;
                var d=race.Player;
                race.Stage();
                while(!d.Started&&race.Clock<10)race.Tick(new(.2),Options.Shifts,false,false);
                Expect(d.Started&&d.Car.Model.Id==id,"Practice car");
                d.Gear=2;
                for(int i=0;i<90;i++) {
                    d.Speed=mph*.44704;
                    race.Tick(new(.16),Options.Shifts,false,false);
                }
                d.Speed=mph*.44704;
                d.Position=position;
                tires=false;
            },26);
        }
        void DriveFor(int ticks,InputState input)
        {
            for(int i=0;i<ticks;i++)_race!.Tick(input,Options.Shifts,false,false);
        }
        void Check(CornerState state)
        {
            var d=_race!.Player;
            GD.Print($"TEST {d.Car.Model.Id} {d.Cornering} front {d.FrontSlide:F2} rear {d.RearSlide:F2} slip {d.BodySlip*180/PI:F1} deg");
            Expect(d.Cornering==state&&_slideHint==state&&_slideUntil>d.Elapsed,"Slide hint");
            Expect(tires&&d.Scrapes==0,"Tire sound before contact");
            Expect(_track!.Cabin==Options.Cockpit,"Handling camera");
        }

        if(_args.Contains("--film")) {
            Run("mustang",Route.Canyon,50,1072-50*.44704);
            FilmTurn(0,300,false,CornerState.Understeer,(d,i)=>i<120?new(.24):
                i<306?new(.23,Steer:1):i<430?new(.03,Steer:.83):d.Driver(.83,Race.Step));
            Run("nova",Route.Foundry,35,34);
            FilmTurn(300,240,false,CornerState.Oversteer,(_,i)=>i<=120?new(.15):
                i<215?new(1,Steer:.72):i<265?new(.05,Steer:-1):new(.32));
            Run("nova",Route.Boulevard,35,26);
            FilmTurn(540,240,true,CornerState.Oversteer,(_,i)=>i<=120?new(.15):
                i<201?new(1,Steer:-1):i<262?new(0,Steer:1):new(.26));
            return;
        }
        Run("mustang",Route.Canyon,55,1076);
        Step("Understeer",()=>DriveFor(127,new(.23,Steer:1)),28);
        Step("Understeer-Cockpit",()=>{Check(CornerState.Understeer);Press(Key.C);},18);
        Step("",()=>{Check(CornerState.Understeer);Expect(_race!.Player.RearSlide<.05,"Rear still grips");});

        Run("nova",Route.Foundry,35,24);
        Step("Oversteer",()=>DriveFor(74,new(1,Steer:.72)),28);
        Step("Oversteer-Cockpit",()=>{Check(CornerState.Oversteer);Press(Key.C);},18);
        Step("Oversteer-NoHints",()=>{
            Check(CornerState.Oversteer);
            Expect(_race!.Player.BodySlip<-.06,"Tail stepped left");
            Press(Key.H);
            Press(Key.C);
        });
        Step("Recovery",()=>{
            Expect(!Options.Hints,"Hide guidance");
            Press(Key.H);
            DriveFor(50,new(.1,Steer:-1));
            DriveFor(190,new(.1));
        },24);
        Step("",()=>{
            var d=_race!.Player;
            Expect(d.Cornering==CornerState.Gripping&&Abs(d.BodySlip)<.01&&Abs(d.Yaw)<.02&&
                Abs(d.Heading)<.025&&d.Scrapes==0&&d.Elapsed>_slideUntil,"Slide recovered");
            Expect(!d.RecordWear&&d.Car.Odometer==0,"Practice wear");
        });

        // Sample Godot's input path at exact tick boundaries. Rendering a
        // screenshot can otherwise stretch a short steering tap by a frame.
        void Sample(int ticks)
        {
            _scriptedRun=false;
            try { for(int i=0;i<ticks;i++)_PhysicsProcess(Race.Step); }
            finally { _scriptedRun=true; }
        }
        void Stick(float x)=>Step("",()=>Input.ParseInputEvent(
            new InputEventJoypadMotion{Device=PadId,Axis=JoyAxis.LeftX,AxisValue=x}),3);
        Run("nova",Route.Foundry,35,45);
        Hold(Key.A); Hold(Key.W);
        Step("Keyboard-Left",()=>Sample(73),24);
        Step("",()=>{
            Check(CornerState.Oversteer);
            Expect(_race!.Player.BodySlip>.07 && !_pad,"Tail stepped right under keyboard power");
        });
        Lift(Key.A); Lift(Key.W); Hold(Key.D);
        Step("Keyboard-Catch",()=>Sample(47),16);
        Lift(Key.D);
        Step("",()=>{
            Sample(202);
            var d=_race!.Player;
            Expect(d.Scrapes==0 && Abs(d.BodySlip)<.02 && Abs(d.Heading)<.035,"Keyboard countersteer");
            GD.Print($"TEST Keyboard slide caught at {d.Mph:F1} mph, lateral travel {d.Side:F2} m");
        });
        Stick(.09f);
        Step("",()=>{Sample(20);Expect(Abs(_race!.Player.Steer)<.06,"Stick center dead zone");});
        Stick(.63f);
        Step("Controller-Turn",()=>{
            Sample(54);
            var d=_race!.Player;
            Expect(_pad && d.Steer is >.4 and <.6 && d.LatG>.21 && d.Cornering==CornerState.Gripping,
                $"Analog steering {d.Steer:F2}, lateral force {d.LatG:F2} g");
            GD.Print($"TEST Gamepad 63% right, steering {d.Steer:F2}, lateral force {d.LatG:F2} g");
        });
        Stick(0);
        KeyShot(Key.Escape);
        KeyShot(Key.H);
        KeyShot(Key.Enter,"Cornering-Guide");
        Step("",()=>Expect(Chapters[_chapter].Name=="Cornering","Cornering chapter"));
    }

    // Capture the actual rendered viewport at 60 fps and sample the engine
    // from the same ticks. Image writes would interrupt real-time playback.
    void FilmTurn(int start,int frames,bool cabin,CornerState goal,Func<Drive,int,InputState> controls)
    {
        const int samples=FiringOrder.SampleRate/60*2;
        var bytes=new byte[frames*samples*2];
        var block=new float[samples];
        FiringOrder? engine=null;
        int tick=0;
        bool seen=false;
        void Sound(Cue cue) {
            if(cue==Cue.TireSqueal)GD.Print($"TEST Tire squeal frame {start+tick/2}");
        }
        Step("",()=>{
            Options.Cockpit=cabin;
            _sounds.Played+=Sound;
            engine=new FiringOrder(EngineProfile.From(_race!.Player.Setup));
        },24);
        for(int i=0;i<frames;i++) {
            int frame=i;
            Step($"Turn-{start+i:0000}",()=>{
                var d=_race!.Player;
                engine!.Render(EngineFrame.From(d,cabin?EngineMic.Cabin:EngineMic.Outside),block);
                var pcm=System.Runtime.InteropServices.MemoryMarshal.Cast<byte,short>(bytes.AsSpan());
                for(int j=0;j<block.Length;j++)pcm[frame*samples+j]=(short)(Clamp(block[j],-1,1)*32767);
                for(int step=0;step<2;step++) {
                    _race.Tick(controls(d,++tick),Options.Shifts,false,false);
                    seen|=d.Cornering==goal;
                }
            },1);
        }
        Step("",()=>{
            engine?.Dispose();
            _sounds.Played-=Sound;
            using var wav=FlybyAudio.Stream(bytes);
            Expect(wav.SaveToWav(System.IO.Path.Combine(_folder,$"Engine-{start}.wav"))==Error.Ok,"Handling audio");
            var d=_race!.Player;
            Expect(seen&&d.Scrapes==0&&d.Cornering==CornerState.Gripping,"Recovered from "+goal);
        });
    }
}
