"""Check motor parts against the radiator support, frame and body.

    blender --background --factory-startup --python-exit-code 1 --python Tools/EngineBayFit.py -- --idle mustang

Omit the model IDs to check the full fleet. HoodFit.py covers the moving hood.
WheelFit.py can check the same installed engines against the front wheels.
Pass --gear to include the steering, suspension and beam at both ride heights.
"""
from argparse import ArgumentParser
from collections import defaultdict
from pathlib import Path
import sys
from unittest.mock import patch

from mathutils.bvhtree import BVHTree

sys.path.insert(0, str(Path(__file__).resolve().parent))
from HoodFit import car, contact, install, mesh, mill, mm, Panel, placements, CoolantLine


class Solid(Panel):
    # Include inner liners, toe board insulation and rubber hoses.
    ignored = ()

    def __init__(self, name):
        super().__init__(name)
        self.materials = [name+'/'+material for material in self.materials]


def load_engines():
    names = ('Banks','Headers','HeadersR','Manifolds','ManifoldsR','Radiator','UpperHose','LowerHose',
             'Fan','Utilities','FirewallParts','Ignition','Leads','Plugs','FuelLine',
             'Crankcase','Flywheel','Rockers','TimingLid','DriveBelt','Manifold',
             'Air','AirChrome','Blower','DualQuads','WingNut','FourBarrel','SingleBarrel',
             'TwoBarrel','ThreeDeuces')
    engines = {}
    for layout in ('V8','Flathead','Six','Four'):
        with patch.object(mill, 'finish'):
            mill.build(layout)
        engines[layout] = {key:CoolantLine(key) if key.endswith('Hose') else Solid(key)
                           for key in names if key in mesh.data}
    return engines


def installed(engines, roll=0):
    scale, z, layouts = placements()
    for layout in layouts:
        for key, part, high in install(engines[layout], layout, scale, z, car.R('Z',roll), 0):
            yield layout+'/'+key, part


def add_gear(shell, gear):
    # The engine moves with the body when lowered. Raise the chassis in
    # engine space to sample both settings against the same installed parts.
    for name in ('Dampers','AntiRoll') + (('TruckBeam','TruckLeaves') if car.model=='f100' else ('Suspension','Springs')):
        part=gear[name]
        for d in (0,.0381):
            start=len(shell.points)
            for p in part.local:
                q=p+part.pivot
                shell.points.append(car.V((q.x*car.W/1.88, q.y*car.T/.7+d, q.z*car.B/2.8+(car.Zf+car.Zr)*.5)))
            shell.faces.extend(tuple(i+start for i in f) for f in part.faces)
            shell.materials.extend([name+('/lowered' if d else '/stock')]*len(part.faces))
    shell.tree=BVHTree.FromPolygons(shell.points,shell.faces)


def test(row, engines, rolls, gear=None):
    with patch.object(car, 'finish'):
        car.make_car(row)
    shell = Solid('Frame')
    for name in ('NoseBrace','Fenders','Cowl','Nose','ToeBoard','Apron','Cab','Body',
                 'Grille','Headlights','LampDoors','Bumper','Sills','Firewall'):
        if name in mesh.data:
            shell.include(name)
    shell.set_angle(0)
    if gear:
        add_gear(shell, gear)
    hits = defaultdict(list)
    for roll in rolls:
        for label, part in installed(engines,roll):
            for i,j in shell.tree.overlap(part.tree):
                x,y,d = contact(shell,i,part,j)
                hits[label, shell.materials[i]].append((x,y,car.Rr-car.Zf-d))
    for (part,panel),points in sorted(hits.items()):
        x,y,z = zip(*points)
        print(f'{car.model} {part} meets {panel} near |x| {mm(x)}, y {mm(y)}, '
              f'z from front axle {mm(z)} mm.', flush=True)
    return len(hits)


def main():
    parser = ArgumentParser()
    parser.add_argument('--idle', action='store_true')
    parser.add_argument('--gear', action='store_true')
    parser.add_argument('models', nargs='*')
    args = parser.parse_args(sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else [])
    rows = [row for row in car.records('vehicles') if not args.models or row[0] in args.models]
    unknown = set(args.models)-{row[0] for row in rows}
    if unknown:
        parser.error(f'Unknown model IDs {sorted(unknown)}')
    engines = load_engines()
    gear = None
    if args.gear:
        import running_gear
        with patch.object(running_gear, 'finish'):
            running_gear.running()
        gear = {key:Solid(key) for key in ('Dampers','AntiRoll','TruckBeam','TruckLeaves','Suspension','Springs')}
    rolls = (0, -.0048, .0048) if args.idle else (0,)
    count = sum(test(row, engines, rolls, gear) for row in rows)
    print(f'Checked {len(rows)} engine bays at {len(rolls)} angles. Found {count} contacts.', flush=True)
    if count:
        raise RuntimeError('Inspect the reported engine and body contacts.')


if __name__ == '__main__':
    main()
