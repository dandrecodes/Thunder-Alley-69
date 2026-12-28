"""Test the game tires against the fenders, rocker panels and bed sides.

Run Blender from the project root, in background mode. For example,

    blender --background --factory-startup --python-exit-code 1 --python Tools/WheelFit.py -- --steer mustang

Omit model IDs to test every car. Use --steer to sample steering travel from
lock to lock as well as the straight position. This tests the car at rest
and with lowered springs. Add --engine to include installed engine components.
Use --suspension to check the running gear too, including the pickup leaf
packs. This test excludes suspension motion over bumps.
"""
from math import sin, cos
from pathlib import Path
import sys
from unittest.mock import patch

from mathutils import Vector
from mathutils.bvhtree import BVHTree
sys.path.insert(0, str(Path(__file__).resolve().parent))
from LuggageFit import track
from TailFit import Panel, car, coachwork
import running_gear


def test(row, tires, turns, engines, suspension):
    with patch.object(car, 'finish'):
        car.make_car(row)
    # Include flexible liners and the underside of the frame. Other tests
    # ignore flexible strips where a moving panel meets a weather seal.
    class Skin(Panel):
        ignored = ()

        def __init__(self, name):
            super().__init__(name)
            self.materials = [name+'/'+key for key in self.materials]

    skin = Skin('Fenders')
    for key in ('Bed','Sills','DoorLeft','DoorRight','FenderBadges','Cab','Hood',
                'Trunk','Tail','Boot','Nose','Apron','Frame','ToeBoard','Cowl','Tank','Body'):
        if key in coachwork.data:
            skin.include(key)
    skin.set_angle(0)
    if engines:
        from EngineBayFit import installed
        # Use the same meshes, offsets, layouts and accessory choices as the
        # fixed-body check. Build one acceleration structure per chassis.
        for label, part in installed(engines):
            n = len(skin.points)
            skin.materials.extend([label]*len(part.faces))
            skin.points.extend(part.points)
            skin.faces.extend(tuple(i+n for i in f) for f in part.faces)
        skin.tree = BVHTree.FromPolygons(skin.points, skin.faces)
    radial = car.T / .70
    fixed = None
    if suspension:
        truck = car.model == "f100"
        parts = ['Dampers','StockLinks','AntiRoll','Traction','RearEnd']
        parts += ['TruckBeam','TruckLeaves'] if truck else ['Suspension','Springs']
        verts, faces, names = [], [], []
        for key in parts:
            part = suspension[key]
            i = len(verts)
            for p in part.local:
                q = p + part.pivot
                verts.append(Vector((q.x * car.W / 1.88, q.y * radial,
                                     q.z * car.B / 2.80 + (car.Zf + car.Zr) * .5)))
            faces.extend(tuple(j+i for j in f) for f in part.faces)
            names.extend([key]*len(part.faces))
        fixed = BVHTree.FromPolygons(verts, faces)
    cases, bad = 0, {}
    for front, axle in [(True, car.Zf), (False, car.Zr)]:
        for width, tire in tires:
            if front and width > 1.11:
                continue
            for side in (-1, 1):
                x = side * (track(front) - (width - 1) * .06)
                for turn in (turns if front else (0,)):
                    a, b = cos(turn), sin(turn)
                    # Rotate the wheel around the steering axis at its center,
                    # after applying the selected tire width and diameter.
                    base = [Vector((x + radial*(a*side*width*p.x + b*p.z),
                                    car.T*.5 + radial*p.y,
                                    axle + radial*(a*p.z - b*side*width*p.x))) for p in tire.local]
                    for drop in (0, .0381):
                        cases += 1
                        if drop:
                            for p in base:
                                p.y += drop
                        tree = BVHTree.FromPolygons(base, tire.faces)
                        # The chassis ride height changes only the body and
                        # motor. Both wheels and suspension use the axle frame.
                        if fixed and not drop:
                            for i, j in fixed.overlap(tree):
                                tag = ('front' if front else 'rear', names[i])
                                ps = [base[k] for k in tire.faces[j]]
                                q = sum(ps, Vector()) / len(ps)
                                bad.setdefault(tag, []).append((width, drop, turn, abs(q.x), q.y, q.z - axle))
                        for i, j in skin.tree.overlap(tree):
                            tag = ('front' if front else 'rear', skin.materials[i])
                            ps = [base[k] for k in tire.faces[j]]
                            q = sum(ps, Vector()) / len(ps)
                            bad.setdefault(tag, []).append((width, drop, turn, abs(q.x), q.y, q.z - axle))
    for (end, mat), hits in bad.items():
        def span(j, m=1):
            vals = [round(p[j]*m, 3 if m==1 else 0) for p in hits]
            lo, hi = min(vals), max(vals)
            return f'{lo:g}' if lo==hi else f'{lo:g}..{hi:g}'
        print(f'{car.model} {end} {mat} | width {span(0)} drop {span(1,1000)} mm turn {span(2)} rad '
              f'| mm from axle x {span(3,1000)} y {span(4,1000)} z {span(5,1000)}', flush=True)
    return cases, bool(bad)


def main():
    flags = set(sys.argv[sys.argv.index('--')+1:]) if '--' in sys.argv else set()
    turns = (0, .205, -.205, .41, -.41) if '--steer' in flags else (0,)
    flags.discard('--steer')
    suspension = None
    if '--suspension' in flags:
        with patch.object(running_gear, 'finish'):
            running_gear.running()
        suspension = {key:Panel(key) for key in ('Dampers','StockLinks','AntiRoll','Traction',
                      'RearEnd','TruckBeam','TruckLeaves','Suspension','Springs')}
        flags.remove('--suspension')
    engines = None
    if '--engine' in flags:
        from EngineBayFit import load_engines
        engines = load_engines()
        flags.remove('--engine')
    rows = [r for r in car.records('vehicles') if not flags or r[0] in flags]
    missing = flags - {r[0] for r in rows}
    if missing:
        raise ValueError(f'Unknown car IDs {sorted(missing)}')
    with patch.object(running_gear, 'finish'):
        running_gear.wheel()
    stock = Panel('Rubber')
    tires = [(1,stock), (1.11,stock), (1.27,Panel('Slick'))]
    issues, count = [], 0
    for row in rows:
        cases, bad = test(row, tires, turns, engines, suspension)
        count += cases
        if bad:
            issues.append(row[0])
    print(f'Checked {count} tire positions on {len(rows)} cars.', flush=True)
    if issues:
        raise RuntimeError(f'Wheel contact on {", ".join(issues)}')


if __name__=='__main__':
    main()
