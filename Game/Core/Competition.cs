namespace Bellflower;

using System.Text.Json.Serialization;
using static System.Math;

public sealed class Rival
{
    public string Name { get; set; } = "";
    public string Home { get; set; } = "";
    public Car Car { get; set; } = null!;
    public string Line { get; set; } = "";
    public int Club { get; set; }
    public int Rank { get; set; }
    public int Meetings { get; set; }
    public int Wins { get; set; }
    public int Cash { get; set; } = 85;
    public int Upgrades { get; set; }
    public string LastTrade { get; set; } = "";
    public bool WonLast { get; set; }
    public bool Pink { get; set; }
    public Guid BoughtCarId { get; set; }
    public bool WaitingForRace { get; set; }
    [JsonIgnore] public bool BoughtFromPlayer => Car.Id==BoughtCarId;
    public Route Route { get; set; }
    [JsonIgnore] public double Skill => Min(.99,.42 + .137*Rank + Min(.13,.013*Meetings));
    [JsonIgnore] public string First => Name.Split(' ')[0];
    [JsonIgnore] public string Quote => BoughtFromPlayer ? $"Remember your {Car.Model.Name}? Let’s see if you can beat it." : Meetings == 0 ? Line :
        WonLast ? $"Another shot at the {Car.Model.Name}? You know where to find me." :
        $"That last run belongs to you. Let’s go again.";
    [JsonIgnore] public bool Trust => Pink && Meetings >= 2;

    public static List<Rival> Neighbors()
    {
        List<Rival> group=[];
        var registrations=Catalogue.Models.Values.Select(m=>m.Plate).ToHashSet();
        var plates=new Random(1963);
        void Add(string name, string city, string id, string words, Route route=Route.Harbor, bool pink=false)
        {
            int index = group.Count;
            var car = Car.Create(Catalogue.Models[id], 2819+index, Max(.1,.52 - (index%4)*.12));
            car.Plate=Registration.Issue(car.Model,plates,registrations);
            if (index%4 == 0) { car.Tune.Mixture = 3; car[Slot.Plugs].Wear=.68; }
            if (id == "mustang") car.Finish = car.Roof = "782034";
            group.Add(new(){ Name=name, Home=city, Car=car, Line=words, Club=index/4, Rank=index%4, Route=route, Pink=pink });
        }
        Add("Frank Ellis","Norwalk","custom","The Ford still runs its factory three-speed. Want to see it go?");
        Add("Elena Ruiz","Bellflower","mustang","I brought a spare manifold. Catch me after the run.",Route.Harbor,true);
        Add("Chuck Turner","Lakewood","chevelle","I spent my whole check on a shorter rear end.");
        Add("Martha Lane","Downey","nova","Everybody looks at the paint. I spent my money under the hood.",Route.Harbor,true);
        Add("Denny Hall","Long Beach","f100","Stick with me past the diner. I’ll show you the turn.",Route.Boulevard);
        Add("Lucy Kim","San Pedro","ranchero","There’s a sea breeze up on the bluff tonight.",Route.Bluff,true);
        Add("Gil Santos","Wilmington","barracuda","These streets used to be my paper route.",Route.Foundry);
        Add("Jo Harris","Pasadena","corvette","You’ll need good brakes up there.",Route.Canyon,true);
        Add("Ray Bishop","Artesia","rambler","I know my time to a tenth. How about you?");
        Add("Dot Fleming","Gardena","impala","The big Chevy runs the same number all night long.");
        Add("Art Morales","Compton","gto","Don’t go quicker than the number on your glass.",Route.Harbor,true);
        Add("Jean Palmer","Lynwood","runner","Watch the tree. My light might come first.");
        Add("Vince Marino","Carson","charger","Two club wins got you here. One clean pass takes the cup.");
        return group;
    }
}

public sealed class Entry
{
    public Route Route { get; set; }
    public RaceKind Kind { get; set; }
    public int Opponent { get; set; } = -1;
    public int Stake { get; set; }
    public int EventPrize { get; set; }
    [JsonIgnore] public int Prize => Kind switch {
        RaceKind.Street => Stake,
        RaceKind.HeadsUp or RaceKind.Bracket or RaceKind.Invitational or RaceKind.Burnout => EventPrize,
        _ => 0
    };
    public Light Light { get; set; }
    public DayPeriod StartPeriod { get; internal set; }
    public double Dial { get; set; }
    public double RivalDial { get; set; }
    public bool Ladder { get; set; }
    [JsonIgnore] public bool Free => Kind == RaceKind.Practice;
    [JsonIgnore] public bool Solo => Opponent < 0;
    [JsonIgnore] public bool Bracket => Kind == RaceKind.Bracket;
    [JsonIgnore] public bool Pink => Kind == RaceKind.PinkSlip;
    [JsonIgnore] public Course Course => Course.Get(Route);
    [JsonIgnore] public string Label => Kind switch {
        RaceKind.Practice => "Free practice", RaceKind.TimeTrial => "Time trial", RaceKind.HeadsUp => "Heads-up drag",
        RaceKind.Bracket => "Bracket race", RaceKind.Street => "Street sprint", RaceKind.Invitational => "Summer Invitational",
        RaceKind.PinkSlip => "Pink slips", RaceKind.Burnout => "Burnout drag", _ => ""
    };
}

public sealed class Slip
{
    public string Date { get; set; } = "";
    public string Title { get; set; } = "";
    public string Build { get; set; } = "";
    public string Notes { get; set; } = "";
    public string Rival { get; set; } = "";
    public string Result { get; set; } = "";
    public string News { get; set; } = "";
    public Guid CarId { get; set; }
    public Route Route { get; set; }
    public Light Light { get; set; }
    public RaceKind Kind { get; set; }
    public int Change { get; set; }
    public int Horsepower { get; set; }
    public bool Won { get; set; }
    public bool Valid { get; set; }
    public double ET { get; set; }
    public double MPH { get; set; }
    public double Sixty { get; set; }
    public double Eighth { get; set; }
    public double Reaction { get; set; }
    public double SixtyMph { get; set; }
    public string TheirCar { get; set; } = "";
    public double TheirSixty { get; set; }
    public double TheirEighth { get; set; }
    public double TheirTime { get; set; }
    public double TheirMph { get; set; }
    public double TheirReaction { get; set; }
    public double Dial { get; set; }
    public double TheirDial { get; set; }
    public double BurnoutHeat { get; set; }
    public double TheirBurnoutHeat { get; set; }
    public double Spin { get; set; }
    public string Tune { get; set; } = "";
    public static string Elapsed(double et) => et > 0 ? et.ToString("0.000") : "—";
}

public sealed class Race
{
    public const double Step = 1d/120;
    public const double Tree = 3.5;
    public readonly Entry Event;
    public readonly Rival? Rival;
    public readonly Drive Player;
    public readonly Drive? Other;
    public double Clock { get; private set; }
    public double Timer => Clock-Player.GreenAt;
    public bool Preparing => Player.Rolling || Other is {Rolling:true, Failed:false};
    public bool IsStaged { get; private set; }
    public bool Resolved { get; private set; }
    // The finish camera starts at the player's stripe. A complete race also
    // includes the slower driver's last shifts, engine cut and finish time.
    public bool PlayerDone => Player.Finished || Player.Failed;
    public bool Over => Player.Failed || Player.Finished && Other is not { Finished:false, Failed:false };
    public bool PayoutApplied { get; set; }
    
    readonly double _reaction;
    double _lastTouch=-1;
    public bool LaunchHeld { get; private set; }
    public const double AssistedReaction = .18;
    public Race(Car car, Entry ev, Rival? rival, int day)
    {
        Event = ev; Rival = rival;
        var track = ev.Course;
        Player = new(car,track,ev.Solo && !track.Drag ? 0 : -track.Lane, !ev.Free);
        if(ev.Kind==RaceKind.Burnout)Player.BeginBurnout();
        Player.GreenAt=Tree + (ev.Bracket ? Max(0,ev.RivalDial-ev.Dial) : 0);
        if (rival != null) {
            Other = new(rival.Car,track,track.Lane,!ev.Free);
            if(ev.Kind==RaceKind.Burnout)Other.BeginBurnout();
            Other.GreenAt=Tree + (ev.Bracket ? Max(0,ev.Dial-ev.RivalDial) : 0);
            var random = new Random(9821 + day*303 + rival.Meetings*72 + ev.Opponent);
            _reaction = .113 + (1-rival.Skill)*.73 + random.NextDouble()*.124;
        }
    }
    public static double Estimate(Car car, double skill=1)
    {
        var strip=Course.Get(Route.Harbor);
        var drive = new Drive(car,strip,-strip.Lane,false);
        drive.Stage(new(1),1); drive.Leave(0);
        while (!drive.Finished && !drive.Failed && drive.Elapsed < 60) drive.Tick(drive.Driver(skill,Step),Step);
        return Round(drive.Elapsed,2);
    }
    public void Stage() { IsStaged = true; }
    public void Abandon()
    {
        Player.Fail("Withdrew from the race");
    }
    public void Tick(InputState input, ShiftMode shifts, bool launch, bool hold, bool autopilot=false, bool launchAssist=true)
    {
        if (!IsStaged || Over) return;
        if (PlayerDone) { RunOut(); return; }
        // Both cars must complete the approach before the starter arms the tree.
        if (Preparing) {
            Player.RollBurnout(autopilot ? Player.TireHeat<1 ? 1 : 0 : input.Gas,Step);
            if(Other is {Failed:false} rival && Rival!=null) {
                double target=.54+.53*Rival.Skill;
                rival.RollBurnout(rival.TireHeat<target?1:0,Step);
            }
            return;
        }
        Clock += Step;
        if (!Player.Started) {
            bool clutch = shifts == ShiftMode.Clutch && !Player.Setup.Automatic && input.Clutch;
            bool released = LaunchHeld && !hold && !clutch;
            LaunchHeld = hold || clutch;
            Player.Stage(input,Step);
            bool ready = autopilot ? Timer>=AssistedReaction :
                launch || released || (launchAssist && !LaunchHeld && Timer>=AssistedReaction && input.Gas>.06);
            if (ready) {
                LaunchHeld = false;
                Player.Leave(Timer,released && shifts==ShiftMode.Clutch);
                if (Player.Red) Player.Reason="Left before green";
            } else if (Timer > 22) Player.Fail("Didn’t leave the line");
        }
        if (Player.Started && !Player.Finished && !Player.Failed) {
            if (autopilot) input=Player.Driver(1,Step);
            Player.Tick(input,Step,shifts);
        }
        if (Other == null || Rival == null) return;
        AdvanceOpponent();
        if (Other.Finished || Player.Finished || !Other.Started || !Player.Started) return;
        if(!Player.Failed&&!Other.Failed&&Collisions.Resolve(Player,Other,Clock-_lastTouch>.35))
            _lastTouch=Clock;
    }

    void AdvanceOpponent()
    {
        if (Other==null || Rival==null || Other.Failed || Other.Finished) return;
        if (!Other.Started) {
            Other.Stage(new(1),Step);
            if (Clock >= Other.GreenAt + _reaction) Other.Leave(Clock-Other.GreenAt);
        }
        if (Other.Started) Other.Tick(Other.Driver(Rival.Skill,Step),Step);
    }
    // Cross the line in real time while the camera is on the cars.
    public void RunOut()
    {
        if(!Player.Finished || Resolved || Other is not {Finished:false,Failed:false})return;
        Clock+=Step;
        AdvanceOpponent();
    }
    public Slip Score()
    {
        if (!PlayerDone) throw new InvalidOperationException("Run still in progress.");
        // Finish a slower rival's remaining distance only once the view has cut to the slips.
        if(!Resolved && Player.Finished && Rival!=null)
            while (Other is {Finished:false,Failed:false}) RunOut();
        Resolved=true;
        var p=Player; var o=Other; var e=Event;
        bool valid=p.Finished && !p.Red && !p.Failed;
        bool win=valid && (o==null || o.Red || o.Failed || !o.Finished || p.TotalTime+p.GreenAt<=o.TotalTime+o.GreenAt);
        string title=valid ? o == null ? "Run complete" : win ? "You won" : "Second place" : p.Reason;
        if (e.Bracket && valid && o is { Finished:true, Red:false }) {
            double under=e.Dial-p.Elapsed, theirs=e.RivalDial-o.Elapsed;
            if (under>0 || theirs>0) {
                win = under<=0 || theirs>under;
                title = win ? (under>0 ? "Closer to the dial" : "Rival broke out") : "Broke out";
            }
        }
        string message = p.Red && p.Reason=="Crossed the centerline" ? "Stay in your lane. Crossing the centerline costs the run." :
            p.Red ? "Wait for the green light. A red light costs the run." :
            !p.Finished ? p.Reason :
            e.Bracket && p.Elapsed<e.Dial ? "You ran under your dial. Try a quicker dial next time." :
            p.WorstHit is {} zone ? BodyDamage.Label(zone)+" "+p.Panels.Condition(zone).ToLowerInvariant()+". "+
                (e.Free?"Practice damage clears after the run.":p.HardestHitPart is {} part?"Check "+part.Label().ToLowerInvariant()+" in Tools.":"Choose Body repairs in the garage.") :
            p.OversteerSeconds>.45 && p.OversteerSeconds>p.UndersteerSeconds ? "The rear stepped out. Ease onto the gas as you straighten up." :
            p.UndersteerSeconds>.65 ? "The front tires slid. Brake earlier and steer a little less." :
            p.BadShifts>0 ? "Lost time shifting. Watch the amber mark on the tach." :
            p.RevTime>.35 ? "Revved past the limit. Shift sooner to protect the valve gear." :
            p.Water>103 ? "Running hot. Check the radiator and ignition timing." :
            e.Kind==RaceKind.Burnout && p.TireHeat>Drive.Hot ? "The tires got too hot. Lift sooner for a better launch." :
            e.Kind==RaceKind.Burnout && p.TireHeat<Drive.Warm ? "The tires were cold. Hold the throttle longer before staging." :
            e.Kind==RaceKind.Burnout ? $"Warm tires. After launch, the tires spun for {p.SpinSeconds:F1} seconds." :
            p.SpinSeconds>1.5 ? $"Spun the tires for {p.SpinSeconds:F1} seconds. Try a softer launch." :
            p.Reaction>.42 ? "Slow off the line. Bring up the revs before green." :
            p.TimeLost>.65 ? "The tires slid in the turns. Slow down before turn-in." :
            "Clean run. Change one setting and compare your next slip.";
        var car=p.Car; var tune=car.Tune;
        var warning=car.Fitted.Values.Where(x=>x.Warned).MinBy(x=>x.Health);
        if (warning!=null) message=warning.Slot.Label()+". "+warning.Slot.Fault()+". Check it before the next race.";
        return new(){ CarId=car.Id, Title=car.Model.Title, Build=car.Badge+"   /   "+car[Slot.Carb].Spec.Name+"   /   "+p.Setup.Axle.ToString("0.00"),
            Horsepower=p.Setup.Horsepower, Route=e.Route, Light=e.Light, Kind=e.Kind, Result=title, Rival=Rival?.Name ?? "",
            Notes=message, Won=win, Valid=valid, ET=p.Finished?p.Elapsed:0, MPH=p.Trap, Reaction=p.Reaction,
            BurnoutHeat=p.TireHeat, TheirBurnoutHeat=o?.TireHeat??0,
            Sixty=p.SixtyFoot, Eighth=p.Eighth, SixtyMph=p.SixtyMph, Spin=p.SpinSeconds, TheirTime=o?.Finished==true?o.Elapsed:0,
            TheirMph=o?.Trap??0, TheirReaction=o?.Reaction??0, Dial=e.Dial, TheirDial=e.RivalDial,
            TheirSixty=o?.SixtyFoot??0, TheirEighth=o?.Eighth??0, TheirCar=o?.Car.Model.Title??"",
            Tune=$"{tune.Timing}° BTDC   /   {tune.Mixture:+0;-0;0} mix   /   {tune.Pressure} psi   /   "+(p.Started?$"{p.LaunchRpm:0} rpm":"No launch") };
    }
}
