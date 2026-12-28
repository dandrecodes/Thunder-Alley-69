using System.Text.Json.Serialization;

namespace Bellflower;

public enum Source { Paper, Yard, Swap, Trunk }

public sealed class Listing
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Seller { get; set; } = "";
    public string Location { get; set; } = "";
    public string Pitch { get; set; } = "";
    public int Price { get; set; }
    public int Floor { get; set; }
    public bool Haggled { get; set; }
    public bool Circled { get; set; }
    public bool Sold { get; set; }
    public int Expires { get; set; }
    public Source Source { get; set; }
    public Car? Car { get; set; }
    public Part? Part { get; set; }
    public int Owner { get; set; } = -1;
    [JsonIgnore] public string Name => Car?.Model.Title ?? Part!.Spec.Name;
    [JsonIgnore] public string Phone => $"555-01{(uint)Id.GetHashCode()%100:00}";
    [JsonIgnore] public string Short => Car?.Model.Short ?? Part!.Spec.Name;
    [JsonIgnore] public string Detail => Car?.Badge ?? Part!.Spec.Mates;
    public (string Text, Part? Subject) ConditionReport() {
        if (Part!=null) return (Part.Reading,Part);
        var parts=Car!.Fitted.Values;
        if (parts.All(p=>p.Check==Check.Unknown)) return ("Seller’s word",null);
        var weakest=parts.Where(p=>p.Visible).MinBy(p=>p.Health);
        return weakest==null ? ("Test it first",null) : ($"{weakest.Slot.Label()}   /   {weakest.Reading}",weakest);
    }
    public string Negotiate()
    {
        if (Haggled || Sold) return "That’s the final price.";
        Haggled=true;
        bool clue = Part is {Visible:true, Health:<.60} ||
            Car?.Fitted.Values.Any(p=>p.Visible && p.Health<.42)==true;
        int before=Price;
        if (clue) Price=Floor;
        else if (before-Floor>before*.085) Price = (int)Math.Ceiling((Price+Floor)*.5);
        return Price==before ? "Price is firm." : $"I’ll take \u0024{Price} if you pick it up today.";
    }
    public void Inspect(bool full)
    {
        Check level = full?Check.Tested:Check.Visual;
        if (Car != null) foreach (var part in Car.Fitted.Values)
            if (part.Check < level) part.Check=level;
        if (Part!=null && Part.Check < level) Part.Check=level;
    }
}

public static class Market
{
    public const int CarsPerPage=8, PartsPerPage=7, Pages=2;
    public static bool Special(Spec s) => s.Slot==Slot.Cleaner || s.Grade>=3 ||
        (s.Slot,s.Key) is (Slot.Heads,"big") or (Slot.Cam,"solid") or (Slot.Intake,"trips");

    enum Group { Current, Other, Special }
    static Spec[] NewspaperParts(Career career,Car[] shoppers,Random rng)
    {
        Group Classify(Spec s)=>Special(s)?Group.Special:
            shoppers.Any(c=>c.FitIssue(s)=="")?Group.Current:Group.Other;
        // Fourteen ads per issue. Continue the five-ad cycle across editions.
        Group[] cycle=[Group.Current,Group.Other,Group.Special,Group.Current,Group.Other];
        const int size=Pages*PartsPerPage;
        var needed=Enum.GetValues<Group>().ToDictionary(g=>g,_=>0);
        for(int i=0;i<size;i++)needed[cycle[(career.Day*size+i)%cycle.Length]]++;
        var used=new HashSet<string>();
        foreach(var ad in career.Ads.Where(a=>a.Source==Source.Paper && a.Part!=null)) {
            var part=ad.Part!;
            used.Add(part.Code);
            needed[Classify(part.Spec)]--;
        }
        // Keep circled ads even if the player has since changed cars.
        var choices=Catalogue.Parts.Values.Where(s=>Eligible(s) && !used.Contains(s.Id)).ToArray();
        rng.Shuffle(choices);
        var pools=choices.ToLookup(Classify);
        var others=career.Cars.Where(c=>c.Id!=career.ActiveId).ToArray();
        var result=new Spec[Math.Max(0,size-used.Count)];
        bool firstOther=true;
        for(int i=0;i<result.Length;i++) {
            var group=needed.MaxBy(pair=>pair.Value).Key;
            var pool=pools[group].Where(s=>!result.Contains(s));
            // Give one other project a place in the paper when it has a distinct fit.
            var match=group==Group.Other && others.Length>0 && firstOther
                ? pool.FirstOrDefault(s=>others.Any(c=>c.FitIssue(s)=="")) : null;
            if(group==Group.Other)firstOther=false;
            result[i]=match??pool.First();
            needed[group]--;
        }
        rng.Shuffle(result);
        return result;
    }
    static bool Eligible(Spec s)=>s.Grade>=1 || s.Slot is Slot.Block or Slot.Axle;
    static readonly string[] Names=["Lou","Joe","Bill","Nora","Carmen","Jesse","George","Gus","Stan","Laura","Henry","Sam","Irene","Nell","Frank"];
    static readonly string[] Towns=["Bellflower","Norwalk","Artesia","Long Beach","Paramount","Lakewood","Downey","Lynwood","Gardena","Cerritos"];
    static readonly string[] CarLines=[
        "Moving Friday. Call after six.", "Fresh oil. A little rough cold.",
        "Runs daily. Paint needs work.", "One owner. Bring cash.",
        "Hasn’t seen the strip in years.", "Selling to pay tuition.",
        "Starts on the second try.", "Bought a camper. Need a truck.",
        "My ride to the shipyard.", "Kept under a carport.",
        "Have receipts back to ’65.", "Been in the family since new.",
        "See it at the corner station.", "Parked by the feed store.",
        "Weekends at the beach.", "Hate to sell. Baby due.",
        "Seats could use new covers.", "Waxed every Sunday.",
        "Takes a minute to warm up.", "Got me through trade school.",
        "Second car. Seldom driven.", "Open to a fair offer.",
        "Leaving for boot camp.", "Lost my parking spot.",
        "Radio plays loud and clear.", "Mechanic’s own car.",
        "Good for the night shift.", "No room at the new place.",
        "Spare keys and shop manual.", "See it behind the barber shop.",
        "Runs the coast every week.", "Just bought a station wagon.",
        "Take a look on your lunch hour.", "College bound. Need book money.",
        "Paint faded in the sun.", "Drove it here from Arizona.",
        "Going back to two wheels.", "Call before I go to work.",
        "Always parked indoors.", "Wife wants her garage back.",
        "Have the original bill of sale.", "Ask for me at the tire shop.",
        "Selling to finish my hot rod.", "A few squeaks on rough roads.",
        "Daily trip to the cannery.", "Bring your mechanic along.",
        "See it any day but Sunday.", "Headed overseas next month."
    ];
    static readonly string[] PartLines=[
        "In a box since spring.", "Took it off a running car.",
        "Some miles left in it.", "Would trade for tools.",
        "Cleaning out the shed.", "Bought two. Only needed one.",
        "Left over from a rebuild.", "Pick up at the body shop.",
        "Kept as a spare for the strip.", "Sold the car last winter.",
        "Found it on Dad’s workbench.", "Boxed up and ready to go.",
        "Changed plans on my project.", "Come by after closing.",
        "Bought at Pomona last fall.", "Bring the old one to compare.",
        "Parting out a weekend racer.", "Out of my brother’s garage.",
        "Went back to stock.", "Dusty from sitting around.",
        "Spare from our pit crew.", "Clearing a shelf for tools.",
        "Have the fitting instructions.", "Check it over at my place.",
        "Kept dry in the tool room.", "Ask at the service counter.",
        "Shop closing this month.", "Extra from a parts car.",
        "Picked up at the swap meet.", "Never got around to fitting it.",
        "Take a look before noon.", "Switched to a different setup.",
        "Surplus from the speed shop.", "See it at the garage sale.",
        "Need gas money for the races.", "Can meet at the drive-in."
    ];

    static string TakeLine(List<string> lines,Random rng)
    {
        int index=rng.Next(lines.Count);
        string line=lines[index];
        lines.RemoveAt(index);
        return line;
    }

    // Keep the first copy of each pitch, favoring listings the driver circled.
    // Reserve all original lines before changing duplicates in older saves.
    internal static void RestoreDistinctPitches(Career career)
    {
        var ads=career.Ads.Where(a=>a.Source==Source.Paper&&!a.Sold).OrderByDescending(a=>a.Circled);
        var used=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var repeats=ads.Where(a=>string.IsNullOrWhiteSpace(a.Pitch)||!used.Add(a.Pitch.Trim())).ToArray();
        if(repeats.Length==0)return;
        var rng=new Random(unchecked(career.MarketSeed+career.Day*163));
        var cars=CarLines.Where(s=>!used.Contains(s)).ToList();
        var parts=PartLines.Where(s=>!used.Contains(s)).ToList();
        foreach(var ad in repeats) {
            var lines=ad.Car!=null?cars:parts;
            if(lines.Count>0)ad.Pitch=TakeLine(lines,rng);
        }
    }
    public static Listing Offer(int day, int rival, string name, Part item, int price, string text) => new() {
        Source=Source.Trunk, Seller=name, Part=item, Location="Orbit Drive-In", Price=price, Floor=price, Pitch=text, Owner=rival, Expires=day+3
    };
    public static void Generate(Career career)
    {
        int day=career.Day;
        var rng=new Random(unchecked(career.MarketSeed+day*163));
        var paper=career.Ads;
        // A rival may have added a listing since the last issue.
        RestoreDistinctPitches(career);
        // Reserve yesterday’s copy, including ads carried forward to this issue.
        var previous=paper.Where(a=>a.Source==Source.Paper).Select(a=>a.Pitch.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        paper.RemoveAll(x=>x.Sold || x.Expires < day || x.Source!=Source.Trunk && !x.Circled);
        var carLines=CarLines.Where(s=>!previous.Contains(s)).ToList();
        var partLines=PartLines.Where(s=>!previous.Contains(s)).ToList();
        Listing Advert(Source src, int price, string line)
        {
            Listing a=new(){ Seller=Names[rng.Next(Names.Length)],Location=Towns[rng.Next(Towns.Length)], Source=src,
                Price=price, Floor=Math.Max(1,(int)(price*(.79+rng.NextDouble()*.21))), Pitch=line, Expires=day+2 };
            if (src==Source.Yard) { a.Location="Alameda Auto Wrecking"; a.Seller="Walt"; }
            if (src==Source.Swap) a.Location="Fairgrounds";
            paper.Add(a); return a;
        }
        var registrations=Registration.InUse(career);
        Listing AddCar(string id, double wear, int price, string? pitch=null, Source source=Source.Paper)
        {
            Car car=Car.Create(Catalogue.Models[id],rng.Next(),wear,Check.Unknown);
            Listing ad=Advert(source,price,pitch??TakeLine(carLines,rng));
            ad.Car=car;
            if(day>0 || !registrations.Add(car.Plate))
                car.Plate=Registration.Issue(car.Model,rng,registrations);
            if (day>0) {
                if (rng.Next(3)==0) {
                    car.Finish=Career.Paints[rng.Next(Career.Paints.Length)].Color;
                    if (car.Model.Color==car.Model.Roof) car.Roof=car.Finish;
                }
            }
            return ad;
        }
        void AddPart(Spec spec, double wear, int price, Source src)
        {
            string pitch=src==Source.Paper?TakeLine(partLines,rng):PartLines[rng.Next(PartLines.Length)];
            Listing ad=Advert(src,price,pitch);
            ad.Part=Part.Create(spec,wear,Check.Unknown);
        }
        var all=Catalogue.Models.Values.ToArray();
        int CarCount()=>paper.Count(a=>a.Source==Source.Paper && a.Car!=null);
        void Advertise(Model model,bool starter)
        {
            if(starter && model.Id=="210") {
                var chevy=AddCar("210",.48,325,"265 V8. 3-speed. Runs rough.");
                chevy.Location="Bellflower"; chevy.Seller="Bud"; chevy.Floor=285; chevy.Car!.Patina=.66;
                chevy.Car.Tune.Mixture=3; chevy.Car.Tune.Timing=5; chevy.Car[Slot.Plugs].Wear=.69;
                chevy.Car[Slot.Tires].Wear=.56;
                return;
            }
            double wear=.14+rng.NextDouble()*.48;
            int price=Math.Max(150,(int)(model.Price*(1.17-.46*wear+rng.NextDouble()*.09)/5)*5);
            AddCar(model.Id,wear,starter?Math.Min(Career.StartingCash,price):price);
        }
        var listed=paper.Where(a=>a.Source==Source.Paper && a.Car!=null).Select(a=>a.Car!.ModelId).ToHashSet();
        if(career.Cars.Count==0) {
            var starters=all.Where(m=>m.Price<=Career.StartingCash && !listed.Contains(m.Id))
                .OrderBy(_=>rng.Next()).Take(Math.Min(3,Pages*CarsPerPage-CarCount())).ToArray();
            foreach(var m in starters) { Advertise(m,true); listed.Add(m.Id); }
        }
        // Walk a shuffled catalogue so even rare models come around within a week.
        var rotation=new Random(career.MarketSeed);
        rotation.Shuffle(all);
        for(int j=0;j<all.Length && CarCount()<Pages*CarsPerPage;j++) {
            var model=all[(day*11+j)%all.Length];
            if(listed.Add(model.Id))Advertise(model,false);
        }
        var car=career.Active ?? paper.First(a=>a.Car!=null).Car!;
        var shoppers=career.Active!=null ? new[]{car} : paper.Where(a=>a.Source==Source.Paper && a.Car!=null && a.Price<=Career.StartingCash)
            .Take(3).Select(a=>a.Car!).DefaultIfEmpty(car).ToArray();
        foreach(var src in new[]{Source.Paper, Source.Yard, Source.Swap}) {
            if (src==Source.Swap && !career.Weekend) continue;
            int n=src==Source.Paper ? Pages*PartsPerPage : 9;
            IEnumerable<Spec> choices=src==Source.Paper ? NewspaperParts(career,shoppers,rng) :
                shoppers.SelectMany(c=>Components.All.SelectMany(c.Shop)).DistinctBy(s=>s.Id)
                    .Where(Eligible).OrderBy(_=>rng.Next());
            foreach (var spec in choices) {
                if (paper.Count(x=>x.Source==src && x.Part!=null)>=n) break;
                if (paper.Any(x=>x.Source==src && x.Part?.Code==spec.Id)) continue;
                double wear=src==Source.Yard ? .42+rng.NextDouble()*.55 : .08+rng.NextDouble()*.58;
                var price=(int)Math.Max(2,spec.Price*((src==Source.Yard?.72:.82)-wear*.65));
                AddPart(spec,wear,price,src);
            }
        }
        var junk=all[(day*3+12)%all.Length];
        var donor=AddCar(junk.Id,.73,Math.Max(65,(int)(junk.Price*.39)), "Tow it home. Sold as a project.", Source.Yard);
        donor.Car![Slot.Ignition].Damage=1;
        donor.Car[Slot.Tires].Wear=.97;
        donor.Car[Slot.Tires].Warned=true;
        if (day==0) paper.Add(Offer(0,1,career.Rivals[1].Name,Part.Create(Catalogue.Parts["Intake/SBC/four"],.33,Check.Visual),
            30,"This came off a ’55. Thirty bucks and it’s yours."));
    }
}
