// Included after Firing Order's filters and engine specification. Each engine
// keeps its own resonators and noise source, separate from ignition randomness.
struct WearAudio {
    double bearing = 0, valves = 0, leak = 0, compression = 0;
    int misses = 0;
    Rng noise{0x51b2f739u};
    Biquad journal, block, rocker, seat, jet, puff;
    double knock = 0, tick = 0, hiss = 0, blowby = 0, breath = 0;

    WearAudio() {
        journal.bandpass(158, 4.0, SR);
        block.bandpass(470, 3.5, SR);
        rocker.bandpass(3150, 6.5, SR);
        seat.bandpass(5450, 5.0, SR);
        jet.bandpass(2160, .85, SR);
        puff.bandpass(370, .85, SR);
    }

    void stroke(const EngineSpec& spec, double firing, double prev, double ph,
                bool burning, bool spark, double& heat) {
        if (prev >= ph) return;
        // Model one especially weak cylinder. Reduce its charge before the
        // burn, and let a softer breath escape on the compression stroke.
        const bool weak = firing == 0;
        if (prev < -75 && ph >= -75 && burning && compression > 0) {
            heat *= 1 - compression * (weak ? .92 : .26);
            if (weak) blowby = compression;
        }
        if (prev < 0 && ph >= 0) {
            if (spark && !burning) ++misses;
            if (bearing > 0 && (weak || firing == 360))
                knock = bearing * (burning ? 1 : .32) * (.92 + .16 * noise.uni());
        }
        // Intake and exhaust valve seating angles are relative to firing TDC.
        if (valves > 0 && (weak || firing == 360)) {
            const double in = spec.ivc - 720, ex = spec.evc - 720;
            if ((prev < in && ph >= in) || (prev < ex && ph >= ex))
                tick = valves * (.62 + .6 * noise.uni());
        }
        if (leak > 0 && prev < spec.evo && ph >= spec.evo)
            hiss = leak * (weak ? 1 : .36) * (.8 + .4 * noise.uni());
    }

    void mix(double gas, double& mech, double& left, double& right) {
        if (bearing > 0) {
            mech += (30 * journal.run(knock) + 5 * block.run(knock)) * (.82 + 1.65 * gas);
            knock = 0;
        }
        if (valves > 0) {
            mech += (2.7 * rocker.run(tick) + 1.4 * seat.run(tick)) * (1 + .32 * gas);
            tick = 0;
        }
        if (leak > 0) {
            const double escape = jet.run(hiss * noise.bi()) * (.92 + 2.1 * gas);
            left += escape; right += escape * .78;
            mech += .33 * escape;
            hiss *= .99885;
        }
        if (compression > 0) {
            breath += .003 * (blowby - breath);
            mech += puff.run(breath * noise.bi()) * (.72 + .8 * gas);
            blowby *= .99939;
        }
    }
};
