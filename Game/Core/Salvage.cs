namespace Bellflower;

// This stock is separate from the tow-away project and the loose parts at Walt's
// counter. Save the actual fitted parts so a reloaded car stays picked over.
public sealed class SalvageLot
{
    public const int RowSize=3, Capacity=2*RowSize;
    public static readonly Slot[] Parts=[Slot.Carb,Slot.Cleaner,Slot.Intake,Slot.Ignition,Slot.Headers,Slot.Cooling];
    public int Day { get; init; }
    public List<Car> Cars { get; init; }=[];
    public static string Bay(int index)=>$"{(index<RowSize?'A':'B')}{index%RowSize+1}";

    internal static SalvageLot Stock(Career career)
    {
        var yard=new SalvageLot {Day=career.Day};
        var rng=new Random(unchecked(career.MarketSeed*113+career.Day*853+1969));
        var plates=Registration.InUse(career);
        var shopFor=career.Active??career.Ads.FirstOrDefault(a=>a.Source==Source.Paper && a.Car!=null && a.Price<=Career.StartingCash)?.Car;
        var models=Catalogue.Models.Values.ToArray();
        rng.Shuffle(models);
        // Reserve one useful engine family on the first visit, even after a swap.
        // Subsequent changes of car never reroll today's stock.
        var first=models.FirstOrDefault(m=>m.Engine.Family==shopFor?.Engine.Family)??models[0];
        foreach(var model in models.Prepend(first).DistinctBy(m=>m.Id).Take(Capacity)) {
            var car=Car.Create(model,rng.Next(),.68+rng.NextDouble()*.24,Check.Visual);
            car.Plate=Registration.Issue(model,rng,plates);
            car.RoadDirt=.77+rng.NextDouble()*.22;
            int i=yard.Cars.Count;
            // Most arrivals have one hard hit with damage running into the next
            // panel. The first two cars in each row show the impact from the gate.
            bool right=i<RowSize;
            var corner=right?ImpactZone.RightFront:ImpactZone.LeftFront;
            var flank=right?ImpactZone.RightDoor:ImpactZone.LeftDoor;
            car.Panels.Strike(corner,i switch {0=>.99,1=>.64,2=>.22,3=>.54,4=>.34,_=>.92});
            car.Panels.Strike(flank,i%RowSize==1?.985:.71);
            car.Panels.Strike(i is 2 or 4?ImpactZone.Rear:ImpactZone.Front,i switch {1=>.92,3=>1,5=>.47,_=>.77});
            car.Panels.Strike(BodyDamage.Zones[rng.Next(BodyDamage.Zones.Length)],.39+rng.NextDouble()*.29);
            car.Panels.Strike(rng.Next(2)==0?ImpactZone.LeftRear:ImpactZone.RightRear,.67+rng.NextDouble()*.32);
            car[Slot.Block].Damage=1-car[Slot.Block].Wear;

            void Replace(Spec s) {
                car.Fitted[s.Slot]=Part.Create(s,.17+rng.NextDouble()*.4,Check.Visual,career.Date.Year-rng.Next(2));
            }
            if(i==RowSize && car.Engine.Cylinders==8) {
                // A former hot rod with a matched induction setup.
                Replace(car.Shop(Slot.Intake).First(s=>s.Key=="rise"));
                Replace(car.Shop(Slot.Carb).Last());
            }
            Slot[] finds=[Slot.Headers,Slot.Ignition,Slot.Cooling,Slot.Cleaner];
            if(i==0 || rng.Next(4)!=0) {
                var slot=finds[rng.Next(i==0?3:finds.Length)];
                Replace(car.Shop(slot).Last());
            }
            if(car[Slot.Carb].Spec.Fit is "6" or "8")car.Fitted.Remove(Slot.Cleaner);
            if(i%RowSize==1) {
                car.Fitted.Remove(Slot.Wheels);
                car.Fitted.Remove(Slot.Tires);
            }
            // Some cars have already been visited. Leave the first bay complete.
            if(i>0 && rng.Next(3)==0)car.Fitted.Remove(finds[rng.Next(finds.Length)]);
            yard.Cars.Add(car);
        }
        return yard;
    }
}

// All disassembly is a preview until the player pays. The pieces above the
// selected part come with it, so an air cleaner can never float above a bare intake.
public sealed class SalvagePull
{
    public WorkOrder Job { get; }
    public IReadOnlyList<Part> Items { get; }
    public Part Main=>Items[0];
    public int Price { get; }
    public int Minutes=>Job.Minutes;
    public SalvagePull(Car car,Slot slot)
    {
        if(!SalvageLot.Parts.Contains(slot)||!car.Fitted.ContainsKey(slot))
            throw new ArgumentException("No part to pull.",nameof(slot));
        Job=new(car,slot,null);
        Items=Stack(car,slot).ToArray();
        Price=Items.Sum(p=>Math.Max(2,p.Value));
    }
    static IEnumerable<Part> Stack(Car car,Slot slot)
    {
        if(car.Fitted.TryGetValue(slot,out var part))yield return part;
        if(slot==Slot.Intake && car.Fitted.TryGetValue(Slot.Carb,out var carb))yield return carb;
        if(slot is Slot.Intake or Slot.Carb && car.Fitted.TryGetValue(Slot.Cleaner,out var cleaner))yield return cleaner;
    }
    internal bool StillFitted()=>Items.SequenceEqual(Stack(Job.Car,Job.Slot));
}

public sealed partial class Career
{
    public SalvageLot? Salvage { get; set; }
    public SalvageLot VisitYard()=>Salvage??=SalvageLot.Stock(this);
    public string Collect(SalvagePull pull)
    {
        var car=pull.Job.Car;
        if(Salvage?.Day!=Day || !Salvage.Cars.Contains(car) || !pull.StillFitted())return "That part is no longer available.";
        if(!pull.Job.Done)return "Finish removing the part first.";
        if(Cash<pull.Price)return "You’re short on cash.";
        foreach(var p in pull.Items) {
            car.Fitted.Remove(p.Slot);
            Shelf.Add(p);
        }
        Cash-=pull.Price;
        Spend(pull.Minutes);
        return "";
    }
}
