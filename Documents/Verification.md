# Windows preview checks

## Walkable wrecking yard

[Compare the layouts at sunset](Showroom.html#yard) or [watch a parts run](../Build/Walk%20the%20yard.mp4). The six signs mark cars you can take parts from. The crew has stripped the four stacks by the fences. Low graphics settings limit the stacks to two cars each.

- The [Windows test](../QA/YardWindows/run.log) opened the hood of a 1967 Cougar. The $11 purchase moved the carburetor and air cleaner to the shelf and took 15 minutes. A reload kept the same parts and wear. Canceling another job left the shelf, cash and clock unchanged.
- The [walk around the yard](../QA/YardStacks/run.log) followed the back of each row past both stacks. The [fleet test](../QA/YardModels/run.log) reached all 52 models and checked that 2,226 tool positions stayed on screen. The [parts test](../QA/YardHardware/run.log) took all six types of parts to the counter and canceled each purchase.
- The [rain test](../QA/YardWet/run.log) crossed from sunset to night during a purchase at 960 × 540. The [first visit](../QA/YardEarly/run.log) started at the Ledger before the driver owned a car. The [sound check](../QA/YardFX/run.log) covered both footsteps and the neon buzz. The sign was silent at the gate. The buzz grew louder near the counter and stopped when the player muted effects, opened the radio or left the yard.
- A practice race closed unexpectedly while loading road scenery during the first repair test. After a change to how the game holds and releases temporary mesh data, five repeat runs passed at [1280 × 720](../QA/YardImpactA/run.log), [1600 × 900](../QA/YardImpactB/run.log), [low](../QA/YardImpactC/run.log), [ultra](../QA/YardImpactD/run.log) and [default settings](../QA/YardImpactE/run.log). The original cause remains unconfirmed.

[Listen as you approach the sign](../Build/Alameda%20buzz.mp4) or [watch the same walk in the rain](../Build/Alameda%20neon.mp4). [Compare the E and its reflection](Showroom.html#yard-flicker). Press **B** to switch views. The [timing check](../QA/BuzzRain/run.log) simulated three minutes at 30 frames per second and another three at 120. Each flicker lasted less than half a second.

[Compare the painted and neon signs](Showroom.html#yard-neon). Look for [the bends in the glass](Showroom.html#yard-lamps) at sunset and after dark. [Compare the dry and wet aisle](Showroom.html#yard-reflection) to see the light reflected in the ruts. The [low graphics check](../QA/BuzzLow/run.log) tested the flicker at 960 × 540.

[Compare the office](Showroom.html#yard-office) and [the ground](Showroom.html#yard-ground) from the same positions at 8 a.m. You can also compare [the gravel in wet and dry weather](Showroom.html#yard-puddles).

Run the Windows check from the project folder with `./Tools/TestGame.ps1 -Name YardCheck -Checks '--yard','--ultra' -Resolution 1600x900`. Add `'--gallery'` to the checks for the perimeter walk, `'--office'` for the building and ground, `'--flicker'` for the sign, or `'--all'` for the fleet test. The tests use a separate career.

## Crash damage and body repairs

[Compare the damaged cars with their repair previews](Showroom.html#impact). Press **B** to switch views. The Mustang hit a rail during a scripted time trial. The other gallery views use preset impacts to check the same bodywork on different cars.

- The [Windows test](../QA/CrashWindows/run.log) checked a right front impact, a saved result, repair previews, a limited budget and the return from free practice. The right headlight dropped to 20% of its original output. The left stayed at full output. Both were back at full output after repair.
- The test also put two Mustangs in contact. A front hit on one damaged the rear of the other. A second impact reached the first car while the game was still drawing the first dent. Their shapes stayed independent.
- The [fleet check](../QA/CrashFleetWindows/run.log) tested all eight zones on 52 models. All 416 checks found changed surfaces with finite bounds. Opening panels kept their positions. Clearing damage restored the original meshes. On this machine, the game thread spent an average of 2.37 ms per change, excluding background work. Loading the geometry took 62 ms per car on average.
- The [driving tests](../Tests/CrashChecks.cs) held a Mustang at 22 m/s with 87% steering for one second. It turned 18.29° with intact panels, 15.42° with a crushed front fender and 20.01° with a crushed rear quarter. These figures describe this game build. The deformation and mechanical penalties are gameplay estimates.

### Repeat the checks

Run these commands after exporting the Windows build. The game uses a separate test career.

```powershell
dotnet run --project Tests -c Release
.\Tools\TestGame.ps1 -Name CrashWindows -Resolution 1600x900 -Checks '--crash','--ultra'
.\Tools\TestGame.ps1 -Name CrashModels -Resolution 1600x900 -Checks '--crash','--gallery','--ultra'
.\Tools\TestGame.ps1 -Name CrashFleetWindows -Checks '--crash','--all'
```

## Steering and cornering

[Play the cornering replay](../QA/Handling/Replay.html) or [watch the video](../QA/Handling/Cornering.mp4). Choose a run and slow it to half or quarter speed. Use the arrow keys to step through the video. The replay shows the same steering, throttle and brake inputs the simulation used, along with the slip angle at each axle.

- The [Mustang](../QA/Handling/Understeer.png) runs wide on Canyon Road. Backing off the gas and steering a little less lets the front tires grip again.
- The [Nova](../QA/Handling/Oversteer.png) breaks rear traction under power in the Foundry District. Its tail swings left, so the driver steers left to catch it. The cockpit run on Bellflower Boulevard shows the opposite correction.
- In the [Windows input check](../QA/Handling/run.log), simulated keys caught a slide without touching a barrier. A 63% right stick input gave 0.41 g of lateral acceleration. The [live race check](../QA/HandlingLive/run.log) covered braking, shifting and practice wear. Both used test careers.

### Repeatable measurements

| Test | Result |
| --- | --- |
| Stock Mustang at 55 mph, third gear, 16% throttle, full steering for 0.5 seconds | The car moved 0.455 m sideways, up from 0.171 m in the earlier build. |
| Stock Mustang at 45 mph, 0.1-second steering tap | The car settled 0.377 m to the side after 3 seconds. |
| Nova at 35 mph in second, 72% right steering and full throttle | Easing off and steering left limited sideways travel to 3.22 m after 2 seconds. Coasting took 4.02 m. Holding power led to a barrier hit. |
| 52 factory cars at three skill levels on the drag strip | All 156 straight runs matched the previous elapsed times to 0.001 seconds and trap speeds to 0.01 mph. |

Run `dotnet run --project Tests -c Release -- --handling` for the [handling checks](../Tests/HandlingChecks.cs). All 2,080 solo road runs finished without barrier contact across four courses. The suite covers 624 factory runs, 416 each with street, drag and worn parts, and 208 with simulated key inputs held for 0.3 seconds. Timing still matters. A separate stress test with 0.4-second holds clipped the rail in three Canyon Road runs.

Run `./Tools/TestGame.ps1 -Name Handling -Checks @('--handling','--ultra')` to check the cameras, controls, tire squeal, hints and [handbook](../QA/Handling/Cornering-Guide.png) in the Windows build. For the three filmed runs, add `'--film'` to the checks and set `-FixedFps 60`. The capture uses two physics steps per frame. The engine sound follows the same frames, with the game's tire squeal and road noise mixed in.

### Model limits

The [handling model](../Game/Core/Handling.cs) calculates front and rear tire forces separately. For background, see the [single-track vehicle equations](https://www.mathworks.com/help/vdynblks/ref/vehiclebody3dof.html). Weight distribution, center of gravity, tire curves and damping are gameplay estimates. Releasing the steering briefly helps the car settle. Wet weather affects visibility and spray while grip stays the same.

## At the Orbit window

[Watch the encounter](../QA/OrbitWindow/Drive-in.mp4) or compare [Frank’s offer](../QA/OrbitWindow/Offer.png), [his engine](../QA/OrbitWindow/Left.png), [the goodbye](../QA/OrbitWindow/Goodbye.png), [the departure](../QA/OrbitWindow/Leaving.png), [the open lane](../QA/OrbitWindow/Lane.png) and [Denny’s pickup](../QA/OrbitWindow/Next.png). The clip uses 30 game frames per second, engine audio rendered from the same frames and the game’s hood sounds.

- The [Windows encounter check](../QA/OrbitWindow/) inspected the car from the offer and race entry screens, changed angles, revved the engine, checked the return to idle and passed to the next driver. Cash, time, visits and wear stayed the same.
- The [fleet check](../QA/OrbitFleet/) used every model once as the player’s car and once as the rival’s car. The [first 28 cabins](../QA/OrbitFleet/WindowSheet0.jpg) and [remaining 24 cabins](../QA/OrbitFleet/WindowSheet28.jpg) show the view from the left window.
- The [ZIP check](../QA/OrbitWindow/BuildZip.txt) compared all 249 packaged files with the [tested Windows files](../QA/OrbitWindow/Manifest.csv) by SHA-256.

## Front and rear details

The [gallery](Model%20review.html#d330-front) compares 52 cars with photographs. Choose **Before this update** on a front or rear view to compare the models from the same camera position. Select **Slide to compare** to move the divider. See the [Dodge 330 grille](Model%20review.html#d330-front-prior-slide) and [Charger taillights](Model%20review.html#charger-rear-prior-slide).

The [front](../QA/Ends/FrontExamples-0.jpg) and [rear](../QA/Ends/RearExamples-0.jpg) examples show the photo first, then the previous and current models. The cameras and trim levels vary across photographs. The Willys retains the [1941 vertical grille bars](https://macsmotorcitygarage.com/mcg-car-spotters-guide-to-the-1937-to-1942-willys/) even though the reference car has a mesh insert. The GTO has [painted louvers over the rear lamps](https://www.motorcities.org/story-of-the-week/2015/remembering-the-1966-pontiac-gto).

- [All 104 comparisons](../QA/Ends/Gallery.log) cover 45 revised cars and seven unchanged cars. The Chevrolet 210, Mustang, Ford Roadster, Model A pickup, F-100, Avanti and Corvette kept their original ends.
- The revised cars passed [moving panel](../QA/Ends/Final/panels.log), [cockpit](../QA/Ends/Final/dash.log) and engine checks for 283 [stock](../QA/Ends/Final/fit.log), 283 [tuned](../QA/Ends/Final/tuned.log) and 271 [supercharged](../QA/Ends/Final/boost.log) assemblies. The [lighting captures](../QA/Ends/Views/lamps.log) show the headlights, running lights and brake lights.
- The [Windows export](../QA/Ends/Export.log) passed 6,966 simulation checks and 8,874 audio checks. The [Drive-in Fix pack](../QA/Ends/DriveInPack.log) contains the current 52 cars, 52 classifieds illustrations, parked vehicles and panel texture. [All 249 files](../QA/Ends/Release/BuildZip.txt) matched the extracted Windows ZIP.
- Tests from the extracted ZIP covered the [Dodge 330 by day](../QA/Ends/Dodge.log), [Charger at night](../QA/Ends/ChargerNight.log) and [Road Runner at Harbor Dragway and on Bellflower Boulevard](../QA/Ends/Drive.log).

## Fleet rooflines

The [photo comparison](../QA/Rooflines/Highlights.jpg) shows the Mercury Eight, Dodge 330, Buick Riviera and AMC Javelin alongside the previous and current models. The [model gallery](Model%20review.html#merc-profile) links to the source photos, including the [two-door Mercury coupe](https://rmsothebys.com/auctions/af18/lots/r0439-1949-mercury-coupe/). The side views use wheel centers to set scale and level the cars. Perspective, tire size and suspension changes can affect the comparison.

The review covered 52 vehicles. The revisions affected 47 roofs. The Mustang, F-100 and previously corrected Oldsmobile 88 retained their profiles. The two open Fords have no fixed roof.

- Run `python Tools/CheckRooflines.py` to check for a second rise or a dip along the top of each exported roof. [All 50 fixed roofs passed](../QA/Rooflines/Profile.log). This check covers the crown. The photos show the shape of the pillars, glass and drip rails.
- Run `./Tools/RoofProfiles.ps1 -Triptych` to compare a photograph, the saved model and its replacement. The sheets cover [210 through Chevelle](../QA/Rooflines/Profiles-0.jpg), [GTO through Mercury](../QA/Rooflines/Profiles-1.jpg), [88 through El Camino](../QA/Rooflines/Profiles-2.jpg), [F-85 through Catalina](../QA/Rooflines/Profiles-3.jpg), [Galaxie through Cougar](../QA/Rooflines/Profiles-4.jpg), [Barracuda through Coronet](../QA/Rooflines/Profiles-5.jpg) and [Torino through Cyclone](../QA/Rooflines/Profiles-6.jpg).
- The revised cars passed the [moving panel](../QA/Rooflines/Final/panels.log) and [cockpit](../QA/Rooflines/Final/dash.log) checks. Engine checks covered 294 [stock](../QA/Rooflines/Final/fit.log), 294 [tuned](../QA/Rooflines/Final/tuned.log) and 284 [supercharged](../QA/Rooflines/Final/boost.log) assemblies.
- The [Windows build](../QA/Rooflines/Export.log) includes [52 cars and their classified illustrations](../QA/Rooflines/Pack.log), the parked vehicles and the updated panel texture. [All 249 extracted files matched](../QA/Rooflines/Release/verification.txt). Garage checks covered the [Mercury](../QA/Rooflines/Mercury.log), [Dodge 330](../QA/Rooflines/Dodge.log) and [Riviera at night](../QA/Rooflines/Riviera.log). The [Charger driving check](../QA/Rooflines/Drive.log) covered Harbor Dragway and Bellflower Boulevard.

## 1950 Oldsmobile 88 Club Coupe

The [profile comparison](Model%20review.html#old88-profile) aligns the wheels in the game with a [photograph of a 1950 Club Coupe](https://topclassiccarsforsale.com/oldsmobile/755421-1950-oldsmobile-88-coupe-blue-rocket-88.html). The older comparison showed a fastback sedan. Camera perspective and suspension height can still affect the match.

- The [original and revised views](../QA/OldRoof/Comparison.jpg) show the new window openings and rear pillars. The [roof measurements](../QA/OldRoof/Profile.log) show that the centerline stays within 20 mm of the peak for about 1.06 m, up from 0.67 m. The model retains its 63.5-inch overall height.
- Blender checks the roof at the center, halfway to the edge, near the edge and at the rain gutter. Each curve must rise to a single peak and descend toward the rear window.
- The [panel check](../QA/OldRoof/panels.log) and [cockpit check](../QA/OldRoof/dash.log) cover the revised body. Engine checks cover nine [stock](../QA/OldRoof/fit.log), nine [tuned](../QA/OldRoof/tuned.log) and seven [supercharged](../QA/OldRoof/boost.log) assemblies.
- Garage checks covered 360 degrees at three camera heights in [daylight](../QA/OldRoof/Day.log) and [at night](../QA/OldRoof/Night.log). The [driving check](../QA/OldRoof/Drive.log) covered Harbor Dragway and Bellflower Boulevard. All 249 files in the [extracted ZIP](../QA/OldRoof/Release/verification.txt) matched the [Windows export](../QA/OldRoof/Release/manifest.csv).

## Garage clock and night racing

The [Windows build](../Build/Thunder%20Alley%2069/Thunder%20Alley%2069.exe) and [Windows ZIP](../Build/Thunder%20Alley%2069%20-%20Windows%20x64.zip) use the same saved clock in the garage, at the Orbit and on the road. The checks used separate test careers.

- The [garage test](../QA/ClockWindows.log) checked all three hands against the saved time in morning, afternoon, sunset and night lighting. A 10:30 PM drag ended with the car [back in the garage](Showroom.html#after-dark) at [10:45 PM](Showroom.html#clock). The test also checked the second hand while the player looked at the dial.
- At 12:15 AM, the calendar showed Sunday and the player still had Saturday’s paper. Canceling sleep kept the same issue. Sleeping until 8 AM brought a new paper and one buyer call.
- The [direct race test](../QA/ClockZipDirect.log) covered morning practice, canceling an entry, jumping straight to an 8:30 PM trial, returning at 8:45 PM and choosing a sunset start. [Driving checks](../QA/ClockZipLive.log) covered a false start, a withdrawal and reloading the career.
- [Tutorials](../QA/ClockTutorials.log), [selling a car and racing its new owner](../QA/ClockResale.log) and [garage framing checks](../QA/ClockNewWalls.log) passed. The framing check found no potential intersections between the roof structure and the high fixtures.
- The [build log](../QA/ClockExport.log) records 6,966 standard checks and 8,874 checks with engine audio enabled. The [archive check](../QA/ClockRelease/verification.txt) and [file hashes](../QA/ClockRelease/manifest.csv) cover the extracted Windows package.

## Character textures and models

The [Windows build](../Build/Thunder%20Alley%2069/Thunder%20Alley%2069.exe) and [Windows ZIP](../Build/Thunder%20Alley%2069%20-%20Windows%20x64.zip) include the updated [drivers and spectators](Drivers.md). All 249 files matched the export after extraction. The [archive check](../QA/CastZip/verification.txt) records the file size and SHA-256 digest.

- [Steering checks](../QA/PeopleFinal/sweep.log) passed all 4,316 poses across 52 vehicles. [Inspection views](../QA/PeopleFinal/) include the driver, crowd and visitors. The steering check measures joint positions. It cannot detect every skin or clothing intersection.
- The [short High benchmark](../QA/PeopleFrames/) measured 115 frames per view at 2560 × 1440 on a Radeon RX 7900 XTX with VSync and adaptive resolution off. All 1,035 measured frames stayed under 16.67 ms. The Harbor cockpit averaged 156.5 fps. These results exclude loading and shader warm-up.
- [Drive-in checks](../QA/PeopleMeet/), [daytime route checks](../QA/PeopleTrack/) and [live driving in rain](../QA/PeopleLive/) passed. The checks used the preview save.

## Earlier graphics and performance checks

The [Windows build](../Build/Thunder%20Alley%2069/Thunder%20Alley%2069.exe) uses the same renderer in the garage, showroom, parts views, drive-in and all five courses. The earlier graphics archive contained 211 files. Each file matched the copy used in the [gameplay tour](../QA/PhasesFinalTour/) by SHA-256. The ZIP contains 820,957,682 bytes. Its SHA-256 digest is `7b500658a98529bd56611308fdd5fcd03d11c4e4f71d294c342b33f8168bcf6a`.

[Garage](../QA/PhasesFinalTour/08-Garage.png) · [Engine inspection](../QA/PhasesParts/Parts-Block.png) · [Bluff Run at sunset](../QA/PhasesRoads/Bluff-Sunset-210-6.png) · [Boulevard cockpit](../QA/PhasesRoads/Boulevard-Sunset-210-7.png) · [Foundry in rain](../QA/PhasesAuto/Foundry-Night-210-6.png)

### Frame times on High

The [final run](../QA/PhasesSoloHigh/) sampled 4,693 frames at 2560 × 1440 in Godot 4.8 Forward+ on a Radeon RX 7900 XTX with Vulkan. Each view had at least 51 warm-up frames and 361 measured frames. VSync and adaptive resolution were off. The sample excludes loading, shader warm-up and screenshots. All 4,693 samples stayed within 16.67 ms. These results describe one system. An [earlier run](../QA/PhasesFinalHigh/) overlapped another game session and recorded 25 slow frames. GPU load and the mirror update cadence can vary between runs.

The [earlier build](../QA/PhasesBefore/) used the same route sequence. The new build includes showers at night on Bluff Run and in the Foundry District. Draw counts come from the last frame in each sample.

| View | Earlier fps | Current fps | 95th percentile (ms) | 99th percentile (ms) | Over 16.67 ms | Draw calls |
|---|---:|---:|---:|---:|---:|---:|
| Garage | 147.1 | 136.3 | 10.44 | 12.10 | 0 | 4,660 |
| Orbit | 153.3 | 142.6 | 10.09 | 11.79 | 0 | 6,149 |
| Under hood | 136.2 | 130.3 | 10.38 | 14.06 | 0 | 2,982 |
| Harbor chase | 152.4 | 141.9 | 10.49 | 12.80 | 0 | 2,190 |
| Harbor cabin | 158.2 | 190.8 | 8.00 | 10.74 | 0 | 1,965 |
| Boulevard chase | 203.8 | 196.8 | 8.22 | 10.87 | 0 | 2,543 |
| Boulevard cabin | 145.3 | 160.0 | 9.52 | 11.77 | 0 | 2,456 |
| Bluff chase | 204.7 | 204.1 | 8.12 | 10.20 | 0 | 2,229 |
| Bluff cabin | 145.5 | 167.8 | 8.91 | 12.41 | 0 | 1,836 |
| Canyon chase | 176.8 | 182.4 | 8.29 | 9.92 | 0 | 2,283 |
| Canyon cabin | 131.3 | 148.2 | 9.61 | 11.32 | 0 | 1,866 |
| Foundry chase | 197.3 | 189.4 | 8.24 | 9.86 | 0 | 2,430 |
| Foundry cabin | 146.6 | 163.0 | 9.11 | 12.51 | 0 | 2,187 |

### Quality settings and gameplay

- The [short Ultra test in rain](../QA/PhasesSoloUltra/) ran at 1600 × 900 with 115 frames per view. The Harbor cockpit averaged 71.8 fps after reducing duplicate floodlight and rearview shadow work, compared with [56.1 fps before tuning](../QA/PhasesUltra/). [Another run](../QA/PhasesFinalUltra/) reached 81.4 fps in that view. 21 of 1,035 frames exceeded 16.67 ms. [Low](../QA/PhasesLow/) keeps the wet road and rain while omitting the mirror, volumetric fog, temporal effects and tire spray.
- The [adaptive resolution test](../QA/PhasesScale/) supplied synthetic GPU times. A single slow frame left the image at native resolution. Sustained load reduced the 3D scale to 75% on High. The 3D image returned to full size when load eased.
- [Simulation and audio](../QA/PhasesBuild.log) passed 6,640 checks including 4,732 simulation checks. [Live inputs](../QA/PhasesFinalLive/) covered assisted and manual driving, camera switches, pause, braking, race results and save reload. [Mirror checks](../QA/PhasesFinalMirror/) verified lane orientation and shutdown in chase view.
- Before the final shadow adjustments, [vehicle checks](../QA/PhasesFleet/) covered paint, wear and engine views for 52 cars. [Parts checks](../QA/PhasesParts/) covered 22 categories and 23 variants. [Sunset runs](../QA/PhasesRoads/) covered all five courses. [Night runs](../QA/PhasesAuto/) checked the automatic weather choices.
- Screen-space reflections depend on what the camera can see. Probes and the HDR sky provide the fallback. Surface wear, wind, exhaust and water effects are visual approximations. Exposure responds to the camera direction and cabin view. Weather does not change the driving model.

## Earlier Thunder Alley ’69 rendering update

The [Windows archive](../Build/Thunder%20Alley%2069%20-%20Windows%20x64.zip) passed the purchase, repair, reload, tuning and race tour after extraction. All 211 files matched the local export. The archive contains 702,979,892 bytes. Its SHA-256 digest is `82A8360E1A2E1D6E164EB91BD17C1D3A5D3E2517A0C2967D10F0F4DB8163DC60`.

The build passed 5,904 checks, including 3,996 simulation checks. Windows checks covered all 52 cars, all 22 parts categories and 23 variants, all five routes at sunset, the rearview mirror, live driving inputs and save reload after a race. Run game tests one at a time. Overlapping runs share the preview save and can invalidate each other’s reload checks.

### Frame times

The Windows export ran on a Radeon RX 7900 XTX with Vulkan, Forward+ and VSync off. The [full benchmark](../QA/Render1440/) sampled 361 frames per view after warm-up at 2560 × 1440 on High. All 4,693 samples stayed under 16.67 ms. These results exclude loading, initial shader compilation and screenshots.

| View | Average fps | 95th percentile frame time |
| --- | ---: | ---: |
| Garage | 214 | 4.85 ms |
| Orbit | 225 | 4.85 ms |
| Under the hood | 201 | 5.21 ms |
| Harbor chase | 229 | 5.21 ms |
| Harbor cockpit | 233 | 4.73 ms |
| Boulevard chase | 318 | 3.50 ms |
| Boulevard cockpit | 220 | 4.96 ms |
| Bluff chase | 325 | 3.37 ms |
| Bluff cockpit | 219 | 4.94 ms |
| Canyon chase | 271 | 4.04 ms |
| Canyon cockpit | 202 | 5.32 ms |
| Foundry chase | 308 | 3.64 ms |
| Foundry cockpit | 218 | 5.19 ms |

The shorter 1600 × 900 checks used 115 frames per view on [Low](../QA/RenderLow/), [High](../QA/RenderHigh/) and [Ultra](../QA/RenderUltra/). One High garage frame exceeded 16.67 ms. Compare the [previous build](../QA/RenderBefore/) at the same resolution. The scene and car position vary with the sample length.

### Captures from the Windows build

[Garage](../QA/RenderPackageTour/08-Garage.png) · [Drive-in](../QA/RenderPackageTour/27-Orbit.png) · [Night race](../QA/RenderControls/Input-Win.png) · [Bluff Run](../QA/RenderRoads/Bluff-Sunset-210-6.png) · [Canyon cockpit](../QA/RenderRoads/Canyon-Sunset-210-7.png) · [Parts inspection](../QA/RenderParts/Parts-Block.png)

## Earlier Thunder Alley ’69 preview

The earlier Windows build passed 5,904 checks including 3,996 simulation checks. The build reported no warnings or errors. The Windows tests covered all 52 showroom entries, the garage framing, title controls, purchase, reload, parts installation, tuning and the opening race. The 40-image [gallery](Showroom.html) includes the [new title screen](Showroom.html#title). Run the showroom capture with `-Name ThunderShow` to refresh the title and car index.

All 210 files matched the original export after extraction. The extracted game passed the wall and first-night tests. The [new manifest](../QA/ThunderPackageManifest.csv) records the individual hashes. The SHA-256 digest of the 504,876,621-byte archive is `5A58901DB602F960B6313E4552037249F518202C7A4FDE68CC762A95493EBA6D`.

## Earlier Bellflower Nights preview

The [Windows archive](../Build/Bellflower%20Nights%20-%20Windows%20x64.zip) contains the build tested on December 25, 2026, in Colorado. The shared source tree can keep changing after the archive is made. Extract the whole folder and run `Bellflower Nights.exe`. This preview includes the local .NET runtime and the native engine sound library.

The build passed **5,901 checks** with audio enabled. That total includes the 3,993 simulation checks. The C# build reported no warnings or errors. The export contains 52 cars, 48 engine specifications and 1,493 catalog entries, including fit-specific versions of the same parts. The Windows test runs used an isolated preview career.

## Garage and Ford F-100

- [Service wall](../Art/Screens/service.png) and [ceiling](../Art/Screens/rafters.png). The earlier layout flagged 25 possible intersections. Eleven trusses now sit on the wall plate. The diagonals stay inside each frame. The test found **zero** possible intersections between 179 roof and framing elements and 210 high fixtures. The top chords meet the underside of the roof. The desk clears the studs by 106.4 mm and the footing by 30.4 mm. The check compares bounding boxes and allows 1 mm at contact points. Eight views also show the shelf, signs, lights, clock and desk. Open the [shelf comparison](Showroom.html#shelf) and select **Show earlier framing** or press **B**. This also works in the wall and ceiling views. The three earlier captures are 1280 × 720.
- [Garage orientation](../Art/Screens/garage.png). The car points inward, with its rear facing the opening. The widest catalog body has about 2.20 m of clearance on the tighter side of the door. This is an alignment check. The player travels using the map.
- [F-100 comparison](Model%20review.html#f100-profile). Drag the divider to compare the restored truck with the current model. Select **Show earlier model** to compare revisions. The page aligns the two wheel centers using translation, uniform scale and rotation. Camera perspective and trim vary. The highest roof vertex measures 75.29 inches, against a 75.3-inch input. The modeled wheelbase is 110 inches.
- [Cabin](../Art/Screens/cab.png), [glovebox](../Art/Screens/glovebox.png) and [road view](../Art/Screens/truck-run.png). Three glovebox markers stayed inside the frame in 104 views across the 52 stock cars. The engine-side wiring ends 12.3 mm ahead of the F-100 firewall. The smallest gap across the fleet was 11.6 mm.
- Hood and trunk review. A 6 mm grid compared the imported top panels with the visible parts beneath them. All 52 stock configurations passed. The trunk check excludes open beds, wagons and panels with a vertical rear door. This does not cover every combination of swapped parts or every seam.
- Showroom. Each of the 52 index entries loaded its own vehicle. Exiting preserved the current car, date, cash and career state. The truck has its own axle, front leaves and attachment points. An older test save kept its truck part IDs and wear. The loose compact parts retained their existing fit.

## Career and driving

| Check | Result |
| --- | --- |
| First night | Tested the $325 Chevy for $5 and bought it for $285. The save reloaded with $435. The intake and carburetor left $306. |
| Tune and race | The worn stock car made 132 hp. The intake and carburetor raised that to 149 hp. The tune brought it to 154 hp. The Chevy ran 18.775 seconds at 71.2 mph against Frank’s 20.763 seconds. |
| Repair controls | All 21,260 projected work steps stayed in the action area. No tested sight line exceeded the 29 mm obstruction threshold. A separate 410-step run installed and reloaded replacement parts across all 22 Chevy assemblies. |
| Parts and aging | The bench loaded all 22 slots and 23 representative variants. The simulation covered mileage, wear warnings, failure, repair, part transfers and recovery from a damaged save. The [wear gallery](Showroom.html#fresh) uses controlled comparisons at 0%, 35%, 68% and 90%. |
| Competition | Simulation checks covered the three ladders and winning the Summer Invitational. The earlier preview started every fourth event in a five-event cycle at sunset. The current game defaults to night and lets the player choose sunset before dark. Free practice leaves cash, wear and the calendar unchanged. |
| Real-time controls | Godot received scripted keyboard and controller input at 60 frames per second. The checks covered the cameras, pause, assisted shifts, manual clutch, missed shift, braking, practice, bracket start, foul, withdrawal and reload. A physical controller and wheel were not tested. |
| Course and sound | The Chevy and Charger ran all five night courses. Extra checks covered the pickup on the strip and boulevard, a daylight Mustang run, sunset at Bluff Run and low detail in the canyon. Both engine players responded. The mirror test checked both sides of the car. |

## Frame times

The release ran in a 2560 × 1440 window on a Ryzen 7 9800X3D and Radeon RX 7900 XTX with Godot 4.8 .NET, Forward+, Vulkan, High detail and VSync off. The benchmark took 361 samples after a warm-up for each view. All 4,693 measured frames stayed below 16.67 ms. These timings exclude loading, shader warm-up and screenshots. Results depend on the machine and driver.

| Scene | Median frame time | 95th percentile |
| --- | ---: | ---: |
| Garage | 3.81 ms | 4.02 ms |
| Orbit | 3.49 ms | 3.85 ms |
| Under the hood | 3.48 ms | 3.70 ms |
| Harbor, chase / cabin | 2.62 / 3.72 ms | 2.89 / 4.07 ms |
| Boulevard, chase / cabin | 2.78 / 4.00 ms | 3.07 / 4.34 ms |
| Bluff, chase / cabin | 3.98 / 4.42 ms | 4.35 / 4.77 ms |
| Canyon, chase / cabin | 4.03 / 4.77 ms | 4.44 / 5.15 ms |
| Foundry, chase / cabin | 2.98 / 4.09 ms | 3.35 / 4.53 ms |

## Repeat the checks

Run the following commands in PowerShell from the project root. The Windows checks write screenshots and logs under `QA`. A game export uses the existing meshes. See the [build notes](../README.md) before regenerating Blender models. Use `-Game` on `TestGame.ps1` to test an extracted executable.

```powershell
.\Tools\BuildGame.ps1
.\Tools\TestGame.ps1 -Name OldsGarage -Resolution 1600x900 -Checks '--garage-orbit','--ride','old88'
.\Tools\TestGame.ps1 -Name OldsNight -Resolution 1600x900 -Checks '--garage-orbit','--ride','old88','--night'
.\Tools\TestGame.ps1 -Name ClockWindows -Resolution 1600x900 -Checks '--clock'
.\Tools\TestGame.ps1 -Name ClockDirect -Resolution 1600x900 -Checks '--clock','--direct'
.\Tools\TestGame.ps1 -Name WinTour -Resolution 1600x900
.\Tools\TestGame.ps1 -Name WinWalls -Resolution 1600x900 -Checks '--walls'
.\Tools\TestGame.ps1 -Name WinRoom -Resolution 1600x900 -Checks '--room'
.\Tools\TestGame.ps1 -Name ThunderShow -Resolution 1600x900 -Checks '--exhibit','--all'
.\Tools\TestGame.ps1 -Name WinTruck -Resolution 1600x900 -Checks '--routes','harbor','boulevard','--ride','f100'
.\Tools\TestGame.ps1 -Name WinRoutes -Resolution 1600x900 -Checks '--routes'
.\Tools\TestGame.ps1 -Name WinCoast -Resolution 1600x900 -Checks '--routes','bluff','--gold'
.\Tools\TestGame.ps1 -Name WinWear -Resolution 1600x900 -Checks '--wear'
python Tools/Showroom.py

.\Tools\TestGame.ps1 -Name WinParts -Resolution 1600x900 -Checks '--parts'
.\Tools\TestGame.ps1 -Name WinFleet -Resolution 1152x648 -Checks '--wrench','--fleet','--rays'
.\Tools\TestGame.ps1 -Name WinWrench -Resolution 1600x900 -Checks '--wrench'
.\Tools\TestGame.ps1 -Name WinLive -Resolution 1600x900 -Checks '--live' -FixedFps 60 -Frames 20000
.\Tools\TestGame.ps1 -Name WinMirror -Resolution 1600x900 -Checks '--mirror'
.\Tools\TestGame.ps1 -Name WinBench -Resolution 2560x1440 -Checks '--bench' -Frames 15000
.\Tools\RebuildArt.ps1 -OnlyProofs
```

The first gallery contained 39 full-size captures of the exported game. The [model review](Model%20review.html) uses studio captures rendered in Godot. Offline Chromium checks covered all 39 screenshots, all 52 vehicle selections, zoom, earlier models, slider and keyboard controls. Layouts were tested from 320 to 1500 pixels wide.

## Earlier archive integrity

All 210 files matched the original build after extraction. The extracted game passed the wall and first-night tests. The per-file checksums are in `QA/PackageManifest.csv`. The SHA-256 digest for the 504,869,907-byte ZIP is `2B76F2EFB924A88FDA3F17AEBB8EAE4B83E897607CA57C777AA5830B12C66754`.

The project uses original meshes and photographic references. Several vehicles still share panels, trim, gauges and interior parts. Vehicle performance, wear and prices are simulation estimates. See [research and design choices](Research.md) for the reference material and the limits of the comparisons.
