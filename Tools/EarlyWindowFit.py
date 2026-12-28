"""Check the prewar coupes and F-100 in Blender background mode without exporting.

    blender --background --factory-startup --python-exit-code 1 --python Tools/EarlyWindowFit.py
"""
from pathlib import Path
import sys
from unittest.mock import patch

import bpy
from mathutils import Vector
from mathutils.bvhtree import BVHTree

if not bpy.app.background:
    raise RuntimeError("EarlyWindowFit clears the scene. Use Blender in background mode.")

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "Art" / "Blender"))
import automobiles as car
import coachwork as mesh


def checked_grid(mat, rows, hint=None, soft=True, loop=False, cycle=False):
    # A folded corner can double back over another face and still pass the
    # ray test. Check the sign of both projected triangles in each quad.
    rear = mesh.current in ('Top', 'CabRoof') or (
        mesh.current == 'Windshield' and hint is not None and hint.z > 0)
    if rear and mat in ('Glass', 'Roof') and hint is not None:
        signs = set()
        for a,b in zip(rows, rows[1:]):
            for j in range(len(a) if loop else len(a)-1):
                k = (j+1) % len(a)
                p,q,r,t = a[j],a[k],b[k],b[j]
                for normal in ((q-p).cross(r-p), (r-p).cross(t-p)):
                    area = normal.dot(hint)
                    if abs(area) > 1e-9:
                        signs.add(area > 0)
                    if len(signs) > 1:
                        raise RuntimeError(f"{car.model} folded {mesh.current}/{mat} near {p}")
    return mesh.grid(mat, rows, hint, soft, loop, cycle)


def shell():
    # Exclude seats and interior fittings that could conceal daylight gaps.
    points, faces = [], []
    for part in ('Top', 'CabRoof', 'Cab', 'DoorLeft', 'DoorRight', 'Windshield', 'Tail', 'Cowl'):
        if part not in mesh.data:
            continue
        vertices, polygons, *_ = mesh.data[part]
        start = len(points)
        points.extend(Vector((x,z,-y)) + mesh.pivots[part] for x,y,z in vertices)
        faces.extend(tuple(start+i for i in face) for face in polygons)
    return BVHTree.FromPolygons(points, faces)


def sweep(tree, name, start, direction, across, down, width, height, depth):
    # Sample every millimetre. Stop before the far side can mask a hole.
    missing = 0
    for j in range(height):
        row = start + down*(j*.001)
        for i in range(width):
            point = row + across*(i*.001)
            if tree.ray_cast(point, direction, depth)[0] is None:
                if not missing:
                    first = tuple(round(1000*x) for x in point)
                missing += 1
    if missing:
        raise RuntimeError(f"{car.model} {name} missed {missing} rays, first origin in mm {first}")


def check():
    tree = shell()
    truck = car.model == 'f100'
    # Cover the rear sash joint on both doors, including the Deluxe quarter glass.
    low = car.Belt + .027
    high = 1.817 if truck else car.H - .177
    for side in (-1, 1):
        start = Vector((side*1.2, low, car.DB-.115))
        sweep(tree, f"jamb {side}", start, -side*car.X, car.Z, car.Y,
              590 if car.model == 'deluxe' else 135, int((high-low)*1000)+1, 1)
    # The truck window is upright. Look down the coupe roof slope at both panes.
    direction = -car.Z if truck else Vector((0,-.625,-.781)).normalized()
    down = Vector((0,direction.z,-direction.y))
    start = Vector((-.675,1.819,car.Rear)) if truck else Vector((-.510,car.H,car.DB))
    sweep(tree, "rear glass", start-direction+down*.005, direction, car.X, down,
          1351 if truck else 1021, 465 if truck else 920, 1.53)
    print(f"{car.model} rear glass and both jambs passed at 1 mm spacing", flush=True)


if __name__ == '__main__':
    remaining = {'deluxe', 'willys', 'f100'}
    with patch.object(car, "finish"), patch.object(car, "grid", checked_grid):
        for row in car.records("vehicles"):
            if row[0] in remaining:
                car.make_car(row)
                check()
                remaining.remove(row[0])
    if remaining:
        raise RuntimeError(f"Missing models {sorted(remaining)}")
