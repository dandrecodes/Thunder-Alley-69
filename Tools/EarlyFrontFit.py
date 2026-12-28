"""Run with blender --background --factory-startup --python-exit-code 1 --python Tools/EarlyFrontFit.py"""
from math import atan2, degrees
from pathlib import Path
import sys
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from EarlyWindowFit import car, mesh, shell, sweep, Vector, BVHTree

# Approximate profile ranges from QA/Realism/ProfileReferences, in degrees
# from vertical. Measure the center, away from the F-100 windshield returns.
RAKE = {'pickup':(5,10), 'deuce':(14,20), 'deluxe':(27,32), 'willys':(27,33), 'f100':(22,28)}


def check(row):
    glass, seals, blades = {}, [], []

    def grid(mat, rows, hint=None, **kwargs):
        part = mesh.current
        if mat == 'Glass' and (part in ('DoorLeft','DoorRight') or
                               part == 'Windshield' and hint.z < 0):
            glass[part] = rows
        return mesh.grid(mat, rows, hint, **kwargs)

    def pipe(mat, path, radius, n=8, loop=False, **kwargs):
        if mat == 'Seal':
            if loop:
                seals.append((path, radius))
            elif mesh.current in ('Windshield','Cowl') and .005 < radius < .007:
                blades.append((path, radius))
        return mesh.pipe(mat, path, radius, n, loop, **kwargs)

    with patch.object(car,'finish'), patch.object(car,'grid',grid), patch.object(car,'pipe',pipe):
        car.make_car(row)

    if len(glass) != (1 if car.rod else 3):
        raise RuntimeError(f'{car.model} missing front glass')
    for part, pane in glass.items():
        # At the F-100 returns the outer glass faces sideways. Compare the
        # two triangle normals locally instead of projecting onto the front.
        for a,b in zip(pane, pane[1:]):
            for p,q,r,t in zip(a, a[1:], b[1:], b):
                if (q-p).cross(r-p).dot((r-p).cross(t-p)) <= 0:
                    raise RuntimeError(f'{car.model} {part} folds near {p}')
        edge = pane[0][:-1] + [r[-1] for r in pane[:-1]] + pane[-1][:0:-1] + [r[0] for r in pane[:0:-1]]
        # Every generated gasket is a closed tube sampled at the pane vertices.
        if not any(len(path)==len(edge) and all((p-q).length<radius for p,q in zip(path,edge))
                   for path,radius in seals):
            raise RuntimeError(f'{car.model} {part} missing or misaligned seal')
    pane = glass['Windshield']
    width = len(pane[0])
    delta = pane[-1][width//2] - pane[0][width//2]
    rake = degrees(atan2(delta.z, delta.y))
    lo,hi = RAKE[car.model]
    if not lo <= rake <= hi:
        raise RuntimeError(f'{car.model} windshield rake {rake:.1f} outside {lo} to {hi}')
    points = [p for r in pane for p in r]
    faces = [(i,i+1,i+1+width,i+width) for i in range(len(points)-width) if (i+1)%width]
    windshield = BVHTree.FromPolygons(points, faces)
    if len(blades) != (1 if car.rod else 2):
        raise RuntimeError(f'{car.model} missing wiper blades')
    for path,radius in blades:
        for p in path:
            distance = windshield.find_nearest(p)[3]
            if not radius-.003 <= distance <= radius+.0005:
                raise RuntimeError(f'{car.model} wiper center {distance*1000:.1f} mm off glass near {p}')

    # Include the joins to the upper rail and cowl. Keep the far side of
    # the cabin outside the ray length, including on the short roadsters.
    tree = shell()
    direction = Vector((0,-delta.z,delta.y)).normalized()
    up = delta.normalized()
    start = pane[0][width//2]-direction*.55-up*.007-car.X*.52
    sweep(tree, 'windshield', start, direction, car.X, up, 1041, int(delta.length*1000)+15, .79)
    if not car.rod:
        truck = car.model == 'f100'
        low = car.Belt+.027
        high = 1.815 if truck else car.H-.180
        front = car.Zf+.860 if truck else car.DA
        slope = 0 if truck else (car.SWt-front)/(high+.007-low)
        for side in (-1,1):
            start = Vector((side*1.2, low, front-.012))
            sweep(tree, f'front pillar {side}', start, -side*car.X, car.Z, car.Y+car.Z*slope,
                  112, int((high-low)*1000), 1)
            leading = max(front, car.SWt)
            start = Vector((side*1.2, high, leading))
            sweep(tree, f'header {side}', start, -side*car.X, car.Z, -car.Y,
                  int((car.DB-leading-.032)*1000), 45, 1)
    print(f'{car.model} passed, rake {rake:.1f} degrees from vertical, {len(glass)} panes, {len(blades)} blades',flush=True)


if __name__ == '__main__':
    rows = {row[0]:row for row in car.records('vehicles')}
    for model in RAKE:
        check(rows[model])
