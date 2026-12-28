namespace Bellflower;

public enum Viewpoint { Outside, Engine, Carburetor, Ignition, FrontWheel, RearWheel, RearAxle, Gearbox, Exhaust, Trunk, Cabin, ToolWall, ServiceWall, PartsWall, Clock }
public readonly record struct TaskStep(string Action, string Anchor, string Hint, int Count=1, bool Remove=false);
public sealed class WorkOrder
{
    public readonly Car Car;
    public readonly Slot Slot;
    public readonly Part? Replacement;
    public readonly Viewpoint View;
    public readonly List<TaskStep> Steps=[];
    public int Minutes => Replacement==null ? Math.Max(5,Career.JobMinutes(Slot)/2) : Career.JobMinutes(Slot);
    public int Stage { get; private set; }
    public int Count { get; private set; }
    public bool Done => Stage>=Steps.Count;
    public TaskStep Current => Steps[Math.Min(Stage,Steps.Count-1)];
    public string Action => Current.Action;
    public string Point => Current.Anchor+(Current.Count==1?"":Count);
    public string Progress => Current.Count==1 ? $"Step {Stage+1} of {Steps.Count}" : $"{Count} of {Current.Count}   /   Step {Stage+1} of {Steps.Count}";
    public string Job => (Replacement==null?"Remove ":"Fit ")+(Replacement?.Spec.Name ?? Car[Slot].Spec.Name);
    public bool CleanerOff => (Slot is Slot.Carb or Slot.Intake or Slot.Heads or Slot.Cam or Slot.Pistons or Slot.Block)
        && (Stage>0 || !Car.Fitted.ContainsKey(Slot.Cleaner));
    public bool CarbClear {
        get {
            if(Slot!=Slot.Intake)return false;
            int removed=Steps.FindIndex(s=>s.Anchor=="CarbStud"&&s.Remove);
            int fitted=Steps.FindIndex(s=>s.Anchor=="CarbStud"&&!s.Remove);
            return removed>=0&&Stage>removed&&(fitted<0||Stage<fitted);
        }
    }
    public bool Cleared(string anchor)
    {
        int remove=Steps.FindIndex(x=>x.Anchor==anchor&&x.Remove);
        int reinstall=Steps.FindIndex(x=>x.Anchor==anchor&&!x.Remove);
        return remove>=0 && Stage>remove && (reinstall<0 || Stage<reinstall);
    }
    public bool OldOff => Stage>Steps.FindIndex(s=>s.Anchor=="Lift" && s.Remove) && Steps.Any(s=>s.Anchor=="Lift" && s.Remove);
    public bool NewOn => Stage>Steps.FindLastIndex(s=>s.Anchor=="Lift" && !s.Remove) && Steps.Any(s=>s.Anchor=="Lift" && !s.Remove);
    public bool Fasten => Current.Count>=2;
    public static Viewpoint ViewFor(Slot s) => s switch {
        Slot.Carb or Slot.Intake or Slot.Cleaner => Viewpoint.Carburetor,
        Slot.Plugs or Slot.Ignition => Viewpoint.Ignition,
        Slot.Wheels or Slot.Tires or Slot.Brakes or Slot.Shocks or Slot.Springs => Viewpoint.FrontWheel,
        Slot.Axle or Slot.Diff or Slot.Bars => Viewpoint.RearAxle,
        Slot.Clutch or Slot.Gearbox => Viewpoint.Gearbox,
        Slot.Exhaust => Viewpoint.Exhaust,
        _ => Viewpoint.Engine
    };
    public WorkOrder(Car car, Slot slot, Part? replacement)
    {
        Car=car; Slot=slot; Replacement=replacement; View=ViewFor(slot);
        bool old=car.Fitted.ContainsKey(slot), install=replacement!=null;
        void Step(string action,string anchor,string help,int pieces=1,bool remove=false) => Steps.Add(new(action,anchor,help,pieces,remove));
        bool clear = slot is Slot.Intake or Slot.Carb or Slot.Block or Slot.Cam or Slot.Heads or Slot.Pistons;
        bool air=car.Fitted.ContainsKey(Slot.Cleaner);
        bool induction=slot is Slot.Intake or Slot.Carb;
        bool truck=car.Model.Chassis==Model.FordPickup;
        bool wheel=slot is Slot.Wheels or Slot.Tires or Slot.Brakes or Slot.Springs or Slot.Shocks;
        bool motor=slot is Slot.Block or Slot.Pistons or Slot.Cam or Slot.Heads;
        bool underneath=View is Viewpoint.RearAxle or Viewpoint.Gearbox or Viewpoint.Exhaust;
        if(clear && air && car.Fitted.ContainsKey(Slot.Carb)) Step("Lift off the air cleaner","Wing","Undo the wing nut on top. The cleaner comes off with the lid.",1,true);
        if (wheel || underneath) Step("Raise the car","Jack","Set the stands under the frame before you work underneath.");
        if (wheel) Step("Loosen the lug nuts","Lug","Loosen each nut in a star pattern. Repeat on all wheels.",5,true);
        if (slot is Slot.Shocks or Slot.Springs) Step("Move the hub aside","Knuckle",truck?"Support the front axle and move the brake assembly aside.":"Support the lower arm and set the brake assembly aside.",1,true);
        if (motor || slot is Slot.Ignition or Slot.Plugs) Step("Disconnect the battery","Ground","Remove the ground cable before you work on the ignition.",1,true);
        if (motor || slot==Slot.Cooling) Step("Drain the radiator","Hose","Catch the coolant. Release the upper hose clamp.",1,true);
        if ((induction && car.Fitted.ContainsKey(Slot.Carb)) || motor) {
            Step("Disconnect the fuel line","Fuel","Release the brass fitting at the carburetor inlet.",1,true);
            Step("Unhook the linkage","Link","Free the throttle return spring and the accelerator rod.",1,true);
        }
        if (slot==Slot.Intake && car.Fitted.ContainsKey(Slot.Carb)) Step("Lift off the carburetor","CarbStud","Back off the four base nuts. Keep the carb upright.",4,true);
        if (View==Viewpoint.Gearbox) Step("Support the gearbox","Yoke","Disconnect the driveshaft and support the transmission.",1,true);
        if(slot==Slot.Clutch && car.Fitted.ContainsKey(Slot.Gearbox)) {
            Step("Loosen bellhousing bolt","Bell","The clutch sits between the engine and the gearbox.",6,true);
            Step("Move the gearbox back","Case","Support the gearbox while you clear the input shaft.",1,true);
        }
        if(slot is Slot.Heads or Slot.Pistons or Slot.Cam) {
            Step("Clear the intake","TopEnd","Set the intake, leads and valve gear aside together.",1,true);
            if(slot==Slot.Pistons) {
                Step("Loosen head bolt pair","Head","Work from the outside in.",8,true);
                Step("Lift the heads","BankOff","Keep the connecting rods and their caps in cylinder order.",1,true);
            }
            if(slot==Slot.Cam) {
                Step("Open the timing cover","CoverOff","Clear the radiator, belt and fan to reach the chain.",1,true);
                Step("Remove the timing set","Chain","Keep the timing marks aligned.",1,true);
            }
        }
        var bolts = slot switch {
            Slot.Carb => ("CarbStud",4,"base nut","Work diagonally across the carburetor base."),
            Slot.Cleaner => ("Wing",1,"wing nut","Snug the top nut by hand."),
            Slot.Intake => ("Runner",6,"manifold bolt","Work in pairs from the center out. Check the gasket."),
            Slot.Cooling => ("Rad",4,"radiator bolt","Check for clearance between the fan and the core."),
            Slot.Ignition => ("Distributor",1,"hold-down bolt","Keep the rotor aligned with the mark on the housing."),
            Slot.Plugs => ("Plug",car.Engine.Cylinders,"plug","Replace one lead at a time to preserve firing order."),
            Slot.Block => ("Mount",4,"mount bolt","Keep the engine supported on the hoist."),
            Slot.Headers => ("Header",car.Engine.Cylinders,"header bolt pair","Work along the exhaust ports. Fit a gasket against the head."),
            Slot.Heads => ("Head",8,"bolt pair","Follow the marks on the heads. Work in pairs."),
            Slot.Pistons => ("Cylinder",car.Engine.Cylinders,"piston assembly","Work in cylinder order. Keep each cap with its rod."),
            Slot.Cam => ("Timing",3,"retainer bolt","Free the cam retainer at the front of the block."),
            Slot.Axle or Slot.Diff => ("Rear",4,"fastener","Check the gear pattern and refill the housing before driving."),
            Slot.Bars => ("LinkBolt",4,"link bolt","Follow the marks at both ends of each link."),
            Slot.Springs when truck => ("Leaf",2,"spring clamp","Work on the leaf spring clamps at the front axle."),
            Slot.Springs => ("Coil",2,"spring seat","Support the control arm. Use the spring compressor."),
            Slot.Shocks => ("Damper",2,"shock mount","Align the bushings and fit the two mounting bolts."),
            Slot.Clutch => ("Pressure",6,car.Auto?"converter bolt":"pressure plate bolt","Work around the flywheel in pairs."),
            Slot.Gearbox => ("Bell",6,"bellhousing bolt","Line up the input shaft. Use the dowels to seat the bellhousing."),
            Slot.Exhaust => ("Pipe",4,"flange nut","Work along both pipes. Keep the hangers clear of the axle."),
            _ => ("Hub",2,"retainer","Secure the assembly before fitting the wheel.")
        };
        bool separate = slot is not (Slot.Wheels or Slot.Tires);
        if (old) {
            if (separate) Step((slot==Slot.Pistons?"Free ":"Loosen ")+bolts.Item3,bolts.Item1,bolts.Item4,bolts.Item2,true);
            Step("Remove "+slot.Label().ToLowerInvariant(),"Lift","Lift the old assembly clear. It goes on your shelf.",1,true);
        }
        if (install) {
            Step("Seat the new part","Lift","Line up the marked mounting points. Use a fresh seal.");
            if (separate) Step((slot==Slot.Pistons?"Secure ":"Tighten ")+bolts.Item3,bolts.Item1,bolts.Item4,bolts.Item2);
        }
        if(slot==Slot.Pistons) {
            Step("Refit the heads","BankOff","Center the gaskets over the dowels.");
            Step("Tighten head bolt pair","Head","Work in pairs from the center out.",8);
        }
        if(slot==Slot.Cam) {
            Step("Refit the timing set","Chain","Match the marks on both sprockets.");
            Step("Close the timing cover","CoverOff","Refit the front drive, fan and radiator.");
        }
        if(slot is Slot.Heads or Slot.Pistons or Slot.Cam && (slot!=Slot.Heads||install))
            Step("Refit the intake","TopEnd","Seat the gaskets and reconnect the leads.");
        if(slot==Slot.Clutch && car.Fitted.ContainsKey(Slot.Gearbox)) {
            Step("Seat the gearbox","Case","Align the input shaft with the center of the disc.");
            Step("Tighten bellhousing bolt","Bell","Start each bolt by hand.",6);
        }
        if (slot==Slot.Intake && install && car.Fitted.ContainsKey(Slot.Carb) && !car.DetachFor(slot,replacement!.Spec).Contains(Slot.Carb))
            Step("Refit the carburetor","CarbStud","Seat the gasket and tighten the nuts diagonally.",4);
        if (install && (motor || slot==Slot.Carb || slot==Slot.Intake && car.Fitted.ContainsKey(Slot.Carb) && !car.DetachFor(slot,replacement!.Spec).Contains(Slot.Carb))) {
            Step("Reconnect the linkage","Link","Verify that the throttle returns to idle.");
            Step("Reconnect the fuel line","Fuel","Check that the inlet fitting is dry.");
        }
        if (install && (motor || slot==Slot.Cooling)) Step("Refill the radiator","Hose","Connect the hose, tighten the clamp and fill the radiator.");
        if (motor || slot is Slot.Ignition or Slot.Plugs) Step("Reconnect the battery","Ground","Reconnect the ground cable last.");
        bool inductionComplete=slot!=Slot.Intake || car.Fitted.ContainsKey(Slot.Carb)&&!car.DetachFor(slot,replacement?.Spec).Contains(Slot.Carb);
        if(clear && air && install && inductionComplete) Step("Refit the air cleaner","Wing","Center the housing and snug the wing nut.");
        if (View==Viewpoint.Gearbox && install) Step("Reconnect the driveshaft","Yoke","Tighten the straps at the rear joint.");
        if (slot is Slot.Shocks or Slot.Springs) Step("Refit the hub","Knuckle","Set the brake assembly back on the spindle.");
        if (wheel && install) Step("Tighten the lug nuts","Lug","Tighten in a star pattern. Repeat on all wheels.",5);
        if (wheel || underneath) Step("Lower the car","Jack","Clear the tools and stands before lowering the jack.");
        if (Steps.Count==0) throw new ArgumentException("There is no work to do.");
    }
    public void Advance(bool repeat=false)
    {
        if (Done) return;
        Count+=repeat?Current.Count:1;
        if(Count>=Current.Count) { Count=0; Stage++; }
    }
    public string Finish(Career c)
    {
        if(!Done || c.Active!=Car) return "Finish the job first.";
        string result=Car.Change(Slot,Replacement,c.Shelf);
        if (result=="") {
            c.Learned.Add(Slot);
            if(Replacement!=null)c.Withdraw(Replacement.Id);
            c.Spend(Minutes);
        }
        return result;
    }
}
