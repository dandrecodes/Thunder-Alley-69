"""Generate the common dial background. The game draws the calibrated scales."""
from pathlib import Path

import cv2
import numpy as np


def dial():
    # Four pixels per canvas unit. The extra border contains the drop shadow.
    size = 928
    y, x = (np.indices((size, size), dtype=np.float32) + .5 - size/2) / 4
    r = np.hypot(x, y)
    theta = np.arctan2(y, x)
    grain = np.random.default_rng(1969).normal(0, 1, r.shape)
    glass = 11*np.exp(-((y+58+x*.31)/27)**2) + 6*np.exp(-((x+48)/30)**2)
    face = 21 + glass + 2*np.cos(4.4*r) + grain*3
    face -= 12*np.clip((r-74)/18, 0, 1)**2
    rgb = np.stack((face*.89, face*.97, face), axis=-1)
    # Polished rolled lip, black rubber gasket and a fine inner retaining ring.
    light = 34*np.cos(theta+1.94) + 36*np.cos(4*theta-1.5)
    light += 55*np.maximum(0, np.cos(6*theta+.6))**10
    stops = [89, 90, 91, 92, 93, 94, 94.6, 96, 97.4, 98, 99, 100.6, 101.2, 102, 103, 104]
    metal = np.interp(r, stops, [12, 9, 107, 38, 9, 18, 157, 240, 142, 86, 118, 194, 57, 16, 31, 7])
    sheen = np.clip(metal/80, 0, 1)
    metal += sheen*(light + 2.8*grain)
    for i, tint in enumerate((1.01, 1., .95)):
        rgb[..., i] = np.where(r>89, metal*tint, rgb[..., i])
    alpha = np.where(r<=104, 1, .71*np.exp(-np.maximum(0, np.hypot(x,y-3)-103)**2/43))
    rgba = np.dstack((rgb[..., ::-1], alpha*255))
    return np.clip(np.rint(rgba), 0, 255).astype(np.uint8)


if __name__ == '__main__':
    path = Path(__file__).resolve().parents[1]/'Game/Assets/Illustrations/Instrument.png'
    if not cv2.imwrite(str(path), dial()):
        raise OSError(path)
