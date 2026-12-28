using System.Globalization;
using System.Text.Json.Serialization;

namespace Bellflower;

public enum DayPeriod { Morning, Afternoon, Sunset, Night }

// A second wash takes longer than the floor takes to dry, so only the
// most recent return trip can leave marks in the bay.
public sealed record WashWater(Guid CarId,string ModelId,int TireGrade)
{
    public const int Lifetime=120;
    public int Age { get; set; }
    public int DripTime { get; set; }
}

public sealed partial class Career
{
    public WashWater? GarageWater { get; set; }
    // Day counts editions of the Ledger. A night out can continue after midnight
    // without replacing the paper, expiring ads or rolling another set of calls.
    public const int Wake = 8*60, Sunset = 18*60, Dinner = 19*60+30, Dark = 20*60+30, LastCall = 28*60;
    public const int RunMinutes = 15, TuneMinutes = 15, ServiceMinutes = 30, ShiftMinutes = 6*60, ShopMinutes = 15;
    public int ClockSeconds { get; set; } = Wake*60; // Older saves open in the morning.
    [JsonIgnore] public int Minutes => ClockSeconds/60;
    [JsonIgnore] public DateTime EditionDate => FirstDay.AddDays(Day);
    [JsonIgnore] public DateTime Date => EditionDate.AddDays(Minutes/1440);
    [JsonIgnore] public DayPeriod Period => Minutes switch {
        < 12*60 => DayPeriod.Morning,
        < Sunset => DayPeriod.Afternoon,
        < Dark => DayPeriod.Sunset,
        _ => DayPeriod.Night
    };
    [JsonIgnore] public Light CurrentLight => Period switch {
        DayPeriod.Sunset => Light.Sunset, DayPeriod.Night => Light.Night, _ => Light.Day
    };
    [JsonIgnore] public string Time => At(Minutes);
    [JsonIgnore] public string ShortDate => Date.ToString("ddd MMM d",CultureInfo.InvariantCulture).ToUpperInvariant();
    [JsonIgnore] public bool OvernightShift => Minutes+ShiftMinutes>LastCall;
    public static string At(int minute) => DateTime.MinValue.AddMinutes(minute).ToString("h:mm tt",CultureInfo.InvariantCulture);
    public static string Duration(int minutes) => minutes%60==0 ? $"{minutes/60} hr" : minutes<60 ? $"{minutes} min" : $"{minutes/60} hr {minutes%60} min";
    public static int PickupMinutes(Listing listing) => listing.Car!=null ? 60 : listing.Source==Source.Trunk ? 5 : 15;
    public static int JobMinutes(Slot slot) => slot switch {
        Slot.Block or Slot.Pistons => 240,
        Slot.Heads or Slot.Cam => 180,
        Slot.Gearbox or Slot.Clutch => 120,
        Slot.Intake or Slot.Axle or Slot.Diff or Slot.Headers => 90,
        Slot.Cooling or Slot.Brakes or Slot.Springs or Slot.Exhaust => 60,
        Slot.Cleaner => 5,
        Slot.Ignition or Slot.Plugs => 20,
        _ => 30
    };
    public bool TuneChanged(Tune tune)
    {
        var old=Active!.Tune;
        return old.Mixture!=tune.Mixture || old.Timing!=tune.Timing || old.Idle!=tune.Idle ||
            old.Pressure!=tune.Pressure || old.Shift!=tune.Shift || old.Launch!=tune.Launch;
    }
    public void ApplyTune(Tune tune)
    {
        if(!TuneChanged(tune))return;
        Active!.Tune=tune.Copy();
        Spend(TuneMinutes);
    }
    public int StartMinute(Entry entry) => entry.Free ? Minutes : entry.Light switch {
        Light.Night => Math.Max(Dark,Minutes),
        Light.Sunset => Math.Max(Sunset,Minutes),
        _ => Minutes
    };
    public bool VisitDiner() => SkipTo(Dinner);
    public bool SkipTo(int minute)
    {
        if(minute<=Minutes||Minutes==LastCall)return false;
        minute=Math.Min(minute,LastCall);
        Spend(minute-Minutes);
        ClockSeconds=minute*60;
        return true;
    }
    // The clock runs at 1:1 while looking around the garage. Elsewhere only
    // committed actions spend time. At last call the player can still race.
    public void TickClock(int seconds)
    {
        DryCars(seconds);
        int before=Minutes;
        ClockSeconds+=Math.Clamp(seconds,0,LastCall*60-ClockSeconds);
        if(Minutes>before)Cool(Minutes-before);
    }
    public void Spend(int minutes)
    {
        if(minutes<=0)return;
        DryCars(Math.Min(minutes,LastCall)*60);
        // At last call a job still cools the car, even though dawn waits for sleep.
        ClockSeconds=Math.Min(LastCall*60,ClockSeconds+Math.Min(minutes,LastCall)*60);
        Cool(minutes);
    }
    void DryCars(int seconds)
    {
        if(seconds<=0)return;
        if(GarageWater is {} water) {
            if(seconds>=WashWater.Lifetime-water.Age)GarageWater=null;
            else {
                if(ActiveId==water.CarId)water.DripTime+=seconds;
                water.Age+=seconds;
            }
        }
        foreach(var car in Cars)car.WetSeconds=Math.Max(0,car.WetSeconds-seconds);
    }
    internal static double MotorHeatFactor(int minutes)=>Math.Exp(-minutes/48.0);
    void Cool(int minutes)
    {
        // Stored heat feeds the next start. Brakes shed heat faster than the
        // engine. A takeoff keeps cooling on the rack or in a classified ad.
        double motor=MotorHeatFactor(minutes), runningGear=Math.Exp(-minutes/24.0), brakes=Math.Exp(-minutes/12.0);
        void PartCool(Part part) {
            if(part.Heat>0)part.Heat*=part.Slot switch {
                Slot.Brakes or Slot.Tires => brakes,
                Slot.Clutch or Slot.Gearbox or Slot.Diff or Slot.Axle => runningGear,
                _ => motor
            };
            foreach(var sub in part.Attached)PartCool(sub);
        }
        void CarCool(Car car) { foreach(var part in car.Fitted.Values)PartCool(part); }
        foreach(var car in Cars)CarCool(car);
        foreach(var rival in Rivals)CarCool(rival.Car);
        foreach(var guest in Guests.Values)CarCool(guest.Car);
        foreach(var part in Shelf)PartCool(part);
        foreach(var ad in Ads) {
            if(ad.Car!=null)CarCool(ad.Car);
            if(ad.Part!=null)PartCool(ad.Part);
        }
    }
}
