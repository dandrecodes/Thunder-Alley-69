"""Check attached rear trim and lamps on the opening and fixed body panels.

Run from the project root. Omit the IDs to check the entire fleet.
This check writes no assets.

    blender --background --factory-startup --python-exit-code 1 --python Tools/TailTrim.py -- mustang
"""
from pathlib import Path
import sys
from unittest.mock import patch

import bpy

if not bpy.app.background:
    raise RuntimeError("Run TailTrim.py in background mode. It clears the Blender scene.")

TOOLS = Path(__file__).resolve().parent
sys.path[:0] = [str(TOOLS), str(TOOLS.parent / 'Art' / 'Blender')]
import automobiles as car
import coachwork as mesh
from PanelTrim import Part, islands


def generate(row):
    car.clear()
    car.setup(row)
    parts = []
    groups = {'Tail', 'Trunk', 'Fenders'}
    if car.early:
        # The bumper irons bolt to the chassis. Pickup lamps and their
        # brackets attach to the bedsides, independently of the tailgate.
        # The luggage well also carries the weatherstrip around a coupe lid.
        groups.update(('Frame', 'Bed', 'Boot'))

    def capture(material, vertices, faces, soft=True):
        if mesh.current in groups:
            parts.append(Part(material, vertices, faces))

    # Capture each stamping in car coordinates before Blender joins the
    # materials. Quarter markers can attach directly to the fixed fenders.
    with patch.object(mesh, 'primitive', capture):
        if car.model == 'f100':
            car.f100()
        elif car.early:
            car.classic_body()
        else:
            car.decks()
            car.back()
            for side in (-1, 1):
                car.flank(side)
    missing = {'Tail', 'Trunk', 'Fenders'} - {p.group for p in parts}
    if missing:
        raise ValueError(f'{car.model} has no parts in {sorted(missing)}')
    return parts


def check_bumper(parts):
    """Detect a rolled end that bends back through the chrome blade."""
    if car.model not in car._REAR_STATIONS and car.model != '210':
        return 0
    blades = [p for p in parts if p.group == 'Tail' and p.material == 'Chrome' and
              p.high.x-p.low.x > car.W*.75 and p.low.y < .52]
    if len(blades) != 1:
        raise ValueError(f'{car.model} has {len(blades)} full-width rear bumper meshes')
    blade = blades[0]
    # Adjacent faces share an edge or a corner. Intersections between
    # disconnected faces usually indicate an inside radius that is too small.
    for i, j in blade.tree.overlap(blade.tree):
        if i >= j or not set(blade.faces[i]).isdisjoint(blade.faces[j]):
            continue
        x, y, z = blade.vertices[blade.faces[i][0]]
        print(f'{car.model} folded bumper near x {x:.3f}, y {y:.3f}, z {z:.3f} m')
        return 1
    return 0


def check(row):
    parts = generate(row)
    issues = check_bumper(parts)
    # A touching boot lid and tail can separate when the car is open.
    # Require each fitting to touch a support on its own side of that gap.
    for cluster in islands(parts, moving='Trunk'):
        # The Model A tailgate between the separate fenders is 986 mm wide.
        minimum = .95 if car.model == 'pickup' else 1
        if any(p.group in ('Fenders','Frame','Boot') or
               p.material == 'Paint' and p.high.x-p.low.x > minimum for p in cluster):
            continue
        sample = max(cluster, key=lambda p: (p.high-p.low).length)
        if (sample.high-sample.low).length > .0035:
            x, y, z = (sample.low+sample.high)*.5
            print(f'{car.model} detached {sample.group} {sample.material} '
                  f'at x {x:.3f}, y {y:.3f}, z {z:.3f} m')
            issues += 1
    return issues


def main():
    supported = {r[0] for r in car.records('vehicles')}
    ids = set(sys.argv[sys.argv.index('--')+1:]) if '--' in sys.argv else set()
    selected = ids or supported
    rows = [r for r in car.records('vehicles') if r[0] in selected & supported]
    unknown = selected - {r[0] for r in rows}
    if unknown:
        raise ValueError(f'Unknown or unsupported model IDs {sorted(unknown)}')
    count = sum(check(row) for row in rows)
    print(f'Checked {len(rows)} cars. Found {count} detached trim assemblies or folded bumpers.')
    if count:
        raise RuntimeError('Inspect the reported trim and its attachment to the body.')


if __name__ == '__main__':
    main()
