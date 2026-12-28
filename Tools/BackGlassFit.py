"""Check the rear glass perimeter in the shared Blender cabins.

Run Blender in background mode with --python Tools/BackGlassFit.py.
Optionally pass -- followed by model IDs. No assets are exported.
"""
from collections import Counter
from pathlib import Path
import sys

import bpy

if not bpy.app.background:
    raise RuntimeError('BackGlassFit clears the scene. Run it in background mode.')

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / 'Art' / 'Blender'))
import automobiles as car
import coachwork


def check(row):
    coachwork.clear()
    car.setup(row)
    car.greenhouse()
    # A hatch carries its own glass and frame. All other rear panes are
    # fixed. Only count actual panel edges, so trim cannot hide a crack.
    hatch = car.model == 'delivery'
    pane, surround = ('Trunk', 'Trunk') if hatch else ('Windshield', 'Top')
    glass, metal = Counter(), Counter()
    for name in {pane, surround}:
        verts, faces, _, materials, indices = coachwork.data[name]
        names = list(indices)
        for face, mid in zip(faces, materials):
            # Rearward is negative Y in the Blender coordinates.
            if any(verts[i][1] >= 0 for i in face):
                continue
            if name == pane and names[mid] == 'Glass':
                edges = glass
            elif name == surround and names[mid] in ('Roof', 'Paint'):
                edges = metal
            else:
                continue
            for a, b in zip(face, face[1:]+face[:1]):
                edges[tuple(sorted((verts[a], verts[b])))] += 1
    border = [edge for edge in glass if glass[edge] == 1]
    if not border:
        raise ValueError(f'{car.model} missing rear pane')
    missed = [edge for edge in border if metal[edge] != 1]
    if missed:
        print(f'{car.model} has {len(missed)} unmatched edges, first at {missed[0]}')
    return len(border), len(missed)


def main():
    ids = set(sys.argv[sys.argv.index('--')+1:]) if '--' in sys.argv else set()
    rows = [row for row in car.records('vehicles')
            if row[0] in car.CABINS and (not ids or row[0] in ids)]
    unknown = ids - {row[0] for row in rows}
    if unknown:
        raise ValueError(f'Unknown or unsupported model IDs {sorted(unknown)}')
    total, missed = map(sum, zip(*(check(row) for row in rows)))
    print(f'Checked {total} rear glass edges on {len(rows)} cars. Found {missed} unmatched edges.')
    if missed:
        raise RuntimeError('Inspect the rear glass frames.')


if __name__ == '__main__':
    main()
