using System.Text.Json.Serialization;
using System.Globalization;

namespace Bellflower;

public sealed class Preferences
{
    public ShiftMode Shifts { get; set; }
    public bool LaunchAssist { get; set; } = true;
    public bool Cockpit { get; set; }
    public bool Metric { get; set; }
    public bool Hints { get; set; } = true;
    public bool Shakes { get; set; } = true;
    public int Volume { get; set; } = 65;
    public bool AdaptiveResolution { get; set; } = true;
    public bool TravelCinematics { get; set; } = true;
    public int Weather { get; set; }
    public int Quality { get; set; } = 1;
    public bool Fullscreen { get; set; }
}

public sealed partial class Career
{
    public const int Format = 2;
    public static readonly DateTime FirstDay = new(1969,7,12);
    public static readonly string[] Clubs = ["Quarter Kings", "Coast Runners", "Dial-Timers"];
    public static readonly (string Label,string Color)[] Paints = [
        ("Lagoon","397e81"),("Frost","efe4ca"),("Candy apple","aa2027"),("Maroon","711929"),("Tangerine","cf511f"),
        ("Lemon","edc83f"),("British green","204f42"),("Ivy","748049"),("Pacific blue","285387"),("Midnight","111b2d"),
        ("Ebony","191b20"),("Primer","767477"),("Bronze","a16a3d"),("Silver","bbc2c3"),("Desert rose","ce8f8b"),("Plum","583056")
    ];
    public int Version { get; set; } = Format;
    public const int StartingCash = 725;
    public int Cash { get; set; } = StartingCash;
    public int MarketSeed { get; set; } = 19690712; // Fallback for existing saves.
    public int Day { get; set; }
    public int Races { get; set; }
    public int Wins { get; set; }
    public int Jobs { get; set; }
    public int Cups { get; set; }
    public int LastJob { get; set; } = -1;
    public int[] Standings { get; set; } = [0,0,0];
    public Guid ActiveId { get; set; }
    public List<Car> Cars { get; set; } = [];
    public List<Part> Shelf { get; set; } = [];
    public List<Listing> Ads { get; set; } = [];
    public List<Rival> Rivals { get; set; } = [];
    public List<Slip> Slips { get; set; } = [];
    public List<string> News { get; set; } = [];
    public HashSet<Slot> Learned { get; set; } = [];
    public HashSet<string> SeenTips { get; set; } = [];
    public Preferences Options { get; set; } = new();
    public bool Opened { get; set; }
    [JsonIgnore] public Car? Active => Cars.FirstOrDefault(c=>c.Id==ActiveId);
    [JsonIgnore] public string Stamp => Date.ToString("ddd   MMM  d   yyyy",CultureInfo.InvariantCulture).ToUpperInvariant();
    [JsonIgnore] public bool Weekend => EditionDate.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
    [JsonIgnore] public int ClubWins => Standings.Count(s=>s==4);
    [JsonIgnore] public bool Invitational => ClubWins>=2;
    [JsonIgnore] public int ConsistencyBonus => Math.Min(65, Wins*3);
    [JsonIgnore] public int Running => Cars.Count(x=>x.Running);
    [JsonIgnore] public int JobPay => 38+Math.Min(28,Jobs*4);
    [JsonIgnore] public string Goal => Active==null ? "Call a seller in the Ledger." : !Active.Running ? Active.Issue :
        Cups>0 ? $"Summer cup winner   /   {Wins} wins" : Invitational ? "Take on Vince in the Summer Invitational." :
        $"Win two clubs to enter the Invitational.   {ClubWins} / 2";
    public static Career New(int? marketSeed=null)
    {
        var game=new Career { Rivals=Rival.Neighbors(), MarketSeed=marketSeed??Random.Shared.Next() };
        Market.Generate(game);
        return game;
    }
    public string Buy(Listing a)
    {
        if (!Ads.Contains(a) || a.Sold || a.Expires<Day) return "Already sold.";
        if (a.Price>Cash) return "You’re short on cash.";
        if (a.Car==null && a.Part==null) return "No item for sale.";
        Cash-=a.Price;
        if (a.Owner>=0) Rivals[a.Owner].Cash+=a.Price;
        if (a.Car!=null) { Cars.Add(a.Car); ActiveId=a.Car.Id; }
        else Shelf.Add(a.Part!);
        a.Sold=true;
        Ads.Remove(a);
        Spend(PickupMinutes(a));
        return "";
    }
    public string Buy(Spec spec)
    {
        if (spec.Price>Cash) return "You’re short on cash.";
        Cash-=spec.Price;
        Shelf.Add(Part.Create(spec,builtYear:Date.Year));
        Spend(ShopMinutes);
        return "";
    }
    public string Sell(Part p)=>Sell(p,p.Value);
    string Sell(Part p,int price)
    {
        if (!Shelf.Remove(p)) return "Take it off the car first.";
        Withdraw(p.Id);
        Cash+=price; Spend(5); return "";
    }
    public string Sell(Car car)=>Sell(car,car.SalePrice);
    string Sell(Car car,int price)
    {
        if (car.Running && Running<2) return "Keep your last running car.";
        if (Cars.Count<2 || !Cars.Remove(car)) return "Keep a car in your garage.";
        Withdraw(car.Id);
        Cash+=price;
        if (ActiveId==car.Id) ActiveId=Cars.OrderByDescending(c=>c.Running).First().Id;
        Spend(30);
        return "";
    }
    public string Repair(Part p)
    {
        bool fitted=Active?.Fitted.Values.Contains(p)==true;
        if (!fitted && !Shelf.Contains(p)) return "Part unavailable.";
        if (p.Cost>Cash) return "You’re short on cash.";
        Cash-=p.Cost;
        if (!p.Slot.Consumable()) p.Rebuild();
        else {
            var replacement=Part.Create(p.Spec,builtYear:Date.Year);
            if (fitted) Active!.Fitted[p.Slot]=replacement;
            else { Shelf.Remove(p); Withdraw(p.Id); Shelf.Add(replacement); }
        }
        Spend(JobMinutes(p.Slot));
        return "";
    }
    public const int WashMinutes=30;
    public string Wash()
    {
        if(Active is not {} car)return "Select a car first.";
        if(!car.Running)return "Get the car running before driving to the wash.";
        Spend(WashMinutes);
        car.RoadDirt=0;
        car.WetSeconds=Car.DrySeconds;
        GarageWater=new(car.Id,car.ModelId,car.Grade(Slot.Tires));
        return "";
    }
    public string Service()
    {
        if (Active==null) return "Select a car first.";
        if (Cash<8) return "An oil change and lubrication cost $8.";
        Cash-=8;
        foreach(var part in Active.Fitted.Values) part.Service();
        Spend(ServiceMinutes);
        return "";
    }
    void Announce(string news)
    {
        News.Insert(0,news);
        if(News.Count>18) News.RemoveAt(18);
    }
    public void NextDay()
    {
        DryCars(WashWater.Lifetime);
        Cool(1440+Wake-Minutes);
        ClockSeconds=Wake*60;
        Day++;
        Salvage=null;
        Market.Generate(this);
        UpdateCalls();
    }
    public Entry Enter(int index, bool ladder = false, bool pink = false, Route? route = null)
    {
        var challenger=Driver(index);
        if(DriveIn.IsGuest(index))ladder=false;
        var where=route??challenger.Route;
        int rank=challenger.Rank;
        RaceKind kind=pink?RaceKind.PinkSlip:index==12?RaceKind.Invitational:
            where!=Route.Harbor ? RaceKind.Street : challenger.Club==2 ? RaceKind.Bracket : RaceKind.HeadsUp;
        Entry ev = new(){ Route=where, Kind=kind, Light=Light.Night, Opponent=index, Ladder=ladder && !pink,
            EventPrize=kind switch {
                RaceKind.Invitational => 645,
                RaceKind.HeadsUp or RaceKind.Bracket => (ladder?88:47)+rank*43+ConsistencyBonus,
                _ => 0
            },
            Stake=pink ? 0 : index==12 ? 75 : ladder ? 15+rank*8 : 5+rank*7 };
        if (ev.Bracket && Active?.Running==true) {
            ev.Dial=Race.Estimate(Active)-.1;
            ev.RivalDial=Race.Estimate(challenger.Car,challenger.Skill)-.06;
        }
        return ev;
    }
    public Entry Burnout(int index)
    {
        var entry=Enter(index,route:Route.Harbor);
        entry.Kind=RaceKind.Burnout;
        entry.Dial=entry.RivalDial=0;
        return entry;
    }
    public Entry Solo(Route route, bool practice) => new(){ Route=route,Kind=practice?RaceKind.Practice:RaceKind.TimeTrial,
        Light=practice?CurrentLight:Light.Night };
    public string Blocked(Entry e)
    {
        if (Active==null) return "Buy a car in the Ledger.";
        if (!Active.Running) return Active.Issue;
        if (e.Kind==RaceKind.Burnout && (e.Route!=Route.Harbor || e.Opponent is <0 or >=12 || e.Ladder))
            return "Choose a club driver at Harbor Dragway.";
        if (e.Stake>Cash) return "You need more cash to enter.";
        if (e.Pink && (Running<2 || !Driver(e.Opponent).Trust)) return "Bring a spare running car and meet this driver twice.";
        if (e.Kind==RaceKind.Invitational && !Invitational) return "Win two clubs to qualify.";
        if (e.Ladder && e.Opponent!=12 && (DriveIn.IsGuest(e.Opponent)||e.Opponent%4!=Standings[e.Opponent/4])) return "Challenge the next driver in the club.";
        return "";
    }
    public Race Start(Entry entry)
    {
        string stop=Blocked(entry);
        if (stop!="") throw new InvalidOperationException(stop);
        SkipTo(StartMinute(entry));
        entry.StartPeriod=Period;
        if(!entry.Free && entry.Light==Light.Sunset && Period==DayPeriod.Night)entry.Light=Light.Night;
        return new(Active!,entry,entry.Solo?null:Driver(entry.Opponent),Day);
    }
    void Trade(Rival rival, int index)
    {
        var car=rival.Car;
        foreach(var p in car.Fitted.Values) if (p.Health<.38) p.Rebuild();
        // Visiting drivers keep their own cars. Local club members are the
        // sellers who can leave take-off parts at the drive-in.
        if(DriveIn.IsGuest(index)) {
            Guests[car.ModelId]=rival;
            return;
        }
        if (rival.Meetings%2==0 && rival.Upgrades<6) {
            Slot[] plan=[Slot.Tires,Slot.Headers,Slot.Ignition,Slot.Shocks,Slot.Heads,Slot.Cam];
            var slot=plan[rival.Upgrades];
            var choice=car.Shop(slot).FirstOrDefault(s=>s.Grade==1);
            if (choice!=null && rival.Cash>=choice.Price) {
                var used=car[slot];
                var inventory=new List<Part>{ Part.Create(choice,builtYear:Date.Year) };
                car.Change(slot,inventory[0],inventory);
                rival.Cash-=choice.Price; rival.Upgrades++;
                rival.LastTrade=$"{rival.First} bought {choice.Name.ToLowerInvariant()}.";
                Announce(rival.LastTrade);
                Ads.Add(Market.Offer(Day,index,rival.Name,used,Math.Max(2,used.Value),$"Straight off my {car.Model.Name}."));
            }
        }
    }
    public Slip Complete(Race race)
    {
        if (race.PayoutApplied) throw new InvalidOperationException("Result already paid.");
        if (Active!=race.Player.Car) throw new InvalidOperationException("Entry changed during the run.");
        var slip=race.Score();
        race.PayoutApplied=true;
        slip.Date=Date.ToString("MMM d ’yy",CultureInfo.InvariantCulture).ToUpperInvariant()+"  "+Time;
        var ev=race.Event;
        if (ev.Free) { slip.News="Practice leaves cash, wear and the calendar unchanged."; return slip; }
        var car=Active!;
        Races++; car.Starts++;
        car.PickUpDirt(race.Player.Travel);
        if(race.Other is {} other)other.Car.PickUpDirt(other.Travel);
        if (ev.Solo) slip.News="Time filed. Compare it with another run in the logbook.";
        else {
            var rival=race.Rival!;
            rival.WaitingForRace=false;
            rival.Meetings++;
            rival.WonLast=!slip.Won;
            if(slip.Won) {
                Wins++; car.Wins++;
                slip.Change=ev.Prize;
                if (ev.Kind==RaceKind.Invitational) { Cups++; slip.News="Summer cup won. Keep racing or build another car."; }
                else if(ev.Ladder) {
                    int club=rival.Club;
                    Standings[club]=Math.Max(Standings[club],rival.Rank+1);
                    slip.News=Standings[club]<4 ? $"Moved up in {Clubs[club]}." : ClubWins switch {
                        1 => $"{Clubs[club]} won. Win one more club to qualify.",
                        2 => $"{Clubs[club]} won. You qualify for the Invitational.",
                        _ => "You won all three clubs."
                    };
                }
            } else { rival.Wins++; slip.Change=-ev.Stake; }
            Cash+=slip.Change;
            if(ev.Kind==RaceKind.Street) rival.Cash=Math.Max(0,rival.Cash-slip.Change);
            else rival.Cash+=slip.Won ? 17 : 47+ev.Stake;
            if (ev.Pink) {
                if (slip.Won) {
                    Cars.Add(rival.Car);
                    slip.News=$"You won the keys to the {rival.Car.Model.Short}.";
                    var next=Catalogue.Models.Values.Where(m=>m.Price<=rival.Car.Model.Price+300 && m.Id!=rival.Car.ModelId)
                        .OrderByDescending(m=>m.Price).First();
                    rival.Car=Car.Create(next,Day+90,.31);
                    rival.Car.Plate=Registration.Issue(next,new Random(Day+90),Registration.InUse(this));
                } else {
                    Cars.Remove(car); ActiveId=Cars.First(x=>x.Running).Id;
                    slip.News=$"{rival.First} took your {car.Model.Short}.";
                    Ads.Add(new(){ Source=Source.Paper, Seller=rival.Name, Owner=ev.Opponent, Car=rival.Car, Pitch="Making room for a new ride.",
                        Price=rival.Car.SalePrice+75, Floor=rival.Car.SalePrice, Location=rival.Home, Circled=true, Expires=Day+3 });
                    rival.Car=car;
                }
                rival.Pink=false;
            }
            Trade(rival,ev.Opponent);
            if (rival.LastTrade.Length>0 && rival.Meetings%2==0 && slip.News=="") slip.News=rival.LastTrade+" Check the drive-in.";
        }
        Slips.Insert(0,slip);
        if(Slips.Count>200) Slips.RemoveAt(200);
        Spend(RunMinutes);
        return slip;
    }
}
