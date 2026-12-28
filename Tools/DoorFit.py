"""Check both doors, fixed brightwork and optional stripes without exporting.

From the project root, run Blender in background mode. Append model IDs
after -- to check a subset, or omit them to check every car.

    blender --background --factory-startup --python-exit-code 1 --python Tools/DoorFit.py -- mustang
"""

from collections import defaultdict
from math import ceil
from pathlib import Path
import sys
from unittest.mock import patch

import bpy
from mathutils import Matrix, Vector
from mathutils.bvhtree import BVHTree

if not bpy.app.background:
    raise RuntimeError("DoorFit clears the scene. Use Blender in background mode.")

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "Art" / "Blender"))
import automobiles as car
import coachwork as mesh

# Catch the close passes at both jambs as the door unlatches. The final
# angle is the same 1.14 radians that CarModel.Pose uses in the garage.
STEPS = (0, .002, .006, .012, .018, .025, .035, .046, .058, .072, .085,
         *car.rng(.10, 1, 30))
METALS = set("Polish Nickel Alloy Chrome Stainless Satin Gold Decal Brass".split())
# The seals compress against the door. Limit this test to solid body panels,
# exterior hardware and graphics. Test glass channels by their metal frames.
SOFT = set("Shadow Seal Weave Cabin Glass Tyre".split())


def below(name, ancestor):
    node = mesh.nodes[name]
    while node:
        if node.name == ancestor:
            return True
        node = node.parent
    return False


class Surface:
    def __init__(self, names, side, pivot, fixed=False):
        self.vertices, self.faces, self.labels = [], [], []
        for name in names:
            verts, polys, _, materials, index = mesh.data[name]
            tags = list(index)
            origin = mesh.pivots[name]
            vv = [Vector((x,z,-y)) + origin for x,y,z in verts]
            offset = len(self.vertices)
            if fixed:
                near = [v.x*side > car.W*.5-.46 and
                        pivot.z-.32 <= v.z <= max(car.DB+.3, pivot.z+1.70) and v.y>.14
                        for v in vv]
            for face, mid in zip(polys, materials):
                tag = tags[mid]
                if tag in SOFT or fixed and not any(near[i] for i in face):
                    continue
                self.faces.append(tuple(offset+i for i in face))
                self.labels.append((name,tag))
            self.vertices.extend(vv)
        if not self.faces:
            raise ValueError(f"Missing surfaces on {car.model}")

    def tree(self, points=None):
        return BVHTree.FromPolygons(self.vertices if points is None else points, self.faces)

    def bounds(self, points, i):
        return [(min(u), max(u)) for u in zip(*(points[k] for k in self.faces[i]))]


def over_skin(fixed, moving, s):
    # A piece of fixed trim can float above a closed door and miss a direct
    # triangle intersection. Check its projection onto the outside of the
    # moving skin as well. Sample long edges even when neither end is on it.
    paint = [f for f, (_, mat) in zip(moving.faces, moving.labels) if mat == 'Paint']
    if not paint:
        raise ValueError(f"Missing painted door on {car.model}")
    tree = BVHTree.FromPolygons(moving.vertices, paint)
    outward = Vector((s,0,0))
    reports = {}
    checked = set()
    for face, label in zip(fixed.faces, fixed.labels):
        if label[1] not in METALS or label in reports:
            continue
        for i, j in zip(face,face[1:]+face[:1]):
            edge = min(i,j),max(i,j)
            if edge in checked:
                continue
            checked.add(edge)
            a,b = fixed.vertices[i],fixed.vertices[j]
            if max(a.x*s,b.x*s) < car.W*.5-.232:
                continue
            n = max(1,ceil((a-b).length/.028))
            for k in range(n+1):
                p = a.lerp(b,k/n)
                target, normal, _, dist = tree.ray_cast(p+outward*.0015,-outward,.046)
                if target is not None and normal.x*s>.45 and dist>.0001:
                    reports[label] = tuple(round(x*1000) for x in target)
                    break
    return reports


def check(side):
    which = 'Left' if side<0 else 'Right'
    name = 'Door'+which
    pivot = mesh.pivots[name]
    moving = Surface([n for n in mesh.data if below(n,name)],side,pivot)
    if 'Stripe'+which+'Door' in mesh.data and not below('Stripe'+which+'Door',name):
        raise ValueError(f"{car.model} {name} stripe does not move with its door")
    fixed_names = ('Body','Fenders','Sills','Top','Cab','Cowl','CabRoof','Windshield',
                   'Bed','Apron','Hood','HoodSkin','BlowerHood','BlowerCowl','HoodDetails',
                   'FenderBadges','Dashboard','Frame','Stripe'+which+'Body')
    fixed = Surface([n for n in fixed_names if n in mesh.data],side,pivot,True)
    overhangs = over_skin(fixed, moving, side)
    for (piece, material), location in overhangs.items():
        print(f'{car.model} {piece}/{material} extends over {name} near mm {location}',flush=True)
    tree = fixed.tree()
    start = Matrix.Translation(pivot)
    hits = defaultdict(list)
    for t in STEPS:
        motion = start @ Matrix.Rotation(side*1.14*t,4,'Y') @ start.inverted()
        points = [motion @ p for p in moving.vertices]
        for i,j in tree.overlap(moving.tree(points)):
            label = fixed.labels[i],moving.labels[j]
            if hits[label] and hits[label][-1][0] == t:
                continue
            bounds = zip(fixed.bounds(fixed.vertices,i), moving.bounds(points,j))
            where = tuple(round((max(a,c)+min(b,d))*500) for (a,b),(c,d) in bounds)
            hits[label].append((t,where))
    for ((a,b),(c,d)), poses in sorted(hits.items()):
        print(f'{car.model} {a}/{b} touches {c}/{d} at {poses[0][0]:.1%}..{poses[-1][0]:.1%}'
              f' near mm {poses[0][1]}',flush=True)
    return bool(hits or overhangs)


def main():
    ids = set(sys.argv[sys.argv.index('--')+1:]) if '--' in sys.argv else set()
    rows = [r for r in car.records("vehicles") if not ids or r[0] in ids]
    missing = ids - {r[0] for r in rows}
    if missing:
        raise ValueError(f'Unknown models {sorted(missing)}')
    failures = []
    with patch.object(car, "finish"):
        for row in rows:
            car.make_car(row)
            failed = [check(side) for side in (-1,1)]
            if any(failed):
                failures.append(row[0])
    print(f'Checked {len(rows)*2} doors at {len(STEPS)} positions each and projected fixed trim onto each door.',flush=True)
    if failures:
        raise RuntimeError(f'Door findings on {", ".join(failures)}')


if __name__ == '__main__':
    main()

