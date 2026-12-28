# Review travel scenes

Choose a destination on the map or start a race. The results screen opens immediately after a race. Choose Garage or Drive-in to watch the trip back.

The game rotates through 16 views across six settings. The fixed cameras show the car for 3.5 seconds. Four roadside cameras pan for 4 seconds, following the approach, the close pass and the retreat over a crest.

To see a pan on the first visit, drive to the Orbit or enter a race on Canyon Road. At the harbor and on the Pacific coast, the second trip uses the panning camera. The Orbit and Bellflower Boulevard share a sequence, as do Harbor Dragway and the Foundry District.

The radio stays on its current station. Its target volume drops by 12 dB during the shot. Effects volume controls the engine, tire noise and roadside ambience. If the car can't run, the screen fades briefly.

## Run the Windows checks

Run these commands in PowerShell from the project folder. They use a test career and save their results under QA.

```powershell
$game = (Resolve-Path 'Build/Thunder Alley 69/Thunder Alley 69.exe').Path
./Tools/TestGame.ps1 -Game $game -Name Travel -Checks @('--flyby','--trips') -Frames 45000
./Tools/TestGame.ps1 -Game $game -Name Flybys -Checks @('--flyby','--all','--ultra') -Frames 45000
```

The first check visits each type of destination, skips scenes, reruns a time trial and loses a pink-slip race. It also checks the fallback for a car that can't run. The second saves screenshots and a stereo WAV for each of the 48 combinations of location, angle and light. For each pan, it captures six moments from the approach to the empty road. Add `--pan` to the checks to review just the four panning cameras. The log shows preparation times, channel levels and peak sample values.

For a shorter review, replace the second command's checks with `@('--flyby','Neon','--rain')`. Choose Neon, Port, Pacific, Canyon, Service or Home. Night and High detail are the defaults. Use `--sunset` or `--day` to change the light, or `--low` to check the lowest detail setting.

To record a sequence, add `--frames` to the checks and pass `-FixedFps 60` to the script. Each fixed shot produces 210 numbered JPEG frames. Each pan produces 240. Both include a 48 kHz stereo WAV. Use a separate folder for each recording.
