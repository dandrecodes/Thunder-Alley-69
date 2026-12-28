"""Bake periodic component finishes. RG = tangent normal, B = roughness, A = tone."""
from pathlib import Path

import cv2
import numpy as np

out = Path(__file__).resolve().parents[1] / 'Game/Assets/Materials'
rng = np.random.default_rng(1969)
size = 512
v, u = np.indices((size, size), dtype=np.float32) / size


def noise(nx, ny=None):
    field = rng.standard_normal((ny or nx, nx), dtype=np.float32)
    return cv2.remap(field, u*nx, v*(ny or nx), cv2.INTER_CUBIC, borderMode=cv2.BORDER_WRAP)


def normalized(field):
    return (field-field.mean()) / field.std()


def save(name, height, roughness, tone):
    # Wrap the differences too so bumps meet at the seam.
    dx = np.roll(height, 1, 1) - np.roll(height, -1, 1)
    dy = np.roll(height, -1, 0) - np.roll(height, 1, 0)
    length = np.sqrt(1 + dx*dx + dy*dy)
    rgba = np.stack((.5+.5*dx/length, .5+.5*dy/length,
                     .70+.115*normalized(roughness), .5+.18*normalized(tone)), axis=2)
    packed = np.rint(np.clip(rgba, 0, 1)*255).astype(np.uint8)
    if not cv2.imwrite(str(out / (name+'.png')), packed[:, :, [2, 1, 0, 3]]):
        raise OSError(name)


def bake():
    grit, mottling = noise(396), noise(13)+.64*noise(36)
    # Sand moulds leave uneven high spots, clusters of pinholes and broad mottling.
    pores = np.maximum(0, noise(138)+.3*mottling-1.22)
    sand = .46*noise(74)+.31*noise(172)+.15*grit-.92*pores
    save('SandCast', sand, pores-.46*sand+.34*mottling, sand+.47*mottling-.42*pores)

    # The advance of a cutter varies a little across the workpiece.
    tau = 2*np.pi
    feed = np.sin(tau*96*v+.36*noise(3, 22)+.07*grit)
    cuts = noise(7, 389)+.45*noise(42, 105)
    save('ToolSteel', .13*feed+.085*cuts+.025*grit,
         cuts+.34*feed+.22*mottling, .66*feed+cuts+.35*mottling)

    peel = .24*noise(51)+.16*noise(126)+.058*grit
    save('BakedEnamel', peel, .29*mottling-peel, .52*peel+.39*mottling+.11*grit)
    rubber = .17*noise(244)+.11*grit+.19*np.tanh(noise(85))
    save('Vulcanized', rubber, .35*mottling-rubber+.11*grit, rubber+.28*mottling+.14*grit)

    # Crossing strands for belt reinforcement, cloth and woven filter material.
    x = tau*48*u+.15*noise(19)
    y = tau*48*v+.13*noise(16)
    cross = np.cos(.5*x)*np.cos(.5*y)
    threads = .17*(np.cos(x)+np.cos(y))+.31*cross+.042*grit
    save('WovenCord', threads, .24*mottling-threads, threads+.09*mottling+.09*grit)

    flecks = np.maximum(0, noise(145)+.32*grit-1.14)
    bond = .16*grit+.21*noise(123)+.19*flecks
    save('FrictionLining', bond, .23*mottling-flecks-.27*bond, .21*mottling+bond+1.25*flecks)

    # Fine polishing scratches are discontinuous, even on a new part.
    hair = np.maximum(0, noise(12, 372)-1.14)
    buff = .05*grit+.055*noise(28, 228)-.26*hair
    save('BuffedMetal', buff, .21*mottling+.85*hair+buff, .17*mottling+buff-.56*hair)


if __name__ == '__main__':
    bake()
