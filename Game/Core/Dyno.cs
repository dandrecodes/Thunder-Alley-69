namespace Bellflower;

using static System.Math;

// A snapshot of one setup. The game remeasures it after a change and before each run.
public sealed class Dyno
{
    public readonly Car Car;
    public readonly EngineSpec E;
    public readonly double[] Gears;
    public readonly double Axle, Radius, Mass, Wheelbase, DragArea, Peak, Limit, Grip, CornerGrip, Braking, Loss, Redline, Idle;
    public readonly double TargetTiming, TargetMix, Knock, Vacuum, Compression, CompressionPsi, CompressionLoss, Stumble, Misfire, Cooling;
    public readonly double ClutchHold, ShiftDelay, Roll, YawResponse, IntakeRestriction, HeatLoad, DiffGrip, Burnout, PressureLoss;
    public readonly double TorquePeak, OptimumLaunch, TractiveBias, TorqueMultiplier;
    public readonly double RearWeight, CgHeight, YawInertia, FrontPeakSlip, RearPeakSlip;
    public readonly double ShiftTorque;
    public readonly double BearingWear, ValveWear, ExhaustLeak;
    public readonly int Horsepower, PeakRpm;
    public readonly bool Blown, Automatic;
    public readonly string Summary;
    public double TurnRadius(double mph) => Pow(mph * .44704,2) / (9.806 * CornerGrip);
    public string Plug => Misfire > .2 ? "Oily deposits" : Knock > .12 ? "Speckled porcelain" :
        Car.Tune.Mixture > TargetMix + 1 ? "Black soot" : Car.Tune.Mixture < TargetMix - 1 ? "Chalk white" : "Light tan";
    public string Diagnosis => Knock > .06 ? "Knock under load. Retard the timing." :
        Stumble > .13 ? "Rough idle. Check mixture and plugs." :
        CompressionPsi < 95 ? "Low compression. Test the rings and heads." :
        Abs(Car.Tune.Timing - TargetTiming) > 2 ? "Check the distributor with the timing light." :
        Abs(Car.Tune.Mixture - TargetMix) > 1 ? "Read the plugs and adjust the mixture." :
        "Steady vacuum. Listen for changes under load.";

    public Dyno(Car car)
    {
        Car = car; E = car.Engine;
        var t = car.Tune;
        int G(Slot s) => car.Grade(s);
        double D(Slot s) => car.Fitted.GetValueOrDefault(s)?.Defect ?? 1;
        double V(Slot s) => car.Fitted.GetValueOrDefault(s)?.Spec.Value ?? 0;
        double flow = V(Slot.Carb), bores = V(Slot.Intake);
        int cam = G(Slot.Cam), heads = G(Slot.Heads), plugs = G(Slot.Plugs), intake = G(Slot.Intake), ignition = G(Slot.Ignition);
        Blown = intake == 3;
        Compression = E.Compression + .5 * G(Slot.Pistons);
        CompressionLoss = .43 * D(Slot.Pistons) + .18 * D(Slot.Heads) + .13 * D(Slot.Block);
        BearingWear = D(Slot.Block);
        ValveWear = Max(D(Slot.Cam), D(Slot.Heads));
        ExhaustLeak = Max(D(Slot.Headers), D(Slot.Exhaust));
        CompressionPsi = (Compression * 16.4 - cam * 5) * (1 - CompressionLoss);
        TargetTiming = E.Timing + cam + ignition + (heads > 0 ? 1 : 0) - (Blown ? 4 : 0) - G(Slot.Pistons);
        TargetMix = (Blown ? 3 : intake >= 2 ? 1 : 0) + cam + (G(Slot.Headers) > 0 ? 1 : 0);
        double advance = t.Timing - TargetTiming, lean = TargetMix - t.Mixture;
        Knock = Clamp((advance - 1.5 + Max(0, lean) * .62 + (Blown ? 2.0 : 0) + Max(0,Compression - 11) * 1.2 - plugs * 2.4) / 12, 0, 1);
        Misfire = Clamp(.53 * D(Slot.Plugs) + .31 * D(Slot.Ignition) + .15 * D(Slot.Carb) + Max(0, -lean - 3) * .06, 0, 1);
        Stumble = Min(.6, Misfire + Abs(lean) * .024 + Max(0, (E.Early ? 520 : 630) + cam * 100 - t.Idle) * .001 + .15 * D(Slot.Intake));
        Idle = Clamp(t.Idle - Stumble * 245, 390, 1350);
        Vacuum = Clamp(19.8 - cam * 2.4 - Abs(lean) * .6 - Abs(advance) * .3 - Stumble * 7 - D(Slot.Intake) * 5 - D(Slot.Pistons) * 3, 3, 22);
        Redline = E.Limit + cam * 290 + heads * 85 + ignition * 90;
        Limit = Redline * 1.125;
        TorquePeak = E.TorquePeak + cam * 270 + heads * 120 + (intake == 2 ? 180 : 0);
        Peak = Max(TorquePeak + 500, E.PowerPeak + (cam == 2 ? 700 : cam * 240) + heads * 110 + (intake == 2 ? 160 : 0));
        var requiredFlow = E.Cubes * Peak * (Blown ? 1.35 : .85) / 3456;
        IntakeRestriction = Max(0, requiredFlow - flow) / Max(140,requiredFlow);
        double carbLift = bores >= 4 && E.Barrels <= 2 ? .073 : bores > E.Barrels ? .035 : bores < E.Barrels ? -.085 : 0;
        double exhaustLift = G(Slot.Exhaust) * .026 + G(Slot.Headers) * .036 - (E.Barrels >= 4 ? .026 : 0);
        double flowGain = carbLift + exhaustLift + (G(Slot.Cleaner) == 1 ? .012 : 0) + heads * .055 + cam * .068 + G(Slot.Pistons) * .029
                         + ignition * .012 + (intake == 2 ? .038 : 0) + (Blown ? .385 : 0);
        double tuneLoss = Min(.62, Pow(lean,2) * .00205 + Pow(advance,2) * .00132 + Knock * .17 + Misfire * .33);
        double conditionLoss = .24 * D(Slot.Pistons) + .22 * D(Slot.Block) + .16 * D(Slot.Cam) + .16 * D(Slot.Heads)
                             + .13 * D(Slot.Carb) + .12 * D(Slot.Intake) + .075 * D(Slot.Cleaner)
                             + .035 * (D(Slot.Exhaust) + D(Slot.Headers));
        TorqueMultiplier = Max(.25, (1 - tuneLoss) * (1 - conditionLoss));
        var factoryFlow = E.Cubes * E.PowerPeak * .85 / 3456;
        var allowance = E.Barrels == 2 ? Max(0, 1-300 / factoryFlow) : 0;
        var airflow = Max(.5, 1 + flowGain - .43 * Max(0,IntakeRestriction - allowance));
        _peakTorque = E.Torque * (1 + flowGain * .61 + (Blown ? .075 : 0)) * TorqueMultiplier;
        _topTorque = E.HP * 5252 / Peak * airflow * TorqueMultiplier;
        _lowPenalty = Max(0, flow - Max(500,requiredFlow * 1.42)) * (Blown ? .00009 : .00042) + cam * .053 + (heads == 2 ? .068 : 0);
        _spark = ignition == 1 ? 0 : cam * .022;
        double max = 0;
        for (int rpm=1000; rpm<=Limit; rpm+=25) {
            double hp = Torque(rpm) * rpm / 5252;
            if (hp > max) { max = hp; PeakRpm = rpm; }
        }
        Horsepower = (int)Round(max);
        Automatic = car.Auto;
        Gears = car.Box switch {
            "A" or "R" when car.Model.Brand == "Mopar" => [2.45,1.45,1],
            "A" or "R" => [2.46,1.46,1], "P" => [1.76,1], "D" => [1.82,1], "H" => [3.82,2.63,1.45,1],
            "4" when E.Family == "Windsor" => [2.78,1.93,1.36,1],
            "4" when E.Bell == "Mopar B/RB" => [2.66,1.91,1.39,1],
            "4" => [2.52,1.88,1.46,1], "M" => [2.20,1.64,1.28,1],
            _ when car.Model.Year < 1942 => [3.12,1.92,1],
            _ when car.Model.Brand == "Ford" => [2.99,1.75,1],
            _ => [2.94,1.68,1]
        };
        Axle = Max(2.25,V(Slot.Axle));
        Radius = car.Model.Radius * (.97 + G(Slot.Tires) * .004);
        Wheelbase = car.Model.Wheelbase * .0254;
        Mass = (car.Model.Pounds + E.Pounds - car.Model.Engine.Pounds + 165 - 22 * G(Slot.Wheels)
             - heads * 12 + (Blown ? 97 : 0) + (Automatic ? 54 : 0) - (Spec.IsAuto(car.Model.Gearbox) ? 54 : 0)) * .453592;
        double cd = car.Model.Shape switch {
            "rod" or "buck" or "truck" => .69, "vette" or "glass" => .383, "fast" or "pony" or "stub" => .426,
            "post" or "fat" or "panel" => .521, _ => .476
        };
        DragArea = cd * .815 * car.Model.Width * car.Model.Height * .0254 * .0254;
        // Advertised period power is measured with accessories and exhaust loads removed.
        // Fraction transmitted after converter, pump and driveline losses.
        double efficiency = car.Box == "R" ? .813 : Automatic ? .773 : .821;
        // The race valve body overlaps engagement of the two clutch packs.
        ShiftTorque = car.Box == "R" ? .65 * (1-D(Slot.Gearbox)) : 0;
        Loss = (E.Early ? .845 : E.Family == "Windsor" ? .79 : .86) * efficiency * (1 - D(Slot.Diff) * .08 - D(Slot.Axle) * .065);
        ClutchHold = Max(.22, 1 - D(Slot.Clutch) * .56) * (G(Slot.Clutch) == 1 ? 675 : Max(225, car.Model.Engine.Torque * 1.09));
        ShiftDelay = (car.Box == "R" ? .085 : Automatic ? .18 : car.Box == "3" ? .42 : car.Box == "M" ? .215 : .30) + D(Slot.Gearbox) * .345;
        OptimumLaunch = Min(E.Limit*.66, (Automatic ? 1650 : 2060) + G(Slot.Clutch) * 500 + cam * 145);
        int tire = G(Slot.Tires);
        PressureLoss = Abs(t.Pressure - (tire == 2 ? 16 : tire == 1 ? 25 : 27));
        DiffGrip = G(Slot.Diff) == 1 ? 1.067 : 1;
        TractiveBias = .464 + (G(Slot.Bars) == 2 ? .038 : 0) + (G(Slot.Shocks) == 2 ? .03 : 0) - (E.Pounds-car.Model.Engine.Pounds)*.000072;
        Grip = (tire == 2 ? 1.27 : tire == 1 ? .946 : E.Early ? .712 : .823) * DiffGrip *
            (1 - D(Slot.Tires) * .39 - D(Slot.Wheels) * .064 - PressureLoss * .009);
        Roll = (1 - G(Slot.Springs) * .14 - (G(Slot.Bars)==1?.24:0) + D(Slot.Springs)*.2 + D(Slot.Bars)*.2);
        YawResponse = ((G(Slot.Shocks)==1 ? 1.16 : G(Slot.Shocks)==2 ? .83 : 1.0) - D(Slot.Shocks)*.31) / Roll;
        CornerGrip = (tire == 2 ? .54 : tire == 1 ? .86 : .735) * (1 - D(Slot.Tires)*.37 - Abs(t.Pressure-29)*.007)
             * (1 + (G(Slot.Bars)==1?.092:0) + G(Slot.Springs)*.047 - D(Slot.Springs)*.096 - D(Slot.Wheels)*.093);
        // Estimated mass distribution for each body style. Launch aids change
        // traction but don't move the centre of mass of a parked car.
        double rear = car.Model.Shape switch {
            "truck" or "buck" => .405, "ute" => .425, "wagon" or "panel" => .49,
            "vette" or "glass" => .485, "wide" or "hardtop" or "fin" => .445, _ => .464
        };
        RearWeight = Clamp(rear-(E.Pounds-car.Model.Engine.Pounds+(Blown?97:0)-heads*12)*.00012,.37,.51);
        CgHeight = Clamp(car.Model.Height*.0254*.39-.038*G(Slot.Springs),.40,.72);
        YawInertia = Mass * Pow(car.Model.Length*.0254*.267,2);
        // Radians at peak lateral force. Heavy noses push earlier and
        // compliant sidewalls need more slip to develop cornering force.
        RearPeakSlip = (tire==1?.078:tire==2?.127:.09)*(1+.21*D(Slot.Tires)+.005*PressureLoss);
        FrontPeakSlip = RearPeakSlip + .023 + (.464-RearWeight)*.16 + .014*(Roll-1);
        Braking = (.655 + G(Slot.Brakes)*.083) * (1 - D(Slot.Brakes)*.51) * (1 - D(Slot.Tires)*.28);
        Burnout = G(Slot.Bars)==2 ? .83 : 1;
        Cooling = 1 + G(Slot.Cooling)*.41 - D(Slot.Cooling)*.44;
        HeatLoad = 1 + Knock * 1.07 + Max(0,lean)*.055 + (Blown ? .34 : 0) + (G(Slot.Cam) * .049);
        Summary = $"{Horsepower} hp at {PeakRpm:N0} rpm   /   {Axle:0.00} rear";
    }
    readonly double _peakTorque, _topTorque, _lowPenalty, _spark;

    public double Torque(double rpm)
    {
        if (rpm < TorquePeak) {
            double u = 1 - Max(0,rpm) / TorquePeak;
            return _peakTorque * Max(.35, 1 - .52*u*u - _lowPenalty * u * 1.6);
        }
        if (rpm < Peak) {
            double u = (rpm - TorquePeak) / (Peak - TorquePeak);
            double slope = -_topTorque * (Peak - TorquePeak) / Peak;
            return (_peakTorque + (_topTorque - _peakTorque) * u*u*(3-2*u) + slope*u*u*(u-1)) * (1 - _spark * u);
        }
        double v = (rpm - Peak) / Max(400,Limit - Peak);
        return _topTorque * (1 - _spark) * Peak/rpm * Max(.23, 1 - .46*v*v);
    }
}
