"""Check seats, shelves, cargo floors, pedals and floor shifters in Blender.

From the project root, omit the IDs to check every car. Pass --sweep to
move each door through all the positions that DoorFit samples.

    blender --background --factory-startup --python-exit-code 1 --python Tools/SeatFit.py -- --sweep mustang

This check clears Blender's scene. It writes no assets or game data.
"""
from functools import partial
from itertools import combinations
from pathlib import Path
import sys
from unittest.mock import patch

from mathutils import Matrix, Vector
from mathutils.bvhtree import BVHTree

sys.path.insert(0, str(Path(__file__).resolve().parent))
from TailFit import Panel, car, coachwork, exhaust, pipe_contacts
from DoorFit import STEPS, below
from LuggageFit import overlaps, place


def assemble(row):
    # The game batches these surfaces in one Seats mesh. Separate them
    # here so a shelf crossing a rear backrest also fails the check.
    names = ('FrontSeats', 'RearSeats', 'ParcelShelf')
    def control(group, generate):
        with coachwork.group(group):
            generate()

    with (patch.object(car, 'finish'),
          patch.object(car, 'seats', partial(car.seats, *names)),
          patch.object(car, 'foot_controls', partial(control, 'Pedals', car.foot_controls)),
          patch.object(car, 'floor_shifter', partial(control, 'Shifter', car.floor_shifter))):
        car.make_car(row)
    parts = {name: Panel(name) for name in names if name in coachwork.data}
    for part in parts.values():
        part.set_angle(0)
    found = sum(overlaps(parts[a], parts[b], b, a) for a, b in combinations(parts, 2))
    seats = parts['FrontSeats']
    for name in names[1:]:
        if name in parts:
            seats.include(name)
    seats.set_angle(0)
    return seats, found


def cabin(seats, steps):
    found = 0
    for name in ('Frame', 'Tank', 'Cab', 'Boot', 'Body', 'Sills', 'Fenders', 'Dashboard',
                 'Column', 'Steering', 'Cowl', 'CabRoof', 'Top', 'Windshield',
                 'Trunk', 'Tail', 'Bed'):
        if name not in coachwork.data:
            continue
        part = Panel(name)
        part.set_angle(0)
        found += overlaps(seats, part, name, 'seats')
    for name, side in [('DoorLeft', -1), ('DoorRight', 1)]:
        door = Panel(name)
        for child in coachwork.data:
            if child != name and below(child, name):
                door.include(child)
        for t in steps:
            rotation = Matrix.Rotation(side*1.14*t, 3, 'Y')
            door.points = [rotation @ p + door.pivot for p in door.local]
            door.tree = BVHTree.FromPolygons(door.points, door.faces)
            if overlaps(seats, door, f'{name} at {t:.1%}', 'seats'):
                found += 1
                break
    return found


def controls(seats):
    # Separate the controls from the dash to detect a shaft entering the
    # pedals or the bottom of a lever passing through the gearbox tunnel.
    found = 0
    names = ('Pedals',) if car.column_shift() else ('Pedals', 'Shifter')
    for name in names:
        part = Panel(name)
        part.set_angle(0)
        found += overlaps(part, seats, 'seats', name)
        anchor = 'Dashboard' if name == 'Pedals' else 'Frame'
        for key in ('Steering', 'Column', 'Dashboard', 'Frame'):
            fixed = Panel(key)
            fixed.set_angle(0)
            if key != anchor:
                found += overlaps(part, fixed, key, name)
            elif not fixed.tree.overlap(part.tree):
                print(f'{car.model} {name} detached from {key}')
                found += 1
    for name in names:
        seats.include(name)
    seats.set_angle(0)
    return found


def gearbox():
    # Mirror CarModel's engine mounts. The gearbox follows the engine,
    # even when the car sits lower on its springs.
    scale = min(.985, car.W*.5/.863, (coachwork.pivots['Hood'].y+.031-.018)/1.02)
    if car.year < 1942:
        scale *= .785 if car.year < 1935 else .909
    z = max(car.Zf, car.F+.795*scale)
    if car.model == 'f100':
        z = car.Zf+.072
    elif car.year < 1942:
        z = max(car.Zf+.16, car.F+.657*scale+.344)
    return scale, Vector((0, 0, z+.582*scale))


def aim_shaft(shaft, yoke, scale, origin):
    # ServicePoints.AttachDriveline aims the slip yoke at the differential
    # in running gear coordinates. Then the game scales that entire assembly.
    start = Vector(d/s for d, s in zip(yoke-origin, scale))
    span = Vector((0, .354, 1.398))-start
    x = Vector((1, 0, 0))
    axes = Matrix((x, span.normalized().cross(x), span/.92)).transposed()
    pivot = start-axes @ Vector((0, .402, .485))
    shaft.points = [(pivot+axes @ p)*scale+origin for p in shaft.local]
    shaft.tree = BVHTree.FromPolygons(shaft.points, shaft.faces)


def underbody(surface, pipes, gear, label='seats'):
    found = int(bool(pipe_contacts(surface, pipes, label)))
    factor, mount = gearbox()
    case = gear['Transmission']
    place(case, (factor,)*3, mount)
    found += overlaps(surface, case, 'transmission', label)
    yoke = mount+Vector((0, .44, .499))*factor
    suspension = ('TruckLeaves', 'TruckBeam') if car.model == 'f100' else ('Suspension', 'Springs')
    suspension += ('StockLinks', 'Traction', 'AntiRoll', 'Dampers')
    scale = Vector((car.W*.5/.94, car.T/.7, car.B/2.8))
    for drop in (0, .0381):
        origin = Vector((0, drop, (car.Zf+car.Zr)*.5))
        for name in ('Driveline', 'RearEnd', 'RearCover', *suspension):
            part = gear[name]
            if name == 'Driveline':
                aim_shaft(part, yoke, scale, origin)
            else:
                place(part, scale, origin)
            found += overlaps(surface, part, f'{name} at {drop*1000:.1f} mm drop', label)
    return found


def main():
    args = set(sys.argv[sys.argv.index('--')+1:]) if '--' in sys.argv else set()
    steps = STEPS if '--sweep' in args else (0,)
    args.discard('--sweep')
    rows = [r for r in car.records('vehicles') if not args or r[0] in args]
    missing = args - {r[0] for r in rows}
    if missing:
        raise ValueError(f'Unknown models {sorted(missing)}')
    # exhaust() builds the running gear once, before any car clears the scene.
    pipes = exhaust()
    gear = {name: Panel(name) for name in (
        'Driveline', 'Transmission', 'RearEnd', 'RearCover', 'Suspension', 'Springs',
        'StockLinks', 'Traction', 'AntiRoll', 'Dampers', 'TruckLeaves', 'TruckBeam')}
    count = 0
    for row in rows:
        seats, found = assemble(row)
        count += found + cabin(seats, steps)
        count += controls(seats)
        count += underbody(seats, pipes, gear, 'seats and controls')
        if car.model in ('delivery', 'tempest', 'f85'):
            floor = Panel('Boot')
            floor.set_angle(0)
            count += underbody(floor, pipes, gear, 'cargo floor')
    print(f'Checked {len(rows)} cabins at two ride heights and '
          f'{len(steps)} positions per door. Found {count} contacts.')
    if count:
        raise RuntimeError('Inspect the reported seat and shelf contacts.')


if __name__ == '__main__':
    main()
