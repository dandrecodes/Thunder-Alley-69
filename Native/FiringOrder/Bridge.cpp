// Bellflower Nights uses only the synthesizer and microphones from Meenic/firing-order.
// Upstream 1ac83c18551f7cf099feefebb1ff24f5e97ce1d9. See Documents/Licenses/firing-order.txt.
#define FIRING_ORDER_NO_APP
#define BELLFLOWER_AUDIO
#include <optional>
#include "vendor/firing-order.cpp"

#ifdef _WIN32
#define API extern "C" __declspec(dllexport)
#else
#define API extern "C" __attribute__((visibility("default")))
#endif

namespace {
// Blittable parameters shared with FiringOrder.cs. No pointers to game objects
// cross the boundary. The renderer owns all cylinder, delay and filter state.
struct Profile {
    int32_t cylinders, bankOrder, early, cam, headers, exhaust, blown;
    float litres, compression, idle, redline, wheelbase, breathing, stumble, misfire, knock;
    float bearings, valves, leak, compressionLoss;
};
struct Frame {
    float rpm, gas;
    int32_t gear, cut, mic;
};
static_assert(sizeof(Profile) == 80 && sizeof(Frame) == 20 && RATE == 48000);

#include "V8Tone.h"

EngineSpec configure(const Profile& p) {
    // Keep the Muscle V8's two uneven banks even with a single tailpipe.
    // A strong crossover rejoins the pulses downstream of the manifolds.
    static const EngineSpec muscle = makeEngines().front();
    EngineSpec s = muscle;
    if (p.cylinders == 4)
        s.cyl = layout(even(4), {0}, {0.54, 0.42, 0.51, 0.37});
    else if (p.cylinders == 6)
        s.cyl = layout(even(6), {0}, {0.64, 0.51, 0.39, 0.65, 0.43, 0.53});
    else if (p.bankOrder == 1) // Windsor and FE, 1-5-4-2-6-3-7-8
        s.cyl = layout(even(8), {0,1,0,0,1,0,1,1}, {0.81,0.85,0.54,0.68,0.72,0.61,0.66,0.56});
    else if (p.bankOrder == 2) // Early Ford, 1-5-4-8-6-3-7-2
        s.cyl = layout(even(8), {0,1,0,1,1,0,1,0}, {0.73,0.83,0.49,0.58,0.66,0.56,0.63,0.64});

    s.litres = p.litres;
    s.compression = p.compression;
    s.idle = p.idle;
    s.redline = p.redline;
    s.boreStroke = p.early ? 0.86 : p.cylinders == 8 ? 1.13 : 0.91;
    s.breath = p.breathing;
    s.plenum = 0.60 * s.litres;
    s.evo = 126 - 8 * p.cam;
    s.evc = 374 + 9 * p.cam;
    s.ivo = 347 - 9 * p.cam;
    s.ivc = 584 + 12 * p.cam;
    s.burnVar = 0.035 + 0.032 * p.cam + 0.16 * p.stumble;
    s.mechLevel = 0.15 + 0.025 * p.cam + 0.12 * p.knock;
    s.inLevel = p.blown ? 0.46 : 0.28;
    if (p.blown) {
        s.blown = Blown::Roots;
        s.boostBar = 0.58;
        s.whistle = 1.30;
    }

    // Pipe lengths in metres. Scale the street system to the chassis and
    // the primaries to cylinder volume. Cutouts bypass both mufflers.
    const double scale = std::cbrt(s.litres / p.cylinders / 0.7);
    for (auto& c : s.cyl) c.headerLen = p.headers ? 0.64 + c.headerLen * 0.36 : c.headerLen * 0.62;
    s.headerDia = (p.headers ? 0.046 : 0.039) * scale;
    s.crossMix = p.exhaust == 0 ? 0.92 : 0.14;
    s.steep = 0.68 + 0.25 * p.exhaust + 0.1 * p.headers;
    s.crackle = (p.exhaust == 2 ? 0.29 : p.headers ? 0.075 : 0.018) + 0.04 * p.cam;
    s.exLevel = 0.78 + 0.18 * p.exhaust + 0.07 * p.headers;
    if (p.cylinders == 8 && p.exhaust == 2) {
        s.steep += .20;
        s.crackle += .12;
        s.exLevel += .12;
    }
    if (p.exhaust == 2) {
        s.exhaust = {{0.42, 0.079, 11000, 0.98}, {0.31, 0.079, 11500, 0.99}};
        s.bare = 1;
        s.crossAfter = -1;
    } else {
        const double dia = (p.exhaust ? 0.061 : 0.053) * scale;
        s.exhaust = {{0.94, dia, 7500, 0.97}, {p.wheelbase * 0.39, dia, 6700, 0.96},
                     {0.49, 0.142, p.exhaust ? 2850.0 : 1900.0, p.exhaust ? 0.93 : 0.87},
                     {p.wheelbase * 0.31, dia, 6400, 0.96}};
    }
    return s;
}

struct Voice {
    Engine engine;
    Studio studio;
    std::optional<V8Tone> tone;
    Rng rng;
    double rpm, gain = 0, cycle = 0;
    int gear = 0, limiter = 0;
    const double misfire;

    explicit Voice(const Profile& p) : engine(configure(p)), rpm(p.idle), misfire(p.misfire) {
        if (p.cylinders == 8) tone.emplace(p, engine.spec);
        engine.wear.bearing = p.bearings;
        engine.wear.valves = p.valves;
        engine.wear.leak = p.leak;
        engine.wear.compression = p.compressionLoss;
        engine.warmStart();
        // Upstream calibrates every pipe system to a common level. Restore
        // the difference between the mufflers and open cutouts before limiting.
        studio.volume = p.exhaust == 2 ? (p.blown ? 1.00 : 0.96)
                      : p.headers ? 0.74 : p.exhaust ? 0.66 : 0.60;
        // Let the cylinders charge before the audible fade-in.
        engine.hold(rpm, 0);
        float warm[2 * 240];
        for (int i = 0; i < 36; ++i) studio.render(engine, warm, 240);
    }

    int render(const Frame& f, float* out, int frames, int* offsets, int capacity) {
        int written = 0, position = 0;
        if (f.gear && gear && gear != f.gear) engine.click(6);
        gear = f.gear;
        // Ramp between control updates without restarting the simulation.
        // A microphone change dips to zero before switching the filter path.
        while (frames > 0) {
            const int n = std::min(frames, 48);
            if (gain == 0) studio.mic = f.mic;
            const double target = f.rpm > 0 && studio.mic == f.mic ? 1.0 : 0.0;
            const double step = n / (0.012 * RATE);
            const double next = gain + clampd(target - gain, -step, step);
            if (f.rpm <= 0 && gain == 0) {
                std::fill_n(out, frames * 2, 0.0f);
                return written;
            }
            if (f.rpm > 0) rpm += (f.rpm - rpm) * (1 - std::exp(-n / (0.009 * RATE)));
            if (misfire > 0) {
                cycle += rpm * n / (120.0 * RATE);
                if (cycle >= 1) {
                    cycle -= 1;
                    for (int i = 0; i < static_cast<int>(engine.spec.cyl.size()); ++i)
                        engine.setFiring(i, rng.uni() >= misfire * 0.42);
                }
            }
            // A held limiter alternates spark cuts and live cylinders. A
            // missed shift keeps the ignition cut for the whole event.
            limiter = f.cut == 2 ? (limiter + n) % (RATE / 18) : 0;
            // Keep the last combustion state during a fade. Instantly closing
            // the throttle plate here makes an impulse before the fade ends.
            if (f.rpm > 0) engine.hold(rpm, f.gas, f.cut == 1 || limiter > RATE / 37);
            engine.wear.misses = 0;
            if (tone) {
                tone->update(engine.spec, rpm, f.gas, n);
                studio.render(engine, out, n);
                // Fade after filtering so no resonator tails survive a stop.
                tone->mix(out, n, studio.mic.load(), gain, next);
            } else {
                studio.render(engine, out, n, gain, next);
                for (int i = 0; i < n * 2; ++i) out[i] *= 0.72f;
            }
            // Report actual missing power strokes in the same audio buffer,
            // with at most one millisecond of timing uncertainty.
            if (target > 0 && !f.cut)
                for (int i = 0; i < engine.wear.misses && written < capacity; ++i)
                    offsets[written++] = position + n / 2;
            position += n;
            gain = next;
            frames -= n;
            out += n * 2;
        }
        return written;
    }
};
}

API void* bf_create_v2(const Profile* profile) noexcept {
    try {
        return new Voice(*profile);
    } catch (...) {
        return nullptr;
    }
}

API void bf_destroy(void* handle) noexcept {
    delete static_cast<Voice*>(handle);
}

API int bf_render_v2(void* handle, const Frame* frame, float* stereo, int frames, int* offsets, int capacity) noexcept {
    return static_cast<Voice*>(handle)->render(*frame, stereo, frames, offsets, capacity);
}
