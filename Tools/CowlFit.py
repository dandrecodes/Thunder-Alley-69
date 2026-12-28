"""Trace the view below the windshield from the garage and driving cameras.

Run Blender in background mode with --python Tools/CowlFit.py. Optionally
pass -- and a list of postwar model IDs. The vintage cars and Ford pickup
use different windshield assemblies.
"""
from pathlib import Path
import sys
from unittest.mock import patch

import bpy
from mathutils import Vector

if not bpy.app.background:
    raise RuntimeError('CowlFit clears the Blender scene. Run it in background mode.')

sys.path.insert(0, str(Path(__file__).resolve().parent))
from TailFit import Panel, car, coachwork

class Lining(Panel):
    # Include the windshield gasket and soft dash. Transparent glass doesn't
    # count as an opaque closure between the engine bay and passenger cabin.
    ignored = ('Glass',)

def check(row):
    base=[]
    build=car.glazing_sill
    def profile(front, width):
        for i in range(-24,25):
            base.append(front(i/24*.674*car.hw/width,0))
        build(front,width)
    with patch.object(car,'finish'),patch.object(car,'glazing_sill',profile):
        car.make_car(row)
    trim=Lining('Dashboard')
    for name in ('Cowl','Windshield','Frame'):
        trim.include(name)
    trim.set_angle(0)
    eyes={'garage':(.153,-.008,.065),'road':(.032,-.055,.053)}
    n=bad=0
    if not base:raise ValueError(f'{row[0]} missing screen')
    for view,offset in eyes.items():
        eye=coachwork.pivots['DriverEye']+Vector(offset)
        miss=[]
        for p in base:
            for h in (.017,.023,.029,.037,.049,.063,.079):
                n+=1
                v=p-Vector((0,h,0))-eye
                if trim.tree.ray_cast(eye,v.normalized(),v.length+.164)[0] is None:
                    miss.append((p.x,h))
        if miss:
            xx,yy=zip(*miss)
            print(f'{row[0]} {view} {len(miss)} gaps x={min(xx):.3f}..{max(xx):.3f} m, height below screen={min(yy):.3f}..{max(yy):.3f} m',flush=True)
            bad+=len(miss)
    return n,bad

def main():
    ids=set(sys.argv[sys.argv.index('--')+1:]) if '--' in sys.argv else set()
    rows=[row for row in car.records('vehicles') if (not ids or row[0] in ids) and row[4] not in ('fat','rod','buck','truck')]
    unknown=ids-{r[0] for r in rows}
    if unknown: raise ValueError(f'Unknown or unsupported model IDs {sorted(unknown)}')
    counts=[check(row) for row in rows]
    rays,bad=map(sum,zip(*counts))
    print(f'Traced {rays} rays from two camera positions on {len(rows)} cars. Found {bad} open sightlines.',flush=True)
    if bad:raise RuntimeError('Inspect the windshield channels.')

if __name__=='__main__':
    main()
