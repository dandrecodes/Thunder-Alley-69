# Thunder Alley ’69 trailer

[Gameplay trailer](../../Build/Thunder%20Alley%2069%20-%20Gameplay%20Trailer.mp4) · [30-second cut](../../Build/Thunder%20Alley%2069%20-%2030%20Second%20Spot.mp4) · [Cover](../../Build/Thunder%20Alley%2069%20-%20Trailer%20cover.jpg)

The full cut runs for 66 seconds. The shorter cut opens with the burnout and goes straight to the night drive. Both use 1920 × 1080 video at 60 fps and stereo sound at 48 kHz.

The footage combines gameplay, the game’s roadside sequences and camera moves recorded in Godot. The editor drives a test career with the radio off. The race simulation decides the finish. The original garage rock instrumental was generated with Sound. The other audio comes from the game’s engines and effects.

## Try “Rebel Yell”

[Full trailer with “Rebel Yell”](../../Build/Thunder%20Alley%2069%20-%20Gameplay%20Trailer%20-%20Rebel%20Yell.mp4) · [30-second cut with “Rebel Yell”](../../Build/Thunder%20Alley%2069%20-%2030%20Second%20Spot%20-%20Rebel%20Yell.mp4)

Run `python Tools/Trailer/make.py --rebel-yell --assemble` to mix the supplied MP3 with the game sounds and reuse the existing video. Omit `--assemble` to render the pictures again. Both versions save to separate files and leave the original trailers intact. [rebel.py](rebel.py) sets the timing for each cut.

## Rebuild from the existing recordings

Run these commands in PowerShell from the project root. The editor uses Python with NumPy, Pillow and OpenCV, plus FFmpeg and FFprobe on your path.

```powershell
python Tools/Trailer/cut.py --proof
python Tools/Trailer/cut.py --proof --spot
python Tools/Trailer/make.py
```

The first two commands save contact sheets in `QA/Trailer/Review`. The last command builds both cuts, decodes them to check for errors, then replaces the local videos and cover in `Build`. Use `--only film` or `--only spot` to rebuild one cut. Use `--assemble` only when the existing picture and sound masters are current.

- Edit the shot order and titles in [timeline.py](timeline.py). Each shot lists its end time in seconds, recording and source frame. The first frame of each shot is zero.
- Adjust the lettering in [lettering.py](lettering.py). The trailer uses the game’s typefaces.
- Change the mix and cue times in [mix.py](mix.py). Keep the 64-second score in `Art/Trailer` and the effects in `Sounds`. The lights turn green at 34 seconds in the full cut and 16 seconds in the short cut.
- Keep each `Rush.avi` with its matching `run.log` in `QA/Trailer/Takes`. The log locates each shot and records whether the game completed the take.

## Record a new take

Build the game’s debug assembly and use the Godot 4.8 .NET editor. This example records the drive-in wager and drag race into a new folder.

```powershell
dotnet build Game/BellflowerNights.csproj
./Tools/Trailer/Record.ps1 -Take showdown -Destination 'QA/Trailer/New takes'
```

Omit `-Take` to record the full set. Use `-Godot` to specify another editor path. The recorder refuses to overwrite a take or an existing `Game/override.cfg`. It creates a temporary window size override and removes it when recording ends.

Check the new footage and its log before replacing a recording. In particular, check the lights and the finish after physics changes. The [editor camera script](../../Game/Code/Trailer.cs) uses the preview career and stays out of the Windows export.
