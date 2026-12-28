using System.Text.Json.Serialization;

namespace Bellflower;

public enum Slot
{
    Block, Pistons, Heads, Cam, Intake, Carb, Cleaner, Ignition, Plugs, Headers, Exhaust,
    Cooling, Clutch, Gearbox, Axle, Diff, Brakes, Springs, Shocks, Bars, Wheels, Tires
}

public static class Components
{
    public static readonly string[] Names = [
        "Engine", "Pistons", "Cylinder heads", "Camshaft", "Intake", "Carburetor", "Air cleaner",
        "Ignition", "Spark plugs", "Exhaust manifolds", "Exhaust", "Cooling", "Clutch or converter",
        "Transmission", "Rear gears", "Differential", "Brakes", "Springs", "Shocks", "Suspension links", "Wheels", "Tires"
    ];
    public static readonly Slot[] All = Enum.GetValues<Slot>();
    public static readonly string[] Sections = ["Induction", "Engine", "Driveline", "Chassis", "Wheels"];
    public static readonly Slot[][] Groups = [
        [Slot.Cleaner,Slot.Carb,Slot.Intake,Slot.Headers,Slot.Exhaust],
        [Slot.Block,Slot.Pistons,Slot.Heads,Slot.Cam,Slot.Ignition,Slot.Plugs,Slot.Cooling],
        [Slot.Clutch,Slot.Gearbox,Slot.Axle,Slot.Diff],
        [Slot.Springs,Slot.Shocks,Slot.Bars,Slot.Brakes],
        [Slot.Wheels,Slot.Tires]
    ];
    public static string Label(this Slot slot) => Names[(int)slot];
    public static string Label(this Condition condition) => condition switch {
        Condition.Sound => "Good",
        Condition.Used => "Okay",
        Condition.Critical => "Very worn",
        _ => condition.ToString()
    };
    public static int Page(this Slot slot) => Array.FindIndex(Groups, group => group.Contains(slot));
    public static bool OnEngine(this Slot slot) => slot <= Slot.Gearbox && slot != Slot.Exhaust;
    public static bool Inside(this Slot slot) => slot is Slot.Block or Slot.Pistons or Slot.Cam or Slot.Heads or Slot.Clutch or Slot.Gearbox or Slot.Diff;
    public static bool Consumable(this Slot slot) => slot is Slot.Tires or Slot.Plugs or Slot.Cleaner;
    public static string Fault(this Slot slot) => slot switch {
        Slot.Block => "Oil pressure drops at speed", Slot.Pistons => "Blue smoke on acceleration", Slot.Cam => "Valves clatter",
        Slot.Heads => "Compression falls", Slot.Intake => "Vacuum leak", Slot.Carb => "Stumble on throttle",
        Slot.Cleaner => "Airflow drops", Slot.Ignition => "Timing wanders", Slot.Plugs => "Misfire under load",
        Slot.Headers or Slot.Exhaust => "Exhaust leak", Slot.Cooling => "Temperature climbs",
        Slot.Clutch => "Engine flares between shifts", Slot.Gearbox => "Slow shifts", Slot.Axle or Slot.Diff => "Rear end whines",
        Slot.Brakes => "Longer stops", Slot.Tires => "Little tread left", Slot.Wheels => "Vibration at speed",
        _ => "Car leans and wanders"
    };
}

public sealed record Spec(Slot Slot, string Fit, string Key, string Name, string Details, int Price, int Grade, double Value)
{
    public string Id => $"{Slot}/{Fit}/{Key}";
    public static bool IsAuto(string box) => box is "A" or "R" or "P" or "H" or "D";
    public string Mates => Slot switch {
        Slot.Carb => $"{Fit} barrels", Slot.Intake => $"{Fit}  /  {Value} barrels", Slot.Gearbox => Fit + " bellhousing", _ => Fit
    };
}

public enum Condition { Sound, Used, Worn, Critical, Failed }
public enum Check { Unknown, Visual, Tested }

public sealed class Part
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = "";
    // Cosmetic provenance survives a swap. Older saves and unmarked used
    // parts have no known year and still show their mechanical wear.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)]
    public int BuiltYear { get; set; }
    public double Wear { get; set; }
    public double Damage { get; set; }
    public double Heat { get; set; }
    public double Miles { get; set; }
    public double SinceService { get; set; }
    public int Rebuilds { get; set; }
    public bool Warned { get; set; }
    public Check Check { get; set; }
    public List<Part> Attached { get; set; } = [];
    [JsonIgnore] public Spec Spec => Catalogue.Parts[Code];
    [JsonIgnore] public Slot Slot => Spec.Slot;
    [JsonIgnore] public double Health => Math.Clamp(1 - Wear - Damage, 0, 1);
    [JsonIgnore] public Condition State => Health switch { <=0 => Condition.Failed, <=.15 => Condition.Critical, <=.4 => Condition.Worn, <=.75 => Condition.Used, _ => Condition.Sound };
    [JsonIgnore] public bool Visible => Check == Check.Tested || Check == Check.Visual && !Slot.Inside() || Warned || State == Condition.Failed;
    [JsonIgnore] public string Reading => !Visible ? (Check == Check.Visual ? "Needs test" : "Unchecked") : Check == Check.Tested ? $"{State.Label()}  {Math.Ceiling(Health * 100)}%" : State.Label();
    [JsonIgnore] public int Worth => Math.Max(1, (int)Math.Round(Spec.Price * (.07 + .61 * Health * Health)));
    [JsonIgnore] public int Value => Slot == Slot.Block && Attached.Count == 0 ? Worth / 2 : Worth;
    [JsonIgnore] public int Cost => Slot.Consumable() ? Spec.Price : Math.Max(3, (int)Math.Ceiling(Spec.Price * (.055 + (1 - Health) * .48)));
    [JsonIgnore] public bool Overdue => SinceService >= 12;
    [JsonIgnore] public double Defect => Math.Clamp((.52 - Health) / .52, 0, 1);

    public static Part Create(Spec s, double wear = 0, Check check = Check.Tested, int builtYear = 0)
    {
        Part p = new() {Code = s.Id, Wear = wear, Check = check, Warned = wear >= .85, BuiltYear = builtYear};
        if (s.Slot == Slot.Block)
            p.Attached = Catalogue.Stock["crate-" + s.Key].Where(x => x.Slot.OnEngine() && x.Slot != Slot.Block)
                .Select(x => Create(x, wear, check, builtYear)).ToList();
        return p;
    }
    public void Service() { SinceService = 0; Check = Check.Tested; }
    public void Rebuild()
    {
        Rebuilds++; Damage = 0; Wear = Math.Min(Wear, Math.Min(.2, .025 * Rebuilds));
        Heat = 0; Warned = false; Service();
    }

    // Moderate use must give the driver at least one return to the garage after a warning.
    public void Use(double miles, double strain, double shock, double heat, bool allowFailure, double dt)
    {
        Heat += (heat - Heat) * (1 - Math.Exp(-dt / (heat > Heat ? 6 : 24)));
        Miles += miles;
        SinceService += miles;
        if (Health <= 0) return;
        var service = 1 + Math.Clamp((SinceService - 12) / 12, 0, .6);
        var previousWear = Wear;
        Wear += strain * service * (1 + Math.Max(0, Heat - .86) * 3);
        Damage += shock;
        if (Health <= .15) Warned = true;
        if (Health <= .01 && !allowFailure && shock <= 0) Wear = Math.Max(previousWear,.99 - Damage);
        if (Health <= .00001 && (allowFailure || shock > 0)) {
            // A final tick can overshoot 100% wear. Keep both fields valid for saving
            // and make 1 - Wear - Damage exactly zero for worn and broken parts alike.
            Wear = Math.Min(Wear,1);
            Damage = 1 - Wear;
        }
    }
}

public sealed class Tune
{
    public int Timing { get; set; }
    public int Mixture { get; set; } = 0;
    public int Idle { get; set; } = 700;
    public int Pressure { get; set; } = 28;
    public int Launch { get; set; } = 1850;
    public int Shift { get; set; }
    public static Tune Factory(EngineSpec e) => new() {
        Timing = e.Timing, Shift = (int)(e.Limit * .0095) * 100, Idle = e.Early ? 550 : 700,
        Launch = e.Limit < 3900 ? 1300 : 1850
    };
    public Tune Copy() => (Tune)MemberwiseClone();
}

public sealed class Car
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ModelId { get; set; } = "";
    public string Plate { get; set; } = "";
    public string Finish { get; set; } = "";
    public string Roof { get; set; } = "";
    public string Trim { get; set; } = "39312e";
    public int Livery { get; set; }
    public bool Scoop { get; set; }
    public bool Blackout { get; set; }
    public double Patina { get; set; }
    public BodyDamage Panels { get; set; } = new();
    // Old saves and used stock carry the road film that used to be baked
    // into their paint. Once washed, zero is a persistent, distinct value.
    double? _roadDirt;
    public double RoadDirt {
        get => _roadDirt ?? Math.Clamp(Patina*.62,0,1);
        set => _roadDirt=Math.Clamp(value,0,1);
    }
    public const int DrySeconds=90;
    public int WetSeconds { get; set; }
    internal void PickUpDirt(double metres)
    {
        if(metres<=0)return;
        // A strip pass leaves a light film. Longer runs throw up more spray.
        RoadDirt+=(1-RoadDirt)*(.14+.15*Math.Min(1,metres/2000));
    }
    public double Odometer { get; set; }
    public int Starts { get; set; }
    public int Wins { get; set; }
    public Tune Tune { get; set; } = new();
    public Dictionary<Slot,Part> Fitted { get; set; } = new();
    [JsonIgnore] public Model Model => Catalogue.Models[ModelId];
    [JsonIgnore] public EngineSpec Engine => Catalogue.Engines[this[Slot.Block].Spec.Key];
    [JsonIgnore] public Part this[Slot slot] => Fitted[slot];
    public int Grade(Slot s) => Fitted.GetValueOrDefault(s)?.Spec.Grade ?? 0;
    [JsonIgnore] public string Box => Fitted.TryGetValue(Slot.Gearbox,out Part? g) ? g.Spec.Key : "";
    [JsonIgnore] public bool Auto => Spec.IsAuto(Box);
    [JsonIgnore] public string Badge => $"{Engine.Short}   /   {(Box.Length == 0 ? "No gearbox" : Box == "R" ? "Race auto" : Auto ? "Automatic" : Box == "3" ? "3-speed" : "4-speed")}";
    [JsonIgnore] public string Issue {
        get {
            foreach (var slot in Components.All) {
                if (!Fitted.TryGetValue(slot, out Part? p)) return $"Fit the {slot.Label().ToLowerInvariant()}.";
                if (p.State == Condition.Failed) return $"{slot.Label()} failed. Repair or replace it.";
            }
            return "";
        }
    }
    [JsonIgnore] public bool Running => Issue == "";
    [JsonIgnore] public Part? Weakest => Fitted.Values.MinBy(p => p.Health);
    [JsonIgnore] public int SalePrice {
        get {
            int stock = Catalogue.Stock[ModelId].Sum(s => s.Price);
            int changed = Fitted.Values.Sum(p => p.Spec.Price) - stock;
            double health = Fitted.Values.Average(p => p.Health);
            return Math.Max(35, (int)((Model.Price * (.3 + .6 * health) + changed * .42 + 35 * (1-Patina)) * (Running ? 1 : .6))
                - Panels.Price());
        }
    }

    public static Car Create(Model m, int seed = 0, double wear = 0, Check check = Check.Tested)
    {
        Random rng = new(seed);
        Car car = new() { ModelId = m.Id, Plate = m.Plate, Finish = m.Color, Roof = m.Roof, Tune = Tune.Factory(m.Engine),
            Patina = wear, Odometer = wear == 0 ? 0 : (1969 - m.Year + 1) * rng.Next(2300,8300) };
        foreach (var spec in Catalogue.Stock[m.Id]) {
            double v = Math.Clamp(wear * (.45 + rng.NextDouble() * .9), 0, .79);
            car.Fitted.Add(spec.Slot, new() { Code = spec.Id, BuiltYear = m.Year, Wear = v, Check = check, Miles = car.Odometer * .35, SinceService = v * 15 });
        }
        return car;
    }
    // UI previews change only tune and finish fields. The installed parts remain
    // shared and read-only until the player accepts a change.
    public Car Preview()
    {
        var preview=(Car)MemberwiseClone();
        preview.Tune=Tune.Copy();
        preview.Panels=Panels.Copy();
        return preview;
    }
    public string FitIssue(Spec s)
    {
        if (s.Slot == Slot.Block)
            return Catalogue.Accepts(Model, Catalogue.Engines[s.Key]) ? "" : $"No mounts for the {Model.Name}.";
        var fit = s.Slot switch {
            Slot.Intake or Slot.Heads or Slot.Cam or Slot.Ignition or Slot.Plugs or Slot.Headers or Slot.Cooling => Engine.Family,
            Slot.Pistons => Engine.Id,
            Slot.Carb => Fitted.TryGetValue(Slot.Intake, out Part? intake) ? $"{intake.Spec.Value:0}" : "intake first",
            Slot.Cleaner => "round",
            Slot.Clutch or Slot.Gearbox => Engine.Bell,
            _ => Model.Chassis
        };
        if (s.Slot == Slot.Carb && fit == "intake first") return "Fit the intake first.";
        if (fit != s.Fit)
            return s.Slot switch {
                Slot.Carb => $"Needs a {s.Fit}-barrel intake.",
                Slot.Pistons => $"Fits the {Catalogue.Engines[s.Fit].Label}.",
                Slot.Clutch or Slot.Gearbox => $"Needs a {s.Fit} bellhousing.",
                _ => $"Fits {s.Fit}."
            };
        if (s.Slot == Slot.Clutch && Box.Length > 0 && (s.Value == 1) != Auto)
            return Auto ? "This gearbox takes a converter." : "This gearbox takes a clutch.";
        return "";
    }

    public IEnumerable<Spec> Shop(Slot slot) => Catalogue.BySlot[slot].Where(s => FitIssue(s) == "")
        .OrderBy(s => s.Price).ThenBy(s => s.Name);

    public Slot[] DetachFor(Slot slot, Spec? next = null)
    {
        if (slot == Slot.Block) return Components.All.Where(s => s.OnEngine() && Fitted.ContainsKey(s)).ToArray();
        List<Slot> items = [];
        if (slot == Slot.Intake && Fitted.TryGetValue(Slot.Carb, out Part? carb) &&
            (next == null || carb.Spec.Fit != $"{next.Value:0}")) items.Add(Slot.Carb);
        if (slot == Slot.Gearbox && Fitted.TryGetValue(Slot.Clutch, out Part? clutch) &&
            (next == null || (clutch.Spec.Value == 1) != Spec.IsAuto(next.Key))) items.Add(Slot.Clutch);
        if (Fitted.ContainsKey(slot)) items.Add(slot);
        return items.ToArray();
    }

    public string Change(Slot slot, Part? next, List<Part> shelf)
    {
        if (next == null && slot == Slot.Block) return "Select a replacement engine first.";
        if (next != null) {
            if (!shelf.Contains(next) || next.Slot != slot) return "Part unavailable.";
            var reason = FitIssue(next.Spec);
            if (reason.Length > 0) return reason;
            if (next.State == Condition.Failed) return "Rebuild this part before fitting it.";
        }
        var old = DetachFor(slot, next?.Spec).Select(s => this[s]).ToList();
        foreach (var p in old) Fitted.Remove(p.Slot);
        if (slot == Slot.Block) {
            var outgoing = old.First(p => p.Slot == Slot.Block);
            outgoing.Attached = old.Where(p => p != outgoing).ToList();
            shelf.Add(outgoing);
        } else shelf.AddRange(old);
        if (next != null) {
            shelf.Remove(next); Fitted[slot] = next;
            if (slot == Slot.Block) {
                foreach (var p in next.Attached) Fitted[p.Slot] = p;
                next.Attached.Clear();
                Tune = Tune.Factory(Engine);
            }
        }
        return "";
    }
}
