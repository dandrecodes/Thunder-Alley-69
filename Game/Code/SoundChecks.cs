using Godot;
namespace Bellflower;

public partial class Main
{
    void SoundChecks()
    {
        var heard=new List<Cue>();
        var cues=Enum.GetValues<Cue>();
        _sounds.Played+=cue=>{
            if(_sounds.Playing(cue))heard.Add(cue);
        };
        Step("",()=>{
            Expect(_sounds.Count==cues.Length,"Missing WAV files in Sounds");
            var door=GetNode<AudioStreamPlayer>(nameof(Cue.CarDoorClose));
            GD.Print($"TEST CarDoorClose.wav {door.Stream.GetLength():F3} s");
            Options.Volume=0;ApplyOptions();
            _sounds.Play(Cue.CarDoorOpen);
            Expect(!cues.Any(_sounds.Playing),"Muted effects still playing");
            Options.Volume=65;ApplyOptions();
        });
        KeyShot(Key.Enter);
        KeyShot(Key.E,"",12);
        KeyShot(Key.E,"",16);
        foreach(var key in new[]{Key.D,Key.D,Key.L,Key.L,Key.E,Key.E,Key.T,Key.A,Key.Escape})
            KeyShot(key);
        KeyShot(Key.B);
        KeyShot(Key.S);
        Click("Intake/SBC/four");
        KeyShot(Key.E);
        for(int i=0;i<8;i++)KeyShot(Key.E,"",3);
        KeyShot(Key.Escape);
        Step("",()=>Market(Source.Yard));
        KeyShot(Key.W,wait:9);
        float aisle=0;
        Step("",()=>{
            _yard!.Look(_yard.Yaw,0);
            Expect(!_sounds.Playing(Cue.NeonBuzzLoop),"Quiet at the gate");
        });
        Hold(Key.W);
        Until("both boots on gravel",()=>heard.Contains(Cue.YardStepLeft)&&heard.Contains(Cue.YardStepRight),400);
        Until("pass the middle bays",()=>_yard!.Feet.Y<.2f);
        Lift(Key.W,12);
        Step("",()=>{
            var buzz=GetNode<AudioStreamPlayer3D>(nameof(Cue.NeonBuzzLoop));
            Expect(_sounds.Playing(Cue.NeonBuzzLoop)&&buzz.GlobalPosition.IsEqualApprox(_yard!.Neon.Transformer),
                "The buzz comes from the sign");
            aisle=buzz.VolumeDb;
        });
        Hold(Key.W);
        Until("reach the counter",()=>_yard!.AtCounter);
        Lift(Key.W,12);
        Step("",()=>{
            var near=GetNode<AudioStreamPlayer3D>(nameof(Cue.NeonBuzzLoop)).VolumeDb;
            GD.Print($"TEST Neon at gate silent, aisle {aisle:F1} dB, counter {near:F1} dB");
            Expect(near>aisle+8&&near< -20,"Quiet buzz grows toward the counter");
            Expect(heard.Count(c=>c==Cue.NeonBuzzLoop)==1,"The hum loops without restarting");
            Options.Volume=0;ApplyOptions();
            Expect(!_sounds.Playing(Cue.NeonBuzzLoop),"Effects mute stops the hum");
        });
        Step("",()=>{Options.Volume=65;ApplyOptions();});
        Step("",()=>Expect(_sounds.Playing(Cue.NeonBuzzLoop),"Restoring effects brings back the hum"));
        KeyShot(Key.F2);
        Step("",()=>Expect(_radioOpen&&!_sounds.Playing(Cue.NeonBuzzLoop),"Radio pauses the sign"));
        KeyShot(Key.Escape);
        Step("",()=>Expect(_sounds.Playing(Cue.NeonBuzzLoop),"Sign resumes after the radio"));
        KeyShot(Key.Escape);
        Step("",()=>{
            Expect(_yard==null&&!_sounds.Playing(Cue.NeonBuzzLoop),"No hum after leaving the yard");
            Options.Weather=2;
            _event=_game.Solo(Route.Harbor,true);
            StartRun();
        },22);
        for(int i=0;i<6;i++) {
            double clock=1.01+i*.5;
            Step("",()=>AdvanceTo(clock),5);
        }
        Step("",()=>{
            AdvanceTo(5);
            _race!.Player.Spin=.3;
            _race.Player.BadShifts++;
            _race.Player.Contact(1);
        });
        Step("",()=>{
            Expect(_sounds.Playing(Cue.RainLoop)&&_sounds.Playing(Cue.RoadNoiseLoop),"Race loops");
            PauseRun();
        });
        Step("",()=>{
            Expect(!_sounds.Playing(Cue.RainLoop)&&!_sounds.Playing(Cue.RoadNoiseLoop),"Paused loops");
            ResumeRun();AdvanceTo(12);
        });
        Step("",()=>AdvanceTo(60));
        Step("",()=>{
            GD.Print("TEST Effects ",string.Join(", ",heard.Distinct()));
            Expect(heard.Count(c=>c==Cue.CountdownLightClick)==5,"Amber light timing");
            foreach(var cue in new[]{Cue.GreenLightBeep,Cue.FinishFlag,Cue.BarrierScrape,Cue.MissedShiftGrind})
                Expect(heard.Count(c=>c==cue)==1,"Expected one "+cue);
            Expect(cues.All(heard.Contains),"Missing effects "+string.Join(", ",cues.Except(heard)));
            GD.Print($"TEST {cues.Length} sound effects played, including mute and pause checks");
        });
    }
}
