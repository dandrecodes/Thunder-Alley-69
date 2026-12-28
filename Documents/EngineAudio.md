# Engine audio

Open `Build/Engine Test/Bellflower Engine Test.exe` to listen. Keep the executable, the PCK file, the data folder, and the licenses together. The preview starts with a 1968 Dodge Charger. It uses temporary cars and disables wear. It never opens a career save.

You can also listen to the two WAV files in the same folder.

- `Charger 383.wav` follows a stock Charger from idle through a quarter-mile run and back to idle.
- `Charger builds.wav` repeats the same rev with three setups. It starts stock. At 6 seconds, you hear long-tube headers, a race cam, and open cutouts. At 12 seconds, you hear the supercharged build.

## Listen for wear

The [wear comparison](../QA/EngineMotion/Engine-wear.wav) uses the 1955 Chevy 210 and the engine bay microphone. Each four-second example starts at idle and repeats the same throttle input.

| Start | Example | What to listen for |
| --- | --- | --- |
| 0 s | Healthy engine | Steady idle |
| 4 s | Worn engine block | Deep bearing knock that gets louder under load |
| 8 s | Worn camshaft | Metallic taps as the valves close |
| 12 s | Worn exhaust | A hiss that pulses as exhaust valves open |
| 16 s | Worn pistons | A weaker firing pulse and a puff as pressure escapes |
| 20 s | Worn spark plugs | Intermittent gaps in the firing rhythm |

The game uses block wear to estimate bearing wear. Cylinder head wear also causes valve clatter. Either the manifolds or the exhaust can leak. The compression effect uses pressure loss from the pistons, heads and block. The game models one cylinder as weaker than the others.

## Preview controls

| Control | Action |
| --- | --- |
| Hold **W**, **Space**, or **Hold to rev** | Rev the engine in neutral. Release to hear it coast down. |
| **Enter** | Start or stop an assisted quarter-mile run. |
| **Left** or **Right** | Change cars. You can also select a car from the list. |
| **E** | Cycle through compatible engines. |
| **B** | Cycle through builds. Available parts depend on the engine. |
| **C** | Switch between the outside, engine bay, and cabin microphones. |
| **M** | Mute or resume the engine. |
| **Esc** | Close the preview. |

## Connect a scene

Add one `EngineAudio` child per audible engine. Call one of these methods on the main thread after updating the simulation.

```csharp
// Racing
sound.Follow(race.Player, inCabin ? EngineMic.Cabin : EngineMic.Outside);

// Garage
sound.Rev(setup, rpm, throttle, EngineMic.EngineBay);
```

Use a throttle value from 0 to 1. Reuse the `Dyno` snapshot until the tune or installed parts change. Call `sound.Silence()` when leaving a running state. It fades out and stops the worker. The player also cleans up when it leaves the scene tree. Use `VolumeDb` and `Bus` for mixing.

For a second engine, follow `race.Other` with a separate player whenever the opponent is present. Start the opponent at `VolumeDb = -12` and reduce the level as the cars move apart.

For a visible engine, call `sound.TakeMisfires()` once per rendered frame and pass the count to `CarModel.Animate`. The synthesizer marks missed power strokes in the audio buffer. The player estimates when each stroke reaches the speakers from the queue depth and output latency. The next animation frame applies the impulse. Shift cuts, fuel cuts and the rev limiter do not trigger misfire jolts.

The game owns RPM, shifts, engine condition, and performance. Firing Order synthesizes stereo audio at 48 kHz on a worker thread. Cylinder count, firing banks, displacement, compression, valve timing, intake, exhaust, and misfires affect the sound. Pipe geometry and the microphone mix are approximations. The preview uses a simple free-rev curve in neutral and the game's `Drive` model for a pass.

## Build and test on Windows

Use Godot 4.8 .NET, the .NET 10 SDK, and Visual Studio Build Tools with **Desktop development with C++**. MSBuild compiles the native library and copies it and the license into both build and publish outputs.

Run these commands from the project root. Replace `$godot` with the path to the Godot .NET console executable.

```powershell
dotnet build Game/BellflowerNights.csproj
& $godot --path Game --scene res://EngineBench.tscn -- mustang
dotnet run --project Tests -c Release -- --audio
& $godot --headless --path Game --script ../Tests/EnginePlayback.gd
dotnet run --project Tests -c Release -- --engine-demo charger Charger.wav
dotnet run --project Tests -c Release -- --engine-comparison charger Builds.wav
dotnet run --project Tests -c Release -- --engine-wear Wear.wav
```

To export the preview separately, install the matching Godot .NET export templates and run `./Tools/BuildEngineBench.ps1 -Godot $godot`. The script stages the preview under `QA/EngineExport` and leaves the game's start scene unchanged.

To verify the Windows build, run a single pass with the dummy audio driver. The preview checks that the car finishes, the mixer receives audio without clipping, and the generator reports no skips. It exits with a nonzero code if a check fails.

```powershell
$preview = (Resolve-Path 'Build/Engine Test/Bellflower Engine Test.exe').Path
$test = Start-Process -FilePath $preview -ArgumentList '--headless -- charger --pass' -WindowStyle Hidden -Wait -PassThru
$test.ExitCode
```

## Source

The native bridge builds [Meenic/firing-order](https://github.com/Meenic/firing-order/blob/1ac83c18551f7cf099feefebb1ff24f5e97ce1d9/firing-order.cpp) with `FIRING_ORDER_NO_APP`. Local hooks guarded by `BELLFLOWER_AUDIO` call [WearAudio.h](../Native/FiringOrder/WearAudio.h) during cylinder simulation and mixing. Keep the [MIT license](Licenses/firing-order.txt) with the game. The [Speedway Motors firing order guide](https://www.speedwaymotors.com/the-toolbox/engine-firing-order-1-8-4-3-6-5-7-2-gm-ford-mopar-and-more/145781) documents the Ford bank sequences used in the bridge.
