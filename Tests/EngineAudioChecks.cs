using Bellflower;
using System.Diagnostics;
using System.Runtime.InteropServices;

static class EngineAudioChecks
{
    const int Rate = FiringOrder.SampleRate;
    const int Tick = Rate / 120;

    static double Rms(ReadOnlySpan<float> samples)
    {
        double sum = 0;
        foreach (float x in samples) sum += x * x;
        return Math.Sqrt(sum / samples.Length);
    }

    static double Tone(ReadOnlySpan<float> samples, double hz)
    {
        double re = 0, im = 0;
        for (int i = 0; i < samples.Length; i += 2) {
            var (sin, cos) = Math.SinCos(Math.PI * hz * i / Rate);
            re += cos * samples[i];
            im += sin * samples[i];
        }
        return Math.Sqrt(re * re + im * im) * 4 / samples.Length;
    }

    public static void Run(Action<bool, string> check, bool full)
    {
        check(Marshal.SizeOf<EngineProfile>() == 80 && Marshal.SizeOf<EngineFrame>() == 20, "audio ABI");
        CheckFaults(check);
        var charger = Car.Create(Catalogue.Models["charger"]);
        var d = new Drive(charger, Course.Get(Route.Harbor), -3, false);
        var setup = d.Setup;
        var profile = EngineProfile.From(setup);
        check(profile.Cylinders == 8 && Math.Abs(profile.Litres - 6.276) < .002, "383 displacement");
        d.Stage(new(1), Race.Step);
        check(EngineFrame.From(d).Gas == 1 && EngineFrame.From(d).Rpm > setup.Idle, "staged RPM and throttle");
        d.ShiftTime = setup.ShiftDelay;
        check(EngineFrame.From(d).Cut == 1 && EngineFrame.From(d).Gas < .1, "shift cut");
        d.ShiftTime = 0;
        d.MissTimer = .05;
        check(EngineFrame.From(d).Cut == 1, "missed shift");
        d.Fail("test");
        check(EngineFrame.From(d) == default, "failed engine stops");
        check(EngineFrame.Rev(setup, setup.Limit, 2) is { Gas: 1, Cut: 2 }, "limiter");
        check(EngineFrame.Rev(setup, double.NaN, 1) == default, "invalid RPM");
        using var sound = new FiringOrder(profile);
        float[] block = new float[Rate];
        sound.Render(EngineFrame.Rev(setup, setup.Idle, 0, EngineMic.Outside), block);
        double idle = Rms(block.AsSpan(Rate / 2));
        check(idle > .0001, "audible idle");
        foreach (int rpm in new[] { 1800, 3600 }) {
            var frame = EngineFrame.Rev(setup, rpm, .85, EngineMic.Outside);
            sound.Render(frame, block);
            sound.Render(frame, block);
            double hz = rpm * profile.Cylinders / 120.0;
            double firing = Tone(block, hz);
            double off = (Tone(block, hz + 8) + Tone(block, hz - 8)) * .5;
            Console.WriteLine($"Charger {rpm} rpm   {hz} Hz   tone {firing:F4}   adjacent {off:F4}   rms {Rms(block):F4}");
            check(firing > off * 3, $"firing frequency at {rpm} rpm");
            check(Rms(block) > idle, "load raises level");
        }
        sound.Render(default, block);
        check(Rms(block.AsSpan(Rate / 4)) == 0, "silence after fade");
        charger.Fitted.Remove(Slot.Plugs);
        check(EngineFrame.Rev(setup, setup.Idle, 0) == default, "incomplete engine cannot run");
        if (!full) return;

        CheckV8Tone(check, profile);
        var timer = Stopwatch.StartNew();
        float peak = 0;
        double minIdle = 1, maxIdle = 0;
        var tested = new HashSet<string>();
        void CheckCar(Car car) {
            var dyno = new Dyno(car);
            var p = EngineProfile.From(dyno);
            using var synth = new FiringOrder(p);
            var label = $"{car.ModelId} {car.Engine.Id}";
            check(car.Running && p.Cylinders == car.Engine.Cylinders, label);
            tested.Add(car.Engine.Id);
            foreach (var mic in Enum.GetValues<EngineMic>()) {
                foreach (var (rpm, gas) in new[] { (dyno.Idle, 0.0), (dyno.Peak, 1.0), (dyno.Limit, 1.0) }) {
                    synth.Render(EngineFrame.Rev(dyno, rpm, gas, mic), block);
                    float top = 0;
                    foreach (float v in block) top = Math.Max(top, Math.Abs(v));
                    peak = Math.Max(peak, top);
                    double rms = Rms(block.AsSpan(Rate / 2));
                    check(top < .71 && rms > .0001 && rms < .45, $"{label} {mic} {rpm} rpm peak {top} rms {rms}");
                    if (gas == 0 && mic == EngineMic.Outside) {
                        minIdle = Math.Min(minIdle, rms);
                        maxIdle = Math.Max(maxIdle, rms);
                    }
                }
            }
            if (p.Cylinders < 8) {
                const int rpm = 2400;
                var steady = EngineFrame.Rev(dyno, rpm, .75, EngineMic.Outside);
                synth.Render(steady, block);
                synth.Render(steady, block);
                double hz = rpm * p.Cylinders / 120.0;
                double firing = Tone(block, hz);
                double off = (Tone(block, hz + 8) + Tone(block, hz - 8)) * .5;
                Console.WriteLine($"{label}  {rpm} rpm   {hz} Hz   tone {firing:F4}   adjacent {off:F4}");
                check(firing > off * 3, $"{label} firing frequency");
            }
        }
        int combinations = 0;
        foreach (var model in Catalogue.Models.Values) {
            CheckCar(Car.Create(model));
            foreach (var e in Catalogue.Engines.Values.Where(e => Catalogue.Accepts(model, e))) {
                for (int stage = 0; stage < BenchBuild.Count(e); stage++) {
                    var built = BenchBuild.Create(model, e, stage);
                    check(built.Running && built.Engine == e, $"preview {model.Id} {e.Id} build {stage}");
                    combinations++;
                }
            }
        }
        Console.WriteLine($"{combinations} preview combinations verified");
        foreach (var e in Catalogue.Engines.Values.Where(e => !tested.Contains(e.Id))) {
            var car = Car.Create(Catalogue.Models.Values.First(m => Catalogue.Accepts(m, e)));
            var part = Part.Create(car.Shop(Slot.Block).First(s => s.Key == e.Id));
            check(car.Change(Slot.Block, part, [part]) == "", "crate " + e.Id);
            CheckCar(car);
        }
        var mustang = Catalogue.Models["mustang"];
        var modified = BenchBuild.Create(mustang, mustang.Engine, 3);
        check(EngineProfile.From(new(modified)) is { Blown: 1, Cam: 2, Headers: 1, Exhaust: 2 }, "modified motor");
        CheckCar(modified);
        modified[Slot.Plugs].Wear = .93;
        check(EngineProfile.From(new(modified)).Misfire > .2, "worn plugs cause misfires");
        CheckCar(modified);
        check(tested.Count == Catalogue.Engines.Count, "all engine types rendered");
        Console.WriteLine($"Audio   {tested.Count} engines   peak {peak:F4}   idle RMS {minIdle:F4} to {maxIdle:F4}   {timer.Elapsed.TotalSeconds:F1}s");
        CheckRace(check);
    }

    static void CheckV8Tone(Action<bool, string> check, EngineProfile charger)
    {
        // Hold the crank at 840 rpm (56 Hz firing rate) and change one part
        // at a time. Sum to mono so stereo separation can't mask missing bass.
        var baseline = charger with { Idle = 840, Cam = 0, Exhaust = 1 };
        (double Bass, double Harmonic, double Swing) Idle(EngineProfile p) {
            using var voice = new FiringOrder(p);
            var data = new float[Rate * 4];
            voice.Render(new(840, 0, 0, 0, EngineMic.Outside), data);
            check(data.All(x => Math.Abs(x) < .71f), "V8 idle headroom");
            var mono = data.AsSpan(Rate); // Skip the first half second.
            for (int i = 0; i < mono.Length; i += 2)
                mono[i] = mono[i+1] = (mono[i] + mono[i+1]) * .5f;
            const int window = Rate / 10; // 50 ms of stereo frames
            double sum = 0, squares = 0;
            int count = mono.Length / window;
            for (int i = 0; i < count; i++) {
                double amp = Rms(mono.Slice(i * window, window));
                sum += amp;
                squares += amp * amp;
            }
            return (Tone(mono, 56), Tone(mono, 112), Math.Sqrt(count * squares / (sum * sum) - 1));
        }
        var stock = Idle(baseline);
        var street = Idle(baseline with { Cam = 1 });
        var race = Idle(baseline with { Cam = 2 });
        var open = Idle(baseline with { Exhaust = 2 });
        var small = Idle(baseline with { Litres = 4.7f });
        var big = Idle(baseline with { Litres = 7.2f });
        check(stock.Harmonic > .20 * stock.Bass, "V8 idle carries on small speakers");
        check(street.Swing > stock.Swing * 1.3 && race.Swing > street.Swing * 1.3, "cam idle progression");
        check(open.Harmonic > stock.Harmonic * 1.3, "cutouts strengthen the exhaust harmonics");
        check(big.Bass > small.Bass * 1.08, "larger V8 has a heavier idle pulse");
        Console.WriteLine($"V8 idle variation / stock {stock.Swing:F3} street {street.Swing:F3} race {race.Swing:F3}");
    }

    static void CheckFaults(Action<bool,string> check)
    {
        var car=Car.Create(Catalogue.Models["210"]);
        var clean=EngineProfile.From(new(car));
        var frame=new EngineFrame(720,0,0,0,EngineMic.EngineBay);
        float[] Render(EngineProfile p) {
            using var voice=new FiringOrder(p);
            var samples=new float[Rate*2];
            voice.Render(frame,samples);
            return samples;
        }
        var reference=Render(clean);
        foreach(var slot in new[]{Slot.Block,Slot.Cam,Slot.Heads,Slot.Headers,Slot.Exhaust,Slot.Pistons}) {
            car[slot].Wear=.92;
            var profile=EngineProfile.From(new(car));
            check(slot switch {
                Slot.Block=>profile.Bearings>.8,
                Slot.Heads or Slot.Cam=>profile.Valves>.8,
                Slot.Headers or Slot.Exhaust=>profile.Leak>.8,
                _=>profile.CompressionLoss>.8
            },slot+" wear mapped to audio");
            var samples=Render(profile);
            check(samples.All(x=>Math.Abs(x)<.71f),slot+" audio headroom");
            for(int i=0;i<samples.Length;i++)samples[i]-=reference[i];
            var change=Rms(samples.AsSpan(Rate/2));
            Console.WriteLine($"{slot} wear / difference RMS {change:F5} / healthy {Rms(reference):F5}");
            check(change>.001,slot+" audible fault");
            car[slot].Wear=0;
            check(EngineProfile.From(new(car))==clean,slot+" repair clears sound");
        }
        // At 720 rpm a V8 has one firing opportunity every 1,000 stereo frames.
        using var faulty=new FiringOrder(clean with {Idle=720,Misfire=1});
        int[] events=new int[256];
        var stereo=new float[Rate*4];
        int count=faulty.Render(frame,stereo,events);
        Console.WriteLine($"Misfires / {count} missed strokes in two seconds");
        check(count>10&&count<80,"irregular missed strokes");
        for(int i=1;i<count;i++) {
            var gap=events[i]-events[i-1];
            check(gap>950&&Math.Abs(gap-1000*Math.Round(gap/1000d))<=48,"missed stroke timed to cylinder");
        }
        foreach(int cut in new[]{1,2})
            check(faulty.Render(frame with {Cut=cut},stereo,events)==0,"intentional spark cut");
        check(faulty.Render(default,stereo,events)==0 && Rms(stereo.AsSpan(Rate))==0,"silence clears events");
    }

    static void CheckRace(Action<bool, string> check)
    {
        var entry = new Entry { Route = Route.Harbor, Kind = RaceKind.HeadsUp, Opponent = 1 };
        var rival = new Rival { Car = Car.Create(Catalogue.Models["mustang"]), Rank = 2 };
        var race = new Race(Car.Create(Catalogue.Models["charger"]), entry, rival, 1);
        var player = race.Player;
        var other = race.Other!;
        using var local = new FiringOrder(EngineProfile.From(player.Setup));
        using var away = new FiringOrder(EngineProfile.From(other.Setup));
        float[] cabin = new float[Tick * 2], outside = new float[Tick * 2];
        float peak = 0;
        int concurrent = 0, cuts = 0;
        race.Stage();
        while (!race.Over && race.Clock < 60) {
            race.Tick(new(1), ShiftMode.Assisted, false, false, true);
            var frame = EngineFrame.From(player, EngineMic.Cabin);
            local.Render(frame, cabin);
            away.Render(EngineFrame.From(other), outside);
            if (frame.Cut == 1) cuts++;
            if (Rms(cabin) > .001 && Rms(outside) > .001) concurrent++;
            for (int i = 0; i < cabin.Length; i++)
                peak = Math.Max(peak, Math.Abs(cabin[i] + outside[i] * .25f));
        }
        check(player.Finished && other.Finished && cuts > 0, "race and gear shifts");
        check(concurrent * Race.Step > 10 && peak is > .01f and < 1f, "both engines audible without clipping");
        check(EngineFrame.From(player) == default && EngineFrame.From(other) == default, "finished engines stop");
        Console.WriteLine($"Race mix   {concurrent * Race.Step:F1}s together   peak {peak:F4}   {cuts} ticks of ignition cut");
    }

    // Capture the native output as 48 kHz, 16-bit stereo PCM.
    sealed class Wave : IDisposable
    {
        readonly float[] block = new float[Tick * 2];
        readonly BinaryWriter file;
        public double Duration => (file.BaseStream.Position - 44.0) / (4 * Rate);

        public Wave(string path)
        {
            file = new BinaryWriter(File.Create(path));
            file.Write("RIFF"u8); file.Write(0); file.Write("WAVEfmt "u8); file.Write(16);
            file.Write((short)1); file.Write((short)2); file.Write(Rate); file.Write(Rate * 4);
            file.Write((short)4); file.Write((short)16); file.Write("data"u8); file.Write(0);
        }
        public void Play(FiringOrder synth, EngineFrame frame)
        {
            synth.Render(frame, block);
            foreach (float x in block) file.Write((short)Math.Round(32767 * x));
        }
        public void Dispose()
        {
            using (file) {
                int length = (int)file.BaseStream.Position;
                file.Seek(4, SeekOrigin.Begin); file.Write(length - 8);
                file.Seek(40, SeekOrigin.Begin); file.Write(length - 44);
            }
        }
    }

    public static void WriteWearComparison(string path)
    {
        using var wave=new Wave(path);
        foreach(var slot in new Slot?[]{null,Slot.Block,Slot.Cam,Slot.Exhaust,Slot.Pistons,Slot.Plugs}) {
            var car=Car.Create(Catalogue.Models["210"]);
            if(slot is Slot worn)car[worn].Wear=.92;
            var d=new Dyno(car);
            using var synth=new FiringOrder(EngineProfile.From(d));
            Console.WriteLine($"{wave.Duration:F0}s   {slot?.Label()??"Healthy"}");
            double rpm=d.Idle;
            for(int i=0;i<480;i++) {
                double gas=Math.Clamp(Math.Min((i-217)/25d,(325-i)/18d),0,.56);
                double target=d.Idle+gas*(.878*d.Redline-d.Idle);
                rpm+=(target-rpm)*(1-Math.Exp(-Race.Step*(gas>.1?3.7:1.93)));
                wave.Play(synth,i<448?EngineFrame.Rev(d,rpm,gas):default);
            }
        }
    }

    // Repeat the same throttle and peak RPM for each build, six seconds apart.
    public static void WriteComparison(string model, string path)
    {
        var body = Catalogue.Models[model];
        using var wave = new Wave(path);
        foreach (int stage in new[] { 0, 2, 3 }) {
            if (stage >= BenchBuild.Count(body.Engine)) continue;
            var d = new Dyno(BenchBuild.Create(body, body.Engine, stage));
            using var synth = new FiringOrder(EngineProfile.From(d));
            Console.WriteLine($"{wave.Duration:F0}s   {body.Title}   build {stage}   {d.Horsepower} hp");
            double rpm = d.Idle;
            for (int i = 0; i < 720; ++i) {
                double gas = Math.Clamp(Math.Min((i - 156) / 38.0, (372 - i) / 18.0), 0, .85);
                double target = d.Idle + (body.Engine.Limit * .87 - d.Idle) * gas / .85;
                rpm += (target - rpm) * (1 - Math.Exp(-Race.Step * (target > rpm ? 2.4 : 1.85)));
                wave.Play(synth, i < 672 ? EngineFrame.Rev(d, rpm, gas, EngineMic.Outside) : default);
            }
        }
        Console.WriteLine($"{wave.Duration:F2}s audio   {path}");
    }

    public static void WriteDemo(string model, string path)
    {
        var car = Car.Create(Catalogue.Models[model]);
        var d = new Drive(car, Course.Get(Route.Harbor), -3, false);
        using var synth = new FiringOrder(EngineProfile.From(d.Setup));
        using var wave = new Wave(path);
        void Play(EngineFrame frame) => wave.Play(synth, frame);
        var timer = Stopwatch.StartNew();
        for (int i = 0; i < 3 * 120; i++) {
            d.Stage(new(i < 210 ? 0 : .67), Race.Step);
            Play(EngineFrame.From(d));
        }
        d.Leave(0);
        int gear = 1;
        while (!d.Finished && !d.Failed && d.Elapsed < 60) {
            d.Tick(new(1), Race.Step);
            if (gear != d.Gear) {
                Console.WriteLine($"Shift at {d.Elapsed + 3:F2}s  {d.LastChange:F0} rpm  {gear} to {d.Gear}");
                gear = d.Gear;
            }
            if (!d.Finished) Play(EngineFrame.From(d));
        }
        for (int i = 0; i < 3 * 120; i++) {
            double rpm = d.Setup.Idle + (d.Rpm - d.Setup.Idle) * Math.Exp(-i / 85.0);
            Play(EngineFrame.Rev(d.Setup, rpm, 0, EngineMic.Outside));
        }
        for (int i = 0; i < 12; i++) Play(default);
        Console.WriteLine($"{car.Model.Title}   {wave.Duration:F2}s audio rendered in {timer.Elapsed.TotalSeconds:F2}s   {path}");
    }
}
