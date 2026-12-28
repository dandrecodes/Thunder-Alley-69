using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Bellflower;

public enum EngineMic { Outside, EngineBay, Cabin }

// Value snapshots only. The audio worker never reads live parts or advances Drive.
// Field order and sizes match Native/FiringOrder/Bridge.cpp.
[StructLayout(LayoutKind.Sequential)]
internal readonly record struct EngineProfile(
    int Cylinders, int BankOrder, int Early, int Cam, int Headers, int Exhaust, int Blown,
    float Litres, float Compression, float Idle, float Redline, float Wheelbase,
    float Breathing, float Stumble, float Misfire, float Knock,
    float Bearings, float Valves, float Leak, float CompressionLoss)
{
    public static EngineProfile From(Dyno setup)
    {
        var car = setup.Car;
        var e = setup.E;
        int order = e.Family switch {
            "Windsor" or "FE" => 1,
            "Ford Y" or "Ford flathead" or "Merc flathead" => 2,
            _ => 0
        };
        double breath = (e.Early ? .76 : .94) + .065 * car.Grade(Slot.Heads)
            + .035 * car.Grade(Slot.Cam) - .19 * setup.IntakeRestriction;
        return new(e.Cylinders, order, e.Early ? 1 : 0, car.Grade(Slot.Cam),
            car.Grade(Slot.Headers), car.Grade(Slot.Exhaust), setup.Blown ? 1 : 0,
            (float)(e.Cubes * .016387064), (float)setup.Compression, (float)setup.Idle,
            (float)setup.Redline, (float)setup.Wheelbase, (float)Math.Clamp(breath, .62, 1.2),
            (float)setup.Stumble, (float)setup.Misfire, (float)setup.Knock,
            (float)setup.BearingWear, (float)setup.ValveWear, (float)setup.ExhaustLeak,
            (float)Math.Clamp(setup.CompressionLoss / .43, 0, 1));
    }
}

[StructLayout(LayoutKind.Sequential)]
internal readonly record struct EngineFrame(float Rpm, float Gas, int Gear, int Cut, EngineMic Mic)
{
    public static EngineFrame From(Drive drive, EngineMic mic = EngineMic.Outside)
    {
        if (drive.Failed || drive.Finished) return default;
        // Lift through the shift, cut spark briefly on engagement, then let
        // the game's changing RPM drive the rest of the shift.
        bool cut = drive.MissTimer > 0 || drive.ShiftTime > drive.ShiftDuration - .045;
        double gas = drive.ShiftTime > 0 ? drive.Gas * .06 : drive.Gas;
        var frame = Rev(drive.Setup, drive.Rpm, gas, mic);
        return frame with { Gear = drive.Gear, Cut = cut ? 1 : frame.Cut };
    }

    public static EngineFrame Rev(Dyno setup, double rpm, double gas, EngineMic mic = EngineMic.EngineBay)
    {
        if (!double.IsFinite(rpm) || !double.IsFinite(gas) || rpm <= 0 || !setup.Car.Running)
            return default;
        return new((float)Math.Min(rpm, setup.Limit * 1.16), (float)Math.Clamp(gas, 0, 1),
            0, rpm >= setup.Limit * .995 ? 2 : 0, mic);
    }
}

internal sealed class FiringOrder : SafeHandleZeroOrMinusOneIsInvalid
{
    public const int SampleRate = 48000;
    const string Library = "BellflowerEngine";

    // Godot loads the managed assembly from memory in the editor, so it has
    // no Assembly.Location. The native build and publish targets both put
    // the simulator in the game's .NET base directory.
    static FiringOrder()
    {
        string file = OperatingSystem.IsWindows() ? Library + ".dll"
            : "lib" + Library + (OperatingSystem.IsMacOS() ? ".dylib" : ".so");
        var native = new Lazy<IntPtr>(() => NativeLibrary.Load(Path.Combine(AppContext.BaseDirectory, file)));
        NativeLibrary.SetDllImportResolver(typeof(FiringOrder).Assembly,
            (name, _, _) => name == Library ? native.Value : IntPtr.Zero);
    }

    [DllImport(Library, EntryPoint = "bf_create_v2", CallingConvention = CallingConvention.Cdecl)]
    static extern IntPtr Create(in EngineProfile profile);
    [DllImport(Library, EntryPoint = "bf_destroy", CallingConvention = CallingConvention.Cdecl)]
    static extern void Destroy(IntPtr voice);
    [DllImport(Library, EntryPoint = "bf_render_v2", CallingConvention = CallingConvention.Cdecl)]
    static extern int Render(FiringOrder voice, in EngineFrame frame, ref float output, int frames, ref int offsets, int capacity);

    public FiringOrder(in EngineProfile profile) : base(true)
    {
        SetHandle(Create(profile));
        if (IsInvalid) throw new InvalidOperationException("Could not initialize Firing Order.");
    }

    public int Render(in EngineFrame frame, Span<float> stereo, Span<int> misses = default)
    {
        if ((stereo.Length & 1) != 0) throw new ArgumentException("Expected stereo pairs.", nameof(stereo));
        return stereo.IsEmpty ? 0 : Render(this, frame, ref MemoryMarshal.GetReference(stereo), stereo.Length / 2,
            ref MemoryMarshal.GetReference(misses), misses.Length);
    }

    protected override bool ReleaseHandle()
    {
        Destroy(handle);
        return true;
    }
}
