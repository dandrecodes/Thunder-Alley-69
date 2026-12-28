"""Check the prewar toe boards against the powertrain and service views.

Run from the project root. Omit the IDs to check all four cars. The script
works in Blender's background scene and writes no assets.

    blender --background --factory-startup --python-exit-code 1 --python Tools/ToeBoardFit.py -- willys
"""
from math import cos, pi, sin
from pathlib import Path
import sys
from unittest.mock import patch

from mathutils import Vector
from mathutils.bvhtree import BVHTree

sys.path.insert(0, str(Path(__file__).resolve().parent))
from TailFit import Panel, car, coachwork, exhaust
from HoodFit import install, placements
from SeatFit import gearbox, underbody
from LuggageFit import overlaps, place
import mill


def toe_board(row):
    # Isolate the toe board before Blender combines it with the frame.
    build = car.early_toeboard

    def capture(floor):
        with coachwork.group('ToeBoard'):
            build(floor)

    car.clear()
    car.setup(row)
    with patch.object(car, 'early_toeboard', capture):
        car.classic_body()
    board = Panel('ToeBoard')
    board.set_angle(0)
    frame = Panel('Frame')
    frame.set_angle(0)
    if not board.tree.overlap(frame.tree):
        raise ValueError(f'{car.model} toe board is detached from the floor')
    return board


def rear_parts(layout):
    # Only parts extending behind the engine block can reach the tunnel.
    with patch.object(mill, 'finish'):
        mill.build(layout)
    parts = {name: Panel(name) for name in coachwork.data}
    return {name: part for name, part in parts.items() if max(p.z for p in part.local) > .32}


def engine_fit(board, engines):
    scale, z, layouts = placements()
    count = 0
    for layout in layouts:
        for roll in (0, -.0048, .0048):
            tilt = car.R('Z', roll)
            for name, part, _ in install(engines[layout], layout, scale, z, tilt, 0):
                count += overlaps(board, part, f'{layout} {name} at {roll:g} rad', 'toe board')
    return count


def clutch_fit(board, gear):
    scale, mount = gearbox()
    count = 0
    for key in ('Flywheel', 'DriveTabs', 'PressurePlate'):
        place(gear[key], (scale,)*3, mount)
        count += overlaps(board, gear[key], key, 'toe board')
    # The loose clutch and converter have their shaft along Y. Match
    # ServicePoints.AttachDriveline when checking their installed positions.
    turn = car.R('X', pi*.5)
    center = Vector((0, .44, -.212))
    for key in ('StreetPlate', 'RacePlate', 'Converter'):
        part = gear[key]
        part.points = [mount + (turn @ p + center)*scale for p in part.local]
        part.tree = BVHTree.FromPolygons(part.points, part.faces)
        count += overlaps(board, part, key, 'toe board')
    return count


def service_views(board, marks):
    # Mirror the gearbox cameras in Garage.cs. The garage lift translates
    # both camera and car equally, so test each ray in body coordinates.
    scale, mount = gearbox()
    flywheel = mount + Vector((0, .44, -.178))*scale
    case = mount + Vector((0, .281, .121))*scale

    def blocked(name, eye, target):
        # Check the center and twelve points around the tool socket.
        axis = (target-eye).normalized()
        u = axis.cross(car.Y).normalized()
        v = axis.cross(u).normalized()
        ring = [target + (u*cos(i*pi/6)+v*sin(i*pi/6))*.012*scale for i in range(12)]
        for point in [target, *ring]:
            ray = point-eye
            if board.tree.ray_cast(eye, ray.normalized(), ray.length)[0] is not None:
                print(f'{car.model} toe board blocks the view of {name}')
                return 1
        return 0

    count = blocked('gearbox', case+Vector((-.298, -.982, .727)), case)
    count += blocked('case', case+Vector((-.227, -.86, .744))*scale, case)
    for i in range(6):
        for group in ('Bell', 'Pressure', 'Converter'):
            key = f'{group}{i}'
            target = mount + marks[key]*scale
            if group == 'Bell':
                direction = (target-flywheel).normalized()
                eye = target + (Vector((0, 0, .142)) + direction*.006)*scale
            elif group == 'Pressure':
                eye = flywheel + Vector((-.036, -.158, .545))*scale
            else:
                eye = flywheel + Vector((.002, -.021, .611))*scale
            count += blocked(key, eye, target)
    return count


def main():
    ids = set(sys.argv[sys.argv.index('--')+1:]) if '--' in sys.argv else set()
    rows = [row for row in car.records('vehicles') if int(row[1]) < 1942
            and (not ids or row[0] in ids)]
    missing = ids - {row[0] for row in rows}
    if missing:
        raise ValueError(f'Unknown or unsupported model IDs {sorted(missing)}')
    pipes = exhaust()
    gear = {name: Panel(name) for name in (
        'Driveline', 'Transmission', 'RearEnd', 'RearCover', 'Suspension', 'Springs',
        'StockLinks', 'Traction', 'AntiRoll', 'Dampers', 'Flywheel', 'DriveTabs',
        'PressurePlate', 'StreetPlate', 'RacePlate', 'Converter')}
    marks = {k[2:]: p.copy() for k, p in coachwork.pivots.items() if k.startswith('W_')}
    engines = {name: rear_parts(name) for name in ('Four', 'Flathead', 'V8')}
    count = 0
    for row in rows:
        board = toe_board(row)
        count += underbody(board, pipes, gear, label='toe board')
        count += engine_fit(board, engines) + clutch_fit(board, gear)
        count += service_views(board, marks)
    print(f'Checked {len(rows)} toe boards at two ride heights and three engine angles. '
          f'Tested {len(rows)*20} gearbox service views. Found {count} issues.')
    if count:
        raise RuntimeError('Inspect the reported toe board issues.')


if __name__ == '__main__':
    main()

