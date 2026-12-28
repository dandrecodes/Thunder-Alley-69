"""Shared shot marks for the edit and mix. All offsets are frames at 60 fps."""
from functools import lru_cache
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parents[2]
WORK = ROOT / "QA" / "Trailer"
FONTS = ROOT / "Game" / "Assets" / "Fonts"
TAKES = WORK / "Takes"
FPS, WIDTH, HEIGHT, RATE = 60, 1920, 1080, 48000


@lru_cache(None)
def marks(take):
    log = (TAKES / take / "run.log").read_text(encoding="utf-8")
    if "RESULT passed" not in log or "ERROR" in log or "1920×1080 @ 60 FPS" not in log:
        raise RuntimeError("Recheck recording " + take)
    return {k: (int(s), int(n)) for k, s, n in re.findall(r"^SHOT (\S+) (\d+) (\d+)", log, re.M)}


def source(reel):
    return TAKES / reel / "Rush.avi"


def locate(ref, trim=0, length=1):
    take, key = ref.split("/")
    start, frames = marks(take)[key]
    if trim < 0 or trim + length > frames:
        raise ValueError(f"{ref} has {frames} frames, cannot use {trim} through {trim+length-1}")
    return take, start + trim
