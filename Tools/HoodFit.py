"""Sweep hood options against the fitted engine and induction meshes in Blender.

Run from the project root with Blender in background mode. Omit model IDs
to check every car. The script builds meshes in memory and writes no assets.

    blender --background --factory-startup --python-exit-code 1 --python Tools/HoodFit.py -- mustang f100

Use --idle after the separator to repeat the sweep at both ends of the
engine's idle roll. Use --lift-mm 13 to test an extra 13 mm above nominal.
"""
from argparse import ArgumentParser
from collections import defaultdict
from pathlib import Path
import sys
from unittest.mock import patch

from mathutils.bvhtree import BVHTree

sys.path.insert(0, str(Path(__file__).resolve().parent))
from TailFit import Panel, STEPS, car, coachwork as mesh, contact, mm
import mill


class CoolantLine(Panel):
    # Seal is the actual rubber here, not a weather strip.
    ignored = ()

    def __init__(self, name):
        super().__init__(name)
        self.tank = mesh.pivots[name+'Tank']
        self.port = mesh.pivots[name+'Port']


def engine(layout):
    # Keep the actual carburetor mounting studs, wing nut and filter rims.
    # These small details can pierce a panel between clearance samples.
    with patch.object(mill, 'finish'):
        mill.build(layout)
    groups = ['Air', 'AirChrome', 'WingNut', 'TwoBarrel', 'Ignition',
              'Leads', 'Radiator', 'UpperHose', 'LowerHose', 'Rockers', 'Utilities', 'FirewallParts',
              'Fan', 'Banks', 'Manifold', 'DriveBelt', 'FuelLine']
    if layout in ('V8', 'Flathead'):
        groups.extend(('FourBarrel', 'ThreeDeuces'))
    if layout in ('Flathead', 'Four'):
        groups.append('SingleBarrel')
    if layout == 'V8':
        groups.extend(('Blower', 'DualQuads'))
    return {key: CoolantLine(key) if key.endswith('Hose') else Panel(key)
            for key in groups if key in mesh.data}


def build(row):
    car.clear()
    car.setup(row)
    if car.model == 'f100':
        car.f100()
    elif car.early:
        car.classic_body()
    else:
        car.frame()
        car.decks()
    # Rotate the hood and all child panels around the same hinge. The hood
    # node's rest position determines engine scale, independently of the axis.
    pivot = mesh.pivots['HoodAxis']
    groups = ('Hood', 'Scoop', 'HoodSkin', 'HoodDetails', 'HoodBadges',
              'BlowerHood', 'BlowerCowl')
    panels = {}
    for name in groups:
        if name in mesh.data:
            panel = Panel(name)
            offset = panel.pivot - pivot
            panel.local = [p + offset for p in panel.local]
            panel.pivot = pivot
            panels[name] = panel
    required = {'Hood', 'Scoop'}
    if 'BlowerHood' in panels:
        required.update(('BlowerCowl', 'HoodSkin'))
    missing = required - panels.keys()
    if missing:
        raise ValueError(f'{car.model} lacks {sorted(missing)}')
    return panels


def placements():
    # Match CarModel.cs and Catalogue.Accepts. The four prewar cars, the
    # 1949 Mercury, 1950 Oldsmobile and Starliner accept flathead swaps.
    belt = mesh.pivots['Hood'].y + .031
    scale = min(.985, car.W*.5/.863, (belt-.018)/1.02)
    z = max(car.Zf, car.F+.795*scale)
    if car.year < 1942:
        scale *= .785 if car.year < 1935 else .909
        z = max(car.Zf+.16, car.F+.657*scale+.344)
    if car.model == 'f100':
        z = car.Zf+.072
    layouts = ['V8']
    if car.year < 1942 or car.model in ('merc', 'old88', 'starliner'):
        layouts.append('Flathead')
    if car.model in ('pickup', 'willys'):
        layouts.append('Four')
    if car.model == 'rambler':
        layouts.append('Six')
    return scale, z, layouts


def install(parts, layout, scale, z, tilt, lift):
    hemi = (car.year < 1942 or car.model in ('merc', 'old88', 'starliner') or
            (car.make in ('Dodge', 'Plymouth') and car.B > 111*.0254))
    for key, part in parts.items():
        if car.year < 1935 and key in ('Utilities', 'FirewallParts'):
            continue
        # Carburetors sit to one side on the inline engines. Dual quads sit
        # 127 mm higher on the blower than on the factory manifold.
        side = layout in ('Four', 'Six') and key in (
            'Air', 'AirChrome', 'WingNut', 'SingleBarrel', 'TwoBarrel', 'FuelLine')
        back = 0
        if key == 'FirewallParts':
            back = min(0, (mesh.pivots['Bulkhead'].z-z)/scale-.526)
        heights = (key in ('Blower', 'DualQuads'),)
        if key == 'DualQuads' and hemi:
            heights = (False, True)
        for raised in heights:
            delta = car.V((.224 if side else 0, .127 if key == 'DualQuads' and raised else 0, back))
            base = car.V((0, lift, z))
            # Match CarModel.Animate. The block pivots on the crankshaft,
            # the radiator is fixed and only the motor end of each hose moves.
            crank = car.V((0,.44,0))
            if key in ('Radiator','Utilities'):
                part.points = [p*scale+base for p in part.local]
            elif isinstance(part,CoolantLine):
                travel = crank+tilt@(part.port-crank)-part.port
                slope = travel/(part.port.z-part.tank.z)
                part.points = [(p+slope*(p.z-part.tank.z))*scale+base for p in part.local]
            else:
                origin = base+(crank+tilt@(delta-crank))*scale
                part.points = [(tilt@p)*scale+origin for p in part.local]
            part.tree = BVHTree.FromPolygons(part.points, part.faces)
            yield key, part, raised


def sweep(row, engines, rolls, lift):
    panels = build(row)
    scale, z, layouts = placements()
    # A scoop and a closed blower cowl are alternatives. Only test a panel
    # where the corresponding induction assembly can actually be fitted.
    stock = {'Hood', 'Scoop', 'HoodDetails', 'HoodBadges', 'HoodSkin'}
    boosted = {'Hood', 'Scoop', 'BlowerHood', 'BlowerCowl'} if 'BlowerHood' in panels else stock
    shared = ('Rockers', 'Ignition', 'Leads', 'Radiator', 'UpperHose', 'LowerHose', 'Utilities', 'FirewallParts',
              'Fan', 'Banks', 'Manifold', 'DriveBelt', 'FuelLine')
    hits = defaultdict(list)
    poses = {}
    for name, panel in panels.items():
        for step in STEPS:
            panel.set_angle(1.166*step)
            low = min(v.y for v in panel.points)
            if low <= scale*1.136 + lift:
                poses[name, step] = (panel.tree, panel.points, low)
    for layout in layouts:
        for roll in rolls:
            tilt = car.R('Z', roll)
            for key, part, raised in install(engines[layout], layout, scale, z, tilt, lift):
                allowed = boosted if raised else stock
                if key in shared and layout == 'V8':
                    allowed = stock | boosted
                top = max(v.y for v in part.points)
                for (name, step), (tree, points, low) in poses.items():
                    if name not in allowed or low > top:
                        continue
                    panel = panels[name]
                    panel.points = points
                    for i, j in tree.overlap(part.tree):
                        x, y, d = contact(panel, i, part, j)
                        hits[layout, key, raised, name, panel.materials[i]].append(
                            (step, x, y, car.Rr-d-z))
    for (layout, key, raised, name, material), samples in sorted(hits.items()):
        t, x, y, d = zip(*samples)
        state = 'raised ' if raised else ''
        print(f'{car.model} {layout} {state}{key} touches {name}/{material} '
              f'at {min(t):.1%}..{max(t):.1%}. Approximate mm |x| {mm(x)}, '
              f'y {mm(y)}, z from engine {mm(d)}', flush=True)
    return len(hits)


def main():
    parser = ArgumentParser()
    parser.add_argument('--idle', action='store_true')
    parser.add_argument('--lift-mm', type=float, default=0)
    parser.add_argument('models', nargs='*')
    args = parser.parse_args(sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else [])
    rows = [row for row in car.records('vehicles') if not args.models or row[0] in args.models]
    unknown = set(args.models)-{row[0] for row in rows}
    if unknown:
        parser.error(f'Unknown model IDs {sorted(unknown)}')
    engines = {layout: engine(layout) for layout in ('V8', 'Flathead', 'Six', 'Four')}
    rolls = (0, -.0048, .0048) if args.idle else (0,)
    count = sum(sweep(row, engines, rolls, args.lift_mm/1000) for row in rows)
    print(f'Checked {len(rows)} hoods at {len(STEPS)} positions and {len(rolls)} '
          f'engine angles. Found {count} contacts.', flush=True)
    if count:
        raise RuntimeError('Inspect the reported engine and hood contacts.')


if __name__ == '__main__':
    main()

