using Godot;
using System.IO;
using System.Runtime.InteropServices;
namespace Bellflower;

public partial class Main
{
    int _framesHeld;
    string _passPhoto="";
    void FlybyChecks()
    {
        _tutorials=false;
        Options.Quality=_args.Contains("--ultra")?2:_args.Contains("--low")?0:1;
        ApplyOptions();
        _game.Opened=true;
        var cars=new[]{"mustang","f100","comet","corvette","falcon","210","deuce","rambler","pickup"};
        foreach(var id in cars)_game.Cars.Add(Car.Create(Catalogue.Models[id]));
        _game.ActiveId=_game.Cars[0].Id;
        Home();
        if(_args.Contains("--trips")) {TravelChecks();return;}
        var settings=_args.Where(x=>Enum.TryParse<Backdrop>(x,true,out _)).ToArray();
        foreach(var light in Enum.GetValues<Light>()) {
            if(!_args.Contains("--all")&&light!=(_args.Contains("--day")?Light.Day:_args.Contains("--sunset")?Light.Sunset:Light.Night))continue;
            foreach(var set in Enum.GetValues<Backdrop>())foreach(var angle in FlybyShot.Angles(set)) {
                if(_args.Contains("--pan")&&angle!=FlybyAngle.Pan)continue;
                if(settings.Length>0&&!settings.Contains(set.ToString(),StringComparer.OrdinalIgnoreCase))continue;
                var shot=new FlybyShot(set,angle,light,light==Light.Day?DayPeriod.Morning:light==Light.Sunset?DayPeriod.Sunset:DayPeriod.Night);
                Step("",()=>{
                    int index=(int)set+(shot.Wide?1:0);
                    if(light==Light.Day&&set==Backdrop.Service)index=shot.Wide?6:7;
                    if(shot.Pan&&light==Light.Day)index=set==Backdrop.Port?7:8;
                    _game.ActiveId=_game.Cars[index].Id;
                    _passPhoto=$"{set}-{light}-{angle.ToString().ToLowerInvariant()}";
                    _framesHeld=0;
                    BeginTrip(shot,()=>{});
                },2);
            }
        }
        Step("",()=>Expect(_journeys==0&&_game.Races==0&&_game.Minutes==Career.Wake,"Review changed career"));
        Step("TravelSettings",()=>OpenSettings(),20);
    }
    void TravelChecks()
    {
        var first=Owned;
        int initial=_game.Cash;
        var wear=first[Slot.Tires].Health;
        var miles=first.Odometer;
        void Arrival(Page page,int trips)=>Step("",()=>{
            Expect(_screen==page&&_journeys==trips&&_trip==null&&_busy==0,"Expected "+page+" after "+trips+" trips");
            GD.Print($"TEST arrival {page} trip {_journeys}");
        },2);
        void Skip(Action go,InputEvent e)=>Step("",()=>{
            go();
            Expect(_trip!=null,"Missing trip");
            _Input(e);
        },2);
        var space=new InputEventKey{Keycode=Key.Space,Pressed=true};
        Step("",()=>{City();Visit(1);},2);
        Arrival(Page.Orbit,1);
        Step("",()=>Another(1),2);
        Arrival(Page.Orbit,1);
        Skip(()=>{City();Visit(2);},space);
        Arrival(Page.Store,2);
        Skip(()=>Bench(),new InputEventJoypadButton{ButtonIndex=JoyButton.A,Pressed=true});
        Arrival(Page.Bench,3);
        Step("",Home,2);
        Arrival(Page.Garage,3);
        Skip(()=>Market(Source.Yard),new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=true});
        Arrival(Page.Market,4);
        Skip(()=>Market(Source.Swap),new InputEventKey{Keycode=Key.Escape,Pressed=true});
        Arrival(Page.Market,5);
        Step("",()=>{
            Expect(first[Slot.Tires].Health==wear&&first.Odometer==miles&&_game.Cash==initial,"Travel changed car or cash");
            Expect(_game.Minutes==Career.Dinner,"Travel changed the clock");
            City();Visit(5);
        },3);
        Arrival(Page.Board,5);
        Step("",()=>Propose(_game.Solo(Route.Harbor,false)),2);
        Arrival(Page.Entry,5);
        Step("",StartRun,3);
        Arrival(Page.Run,6);
        Step("",()=>{
            Expect(!_race!.IsStaged,"Race staged during travel");
            _race.Stage();
            for(int i=0;i<9000&&!_race.PlayerDone;i++)_race.Tick(new(1),ShiftMode.Assisted,false,false,true);
            Expect(_race.Player.Finished,"Time trial failed");
            EndRun();
        },2);
        Arrival(Page.Finish,6);
        Step("",Again,2);
        Arrival(Page.Entry,6);
        Step("",StartRun,2);
        Arrival(Page.Run,6);
        Step("",()=>{_race!.Abandon();EndRun();},2);
        Arrival(Page.Finish,6);
        Step("",Home,2);
        Arrival(Page.Garage,7);
        Step("",()=>{
            Expect(_game.Races==2&&_game.Slips.Count==2,"Repeated settlement");
            _game.Rivals[0].Pink=true;_game.Rivals[0].Meetings=2;
            _event=new Entry{Opponent=0,Route=Route.Canyon,Kind=RaceKind.PinkSlip,Light=Light.Night};
            StartRun();
            _trip!.Skip();
        },2);
        Arrival(Page.Run,8);
        Step("",()=>{_race!.Stage();_race.Abandon();EndRun();},2);
        Arrival(Page.Finish,8);
        Step("",()=>{Expect(Owned!=first&&Owned.Running,"Missing replacement");Home();},2);
        Arrival(Page.Garage,9);
        Step("",()=>{Owned.Fitted.Remove(Slot.Plugs);Expect(!Owned.Running,"Broken car");Store();},2);
        Arrival(Page.Store,10);
        Step("",()=>{Options.TravelCinematics=false;Home();},2);
        Arrival(Page.Garage,10);
        Step("",()=>{_game.Day=2;Market(Source.Swap);Expect(_screen==Page.Garage,"Closed swap");},2);
    }
    void CheckPass(FlybyShot shot,FlybyScene view,Task<byte[]>? task,ulong start)
    {
        GD.Print($"METRIC {shot.Set} {shot.Angle} {Owned.Model.Id} prepare {Time.GetTicksMsec()-start} ms, wet {view.Wet}");
        Expect(task?.IsCompletedSuccessfully==true,"Missing pass audio "+task?.Exception);
        var data=task!.Result;
        var samples=MemoryMarshal.Cast<byte,short>(data.AsSpan());
        Expect(samples.Length==shot.Duration*FiringOrder.SampleRate*2,"Shot and audio length differ");
        double Rms(int channel,int startFrame) {
            double sum=0;
            var pcm=MemoryMarshal.Cast<byte,short>(data.AsSpan());
            for(int i=startFrame;i<startFrame+14400;i++)sum+=(double)pcm[2*i+channel]*pcm[2*i+channel];
            return Math.Sqrt(sum/14400);
        }
        int approach=(int)((view.FocusTime-.59)*FiringOrder.SampleRate);
        double a=Rms(0,approach),b=Rms(1,approach),c=Rms(0,105000),d=Rms(1,105000);
        Expect((a-b)*shot.Bank*shot.Direction>0&&(d-c)*shot.Bank*shot.Direction>0,"Stereo direction");
        if(shot.Pan) {
            double Energy(int start)=>Rms(0,start)+Rms(1,start);
            double passing=Energy((int)((PassMotion.Crossing-.15)*FiringOrder.SampleRate));
            Expect(passing>2*Energy(16320)&&passing>4*Energy(155520),"Approach or exit too loud");
        }
        int peak=0;
        foreach(short s in samples)peak=Math.Max(peak,Math.Abs((int)s));
        Expect(peak is >1000 and <30000,"Pass audio peak "+peak);
        GD.Print($"METRIC stereo {a:F0}/{b:F0} to {c:F0}/{d:F0}, peak {peak}");
        if(_passPhoto!="") {
            using var wav=FlybyAudio.Stream(data);
            Expect(wav.SaveToWav(Path.Combine(_folder,_passPhoto+".wav"))==Error.Ok,"Audio capture");
        }
    }
    bool FreezePass(FlybyShot shot,FlybyScene view,ref double clock)
    {
        if(_passPhoto=="")return false;
        if(_args.Contains("--frames")) {
            // The viewport still contains the previous frame at this point.
            if(_framesHeld>0) {
                using var frame=GetViewport().GetTexture().GetImage();
                string name=$"{_passPhoto}-{_framesHeld-1:D3}.jpg";
                Expect(frame.SaveJpg(Path.Combine(_folder,name),.97f)==Error.Ok,"Frame capture");
            }
            clock=_framesHeld++/60.0;
            return clock>=shot.Duration;
        }
        if(shot.Pan&&!_args.Contains("--live")) {
            double[] instants=[.33,1.34,PassMotion.Crossing,2.21,2.92,3.65];
            int index=_framesHeld/9;
            if(index>0&&_framesHeld%9==0)Capture(_passPhoto+"-"+index);
            if(index==instants.Length)return true;
            clock=instants[index];_framesHeld++;
            return false;
        }
        if(_args.Contains("--live")) {
            if(clock>=view.FocusTime){Capture(_passPhoto);_passPhoto="";}
            return false;
        }
        clock=view.FocusTime;
        if(++_framesHeld<12)return false;
        Capture(_passPhoto);
        _passPhoto="";
        return true;
    }
}
