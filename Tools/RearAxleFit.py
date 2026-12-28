"""Check axle assembly, hub seating and service camera access to link bolts.

    blender --background --factory-startup --python-exit-code 1 --python Tools/RearAxleFit.py

Pass vehicle IDs after -- to select models. These checks stay in the axle
coordinate system. MountFit.py --liners checks the sprung body at both ride
heights. WheelFit.py --suspension checks the tires, and CollectorFit.py checks
the front and rear pipes.
"""

from collections import defaultdict
from math import cos, sin, tau
from pathlib import Path
import sys
from unittest.mock import patch

from mathutils import Vector
from mathutils.bvhtree import BVHTree

sys.path.insert(0, str(Path(__file__).resolve().parent))
from CollectorFit import scale_and_origin
from EngineBayFit import Solid
from LuggageFit import track
from PanelTrim import Part, islands
from TailFit import car, coachwork as mesh
import running_gear


def assembly():
    parts = defaultdict(list)
    primitive = mesh.primitive

    def collect(mat, vertices, faces, soft=True):
        key = mesh.current
        if key in ('Springs', 'Dampers', 'TruckLeaves', 'RearEnd', 'RearCover',
                   'Traction', 'StockLinks') and max(v[2] for v in vertices) > .40:
            parts[key].append(Part(mat, vertices, faces))
        primitive(mat, vertices, faces, soft)

    with patch.object(running_gear, 'finish'), patch.object(mesh, 'primitive', collect):
        running_gear.running()
    mounts = dict(mesh.pivots)
    running = {key: Solid(key) for key in parts}
    for key in ('AntiRoll', 'TruckBeam', 'Suspension', 'LeftPipe', 'RightPipe',
                'LeftRun', 'RightRun', 'LeftRunLow', 'RightRunLow'):
        running[key] = Solid(key)
    for obj in running.values():
        obj.set_angle(0)
    with patch.object(running_gear, 'finish'):
        running_gear.wheel()
    return parts, running, mounts, [Solid(k) for k in ('Drum', 'Steel', 'Mag')]


def connected(parts):
    errors = []
    # The anti-roll bar replaces the rear link kit with front hardware.
    for stack in ('Springs', 'TruckLeaves'):
        for option in ('StockLinks', 'Traction', 'AntiRoll'):
            active = ['RearEnd', 'RearCover', 'Dampers', stack]
            if option != 'AntiRoll':
                active.append(option)
            groups = list(islands([p for key in active for p in parts[key]]))
            if len(groups) != 1:
                labels = [sorted({p.group for p in group}) for group in groups]
                errors.append(f'{stack} with {option} separates into {labels}')
    # Bearing seats, saddles and brackets join the axle. The steel links
    # and the shock bodies must stay clear of each spring stack.
    for stack in ('Springs', 'TruckLeaves'):
        for key in ('StockLinks', 'Dampers'):
            if any(p.tree.overlap(q.tree) for p in parts[stack] for q in parts[key]):
                errors.append(f'{stack} intersects {key}')
    for key in ('StockLinks', 'Traction'):
        if any(p.tree.overlap(q.tree) for p in parts['Dampers'] for q in parts[key]):
            errors.append(f'Dampers intersect {key}')
    return errors


def cover_fit(running):
    # A flat cover can expose the middle of the axle casting even when
    # all ten bolts and the rim are seated. Sample the crown and flange.
    axis = Vector((0, 0, -1))
    for r in (0, .025, .050, .075, .100, .125):
        for j in range(20):
            t = j*tau/20
            origin = Vector((r*cos(t), .355+r*sin(t), 1.8))
            face = running['RearCover'].tree.ray_cast(origin, axis)[0]
            casting = running['RearEnd'].tree.ray_cast(origin, axis)[0]
            if face is None or (casting is not None and casting.z >= face.z):
                return [f'Axle casting breaks through the cover at radius {r*1000:g} mm']
    return []


def seats(wheels, running):
    # Place the rear wheels around the axle center in unscaled gear space.
    scale, _ = scale_and_origin()
    axle = running['RearEnd']
    errors = []
    spring = 'TruckLeaves' if car.model == 'f100' else 'Springs'
    for side in (-1, 1):
        for width in (1, 1.11, 1.27):
            radial = car.T / .70
            x = side * (track(False) - (width - 1)*.06)
            for wheel in wheels:
                points = [Vector(((x + p.x*side*radial*width)/scale.x, .35 + p.y,
                                  1.4 + p.z*radial/scale.z)) for p in wheel.local]
                rim = BVHTree.FromPolygons(points, wheel.faces)
                name = wheel.materials[0].split('/')[0]
                if name == 'Drum' and not rim.overlap(axle.tree):
                    errors.append(f'{car.model} side {side} {width}x axle misses drum')
                for key in ('Dampers', spring, 'Traction', 'StockLinks'):
                    if rim.overlap(running[key].tree):
                        errors.append(f'{car.model} side {side} {width}x {key} touches {name}')
    return errors


def wrench(running, mounts):
    # Garage uses a constant offset in car space, then aims at LinkBolt.
    # Cast the same ray in unscaled gear space. The first hit should be
    # within 6 mm of the service mark, and on the selected kit.
    scale, _ = scale_and_origin()
    errors = []
    for group, prefix in (('StockLinks', 'StockLink'), ('Traction', 'TractionLink'),
                          ('AntiRoll', 'AntiRollLink')):
        active = ['RearEnd', 'RearCover', 'Dampers', group, 'LeftPipe', 'RightPipe']
        active += [s+('RunLow' if car.model == 'mustang' or car.make == 'Chevrolet' else 'Run') for s in ('Left', 'Right')]
        active += ['TruckBeam', 'TruckLeaves'] if car.model == 'f100' else ['Suspension', 'Springs']
        for i in range(4):
            key = f'W_{prefix}{i}'
            target = mounts[key]
            if (i < 2) != (target.x < 0):
                errors.append(f'{car.model} {key} on wrong side')
            delta = Vector(((.047 if target.x < 0 else -.047)/scale.x,
                            -.665/scale.y, .169/scale.z))
            options = []
            for name in active:
                obj = running[name]
                point, _, face, distance = obj.tree.ray_cast(target + delta, -delta)
                if point is not None:
                    options.append((distance, name, obj.materials[face], point))
            if not options:
                errors.append(f'{car.model} {key} misses all suspension hardware')
                continue
            _, _, material, p = min(options, key=lambda hit: hit[0])
            gap = (p-target).length
            head = 'Alloy' if group == 'AntiRoll' else (
                'Iron' if group == 'Traction' and i % 2 == 0 else 'Nickel')
            if gap > .006 or material != f'{group}/{head}':
                errors.append(f'{car.model} {key} picks {material}, {gap*1000:.2f} mm from target')
    # The four differential markers share one camera centered on Carrier.
    cover = running['RearCover']
    offset = Vector((.032/scale.x, -.257/scale.y, .509/scale.z))
    camera = Vector((0, .354, 1.567)) + offset
    for i in range(4):
        key = f'W_Rear{i}'
        target = mounts[key]
        point, _, face, _ = cover.tree.ray_cast(camera, target-camera)
        if point is None:
            errors.append(f'{car.model} {key} misses the cover')
            continue
        gap = (point-target).length
        if gap > .008 or not cover.materials[face].endswith('/Iron'):
            errors.append(f'{car.model} {key} misses cover bolt by {gap*1000:.2f} mm')
    return errors


def main():
    ids = set(sys.argv[sys.argv.index('--')+1:]) if '--' in sys.argv else set()
    rows = [r for r in car.records('vehicles') if not ids or r[0] in ids]
    missing = ids - {r[0] for r in rows}
    if missing:
        raise ValueError(f'Unknown vehicle IDs {sorted(missing)}')
    parts, running, mounts, wheels = assembly()
    errors = connected(parts) + cover_fit(running)
    for row in rows:
        car.setup(row)
        errors.extend(seats(wheels, running))
        errors.extend(wrench(running, mounts))
    print(f'Checked 6 axle kits, {len(rows)*6} wheel fits and {len(rows)*16} bolt views.')
    if errors:
        for msg in errors[:20]:
            print(msg)
        raise RuntimeError(f'{len(errors)} rear axle findings')


if __name__ == '__main__':
    main()
