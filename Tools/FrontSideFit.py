"""Sweep both closed front side windows, including vent glass and its divider.

Run Blender in background mode with --python Tools/FrontSideFit.py.
Pass optional car IDs after --. EarlyFrontFit covers the five early cars.
"""
from pathlib import Path
import sys
from unittest.mock import patch
import bpy
from mathutils.bvhtree import BVHTree

if not bpy.app.background:
    raise RuntimeError('FrontSideFit clears the scene. Run it in background mode.')

sys.path.insert(0,str(Path(__file__).resolve().parents[1]/'Art'/'Blender'))
import automobiles as car
import coachwork as mesh


def check(row):
    mesh.clear()
    car.setup(row)
    verts,faces=[],[]
    panes = {'DoorLeft':[], 'DoorRight':[]}
    def capture(mat,points,polys,soft=True):
        if mesh.current in panes and mat=='Glass':
            # Mesh.grid emits the sill first, then successive horizontal rows.
            cols = max(polys[0])-1
            panes[mesh.current].append([points[i:i+cols] for i in range(0,len(points),cols)])
        elif mat in ('Roof','Seal','Chrome','Nickel','Paint','Polish'):
            offset=len(verts)
            verts.extend(points)
            faces.extend(tuple(offset+i for i in face) for face in polys)
    with patch.object(mesh,'primitive',capture):
        car.greenhouse()
    trim=BVHTree.FromPolygons(verts,faces)
    misses={}
    count=0
    for sign,door in ((-1,'DoorLeft'),(1,'DoorRight')):
        out=car.X*sign
        def sweep(path,axis,length,label):
            nonlocal count
            for a,b in zip(path,path[1:]):
                for j in range(1,5):
                    p=a.lerp(b,j/5)
                    for distance in car.rng(.001,length,5):
                        origin=p+out*.045+axis*distance
                        count+=1
                        if trim.ray_cast(origin,-out,.09)[0] is None:
                            misses.setdefault((door,label),tuple(round(x*1000) for x in origin))
        windows=panes[door]
        if len(windows)!=(1 if car.model in car.VENTLESS else 2):
            raise ValueError(f'{car.model} missing {door} glass')
        for i,rows in enumerate(windows):
            if any(r[-1].z<=r[0].z for r in rows):
                raise ValueError(f'{car.model} inverted {door} pane')
            sweep([r[0] for r in rows],-car.Z,.021 if i==0 else .015,'pillar' if i==0 else 'divider')
            sweep(rows[-1],car.Y,.014,'header')
            sweep(rows[0],-car.Y,.005,'sill')
    if misses:print(car.model,misses,flush=True)
    return count, int(bool(misses))


if __name__=='__main__':
    ids=set(sys.argv[sys.argv.index('--')+1:]) if '--' in sys.argv else set()
    rows=[r for r in car.records('vehicles') if r[0] in car.CABINS and (not ids or r[0] in ids)]
    unknown=ids-{r[0] for r in rows}
    if unknown:raise ValueError(f'Unknown or unsupported cars {sorted(unknown)}')
    count,failed=map(sum,zip(*(check(r) for r in rows)))
    print(f'Checked {2*len(rows)} front side openings with {count} rays. Found gaps on {failed} cars.')
    if failed:raise RuntimeError('Inspect the front side window seams.')
