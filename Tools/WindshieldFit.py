"""Check front glass edges and windshield rake in shared cabins.

Run Blender in background mode with --python Tools/WindshieldFit.py.
Append -- and optional model IDs to limit the check. No assets are exported.
"""
from collections import Counter
from math import atan2, degrees
from pathlib import Path
import sys
from unittest.mock import patch

import bpy

if not bpy.app.background:
    raise RuntimeError('WindshieldFit clears the scene. Run it in background mode.')

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / 'Art' / 'Blender'))
import automobiles as car
import coachwork


def check(row):
    coachwork.clear()
    car.setup(row)
    angles = []
    build = car._cabin_side

    def measure(s, front, *_):
        for u in (s, 0):
            d = front(u, 1) - front(u, 0)
            angles.append(degrees(atan2(d.y, d.z)))
        build(s, front, *_)

    # Measure the actual pillar endpoints while constructing the cabin.
    with patch.object(car, '_cabin_side', measure):
        car.greenhouse()
    if any(abs(a-car.cab.rake) > .01 for a in angles[::2]):
        raise ValueError(f'{car.model} A-pillar angles {angles[::2]} differ from {car.cab.rake}')
    glass, metal = Counter(), Counter()
    for group, material in [('Windshield','Glass'), ('Top','Roof'), ('Cowl','Paint')]:
        verts, faces, _, materials, indices = coachwork.data[group]
        # Account for submicron differences from evaluating the same
        # point by projecting the curves of two different panels.
        points = [tuple(round(c, 6) for c in v) for v in verts]
        mid = indices[material]
        edges = glass if material == 'Glass' else metal
        for face, tag in zip(faces, materials):
            if tag != mid:
                continue
            # The shared windshield node also carries the rear pane.
            if edges is glass and -verts[face[0]][1] > (car.SWt+car.RearT)/2:
                continue
            for a, b in zip(face, face[1:]+face[:1]):
                edges[tuple(sorted((points[a],points[b])))] += 1
    border = [edge for edge in glass if glass[edge] == 1]
    if not border:
        raise ValueError(f'{car.model} missing front glass')
    missed = [edge for edge in border if metal[edge] != 1]
    print(f'{car.model} pillar {angles[0]:.1f}°, center {angles[1]:.1f}°, '
          f'{len(missed)} unmatched of {len(border)} edges', flush=True)
    if missed:
        print(f'First mismatch at {missed[0]}')
    return len(border), len(missed)


def main():
    ids = set(sys.argv[sys.argv.index('--')+1:]) if '--' in sys.argv else set()
    rows = [row for row in car.records('vehicles')
            if row[0] in car.CABINS and (not ids or row[0] in ids)]
    unknown = ids - {row[0] for row in rows}
    if unknown:
        raise ValueError(f'Unknown or unsupported model IDs {sorted(unknown)}')
    total, missed = map(sum, zip(*(check(row) for row in rows)))
    print(f'Checked {total} front glass edges on {len(rows)} cars. Found {missed} unmatched edges.')
    if missed:
        raise RuntimeError('Inspect the cowl, header and A-pillars.')


if __name__ == '__main__':
    main()
