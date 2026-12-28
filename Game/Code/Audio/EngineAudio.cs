using Godot;
using System.Runtime.InteropServices;

namespace Bellflower;

// One player per audible engine. Follow and Rev run on the main thread.
// The producer owns the simulation and writes only to the generator's FIFO.
public partial class EngineAudio : AudioStreamPlayer
{
    const int Block = 256;
    readonly Lock _gate = new();
    EngineFrame _frame;
    EngineProfile _wanted, _current;
    System.Threading.Thread? _worker;
    volatile AudioStreamGeneratorPlayback? _output;
    volatile bool _ready, _closing;
    volatile string? _error;
    Vector2[] _first = [];
    int _reserve, _targetFrames;
    double _drainTime;
    readonly Queue<long> _misses = new(256);
    long _submitted;
    int _capacity;
    double _latency;

    public bool Streaming => _output != null;
    public int Underruns => _output?.GetSkips() ?? 0;
    internal long DeliveredMisfires { get; private set; }
    public string? Failure => _error;

    public override void _Ready()
    {
        // The headless driver pulls 4,096 frames at once. Hardware drivers
        // usually request much shorter blocks. Keep one pull plus margin.
        _latency = AudioServer.GetOutputLatency();
        double period = Math.Max(_latency,
            AudioServer.GetTimeSinceLastMix() + AudioServer.GetTimeToNextMix());
        if (AudioServer.GetDriverName() == "Dummy") period = 4096 / AudioServer.GetMixRate();
        double seconds = Math.Clamp(period * 1.4 + .023, .048, .25);
        _targetFrames = (int)Math.Ceiling(seconds * FiringOrder.SampleRate);
        // Prime with extra audio during scene/shader startup. Let this drain
        // to the normal target so it doesn't delay subsequent pedal changes.
        _first = new Vector2[_targetFrames + FiringOrder.SampleRate / 10];
        Stream = new AudioStreamGenerator { MixRate = FiringOrder.SampleRate, BufferLength = (float)seconds + .101f };
        SetProcess(false);
    }

    public void Follow(Drive drive, EngineMic mic = EngineMic.Outside)
        => Submit(drive.Setup, EngineFrame.From(drive, mic));

    public void Rev(Dyno setup, double rpm, double throttle, EngineMic mic = EngineMic.EngineBay)
        => Submit(setup, EngineFrame.Rev(setup, rpm, throttle, mic));

    public void Silence()
    {
        lock (_gate) {
            _frame = default;
            _misses.Clear();
        }
    }

    // The producer runs ahead of the speakers. Use the actual FIFO depth,
    // including the larger startup buffer, to time each jolt on the main thread.
    public int TakeMisfires()
    {
        if (_output == null || _wanted != _current) return 0;
        double delay = Math.Max(0, _latency - AudioServer.GetTimeSinceLastMix());
        lock (_gate) {
            long heard = _submitted - (_capacity - _output.GetFramesAvailable()) - (long)(delay * FiringOrder.SampleRate);
            int count = 0;
            while (_misses.TryPeek(out long sample) && sample <= heard) {
                _misses.Dequeue();
                if (heard - sample < FiringOrder.SampleRate / 10) count++;
            }
            DeliveredMisfires += count;
            return count;
        }
    }

    // Called by the producer under _gate. Bound the queue for offscreen engines.
    void RecordMisfires(ReadOnlySpan<int> offsets, int frames)
    {
        foreach (int offset in offsets) {
            if (_misses.Count == 256) _misses.Dequeue();
            _misses.Enqueue(_submitted + offset);
        }
        _submitted += frames;
    }

    void Submit(Dyno setup, EngineFrame frame)
    {
        if (frame.Rpm <= 0) { Silence(); return; }
        var profile = EngineProfile.From(setup);
        lock (_gate) {
            _wanted = profile;
            _frame = frame;
        }
        if (_worker == null && _error == null) SetProcess(true);
    }

    public override void _Process(double delta)
    {
        if (_error != null) {
            GD.PushError("Engine audio stopped. " + _error);
            Shutdown();
            return;
        }
        if (_worker != null && (_wanted != _current || _frame.Rpm <= 0)) {
            // Don't block the game on calibration if the player switches
            // engines before a newly selected one has started.
            if (!_ready) return;
            if (_output != null) {
                // Allow the fade and any remaining startup audio to drain.
                if (_drainTime <= 0) {
                    int extra = Math.Max(0, _reserve - _output.GetFramesAvailable());
                    _drainTime = (double)(_targetFrames + extra) / FiringOrder.SampleRate + .035;
                    return;
                }
                _drainTime -= delta;
                if (_drainTime > 0) return;
            }
            Shutdown();
        }
        _drainTime = 0;
        if (_frame.Rpm <= 0) { SetProcess(false); return; }
        if (_worker == null) {
            _current = _wanted;
            _closing = _ready = false;
            _worker = new System.Threading.Thread(Produce) {
                IsBackground = true, Name = "Firing Order", Priority = System.Threading.ThreadPriority.AboveNormal
            };
            _worker.Start();
            SetProcess(true);
        }
        if (_ready && _output == null) {
            // Don't let the mixer read the empty queue between Play and priming.
            AudioServer.Lock();
            try {
                Play();
                var output = (AudioStreamGeneratorPlayback)GetStreamPlayback();
                _capacity = output.GetFramesAvailable();
                _reserve = Math.Max(0, _capacity - _targetFrames);
                if (!output.PushBuffer(_first)) _error = "Could not fill the engine playback buffer.";
                _output = output;
            } finally { AudioServer.Unlock(); }
        }
    }

    void Produce()
    {
        try {
            // Calibration can take several video frames. Start playback only
            // after it finishes, then render independently of the frame rate.
            using var synth = new FiringOrder(_current);
            var block = new Vector2[Block];
            var samples = MemoryMarshal.Cast<Vector2, float>(block.AsSpan());
            EngineFrame frame;
            lock (_gate) frame = _wanted == _current ? _frame : default;
            Span<int> misses = stackalloc int[256];
            int count = synth.Render(frame, MemoryMarshal.Cast<Vector2, float>(_first.AsSpan()), misses);
            lock (_gate) RecordMisfires(misses[..count], _first.Length);
            _ready = true;
            while (!_closing) {
                var output = _output;
                if (output == null || !output.CanPushBuffer(Block + _reserve)) {
                    System.Threading.Thread.Sleep(2);
                    continue;
                }
                lock (_gate) frame = _wanted == _current ? _frame : default;
                count = synth.Render(frame, samples, misses);
                lock (_gate) {
                    if (output.PushBuffer(block)) RecordMisfires(misses[..count], Block);
                }
            }
        } catch (Exception ex) {
            _error = ex.Message;
        }
    }

    void Shutdown()
    {
        _closing = true;
        _worker?.Join();
        _worker = null;
        _submitted = 0;
        _misses.Clear();
        if (_output != null) {
            Stop();
            _output.Dispose();
            _output = null;
        }
        SetProcess(false);
    }

    public override void _ExitTree() => Shutdown();
}
