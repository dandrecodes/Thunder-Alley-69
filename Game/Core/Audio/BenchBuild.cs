namespace Bellflower;

// Use the same compatibility and installation rules as a garage work order.
// The preview builds a fresh car every time and never opens a career.
internal static class BenchBuild
{
    public static int Count(EngineSpec engine) => engine.Early || engine.Cylinders != 8 ? 3 : 4;

    public static Car Create(Model model, EngineSpec engine, int level)
    {
        var car = Car.Create(model);
        void Fit(Slot slot, string key)
        {
            var part = Part.Create(car.Shop(slot).First(s => s.Key == key));
            var issue = car.Change(slot, part, [part]);
            if (issue != "") throw new InvalidOperationException(issue);
        }
        if (engine != car.Engine) Fit(Slot.Block, engine.Id);
        if (level == 0) return car;
        Fit(Slot.Headers, "long");
        if (engine.Cylinders == 8) Fit(Slot.Exhaust, level == 1 ? "dual" : "cut");
        if (level >= 2) { Fit(Slot.Cam, "solid"); car.Tune.Idle += 175; }
        if (level == 3) {
            Fit(Slot.Pistons, "forged");
            Fit(Slot.Intake, "blower");
            Fit(Slot.Carb, "dual");
            Fit(Slot.Plugs, "cold");
        }
        var settings = new Dyno(car);
        car.Tune.Timing = (int)settings.TargetTiming;
        car.Tune.Mixture = (int)settings.TargetMix;
        return car;
    }
}
