namespace Bellflower;

// One representative install per shift. The shop supplies both the car and
// the parts. Closing a ticket before the last step leaves the career alone.
public sealed class ShopShift
{
    readonly record struct Request(string Key,string Quote);
    static readonly (Slot Slot,Request First,Request Second)[] Tickets = [
        (Slot.Wheels, new("mag","Give me a set of five-spoke mags."), new("wire","I’d love a set of wire wheels.")),
        (Slot.Cleaner, new("mesh","Put a chrome air cleaner on it."), new("oil","I want the oil-bath air cleaner.")),
        (Slot.Cooling, new("deep","I tow a trailer. Fit the heavy-duty radiator."), new("stock","Keep it original. Factory radiator, please.")),
        (Slot.Tires, new("red","I want redline tires for cruise night."), new("white","Put some wide whitewalls on it.")),
        (Slot.Ignition, new("dual","Let’s try a dual-point distributor."), new("single","I need a fresh set of points and a coil.")),
        (Slot.Bars, new("traction","Fit a traction kit for the strip."), new("roll","I’d like a heavy anti-roll bar.")),
        (Slot.Plugs, new("std","Just a fresh set of standard plugs."), new("cold","I need cold plugs for race day.")),
        (Slot.Exhaust, new("dual","Dual pipes with mufflers, please."), new("pipe","Keep it quiet. Fit a single exhaust."))
    ];
    static readonly string[] Names = ["Alma","Roy","Jean","Sonny","Ruth","Ed","Sylvia","Benny","Dottie","Cal","Walt","Maggie","Frank","Lou","Joyce","Hank","Rosa"];
    readonly Career _career;
    readonly int _day;
    bool _picked;
    public int Number { get; }
    public int Pay { get; }
    public string Customer { get; }
    public string Quote { get; }
    public WorkOrder Order { get; }
    public Spec Left { get; }
    public Spec Right { get; }
    public bool NeedsPart => !Order.Done && Order.Current is {Anchor:"Lift",Remove:false};
    // The shop crew lifts the old assembly away as soon as it's loose.
    public int Steps => Order.Steps.Count-1;
    public int Step => Order.Stage+1-(Order.OldOff?1:0);
    public string Action => Order.Current.Anchor switch {
        "Lug" when Order.Current.Remove => "Remove the wheels",
        "Wing" when Order.Current.Remove => "Lift off the air cleaner",
        "Rad" => Order.Current.Remove?"Remove the radiator":"Tighten the radiator bolts",
        "Distributor" when Order.Current.Remove => "Remove the distributor",
        "Plug" => Order.Current.Remove?"Remove the plugs":"Tighten the plugs",
        "Pipe" => Order.Current.Remove?"Remove the exhaust":"Tighten the flange nuts",
        "LinkBolt" => Order.Current.Remove?"Remove the old links":"Tighten the link bolts",
        _ => Order.Action
    };
    public string Hint => Order.Current.Anchor switch {
        "Lug" => Order.Current.Remove?"The crew handles the other wheels while you work on this one.":
            "One turn tightens the full set in a star pattern.",
        "Wing" when Order.Current.Remove => "Undo the wing nut and lift the housing off the carburetor.",
        "Distributor" when Order.Current.Remove => "Mark the rotor position before you lift the distributor out.",
        "Plug" => "The crew labels the leads so each one goes back on the right plug.",
        "Pipe" => Order.Current.Remove?"Release the hangers and lower the old exhaust.":
            "Keep the pipes clear of the rear axle.",
        "LinkBolt" => "One turn handles the bolts at both ends of the links.",
        _ => Order.Current.Hint
    };

    public ShopShift(Career career)
    {
        _career=career;
        _day=career.Day;
        Number=career.Jobs+1;
        Pay=career.JobPay;
        // Retrying a ticket (even after reloading) gives the same request.
        var random=new Random(unchecked(career.MarketSeed*397+Number*7919));
        Customer=Names[(int)(((uint)career.MarketSeed+(uint)career.Jobs)%Names.Length)];
        var (slot,first,second)=Tickets[career.Jobs%Tickets.Length];
        var models=Catalogue.Models.Values.Where(m=>m.Id!=career.Active?.ModelId &&
            (slot!=Slot.Cleaner || m.Engine.Barrels<=4) &&
            (slot!=Slot.Exhaust || m.Engine.Cylinders==8)).ToArray();
        var car=Car.Create(models[random.Next(models.Length)],random.Next(),.32);
        var options=car.Shop(slot).ToArray();
        Spec PartFor(Request request)=>options.Single(s=>s.Key==request.Key);
        var request=random.Next(2)==0?first:second;
        Quote=request.Quote;
        (Left,Right)=random.Next(2)==0?(PartFor(first),PartFor(second)):(PartFor(second),PartFor(first));
        Order=new(car,slot,Part.Create(PartFor(request),builtYear:career.Date.Year));
    }

    public bool Advance(Spec? choice=null)
    {
        if(Order.Done || (NeedsPart ? choice!=Order.Replacement!.Spec : choice!=null))return false;
        if(NeedsPart)_picked=true;
        Order.Advance(true);
        if(!Order.Done && Order.Current is {Anchor:"Lift",Remove:true})Order.Advance();
        return true;
    }

    public string Finish()
    {
        if(!Order.Done || !_picked)return "Finish the install first.";
        if(_career.Jobs+1!=Number || _career.Day!=_day)return "This shift has ended.";
        // Keep the takeoff with the customer. No player inventory, learned
        // shortcuts or extra installation minutes pass through this path.
        var result=Order.Car.Change(Order.Slot,Order.Replacement,[Order.Replacement!]);
        if(result!="")return result;
        _career.LastJob=_day;
        _career.Jobs++;
        _career.Cash+=Pay;
        if(_career.OvernightShift)_career.NextDay();else _career.Spend(Career.ShiftMinutes);
        return "";
    }
}
