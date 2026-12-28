"""Build a tiling linear mask for tar seams, resurfacing and oil."""
from pathlib import Path
import cv2
import numpy as np

rng = np.random.default_rng(413)
w, h = 1024, 2048
cracks, patch, oil = np.zeros((3, h, w), np.uint8)


def split(start, heading, length, width):
    p = start
    for n in range(length):
        heading += rng.normal(0, .32)
        end = p + rng.uniform(2, 12) * np.array([np.cos(heading), np.sin(heading)])
        cv2.line(cracks, tuple(p.astype(int)), tuple(end.astype(int)), 227, width, cv2.LINE_AA)
        if width > 1 and n % 14 == 4:
            split(p, heading + rng.choice([-1.05, 1.05]), 13, 1)
        p = end


for i in range(42):
    split(rng.uniform([18, 18], [w-18, h-18]), rng.uniform(-3, 3), rng.integers(22, 73), int(rng.choice([1, 2, 3])))
for i in range(8):
    x, y = rng.integers([90, 210], [w-90, h-210])
    a, b = rng.integers([22, 49], [82, 185])
    cv2.rectangle(patch, (x-a, y-b), (x+a, y+b), 197, -1)
    cv2.rectangle(patch, (x-a, y-b), (x+a, y+b), 255, 3)
for i in range(27):
    p = rng.uniform([35, 50], [w-35, h-50])
    for n in range(24):
        cv2.circle(oil, tuple((p+rng.normal(0, 8, 2)).astype(int)), int(rng.integers(1, 12)), 197, -1)
oil = cv2.GaussianBlur(oil, (11, 11), 2)
mask = np.stack([oil, patch, cracks], axis=2)
y, x = np.indices((h, w), dtype=np.float32)
warp = cv2.resize(rng.normal(0, 1.6, (512, 256, 2)).astype(np.float32), (w, h))
mask = cv2.remap(mask, x+warp[:,:,0], y+warp[:,:,1], cv2.INTER_LINEAR)
mask[:8] = mask[-8:] = mask[:, :8] = mask[:, -8:] = 0
if not cv2.imwrite(str(Path(__file__).resolve().parents[1]/'Game/Assets/Materials/RoadWear.png'), mask):
    raise OSError('RoadWear.png')
