// Runs after the stereo microphone mix at 48 kHz. All filters and envelope
// state belong to one voice, including when two cars share the start line.
struct V8Tone {
    Biquad dry[2], spread, body, bank, drive, edge, rolloff, pulse, power;
    const double size, pipes, cam, idle, variation, exhaust;
    double phase = 0, idleBlend = 0;

    static Biquad highpass(double hz, double q) {
        Biquad b;
        const double w = 2 * PI * hz / RATE, c = std::cos(w);
        const double a = std::sin(w) / (2 * q);
        b.b0 = b.b2 = (1 + c) / (2 * (1 + a));
        b.b1 = -2 * b.b0;
        b.a1 = -2 * c / (1 + a);
        b.a2 = (1 - a) / (1 + a);
        return b;
    }

    V8Tone(const Profile& p, const EngineSpec& spec)
        : size(clampd((p.litres - 5.65) / 1.5, 0, 1)), pipes(p.exhaust),
          cam(p.cam == 2 ? 1.0 : p.cam == 1 ? .42 : 0), idle(p.idle),
          variation(spec.burnVar), exhaust(spec.exLevel) {
        dry[0] = dry[1] = highpass(27, .68);
        spread.lowpass(200, .7071, RATE);
        body = highpass(32, .73);
        bank.bandpass(110 - 15 * size, .78, RATE);
        drive.lowpass(125, .7071, RATE);
        edge = highpass(96, .78);
        rolloff.lowpass(255, .7071, RATE);
        pulse = highpass(46, .7071);
        power.lowpass(5, .51, RATE);
    }

    // Give the exhaust a stronger and weaker group of pulses per four-stroke
    // cycle. Cam overlap adds burn variation at idle. Neither changes the game's
    // crank speed, forces spark cuts or creates false wear events.
    void update(EngineSpec& spec, double rpm, double throttle, int frames) {
        const double dt = frames / double(RATE);
        phase += rpm * dt / 120;
        phase -= std::floor(phase);
        const double low = clampd(1 - (rpm - idle) / 650, 0, 1) * clampd(1 - 3 * throttle, 0, 1);
        idleBlend += (low - idleBlend) * (1 - std::exp(-dt / .048));
        spec.burnVar = variation + .19 * cam * idleBlend;
        const double depth = (.19 * size + .34 * cam + .035 * pipes) * idleBlend;
        spec.exLevel = exhaust * (1 + depth * std::sin(2 * PI * phase));
    }

    void mix(float* stereo, int frames, int mic, double start, double end) {
        const bool cabin = mic == static_cast<int>(Mic::Cabin);
        const bool bay = mic == static_cast<int>(Mic::EngineBay);
        const double weight = (cabin ? .55 : bay ? 1.13 : 1.0)
                            * ((pipes == 0 ? .87 : 1.03) + .40 * size);
        const double trim = cabin ? .81 : bay ? .62 : .74;
        const double bias = std::tanh(.70);
        for (int i = 0; i < frames; ++i) {
            const double l = .72 * stereo[2*i], r = .72 * stereo[2*i+1];
            // Keep some of the uneven bank rhythm when the two channels sum
            // to mono. Leave the original stereo image in the direct signal.
            const double side = spread.run(.5 * (l - r));
            const double bass = body.run(.5 * (l + r) + .60 * side);
            const double x = drive.run(bass);
            // Asymmetric saturation makes the low idle note audible on small
            // speakers. Back it off under load so the upper harmonics stay clear.
            const double grit = (std::tanh(31 * x - .70) + bias) / 15;
            const double energy = std::max(0.0, power.run(x*x)) / .0013;
            const double harmonics = rolloff.run(edge.run(grit));
            const double note = weight * ((.84 + .24 * size * idleBlend) * bank.run(bass)
                + (1.28 + 2.10 / (1 + energy * energy)) * harmonics
                + (.28 + .10 * size + .05 * pipes) * pulse.run(side));
            const double left = trim * (.93 * dry[0].run(l) + note);
            const double right = trim * (.93 * dry[1].run(r) + note);
            // Link both channels and reserve the same headroom for the rival.
            const double peak = std::max(std::abs(left), std::abs(right));
            double gain = start + (end - start) * i / frames;
            if (peak > .52) gain *= (.52 + .18 * std::tanh((peak - .52) / .18)) / peak;
            stereo[2*i] = static_cast<float>(left * gain);
            stereo[2*i+1] = static_cast<float>(right * gain);
        }
    }
};
