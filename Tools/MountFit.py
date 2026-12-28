"""Check the frame brackets at both ride heights.

    blender --background --factory-startup --python-exit-code 1 --python Tools/MountFit.py -- --liners f100 210

Omit vehicle IDs for the whole fleet. Include --liners to check the painted
aprons and wheel housings. The control-arm pivots and stabilizer mounts meet
the steel rails by design. This check saves no assets.
"""

from pathlib import Path
import sys
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from TailFit import Panel, car, coachwork, exhaust
from LuggageFit import place, overlaps
from PanelTrim import GAP, Part, islands
from SeatFit import underbody


class Full(Panel):
    ignored = ()


def fixed(row):
    """Capture the brackets separately without changing their world positions."""
    parts = []
    mount = car.suspension_mounts
    primitive = coachwork.primitive

    def record(mat, vertices, faces, soft=True):
        parts.append(Part(mat, vertices, faces))
        primitive(mat, vertices, faces, soft)

    def brackets(s, rail):
        with patch.object(coachwork, 'primitive', record):
            with coachwork.group('Mounts'):
                mount(s, rail)

    with patch.object(car, 'suspension_mounts', brackets), patch.object(car, 'finish'):
        car.make_car(row)
    frame = Full('Frame')
    frame.set_angle(0)
    body = Full('Mounts')
    body.set_angle(0)
    count = 0
    for group in islands(parts):
        if any(part.tree.overlap(frame.tree) for part in group):
            continue
        sample = max(group, key=lambda p: (p.high-p.low).length)
        print(f'{car.model} unattached {len(group)} pieces near {(sample.high+sample.low)*.5}')
        count += 1
    return body, count


def eye_gaps(body, gear):
    """Measure the eye bushings at fixed frame interfaces in car space."""
    truck = car.model == 'f100'
    sx, sy, sz = car.W*.5/.94, car.T/.7, car.B/2.8
    found, worst = 0, 0
    for drop in (0, .0381):
        origin = (0, drop, (car.Zf+car.Zr)*.5)
        for key in ('Dampers', 'StockLinks', 'TruckLeaves' if truck else 'Springs'):
            place(gear[key], (sx, sy, sz), origin)
        points = [('Dampers', .532, .659, -1.4), ('Dampers', .489, .360, 1.622),
                  ('StockLinks', .493, .307, .766)]
        if truck:
            points.extend([('TruckLeaves', .285, .298, -1.4+d*.695) for d in (-1,1)])
        else:
            points.append(('Springs', .532, .624, -1.4))
        for d in (-1,1):
            points.append(('TruckLeaves' if truck else 'Springs',
                           .546, .398 if truck else .364, 1.4+d*.634))
        for key, px, py, pz in points:
            for s in (-1,1):
                x, y, z = px*s*sx, py*sy+drop, origin[2]+pz*sz
                distance = min(body.tree.find_nearest(p)[3] for p in gear[key].points
                               if abs(p.x-x)<.043*sx and abs(p.y-y)<.034*sy and abs(p.z-z)<.043*sz)
                worst = max(worst, distance)
                if distance > GAP:
                    print(f'{car.model} {key} gap {distance*1000:.1f} mm at '
                          f'x {x:.3f} y {y:.3f} z {z:.3f}')
                    found += 1
    return found, worst


def check_liners(gear):
    """Check the painted stampings and the shadow surfaces behind the tires."""
    skin = Full('Frame')
    skin.include('Fenders')
    selected = [i for i, name in enumerate(skin.materials) if name in ('Shadow', 'Black', 'Paint')]
    skin.faces = [skin.faces[i] for i in selected]
    skin.materials = [skin.materials[i] for i in selected]
    skin.set_angle(0)
    scale = car.W*.5/.94, car.T/.7, car.B/2.8
    names = ('TruckLeaves', 'TruckBeam') if car.model == 'f100' else ('Springs', 'Suspension')
    found = 0
    for drop in (0, .0381):
        for key in (*names, 'RearEnd', 'Dampers', 'StockLinks', 'Traction', 'AntiRoll'):
            place(gear[key], scale, (0, drop, (car.Zf+car.Zr)*.5))
            found += overlaps(skin, gear[key], f'{key} at {drop*1000:.1f} mm drop', 'liner')
    return found


def main():
    args = set(sys.argv[sys.argv.index('--')+1:]) if '--' in sys.argv else set()
    liners = '--liners' in args
    args.discard('--liners')
    rows = [row for row in car.records('vehicles') if not args or row[0] in args]
    missing = args-{r[0] for r in rows}
    if missing:
        raise ValueError(f'Unknown vehicles {sorted(missing)}')
    pipes = exhaust()
    gear = {name:Full(name) for name in (
        'Driveline', 'Transmission', 'RearEnd', 'RearCover', 'Suspension', 'Springs',
        'StockLinks', 'Traction', 'AntiRoll', 'Dampers', 'TruckLeaves', 'TruckBeam')}
    count, gap = 0, 0.
    for row in rows:
        body, loose = fixed(row)
        found, limit = eye_gaps(body, gear)
        gap = max(gap, limit)
        count += loose + found + underbody(body, pipes, gear, 'brackets')
        if liners:
            count += check_liners(gear)
    print(f'Checked {len(rows)} frames and both ride heights. '
          f'Largest interface gap {gap*1000:.2f} mm. Found {count} faults.')
    if count:
        raise RuntimeError('Inspect the reported brackets and suspension contacts.')


if __name__ == '__main__':
    main()
