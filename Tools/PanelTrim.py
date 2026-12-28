"""Find connected trim in the same car-space coordinates as the body generators."""
from collections import defaultdict

from mathutils.bvhtree import BVHTree
import coachwork as mesh

GAP = .0016  # Treat edges within 1.6 mm as seated.


class Part:
    def __init__(self, material, vertices, faces):
        self.group, self.material = mesh.current, material
        self.vertices = [mesh.V(v) for v in vertices]
        self.faces = faces
        self.tree = BVHTree.FromPolygons(self.vertices, self.faces)
        self.low = mesh.V(map(min, zip(*self.vertices)))
        self.high = mesh.V(map(max, zip(*self.vertices)))

    def touches(self, other):
        # Shared edges and plates can touch without crossing a triangle.
        if self.tree.overlap(other.tree):
            return True
        a,b = sorted((self, other), key=lambda p: len(p.vertices))
        step = max(1, len(a.vertices)//40)
        return any(b.tree.find_nearest(v, GAP)[0] is not None
                   for v in a.vertices[::step])


def islands(parts, moving='Hood'):
    """Group touching parts without joining a moving panel to its surround."""
    moving = {moving} if isinstance(moving, str) else set(moving)
    parts = sorted(parts, key=lambda p: p.low.x)
    parent = list(range(len(parts)))

    def root(i):
        while parent[i] != i:
            parent[i] = parent[parent[i]]
            i = parent[i]
        return i

    for i, a in enumerate(parts):
        for j in range(i+1, len(parts)):
            b = parts[j]
            if b.low.x > a.high.x+GAP:
                break
            if (a.group in moving) != (b.group in moving):
                continue
            if any(a.high[k]+GAP < b.low[k] or b.high[k]+GAP < a.low[k] for k in (1,2)):
                continue
            p, q = root(i), root(j)
            if p != q and a.touches(b):
                parent[q] = p
    groups = defaultdict(list)
    for i, part in enumerate(parts):
        groups[root(i)].append(part)
    return groups.values()
