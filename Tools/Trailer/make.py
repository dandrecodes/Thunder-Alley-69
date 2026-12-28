"""Build and check the local gameplay trailer and shorter cut."""
import argparse
import json
import subprocess

import cv2 as cv
from cut import render
from mix import mix
from takes import FPS, HEIGHT, RATE, ROOT, WIDTH, WORK
from timeline import layout

BUILD = ROOT / "Build"
COVER = "Thunder Alley 69 - Trailer cover.jpg"


def verify(path, count):
    data = json.loads(subprocess.check_output([
        "ffprobe", "-v", "error", "-show_streams", "-of", "json", path]))
    video, audio = data["streams"]
    if (video["codec_name"], video["width"], video["height"], video["avg_frame_rate"],
        video["pix_fmt"], int(video["nb_frames"])) != ("h264", WIDTH, HEIGHT, f"{FPS}/1", "yuv420p", count):
        raise ValueError(f"Unexpected picture format or frame count in {path.name}")
    if (audio["codec_name"], int(audio["sample_rate"]), audio["channels"]) != ("aac", RATE, 2):
        raise ValueError(f"Unexpected sound format in {path.name}")
    if any(abs(float(track["duration"]) - count/FPS) > 1/FPS for track in (audio, video)):
        raise ValueError(f"Incorrect track length in {path.name}")
    # Decode the complete file. A valid container alone cannot catch broken frames.
    subprocess.run(["ffmpeg", "-v", "error", "-xerror", "-nostdin", "-i", path,
                    "-map", "0:v", "-map", "0:a", "-f", "null", "-"], check=True)


def finish(spot, assemble=False, rebel=False):
    name, title = ("spot", "30 Second Spot") if spot else ("film", "Gameplay Trailer")
    total = layout(spot)[0]
    audio_name = name
    if rebel:
        from rebel import arrange
        title += " - Rebel Yell"
        audio_name += "-rebel"
        mix(spot, arrange, "-rebel")
    elif not assemble:
        mix(spot)
    if not assemble:
        render(spot, draft=False)
    dest = BUILD / f"Thunder Alley 69 - {title}.mp4"
    temp = WORK / f"{audio_name}.mp4"
    subprocess.run(["ffmpeg", "-v", "error", "-nostdin", "-y", "-i", WORK / f"{name}-picture.mp4",
                    "-i", WORK / f"{audio_name}-mix.wav", "-map", "0:v:0", "-map", "1:a:0",
                    "-c:v", "copy", "-c:a", "aac", "-ar", str(RATE), "-b:a", "320k",
                    "-metadata", f"title=Thunder Alley ’69 — {title}", "-movflags", "+faststart", temp], check=True)
    verify(temp, total)
    if not spot and not rebel:
        # Take the poster after the lettering has settled and before the fade.
        frame = WORK / COVER
        subprocess.run(["ffmpeg", "-v", "error", "-nostdin", "-y", "-ss", str(total/FPS-1.75), "-i", temp,
                        "-frames:v", "1", "-vf", "scale=in_color_matrix=bt709:out_color_matrix=bt601",
                        "-pix_fmt", "yuvj444p", "-q:v", "1", frame], check=True)
        frame.replace(BUILD / COVER)
    temp.replace(dest)
    print(f"{dest.name}  {total} frames  {total/FPS:g}s  {dest.stat().st_size/1e6:.1f} MB")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--only", choices=["film", "spot"])
    parser.add_argument("--assemble", action="store_true", help="Reuse the existing picture and stereo masters")
    parser.add_argument("--rebel-yell", action="store_true", help="Mix the alternate song and save separate versions")
    opt = parser.parse_args()
    cv.setNumThreads(4)
    BUILD.mkdir(exist_ok=True)
    for short in (False, True):
        if opt.only is None or opt.only == ("spot" if short else "film"):
            finish(short, opt.assemble, opt.rebel_yell)
