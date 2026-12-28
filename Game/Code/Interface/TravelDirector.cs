using Godot;
using static Bellflower.Shop;
namespace Bellflower;

public partial class Main
{
    enum Place { Home, Diner, Shop, Yard, Fair, Strip, Boulevard, Bluff, Canyon, Foundry }
    static Place TrackPlace(Route route)=>route switch {
        Route.Harbor=>Place.Strip, Route.Boulevard=>Place.Boulevard, Route.Bluff=>Place.Bluff,
        Route.Canyon=>Place.Canyon, _=>Place.Foundry
    };
    static Backdrop SceneryFor(Place place)=>place switch {
        Place.Home=>Backdrop.Home,Place.Diner or Place.Boulevard=>Backdrop.Neon,
        Place.Bluff=>Backdrop.Pacific,Place.Canyon=>Backdrop.Canyon,
        Place.Strip or Place.Foundry=>Backdrop.Port,_=>Backdrop.Service
    };
    Place _location;
    readonly int[] _takes=new int[Enum.GetValues<Backdrop>().Length];
    TravelDirector? _trip;
    bool _releaseTrip,_arrival;
    double _reveal;
    int _journeys;

    // A board, negotiation or map is only a preview. Commit the venue on StartRun.
    // Remember it across overlays and the results screen, independently of Page.
    bool Depart(Place to,Action arrive,Light? light=null)
    {
        if(_location==to)return false;
        _location=to;
        if(!Options.TravelCinematics||(_qa&&!_args.Contains("--flyby")))return false;
        var set=SceneryFor(to);
        var views=FlybyShot.Angles(set).ToArray();
        var angle=views[_takes[(int)set]++%views.Length];
        _journeys++;
        var shot=new FlybyShot(set,angle,light??_game.CurrentLight,_game.Period);
        BeginTrip(shot,arrive);
        return true;
    }

    void BeginTrip(FlybyShot shot,Action arrive)
    {
        _dragging=false;_pressed="";_toast="";
        ResetBindings();Silence();
        _sounds.Loop(Cue.RainLoop,0);_sounds.Loop(Cue.RoadNoiseLoop,0);
        _trip=new TravelDirector(this,shot,arrive);
        QueueRedraw();
    }
    void AdvanceTrip(double dt)
    {
        var trip=_trip!;
        if(!trip.Tick(dt))return;
        trip.Close();
        _trip=null;
        _arrival=true;
        _releaseTrip=true;
        Transition("",trip.Arrive);
    }

    sealed class TravelDirector
    {
        readonly Main _main;
        readonly FlybyShot _shot;
        readonly CancellationTokenSource _cancel=new();
        readonly Camera3D? _previous;
        readonly List<Node3D> _hidden=[];
        readonly bool _running;
        readonly ulong _start=Time.GetTicksMsec();
        readonly Task<byte[]>? _sound;
        Node3D? _root;
        AudioStreamPlayer? _player;
        FlybyScene? _view;
        int _warm;
        double _elapsed,_clock,_skipTime;
        int _frames;
        double _maxFrame;
        bool _skip,_playing;
        readonly PassMotion _motion;
        public readonly Action Arrive;
        public double Black=>_skip?1:!_running?Math.Min(1,_elapsed/.16):!_playing?1:
            Math.Clamp(Math.Max(1-_clock/.23,1-(_shot.Duration-_clock)/.29),0,1);

        public TravelDirector(Main main,FlybyShot shot,Action done)
        {
            _main=main;_shot=shot;Arrive=done;
            _previous=main.GetViewport().GetCamera3D();
            _running=main._game.Active?.Running==true;
            if(!_running)return;
            var setup=new Dyno(main.Owned);
            _motion=PassMotion.For(setup,shot);
            Atmosphere.StreamSky(shot.Light);
            Shop.Stream("Materials/asphalt_02_Diffuse.jpg","Materials/asphalt_02_Rough.jpg",
                "Materials/asphalt_02_nor_gl.jpg","Materials/worn_asphalt_Diffuse.jpg","World/Driver.glb");
            if(main.Options.Volume!=0) {
                bool rain=main.Weather==2||main.Weather==0&&shot.Light==Light.Night&&shot.Set is Backdrop.Port or Backdrop.Pacific;
                _sound=FlybyAudio.Prepare(setup,_motion,shot,rain,_cancel.Token);
            }
        }
        public void Skip()=>_skip=true;
        public void Cancel()=>_cancel.Cancel();
        public void Close()
        {
            Cancel();
            _cancel.Dispose();
            _player?.Stop();
            _root?.Free();
            foreach(var node in _hidden)node.Show();
            _previous?.MakeCurrent();
        }
        public bool Tick(double dt)
        {
            if(_skip) {
                if(_player?.Playing!=true||(_skipTime+=dt)>=.035)return true;
                _player.VolumeDb=_main._volume-(float)(_skipTime*1700);
                return false;
            }
            _elapsed+=dt;
            if(!_running)return _elapsed>=.16;
            try {
                if(_root==null) {
                    foreach(var node in new[]{_main._garage?.Root,_main._lot?.Root,_main._table?.Root})
                        if(node?.Visible==true){node.Hide();_hidden.Add(node);}
                    _root=Group(_main,"Passing");
                    _view=new FlybyScene(_root,_main.Owned,_shot,_motion,_main.Options.Quality);
                    return false;
                }
                if(!_playing) {
                    if(++_warm<6||(_sound is {IsCompleted:false}&&Time.GetTicksMsec()-_start<1750))return false;
                    if(_sound is {IsCompletedSuccessfully:true}) {
                        _player=_root.Add(new AudioStreamPlayer {Stream=FlybyAudio.Stream(_sound.Result),VolumeDb=_main._volume});
                        _player.Play();
                    } else if(_sound!=null)GD.PushWarning("Flyby sound unavailable. "+_sound.Exception?.GetBaseException().Message);
                    _playing=true;
                    if(_main._qa)_main.CheckPass(_shot,_view!,_sound,_start);
                    return false;
                }
                _clock+=dt;
                if(_player?.Playing==true&&_elapsed<_shot.Duration+2) {
                    double heard=_player.GetPlaybackPosition()+AudioServer.GetTimeSinceLastMix()-AudioServer.GetOutputLatency();
                    _clock=Math.Clamp(heard,_clock-dt,_clock+.08);
                }
                if(_main._qa&&_main.FreezePass(_shot,_view!,ref _clock))return true;
                if(_clock>=_shot.Duration) {
                    if(_main._qa)GD.Print($"PERF {_shot.Set} {_frames/_clock:F1} fps, longest frame {_maxFrame*1000:F1} ms");
                    return true;
                }
                _frames++;_maxFrame=Math.Max(_maxFrame,dt);
                _view!.Frame(_clock,dt);
                _main._budget.Tick(dt);
                return false;
            } catch(Exception ex) {
                if(_main._qa){GD.PushError("TEST flyby "+ex);_main.GetTree().Quit(2);}
                else GD.PushWarning("Skipping travel scene. "+ex.Message);
                return true;
            }
        }
    }
}
