"""Check exhaust routes and their joints in the assembled car.

Run from the game project root in Blender's background mode. Supply the
centerline samples exported by Godot. Use --rear-only to test just the
static geometry from the second clamp to the outlet without a sample file.

    godot --headless --path Game -- --models --collectors
    blender --background --factory-startup --python-exit-code 1 --python Tools/CollectorFit.py -- mustang

The samples use meters in car coordinates, including suspension drop. Both
the factory and lowered builds use the same gearbox, shaft and wheel
transforms as CarModel. The test writes no meshes or game data.
"""
from argparse import ArgumentParser
from collections import defaultdict
import json
from math import cos, isfinite, pi, sin
from pathlib import Path
import sys
from unittest.mock import patch

from mathutils import Vector
from mathutils.bvhtree import BVHTree

TOOLS = Path(__file__).resolve().parent
sys.path.insert(0, str(TOOLS))
from EngineBayFit import Solid, load_engines
from HoodFit import install, placements
from LuggageFit import place, track
from SeatFit import aim_shaft, gearbox
from TailFit import car, coachwork as mesh, mm
import running_gear


def components():
    with patch.object(running_gear, 'finish'):
        running_gear.running()
    gear = {name: Solid(name) for name in mesh.data}
    if not {'LeftHanger', 'RightHanger'}.issubset(gear):
        raise ValueError('The front exhaust hangers are missing from the running gear.')
    with patch.object(running_gear, 'finish'):
        running_gear.wheel()
    wheels = {}
    for front, width in ((True, 1), (True, 1.11), (False, 1), (False, 1.11), (False, 1.27)):
        wheel = Solid('Slick' if width > 1.11 else 'Rubber')
        for name in ('Steel', 'Mag', 'Drum'):
            wheel.include(name)
        if front:
            wheel.include('Disc')
        wheels[front, width] = wheel
    return gear, wheels


def body():
    # Keep the outer and inner panels, including tanks, toe boards and
    # the luggage floor. The two suspension heights share this mesh.
    shell = Solid('Frame')
    for key in ('Fenders', 'Sills', 'Cowl', 'Cab', 'Apron', 'ToeBoard',
                'Body', 'NoseBrace', 'Nose', 'Bumper', 'Firewall',
                'DoorLeft', 'DoorRight', 'Bed', 'Boot', 'Tail', 'Tank',
                'Seats', 'Bench', 'Interior', 'Trunk'):
        if key in mesh.data:
            shell.include(key)
    return shell


def scale_and_origin():
    return (Vector((car.W*.5/.94, car.T/.7, car.B/2.8)),
            Vector((0, 0, (car.Zf+car.Zr)*.5)))


def running_parts(gear):
    # Check each available bar kit and both suspension families.
    names = ['RearEnd', 'RearCover', 'Dampers', 'StockLinks', 'Traction', 'AntiRoll']
    names += ['TruckLeaves', 'TruckBeam'] if car.model == 'f100' else ['Suspension', 'Springs']
    scale, origin = scale_and_origin()
    for key in names:
        place(gear[key], scale, origin)
        yield key, gear[key]


def powertrain(gear, drop):
    # Attach every corner of the gearbox, pan and bellhousing to the engine.
    # Also check the service positions of the manual and automatic clutch parts.
    factor, mount = gearbox()
    mount.y -= drop
    for key in ('Transmission', 'Flywheel', 'DriveTabs', 'PressurePlate'):
        place(gear[key], (factor,)*3, mount)
        yield key, gear[key]
    turn = car.R('X', pi*.5)
    for key in ('StreetPlate', 'RacePlate', 'Converter'):
        part = gear[key]
        part.points = [mount + (turn @ p + Vector((0, .44, -.212)))*factor for p in part.local]
        part.tree = BVHTree.FromPolygons(part.points, part.faces)
        yield key, part
    shaft = gear['Driveline']
    yoke = mount + Vector((0, .44, .499))*factor
    aim_shaft(shaft, yoke, *scale_and_origin())
    yield 'Driveline', shaft


def first_shift():
    return .180 if car.year < 1935 else .150 if car.year < 1942 or car.model == 'tbird' else 0


def pipes(gear):
    # Match ExhaustFit.Fit, including the fixed through-body outlets.
    scale, origin = scale_and_origin()
    _, bend, setback, *reach = next(r for r in car.records('exhaust') if r[0] == car.model)
    joint, lip = 1.823, 2.545 if bend == 'Ports' else 2.493
    stock = origin.z + lip*scale.z
    end = car.Rr - int(setback)*.001 if reach else min(car.Rr - int(setback)*.001, stock)
    stretch = 1 + (end-stock)/((lip-joint)*scale.z)
    for side in ('Left', 'Right'):
        main = gear[side+'Pipe']
        place(main, scale, origin)
        yield side+'Pipe', main
        run = gear[side+('RunLow' if car.model == 'mustang' or car.make == 'Chevrolet' else 'Run')]
        place(run, scale, origin)
        yield side+'Run', run
        hanger = gear[side+'Hanger']
        place(hanger, scale, origin+Vector((0, 0, first_shift()*scale.z)))
        yield side+'Hanger', hanger
        tip = gear[side+bend]
        offset = origin + Vector((0, 0, (1-stretch)*joint*scale.z))
        place(tip, (scale.x, scale.y, scale.z*stretch), offset)
        yield side+bend, tip


def tire_positions(wheels):
    # As in WheelFit, include stock rubber, wide tires, rear slicks and
    # five front steering angles. Test the rim and brake behind each tire.
    radial = car.T/.70
    for (front, width), wheel in wheels.items():
        axle = car.Zf if front else car.Zr
        end = 'front' if front else 'rear'
        for side in (-1, 1):
            x = side*(track(front)-(width-1)*.06)
            for turn in ((0, .205, -.205, .41, -.41) if front else (0,)):
                a, b = cos(turn), sin(turn)
                wheel.points = [Vector((x+radial*(a*side*width*p.x+b*p.z),
                                        car.T*.5+radial*p.y,
                                        axle+radial*(a*p.z-b*side*width*p.x))) for p in wheel.local]
                wheel.tree = BVHTree.FromPolygons(wheel.points, wheel.faces)
                yield f'{end} wheel {width:g}x at {turn:g} rad', wheel


class Findings:
    def __init__(self):
        self.points = defaultdict(list)
        self.errors = set()

    def test(self, label, part, name, obstacle):
        for i, j in part.tree.overlap(obstacle.tree):
            face = part.faces[i]
            point = sum((part.points[k] for k in face), Vector()) / len(face)
            self.points[label, name, obstacle.materials[j]].append(point)

    def report(self):
        for (source, target, material), points in sorted(self.points.items()):
            x, y, z = zip(*points)
            print(f'{car.model} {source} meets {target} {material}. '
                  f'Approximate mm x {mm(x)}, y {mm(y)}, z {mm(z)}', flush=True)
        for error in sorted(self.errors):
            print(f'{car.model} {error}', flush=True)
        return len(self.points) + len(self.errors)


def read_records(path):
    if not path.is_file():
        raise FileNotFoundError(f'Run Godot with --models --collectors to create {path}.')
    samples = defaultdict(dict)
    for r in json.loads(path.read_text(encoding='utf-8-sig')):
        key = tuple(r[k] for k in ('layout', 'lowered', 'long', 'dual'))
        name = r['model']
        if key in samples[name]:
            raise ValueError(f'Duplicate exhaust sample for {name} {key}')
        if not r['runs'] or any(type(flag) is not bool for flag in key[1:]):
            raise ValueError(f'Invalid exhaust sample for {name} {key}')
        samples[name][key] = r['runs']
    return samples


class Run:
    """Rebuild Downpipes.cs in car space before Godot applies gear scale."""
    sides = 14

    def __init__(self, rings):
        if len(rings) < 2 or any(len(r) != 4 or r[3] <= 0 or not all(map(isfinite, r)) for r in rings):
            raise ValueError(f'Invalid pipe rings on {car.model}')
        self.centers = [Vector(r[:3]) for r in rings]
        self.radii = [r[3] for r in rings]
        self.points, self.faces = [], []
        n = self.sides
        across = car.X.copy()
        for i, p in enumerate(self.centers):
            tangent = (self.centers[min(i+1, len(rings)-1)]-self.centers[max(i-1, 0)]).normalized()
            across = (across-tangent*tangent.dot(across)).normalized()
            if tangent.length < .99 or across.length < .99:
                raise ValueError(f'Collapsed sweep at ring {i} on {car.model}')
            up = tangent.cross(across)
            for j in range(n):
                angle = 2*pi*j/n
                self.points.append(p+(across*cos(angle)+up*sin(angle))*self.radii[i])
                if i:
                    a, b = i*n+j, i*n+(j+1)%n
                    self.faces.extend(((a-n, a, b), (a-n, b, b-n)))
        self.tree = BVHTree.FromPolygons(self.points, self.faces, all_triangles=True)

    def distance(self, p):
        best = float('inf')
        for a, b in zip(self.centers, self.centers[1:]):
            delta = b-a
            if delta.length_squared:
                q = a+delta*car.clamp(delta.dot(p-a)/delta.length_squared)
                best = min(best, (q-p).length)
        return best

    def folded(self):
        for i, j in self.tree.overlap(self.tree):
            if i < j and set(self.faces[i]).isdisjoint(self.faces[j]):
                return self.faces[i][0]//self.sides
        return None


def joints(label, layout, scale, z, drop, long, dual, runs, fixed, motor, findings):
    # The steel mating face is 13 mm aft of the mill.py collector datum.
    # Check the first ring, the clamp centers and any branch into the main.
    inline = layout in ('Four', 'Six')
    x, y, end = (.437, .271, .631) if long and not inline else (.408, .288, .428)
    origin = Vector((0, -drop, z))
    for sign in ((1,) if inline else (-1, 1)):
        flange = origin+Vector((sign*x, y, end))*scale
        key = ('Headers' if long else 'Manifolds')+('R' if sign > 0 and not inline else '')
        if motor[key].tree.find_nearest(flange)[3] > .002:
            findings.errors.add(f'{label} cannot seat on {key} at {flange!s}')
        if not any((r.centers[0]-flange).length < .0005 and
                   abs(r.radii[0]-.033*scale) < .0005 for r in runs):
            findings.errors.add(f'{label} misses the flange at {flange!s}')
    factors, center = scale_and_origin()
    first = -.61+first_shift()
    for sign in ((-1, 1) if dual else (-1,)):
        for y, station in ((.271, first), (.248, -.32)):
            target = center+Vector((sign*.42, y, station))*factors
            if min(r.distance(target) for r in runs) > .002:
                findings.errors.add(f'{label} misses clamp at {target!s}')
        if not any((r.centers[-1]-target).length < .0005 for r in runs):
            findings.errors.add(f'{label} does not finish at the second clamp at {target!s}')
    if not inline and not dual:
        if not any(r.centers[0].x > 0 and r.tree.overlap(fixed['LeftRun'].tree) for r in runs):
            findings.errors.add(f'{label} has no cross-pipe join on the left')
    if inline and dual and (len(runs) != 2 or not runs[0].tree.overlap(runs[1].tree)):
        findings.errors.add(f'{label} has no branch on the inline manifold side')


def collectors(records, engines, is_low, obstacles, fixed, wheel_tests, findings):
    scale, z, layouts = placements()
    drop = .0381 if is_low else 0
    count = 0
    for layout in layouts:
        # Keep the installed engine and gearbox in car space. A manifold
        # and tubular headers are alternatives on the same engine.
        motor = {name: part for name, part, _ in install(
            engines[layout], layout, scale, z, car.R('Z', 0), -drop)}
        for long in (False, True):
            for dual in (False, True):
                key = (layout, is_low, long, dual)
                if key not in records:
                    raise ValueError(f'{car.model} lacks collector samples for {key}')
                label = ' '.join((layout, 'low' if is_low else 'stock',
                                  'headers' if long else 'cast', 'dual' if dual else 'single'))
                runs = [Run(r) for r in records[key]]
                count += 1
                joints(label, layout, scale, z, drop, long, dual, runs, fixed, motor, findings)
                for i, run in enumerate(runs):
                    source = f'{label} run {i+1}'
                    folded = run.folded()
                    if folded is not None:
                        findings.errors.add(f'{source} folds at ring {folded}')
                    for name, obstacle in obstacles.items():
                        findings.test(source, run, name, obstacle)
                    for name, obstacle in motor.items():
                        # The ring intentionally seats against the exposed
                        # collector. Check everything outside that attachment.
                        if name.startswith(('Manifolds', 'Headers')):
                            if name.startswith('Headers') != long:
                                continue
                            for a, b in run.tree.overlap(obstacle.tree):
                                if min(run.faces[a]) >= run.sides:
                                    findings.errors.add(f'{source} crosses {name} away from its flange')
                                    break
                        else:
                            findings.test(source, run, name, obstacle)
                    wheel_tests.append((source, run))
    return count


def check(row, records, gear, wheels, engines):
    with patch.object(car, 'finish'):
        car.make_car(row)
    findings = Findings()
    shell = body()
    chassis = dict(running_parts(gear))
    fixed = dict(pipes(gear))
    for key, part in fixed.items():
        for name, obstacle in chassis.items():
            findings.test(key, part, name, obstacle)
    wheel_tests = list(fixed.items())
    count = 0
    for is_low in (False, True):
        drop = .0381 if is_low else 0
        state = 'lowered' if is_low else 'stock'
        shell.points = [p+shell.pivot-Vector((0, drop, 0)) for p in shell.local]
        shell.tree = BVHTree.FromPolygons(shell.points, shell.faces)
        moving = dict(powertrain(gear, drop))
        moving['body'] = shell
        for key, part in fixed.items():
            for name, obstacle in moving.items():
                findings.test(f'{state} {key}', part, name, obstacle)
        if records is not None:
            count += collectors(records, engines, is_low, chassis | moving, fixed, wheel_tests, findings)
    for name, tire in tire_positions(wheels):
        for key, part in wheel_tests:
            findings.test(key, part, name, tire)
    return count, findings.report()


def main():
    parser = ArgumentParser()
    parser.add_argument('models', nargs='*')
    parser.add_argument('--input', type=Path, default=TOOLS.parent/'QA'/'Realism'/'Collectors.json')
    parser.add_argument('--rear-only', action='store_true')
    args = parser.parse_args(sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else [])
    rows = [row for row in car.records('vehicles') if not args.models or row[0] in args.models]
    unknown = set(args.models)-{row[0] for row in rows}
    if unknown:
        parser.error(f'Unknown model IDs {sorted(unknown)}')
    samples = None if args.rear_only else read_records(args.input)
    gear, wheels = components()
    engines = None if args.rear_only else load_engines()
    total = problems = 0
    for row in rows:
        records = None if samples is None else samples[row[0]]
        checks, issues = check(row, records, gear, wheels, engines)
        total += checks
        problems += issues
    print(f'Checked {len(rows)} cars at both ride heights and {total} front pipe configurations. '
          f'Found {problems} issues.', flush=True)
    if problems:
        raise RuntimeError('Inspect the reported exhaust contacts and open joints.')


if __name__ == '__main__':
    main()
