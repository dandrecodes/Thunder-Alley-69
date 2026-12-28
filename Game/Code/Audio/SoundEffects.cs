using Godot;
using System.IO;
using static Bellflower.Shop;

namespace Bellflower;

// Each name is also a public filename in the loose Sounds folder.
internal enum Cue
{
    MenuButtonClick, NewspaperPageTurn, CashRegisterBell, TuningKnobClick,
    SocketWrenchRatchet, MetalPartClunk, CarDoorOpen, CarDoorClose,
    HoodLatchOpen, HoodSlam, TrunkLatchOpen, TrunkSlam,
    CountdownLightClick, GreenLightBeep, GearShift, MissedShiftGrind,
    TireSqueal, BarrierScrape, FinishFlag, RainLoop, RoadNoiseLoop, YardStepLeft, YardStepRight,
    NeonBuzzLoop
}

internal sealed class SoundEffects
{
    readonly Dictionary<Cue,AudioStreamPlayer> _players=[];
    readonly AudioStreamPlayer3D? _buzz;
    int _volume;
    public int Count=>_players.Count+(_buzz==null?0:1);
    public int Plays {get;private set;}
    public event Action<Cue>? Played;

    public SoundEffects(Node parent)
    {
        var folder=OS.HasFeature("editor")?ProjectSettings.GlobalizePath("res://../Sounds"):
            Path.Combine(Path.GetDirectoryName(OS.GetExecutablePath())!,"Sounds");
        foreach(var cue in Enum.GetValues<Cue>()) {
            var file=Path.Combine(folder,cue+".wav");
            if(!File.Exists(file))continue;
            var clip=AudioStreamWav.LoadFromFile(file);
            if(clip==null||clip.GetLength()<=0) {
                GD.PushWarning($"Skipping unreadable sound {file}");
                continue;
            }
            // Library samples can carry loop markers even on single impacts.
            if(cue is Cue.RainLoop or Cue.RoadNoiseLoop or Cue.NeonBuzzLoop) {
                clip.LoopMode=AudioStreamWav.LoopModeEnum.Forward;
                clip.LoopBegin=0;
                clip.LoopEnd=(int)Math.Round(clip.GetLength()*clip.MixRate);
            } else clip.LoopMode=AudioStreamWav.LoopModeEnum.Disabled;
            if(cue==Cue.NeonBuzzLoop) {
                // The yard sets the audible range. Let Godot pan the source
                // as the listener turns without applying distance twice.
                _buzz=parent.Add(new AudioStreamPlayer3D {
                    Name=cue.ToString(),Stream=clip,PanningStrength=.74f,
                    AttenuationModel=AudioStreamPlayer3D.AttenuationModelEnum.Disabled
                });
            } else _players[cue]=parent.Add(new AudioStreamPlayer{Name=cue.ToString(),Stream=clip});
        }
    }

    public void SetVolume(int volume)
    {
        _volume=volume;
        if(volume==0)StopBuzz();
        foreach(var (cue,player) in _players) {
            if(volume==0)player.Stop();
            float gain=cue switch {
                Cue.MenuButtonClick=>-19,
                Cue.TuningKnobClick or Cue.CountdownLightClick=>-12,
                Cue.NewspaperPageTurn or Cue.CashRegisterBell=>-11,
                Cue.GreenLightBeep or Cue.TireSqueal or Cue.MissedShiftGrind=>-13,
                Cue.RainLoop or Cue.RoadNoiseLoop=>-18,
                Cue.YardStepLeft or Cue.YardStepRight=>-13,
                _=>-7
            };
            player.VolumeDb=volume==0?-80:Mathf.LinearToDb(volume*.01f)+gain;
        }
    }

    public void Impact(double strength)
    {
        if(_volume==0||!_players.TryGetValue(Cue.BarrierScrape,out var player))return;
        float hit=(float)Math.Clamp(strength,0,1);
        player.VolumeDb=Mathf.LinearToDb(_volume*.01f)-16+9*hit;
        player.PitchScale=1.12f-.31f*hit;
        Play(Cue.BarrierScrape);
    }

    public void Play(Cue cue)
    {
        if(_volume==0||!_players.TryGetValue(cue,out var player))return;
        player.Play();
        Plays++;
        Played?.Invoke(cue);
    }

    public void Loop(Cue cue,float level)
    {
        if(!_players.TryGetValue(cue,out var player))return;
        if(_volume==0||level<=0) {
            if(player.Playing)player.Stop();
            return;
        }
        player.VolumeDb=Mathf.LinearToDb(level*_volume*.01f)-18;
        if(!player.Playing)Play(cue);
    }

    public void NeonBuzz(Vector3 position,float level)
    {
        if(_buzz==null)return;
        if(_volume==0||level<=.001f) {StopBuzz();return;}
        _buzz.GlobalPosition=position;
        _buzz.VolumeDb=Mathf.LinearToDb(level*_volume*.01f)-21;
        if(_buzz.Playing)return;
        _buzz.Play();
        Plays++;
        Played?.Invoke(Cue.NeonBuzzLoop);
    }

    public void StopBuzz()
    {
        if(_buzz?.Playing==true)_buzz.Stop();
    }

    public bool Playing(Cue cue)=>cue==Cue.NeonBuzzLoop?_buzz?.Playing==true:
        _players.TryGetValue(cue,out var player)&&player.Playing;
}
