"""Check the luggage well against the opening lid and fitted running gear.

Run from the project root. Omit model IDs to check every luggage well.

    blender --background --factory-startup --python-exit-code 1 --python Tools/LuggageFit.py -- mustang

Pass --surround after the separator to check the lid against the fenders,
cowl, rear glass and roof. This also checks the luggage well against the
fixed chassis and tank. The check builds meshes in memory and saves no assets.
"""
from pathlib import Path
import sys
from unittest.mock import patch

from mathutils import Vector
from mathutils.bvhtree import BVHTree

sys.path.insert(0, str(Path(__file__).resolve().parent))
from TailFit import Panel, STEPS, car, contact, exhaust, mm, pipe_contacts
import running_gear


def components():
    # exhaust() builds the entire running gear mesh once. Keep the axle,
    # cover, suspension and both the standard and lowered exhaust outlets.
    pipes = exhaust()
    chassis = {name: Panel(name) for name in (
        'RearEnd', 'RearCover', 'Suspension', 'Dampers', 'Springs', 'StockLinks', 'Traction')}
    with patch.object(running_gear, 'finish'):
        running_gear.wheel()
    return chassis, pipes, Panel('Rubber'), Panel('Slick')


def track(front=False):
    # Match the wheel centers in CarModel.cs.
    # On early cars, hw describes the body between the separate fenders.
    half = car.W * .5
    return {
        '210': .737 if front else .745, 'mustang': .711, 'falcon': .708,
        'ranchero': .708, 'charger': .758, 'f100': .762 if front else .757,
        'tbird': .746 if front else .688, 'merc': half-(.181 if front else .238),
        'old88': half-(.181 if front else .238)
    }.get(car.model, half-(.174 if car.year<1965 else .158))


def overlaps(well, part, name, label='luggage well'):
    hits = well.tree.overlap(part.tree)
    if not hits:
        return 0
    x,y,z = zip(*(contact(well,i,part,j) for i,j in hits))
    surfaces = sorted({well.materials[i] for i,j in hits})
    print(f'{car.model} {label} {surfaces} touches {name}. '
          f'Approximate mm |x| {mm(x)}, y {mm(y)}, Rr-z {mm(z)}', flush=True)
    return 1


def place(part, scale, offset):
    part.points = [Vector((p.x*scale[0]+offset[0], p.y*scale[1]+offset[1],
                           p.z*scale[2]+offset[2])) for p in part.local]
    part.tree = BVHTree.FromPolygons(part.points, part.faces)


def check(row, chassis, pipes, stock, slick, surround):
    car.clear()
    car.setup(row)
    if car.early:
        car.classic_body()
    else:
        car.decks()
        car.back()
    well, lid = Panel('Boot'), Panel('Trunk')
    well.set_angle(0)
    issues = 0
    fixed = {'luggage well': well}
    if surround:
        panels = ['Cowl', 'Windshield', 'Fenders']
        if not car.open_top:
            panels.append('Top')
        if car.early:
            panels.append('Cab')
        else:
            car.frame()
            car.greenhouse()
            for side in (-1,1):
                car.flank(side)
        for name in panels:
            fixed[name] = Panel(name)
            fixed[name].set_angle(0)
        for name in ('Frame','Tank'):
            part = Panel(name)
            part.set_angle(0)
            issues += overlaps(well, part, name)
    for step in STEPS:
        lid.set_angle(-.956*step)
        for label, panel in fixed.items():
            issues += overlaps(panel, lid, f'lid at {step:.1%}', label)

    # Share TailFit's stretch at the joint between the pipe and outlet.
    issues += int(bool(pipe_contacts(well, pipes, 'luggage well')))
    radial = car.T/.7
    for drop in (0, .0381):
        for name, part in chassis.items():
            # The body moves down when the car has lowered springs. In the
            # body frame, that moves the running gear up by the same amount.
            place(part, (car.W*.5/.94,radial,car.B/2.80), (0,drop,(car.Zr+car.Zf)/2))
            issues += overlaps(well, part, f'{name} at {drop*1000:.1f} mm drop')
        for tire, width in ((stock,1), (stock,1.11), (slick,1.27)):
            for side in (-1,1):
                x = side*(track()-(width-1)*.06)
                place(tire, (side*width*radial,radial,radial), (x,car.T/2+drop,car.Zr))
                issues += overlaps(well, tire, f'{width:g}x tire at {drop*1000:.1f} mm drop')
    return issues


def main():
    ids = set(sys.argv[sys.argv.index('--')+1:]) if '--' in sys.argv else set()
    # Pickups, utilities, wagons and the van have a bed or a load deck.
    supported = {r[0] for r in car.records('vehicles')} - {
        'pickup','f100','ranchero','elcamino','tempest','f85','delivery'}
    surround = '--surround' in ids
    ids.discard('--surround')
    selected = ids or supported
    rows = [r for r in car.records('vehicles') if r[0] in selected & supported]
    unknown = selected - {r[0] for r in rows}
    if unknown:
        raise ValueError(f'Unknown or unsupported model IDs {sorted(unknown)}')
    pieces = components()
    count = sum(check(row, *pieces, surround=surround) for row in rows)
    print(f'Checked {len(rows)} luggage wells at {len(STEPS)} lid positions, '
          f'two ride heights and three rear tire widths. Found {count} contacts.')
    if surround:
        print('Included fenders, cowl, rear glass, roof, frame and tank.')
    if count:
        raise RuntimeError('Inspect the reported luggage well contacts.')


if __name__ == '__main__':
    main()
