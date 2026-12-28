"""Bake the shared linear wear masks. Run after changing a body mesh."""
import argparse
import json
import struct
from pathlib import Path

import cv2
import numpy as np


GAME = Path(__file__).resolve().parents[1] / "Game"
ASSETS = GAME / "Assets"
MATERIALS = ASSETS / "Materials"


def panels(model):
    """Project the closed, painted panels of the Blender GLB in body coordinates."""
    with (ASSETS / "Cars" / f"{model}.glb").open("rb") as f:
        f.seek(12)
        size, _ = struct.unpack("<II", f.read(8))
        glb = json.loads(f.read(size))
        size, _ = struct.unpack("<II", f.read(8))
        data = f.read(size)

    def array(index, width):
        a = glb["accessors"][index]
        view = glb["bufferViews"][a["bufferView"]]
        offset = view.get("byteOffset", 0) + a.get("byteOffset", 0)
        dtype = np.dtype({5121: "u1", 5123: "<u2", 5125: "<u4", 5126: "<f4"}[a["componentType"]])
        stride = view.get("byteStride", width * dtype.itemsize)
        return np.ndarray((a["count"], width), dtype, data, offset, (stride, dtype.itemsize))

    # The rigs use translations for hinge pivots. Ignore trim and internal panels.
    nodes = glb["nodes"]
    parents = {i: p for p in nodes for i in p.get("children", [])}
    for index, panel in enumerate(nodes):
        name = panel["name"]
        # Bake the stock stamping once. The cut hood and its raised
        # cover use the same perimeter when a blower is installed.
        if name == "HoodSkin":
            if parents[index]["name"] != "Hood":
                raise ValueError(f"Missing hood hinge for {model}.")
            name = "Hood"
        if name not in ("Fenders", "DoorLeft", "Sills", "Cab", "Bed", "Hood", "Trunk", "Top", "CabRoof"):
            continue
        for child in panel.get("children", []):
            mesh = nodes[child]
            if "mesh" not in mesh:
                continue
            for part in glb["meshes"][mesh["mesh"]]["primitives"]:
                if glb["materials"][part["material"]]["name"] not in ("Paint", "Roof"):
                    continue
                if any(k in obj for obj in (panel, mesh) for k in ("rotation", "scale", "matrix")):
                    raise ValueError(f"Unexpected transform on {model}/{name}. Bake it before projecting the panel.")
                xyz = array(part["attributes"]["POSITION"], 3) + panel.get("translation", 0)
                xyz += mesh.get("translation", 0)
                if panel["name"] == "HoodSkin":
                    xyz += parents[index].get("translation", 0)
                yield name, xyz[array(part["indices"], 1).reshape(-1, 3)]


def edges():
    # Each atlas cell spans six metres along the car and 2.25 across. The top
    # half records side silhouettes, the lower half hood, roof and trunk seams.
    ids = [s.split("|")[0] for s in (GAME / "Data/vehicles.txt").read_text().splitlines()
           if s and not s.startswith("#")]
    w, h = 512, 192
    atlas = np.zeros((((len(ids) + 7) // 8) * h * 2, w * 8), np.uint8)
    for i, model in enumerate(ids):
        x, y = (i % 8) * w, (i // 8) * h * 2
        count = 0
        for name, triangles in panels(model):
            top = name in ("Hood", "Trunk", "Top", "CabRoof")
            if not top:
                # Keep the outer skin. The engine bay and inner wings can span the arches.
                triangles = triangles[np.min(triangles[:, :, 0], axis=1) < -.49]
            plane = triangles[:, :, [2, 0 if top else 1]]
            points = np.rint(plane * (w / 3) + [w, h if top else 0]).astype(np.int32)
            mask = np.zeros((2 * h, 2 * w), np.uint8)
            for tri in points:
                cv2.fillConvexPoly(mask, tri, 255)
            mask = cv2.morphologyEx(mask, cv2.MORPH_CLOSE, np.ones((5, 5), np.uint8))
            pixels = cv2.distanceTransform(mask, cv2.DIST_L2, 5)
            pressure = np.exp(-np.maximum(pixels - 2, 0) / 8) * (mask != 0)
            pressure = cv2.GaussianBlur(pressure, (7, 7), 1.45)
            start = y + h * top
            cell = atlas[start:start+h, x:x+w]
            weight = cv2.resize(pressure, (w, h), interpolation=cv2.INTER_AREA)
            np.maximum(cell, np.minimum(255, weight * 356).astype(np.uint8), out=cell)
            count += 1
        if count < 3 or not atlas[y:y+h, x:x+w].any() or not atlas[y+h:y+2*h, x:x+w].any():
            raise ValueError(f"Missing painted panels on {model}.")
    if not cv2.imwrite(str(MATERIALS / "PanelEdges.png"), atlas):
        raise OSError("Could not write PanelEdges.png.")
    (ASSETS / "PanelEdges.txt").write_text("\n".join(ids) + "\n", encoding="ascii")
    print(f"Baked panel edges for {len(ids)} bodies.")


def wear():
    # R: islands of flaking paint. G: grain and clusters of stone chips.
    # B: deposits and rain tracks. A: scuffs built from broken, parallel cuts.
    size = 1536
    rng = np.random.default_rng(1955)
    y, x = np.indices((size, size), np.float32) / size

    def noise(nx, ny=None):
        ny = ny or nx
        values = rng.standard_normal((ny, nx), dtype=np.float32)
        return cv2.remap(values, x * nx, y * ny, cv2.INTER_CUBIC, borderMode=cv2.BORDER_WRAP)

    def field(start, gains):
        return sum(noise(start << i) * a for i, a in enumerate(gains))

    def warp(a, spread):
        def shift():
            return spread * field(8, [1, .55, .32, .19, .09, .05, .02])
        return cv2.remap(a, (x + shift()) * size, (y + shift()) * size,
                         cv2.INTER_LINEAR, borderMode=cv2.BORDER_WRAP)

    def channel(a):
        return np.clip(.5 + (a - a.mean()) / (5.6 * a.std()), 0, 1)

    flakes = warp(field(8, [1, .93, .82, .69, .58, .48, .36, .27]), .021)
    grain = field(96, [.42, .51, .63, .71, .77])
    pits = np.maximum(0, grain + .55 * noise(23) - 1.67)
    oxidation = channel(flakes + .23 * grain + .49 * pits)
    dirt = field(4, [1, .78, .61, .46, .3, .25, .16, .12])
    streaks = noise(80, 7) + .69 * noise(230, 11) + .48 * noise(660, 17)
    deposits = channel(dirt + streaks * .51 + .18 * grain)

    # A scrape fans out from a common track, with a few deeper grooves. Draw
    # across tile boundaries so long scratches never end at a repeat seam.
    cuts = np.zeros((size, size), np.uint8)
    for _ in range(58):
        start = rng.uniform(0, size, 2)
        length = rng.uniform(45, 280)
        angle = rng.normal(0, .12) if rng.random() < .76 else rng.uniform(-1.5, 1.5)
        axis = np.array([np.cos(angle), np.sin(angle)])
        across = np.array([-axis[1], axis[0]])
        bend = rng.normal(0, 6)
        for j in range(rng.integers(3, 18)):
            span = rng.uniform(.12, .94)
            t = np.linspace(0, span, 19) + rng.uniform(0, 1 - span)
            offset = rng.normal(0, 6) + bend*t*t + rng.normal(0, 2)*t + rng.normal(0, .37, t.size)
            points = start + np.outer(t * length, axis) + np.outer(offset, across)
            track = np.rint(points).astype(np.int32)
            depth = int(rng.uniform(65, 240)) if j else 255
            for dx in (-size, 0, size):
                for dy in (-size, 0, size):
                    cv2.polylines(cuts, [track + np.int32([dx, dy])], False, depth,
                                  1 if j else 2, cv2.LINE_AA)
    abrasion = np.clip(cuts / np.float32(255) * (.92 + .26 * grain + .26 * noise(62)), 0, 1)
    packed = np.stack((deposits, channel(grain + pits), oxidation, abrasion), axis=2)
    if not cv2.imwrite(str(MATERIALS / "Wear.png"), np.rint(packed * 255).astype(np.uint8)):
        raise OSError("Could not write Wear.png.")
    print("Baked the shared wear map.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--panels-only", action="store_true")
    args = parser.parse_args()
    edges()
    if not args.panels_only:
        wear()
