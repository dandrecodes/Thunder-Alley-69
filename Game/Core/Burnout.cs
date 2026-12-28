using static System.Math;
namespace Bellflower;

public sealed partial class Drive
{
    // The run-up ends at the normal standing start. Heat is a relative tread
    // condition, separate from the part's slower, persistent temperature.
    public const double RunUp=15.24, ApproachTime=6.4, Warm=.8, Hot=1.23;
    public bool Rolling { get; private set; }
    public bool Lifted { get; private set; }
    public double Approach { get; private set; }
    public double TireHeat { get; private set; }
    public double RubberEnd { get; private set; }=-RunUp;
    public double LaunchGrip {
        get {
            if(TireHeat<=0 || Position>=36)return 1;
            double gain=Car.Grade(Slot.Tires)==2?.135:.067;
            double bite=TireHeat<=Hot?gain*Min(1,TireHeat/Warm):-Min(.18,(TireHeat-Hot)*.34);
            return 1+bite*(1-Clamp(Position/36,0,1))*Max(0,1-Reaction/14);
        }
    }
    public static string Tread(double heat)=>heat<Warm?"Cold":heat<=Hot?"Warm":"Too hot";

    internal void BeginBurnout()
    {
        Position=-RunUp;
        Rolling=true;
    }

    // A staging assist handles the slow roll and stop. The driver controls
    // wheel speed and decides when to hook up. A single lift ends the spin.
    internal void RollBurnout(double throttle,double dt)
    {
        if(!Rolling || Failed)return;
        Approach=Min(ApproachTime,Approach+dt);
        double t=Approach/ApproachTime;
        double previous=Position;
        Position=-RunUp*(1-t*t*(3-2*t));
        double distance=Position-previous;
        Travel+=distance;
        double speed=6*RunUp*t*(1-t)/ApproachTime;
        Accel=(speed-Speed)/dt;
        Speed=speed;
        Braking=Approach>4.6?Clamp((Approach-4.6)*2,0,1):0;
        Lifted|=throttle<.09 || Approach>=4.6;
        Gas=Lifted?0:Clamp(throttle,0,1);

        var s=Setup;
        double ratio=s.Gears[0]*s.Axle;
        double pull=s.Torque(s.TorquePeak)*1.355818*ratio*s.Loss/(s.Mass*s.Radius);
        double load=Clamp(.64+pull*.047,.73,1);
        double revs=s.Idle+Gas*load*(s.Redline*.97-s.Idle);
        Rpm+=(revs-Rpm)*Min(1,dt*(Lifted?6:8));
        double treadSpeed=Rpm*Tau/60*s.Radius/ratio;
        double slip=Max(0,treadSpeed-Speed)*Clamp((Rpm-s.Idle)/850,0,1);
        Spin=Clamp(slip/14,0,1.45);
        FrontWheelTurn+=distance/s.Radius;
        WheelTurn+=(distance+slip*dt)/s.Radius;
        if(Spin>.1)RubberEnd=Position;
        // Short gearing limits tread speed. The rubber still heats under load.
        double heatRate=Car.Grade(Slot.Tires)==2?.36:.42;
        if(!Lifted)TireHeat+=dt*Min(1.12,Sqrt(Spin))*heatRate;
        Water+=dt*Gas*s.HeatLoad*.92;
        ClutchHeat=Max(0,ClutchHeat+dt*(Gas*(1-load+.11)-.065));
        if(RecordWear)Wear(dt,distance/1609.344,0,0);
        if(t>=1) {
            Rolling=false;
            Accel=Braking=Spin=0;
            Rpm=s.Idle;
        }
    }
}
