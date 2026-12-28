using static System.Math;

namespace Bellflower;

public enum CornerState { Gripping, Understeer, Oversteer }

public sealed partial class Drive
{
    // Single-track model. Right is positive. Heading is relative to the road,
    // BodySlip is the direction of travel relative to the nose, all in radians.
    public double BodySlip { get; private set; }
    public double FrontSlip { get; private set; }
    public double RearSlip { get; private set; }
    public double FrontSlide { get; private set; }
    public double RearSlide { get; private set; }
    public CornerState Cornering { get; private set; }
    public double CornerDuration { get; private set; }
    // Short key taps can briefly pass peak front grip. A rear breakaway
    // needs immediate correction, even if it has only just started.
    public bool Sliding => Cornering==CornerState.Oversteer ||
        Cornering==CornerState.Understeer && (CornerDuration>=.14 || FrontSlide>.6);
    public double UndersteerSeconds { get; private set; }
    public double OversteerSeconds { get; private set; }
    public double FrontWheelTurn { get; private set; }
    public double TurnAngle { get; private set; }
    public double SideSpeed => Speed*Sin(Heading+BodySlip);
    double _loadShift, _rearUse, _steeredAt=double.NegativeInfinity;
    const double Gravity = 9.80665;

    static double Ramp(double x,double low,double high)
    {
        double u=Clamp((x-low)/(high-low),0,1);
        return u*u*(3-2*u);
    }

    // Normalised force builds progressively, then falls off as the contact
    // patch slides. Keep some bite beyond the peak so a slide can be caught.
    static double TireForce(double slip)
    {
        double u=Abs(slip);
        return u<=1 ? slip*(2-u) : Sign(slip)*(1-.17*Ramp(u,1,2.15));
    }

    // Keep small inputs precise. Reduce the extra lock at the end of the
    // steering travel on fast straights. The driver AI inverts this curve.
    double SteeringRange => Min(.43,Atan(Setup.Wheelbase*8.55/Max(1,Speed*Speed))+.021);
    double ExtraLock => .048-.032*Ramp(Speed,32,56);

    void TurnWheels(double wheel,double rollingBlend,double dt)
    {
        // On release, unwind a lane correction through the front wheels.
        // Fade this out so an untouched wheel cannot steer around a bend.
        if(Abs(wheel)>.08)_steeredAt=Elapsed;
        double released=Elapsed-_steeredAt;
        if(Abs(wheel)<.08 && released<4) {
            double assist=(1-Ramp(released,2.8,4))*(1-Ramp(Abs(wheel),0,.08));
            // At high speed the nose turns well before the path changes.
            // Account for that lead to keep the car from swinging back.
            double predicted=SideSpeed+Speed*(Yaw*.13-BodySlip*Ramp(Speed,15,42));
            double unwind=Clamp(-predicted*(Track.Drag?.37:.24),-.69,.69);
            wheel+=unwind*assist*(1-rollingBlend);
        }
        double rate=Abs(wheel)<Abs(Steer)||wheel*Steer<0?14:10;
        Steer+=(wheel-Steer)*(1-Exp(-dt*rate*Clamp(Sqrt(Setup.YawResponse),.76,1.25)));
        TireAngle=Steer*(SteeringRange+ExtraLock*Steer*Steer);
    }

    void SteerRoad(InputState input,RoadPoint road,double driveDemand,double dt)
    {
        var s=Setup;
        double v=Speed, length=s.Wheelbase;
        double a=length*s.RearWeight, b=length-a;
        double rollingBlend=1-Ramp(v,1.5,4.75);
        TurnWheels(Clamp(input.Steer,-1,1),rollingBlend,dt);

        // Load fraction moving to the rear under power or forward on the
        // brakes. Each axle spends its own grip on braking, drive and turning.
        double shift=Clamp(Accel/Gravity*s.CgHeight/length,-.18,.15);
        _loadShift+=(shift-_loadShift)*(1-Exp(-dt*9*s.YawResponse));
        double rear=s.RearWeight+_loadShift, front=1-rear;
        double longitudinal=Braking*BrakeG;
        double brakeFront=longitudinal*.75/(front*.78);
        double brakeRear=longitudinal*.25/(rear*.78);
        double frontReserve=Sqrt(Max(.13,1-brakeFront*brakeFront));
        double rearReserve=Sqrt(Max(.13,1-brakeRear*brakeRear-
            Ramp(v,4,12)*(.91*driveDemand*driveDemand+Min(.17,Spin*.27))));

        double forward=v*Cos(BodySlip), lateral=v*Sin(BodySlip);
        FrontSlip=(TireAngle-Atan2(lateral+a*Yaw,Max(3,forward)))*(1-rollingBlend);
        RearSlip=-Atan2(lateral-b*Yaw,Max(3,forward))*(1-rollingBlend);
        double f=FrontSlip/s.FrontPeakSlip, r=RearSlip/s.RearPeakSlip;
        double frontForce=TireForce(f)*frontReserve, rearForce=TireForce(r)*rearReserve;
        _rearUse=Abs(rearForce);

        // Axle forces as fractions of total vehicle weight.
        double frontG=FrontGrip*front*frontForce;
        double rearG=RearGrip*rear*rearForce*1.055;
        double frontY=frontG*Cos(TireAngle);
        double yawAccel=(a*frontY-b*rearG)*Gravity*s.Mass/s.YawInertia;
        // Dampen the difference between the path's rotation and body yaw.
        // Add a stronger restoring moment only as the rear steps out.
        double normal=Gravity*(frontG*Cos(TireAngle-BodySlip)+rearG*Cos(BodySlip))-Accel*Sin(BodySlip);
        yawAccel+=Ramp(v,6,24)*2.4*(normal/Max(3,v)-Yaw);
        yawAccel+=Ramp(Abs(BodySlip),.036,.19)*(BodySlip*14-Yaw*1.45);
        double nextYaw=Yaw+yawAccel*dt;
        double nextSlip=BodySlip+dt*(normal/Max(3,v)-(Yaw+nextYaw)*.5);

        // Blend to rolling geometry at walking speed. There is no direction
        // of travel to divide by while the car is parked.
        double rolling=Atan(b*Tan(TireAngle)/length)*Ramp(v,0,2.5);
        double slowYaw=v*Cos(rolling)*Tan(TireAngle)/length;
        Yaw=nextYaw+(slowYaw-nextYaw)*rollingBlend;
        BodySlip=Clamp(nextSlip+(rolling-nextSlip)*rollingBlend,-.48,.48);
        LatG=slowYaw*v/Gravity*rollingBlend+(frontY+rearG)*(1-rollingBlend);

        double across=Heading+BodySlip;
        double along=v*Cos(across)/Max(.7,1-Side*road.Curvature);
        Side+=v*Sin(across)*dt;
        Heading=Clamp(Heading+(Yaw-road.Curvature*along)*dt,-.85,.85);
        Position+=along*dt;
        TurnAngle+=Yaw*dt;
        FrontWheelTurn+=Max(0,forward*Cos(TireAngle)+(lateral+a*Yaw)*Sin(TireAngle))*dt/s.Radius;

        FrontSlide=Ramp(Abs(f),.92,1.78);
        RearSlide=Ramp(Abs(r),.92,1.78);
        Slip=Max(FrontSlide,RearSlide);
        // A sliding rear can carry the fronts past peak slip too. Prioritize
        // the rear in that case, and don't call countersteering a front push.
        var previous=Cornering;
        if(RearSlide>.18 && Abs(BodySlip)>.045) {
            Cornering=CornerState.Oversteer;
            OversteerSeconds+=dt;
        } else if(FrontSlide>.22 && TireAngle*FrontSlip>0 && Abs(TireAngle)>.03) {
            Cornering=CornerState.Understeer;
            UndersteerSeconds+=dt;
        } else Cornering=CornerState.Gripping;
        CornerDuration=Cornering==CornerState.Gripping?0:previous==Cornering?CornerDuration+dt:dt;
        TimeLost+=dt*Slip;
        double scrub=Gravity*(frontG*Sin(FrontSlip)+rearG*Sin(RearSlip));
        Speed=Max(0,Speed-dt*(Max(0,scrub)+Slip*.85));
        // Allow for the nose or tail reaching the edge before the car centre.
        double clearance=_sideLimit-Car.Model.Length*.0127*Abs(Sin(Heading))+
            Car.Model.Width*.0127*(1-Cos(Heading));
        if(Abs(Side)>clearance) {
            Contact(Max(0,Sign(Side)*SideSpeed));
            Side=Sign(Side)*(clearance-.025);
            Heading=-Sign(Side)*.038;
            BodySlip=0;
            Yaw*=.2;
            Speed=Max(0,Speed-dt*4);
        }
        if(Track.Drag && Sign(Side)!=Sign(Lane) && Abs(Side)>.12) {
            Red=true; Reason="Crossed the centerline";
        }
    }

    public InputState Driver(double ability,double dt)
    {
        _driverLag+=dt;
        double target=95;
        // Soft or worn tires take longer to build up side force. Look farther
        // through the bend and leave a margin for getting back on line.
        double delay=Clamp(Setup.RearPeakSlip/.09*(.735/Setup.CornerGrip)-1,0,1.6);
        double preview=Clamp(Speed*(.30+.17*delay),3,32);
        var field=Track.At(Position+preview);
        foreach(var bend in Track.Bends) {
            if(bend.End<Position)continue;
            double gap=Max(0,bend.Start-Position-Max(12,preview));
            if(gap>420)break;
            double vCorner=Sqrt(Abs(bend.Radius)*Gravity*RoadGrip)*(.68+.27*ability)*(1-.075*delay);
            target=Min(target,Sqrt(vCorner*vCorner+2*gap*BrakeG*Gravity*(.63+.29*ability)));
        }
        // Aim down the bend, correcting lane error, actual lateral travel
        // and yaw. A sliding car isn't travelling where the nose points.
        double need=field.Curvature*Speed*Speed+(Lane-Side)*2.3-SideSpeed*2.85+
            (field.Curvature*Speed-Yaw)*Speed*.55;
        double usage=Clamp(need/(RoadGrip*Gravity),-.985,.985);
        double angle=Atan(Setup.Wheelbase*need/Max(16,Speed*Speed))+
            Sign(usage)*(1-Sqrt(1-Abs(usage)))*(Setup.FrontPeakSlip-Setup.RearPeakSlip+.006);
        // Invert the same progressive steering curve the player uses.
        double range=SteeringRange, extra=ExtraLock;
        double steer=Clamp(angle/range,-1,1);
        for(int i=0;i<3;i++)
            steer=Clamp(steer+(angle-steer*(range+extra*steer*steer))/(range+3*extra*steer*steer),-1,1);
        double gas=Clamp((target-Speed)*.3+.25,0,1);
        double brake=Clamp((Speed-target)*.42,0,1);
        if(Spin>.27&&_driverLag<3.3)gas*=Max(.68,1-Spin*.24*ability);
        // Unwind power before the rear tires saturate on corner exit.
        gas=Min(gas,1-.78*Ramp(Abs(RearSlip)/Setup.RearPeakSlip,.43,.90));
        gas*=1-(1-ability)*.18;
        return new(gas,brake,steer);
    }
}
