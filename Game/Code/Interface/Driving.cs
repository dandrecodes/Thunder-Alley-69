using Godot;
using static Bellflower.Shop;
using static System.Math;
namespace Bellflower;

public partial class Main
{
    Race? _race;
    RaceView? _track;
    Slip? _lastSlip;
    bool _onLaunch,_scriptedRun;
    int _gearRequest;
    double _crossed;
    void StartRun()
    {
        string issue=_lesson==null?_game.Blocked(_event):"";
        if(issue!=""){Tell(issue);return;}
        Atmosphere.StreamSky(_event.Light);
        Stream("Materials/asphalt_02_Diffuse.jpg","Materials/asphalt_02_Rough.jpg",
            "Materials/asphalt_02_nor_gl.jpg","Materials/worn_asphalt_Diffuse.jpg","World/Driver.glb","Illustrations/Instrument.png");
        void Stage() {
            SetPage(Page.Run);
            CloseShop();
            _toast="";
            Art("Instrument");
            _race=_lesson?.Race??_game.Start(_event);
            _lastLight=_lastScrapes=_lastMisses=0;
            _lastGear=_race.Player.Gear;
            _squealing=_flagPlayed=false;
            _slideHint=CornerState.Gripping;
            _slideUntil=0;
            _track=new RaceView(this,_race,Options);
            _crossed=0;_gearRequest=0;_onLaunch=false;
            Input.MouseMode=Input.MouseModeEnum.Hidden;
        }
        var light=_event.Light==Light.Sunset&&_game.Period==DayPeriod.Night?Light.Night:_event.Light;
        if(_lesson!=null||!Depart(TrackPlace(_event.Route),Stage,light))Transition(_event.Course.Name,Stage);
    }
    void DriveKey(Key key)
    {
        switch(key) {
            case Key.E: _gearRequest=1;break;
            case Key.Q: _gearRequest=-1;break;
            case Key.C:case Key.Y: Options.Cockpit=!Options.Cockpit;break;
            case Key.H: Options.Hints=!Options.Hints;break;
        }
    }
    public override void _PhysicsProcess(double delta)
    {
        if(_screen!=Page.Run||_race==null||_busy>0||_trip!=null||_tip!=null||_scriptedRun)return;
        if(_releaseTrip) {
            if(Held(Key.Space)||Held(Key.W)||Held(Key.Up)||Input.IsJoyButtonPressed(PadId,JoyButton.A)
                ||Input.GetJoyAxis(PadId,JoyAxis.TriggerRight)>.09f)return;
            _releaseTrip=false;
        }
        if(_releaseLaunch) {
            if(Input.IsJoyButtonPressed(PadId,JoyButton.A))return;
            _releaseLaunch=false;
        }
        if(_lesson?.WaitingForInput!=true)_track!.RollOut(delta);
        if(_race.PlayerDone){_race.RunOut();return;}
        int pad=PadId;
        double throttle=Held(Key.W)||Held(Key.Up)?1:Input.GetJoyAxis(pad,JoyAxis.TriggerRight);
        double brake=Held(Key.S)||Held(Key.Down)?1:Input.GetJoyAxis(pad,JoyAxis.TriggerLeft);
        double x=Input.GetJoyAxis(pad,JoyAxis.LeftX);
        x=Sign(x)*Pow(Max(0,Abs(x)-.118)/.882,1.335);
        double steer=(Held(Key.Right)||Held(Key.D)?1:0)-(Held(Key.Left)||Held(Key.A)?1:0);
        if(steer==0)steer=x;
        bool clutch=Held(Key.Shift)||Input.IsJoyButtonPressed(pad,JoyButton.X);
        _onLaunch=Held(Key.Space)||Input.IsJoyButtonPressed(pad,JoyButton.A);
        if(_lesson!=null) {
            _lesson.Tick(new(throttle,brake,steer,_gearRequest,clutch));
            _gearRequest=0;
            if(_lesson.Result!=ClutchLesson.Outcome.Running) {
                RaceSounds(_race);
                Input.MouseMode=Input.MouseModeEnum.Visible;
                SetPage(Page.Pause);
            }
            return;
        }
        if(!_race.IsStaged && throttle>.091)_race.Stage();
        _race.Tick(new(throttle,brake,steer,_gearRequest,clutch),Options.Shifts,false,_onLaunch,launchAssist:Options.LaunchAssist);
        _gearRequest=0;
    }
    int _lastGear,_lastMisses,_lastScrapes,_lastLight;
    bool _squealing,_flagPlayed;
    CornerState _slideHint;
    double _slideUntil;
    static int StartLight(Race race)=>race.Timer< -2.5?0:race.Timer>=0?6:1+(int)Floor((2.5+race.Timer)*2);

    void UpdateAmbience()
    {
        bool driving=_screen==Page.Run&&_track!=null;
        bool rain=driving?_track!.World.Air.Wet:_screen switch {
            Page.Orbit or Page.RivalCar or Page.Entry or Page.Board=>_lot?.Raining==true,
            Page.Yard=>_yard?.Raining==true,
            Page.Garage or Page.Showroom or Page.Title or Page.Paint or Page.Seller or Page.Fleet
                or Page.Bench or Page.Work or Page.Tune=>_garage?.Raining==true,
            _=>false
        };
        _sounds.Loop(Cue.RainLoop,rain?1:0);
        _sounds.Loop(Cue.RoadNoiseLoop,driving&&_lesson?.WaitingForInput!=true?(float)Clamp(_race!.Player.Mph/85,0,1):0);
    }

    void RaceSounds(Race race)
    {
        var car=race.Player;
        int light=StartLight(race);
        if(light>_lastLight&&!car.Red)_sounds.Play(light==6?Cue.GreenLightBeep:Cue.CountdownLightClick);
        if(car.Gear!=_lastGear)_sounds.Play(Cue.GearShift);
        if(car.BadShifts>_lastMisses)_sounds.Play(Cue.MissedShiftGrind);
        if(car.Scrapes>_lastScrapes)_sounds.Impact(car.ImpactStrength);
        double scrub=car.Speed>7?car.Slip:0;
        if(!_squealing&&(car.Spin>.183||scrub>.55||car.Sliding&&scrub>.18)) {
            _sounds.Play(Cue.TireSqueal);
            _squealing=true;
        }
        if(car.Spin<.08&&scrub<.08)_squealing=false;
        if(car.Finished&&!_flagPlayed) {
            _sounds.Play(Cue.FinishFlag);
            _flagPlayed=true;
        }
        _lastLight=light;
        _lastGear=car.Gear;
        _lastMisses=car.BadShifts;
        _lastScrapes=car.Scrapes;
    }
    void UpdateRun(double dt)
    {
        if(_race==null||_track==null||_screen!=Page.Run)return;
        var race=_race;
        _track.Update(Min(.1,dt),Options);
        RaceSounds(race);
        if(race.Player.Elapsed-race.Player.LastImpact<.7)_slideUntil=0;
        else if(race.Player.Sliding) {
            _slideHint=race.Player.Cornering;
            _slideUntil=race.Player.Elapsed+.7;
        }
        if(race.Player.Failed||_lesson?.WaitingForInput==true)_engine.Silence();
        else _engine.Follow(race.Player,Options.Cockpit?EngineMic.Cabin:EngineMic.Outside);
        if(race.Other is {Failed:false} other) {
            double gap=Abs(other.Position+_track.Other!.Coast-race.Player.Position-_track.Player.Coast);
            _foe.VolumeDb=_volume-8-(float)Min(48,20*Log10(1+gap/12))-(Options.Cockpit?4:0);
            _foe.Follow(other,EngineMic.Outside);
        } else _foe.Silence();
        if(!race.PlayerDone)return;
        _crossed+=dt;
        if(_crossed>=(_scriptedRun?.155:1.19))EndRun();
    }
    void PauseRun()
    {
        if(_screen!=Page.Run||_race==null||_race.PlayerDone)return;
        Input.MouseMode=Input.MouseModeEnum.Visible;
        _gearRequest=0;
        SetPage(Page.Pause);
    }
    void ResumeRun()
    {
        SetPage(Page.Run);
        Input.MouseMode=Input.MouseModeEnum.Hidden;
    }
    void LeaveRoad()
    {
        Silence();
        Input.MouseMode=Input.MouseModeEnum.Visible;
        _track?.Release();_track=null;
        _race=null;
    }
    void EndRun()
    {
        if(_race==null||_race.PayoutApplied)return;
        _lastSlip=_game.Complete(_race);
        LeaveRoad();SetPage(Page.Finish);Save();
        _compareRival=_lastSlip.Rival!="";_bookIndex=0;
    }
    void StopRun()
    {
        if(_race==null)return;
        if(_event.Free||!_race.IsStaged) {
            LeaveRoad();Save();ReturnMeet();return;
        }
        string cost=_event.Pink?"Your rival takes the car.":_event.Stake>0?"You lose "+Money(_event.Stake)+".":"You forfeit your time.";
        Confirm("Withdraw from the race?",cost+" Wear counts and 15 minutes pass.","Withdraw",()=>{_race!.Abandon();EndRun();},true);
    }
    void PauseOverlay()
    {
        Fill(Full,Opacity(Dark,.63));Fill(R(540,196,520,571),Coal,8,18);
        Text(_event.Course.Name,578,228,38,Cream,Bold,431);
        Text("PAUSED     /     "+Cap(_event.Label),581,287,22,Gold,Bold,431);
        RuleAt(580,343,438);
        Button(R(579,374,443,59),"Resume",ResumeRun,Key.Enter,true);
        Button(R(579,447,443,56),"Settings",()=>OpenSettings(),Key.O);
        Button(R(579,519,443,56),"Driving controls",()=>{_chapter=2;OpenSettings(true);},Key.H);
        Button(R(579,591,443,56),"Radio",ToggleRadio,Key.F2);
        Button(R(579,663,443,56),_event.Free||!_race!.IsStaged?"Back to the drive-in":"Withdraw",StopRun,Key.Q);
        _escape=ResumeRun;
    }
    void DrawDriving()
    {
        if(_screen==Page.Pause) {
            if(_lesson!=null)DrawLessonMenu(_lesson);
            else PauseOverlay();
            return;
        }
        _escape=PauseRun;
        if(_lesson!=null){DrawLesson(_lesson);return;}
        var race=_race!;
        var car=race.Player;
        if(race.Preparing && !race.PlayerDone){DrawBurnout(race);return;}
        var course=_event.Course;
        var enemy=race.Other;
        string status=_event.Solo?_event.Label:enemy!=null&&!enemy.Failed&&(car.Position<enemy.Position||enemy.Finished&&enemy.TotalTime+enemy.GreenAt<car.TotalTime+car.GreenAt)?"2nd of 2":"1st of 2";
        if(!race.IsStaged||!car.Started&&enemy?.Started!=true)status=_event.Label;
        if(_event.Bracket)status+="     /     Dial "+_event.Dial.ToString("0.00");
        Plaque(course.Name,status,25,21);
        string distance=race.PlayerDone?"Finish":course.Drag&&!car.Started?"¼ mile":Distance(Max(0,course.Length-car.Position))+" to finish";
        double w=Max(182,Width(distance,28,Medium)+42);
        Fill(R(1575-w,22,w,53),Panel,6,5);Centered(distance,1575-w,31,w,28,Cream,Medium);
        Meter(1582-w,70,w-14,car.Fraction,Amber,4);
        if(!race.IsStaged||_radio.Choices.Racing) {
            Fill(R(1158,84,269,43),Panel,5,4);
            Centered((_pad?"D-pad up":"F3")+"    "+(_radio.Choices.Racing?_radio.Label:"Radio off"),1162,92,261,20,Gold,Bold);
        }
        if(_event.Solo&&car.Started) {
            var clock=car.Elapsed.ToString("0.00")+" s";
            Fill(R(1438,84,137,43),Panel,5,4);Centered(clock,1440,90,133,23,Cream);
        }
        if(race.PlayerDone) {
            Banner(car.Failed?car.Reason:car.Red?"Red light":$"{car.Elapsed:0.000} s",car.Red||car.Failed?Alert:Gold,54);
        } else if(!race.IsStaged) {
            string gas=_pad?"RT":"W";
            string start=LaunchKey(car);
            Banner(Options.LaunchAssist?$"Hold {gas} to start":$"Hold {start} and {gas} to stage",Gold,32);
            if(Options.Hints) {
                string camera=_pad?"Y":"C";
                string hint=Options.LaunchAssist?$"Launch on green automatically or hold {start} to time it yourself":$"Keep the throttle down. Release {start} on your green.";
                HintLine(hint+"     /     "+camera+"  Camera");
            }
        } else if(!car.Started||race.Timer<.66&&race.Timer>=0&&!car.Red) {
            Countdown(race);
        } else if(Options.Hints&&!course.Drag) {
            CornerCue(car);
        }
        bool cabin=_track!.Cabin;
        if(cabin)CockpitReadout(car);
        else ChaseGauges(car);
        DrivingNotes(car,cabin);
        if(Options.Hints && !race.PlayerDone && !car.Red && car.Elapsed<_slideUntil)
            DrawSlideHint(car,cabin);
        string warning=car.CueLeft>0?car.Cue:
            car.Red?car.Reason:car.Water>106?"Running hot":car.ClutchHeat>1.5?"Clutch slipping":
            car.BrakeHeat>1.25?"Brakes fading":car.Spin>.183?"Wheelspin":
            car.Rpm>car.BestShift*.967&&car.Gear<car.Setup.Gears.Length&&!car.Setup.Automatic&&Options.Shifts!=ShiftMode.Assisted?"Shift up":"";
        if(car.Started&&warning!=""&&!race.PlayerDone) {
            double width=Max(198,Width(warning,26,Bold)+40);
            double top=cabin?711:594;
            Fill(R(1575-width,top,width,47),Panel,5,4);
            Centered(warning,1575-width,top+6,width,26,warning=="Clean shift"?Teal:Gold,Bold);
        }
    }
    void DrawBurnout(Race race)
    {
        var car=race.Player;
        string gas=_pad?"RT":"W";
        bool hot=car.TireHeat>Drive.Hot;
        bool ready=car.TireHeat>=Drive.Warm&&!hot;
        string action=!race.IsStaged?$"Hold {gas} to spin the tires":car.Lifted?"Staging   /   "+Drive.Tread(car.TireHeat):
            hot?"Too hot! Lift now":ready?$"Release {gas} now":"Keep spinning";
        var tint=hot?Alert:ready?Teal:Gold;
        Plaque("Burnout drag",race.Rival!.Name+"   /   "+_event.Course.Name,25,21);
        Fill(R(1224,22,351,80),Panel,6,5);
        Right($"{car.Rpm:N0} rpm",1242,30,312,29,Cream,Bold);
        Meter(1243,78,311,car.Rpm/car.Setup.Redline,Amber,6);
        // Align the needle and the warm band with the same physics thresholds.
        Fill(R(26,702,544,172),Panel,6,7);
        Text(action,50,716,31,tint,Bold,502);
        double X(double heat)=>52+490*Clamp(heat/1.8,0,1);
        double warm=X(Drive.Warm),hotAt=X(Drive.Hot);
        Fill(R(52,778,warm-55,15),Faint);
        Fill(R(warm,778,hotAt-warm,15),Teal);
        Fill(R(hotAt+3,778,539-hotAt,15),Alert);
        double x=X(car.TireHeat);
        Fill(R(x-5,768,10,35),Coal);
        Fill(R(x-2,769,4,33),Cream);
        for(int i=0;i<=18;i++)Fill(R(X(i*.1)-1,799,2,i%3==0?10:5),Faint);
        Text("COLD",52,820,20,Cream,Bold);
        Centered("WARM",warm,820,hotAt-warm,20,Teal,Bold);
        Right("TOO HOT",376,820,166,20,Cream,Bold);
        if(Options.Hints) {
            string hint=car.Lifted?Options.LaunchAssist?$"Hold {gas} again for the launch":$"Hold {LaunchKey(car)} and {gas}. Release {LaunchKey(car)} on green.":
                "Lift in the green band for more grip";
            double w=Width(hint,22,Medium)+42;
            Fill(R(1575-w,820,w,54),Panel,5,6);
            Centered(hint,1575-w,831,w,22,Cream,Medium);
        }
    }
    void DrawSlideHint(Drive car,bool cabin)
    {
        bool rear=_slideHint==CornerState.Oversteer;
        bool caught=!car.Sliding;
        string action;
        if(caught)action=rear?"Ease the wheel back to center":"Keep the steering smooth";
        else if(!rear)action=car.Braking>.25?"Ease off the brake":"Ease off and steer less";
        else if(car.BodySlip*car.TireAngle>0)action="Hold steady as the rear grips";
        else {
            string direction=car.BodySlip<0?(_pad?"left":"left (A)"):(_pad?"right":"right (D)");
            action="Ease off and steer "+direction;
        }
        string title=caught?"Grip returning":rear?"Oversteer":"Understeer";
        Plaque(title,action,1210,cabin?610:493,365,caught?Teal:rear?Amber:Gold);
    }
    void CockpitReadout(Drive car)
    {
        double x=1290,y=775;
        Fill(R(x,y,285,101),Panel,6,6);
        Bar(x+12,y+15,44,Amber,5);
        Right(Speed(car.Mph).ToString("0"),x+22,y+3,74,47,Cream,Bold);
        Text(Cap(SpeedUnit),x+102,y+28,20,Faint,Bold,52);
        Bar(x+158,y+15,42,Hairline,2);
        Text("GEAR",x+174,y+27,21,Cream,Medium);
        Right(car.Gear.ToString(),x+224,y+5,42,44,car.ShiftTime>.02?Gold:Cream,Bold);
        double ratio=car.Rpm/car.Setup.Redline,target=car.BestShift/car.Setup.Redline;
        for(int i=0;i<18;i++) {
            double f=i/17.0;
            Color tint=f>=1?Alert:f>=target-.089?Amber:Cream;
            Fill(R(x+16+14.24*i,y+70,12.62,13),ratio>f?tint:Opacity(tint,.245));
        }
    }
    void DrivingNotes(Drive car,bool cabin)
    {
        if(car.Started) {
            var red=Opacity(Alert,.818);
            var bottom=car.Water>100||car.BrakeHeat>1||car.ClutchHeat>1;
            if(bottom||!car.Setup.Automatic&&Options.Shifts!=ShiftMode.Assisted) {
                var speed=cabin?$"{car.Rpm:0} rpm      ":"";
                var note=bottom?$"Water   {car.Water:0} °C     Brakes   {car.BrakeHeat*65:0}%":_pad?"LB / RB   Shift":"Q / E   Shift";
                double width=Width(speed+note,22,Medium)+39;
                Fill(R(26,822,width,49),Panel,4);
                Text(speed+note,46,832,22,bottom?red:Cream,Medium);
            }
        }
    }
    void Banner(string message,Color ink,int size=32)
    {
        double w=Max(255,Width(message,size,Bold)+60);
        Fill(R(800-w/2,35,w,size*1.283+23),Panel,6,7);
        Centered(message,800-w/2,46,w,size,ink,Bold);
    }
    void HintLine(string text)
    {
        double w=Min(_track!.Cabin?1167:1075,Width(text,22,Medium)+54);
        Fill(R(27,820,w,54),Panel,5,6);
        Text(text,49,831,22,Cream,Medium,w-44);
    }
    string LaunchKey(Drive car)=>Options.Shifts==ShiftMode.Clutch&&!car.Setup.Automatic
        ?(_pad?"X":"Shift"):(_pad?"A":"Space");
    void Countdown(Race race)
    {
        double seconds=-race.Timer;
        int bulbs=StartLight(race);
        Fill(R(686,23,228,62),Panel,7,5);
        for(int i=1;i<=6;i++) {
            Vector2 dot=P(692+31*i,54);
            Color color=i==6?ColorOf("6bf488"):Amber;
            bool on=i==bulbs;
            DrawCircle(dot,14,Opacity(color,on?.27:.129));
            DrawCircle(dot,10,Opacity(color,on?1:.201));
        }
        if(_lesson==null && !race.Player.Started && (Options.Hints || !Options.LaunchAssist && !race.LaunchHeld)) {
            string key=_onLaunch?(_pad?"A":"Space"):LaunchKey(race.Player);
            string msg=race.LaunchHeld?seconds>0?$"Release {key} on your green":$"Release {key} now!":
                !Options.LaunchAssist?seconds>0?$"Hold {key} and release on your green":$"Press and release {key} to launch":
                seconds>0?seconds>3.51?"Your light is delayed. Hold the throttle.":"Hold the throttle for green":
                race.Player.Gas>.06?"Go!":"Accelerate now!";
            HintLine($"{msg}     /     {race.Player.Rpm:N0} rpm");
        }
    }
    void CornerCue(Drive car)
    {
        var upcoming=car.Track.NextBend(car.Position);
        if(upcoming is not Bend bend)return;
        double gap=Max(0,bend.Start-car.Position);
        double safe= Sqrt(Abs(bend.Radius)*car.RoadGrip*9.80665)*.862;
        double braking=Max(0,(car.Speed*car.Speed-safe*safe)/(2*car.BrakeG*9.81*.77));
        if(gap>Max(97,car.Speed*2.89+braking)||bend.End-car.Position<12)return;
        // Retain the apex speed, but don't ask for hard braking during a slide.
        bool slow=car.Elapsed>=_slideUntil && car.Speed>safe*1.02 && gap<braking+car.Speed*.77;
        string side=bend.Radius<0?"Left":"Right";
        string label=(slow?"Brake   /   ":"")+side+"   "+(gap>9?"in "+Distance(gap):"bend");
        double v=Speed(safe*2.236936);
        string advisory=$"{5*Floor(v/5):0} {SpeedUnit}";
        double w=Max(234,Width(label,26,Bold)+62);
        Fill(R(800-w*.5,24,w,86),Panel,5,5);
        Centered(label,800-w*.5,31,w,26,slow?Alert:Gold,Bold);
        Centered(advisory,800-w*.5,68,w,21,Cream,Medium);
    }
}
