"""Check the opening rear panels against the fixed tail geometry in Blender.

Run from the project root with a factory scene. Omit IDs to check every
vehicle in the game.

    blender --background --factory-startup --python-exit-code 1 --python Tools/TailFit.py -- nova 210

Pass --pipes after the separator to also check the stock and lowered
exhaust fit. This checks the generator directly. It saves no assets or
game data.
"""

from collections import defaultdict
from math import pi
from pathlib import Path
import sys

import bpy
from mathutils import Matrix, Vector
from mathutils.bvhtree import BVHTree

if not bpy.app.background:
    raise RuntimeError("Run TailFit.py in background mode. It clears the Blender scene.")

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "Art" / "Blender"))
import automobiles as car
import coachwork

# Most close passes are immediately after the latch releases. The later part
# of the stroke catches gates that turn down into the bumper or lower trim.
STEPS = (0, .002, .01, .02, .03, .04, .05, .065, .08, .095, .11, .13,
         .15, .175, .2, .225, .25, .3, .35, .4, .45, .5, .55, .6, .65, .7,
         .75, .8, .85, .9, .95, 1)


class Panel:
    ignored = ('Seal','Shadow')

    def __init__(self, name):
        verts, faces, _, materials, indices = coachwork.data[name]
        self.pivot = coachwork.pivots[name]
        # Convert Blender coordinates back to the same frame used by CarModel.
        self.local = [Vector((x, z, -y)) for x, y, z in verts]
        names = list(indices)
        # Exclude soft weather seals and the strips that shade shut lines.
        selected = [i for i, m in enumerate(materials) if names[m] not in self.ignored]
        self.faces = [faces[i] for i in selected]
        self.materials = [names[materials[i]] for i in selected]
        if not selected:
            raise ValueError(f"{car.model} has no solid {name} geometry")

    def include(self, name):
        part = type(self)(name)
        start = len(self.local)
        self.local.extend(p + part.pivot - self.pivot for p in part.local)
        self.faces.extend(tuple(i + start for i in face) for face in part.faces)
        self.materials.extend(part.materials)

    def set_angle(self, angle):
        rotation = Matrix.Rotation(angle, 3, "X")
        self.points = [rotation @ p + self.pivot for p in self.local]
        self.tree = BVHTree.FromPolygons(self.points, self.faces)

    def bounds(self, face):
        corners = [self.points[i] for i in self.faces[face]]
        return [(min(axis), max(axis)) for axis in zip(*corners)]


def contact(tail, i, lid, j):
    # Report the center of the overlapping face bounds. This locates the
    # likely interference without treating the sample as a penetration depth.
    x, y, z = ((max(a, c) + min(b, d)) / 2
               for (a, b), (c, d) in zip(tail.bounds(i), lid.bounds(j)))
    return abs(x), y, car.Rr - z


def exhaust():
    from unittest.mock import patch
    import running_gear

    # Build both exhaust assemblies once and keep the source geometry in memory.
    with patch.object(running_gear, "finish"):
        running_gear.running()
    def pipe(side, end):
        part = Panel(side+"Pipe")
        part.tip = len(part.local)
        part.include(side+end)
        return part
    bends = {shape for _,shape,_ in car.records('exhaust')}
    return {shape: [pipe(side, shape) for side in ("Left", "Right")] for shape in bends}


def pipe_contacts(tail, pipes, label='tail'):
    total = 0
    # Mirror Gear.Scale, Gear.Position and Lowered in CarModel.cs.
    # Test in body space, so lowering the body raises the pipes by 38.1 mm.
    # Use the same apron clearances as ExhaustFit in the game.
    _,bend,mm_setback = next(row for row in car.records('exhaust') if row[0]==car.model)
    pipes = pipes[bend]
    joint, lip = 1.823, 2.493
    stock = (car.Zf + car.Zr) / 2 + lip * car.B / 2.8
    inset = int(mm_setback)*.001
    end = stock if car.model == "tbird" else car.Rr - inset if car.model == "corvette" else min(car.Rr - inset, stock)
    stretch = 1 + (end - stock) / ((lip - joint) * car.B / 2.8)
    for height in (0, .0381):
        for side, pipe in zip(("left", "right"), pipes):
            pipe.points = [Vector((p.x * car.W * .5 / .94, p.y * car.T / .7 + height,
                                   (p.z if i < pipe.tip else joint + stretch * (p.z - joint))
                                   * car.B / 2.80 + (car.Zf + car.Zr) / 2))
                           for i, p in enumerate(pipe.local)]
            tree = BVHTree.FromPolygons(pipe.points, pipe.faces)
            hits = tail.tree.overlap(tree)
            if hits:
                x, y, z = zip(*(contact(tail, i, pipe, j) for i, j in hits))
                print(f"{car.model} {side} exhaust touches {label} at {height*1000:.1f} mm drop "
                      f"{len(hits)} faces {sorted({tail.materials[i] for i, j in hits})}. Approximate mm |x| {mm(x)}, y {mm(y)}, Rr-z {mm(z)}", flush=True)
                total += len(hits)
    return total


def mm(axis):
    return f"{min(axis)*1000:.1f}..{max(axis)*1000:.1f}"


def check(row, pipes):
    car.clear()
    car.setup(row)
    if car.model == 'f100':
        car.f100()
    elif car.early:
        car.classic_body()
    else:
        car.decks()
        car.back()
    for name in ("Tail", "Trunk", "TailLeft", "TailRight", "BackPlate"):
        if name not in coachwork.nodes:
            raise ValueError(f"{car.model} is missing {name}")
    if not coachwork.pivots["TailLeft"].x < 0 < coachwork.pivots["TailRight"].x:
        raise ValueError(f"{car.model} has misplaced tail light anchors")
    if coachwork.nodes["BackPlate"].parent.name not in ("Tail", "Trunk", "Bed"):
        raise ValueError(f"{car.model} has a detached plate anchor")

    tail = Panel("Tail")
    lid = Panel("Trunk")
    tail.set_angle(0)
    opening = pi / 2 if car.truck or car.model in ('f85', 'tempest') else -.956
    hits = defaultdict(list)
    for step in STEPS:
        lid.set_angle(opening * step)
        for i, j in tail.tree.overlap(lid.tree):
            pair = tail.materials[i], lid.materials[j]
            hits[pair].append((step, *contact(tail, i, lid, j)))
    pipe_hits = pipe_contacts(tail, pipes) if pipes else 0
    for (a, b), samples in sorted(hits.items()):
        step, x, y, z = zip(*samples)
        print(f"TAIL {car.model} Tail/{a} touches Trunk/{b} at {min(step):.1%}..{max(step):.1%} "
              f"over {len(set(step))} samples. Approximate mm |x| {mm(x)}, y {mm(y)}, Rr-z {mm(z)}",
              flush=True)
    return bool(hits or pipe_hits)


def main():
    available = {r[0] for r in car.records("vehicles")}
    ids = set(sys.argv[sys.argv.index("--") + 1:]) if "--" in sys.argv else set()
    include_pipes = "--pipes" in ids
    ids.discard("--pipes")
    chosen = ids or available
    rows = [r for r in car.records("vehicles") if r[0] in chosen & available]
    missing = chosen - {row[0] for row in rows}
    if missing:
        raise ValueError(f"Unsupported model IDs {', '.join(sorted(missing))}")
    pipes = exhaust() if include_pipes else ()
    failed = [row[0] for row in rows if check(row, pipes)]
    print(f"Checked {len(rows)} rear panels at {len(STEPS)} opening positions each.", flush=True)
    if pipes:
        print("Checked both exhaust pipes at stock ride height and with lowered springs.", flush=True)
    if failed:
        raise RuntimeError(f"Rear panel contact on {', '.join(failed)}")


if __name__ == "__main__":
    main()
