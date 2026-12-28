"""Seamless material data for the cast. RG holds tangent slopes, B relief, A color variation."""
import cv2
import numpy as np
from SurfaceMaps import out, noise, x, y, size

rng = np.random.default_rng(1959)


def write(name, height, variation):
    dx = np.roll(height, 1, 1) - np.roll(height, -1, 1)
    dy = np.roll(height, -1, 0) - np.roll(height, 1, 0)
    length = np.sqrt(1 + dx*dx + dy*dy)
    data = np.stack([.5 + height, .5 + dy*.5/length, .5 + dx*.5/length, variation], axis=2)
    pixels = np.rint(255 * np.clip(data, 0, 1)).astype(np.uint8)
    if not cv2.imwrite(str(out/(name+'.png')), pixels):
        raise OSError(name)


def spots(count, sigma):
    field = np.zeros_like(x)
    field[tuple(rng.integers(0, size, (2, count)))] = 1
    pad = int(5*sigma)+1
    return cv2.GaussianBlur(np.pad(field, pad, mode='wrap'), (0, 0), sigma)[pad:-pad,pad:-pad]*sigma**2*6


if __name__ == '__main__':
    pores = spots(4200, 1.1)
    flecks = spots(58, 2.3)
    crease = np.exp(-np.square(noise(48, 69)*6))
    dermis = .045*noise(192, 192) + .042*noise(67, 85) - .22*pores - .088*crease
    pigment = .53 + .094*noise(7, 8) + .053*noise(28, 29) - .44*flecks - .07*pores
    write('SkinDetail', dermis, pigment)

    # Two over, one under. Stagger the crossings for the denim diagonal.
    warp = (x + .41*noise(41, 12)) * (np.pi*2*96/size)
    weft = (y + .45*noise(9, 36)) * (np.pi*2*96/size)
    cross = np.tanh(np.sin((warp-weft)/3)*2)
    thread = .085*((1+cross)*np.cos(warp)+(1-cross)*np.cos(weft)) + .039*noise(340, 340)
    write('Twill', thread, .5 + .11*noise(172, 5) + .056*noise(9, 185) + .1*cross)
