using System.Text.Json.Serialization;
using static System.Math;

namespace Bellflower;

// Left and right are always the driver's. These numbers are part of the save format.
public enum ImpactZone { LeftFront, Front, RightFront, LeftDoor, RightDoor, LeftRear, Rear, RightRear }

public sealed class BodyDamage
{
    public static readonly ImpactZone[] Zones=Enum.GetValues<ImpactZone>();
    public double[] Levels { get; init; }=new double[Zones.Length];
    [JsonIgnore] public int Revision { get; private set; }
    public double this[ImpactZone zone]=>Levels[(int)zone];
    [JsonIgnore] public int Count=>Levels.Count(x=>x>0);
    [JsonIgnore] public ImpactZone Worst=>Zones.MaxBy(z=>this[z]);
    [JsonIgnore] public double Nose=>Max(this[ImpactZone.Front],.6*FrontFender);
    [JsonIgnore] public double FrontFender=>Max(this[ImpactZone.LeftFront],this[ImpactZone.RightFront]);
    [JsonIgnore] public double RearQuarter=>Max(this[ImpactZone.LeftRear],this[ImpactZone.RightRear]);
    [JsonIgnore] public double Fender=>Max(FrontFender,RearQuarter);
    public BodyDamage Copy()=>new(){Levels=(double[])Levels.Clone()};

    public static string Label(ImpactZone zone)=>zone switch {
        ImpactZone.LeftFront=>"Left front fender", ImpactZone.RightFront=>"Right front fender",
        ImpactZone.LeftRear=>"Left rear quarter", ImpactZone.RightRear=>"Right rear quarter",
        ImpactZone.LeftDoor=>"Left door", ImpactZone.RightDoor=>"Right door",
        ImpactZone.Front=>"Front end", _=>"Rear end"
    };
    public string Condition(ImpactZone zone)=>this[zone] switch {
        0=>"Clear", <.2=>"Scraped", <.48=>"Dented", <.76=>"Buckled", _=>"Crushed"
    };
    // Repeated brushes scuff the paint. They cannot add up to a crushed panel.
    internal void Strike(ImpactZone zone,double severity)
    {
        double old=this[zone];
        double next=Min(1,Max(old,severity)+Min(old,severity)*severity*.32);
        if(severity<.2)next=Max(old,Min(next,.19));
        if(next-old<.002)return;
        Levels[(int)zone]=next;
        Revision++;
    }
    internal void Straighten(ImpactZone? zone)
    {
        if(zone is {} z)Levels[(int)z]=0;
        else Array.Clear(Levels);
        Revision++;
    }
    public int Price(ImpactZone? zone=null)
    {
        if(zone is not {} z)return Zones.Sum(k=>Price(k));
        double depth=this[z];
        if(depth==0)return 0;
        int metal=z is ImpactZone.Front or ImpactZone.Rear?91:72;
        return 4+(int)Ceiling(15*depth+metal*depth*depth);
    }
    public int Minutes(ImpactZone? zone=null)
    {
        if(zone is not {} z)return Zones.Sum(k=>Minutes(k));
        return 15*(int)Ceiling(this[z]*8);
    }
}

public sealed partial class Career
{
    public string RepairBody(ImpactZone? zone)
    {
        if(Active is not {} car)return "Select a car first.";
        var damage=car.Panels;
        int cost=damage.Price(zone);
        if(cost==0)return "There’s no damage to repair.";
        if(cost>Cash)return "You’re short on cash.";
        int time=damage.Minutes(zone);
        Cash-=cost;
        damage.Straighten(zone);
        Spend(time);
        return "";
    }
}
