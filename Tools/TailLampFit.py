"""Check red and reversing lights and the metalwork in front of them.

Run Blender in background mode with --python Tools/TailLampFit.py.
Optionally append -- and a list of model IDs.
"""
from pathlib import Path
import sys
from unittest.mock import patch

import bpy
if not bpy.app.background:
    raise RuntimeError("TailLampFit clears the Blender scene. Run in background mode.")

tools = Path(__file__).resolve().parent
sys.path[:0] = [str(tools), str(tools.parent / 'Art' / 'Blender')]
import automobiles as car
import coachwork as mesh
from PanelTrim import Part


def check(row):
    clear, red, rails = [], [], []
    def capture(material, vertices, faces, soft=True):
        if mesh.current not in ('Tail', 'Trunk', 'Bed', 'Fenders'):
            return
        if material not in ('Lens','Brake','Ruby','Chrome','Polish','Nickel'):
            return
        if max(p[2] for p in vertices) < car.Rr-.61:
            return
        part = Part(material,vertices,faces)
        if material == 'Lens':
            clear.append(part)
        elif material in ('Brake','Ruby'):
            red.append(part)
        else:
            size = part.high-part.low
            # Long thin brightwork can run through a lens even when its
            # ends are correctly attached to the housing. Exclude the
            # perimeter castings, screws and tiny molded lens details.
            if max(size.x,size.y) > .084 and min(size.x,size.y) < .014:
                rails.append(part)

    car.clear()
    car.setup(row)
    with patch.object(mesh,'primitive',capture):
        if car.model=='f100':
            car.f100()
        elif car.early:
            car.classic_body()
        else:
            car.decks()
            car.back()

    for sign in (-1,1):
        if not any(p.material=='Brake' and sign*(p.low.x+p.high.x)>0 for p in red):
            raise ValueError(f'{car.model} has no brake light on side {sign}')

    hits = set()
    def test(a,b):
        if any(a.low[k]>b.high[k] or a.high[k]<b.low[k] for k in range(3)):
            return
        # A folded trim return may use the same edge as its glass, as
        # on the Mercury. Exclude only faces joined at both endpoints.
        intersections = a.tree.overlap(b.tree)
        if not intersections:
            return
        if b in rails and all(len({tuple(a.vertices[k]) for k in a.faces[i]} &
                                  {tuple(b.vertices[k]) for k in b.faces[j]}) >= 2
                              for i,j in intersections):
            return
        center = (b.low + b.high) * .5
        hits.add((a.material,b.material,round(abs(center.x)*1000),round(center.y*1000)))
    for glass in clear:
        for lens in red:
            test(lens,glass)
    for lens in red+clear:
        if lens.material=='Ruby' or min((lens.high-lens.low)[:2])<.016:
            continue
        for bar in rails:
            test(lens,bar)
    if hits:
        print(car.model,sorted(hits),flush=True)
    return bool(hits)


if __name__ == '__main__':
    ids = set(sys.argv[sys.argv.index('--')+1:]) if '--' in sys.argv else set()
    rows = [r for r in car.records('vehicles') if not ids or r[0] in ids]
    unknown = ids - {r[0] for r in rows}
    if unknown:
        raise ValueError(f'Unknown models {sorted(unknown)}')
    failed = [r[0] for r in rows if check(r)]
    print(f'Checked both rear lamp clusters on {len(rows)} cars. Found issues on {len(failed)}.')
    if failed:
        raise RuntimeError(f'Inspect rear lamps on {", ".join(failed)}')
