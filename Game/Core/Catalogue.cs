using System.Globalization;

namespace Bellflower;

public sealed record EngineSpec(string Id, string Family, string Bell, int Cubes, string Layout, int HP, int PowerPeak,
    int Torque, int TorquePeak, int Limit, int Barrels, double Compression, int Pounds, string Color, string Name)
{
    public string Short => $"{Cubes} {Layout}";
    public string Label => $"{Cubes} {Name} {Layout}";
    public int Cylinders => Layout == "V8" ? 8 : Layout == "I6" ? 6 : 4;
    public bool Early => Family.Contains("flathead") || Family is "Model A" or "Go Devil";
    public int Timing => Early ? 4 : Compression > 10 ? 10 : 8;
}

public sealed record Model(string Id, int Year, string Make, string Name, string Shape, double Length, double Width,
    double Height, double Wheelbase, double Overhang, double Tire, int Pounds, string EngineId, string Gearbox,
    double Axle, int Price, string Color, string Roof, string Nose, string Lamps, string Plate)
{
    public string Title => $"{Year} {Make} {Name}";
    public string Short => $"’{Year % 100} {Name}";
    public string Brand => Make switch {
        "Chevrolet" => "Chevy", "Ford" or "Mercury" => "Ford", "Plymouth" or "Dodge" => "Mopar",
        "Rambler" => "AMC", _ => Make };
    public EngineSpec Engine => Catalogue.Engines[EngineId];
    public double FrontZ => (Overhang - Length / 2) * .0254;
    public double RearZ => FrontZ + Wheelbase * .0254;
    public double Radius => Tire * .0127;
    public const string FordPickup="Ford F-100";
    public string Chassis => Id=="f100" ? FordPickup : Year < 1942 ? "Hot rod" : $"{Brand} {(Wheelbase <= 111 ? "compact" : Wheelbase >= 118 ? "full-size" : "intermediate")}";
}

public static class Catalogue
{
    public static readonly Dictionary<string, EngineSpec> Engines = new();
    public static readonly Dictionary<string, Model> Models = new();
    public static readonly Dictionary<string, Spec> Parts = new();
    public static readonly Dictionary<string, Spec[]> Stock = new();
    public static readonly Dictionary<Slot, Spec[]> BySlot = new();
    static int I(string t) => int.Parse(t, CultureInfo.InvariantCulture);
    static double F(string t) => double.Parse(t, CultureInfo.InvariantCulture);
    static IEnumerable<string[]> Rows(string s) => s.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Where(x => !x.StartsWith('#')).Select(x => x.Split('|'));

    public static void Load(string engines, string vehicles)
    {
        Engines.Clear(); Models.Clear(); Parts.Clear(); Stock.Clear(); BySlot.Clear();
        foreach (var f in Rows(engines))
            Engines.Add(f[0], new(f[0],f[1],f[2],I(f[3]),f[4],I(f[5]),I(f[6]),I(f[7]),I(f[8]),I(f[9]),I(f[10]),F(f[11]),I(f[12]),f[13],f[14]));
        foreach (var f in Rows(vehicles))
            Models.Add(f[0], new(f[0],I(f[1]),f[2],f[3],f[4],F(f[5]),F(f[6]),F(f[7]),F(f[8]),F(f[9]),F(f[10]),I(f[11]),f[12],f[13],F(f[14]),I(f[15]),f[16],f[17],f[18],f[19],f[20]));
        foreach (var m in Models.Values) Stock.Add(m.Id, Build(m, m.Engine, m.Gearbox));
        foreach (var e in Engines.Values)
        {
            var source = Models.Values.FirstOrDefault(m => m.EngineId == e.Id)
                ?? Models.Values.First(m => m.Engine.Bell == e.Bell);
            Stock.Add("crate-" + e.Id, Build(source, e, e.Id == source.Engine.Id ? source.Gearbox : "4"));
        }
        foreach (var slot in Enum.GetValues<Slot>()) BySlot.Add(slot, Parts.Values.Where(s => s.Slot == slot).ToArray());
    }

    public static bool Accepts(Model m, EngineSpec e)
    {
        if (m.EngineId == e.Id) return true;
        if (m.Year < 1942 || m.Id is "merc" or "starliner" or "old88")
            return e.Id is "c265" or "c283" or "c327" or "c350" or "flat24" or "flat255" or "f289" or "m426" or "o303";
        return m.Brand switch {
            "Chevy" => e.Family == "SBC" || (e.Family == "BBC" && m.Id != "nova"),
            "Ford" => e.Family == "Windsor" || (e.Family == "FE" && m.Wheelbase > 110 && m.Year >= 1957)
                || (e.Family == "Ford Y" && m.Year < 1964),
            "Mopar" => e.Family == "LA" || (m.Wheelbase > 111 && e.Bell == "Mopar B/RB") || (m.Id == "barracuda" && e.Id == "m383"),
            "AMC" => e.Family == "AMC",
            _ => m.Engine.Family == e.Family || m.Engine.Bell == e.Bell && m.Brand == Models.Values.FirstOrDefault(v => v.EngineId == e.Id)?.Brand
        };
    }

    static Spec[] Build(Model m, EngineSpec e, string box)
    {
        var stock = new Dictionary<Slot, Spec>();
        void Add(Slot slot, string fit, string key, string name, string details, int price, int grade = 0, double value = 0, bool first = false)
        {
            var s = new Spec(slot, fit, key, name, details, price, grade, value);
            Parts.TryAdd(s.Id, s);
            if (!stock.ContainsKey(slot) || first) stock[slot] = Parts[s.Id];
        }
        var engine = e.Family;
        var c = m.Chassis;
        bool pickup=c==Model.FordPickup;
        var bell = e.Bell;
        var v8 = e.Cylinders == 8;
        var early = e.Early;
        var b = e.Barrels;
        var cf = e.Cubes < 300 ? 465 : e.Cubes < 370 ? 600 : 750;
        var isAuto = Spec.IsAuto(box);
        Add(Slot.Block, bell, e.Id, e.Label, $"{e.HP} hp  /  {e.Torque} lb-ft. Includes induction, cooling and a matching gearbox.", 245 + e.HP * 2, 0, e.Cubes);
        Add(Slot.Pistons, e.Id, "cast", "Stock pistons and rings", $"{e.Compression:0.##} to 1 compression. Quiet at idle.", 46);
        Add(Slot.Pistons, e.Id, "forged", "Forged piston set", "Handles boost. Adds half a point of compression.", 103, 1);
        Add(Slot.Pistons, e.Id, "dome", "High-compression pistons", "Adds one point of compression. Watch for knock.", 127, 2);
        Add(Slot.Heads, engine, "iron", early ? "Cast-iron heads" : "Factory head set", "Stock combustion chambers and port size.", 63);
        Add(Slot.Heads, engine, "port", early ? "Finned alloy heads" : "Ported heads", "Improves flow above 3,000 rpm.", 143, 1);
        if (!early) Add(Slot.Heads, engine, "big", "Competition heads", "Large valves trade low-end pull for top speed.", 227, 2);
        Add(Slot.Cam, engine, "factory", "Stock cam and lifters", "Smooth idle. Broad torque curve.", 35);
        Add(Slot.Cam, engine, "street", "Street cam and lifters", "More lift. Pulls harder through the middle gears.", 64, 1);
        Add(Slot.Cam, engine, "solid", "Solid-lifter race cam", "Rough idle. Moves the power band up 700 rpm.", 110, 2);
        Add(Slot.Intake, engine, "stock"+b, b == 8 ? "Factory dual-quad manifold" : $"Factory {b}-barrel intake", "Cast manifold with factory runners.", 41, 0, b);
        if (v8 && b != 4) Add(Slot.Intake, engine, "four", "4-barrel intake", "Takes one 4-barrel carb. Best with dual exhaust.", 59, 1, 4);
        if (v8) {
            Add(Slot.Intake, engine, "rise", "High-rise 4-barrel intake", "Long runners for high rpm. Takes one 4-barrel carb.", 92, 2, 4);
            Add(Slot.Intake, engine, "trips", "Three-deuce manifold", "Three 2-barrel carbs on a common linkage.", 115, 2, 6);
            if (!early) Add(Slot.Intake, engine, "blower", "6-71 blower and drive", "Dual quads. High heat and cylinder pressure. Run forged pistons.", 510, 3, 8);
        } else Add(Slot.Intake, engine, "twos", "Twin choke manifold", "Takes one 2-barrel carb.", 55, 1, 2);
        Add(Slot.Carb, "1", "one", "Single-barrel carburetor", "Small venturi for easy starting.", 21, 0, 160, b == 1);
        Add(Slot.Carb, "2", "two", "2-barrel carburetor", "Good response at low speed.", 35, 0, 300, b == 2);
        Add(Slot.Carb, "2", "big", "350 CFM 2-barrel", "Larger throttle bores, stock footprint.", 48, 1, 350);
        foreach (int flow in new[]{465,600,750,850})
            Add(Slot.Carb, "4", "v"+flow, $"{flow} CFM 4-barrel", flow > 600 ? "Mechanical secondaries. Built for large V8s." : "Vacuum secondaries for a smooth launch.", 51+(flow-465)/7, flow > 600 ? 2 : 1, flow, b == 4 && cf == flow);
        Add(Slot.Carb, "6", "tri", "Three linked 2-barrels", "Center carb for cruising. All six open at full throttle.", 167, 2, 800, b == 6);
        Add(Slot.Carb, "8", "dual", "Twin 4-barrel set", "A matched pair with progressive linkage.", 220, 3, 1050, b == 8);
        Add(Slot.Cleaner, "round", "oil", m.Year <= 1957 ? "Oil-bath air cleaner" : "Stock air cleaner", "Keeps grit out of the engine.", 11);
        Add(Slot.Cleaner, "round", "mesh", "Open chrome air cleaner", "Less restriction at full throttle.", 23, 1);
        Add(Slot.Ignition, engine, "single", "Points distributor and coil", "Factory advance curve. Check the points regularly.", 24);
        Add(Slot.Ignition, engine, "dual", "Dual-point distributor", "High-output coil keeps the spark steady at speed.", 45, 1);
        Add(Slot.Plugs, engine, "std", "Standard spark plugs", "Normal heat range. Check color after a run.", 5);
        Add(Slot.Plugs, engine, "cold", "Cold racing plugs", "Resist knock under boost. Can foul at idle.", 9, 1);
        Add(Slot.Headers, engine, "cast", "Cast exhaust manifolds", "Quieter than tube headers.", 38);
        Add(Slot.Headers, engine, "long", "Long-tube headers", "Better cylinder scavenging above midrange.", 77, 1);
        Add(Slot.Exhaust, c, "pipe", "Single exhaust", "Stock pipe and muffler.", 24);
        if (v8) {
            Add(Slot.Exhaust, c, "dual", "Dual exhaust and mufflers", "Less back pressure. Deeper exhaust note.", 47, 1, 0, b >= 4);
            Add(Slot.Exhaust, c, "cut", "Dual pipes with cutouts", "Open pipes for maximum flow at speed.", 66, 2);
        }
        Add(Slot.Cooling, engine, "stock", "Factory radiator", "Stock core and belt-driven fan.", 36);
        Add(Slot.Cooling, engine, "deep", "Heavy-duty radiator", "A larger core carries heat away faster.", 72, 1);
        Add(Slot.Clutch, bell, "disc", "Street clutch", "Smooth engagement. Slips under high torque.", 38);
        Add(Slot.Clutch, bell, "race", "Heavy-duty clutch", "Holds more torque. Engages abruptly.", 74, 1);
        Add(Slot.Clutch, bell, "fluid", "Stock torque converter", "Multiplies torque off the line. Automatic only.", 48, 0, 1, isAuto);
        Add(Slot.Clutch, bell, "stall", "High-stall converter", "Launch at higher rpm. Produces more heat.", 124, 1, 1);
        Add(Slot.Gearbox, bell, "3", "3-speed manual", "Wide ratios. Clutch required.", 86);
        Add(Slot.Gearbox, bell, "4", "4-speed manual", "Closer spacing keeps the engine on the cam.", 165, 1, 0, box == "4");
        Add(Slot.Gearbox, bell, "M", "Close-ratio 4-speed", "Long first gear. Best with a short rear axle.", 248, 2);
        Add(Slot.Gearbox, bell, "A", "3-speed automatic", "Shifts under load. Requires a torque converter.", 178, 1, 0, box == "A");
        Add(Slot.Gearbox, bell, "R", "Race 3-speed automatic", "A shift kit firms up changes. Pair it with a high-stall converter for the strip.", 325, 2);
        if (box is "H" or "P" or "D")
            Add(Slot.Gearbox, bell, box, box == "H" ? "Hydra-Matic automatic" : box == "P" ? "Powerglide automatic" : "Dynaflow automatic", "Factory automatic. Uses a fluid coupling or converter.", 125, 0, 0, true);
        // Earlier saves grouped the short-bed truck with the Falcon. Keep those
        // ratios available as replacements when loading a modified truck.
        double[] fordRatios=pickup||c=="Ford compact"?[3.00,3.10,3.25,3.92]:[];
        foreach (double r in new[]{m.Axle, 3.08, 3.55, 3.73, 4.11, 4.56}.Concat(fordRatios).Distinct())
            Add(Slot.Axle, c, r.ToString("0.00", CultureInfo.InvariantCulture), $"{r:F2} rear gears", r >= 4 ? "Quick launches. High rpm on the highway." : "Lower numbers give more road speed per rpm.", 53, 0, r);
        Add(Slot.Diff, c, "open", "Open differential", "Easy to turn. One tire can spin on launch.", 54);
        Add(Slot.Diff, c, "lsd", "Limited-slip differential", "Sends more drive to the tire with grip.", 109, 1, 0, e.HP >= 335);
        Add(Slot.Brakes, c, "drum", "Four-wheel drums", "Brake early on long downhill sections.", 33);
        Add(Slot.Brakes, c, "lining", "Finned drums and linings", "Holds braking force longer as heat builds.", 65, 1);
        Add(Slot.Brakes, c, "disc", "Front disc conversion", "Stops harder. Resists fade on canyon roads.", 143, 2, 0, m.Id is "corvette" or "avanti");
        Add(Slot.Springs, c, "std", pickup?"Truck leaf springs":"Factory springs",
            pickup?"Parallel leaf springs support the front beam and rear axle.":"Stock ride height and travel.", 33);
        Add(Slot.Springs, c, "low", pickup?"Lowered leaf springs":"Lowering springs", "Drops the body 1½ inches. Reduces roll.", 54, 1);
        Add(Slot.Shocks, c, "std", "Oil shocks", "Soft damping for the boulevard.", 24);
        Add(Slot.Shocks, c, "firm", "Heavy-duty shocks", "Settles the car faster after a turn.", 47, 1);
        Add(Slot.Shocks, c, "drag", "90/10 drag shocks", "Transfers weight to the rear. Slower to turn.", 58, 2);
        Add(Slot.Bars, c, "std", "Factory suspension links", "Standard bushings and links.", 17);
        Add(Slot.Bars, c, "roll", "Heavy anti-roll bar", "Reduces body roll in fast bends.", 39, 1);
        Add(Slot.Bars, c, "traction", "Rear traction kit", "Controls axle hop on launch.", 49, 2);
        // Opening builds reflect period owner choices. Keep trim separate from
        // the performance grade so changing a hubcap never improves a time slip.
        Add(Slot.Wheels, c, "steel", pickup?"Painted truck wheels":"Steel wheels and caps",
            pickup?"Body-color steel rims with domed hubcaps.":"Black steel rims with small caps and trim rings.", 32);
        Add(Slot.Wheels, c, "covers", "Full wheel covers", "Steel rims with fluted stainless covers.", 43,
            first:m.Id is "210" or "custom" or "delivery" or "merc" or "old88" or "falcon" or "belair"
                or "galaxie" or "comet" or "catalina" or "starliner" or "f85" or "tempest" or "buick" or "riviera");
        Add(Slot.Wheels, c, "sports", "Styled steel wheels", "Five dark recesses and polished trim rings.", 64,
            first:m.Id is "mustang" or "charger" or "firebird" or "camaro" or "javelin" or "amx" or "cougar" or "442" or "gp"
                or "gs" or "gtx" or "gto" or "chevelle" or "barracuda" or "dart" or "torino" or "fairlane" or "cyclone");
        Add(Slot.Wheels, c, "spinner", "Three-bar spinners", "Full covers with a three-bar center on steel rims.", 57,
            first:m.Id is "tbird" or "corvette" or "avanti" or "impala");
        Add(Slot.Wheels, c, "wire", "Wire wheels", "Crossed steel spokes and small bright caps.", 81,
            first:m.Id is "deuce" or "pickup");
        Add(Slot.Wheels, c, "mag", "Five-spoke mags", "Lighter rims reduce rotating mass.", 93, 1);
        Add(Slot.Tires, c, "bias", "Bias-ply street tires", "Black sidewalls. Predictable at the limit.", 44);
        Add(Slot.Tires, c, "white", "Wide whitewalls", "Broad ivory bands on street tires.", 58,
            first:m.Year<=1959 && m.Id is not ("pickup" or "delivery" or "210" or "willys" or "custom"));
        Add(Slot.Tires, c, "thin", "Narrow whitewalls", "A slim white band on each bias-ply tire.", 52,
            first:m.Id is "falcon" or "galaxie" or "impala" or "catalina" or "avanti" or "riviera" or "comet" or "mustang" or "gp");
        Add(Slot.Tires, c, "red", "Redline street tires", "A red stripe on black bias-ply tires.", 59,
            first:m.Id is "charger" or "gtx" or "442" or "corvette" or "gto" or "chevelle" or "camaro" or "firebird" or "gs" or "amx");
        Add(Slot.Tires, c, "wide", "Wide oval tires", "Extra grip on the street and strip.", 78, 1);
        Add(Slot.Tires, c, "slick", "Rear drag slicks and fronts", "Strong launches. Poor lateral grip.", 95, 2);
        return stock.Values.OrderBy(s => s.Slot).ToArray();
    }
}
