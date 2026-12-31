# Thunder Alley ’69

Thunder Alley ’69 is a single-player Windows game set in Southern California in 1969. Start with $725, look for a bargain in the Ledger and work on the car in your garage. Race the local clubs, compare time slips and decide what to spend your winnings on.

The game and its gameplay trailer were created using **OpenAI Astra 6.3**.

[![Watch the Thunder Alley ’69 gameplay trailer on YouTube](https://i.ytimg.com/vi/aFEPfNfPfPQ/maxresdefault.jpg)](https://youtu.be/aFEPfNfPfPQ)

**[Watch the full gameplay trailer on YouTube](https://youtu.be/aFEPfNfPfPQ)**

[Play the Windows build](https://github.com/dandrecodes/Thunder-Alley-69/releases/tag/v0.1.0) · [Driver’s handbook](Documents/Driver%27s%20handbook.md) · [Screenshots](Documents/Screenshots.md) · [Compare the cars](Documents/Cars.md)

[Download the 30-second cut (MP4)](https://github.com/dandrecodes/Thunder-Alley-69/releases/download/v0.1.0/Thunder-Alley-69-30s.mp4) · [Trailer cover (JPG)](https://github.com/dandrecodes/Thunder-Alley-69/releases/download/v0.1.0/Thunder-Alley-69-cover.jpg) · [Rebuild the trailer](Tools/Trailer/README.md)

[Title screen](Art/Screens/title.png)

## Play the preview

1. Open the [Windows preview release](https://github.com/dandrecodes/Thunder-Alley-69/releases/tag/v0.1.0).
2. Under **Assets**, download **Thunder-Alley-69-v0.1.0-Windows-x64.zip** and extract the entire ZIP.
3. Open the **Thunder Alley 69** folder and run `Thunder Alley 69.exe`. Keep the files together.

The Windows x64 preview includes the .NET runtime, engine audio and game data. You don’t need to install Godot or Blender to play.

Tutorials appear the first time you try something in each career. Choose **Got it** or press **Enter** or **Esc** to continue. Choose **I know what to do** to turn off tutorials across careers. In **Settings**, turn **Tutorials** back on to resume or choose **Replay tips** to start the tips over. **Driving hints** controls the launch and corner reminders separately.

Press **V** at the title screen to inspect the 1956 Ford F-100 without changing a save. Press **2** for the profile or **C** for the cab. Drag to look around, scroll to zoom and press **H** to hide controls. Press **V** again to browse all 52 vehicles. [Compare the two F-100 profiles](Documents/Cars.md#f-100-profiles) side by side.

Start with the ’55 Chevy if you want to try a tune-up and still have money for parts. In the garage, press **V** to visit the workbench and **A** or **D** to change walls. **B** opens the tools. **T** opens tuning. **M** opens the map. Try free practice at Harbor Dragway, then press **M** and **O** to meet Frank at the Orbit Drive-In. Press **E** to review the deal, **B** to negotiate the bet and course, or **N** to meet another driver. Hold **W** through the countdown for an assisted start. **C** switches the camera. **Esc** goes back or pauses.

Existing careers still load from the original folder. The Windows save is `%APPDATA%\Bellflower Nights\career.json`. The game keeps the previous save beside it and archives prior careers in `History`. The automated game checks use a separate preview save. Save format 2 upgrades installed F-100 chassis parts in older careers on load. Truck part identities, wear and paint carry over. Loose Ford compact parts keep their original fit.

## Replace sound effects

Close the game and replace a WAV in the `Sounds` folder beside the executable. Keep the filename and restart the game. Use 16-bit PCM at 44.1 or 48 kHz. The [sound list](Sounds/Read%20me.txt) describes when each effect plays and which sounds repeat.

The Godot editor reads the project’s [Sounds folder](https://github.com/dandrecodes/Thunder-Alley-69/tree/main/Sounds). A Windows build copies missing effects and keeps existing WAVs in the destination. To restore one effect, copy its original file from the project into the Windows folder.

## What’s in this build

- [Walk the wrecking yard](Documents/Driver%27s%20handbook.md#walk-the-wrecking-yard) is experimental. Press **M**, **Y**, then **W** from the garage. Follow the signs to six damaged cars, open a hood and unbolt parts. Check the price at Walt’s counter before you pay. The yard gets fresh cars when you sleep. [Download the parts run video (MP4)](https://github.com/dandrecodes/Thunder-Alley-69/releases/download/v0.1.0/Walk-the-yard.mp4) or [compare the two yard layouts](Documents/Screenshots.md#wrecking-yard).

- [Sixteen roadside shots](Documents/Travel.md) across six locations. Four cameras pan to follow your car as it approaches, races past and disappears over a crest. Listen in stereo, press Space to skip or turn off **Travel cinematics** in Settings.

- 52 American vehicles from 1929 through 1969. Browse project cars, two-door sedans, hardtops, sports cars, wagons, pickups and hot rods.
- 48 engine specifications and 22 serviceable assemblies per car. Each physical part has an identity, mileage, service history, wear and damage. Compatible parts can move between cars.
- Each career has its own two-page classifieds with 16 cars and 14 parts per edition. At least three opening cars fit the $725 budget. Inspect cars, negotiate prices and shop at the wrecking yard, weekend swap meets and speed shop. Other drivers also make private offers.
- Press G in the garage or Ledger to advertise a car or shelf part. Negotiate with callers, then meet the driver who bought your car at the Orbit and race against your old build.
- Guided wrenching with visible fasteners, component previews, paint and upholstery, a running tune-up screen and engine audio that responds to the build and microphone position.
- [Burnout drag](Documents/Driver%27s%20handbook.md#run-a-burnout-drag) at Harbor Dragway. Press **M**, **1**, then **B**. Hold **W** or **RT** to spin the tires, lift in the green band and get back on the throttle for the start.
- Heads-up and bracket drags, street sprints, solo time trials and free practice on five courses. Recorded runs default to night. Press L on the entry screen before dark for a sunset start.
- [Compare crash damage and repairs](Documents/Screenshots.md#crash-damage-and-repairs). Press **X** in the garage, select one of eight areas and press **Space** to preview the repair. Check damaged parts in **Tools**. Free practice clears new damage when you leave.
- The [garage clock](Documents/Screenshots.md#garage-clock), diner and courses share a saved time. Each recorded run takes 15 minutes. Press Y in the garage to skip ahead, let parts cool or sleep until the next paper and buyer calls arrive. [Compare morning and night](Documents/Screenshots.md#morning-and-night).
- At the Orbit, a rival pulls up beside your car. Press **I** to pop the hood, **W** to ask for a rev and **Esc** to return to your offer. Press **N** to pass. The driver says goodbye and pulls away before the next car arrives. [Download the drive-in clip (MP4)](https://github.com/dandrecodes/Thunder-Alley-69/releases/download/v0.1.0/Orbit-drive-in.mp4).
- Press **L** at the Orbit to choose a driver. Three of 39 visiting racers join the regulars on each visit. Guest races pay cash and leave your club standings alone.
- Race 12 club regulars, earn a shot at Vince in the Summer Invitational, and keep playing after the cup. Some regulars will race for pink slips.

This is a playable development build. Cars use original Blender geometry and shared mechanical assemblies. Several cars share panels, gauges and interior components. The game approximates tire grip, power, cooling and wear. Prices, service intervals, opponents, venues and courses serve the game. Treat the data as simulation inputs. [Research and design decisions](Documents/Research.md) explains the sources and compromises. [Verification notes](Documents/Verification.md) covers the checks and known limitations.

## Build on Windows

Use the .NET version of Godot 4.8 with its matching Windows export templates, the .NET 10 SDK and Visual Studio Build Tools with **Desktop development with C++**. Run these PowerShell commands from the project root. If you installed Godot elsewhere, pass `-Godot` and the full path to its console executable.

```powershell
.\Tools\BuildGame.ps1
.\Tools\TestGame.ps1 -Name WindowsTour -Resolution 1600x900
```

The build runs the simulation and audio tests, compiles the C# project and native library, imports the assets, exports the game and copies notices and the player guide. If the game is running from the destination folder, the build stops before replacing its files. Close that copy or use `-Destination 'Build\Preview'` to build in a separate folder.

Run `.\Tools\TestGame.ps1 -Name Phone -Checks '--phone' -FixedFps 60` to check the garage phone after a shift. The test uses a separate career and checks that the shift pay and intake purchase persist after reloading.

For editor work, import `Game\project.godot` in Godot .NET and run `Main.tscn`. The solution is `Game\BellflowerNights.sln`.

## Rendering

High and Ultra use Godot Forward+ with HDR panoramas, local reflection probes, screen-space reflections, ambient occlusion and temporal antialiasing. Ultra also uses screen-space indirect lighting, full-resolution ambient occlusion and more blur samples. Low keeps mapped materials, sky reflections, direct shadows, fog and ACES tone mapping with FXAA.

High and Ultra add volumetric fog, exhaust haze and tire effects. The camera applies motion blur, color grading, subtle grain and highlight glare to the HDR image before tone mapping and the HUD. The garage and parts views can soften the background. Ultra adds indirect lighting from the workshop walls. The rearview mirror uses a smaller viewport and targets 30 updates per second, rising to 60 when a rival is nearby. Two probes alternate along the road to capture scenery for both cars. Reflections of objects outside the camera view depend on these captures and the sky.

Adaptive resolution monitors rendering time and adjusts only the 3D view. Its minimum scale is 70% on Low, 75% on High and 80% on Ultra. Weather affects the rendering only. Auto selects showers on night runs at Bluff Run and in the Foundry District.

Run `python Tools/RoadWear.py` to regenerate the road damage and repair masks. Run `python Tools/SurfaceMaps.py` to regenerate the seamless surface textures. Red and green store the normal direction. Blue controls roughness. Keep the textures linear and preserve all three channels when importing them.

Run `.\Tools\TestGame.ps1 -Name RenderHigh -Resolution 1600x900 -Checks '--bench','--brief'` to check the camera settings and measure frame times. Add `'--ultra'` or `'--low'` to the checks for the other detail levels. Benchmarks use native resolution unless you add `'--adaptive'`. Add `'--rain'` for showers or run `'--bench','--scale-test'` to exercise downscaling and recovery.

## Work on the models

[Compare the driver's hands](Documents/Screenshots.md#hands-on-the-wheel) or [rebuild and test the MakeHuman figures](Documents/Drivers.md).

The game loads GLBs from `Game\Assets`. The editable Blender files live in `Art\Blender\Models`. The Blender scripts are the source of the generated meshes. Save a separate copy of any hand edits before running a generator. It writes over the corresponding Blender files and GLBs. A normal game build leaves them alone.

Use Blender 5.2 and Python 3 for the optional art tools. Install the Python dependencies with `python -m pip install numpy opencv-python`. Pass `-Blender` or `-Godot` to specify a different installation path. Close the Godot editor before rebuilding the imports.

```powershell
# Rebuild two car bodies, update parked models and inspect the results.
.\Tools\RebuildArt.ps1 -OnlyCars -Cars '210','falcon'

# Refresh model captures, panel and dashboard checks and newspaper portraits with existing meshes.
.\Tools\RebuildArt.ps1 -OnlyProofs

# Rebuild every generated asset and repeat the checks.
.\Tools\RebuildArt.ps1

# Regenerate the wear textures. RebuildArt already updates panel edges when it builds meshes.
python Tools/FinishMaps.py

# Compare four levels of wear on the Chevy, Charger and F-100 in the Windows build.
.\Tools\TestGame.ps1 -Name Finishes -Resolution 1600x900 -Checks '--wear','210','charger','f100'

# Check the body and engine of every car at the same level of wear.
.\Tools\TestGame.ps1 -Name FleetFinishes -Checks '--wear','--all'

# Capture the parts, garage and test drive for the screenshot gallery.
.\Tools\TestGame.ps1 -Name FinishParts -Resolution 1600x900 -Checks '--parts','--compare'
.\Tools\TestGame.ps1 -Name FinishRoom -Resolution 1600x900 -Checks '--room'
.\Tools\TestGame.ps1 -Name FinishesTour -Resolution 1600x900
python Tools/Showroom.py
```

The game compares the career year with the model year for bodywork and the build year for each part. Scuffs and dirt can appear at any age. Worn steel can start to rust after four years. Rust reaches its full effect at 13 years. Fiberglass panels and parts with an unknown build year stay rust-free. A replacement part keeps its own age when you move it to another car.

Open [Bodywork](Documents/Screenshots.md#bodywork), [Wear](Documents/Screenshots.md#paint-and-wear) or [On the bench](Documents/Screenshots.md#on-the-bench) to compare the same view at different stages. Select an image to see it at full size.

For a side-by-side view, see [the Chevy grille and Charger rear window](Art/Review/bodywork-comparison.png) or [paint and engine wear](Art/Review/condition-comparison.png).

For the interactive comparisons, open `Documents/Model review.html` or `Documents/Showroom.html` locally from a copy of the repository. The model comparison sheet links to local reference photos in `QA` and cites their source pages. Keep those reference photos private. The Windows export only includes the game assets. The source links are in `Art\References\Sources.txt`. `Art\References` also holds the early concept images. The [screenshot gallery](Documents/Screenshots.md) uses captures of the running game. The in-game showroom renders the cars in 3D. The [service wall comparison](Documents/Screenshots.md#service-wall) shows the same angle before and after the repair.

## Find the code

| Location | Responsibility |
| --- | --- |
| `Game/Core` | Parts and fit, markets, career state, save recovery, tuning, vehicle dynamics, race rules and engine profiles |
| `Game/Data` | Vehicle dimensions, engine parameters and starting combinations |
| `Game/Code/Main.cs` and `Game/Code/Interface` | Screen transitions, controls, classifieds, work orders, map, club challenges and results |
| `Game/Code/World` | 3D garage, fasteners, vehicle assembly, instruments, road scenery and camera views |
| `Game/Code/Audio` and `Native/FiringOrder` | Godot playback, engine synthesis and the optional [standalone preview](Documents/EngineAudio.md) |
| `Art/Blender` | Geometry generators, materials, movable panel pivots, driver, equipment and roadside models |
| `Tests` and `Tools` | Simulation tests, asset tools, Windows builds and game checks |

The physics step is 1/120 second. The C# simulation resolves longitudinal forces, steering, lateral grip, contact, heat and wear. A custom Godot rigid-body integrator places the car on the route. The game uses a destination map and individual 3D courses. It has no continuous open-world driving mode.

## Credits and local use

Thunder Alley ’69 uses [Firing Order](https://github.com/Meenic/firing-order) by **Meenic** to generate engine sounds in real time. The game adapts the simulator to reflect each car’s parts, tuning and engine wear. See the [engine audio notes](Documents/EngineAudio.md) and [MIT license](Documents/Licenses/firing-order.txt).

The project also uses Godot, .NET, Poly Haven materials and props, and fonts from Google Fonts. See [notices and source links](Documents/Licenses/Art.txt) and the files under `Documents/Licenses`. The game’s cars, workshop equipment and courses were built for this project. The illustrated paper, character and slip backgrounds use generated artwork.

This preview is for local evaluation. No brand license or rights clearance is implied.
