using static System.Math;

namespace Bellflower;

public readonly record struct InputState(double Gas, double Brake = 0, double Steer = 0, int Shift = 0, bool Clutch = false);
public enum ShiftMode { Assisted, Manual, Clutch }

public sealed partial class Drive
{
    public readonly Dyno Setup;
    public readonly Course Track;
    public readonly Car Car;
    public readonly bool RecordWear;
    public double Speed, Side, Heading, Yaw, Position, Rpm, Travel, Spin, SpinSeconds, Braking, Gas, Water, ShiftTime;
    public double Steer, Slip, TireAngle, Accel, LatG, RevTime, BrakeHeat, ClutchHeat, Wasted, LastChange, LastImpact = -5;
    public int Gear = 1, Scrapes, BadShifts;
    public bool Failed, Red, Finished, Started;
    public double Elapsed, Reaction, SixtyMph, SixtyFoot, Eighth, EighthMph, Trap, TrapMark, WheelTurn, MissTimer, TimeLost;
    public string Reason = "";
    public string Cue = "";
    public double CueLeft;
    public double Mph => Speed * 2.2369363;
    public double GreenAt;
    public double Lane;
    public double BestShift => Min(Setup.Redline * .997, Max(Setup.Peak, Car.Tune.Shift));
    public double ShiftDuration { get; private set; }
    public double LaunchRpm { get; private set; }
    public double TotalTime => Finished ? Reaction + Elapsed : double.MaxValue;
    public double Fraction => Clamp(Position/Track.Length,0,1);
    public double BrakeG => Setup.Braking * (1 - Max(0, BrakeHeat - .72) * .38);
    // The starter warms a cold engine before staging. Residual coolant heat
    // raises that baseline on a quick turnaround.
    public static double StartingWater(Car car,int rest=0) =>
        76 + 20 * car[Slot.Cooling].Heat * Career.MotorHeatFactor(rest);
    readonly bool[] _canFail = new bool[Components.All.Length];
    readonly double _sideLimit;
    double _pedal, _stuck, _driverLag, _clutchKick;
    public Drive(Car car, Course track, double lane, bool wear)
    {
        Setup = new(car); Car = car; Track = track;
        Side = Lane = lane; RecordWear = wear;
        Panels = wear ? car.Panels : car.Panels.Copy();
        _sideLimit = track.Width - car.Model.Width * .0127 - .15;
        Rpm = Setup.Idle;
        ShiftDuration = Setup.ShiftDelay;
        foreach (var p in car.Fitted.Values) _canFail[(int)p.Slot] = p.Warned;
        Water = StartingWater(car);
        BrakeHeat = car[Slot.Brakes].Heat;
        ClutchHeat = car[Slot.Clutch].Heat;
    }
    public void Message(string message, double seconds = 1.6) { Cue=message; CueLeft = seconds; }
    public void Stage(InputState input, double dt)
    {
        _pedal = Clamp(input.Gas,0,1);
        Gas = _pedal;
        double target = Setup.Idle + _pedal * (Min(Setup.Redline*.94, Car.Tune.Launch) - Setup.Idle);
        Rpm += (target-Rpm) * Min(1,dt*11);
    }
    public void Leave(double reaction,bool clutchRelease=false)
    {
        LaunchRpm = Rpm;
        // A quick clutch release transfers flywheel momentum to the tires.
        // Excess rpm costs grip and heats the clutch even on a clean shift.
        if (clutchRelease && !Setup.Automatic) {
            double revs = Max(0,LaunchRpm-Setup.Idle)/Max(1,Setup.OptimumLaunch-Setup.Idle);
            _clutchKick = Min(.75,.38*revs);
            ClutchHeat += .045*revs*revs;
        }
        Started = true; Reaction = Max(0, reaction);
        if (reaction < -.00001) { Red = true; Message("Red light", 3); }
    }
    public void Tick(InputState input, double dt, ShiftMode mode = ShiftMode.Assisted)
    {
        if (!Started || Finished || Failed) return;
        var s = Setup;
        Elapsed += dt; CueLeft -= dt;
        var road = Track.At(Position,Side);
        Gas = Clamp(input.Gas,0,1);
        Braking = Clamp(input.Brake,0,1);
        ShiftTime = Max(0,ShiftTime-dt); MissTimer = Max(0,MissTimer-dt);
        _pedal += (Gas - _pedal)*Min(1,dt*17);
        bool manual = mode != ShiftMode.Assisted && !s.Automatic;
        double shiftAt = s.Automatic ? BestShift : Min(BestShift,Max(s.Peak,BestShift*.96));
        int requested = manual ? Sign(input.Shift) : Rpm > shiftAt && Speed > 3 && _pedal > .24 ? 1 : 0;
        if (!manual && Gear > 1 && Rpm < Max(s.Idle*1.48, s.TorquePeak*.84) && _pedal > .2) requested = -1;
        if (ShiftTime <= 0 && requested != 0 && Gear + requested >= 1 && Gear+requested <= s.Gears.Length) {
            if (manual && mode == ShiftMode.Clutch && !input.Clutch) {
                BadShifts++; MissTimer = .35; ShiftTime = ShiftDuration = .35;
                if (RecordWear) Car[Slot.Gearbox].Damage += .023;
                Message("Hold the clutch to shift.");
            } else {
                LastChange = Rpm;
                ShiftDuration = s.ShiftDelay;
                if (manual && requested > 0 && Rpm < s.Peak*.74) { BadShifts++; Message("Early shift",.9); }
                else if (manual && requested > 0 && Abs(Rpm-BestShift) < 245) {
                    // Shorten the interruption in torque, preserving any delay from worn parts.
                    double accuracy = Clamp((245-Abs(Rpm-BestShift))/145,0,1);
                    ShiftDuration -= accuracy * (mode == ShiftMode.Clutch ? .125 : .08);
                    Message("Clean shift",.8);
                }
                Gear += requested;
                ShiftTime = ShiftDuration;
            }
        }
        double ratio = s.Gears[Gear-1]*s.Axle;
        double motor = Speed * ratio / s.Radius * 60 / (2*PI);
        bool open = manual && mode == ShiftMode.Clutch && input.Clutch;
        var launch = Min(Car.Tune.Launch,s.Redline*.95);
        double minRpm = s.Idle + (launch - s.Idle) * _pedal * (Gear == 1 ? 1 : .5);
        double target = open ? s.Idle + _pedal * (s.Limit-s.Idle) : Max(minRpm,motor*(1+Spin*.17));
        double capacity = s.ClutchHold * (1 - Max(0,ClutchHeat-1)*.3);
        double excess = Max(0,s.Torque(Clamp(target,s.Idle,s.Redline)) * _pedal - capacity);
        if (!open) target += excess * 3.7;
        double smoothing = ShiftTime > 0 ? 11 : 26;
        Rpm += (Min(s.Limit*1.16,target) - Rpm) * Min(1,dt*smoothing);
        double over = Max(0,(Rpm-s.Redline)/s.Redline);
        if (over > .01) RevTime += dt;
        double torque = Min(capacity, s.Torque(Rpm) * _pedal);
        if (s.Automatic && Gear == 1)
            torque *= 1 + Clamp(1-motor/Max(LaunchRpm,1000),0,1) * (Car.Grade(Slot.Clutch)>0 ? 1.15 : .91);
        if (Gear == 1 && !s.Automatic && motor < launch)
            torque *= Clamp(.84 + .16*LaunchRpm/s.OptimumLaunch, .84, 1.19)
                + _clutchKick * Max(0,1-Elapsed/.55);
        if (ShiftTime > 0) torque *= s.ShiftTorque;
        if (open || Rpm >= s.Limit * .995 || MissTimer > 0) torque = 0;
        double heatPenalty = 1 - Clamp((Water-104)*.011,0,.42);
        double drive = torque * 1.355818 * ratio * s.Loss / s.Radius * heatPenalty;
        double weight = s.Mass * 9.80665;
        double transfer = Clamp(Accel / 9.80665 * .52 / s.Wheelbase, -.085,.145);
        double straightGrip = weight * s.Grip * (s.TractiveBias + transfer);
        if (Track.Drag) straightGrip *= 1.055*LaunchGrip;
        double driveDemand = Min(1,drive / Max(straightGrip,100));
        double grip = straightGrip * Sqrt(1-.68*_rearUse*_rearUse);
        double spinTarget = Clamp((drive-grip) / Max(100,grip) * 1.15,0,2.5);
        Spin += (spinTarget-Spin)*Min(1,dt*9);
        if (Spin > .10) SpinSeconds += dt;
        Wasted += Max(0,drive-grip) * dt;
        drive = Min(drive,grip) * (1 - Min(.175, Spin * .132 * s.Burnout));
        double engineBrake = (open || ShiftTime > 0 ? 0 : weight * .028 * (1 - _pedal) * Min(1,Speed/4));
        double resist = .5*1.195*s.DragArea*Speed*Speed + weight * (.0155 + Speed*Speed*.000016 + Pow(Max(0,Speed-25),2)*.000066 + s.PressureLoss*.00029 + road.Slope) + engineBrake;
        resist += weight*.019*Rub*Min(1,Speed/3) + .5*1.195*s.DragArea*Speed*Speed*.24*Obstruction;
        double braking = Braking * weight * BrakeG;
        var inertia = 1 + .027 + ratio*ratio*.00043 - Car.Grade(Slot.Wheels)*.012;
        Accel = (drive - resist - braking) / (s.Mass*inertia);
        Speed = Max(0,Speed+Accel*dt);
        if (Speed < .5) _stuck += dt; else _stuck = 0;
        if (_stuck>24) { Fail("Stopped on the course"); return; }
        BrakeHeat = Max(0,BrakeHeat + dt * (Braking * Speed * .0046 / (1 + Car.Grade(Slot.Brakes)*.65) - .04 - BrakeHeat*.022));
        ClutchHeat = Max(0,ClutchHeat + dt * ((Max(0,1-motor/Max(Rpm,800)) * _pedal *.53 + excess *.003) - .082));
        Water += dt * (.21 + _pedal * (Rpm/s.Redline) * 1.86 * s.HeatLoad - s.Cooling*(1-.44*Obstruction)*(.012 + Speed*.00045)*(Water-66));
        double old = Position;
        SteerRoad(input,road,driveDemand,dt);
        double dist = Max(0,Position-old);
        Travel += dist;
        WheelTurn += (Speed * (1+Spin*.48) + Spin) * dt / s.Radius;
        if (RecordWear) Wear(dt, dist / 1609.344, over, excess);
        if (SixtyMph==0 && Mph >= 60) SixtyMph = Elapsed;
        if (SixtyFoot==0 && Position >= 18.288) SixtyFoot = Elapsed;
        if (Eighth==0 && Position >= 201.168) { Eighth = Elapsed; EighthMph = Mph; }
        double Crossing(double mark) => Elapsed - dt * Clamp((Position-mark)/Max(.000001,dist),0,1);
        if (TrapMark==0 && Position >= Track.Length-20.1168) TrapMark = Crossing(Track.Length-20.1168);
        if (Position >= Track.Length && !Failed) {
            Finished = true;
            Elapsed = Crossing(Track.Length);
            Trap = 45 / Max(.01, Elapsed-TrapMark);
        }
        if (Elapsed > 240) Fail("Time limit");
    }

    public void Fail(string reason) { Failed=true; Reason = reason; }

    void Wear(double dt, double miles, double over, double excess)
    {
        var s = Setup;
        double r = Rpm/s.Redline;
        double work = dt * (.10 + .9*Gas) * (.07 + r*r);
        double hot = Max(0,Water-102)*.035;
        double boost = s.Blown ? 1.0 : 0;
        double knock = s.Knock*Gas*Gas;
        double throttle = Gas*dt;
        Car.Odometer += miles;
        foreach (var (slot,p) in Car.Fitted) {
            double strain=0, damage=0, heat=0;
            switch (slot) {
                case Slot.Block:
                    strain = work * (.00034 + hot*.0024 + boost*.00016);
                    damage = dt*(Max(0,over-.075)*.073 + Max(0,hot-.65)*.017);
                    heat=(Water-53)*.018; break;
                case Slot.Pistons:
                    strain = work * (.00041 + knock*.0029 + boost*.00054) * (p.Spec.Grade==1 ? .72 : 1);
                    damage = dt*(Max(0,knock-.47)*.017 + Max(0,over-.065)*.125);
                    heat = r*.75 + knock; break;
                case Slot.Cam: case Slot.Heads:
                    strain = work * (.00031 + r*r*.00019 + hot*.002);
                    damage = dt*Max(0,over-.025)*.186; heat=r*.82 + hot; break;
                case Slot.Ignition: case Slot.Plugs:
                    strain = work * (.0008 + Abs(Car.Tune.Mixture-s.TargetMix)*.00022 + knock*.001);
                    heat = r; break;
                case Slot.Carb: case Slot.Intake: case Slot.Cleaner:
                    strain = work*(slot == Slot.Cleaner ? .00077 : .00035) + miles*.001;
                    heat = r*.52; break;
                case Slot.Cooling: strain=work*(.00051+hot*.003); heat=(Water-50)/57; break;
                case Slot.Headers: case Slot.Exhaust: strain=work*.00024; heat = r*.91; break;
                case Slot.Clutch:
                    strain = throttle * (.00008 + ClutchHeat*.0025 + excess*.000028 +
                        (MissTimer > 0 ? .01 : 0)); heat=ClutchHeat; break;
                case Slot.Gearbox:
                    strain = work * (.00017 + .00032 * r) + dt*(ShiftTime>0?.002:0);
                    heat = r*.54 + ClutchHeat*.4; break;
                case Slot.Axle: case Slot.Diff:
                    strain = work * (.00023 + Spin*.00095 + Max(0,s.Horsepower-Car.Model.Engine.HP)*.0000017);
                    heat = Gas*.47 + Spin*.56; break;
                case Slot.Brakes:
                    strain = dt * Braking * (.0007+Speed*.000078+BrakeHeat*.0017);
                    heat=BrakeHeat; break;
                case Slot.Tires:
                    strain = miles * .012 + dt * (.0076*Spin + .002*Abs(LatG) + .0035*Slip) * (p.Spec.Grade==2 ? 1.39 : 1);
                    heat=Spin*1.22 + Abs(LatG)*.85 + Speed*.006; break;
                default: strain = miles*(.0029 + Abs(LatG)*.003); heat=Abs(LatG)*.5; break;
            }
            p.Use(miles, strain, damage, Max(0,heat), _canFail[(int)slot], dt);
            if (p.Health <= 0) { if(!Failed)Fail($"{slot.Label()} failed"); return; }
        }
    }

}
