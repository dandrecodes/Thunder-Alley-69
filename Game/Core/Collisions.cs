using static System.Math;
using static Bellflower.ImpactZone;

namespace Bellflower;

public sealed partial class Drive
{
    public readonly BodyDamage Panels;
    public double ImpactStrength { get; private set; }
    public ImpactZone LastZone { get; private set; }
    public ImpactZone? WorstHit { get; private set; }
    public Slot? HardestHitPart { get; private set; }
    double _worstImpact, _partLoss, _lastRail=-5;
    int _lastRailSide;

    // A pushed-in wheel opening rubs, and a folded front restricts airflow.
    // Use the live panels so the penalties start on the lap that caused them.
    double Rub=>Ramp(Panels.Fender,.34,.96);
    double Obstruction=>Ramp(Panels.Nose,.27,.95);
    // Lose lateral capacity at the damaged axle. Use the limiting axle
    // for pace notes and the rival's estimate of a safe entry speed.
    double FrontGrip=>Setup.CornerGrip*(1-.14*Ramp(Panels.FrontFender,.34,.96));
    double RearGrip=>Setup.CornerGrip*(1-.14*Ramp(Panels.RearQuarter,.34,.96));
    public double RoadGrip=>Min(FrontGrip,RearGrip);

    public void Contact(double impact)
    {
        int side=Side<0?-1:1;
        if(side==_lastRailSide && Elapsed-_lastRail<.85)return;
        _lastRailSide=side;
        _lastRail=Elapsed;
        // The outside end of a rotating car reaches the rail first. A car
        // sliding tail-first can strike the opposite end from its direction of travel.
        double leading=side*Sin(Heading);
        double half=Car.Model.Length*.0127;
        double angular=side*Yaw*half*Cos(Heading);
        double end=Abs(leading)>.036?Sign(leading):Abs(angular)>.45?Sign(angular):0;
        var zone=end>0?(side<0?LeftFront:RightFront):end<0?(side<0?LeftRear:RightRear):side<0?LeftDoor:RightDoor;
        double normal=Max(0,impact+end*angular);
        Strike(zone,normal,Speed*Cos(Heading+BodySlip));
        Speed*=1-Clamp(.034+normal*.022,.035,.31);
    }

    internal void Strike(ImpactZone zone,double closing,double slide)
    {
        // Speeds are in m/s. A fast brush can take paint off without
        // delivering the energy of a direct hit. A parking nudge leaves no mark.
        if(closing<.4 && Abs(slide)<2.5)return;
        double energy=closing*closing*Setup.Mass/1550;
        double force=Clamp(.042+Min(.085,Abs(slide)*.0038)+.026*closing+.00365*energy,0,1);
        Panels.Strike(zone,force);
        Scrapes++;
        LastImpact=Elapsed;
        LastZone=zone;
        ImpactStrength=force;
        if(force>_worstImpact){_worstImpact=force;WorstHit=zone;}
        Message(BodyDamage.Label(zone)+"  /  "+Panels.Condition(zone),1.45);

        if(!RecordWear || force<.24)return;
        double load=Pow((force-.24)/.76,1.32);
        void Hit(Slot slot,double share) {
            var p=Car[slot];
            double loss=Min(p.Health,load*share);
            if(loss<=0)return;
            p.Use(0,0,loss,p.Heat,true,0);
            if(p.Check==Check.Unknown)p.Check=Check.Visual;
            if(loss>_partLoss){_partLoss=loss;HardestHitPart=slot;}
            if(p.Health<=0 && !Failed)Fail($"{slot.Label()} failed in the collision");
        }
        switch(zone) {
            case Front:
                Hit(Slot.Cooling,.63); Hit(Slot.Bars,.12); break;
            case Rear:
                Hit(Slot.Exhaust,.54); Hit(Slot.Axle,.17); break;
            case LeftFront: case RightFront:
                Hit(Slot.Wheels,.39); Hit(Slot.Shocks,.28); Hit(Slot.Tires,.22);
                Hit(Slot.Cooling,.16); Hit(Slot.Bars,.14); break;
            case LeftRear: case RightRear:
                Hit(Slot.Wheels,.35); Hit(Slot.Tires,.24); Hit(Slot.Springs,.21);
                Hit(Slot.Axle,.23); Hit(Slot.Exhaust,.11); break;
            // A door skin can fold in without hitting a mechanical part.
        }
    }

    internal void MoveAfterHit(double across,double along,double dvX,double dvY,double spin)
    {
        Side=Clamp(Side+across,-_sideLimit,_sideLimit);
        Position=Max(0,Position+along);
        if(dvX==0 && dvY==0)return;
        double x=SideSpeed+dvX, y=Max(0,Speed*Cos(Heading+BodySlip)+dvY);
        Speed=Sqrt(x*x+y*y);
        BodySlip=Clamp(Atan2(x,Max(1,y))-Heading,-.43,.43);
        Yaw+=Clamp(spin,-.62,.62);
    }
}

// Rigid contact in the local road plane. X points right, Y down the road.
// Use oriented footprints, including the length of a car swinging through a bend.
internal static class Collisions
{
    readonly record struct Axis(double X,double Y)
    {
        public double Dot(Axis v)=>X*v.X+Y*v.Y;
        public Axis Right=>new(Y,-X);
        public static Axis operator*(Axis v,double s)=>new(v.X*s,v.Y*s);
        public static Axis operator-(Axis a,Axis b)=>new(a.X-b.X,a.Y-b.Y);
        public static Axis operator+(Axis a,Axis b)=>new(a.X+b.X,a.Y+b.Y);
    }
    readonly struct Box(Drive car,double heading)
    {
        public readonly Axis Along=new(Sin(heading),Cos(heading));
        public readonly double Length=car.Car.Model.Length*.0127*.97;
        readonly double _width=car.Car.Model.Width*.0127*.98;
        public double Radius(Axis n)=>Length*Abs(n.Dot(Along))+_width*Abs(n.Dot(Along.Right));
        public Axis Velocity(Axis r)=>new(car.SideSpeed+r.Y*car.Yaw,car.Speed*Cos(car.Heading+car.BodySlip)-r.X*car.Yaw);
        public ImpactZone Zone(Axis r,Axis n) {
            double side=r.Dot(Along.Right), end=r.Dot(Along);
            if(Abs(n.Dot(Along))>.71 && Abs(side)<.36*_width)return end>=0?Front:Rear;
            if(Abs(end)<.43*Length)return side<0?LeftDoor:RightDoor;
            return end>=0?(side<0?LeftFront:RightFront):(side<0?LeftRear:RightRear);
        }
    }

    public static bool Resolve(Drive a,Drive b,bool first)
    {
        var gap=new Axis(b.Side-a.Side,b.Position-a.Position);
        if(Abs(gap.Y)>7 || Abs(gap.X)>7)return false;
        var boxA=new Box(a,a.Heading);
        var boxB=new Box(b,b.Heading);
        Axis normal=default;
        double penetration=double.MaxValue;
        ReadOnlySpan<Axis> axes=[boxA.Along,boxA.Along.Right,boxB.Along,boxB.Along.Right];
        foreach(var axis in axes) {
            double distance=gap.Dot(axis);
            double depth=boxA.Radius(axis)+boxB.Radius(axis)-Abs(distance);
            if(depth<=0)return false;
            if(depth<penetration){penetration=depth;normal=axis*(distance<0?-1:1);}
        }
        // Midpoint of the shared section of the contact face.
        var tangent=normal.Right;
        double ra=boxA.Radius(tangent),rb=boxB.Radius(tangent),shift=gap.Dot(tangent);
        double offset=.5*(Max(-ra,shift-rb)+Min(ra,shift+rb));
        Axis atA=normal*(boxA.Radius(normal)-penetration*.5)+tangent*offset;
        Axis atB=atA-gap;
        var relative=boxA.Velocity(atA)-boxB.Velocity(atB);
        double closing=Max(0,relative.Dot(normal));
        double armA=atA.Right.Dot(normal),armB=atB.Right.Dot(normal);
        double invA=1/a.Setup.Mass, invB=1/b.Setup.Mass;
        double response=invA+invB+armA*armA/a.Setup.YawInertia+armB*armB/b.Setup.YawInertia;
        double impulse=1.12*closing/response;
        if(first && relative.Dot(normal)>=0) {
            double slide=relative.Dot(tangent);
            a.Strike(boxA.Zone(atA,normal),impulse*invA,slide);
            b.Strike(boxB.Zone(atB,normal),impulse*invB,slide);
        }
        // Always resolve overlap. Charge damage once per encounter.
        void Push(Drive car,double inverseMass,double arm,double direction) {
            var move=normal*(direction*(penetration+.001)*inverseMass/(invA+invB));
            var dv=normal*(direction*impulse*inverseMass);
            car.MoveAfterHit(move.X,move.Y,dv.X,dv.Y,direction*impulse*arm/car.Setup.YawInertia);
        }
        Push(a,invA,armA,-1);
        Push(b,invB,armB,1);
        return true;
    }
}
