"""Check attachment of side moldings, handles and mirrors.

Run from the project root. Append optional car IDs after --.

    blender --background --factory-startup --python-exit-code 1 --python Tools/SideTrim.py -- mustang

DoorFit checks moving clearances separately. This check keeps each door
isolated from the stationary quarter, rocker and windshield throughout.
"""
from pathlib import Path
import sys
from unittest.mock import patch

import bpy

if not bpy.app.background:
    raise RuntimeError('Use Blender in background mode. SideTrim clears the scene.')

TOOLS = Path(__file__).resolve().parent
sys.path[:0] = [str(TOOLS), str(TOOLS.parent / 'Art' / 'Blender')]
import automobiles as car
import coachwork as mesh
from PanelTrim import Part, islands

BRIGHT = set('Alloy Satin Nickel Chrome Polish Brass Gold Stainless Mirror'.split())
GROUPS = set('DoorLeft DoorRight Fenders Sills FenderBadges Cab Roof CabRoof Cowl Windshield Top Bed'.split())
DOORS = {'DoorLeft','DoorRight'}


def window_check(parts):
    # Follow the actual rear edge of each door glass. A vertical sweep
    # would miss a split on an inclined post, particularly on the AMX.
    panes = [p for p in parts if p.material == 'Glass' and p.group == 'Top']
    expected = 2 if car.model in ('tempest','f85') else int(bool(car.cab.quarter_top))
    if len(panes) != 2*expected + (2 if car.model=='tbird' else 0):
        raise RuntimeError(f'{car.model} missing fixed side glass')
    roof = {tuple(round(x,5) for x in v) for p in parts if p.group == 'Top'
            and p.material == 'Roof' for v in p.vertices}
    if expected:
        for pane in panes:
            # Each quad grid starts at the belt. The header and trailing
            # pillar must share the glass boundary even under the chrome.
            width = max(pane.faces[0])-1
            for v in pane.vertices[-width:] + pane.vertices[width-1::width]:
                if tuple(round(x,5) for x in v) not in roof:
                    raise RuntimeError(f'{car.model} unmatched quarter glass at {v}')
    for side,door in ((-1,'DoorLeft'),(1,'DoorRight')):
        # The Ranchero's sill rises under the foot of the strip.
        strips = [p for p in parts if side*(p.low.x+p.high.x) > 0 and
                  ((p.group=='Top' and p.material in ('Roof','Seal')) or
                   (p.group=='Fenders' and p.material in ('Paint','Nickel')
                    and p.low.z >= car.DB))]
        glass = max((p for p in parts if p.group==door and p.material=='Glass'),
                    key=lambda p:p.high.z)
        width = max(glass.faces[0])-1
        edge = glass.vertices[width-1::width]
        for a,b in zip(edge,edge[1:]):
            for i in range(1,6):
                v = a.lerp(b,i/6)
                for offset in (.004,.008,.014):
                    origin = v + car.Z*offset + side*car.X*.03
                    if not any(p.tree.ray_cast(origin,-side*car.X,.06)[0] is not None
                               for p in strips):
                        raise RuntimeError(f'{car.model} open window joint at {origin}')


def check(row):
    parts = []
    def capture(material, vertices, faces, soft=True):
        if mesh.current in GROUPS:
            parts.append(Part(material, vertices, faces))

    # Include the liner and seals. Bright strips can sit directly on an
    # insulating gasket or attach to metal hardware behind the door card.
    with patch.object(car,'finish'), patch.object(mesh,'primitive',capture):
        car.make_car(row)
    if DOORS - {p.group for p in parts}:
        raise ValueError(f'{row[0]} is missing a door')
    if row[0] in car.CABINS:
        window_check(parts)
    issues = 0
    for cluster in islands(parts, moving=DOORS):
        if any(p.material in ('Paint','Roof','Cabin','Glass','Weave') and
               (p.high-p.low).length > .18 for p in cluster):
            continue
        candidates = [p for p in cluster if p.material in BRIGHT and
                      max(abs(p.low.x),abs(p.high.x))>car.hw-.206]
        if not candidates:
            continue
        sample = max(candidates, key=lambda p: (p.high-p.low).length)
        size = (sample.high-sample.low).length
        if size < .004:
            continue
        x,y,z = (sample.low+sample.high)*.5
        print(f'{car.model} detached {sample.group} {sample.material} '
              f'at {x:.3f} {y:.3f} {z:.3f} m span {size:.3f}',flush=True)
        issues += 1
    return issues


def main():
    ids = set(sys.argv[sys.argv.index('--')+1:]) if '--' in sys.argv else set()
    rows = [r for r in car.records('vehicles') if not ids or r[0] in ids]
    missing = ids - {r[0] for r in rows}
    if missing:
        raise ValueError(f'Unknown models {sorted(missing)}')
    count = sum(check(row) for row in rows)
    print(f'Checked {len(rows)} cars. Found {count} detached side fittings.')
    if count:
        raise RuntimeError('Check the reported fittings on the fixed and moving panels.')


if __name__ == '__main__':
    main()
