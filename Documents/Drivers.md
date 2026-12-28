# Drivers and spectators

[Compare the steering grip](Showroom.html#grip) · [See the driver in profile](Showroom.html#driver) · [Inspect the fingers](Showroom.html#fingers) · [Visit Harbor Dragway](Showroom.html#stands)

Press **C** during a race to switch to the cockpit. In the showroom gallery, choose **Show earlier gloves** to compare the hands from the same camera position. The side view hides the door so you can see the shoulder, elbow and wrist.

[Driver’s face](../QA/PeopleFinal/210-face.png) · [Hands and sleeves](../QA/PeopleFinal/210-fingers.png) · [Drive-in encounter](../QA/OrbitWindow/Drive-in.mp4) · [Spectators](../QA/VisitorCast/210-spectators.png)

## At the Orbit Drive-In

Stay in your car. Each rival pulls up in the opposite direction, turns toward your open window and makes an offer. Counter the offer to see the driver nod or shake their head. Press **N** to pass. The driver replies and pulls away. Another car drives up after a short pause. Press **Space** to skip the goodbye.

Press **I** to pop the hood. Use **1**, **2** and **3** to see the engine from three angles. Press **W** to ask the driver to rev it. Press **Esc** to return to the same terms. You can also inspect a car on the race entry screen.

## Models

The driver and spectators use stock [MakeHuman system assets](https://static.makehumancommunity.org/assets/assetpacks/makehuman_system_assets.html). The project includes the selected CC0 meshes, textures, clothing, rig and adult body targets in `Art/Blender/MakeHuman.zip`. See the [credits and sources](Licenses/People.txt).

- `Art/Blender/Models/Driver.blend` contains the seated driver. The player and rival share the steering rig. They wear different shirts and have different skin tones. The bare hands and leather watch strap are visible from the cockpit.
- `Art/Blender/people.py` poses the three joints of each finger around the 198 mm wheel radius. Blender bakes the grip into the mesh. The game moves the hand as a unit. The fingers stay curled during shifts.
- `Game/Code/World/Wheelman.cs` moves the arms from the shoulders to the wrists. At tight steering angles the rim slides through the grip to keep the forearms apart. The driver turns slightly toward the bend.
- `Art/Blender/visitors.py` builds three detailed figures with 24 joints each. At the Orbit, `Game/Code/World/VisitorMotion.cs` seats each driver relative to the car’s eye and steering markers, bends the knees toward the dashboard and turns the head toward the player.
- `Art/Blender/Models/Bystanders.blend` contains four standing poses and three seated poses. The game draws the crowd in groups. Each spectator turns and leans on a separate rhythm. The mesh stores the neck and waist pivots and weights in its vertex colors.

The original skin, hair, eye and clothing maps use the first set of texture coordinates. The second set identifies the surface and stores local curvature or distance from a garment edge. The shader uses this data to shade skin creases and add trim to the collar and sleeves. The fabric patterns follow the pose. The two detail maps add fine skin texture and woven threads.

## Rebuild and check

Run these commands from the project folder in PowerShell. The detail map generator uses NumPy and OpenCV. Rebuilding the figures overwrites the generated Blender models and their GLBs. The Windows build also runs the simulation and audio tests.

```powershell
python Tools/CharacterMaps.py
$blender = "$env:ProgramFiles/Blender Foundation/Blender 5.2/blender.exe"
& $blender --background --factory-startup --python-exit-code 1 --python-expr "import sys;sys.path.insert(0,r'Art/Blender')" --python Art/Blender/driver.py
.\Tools\BuildGame.ps1
.\Tools\ReviewDrivers.ps1 -Name PeopleFinal -Cars f100,mustang,corvette,camaro,210
.\Tools\TestGame.ps1 -Name VisitorWalk -Checks '--visitors','--all' -FixedFps 30 -Resolution 1600x900
.\Tools\TestGame.ps1 -Name VisitorNight -Checks '--visitors','--after-dark' -FixedFps 30 -Resolution 1600x900
.\Tools\TestGame.ps1 -Name OrbitWindow -Checks '--window','--after-dark' -FixedFps 30 -Resolution 1600x900
.\Tools\TestGame.ps1 -Name OrbitFleet -Checks '--window','--all' -FixedFps 30 -Resolution 960x540
```

The `--visitors` checks exercise the original walking rig and capture the seated cast. The `--window` checks cover the offer, three inspection angles, engine sound, departure, pause and next arrival. Add `--all` to review every car as both the player’s cabin and a rival’s engine bay. Use `--window --film` at 30 fps to save consecutive frames and synchronized engine audio.

The review includes close-ups of the driver, crowd and drive-in visitors. It checks both hand anchors, arm transforms and steering continuity at 83 positions per car. It saves the results and inspection views in `QA/PeopleFinal`. Use `-SweepOnly` to skip the images. The anchor check cannot detect a dashboard, door or transmission tunnel hiding the hand. Check the full-lock and side views for those problems.

The Windows preview passed all 4,316 poses across 52 cars. The separate driving tests covered all five night routes, daylight on Bellflower Boulevard and manual driving. The full-lock inspection exposed a tall transmission tunnel in the Mustang. The revised floor slopes down behind the gearbox to clear the right wrist.
