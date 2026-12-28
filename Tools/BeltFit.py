"""Check the closed belts and fan sweep in the generated engine meshes.

Run from the project root with Blender in background mode and --python
Tools/BeltFit.py. No models are saved.
"""
from collections import Counter
from math import tau
from pathlib import Path
import sys
from unittest.mock import patch

import bpy
from mathutils.bvhtree import BVHTree

if not bpy.app.background:
    raise RuntimeError('BeltFit clears the Blender scene. Use background mode.')
sys.path.insert(0, str(Path(__file__).resolve().parents[1]/'Art'/'Blender'))
import coachwork as mesh
import mill


def check_loop(layout, name, wheels, z):
    verts, faces, _, materials, ids = mesh.data[name]
    belt = [f for f,m in zip(faces,materials) if m==ids['Belt']]
    edges = Counter(tuple(sorted((a,b))) for face in belt
                    for a,b in zip(face,face[1:]+face[:1]))
    if not edges or set(edges.values())!={2}:
        raise ValueError(f'{layout} {name} has an open belt seam')
    # The inner and outer edges of each cross-section must track the
    # same plane, including the closure from the last arc to the first.
    stations = list(mill.belt_path(wheels))
    if len(belt)!=6*len(stations):
        raise ValueError(f'{layout} {name} has missing belt faces')
    for i,(x,y,r,nx,ny) in enumerate(stations):
        a,b = belt[i*6][:2]
        p,q = verts[a],verts[b]
        inner = r if name=='Blower' else r-.007
        if max(abs(p[0]-x-nx*inner),abs(p[2]-y-ny*inner),abs((p[1]+q[1])*.5+z))>1e-5:
            raise ValueError(f'{layout} {name} belt leaves its groove')
        u,v,_,mx,my = stations[(i+1)%len(stations)]
        if (x,y)!=(u,v):
            t = verts[belt[i*6][-1]]
            if max(abs((t[0]-p[0])*nx+(t[2]-p[2])*ny),abs(nx-mx),abs(ny-my))>1e-5:
                raise ValueError(f'{layout} {name} belt run is not tangent')


def geometry(name, belt_only=False):
    verts, faces, _, materials, ids = mesh.data[name]
    if belt_only:
        faces = [f for f,m in zip(faces,materials) if m==ids['Belt']]
    return [mesh.V((x,z,-y)) for x,y,z in verts],faces


def check(layout):
    with patch.object(mill,'finish'):
        mill.build(layout)
    drives = ['DriveBelt']
    check_loop(layout,'DriveBelt',mill.ACCESSORIES,-.4145)
    if layout=='V8':
        drives.append('Blower')
        check_loop(layout,'Blower',mill.SUPERCHARGER,-.475)
    fixed = {name:BVHTree.FromPolygons(*geometry(name))
             for name in drives+['Radiator','TimingLid','Utilities','Crankcase']}
    # In the motor frame the tank moves opposite the crank roll. Cover both
    # mount stops as well as rest, including clamps and the blower snout.
    crank=mesh.V((0,.44,0))
    for name in ('UpperHose','LowerHose'):
        tank=mesh.pivots[name+'Tank']
        port=mesh.pivots[name+'Port']
        points,faces=geometry(name)
        if not fixed['Radiator'].overlap(BVHTree.FromPolygons(points,faces)):
            raise ValueError(f'{layout} {name} misses the tank fitting')
        for roll in (-.016,0,.016):
            rot=mesh.R('Z',roll)
            delta=crank+rot@(port-crank)-port
            moved=[crank+rot.transposed()@(p+delta*((p.z-tank.z)/(port.z-tank.z))-crank) for p in points]
            tree=BVHTree.FromPolygons(moved,faces)
            if not tree.overlap(fixed['TimingLid']):
                raise ValueError(f'{layout} {name} misses the motor fitting at {roll}')
            for other in drives+['Utilities','Crankcase']:
                if tree.overlap(fixed[other]):
                    raise ValueError(f'{layout} {name} hits {other} at {roll}')
            fixed[f'{name} at {roll}']=tree
    for name in drives:
        belt = BVHTree.FromPolygons(*geometry(name,True))
        for part,tree in fixed.items():
            if part!=name and tree.overlap(belt):
                raise ValueError(f'{layout} {name} belt hits {part}')
    points,faces = geometry('Fan')
    # Use the same axis as CarModel.Animate. The hub seats on the
    # pump shaft, so test the blades independently of the center boss.
    center = mesh.V((0,.618,0))
    blades = [f for f in faces if any((points[i]-center).xy.length>.05 for i in f)]
    if not blades:
        raise ValueError('Fan blades missing')
    for step in range(72):
        rot = mesh.R('Z',tau*step/72)
        moved = [center+rot@(p-center) for p in points]
        fan = BVHTree.FromPolygons(moved,blades)
        for part,tree in fixed.items():
            if tree.overlap(fan):
                raise ValueError(f'{layout} fan hits {part} at {step*5} degrees')
    print(f'{layout} passed {len(drives)} belt loops and 72 fan positions.')


if __name__=='__main__':
    for key in ('Four','Six','Flathead','V8'):
        check(key)
