"""Check the crown of each closed car in the game's exported Blender meshes."""
import numpy as np

from FinishMaps import GAME, panels


def check(model, height):
    roofs = [tri.reshape(-1, 3) for name, tri in panels(model)
             if name in ('Top', 'CabRoof')]
    if not roofs:
        raise ValueError(f'{model} has no roof mesh')
    vertices = np.concatenate(roofs)
    if not np.isfinite(vertices).all():
        raise ValueError(f'{model} has invalid roof coordinates')

    # Sample the steel above the glass. The lower returns, seals and hatch
    # hardware can have several heights at the same longitudinal station.
    center = (np.abs(vertices[:, 0]) < .0001) & (vertices[:, 1] > height - .065)
    line = np.unique(vertices[center, 1:], axis=0)
    line = line[line[:, 1].argsort()]
    if len(line) < 10:
        raise ValueError(f'{model} has too few centerline samples')
    y = line[:, 0]
    peak = int(y.argmax())
    if peak == 0 or peak == len(y) - 1:
        raise ValueError(f'{model} has no interior crown')
    # Reject a dip on the way up or a second rise behind the crest.
    reversal = max(0., -np.diff(y[:peak + 1]).min(), np.diff(y[peak:]).max())
    if reversal > .0001:
        raise ValueError(f'{model} reverses by {1000 * reversal:.2f} mm')
    print(f'{model:11} {len(line):3} stations | peak {1000*y[peak]:6.1f} mm | '
          f'reversal {1000*reversal:.3f} mm')


if __name__ == '__main__':
    count = 0
    for row in (GAME / 'Data/vehicles.txt').read_text(encoding='utf-8-sig').splitlines():
        if not row or row.startswith('#'):
            continue
        fields = row.split('|')
        if fields[4] in ('rod', 'buck'):
            continue
        check(fields[0], float(fields[7]) * .0254)
        count += 1
    print(f'Checked {count} fixed roofs.')
