"""Models that only the Mathematics activities of the topic Euclid need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403

CLAY, OCHRE, CREAM, SOOT, RUST = "D9A678", "C98B4F", "F0DDBF", "7A4A30", "B4623C"


def round_piece(name, inner, bands, start, end, depth=0.16, steps=72, dish=0.22, radius=5.0):
    """A closed piece of a flat round plate that faces the viewer. inner(angle) is where it is broken, bands are (r0, r1, material)."""
    def at(angle, r, back):
        a = math.radians(angle)
        return (r * math.cos(a), 0.03 + dish * (1 - (r / radius) ** 4) + (depth if back else 0), r * math.sin(a))
    angles, whole = [start + (end - start) * i / steps for i in range(steps + 1)], end - start >= 360
    def build(bm):
        def face(corners, m):
            keep = [p for i, p in enumerate(corners) if (Vector(p) - Vector(corners[i - 1])).length > 1e-5]
            if len(keep) > 2:
                bm.faces.new([bm.verts.new(p) for p in keep]).material_index = m
        def cut(a, r):
            return min(radius, max(r, inner(a)))
        for a, b in zip(angles, angles[1:]):
            for k, (r0, r1, _) in enumerate(bands):
                for back in (False, True):
                    face([at(a, cut(a, r0), back), at(a, cut(a, r1), back), at(b, cut(b, r1), back), at(b, cut(b, r0), back)], len(bands) - 1 if back else k)
            for f in (lambda t: radius, lambda t: cut(t, 0)):
                face([at(a, f(a), False), at(b, f(b), False), at(b, f(b), True), at(a, f(a), True)], len(bands) - 1)
        for a in () if whole else (start, end):
            for r0, r1, _ in bands:
                face([at(a, cut(a, r0), False), at(a, cut(a, r1), False), at(a, cut(a, r1), True), at(a, cut(a, r0), True)], len(bands) - 1)
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-4)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return from_bmesh(name, build, *[m for _, _, m in bands])


def teeth(count, r0, r1, m, inner, start, end, dish=0.22, radius=5.0):
    """A ring of painted triangles, only where the plate is whole. Each is a thin closed piece, so that it has a front."""
    def build(bm):
        for i in range(count):
            a, b = 360 * i / count, 360 * (i + 1) / count
            if a < start or b > end or max(inner(a), inner(b), inner((a + b) / 2)) > r0:
                continue
            front, back = [], []
            for ang, r in ((a, r0), ((a + b) / 2, r1), (b, r0)):
                t, y = math.radians(ang), 0.015 + dish * (1 - (r / radius) ** 4)
                front.append(bm.verts.new((r * math.cos(t), y, r * math.sin(t))))
                back.append(bm.verts.new((r * math.cos(t), y + 0.05, r * math.sin(t))))
            bm.faces.new(front), bm.faces.new(back)
            for k in range(3):
                bm.faces.new((front[k], front[k - 1], back[k - 1], back[k]))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return from_bmesh("teeth", build, m)


def plate(inner, start, end, steps):
    c = {k: mat("Matte", v) for k, v in (("clay", CLAY), ("ochre", OCHRE), ("cream", CREAM), ("soot", SOOT), ("rust", RUST))}
    bands = [(0, 0.9, c["clay"]), (0.9, 1.0, c["rust"]), (1.0, 2.35, c["clay"]), (2.35, 2.45, c["rust"]), (2.45, 3.1, c["cream"]), (3.1, 3.2, c["rust"]), (3.2, 4.62, c["clay"]), (4.62, 4.72, c["soot"]), (4.72, 5.0, c["ochre"])]
    return [round_piece("plate", inner, bands, start, end, steps=steps), teeth(30, 2.5, 3.05, c["ochre"], inner, start, end), teeth(48, 4.1, 4.6, c["rust"], inner, start, end)]


@model
def EuclidPlate():
    """A whole clay plate with painted rings. It faces the viewer, its middle is the origin and its radius is 5."""
    join("Plate", plate(lambda a: 0, 0, 360, 90))


@model
def EuclidShard():
    """A broken piece of the same plate: the rim from 25° to 155°, with a rough lower edge."""
    rnd = random.Random(8)
    marks = [25, 33, 45, 56, 70, 78, 92, 103, 118, 130, 141, 155]
    deep = [4.4, 3.4, 2.9, 2.2, 2.5, 1.7, 2.1, 1.6, 2.4, 2.7, 3.5, 4.5]
    def inner(a):
        a = min(155, max(25, a))
        for (p, u), (q, v) in zip(zip(marks, deep), zip(marks[1:], deep[1:])):
            if a <= q + 1e-9:
                return u + (v - u) * (a - p) / (q - p)
        return deep[-1]
    join("Shard", plate(inner, 25, 155, 78))


def pot(x, y, h, w, m, band, at_z=-5.35):
    return [lathe("pot", [(0, 0), (w * 0.55, 0), (w * 0.95, h * 0.3), (w, h * 0.5), (w * 0.8, h * 0.78), (w * 0.5, h * 0.9), (w * 0.62, h), (w * 0.52, h), (w * 0.4, h * 0.88), (0, h * 0.8)], m, at=(x, y, at_z), seg=28),
            lathe("band", [(w * 0.97, h * 0.38), (w * 1.02, h * 0.42), (w * 1.03, h * 0.52), (w * 0.98, h * 0.56)], band, at=(x, y, at_z), seg=28)]


@model
def EuclidMuseum():
    """Room: a museum wall with a wooden shelf at a height of -5.35. The plate stands in front of a pale panel."""
    wall, panel, frame = mat("Matte", "D8CDBB"), mat("Matte", "F4EFE4"), mat("Matte", "A8835A")
    join("Wall", [box("wall", (90, 0.3, 50), (0, 2.4, 6), wall), box("floor", (90, 40, 0.3), (0, -14, -16), mat("Matte", "8D7458"))])
    join("Panel", [box("frame", (13.2, 0.2, 11.8), (0, 2.12, 0.2), frame, 0.04), box("panel", (12.7, 0.2, 11.3), (0, 2.02, 0.2), panel)])
    shelf = [box("shelf", (70, 3.0, 0.35), (0, 1.0, -5.55), mat("Matte", "9C6B3E"), 0.05), box("edge", (70, 0.1, 0.12), (0, -0.52, -5.48), mat("Matte", "7E5430"))]
    for x in (-1.3, 1.3):
        shelf.append(box("foot", (0.35, 0.5, 0.5), (x, 0.25, -5.2), mat("Matte", "7E5430"), 0.03))
    join("Shelf", shelf)
    join("Pots", pot(-9.3, 1.2, 3.4, 1.35, mat("Matte", "B4623C"), mat("Matte", "5E3A28")) + pot(9.4, 1.2, 2.6, 1.5, mat("Matte", "C98B4F"), mat("Matte", "F0DDBF")) + pot(-12.6, 1.3, 2.2, 1.1, mat("Matte", "8A5A3C"), mat("Matte", "D9A678")) + pot(12.7, 1.3, 3.8, 1.2, mat("Matte", "9A4F30"), mat("Matte", "E8C48F")))
