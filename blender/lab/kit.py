"""Extra shapes for laboratory apparatus, and the facts the lab code needs about each model.

1 unit is 10 cm. A model stands on the bench at z = 0 with its middle at the origin, and its front faces -Y.
"""
import math

import bmesh
from mathutils import Matrix, Vector

from shapes import (BLUE, DARK, GLASS, LAMP, RUBBER, STEEL, WHITE, YELLOW, ball, box, from_bmesh, join,  # noqa: F401
                    lettering, mat, side_profile, to_mesh, tube)

CLEAR = mat("Clear", "DCEBF2")
WOOD, IVORY, BLACK = mat("Matte", "B98B56"), mat("Matte", "ECE7DA"), mat("Matte", "17191D")
RED, GREEN, BRASS, COPPER = mat("Paint", "DC2626"), mat("Paint", "10B981"), mat("Metal", "D4A73C"), mat("Metal", "B8693A")

MODELS = {}      # name -> function
FACTS = {}       # name -> {"anchors": {...}, "inner": [...]}
_now = None


def model(f):
    """Marks a function as a model. BeakerSmall comes from def BeakerSmall()."""
    MODELS[f.__name__] = f
    return f


def begin(name):
    global _now
    _now = FACTS[name] = {"anchors": {}, "inner": []}


def anchor(name, x, y, z):
    """A named point that experiments use, such as a terminal, a spout or a display."""
    _now["anchors"][name] = (x, y, z)


def holds(inner):
    """The inside of a vessel as (radius, z) from the bottom up. The lab code fills it with liquid."""
    _now["inner"] = list(inner)


def lathe(name, profile, m, at=(0, 0, 0), seg=32, smooth=True):
    """Spin a list of (radius, z) around the upright axis. Close the list yourself for a solid wall."""
    def build(bm):
        rings = []
        for r, z in profile:
            if r < 1e-5:
                rings.append([bm.verts.new((0, 0, z))] * seg)
            else:
                rings.append([bm.verts.new((r * math.cos(i * math.tau / seg), r * math.sin(i * math.tau / seg), z)) for i in range(seg)])
        for a, b in zip(rings, rings[1:]):
            for i in range(seg):
                j = (i + 1) % seg
                corners = list(dict.fromkeys((a[i], a[j], b[j], b[i])))
                if len(corners) > 2:
                    bm.faces.new(corners)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return from_bmesh(name, build, m, at=at, smooth=smooth)


def glassware(name, inner, wall=0.025, rim=0.03, m=None, at=(0, 0, 0), seg=32):
    """A glass vessel from its inside profile. Also records that profile, so liquid can fill it."""
    holds([(r + at[0] * 0, z + at[2]) for r, z in inner])
    outer = [(r + wall if r > 1e-5 else 0, z - (wall if i == 0 or r < 1e-5 else 0)) for i, (r, z) in enumerate(inner)]
    if inner[0][0] > 1e-5:
        outer = [(0, inner[0][1] - wall)] + outer
        inner = [(0, inner[0][1])] + list(inner)
    top_r, top_z = inner[-1]
    lip = [(top_r + wall + rim, top_z), (top_r + wall + rim, top_z + 0.03), (top_r, top_z + 0.03)] if rim else []
    return lathe(name, outer + lip + list(reversed(inner)), m or CLEAR, at=at, seg=seg)


def pipe(name, points, radius, m, seg=12):
    """A bent rod, glass tube or hose through the points."""
    def build(bm):
        pts, rings = [Vector(p) for p in points], []
        side = None
        for i, p in enumerate(pts):
            d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
            side = (side - d * side.dot(d)) if side else d.orthogonal()
            side.normalize()
            up = d.cross(side)
            rings.append([bm.verts.new(p + (side * math.cos(k * math.tau / seg) + up * math.sin(k * math.tau / seg)) * radius) for k in range(seg)])
        for a, b in zip(rings, rings[1:]):
            for k in range(seg):
                bm.faces.new((a[k], a[(k + 1) % seg], b[(k + 1) % seg], b[k]))
        bm.faces.new(rings[0]), bm.faces.new(rings[-1])
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return from_bmesh(name, build, m, smooth=True)


def bend(points, radius=0.2, steps=5):
    """Round off the corners of a path for pipe()."""
    pts = [Vector(p) for p in points]
    out = [pts[0]]
    for a, b, c in zip(pts, pts[1:], pts[2:]):
        r = min(radius, (a - b).length / 2, (c - b).length / 2)
        p, q = b + (a - b).normalized() * r, b + (c - b).normalized() * r
        out += [p.lerp(b, t).lerp(b.lerp(q, t), t) for t in (i / steps for i in range(steps + 1))]
    return out + [pts[-1]]


def scale_marks(x, z0, z1, count, m, long=0.12, every=5, y=0.0, width=0.008):
    """Graduation lines on the front of a tube of radius |y|."""
    return [box("mark", (long if i % every == 0 else long * 0.55, 0.006, width), (x, y, z0 + (z1 - z0) * i / count), m) for i in range(count + 1)]


def terminal(x, y, z, m, name=None):
    """A binding post. Pass a name to record it as an anchor for wires."""
    if name:
        anchor(name, x, y, z + 0.14)
    return [tube("post", 0.05, 0.12, (x, y, z + 0.06), m, seg=12), tube("nut", 0.035, 0.05, (x, y, z + 0.14), BRASS, seg=10)]
