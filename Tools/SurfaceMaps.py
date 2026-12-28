"""Build seamless linear surface data for UV-free meshes. Run from any folder."""
from pathlib import Path

import cv2
import numpy as np

out = Path(__file__).resolve().parents[1] / 'Game/Assets/Materials'
rng = np.random.default_rng(1969)
size = 512
y, x = np.indices((size, size), dtype=np.float32)


def noise(width, height):
    field = rng.standard_normal((height, width), dtype=np.float32)
    return cv2.remap(field, x * (width / size), y * (height / size),
                     cv2.INTER_CUBIC, borderMode=cv2.BORDER_WRAP)


def save(name, height):
    # Red/green store tangent normal XY. Blue modulates authored roughness.
    du = np.roll(height, 1, 1) - np.roll(height, -1, 1)
    dv = np.roll(height, -1, 0) - np.roll(height, 1, 0)
    length = np.sqrt(1 + du*du + dv*dv)
    roughness = .915 + .047*noise(16, 16) + .035*noise(83, 83) - .15*height
    bgr = np.stack((roughness, .5 + .5*dv/length, .5 + .5*du/length), axis=2)
    data = np.rint(255 * np.clip(bgr, 0, 1)).astype(np.uint8)
    if not cv2.imwrite(str(out / (name + '.png')), data):
        raise OSError(name)


if __name__ == '__main__':
    grain = noise(384, 384)
    save('Cast', .115*grain + .163*noise(113, 113) + .064*noise(33, 33))
    save('Satin', .034*grain + .044*noise(165, 165) + .074*noise(19, 294))
    save('Hide', .09*grain + .21*np.tanh(noise(97, 113)*2) + .12*noise(41, 51))
