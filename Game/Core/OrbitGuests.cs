namespace Bellflower;

// Each visitor owns one car. Save their history by model so shuffling the
// arrivals never hands another driver their wins or their wear.
internal sealed record OrbitGuest(string Model,string Name,string Home,Route Route,
    int Rank,int Style,string Line)
{
    public const int First=13;
    public static readonly OrbitGuest[][] Groups=[
        // Early customs and hot rods
        [
            new("pickup","Al Webb","Norwalk",Route.Boulevard,0,0,"She hauled oranges this morning. The bed’s empty now."),
            new("deuce","Lou Vega","Whittier",Route.Harbor,1,6,"No top, no fenders. Just me and that flathead."),
            new("deluxe","Betty Ross","Gardena",Route.Bluff,0,1,"Dad taught me to double-clutch in this coupe."),
            new("willys","Tommy Reed","Paramount",Route.Harbor,0,4,"Go easy on the jokes until we get to the lights."),
            new("merc","Walt Kim","Long Beach",Route.Boulevard,0,2,"They say a Merc’s for cruising. I’ve heard enough of that."),
            new("old88","Pearl Brooks","Compton",Route.Harbor,1,5,"Let’s hear that Rocket wind out."),
            new("starliner","Ed Nolan","Downey",Route.Canyon,0,8,"Keep an eye on that long nose in the turns."),
            new("210","Connie Park","Lakewood",Route.Foundry,0,3,"My first paycheck went into this Chevy. So did the next six."),
            new("delivery","Leon Grant","Carson",Route.Foundry,0,10,"Last delivery’s done. Want to try the industrial road?"),
            new("belair","Gus Romero","Bellflower",Route.Boulevard,1,12,"I waxed her twice today. Try to keep the gravel down."),
            new("tbird","Rita Flores","Signal Hill",Route.Bluff,2,7,"Two seats and a clear stretch of coast. What else do you need?"),
            new("buick","Cliff Moss","Lynwood",Route.Harbor,1,0,"That Buick’s heavy, but she gets up and goes."),
            new("biscayne","Mae Turner","San Pedro",Route.Boulevard,1,11,"Plain wheels, plain paint. That suits me fine.")
        ],
        // Wagons, compacts and touring cars
        [
            new("falcon","Hank Ward","Artesia",Route.Canyon,1,8,"I know a shortcut. Tonight we’ll take the long way."),
            new("elcamino","Jess Ortiz","Long Beach",Route.Foundry,1,4,"I left my tools at the shop. That’s a hundred pounds right there."),
            new("f85","Nell Price","Whittier",Route.Boulevard,1,9,"Folded the back seat down. Think that makes her faster?"),
            new("comet","Sam Ford","Carson",Route.Harbor,1,2,"I’ve been working on my launch since the strip opened."),
            new("signet","Annie Lee","Norwalk",Route.Canyon,1,5,"The little Valiant earns her keep in the bends."),
            new("tempest","Vic Carter","Paramount",Route.Foundry,1,10,"All that room in back and I still left my spare at home."),
            new("catalina","June Scott","Gardena",Route.Bluff,1,3,"I can hear the ocean until the secondaries open."),
            new("galaxie","Cal James","Compton",Route.Harbor,2,6,"Give that big Ford a little room at the far end."),
            new("d330","Kit Chen","Lakewood",Route.Boulevard,1,1,"The Dodge still wears its hubcaps. I like it that way."),
            new("savoy","Norm Bell","Bellflower",Route.Harbor,1,12,"The Savoy and I could use one more time slip."),
            new("riviera","Irene West","Downey",Route.Bluff,2,7,"I’ll buy the shakes if you can beat the Riviera."),
            new("avanti","Phil Mason","Signal Hill",Route.Canyon,2,0,"You don’t see many Avantis up here. Let’s give them a show."),
            new("cougar","Lola Banks","San Pedro",Route.Boulevard,2,11,"Watch those headlights disappear when I get out in front.")
        ],
        // Late-model performance cars
        [
            new("camaro","Lenny Porter","Bellflower",Route.Harbor,2,4,"I can still smell the rubber from my last pass."),
            new("dart","Pat Diaz","Artesia",Route.Foundry,2,9,"A 340 in a little Dart makes for a short trip."),
            new("firebird","Marvin Cole","Compton",Route.Boulevard,3,6,"I’ll take the outside lane. You pick the bet."),
            new("amx","Tess Martin","Whittier",Route.Canyon,2,3,"That short wheelbase keeps me busy up in the hills."),
            new("javelin","Stan Hayes","Lynwood",Route.Bluff,2,8,"A couple of miles along the coast ought to settle it."),
            new("442","Bonnie Shaw","Lakewood",Route.Harbor,3,1,"See that Olds? I’ve been saving my best run for tonight."),
            new("fairlane","Don Ellis","Norwalk",Route.Boulevard,2,2,"I came straight from the Ford lot. Still in my work clothes."),
            new("gtx","Curt Brooks","Long Beach",Route.Harbor,3,10,"Four hundred forty cubes. You sure about this?"),
            new("coronet","Rose Alvarez","Downey",Route.Foundry,3,7,"The mill whistle just blew. We’ve got the road to ourselves."),
            new("torino","Pete Fox","San Pedro",Route.Bluff,2,12,"Let’s stretch the Torino’s legs before the fog comes in."),
            new("gs","Diane Stone","Paramount",Route.Canyon,3,5,"I know exactly where to lift before that first bend."),
            new("gp","Wayne Holt","Gardena",Route.Boulevard,3,0,"I’ve got a long hood and a short wait for the green."),
            new("cyclone","Alice Tran","Carson",Route.Harbor,3,11,"I came for a clean pass against somebody quick.")
        ]
    ];
    public static readonly OrbitGuest[] All=Groups.SelectMany(g=>g).ToArray();
    public static OrbitGuest At(int id)=>All[id-First];

    public Rival Create(Career game)
    {
        var model=Catalogue.Models[Model];
        var random=new Random(unchecked(game.MarketSeed*397+Array.IndexOf(All,this)*137));
        var car=Car.Create(model,random.Next(),.14+.07*(3-Rank)+random.NextDouble()*.06);
        car.Plate=Registration.Issue(model,random,Registration.InUse(game));
        Customize(car);
        return new(){Name=Name,Home=Home,Car=car,Line=Line,Route=Route,Rank=Rank,Club=-1};
    }

    // Keep the sleepers understated. Parts here are real shop items, so the
    // car that pulls up has the same equipment in inspection and on the road.
    void Customize(Car car)
    {
        void Fit(Slot slot,string key)
        {
            var part=car.Shop(slot).Single(s=>s.Key==key);
            car.Fitted[slot]=Part.Create(part,.06,builtYear:1969);
        }
        const string ivory="efe4ca",black="191b20";
        switch(Model) {
            case "deuce": Fit(Slot.Headers,"long");Fit(Slot.Ignition,"dual");break;
            case "merc":
                car.Finish="711929";car.Roof=ivory;
                Fit(Slot.Wheels,"spinner");break;
            case "210": car.Livery=5;car.Trim=ivory;Fit(Slot.Tires,"white");break;
            case "delivery": car.Livery=4;car.Trim=ivory;break;
            case "belair": Fit(Slot.Wheels,"wire");Fit(Slot.Cleaner,"mesh");break;
            case "falcon": Fit(Slot.Shocks,"firm");Fit(Slot.Bars,"roll");break;
            case "comet": Fit(Slot.Wheels,"mag");Fit(Slot.Shocks,"drag");break;
            case "tempest": Fit(Slot.Ignition,"dual");Fit(Slot.Headers,"long");break;
            case "galaxie": Fit(Slot.Wheels,"steel");Fit(Slot.Headers,"long");break;
            case "savoy":
                car.Finish=car.Roof="767477";car.Scoop=true;
                Fit(Slot.Bars,"traction");break;
            case "camaro": car.Livery=1;car.Trim=black;Fit(Slot.Tires,"wide");break;
            case "dart": car.Livery=3;car.Trim=black;Fit(Slot.Ignition,"dual");break;
            case "firebird": car.Livery=2;car.Trim=ivory;Fit(Slot.Cleaner,"mesh");break;
            case "amx": car.Livery=1;car.Trim=ivory;Fit(Slot.Shocks,"firm");break;
            case "javelin": car.Livery=2;car.Trim=black;Fit(Slot.Wheels,"mag");break;
            case "442": Fit(Slot.Headers,"long");Fit(Slot.Bars,"traction");break;
            case "gtx": car.Scoop=true;Fit(Slot.Wheels,"mag");Fit(Slot.Cleaner,"mesh");break;
            case "gs": Fit(Slot.Shocks,"firm");Fit(Slot.Bars,"roll");break;
            case "cyclone": car.Livery=2;car.Trim=black;Fit(Slot.Tires,"wide");break;
        }
    }
}

public sealed partial class Career
{
    public int OrbitVisits { get; set; }
    public Dictionary<string,Rival> Guests { get; set; }=[];
    // Browsing cars is free. Only a guest who has raced needs a save record.
    readonly Dictionary<int,Rival> _visiting=[];
    internal IEnumerable<Car> VisitingCars=>_visiting.Values.Select(driver=>driver.Car);
    public Rival Driver(int id)
    {
        if(id<OrbitGuest.First)return Rivals[id];
        var guest=OrbitGuest.At(id);
        if(Guests.TryGetValue(guest.Model,out var known))return known;
        if(!_visiting.TryGetValue(id,out var driver))
            _visiting[id]=driver=guest.Create(this);
        return driver;
    }
    public void ArriveAtOrbit()
    {
        VisitDiner();
        _visiting.Clear();
        OrbitVisits++;
    }
}
