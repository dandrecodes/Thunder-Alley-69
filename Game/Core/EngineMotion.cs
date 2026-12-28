using static System.Math;

namespace Bellflower;

// Visual response of the engine mounts. Never feeds back into the dyno or drive.
public struct EngineMotion
{
    double _cycle, _rock, _velocity, _roughness;
    public double Roll { get; private set; }
    public double FanAngle { get; private set; }

    public void Advance(double delta, double rpm, Dyno? setup, double throttle, int misfires=0)
    {
        if (rpm <= 0 || setup == null) { this = default; return; }
        if (delta <= 0) return;

        // Integrate turns so an RPM change cannot jump the crank or fan backwards.
        FanAngle = (FanAngle + delta * rpm * .059) % Tau;
        double speed = Clamp((rpm - setup.Idle) / (.878 * setup.Redline - setup.Idle), 0, 1);
        double idle = 1 / (1 + Pow(Max(0, rpm - setup.Idle) / 620, 2));
        double timing = Abs(setup.Car.Tune.Timing - setup.TargetTiming);
        double uneven = Clamp(1.7 * setup.Stumble + setup.CompressionLoss + .026 * timing, 0, 1);
        _roughness += (uneven - _roughness) * (1 - Exp(-delta * 12));

        // Opening the throttle loads the mounts, then the reaction fades as RPM
        // catches up. Lifting off produces a smaller recoil in the other direction.
        double load = (throttle - speed) * (throttle >= speed ? 1 : .42);
        double torque = Clamp(setup.E.Torque * setup.TorqueMultiplier / 320, .4, 1.4);
        double target = -.009 * torque * load;
        // Only the audio simulation decides which power strokes actually missed.
        if (misfires > 0)
            _velocity += Min(2, Sqrt(misfires)) * (.105 + .16 * setup.Misfire) * (.3 + .7 * idle);
        _cycle = (_cycle + rpm * delta / 120) % 1;
        int steps = (int)Ceiling(delta * 240);
        double dt = delta / steps;
        for (int i = 0; i < steps; i++) {
            _velocity += ((target - _rock) * 900 - 26 * _velocity) * dt;
            _rock += _velocity * dt;
        }

        double phase = Tau * _cycle;
        double pulse = .00065 * Sin(2 * phase);
        double lope = .0046 * _roughness * (Sin(phase) + .36 * Sin(2 * phase + .8));
        // Isolate high-frequency vibration at speed. Keep the top of the engine
        // inside the bay even when a misfire coincides with throttle lift.
        Roll = Clamp(_rock + idle * (pulse + lope), -.016, .016);
    }
}
