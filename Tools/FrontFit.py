"""Check hood travel against the fixed front in Blender without exporting a car.

blender --background --factory-startup --python-exit-code 1 --python Tools/FrontFit.py
By default, check the fronts and both hood liners on all 47 cars built
by decks(). Append -- followed by model IDs to limit the run. Add --trim
after -- to look for loose trim in both headlight states. Use --lenses
for a visibility check of the headlights, parking lamps and reflectors.
"""
import sys
from collections import defaultdict
from math import degrees
from pathlib import Path
from unittest.mock import patch

import bpy
from mathutils.bvhtree import BVHTree

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / 'Art' / 'Blender'))
import automobiles as car
import coachwork as mesh
sys.path.insert(0, str(Path(__file__).resolve().parent))
from PanelTrim import Part, islands


FIXED = {'Nose', 'LightGlass', 'NightLamps', 'LampDoors'}
OPTIONS = {'Scoop', 'BlowerHood', 'BlowerCowl'}
MOVING = {'Hood', 'HoodSkin', 'HoodDetails', 'HoodBadges'} | OPTIONS
# Sample most closely when the hood first clears the fascia. The upper
# limit matches the rotation in CarModel.cs. Angles are in radians.
TRAVEL = (0, .001, .002, .004, .008, .012, .018, .025, .035, .05, .07, .09,
          .12, .16, .20, .25, *car.rng(.3, 1.166, 15))


def generate(row, trim):
    car.clear()
    car.setup(row)
    parts = []
    groups = FIXED | MOVING | {'Fenders'}

    def collect(material, vertices, faces, soft=True):
        if mesh.current in groups:
            parts.append(Part(material, vertices, faces))

    # Capture the original primitives in car coordinates before Blender
    # batches them by material and offsets vertices relative to each pivot.
    with patch.object(mesh, 'primitive', collect):
        car.decks()
        car.face()
        if trim:
            for side in (-1, 1):
                car.flank(side)
    for child in MOVING - {'Hood'}:
        parent = 'HoodDetails' if child == 'HoodBadges' else 'Hood'
        if child in mesh.nodes and mesh.nodes[child].parent != mesh.nodes[parent]:
            raise ValueError(f'{car.model} {child} must move with {parent}')
    return parts


def check_motion(parts):
    # Flexible weatherstrips deliberately bear on the closed panel.
    fixed = [p for p in parts if p.group in FIXED and p.material != 'Seal']
    hood = [p for p in parts if p.group in MOVING and p.material not in ('Seal', 'Shadow')]
    if not fixed or not hood:
        raise ValueError(f'{car.model} is missing its hood or fascia')
    pivot = mesh.pivots['HoodAxis']
    back = max(p.high.z for p in fixed)
    high = max(p.high.y for p in fixed)
    hits = defaultdict(set)
    for angle in TRAVEL:
        rotation = car.R('X', angle)
        for part in hood:
            moved = [rotation @ (v-pivot) + pivot for v in part.vertices]
            front = min(v.z for v in moved)
            if front > back:
                continue
            bottom = min(v.y for v in moved)
            if bottom > high:
                continue
            moving = BVHTree.FromPolygons(moved, part.faces)
            for panel in fixed:
                if front > panel.high.z or bottom > panel.high.y:
                    continue
                for _, face in moving.overlap(panel.tree):
                    x = min(abs(panel.vertices[i].x) for i in panel.faces[face])
                    hits[part.material, panel.group, panel.material, round(x, 1)].add(angle)
    for (hood_mat, group, mat, x), angles in sorted(hits.items()):
        poses = ', '.join(f'{degrees(a):.2f}' for a in sorted(angles))
        print(f'{car.model} hood {hood_mat} touches {group} {mat} near |X|={x:.1f} m at {poses} degrees')
    return len(hits)


def check_panel(parts, panel, *covers):
    # Test each option against the actual liner and outer skin. Braces
    # attach to the inside. A scoop or power blister seats on the outside.
    surface = [p for p in parts if p.group == panel and p.material == 'Paint']
    liner = [p for p in parts if p.group == panel and p.material == 'Black']
    braces = [p for p in parts if p.group == panel and p.material == 'Iron']

    def fit(name, pieces, mount, opposite):
        if not pieces or not mount or not opposite:
            raise ValueError(f'{car.model} is missing the {name} or {panel} surfaces')
        loose = sum(all(p in pieces for p in group)
                    for group in islands(pieces + mount, MOVING))
        hits = sum(bool(a.tree.overlap(b.tree)) for a in pieces for b in opposite)
        if loose or hits:
            print(f'{car.model} {panel} {name} has {loose} loose assemblies and {hits} penetrations')
        return loose + hits

    issues = fit('braces', braces, liner, surface)
    for cover in covers:
        issues += fit(cover, [p for p in parts if p.group == cover], surface, liner)
    return issues


def check_trim(parts, lights):
    hidden = OPTIONS.copy()
    if 'NightLamps' in mesh.nodes:
        hidden |= {'LampDoors'} if lights else {'NightLamps', 'LightGlass'}
    total = 0
    visible = (p for p in parts if p.group not in hidden)
    for island in islands(visible, moving=MOVING):
        sample = max(island, key=lambda p: (p.high-p.low).length)
        center = (sample.high+sample.low)*.5
        # The fenders and main paint panels support the smaller fittings.
        if any(p.group=='Fenders' or p.material=='Paint' and p.high.x-p.low.x > 1 for p in island):
            continue
        # Include retaining screws as well as the larger trim pieces.
        if (sample.high-sample.low).length > .0035:
            state = 'night' if lights else 'day'
            print(f'{car.model} {state} check {sample.group} {sample.material} near {tuple(round(x,3) for x in center)}')
            total += 1
    return total


def check_lenses(parts):
    """Look toward each lit lens and test for sheet metal in front of it."""
    glass = {'Headlamp', 'Lens', 'AmberGlass', 'Hazard'}
    visible = [p for p in parts if p.group not in OPTIONS | {'LampDoors'}
               and p.low.z < car.F + .58]
    optics = [p for p in visible if p.group in FIXED and p.material in glass]
    if not any(p.group == 'LightGlass' for p in optics):
        raise ValueError(f'{car.model} has no headlight glass')

    def tree(selected):
        vertices, faces = [], []
        for p in selected:
            offset = len(vertices)
            vertices.extend(p.vertices)
            faces.extend(tuple(offset + i for i in f) for f in p.faces)
        return BVHTree.FromPolygons(vertices, faces)

    lenses = tree(optics)
    # The Avanti has transparent covers ahead of its sealed beams.
    solid = tree(p for p in visible if p.material not in glass and p.material != 'Glass')
    blocked = set()
    for p in optics:
        size = p.high - p.low
        if size.y < .018 or max(size.x, size.z) < .024:
            continue  # Individual prism ribs and flutes.
        center = (p.high + p.low)*.5
        # The inboard and outboard faces of a corner lamp share a shell.
        # View it between the axes. Use straight rays for the round beams.
        axis = car.Z
        if p.group != 'LightGlass' and size.z > .5*size.x:
            side = -car.X if center.x > 0 else car.X
            axis = side if size.z > 3*size.x else (side*size.z + car.Z*size.x).normalized()
        across = car.Y.cross(axis)
        radius = max(abs((v-center).dot(across)) for v in p.vertices)
        hidden = sampled = 0
        for u in (-.76, -.38, 0, .38, .76):
            for v in (-.76, -.38, 0, .38, .76):
                if abs(u)+abs(v) > 1.4:
                    continue
                start = center + across*(radius*u) + car.Y*(size.y*v*.5) - axis*.45
                if p.tree.ray_cast(start,axis,.7)[0] is None:
                    continue
                sampled += 1
                # Compare against the first optical layer. Opaque ribs and
                # screws can stand a few millimeters proud of the glass.
                distance = lenses.ray_cast(start,axis,.7)[3]
                if distance is not None and distance > .004 and solid.ray_cast(start,axis,distance-.004)[0] is not None:
                    hidden += 1
        if hidden and hidden > .12*sampled:
            blocked.add((p.material,round(center.x,2),round(center.y,2),hidden,sampled))
    for mat,x,y,count,total in sorted(blocked):
        print(f'{car.model} {mat} at ({x}, {y}) m blocked on {count}/{total} rays')
    return len(blocked)


if __name__ == '__main__':
    if not bpy.app.background:
        raise RuntimeError('Run FrontFit.py in a background Blender process.')
    args = set(sys.argv[sys.argv.index('--')+1:]) if '--' in sys.argv else set()
    trim = '--trim' in args
    args.discard('--trim')
    lenses = '--lenses' in args
    args.discard('--lenses')
    supported = set(car._NOSES) | car.FIFTIES | {'210', 'avanti', 'corvette'}
    selected = args or supported
    rows = [r for r in car.records('vehicles') if r[0] in selected & supported]
    unknown = selected - {r[0] for r in rows}
    if unknown:
        raise ValueError(f'Unknown or unsupported model IDs {sorted(unknown)}')
    issues = 0
    for row in rows:
        parts = generate(row, trim or lenses)
        issues += check_motion(parts)
        issues += check_panel(parts, 'HoodSkin', 'Scoop')
        issues += check_panel(parts, 'BlowerHood', 'Scoop', 'BlowerCowl')
        if lenses:
            issues += check_lenses(parts)
        if trim:
            issues += check_trim(parts, False)
            if 'NightLamps' in mesh.nodes:
                issues += check_trim(parts, True)
    print(f'FRONT FIT checked {len(rows)} models at {len(TRAVEL)} angles, {issues} findings')
    if issues:
        raise RuntimeError('Inspect front fit findings above.')
