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


@model
def EuclidHarbour():
    """Room: a harbour with a flat mountain behind the water. The quay is at a height of -6.4 and the sea lies behind it."""
    join("Sky", [box("sky", (320, 0.1, 190), (0, 90, 40), mat("Flat", "CDE7F7"))])
    outline = [(-62, 0), (-54, 5), (-43, 8), (-36, 15), (-33, 16.6), (-20, 17.4), (0, 17.0), (19, 17.6), (31, 16.8), (34, 14), (40, 10), (47, 12.5), (51, 8), (60, 4), (66, 0)]
    mountain = side_profile("mountain", outline, 8, mat("Matte", "A9BCCB"), bevel=0.3)
    mountain.location = (0, 80, -7)
    slope = side_profile("slope", [(-62, 0), (-46, 4), (-30, 7), (-14, 5.6), (4, 8), (22, 6), (40, 6.6), (56, 3), (64, 0)], 4, mat("Matte", "9DB69C"), bevel=0.3)
    slope.location = (0, 74, -7)
    join("Mountain", [mountain, slope])
    join("Sea", [box("sea", (220, 72, 0.3), (0, 38, -7.0), mat("Paint", "7FB6D0"))])
    rnd, town = random.Random(4), []
    for i in range(26):
        w, h = rnd.uniform(1.6, 3.2), rnd.uniform(1.2, 3.4)
        town.append(box("house", (w, 2, h), (-44 + i * 3.5 + rnd.uniform(-0.6, 0.6), 66, -6.8 + h / 2), mat("Matte", rnd.choice(("F3E9DA", "E6D3BC", "DDE3E8", "EFD9C7"))), 0.04))
    join("Town", town)
    boats = []
    for x, y, c in ((-13, 20, "DC2626"), (12.5, 24, "1D4ED8")):
        hull = side_profile("hull", [(-1.6, 0.55), (-1.2, 0), (1.2, 0), (1.8, 0.6)], 0.8, mat("Paint", c), bevel=0.04)
        hull.location = (x, y, -6.85)
        sail = side_profile("sail", [(-0.1, 0.9), (1.4, 0.9), (-0.1, 4.2)], 0.06, mat("Matte", "FFFFFF"), bevel=0.01)
        sail.location = (x, y, -6.85)
        boats += [hull, sail, tube("mast", 0.05, 4, (x - 0.15, y, -4.6), WOOD, seg=6)]
    join("Boats", boats)
    quay = [box("quay", (90, 9, 0.4), (0, -0.5, -6.62), mat("Matte", "CFC6B8")), box("edge", (90, 0.3, 0.25), (0, 3.9, -6.4), mat("Matte", "A79C8B"))]
    for i in range(23):
        quay.append(tube("post", 0.07, 0.9, (-22 + i * 2, 3.7, -5.95), mat("Paint", "475569"), seg=8))
    quay.append(box("rail", (46, 0.08, 0.08), (0, 3.7, -5.5), mat("Paint", "475569")))
    join("Quay", quay)


@model
def EuclidWheel():
    """A big wheel that faces the viewer, with 36 cabins, one at every 10°. The rim has a radius of 5 and the hub is the origin."""
    white, steel = mat("Paint", "F1F5F9"), mat("Paint", "B6C2CF")
    parts = [tube("hub", 0.34, 0.5, (0, 0.32, 0), steel, axis="Y", seg=24)]
    for r, thick in ((5.0, 0.055), (4.55, 0.035)):
        parts.append(pipe("rim", [(r * math.cos(math.radians(5 * i)), 0.16, r * math.sin(math.radians(5 * i))) for i in range(73)], thick, white, 5))
    for i in range(36):
        c, s = math.cos(math.radians(10 * i)), math.sin(math.radians(10 * i))
        parts.append(pipe("spoke", [(0.3 * c, 0.26, 0.3 * s), (4.55 * c, 0.18, 4.55 * s)], 0.014, white, 4))
        d, t = math.cos(math.radians(10 * i + 10)), math.sin(math.radians(10 * i + 10))
        parts.append(pipe("brace", [(4.55 * c, 0.17, 4.55 * s), (5 * d, 0.17, 5 * t)], 0.014, white, 3))
    join("Wheel", parts)
    legs = [pipe("leg", [(0, y, 0), (s * 2.7, y * 1.5, -6.4)], 0.13, steel, 10) for s in (-1, 1) for y in (0.75,)] + [box("foot", (6.4, 1.6, 0.3), (0, 1.1, -6.35), mat("Matte", "94A3B8"), 0.04)]
    join("Legs", legs)
    for k, colour in enumerate(("E4572E", "2E86AB", "F2B134")):
        cabins = []
        for i in range(k, 36, 3):
            x, z = 5.36 * math.cos(math.radians(10 * i)), 5.36 * math.sin(math.radians(10 * i))
            cabins += [tube("cabin", 0.29, 0.42, (x, 0.18, z), mat("Paint", colour), axis="Y", seg=14), box("window", (0.34, 0.03, 0.2), (x, -0.04, z + 0.05), mat("Matte", "DCEBF5"), 0)]
        join("Cabins" + "ABC"[k], cabins)


@model
def EuclidWorkshop():
    """Room: a metal workshop with a board of tools on the wall and a bench top at a height of -5.5."""
    wall, line = mat("Matte", "D9E2E1"), mat("Matte", "C5D1D0")
    back = [join("Wall", [box("wall", (90, 0.3, 60), (0, 3.4, 6), wall)] + [box("line", (90, 0.04, 0.05), (0, 3.23, z), line) for z in (-2, 1.5, 5, 8.5)])]
    back.append(join("Board", [box("frame", (13.4, 0.2, 11.6), (0, 3.1, 0.3), mat("Matte", "8D6A46"), 0.04), box("board", (13.0, 0.2, 11.2), (0, 3.0, 0.3), mat("Matte", "F1EBDD"))]))
    bench = [box("top", (70, 5, 0.4), (0, 1.2, -5.72), mat("Matte", "A97C50"), 0.04), box("edge", (70, 0.1, 0.5), (0, -1.32, -5.75), mat("Matte", "86603C"))]
    join("Bench", bench)
    tools, grey, red = [], mat("Metal", "9AA5B1"), mat("Paint", "C2410C")
    for x in (-10.2, 10.2):
        tools += [box("board", (4.6, 0.12, 6.4), (x, 3.2, 1.6), mat("Matte", "B9C7C5"), 0.03)]
    for x, h in ((-11.5, 2.6), (-10.6, 2.2), (-9.8, 1.8)):
        tools += [box("spanner", (0.22, 0.1, h), (x, 3.05, 2.4), grey, 0.03), tube("end", 0.3, 0.1, (x, 3.05, 2.4 + h / 2), grey, axis="Y", seg=6), tube("end", 0.24, 0.1, (x, 3.05, 2.4 - h / 2), grey, axis="Y", seg=6)]
    tools += [box("handle", (0.24, 0.16, 2.6), (9.4, 3.05, 1.8), WOOD, 0.03), box("head", (1.1, 0.3, 0.42), (9.4, 3.0, 3.1), mat("Paint", "475569"), 0.05)]
    tools += [box("handle", (0.4, 0.2, 1.0), (11.2, 3.0, 1.0), red, 0.08), tube("driver", 0.07, 1.7, (11.2, 3.0, 2.3), grey, seg=8)]
    for o in back + [join("Tools", tools)]:      # close behind the rods, so that their shadows stay near them
        o.location.y -= 2.3
    things = [tube("tin", 0.7, 1.3, (-8.6, 1.6, -4.9), mat("Paint", "2E86AB"), seg=24), tube("lid", 0.74, 0.12, (-8.6, 1.6, -4.2), STEEL, seg=24), box("box", (2.2, 1.4, 0.9), (9.2, 1.6, -5.07), red, 0.06), box("grip", (1.0, 0.2, 0.14), (9.2, 1.6, -4.4), DARK, 0.04)]
    join("Things", things)


@model
def EuclidRod():
    """A flat steel rod from the origin to (1, 0, 0). Stretch the part Rod along x to make it longer. Its front is just behind y = 0."""
    join("Rod", [box("rod", (1, 0.09, 0.42), (0.5, 0.09, 0), mat("Metal", "A9B4C0")), box("shine", (1, 0.02, 0.07), (0.5, 0.044, 0.1), mat("Metal", "D7DEE6"))], (0, 0, 0))


@model
def EuclidBolt():
    """The round end of two rods with the bolt that holds them together. It faces the viewer."""
    join("Bolt", [tube("end", 0.32, 0.12, (0, 0.09, 0), mat("Metal", "98A4B1"), axis="Y", seg=28), tube("washer", 0.2, 0.03, (0, 0.025, 0), mat("Metal", "D7DEE6"), axis="Y", seg=24), tube("nut", 0.13, 0.02, (0, 0.012, 0), mat("Metal", "8390A0"), axis="Y", seg=6)])


@model
def EuclidClassroom():
    """Room: a classroom wall with a window, a poster and a low cupboard. The cupboard's top is at a height of -6."""
    wall = mat("Matte", "E3E8DC")
    join("Wall", [box("wall", (90, 0.3, 60), (0, 1.5, 6), wall), box("rail", (90, 0.12, 0.3), (0, 1.3, -4.2), mat("Matte", "C9D1BE"))])
    pane, frame = mat("Flat", "CFE8F6"), mat("Matte", "FFFFFF")
    window = [box("pane", (4.6, 0.1, 6.2), (-9.9, 1.32, 1.6), pane)]
    for x in (-12.2, -9.9, -7.6):
        window.append(box("bar", (0.18, 0.16, 6.4), (x, 1.24, 1.6), frame, 0.02))
    window += [box("bar", (4.8, 0.16, 0.18), (-9.9, 1.24, z), frame, 0.02) for z in (-1.5, 1.6, 4.7)]
    join("Window", window)
    poster = [box("paper", (3.6, 0.05, 4.8), (9.7, 1.3, 1.6), mat("Matte", "FDF6E3"))]
    for z, w, c in ((3.2, 2.6, "1D4ED8"), (2.4, 2.0, "94A3B8"), (1.9, 2.4, "94A3B8")):
        poster.append(box("line", (w, 0.03, 0.22), (9.7, 1.26, z), mat("Matte", c)))
    poster += [tube("circle", 1.0, 0.03, (9.7, 1.26, 0.4), mat("Matte", "F2B134"), axis="Y", seg=28), tube("circle", 0.86, 0.04, (9.7, 1.25, 0.4), mat("Matte", "FDF6E3"), axis="Y", seg=28)]
    join("Poster", poster)
    join("Cupboard", [box("top", (70, 3, 0.3), (0, 0.2, -6.2), mat("Matte", "B98B56"), 0.04), box("front", (70, 2.6, 4), (0, 0.4, -8.3), mat("Matte", "D8B98A"))])
    books, x = [], -10.6
    for w, h, c in ((0.5, 1.7, "DC2626"), (0.4, 1.9, "1D4ED8"), (0.6, 1.6, "047857"), (0.45, 1.8, "F2B134"), (0.5, 1.5, "7C3AED")):
        books.append(box("book", (w, 1.2, h), (x, 0.3, -6.05 + h / 2), mat("Matte", c), 0.02))
        x += w + 0.04
    join("Books", books + [lathe("pot", [(0, 0), (0.55, 0), (0.75, 1.0), (0.6, 1.0), (0.5, 0.8), (0, 0.8)], mat("Matte", "C2653A"), at=(9.6, 0.3, -6.05), seg=20)] + [ball("leaf", r, (9.6 + dx, 0.3, z), mat("Matte", "5C8C3F")) for dx, z, r in ((0, -4.4, 0.55), (-0.5, -4.7, 0.4), (0.5, -4.65, 0.42))])


@model
def EuclidPinBoard():
    """A round wooden board that faces the viewer. Its painted circle has a radius of 5, and the origin is its middle."""
    wood, face, mark = mat("Matte", "B98B56"), mat("Matte", "F7F0E0"), mat("Matte", "C9B48F")
    parts = [tube("back", 5.75, 0.3, (0, 0.32, 0), wood, axis="Y", seg=72), tube("face", 5.45, 0.06, (0, 0.16, 0), face, axis="Y", seg=72), tube("hook", 0.12, 0.5, (0, 0.3, 5.5), BRASS, axis="Y", seg=10)]
    for i in range(36):
        c, s = math.cos(math.radians(10 * i)), math.sin(math.radians(10 * i))
        parts.append(tube("hole", 0.055, 0.03, (5.22 * c, 0.125, 5.22 * s), mark, axis="Y", seg=8))
    join("Board", parts)


@model
def EuclidRuler():
    """A brass ruler that faces the viewer. Its upper edge is the x-axis, from -8 to 8. Turn it about the origin."""
    parts = [box("ruler", (16, 0.05, 0.5), (0, 0.045, -0.25), mat("Metal", "D9B65C"), 0.01)]
    for i in range(-31, 32):
        parts.append(box("mark", (0.025, 0.01, 0.24 if i % 2 == 0 else 0.13), (i / 4, 0.015, -0.12 if i % 2 == 0 else -0.065), mat("Matte", "6B4E16")))
    join("Ruler", parts)


@model
def EuclidBuildingSite():
    """Room: a house without a roof. The top of its wall is at a height of -4.55, from -6 to 6."""
    join("Sky", [box("sky", (320, 0.1, 190), (0, 90, 40), mat("Flat", "D3EAF8"))])
    join("Ground", [box("ground", (220, 110, 0.3), (0, 48, -9.7), mat("Matte", "C9B27E")), box("grass", (220, 70, 0.1), (0, 62, -9.55), mat("Matte", "9DB26A"))])
    rnd, brick = random.Random(3), []
    colours = ("C27A55", "B96F4B", "CB8662")
    for row in range(8):
        for i in range(12):
            x = -5.95 + i * 1.08 + (0.54 if row % 2 else 0)
            if x + 0.5 < 6.3:
                brick.append(box("brick", (1.02, 0.6, 0.5), (min(x + 0.5, 5.75), 0.75, -5.0 - row * 0.56), mat("Matte", rnd.choice(colours))))
    join("Wall", [box("mortar", (12.2, 0.55, 4.9), (0, 0.8, -7.05), mat("Matte", "DCCFB8")), box("top", (12.6, 1.0, 0.16), (0, 0.7, -4.66), mat("Matte", "B98B56"), 0.02)] + brick)
    trees = []
    for x, y, h in ((-15, 20, 9), (-20, 26, 11), (13.5, 22, 8), (19, 28, 12), (26, 30, 10)):
        trees.append(tube("trunk", h * 0.045, h * 0.6, (x, y, -9.6 + h * 0.3), mat("Matte", "6B4A2F"), seg=7))
        for dx, dz, r in ((0, 0.74, 0.27), (0.2, 0.6, 0.2), (-0.2, 0.62, 0.21)):
            trees.append(from_bmesh("leaf", lambda bm, r=r, h=h: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=h * r), mat("Matte", "7E9C55"), at=(x + dx * h, y, -9.6 + dz * h)))
    join("Trees", trees)
    houses = []
    for x, w, h, c in ((-30, 9, 4.5, "EADCC6"), (-9, 8, 4, "E2CBB0"), (6, 9, 4.6, "F0E6D8"), (33, 9, 5, "DCC9AE")):
        roof = side_profile("roof", [(-w / 2 - 0.4, 0), (w / 2 + 0.4, 0), (0, 2.6)], 5, mat("Matte", "B05D43"), bevel=0.02)
        roof.location = (x, 52, -9.6 + h)
        houses += [box("house", (w, 4.6, h), (x, 52, -9.6 + h / 2), mat("Matte", c), 0.04), roof]
    join("Houses", houses)


@model
def EuclidBeam():
    """A wooden beam from the origin to (1, 0, 0). Stretch the part Beam along x. Its front is just behind y = 0."""
    join("Beam", [box("beam", (1, 0.3, 0.4), (0.5, 0.2, 0), mat("Matte", "D2A56C")), box("grain", (1, 0.02, 0.03), (0.5, 0.045, 0.09), mat("Matte", "BC8E56")), box("grain", (1, 0.02, 0.02), (0.5, 0.045, -0.08), mat("Matte", "BC8E56"))], (0, 0, 0))


@model
def EuclidLevel():
    """A spirit level that stands on the x-axis with its middle at the origin. Move the part Bubble along x: from -0.3 to 0.3."""
    join("Level", [box("body", (2.2, 0.3, 0.42), (0, 0.2, 0.21), mat("Paint", "F2B705"), 0.03), box("window", (0.92, 0.05, 0.26), (0, 0.04, 0.22), mat("Matte", "F8FAFC")), box("glass", (0.84, 0.05, 0.17), (0, 0.025, 0.22), mat("Matte", "A7E36B"))] + [box("line", (0.025, 0.03, 0.2), (s * 0.13, -0.005, 0.22), DARK) for s in (-1, 1)])
    join("Bubble", [box("bubble", (0.19, 0.03, 0.12), (0, -0.012, 0.22), mat("Matte", "F7FFE8"), 0.012)], (0, 0, 0))


@model
def EuclidVeld():
    """Room: dry veld in metres. The ground is at z = 0."""
    join("Sky", [box("sky", (420, 0.1, 230), (8, 120, 60), mat("Flat", "D9ECF7"))])
    join("Ground", [box("ground", (420, 170, 0.4), (8, 45, -0.22), mat("Matte", "DCC68F")), box("far", (420, 60, 0.1), (8, 95, 0.0), mat("Matte", "C2B877"))])
    rnd, hills, grass = random.Random(9), [], []
    for x, y, r in ((-46, 105, 20), (-15, 112, 26), (22, 108, 18), (48, 104, 24), (80, 110, 22)):
        hills.append(lathe("hill", [(r, -0.2), (r * 0.75, r * 0.16), (r * 0.4, r * 0.3), (0, r * 0.34)], mat("Matte", rnd.choice(("A9B39A", "B4BBA0"))), at=(x, y, 0), seg=18))
    join("Hills", hills)
    for i in range(46):
        x, y = rnd.uniform(-14, 32), rnd.choice((rnd.uniform(-3.4, -2.2), rnd.uniform(5, 30)))
        grass.append(from_bmesh("tuft", lambda bm: bmesh.ops.create_cone(bm, cap_ends=False, segments=5, radius1=rnd.uniform(0.12, 0.25), radius2=0.02, depth=0.5), mat("Matte", rnd.choice(("B9A85C", "A79A50", "C8B66E"))), at=(x, y, 0.2)))
    for x, y, h in ((-12, 34, 5), (4, 48, 6), (24, 40, 5.5), (36, 52, 7)):
        grass += [tube("trunk", 0.16, h * 0.7, (x, y, h * 0.35), mat("Matte", "7A5A3A"), seg=6), from_bmesh("crown", lambda bm, h=h: (bmesh.ops.create_uvsphere(bm, u_segments=12, v_segments=6, radius=1), bmesh.ops.scale(bm, vec=(h * 0.55, h * 0.4, h * 0.13), verts=bm.verts)), mat("Matte", "9AA861"), at=(x, y, h * 0.8))]
    join("Bush", grass)


@model
def EuclidBaobab():
    """A baobab that is exactly 10 high, with its trunk around the z-axis. Scale it to another height."""
    bark, leaf, rnd = mat("Matte", "A58A72"), mat("Matte", "7C9150"), random.Random(2)
    parts = [lathe("trunk", [(0, 0), (1.75, 0), (1.5, 0.5), (1.38, 2.2), (1.42, 4.2), (1.15, 5.6), (0.6, 6.4), (0, 6.6)], bark, seg=20)]
    leaves = []
    for i in range(9):
        a, lean = i * math.tau / 9 + 0.2, rnd.uniform(1.6, 2.9)
        top = (lean * math.cos(a), lean * math.sin(a) * 0.8, rnd.uniform(8.0, 8.9))
        parts.append(pipe("branch", [(0.75 * math.cos(a), 0.6 * math.sin(a), 5.2), (0.6 * top[0], 0.6 * top[1], 7.2), top], 0.17, bark, 6))
        leaves.append(from_bmesh("leaf", lambda bm: (bmesh.ops.create_icosphere(bm, subdivisions=2, radius=rnd.uniform(0.7, 0.95)), bmesh.ops.scale(bm, vec=(1.2, 1.1, 0.62), verts=bm.verts)), leaf, at=top))
    parts.append(pipe("branch", [(0, 0, 6), (0, 0, 9.3)], 0.2, bark, 6))
    leaves.append(from_bmesh("leaf", lambda bm: (bmesh.ops.create_icosphere(bm, subdivisions=2, radius=1), bmesh.ops.scale(bm, vec=(1.3, 1.2, 0.72), verts=bm.verts)), leaf, at=(0, 0, 9.28)))
    join("Trunk", parts)
    join("Leaves", leaves)


@model
def EuclidPole():
    """A red and white measuring pole that is 2 high."""
    join("Pole", [tube("part", 0.06, 0.4, (0, 0, 0.2 + 0.4 * i), mat("Paint", "DC2626" if i % 2 == 0 else "FFFFFF"), seg=12) for i in range(5)])


@model
def EuclidLearner():
    """A learner in a school uniform who looks to the left. The eyes are at a height of 1.5."""
    skin, shirt, grey = mat("Matte", "7B4B2E"), mat("Matte", "FFFFFF"), mat("Matte", "475569")
    parts = [box("shoe", (0.26, 0.11, 0.08), (-0.03, s * 0.08, 0.04), mat("Matte", "17191D"), 0.02) for s in (-1, 1)] + [tube("leg", 0.062, 0.7, (0, s * 0.08, 0.42), grey, seg=10, top=0.075) for s in (-1, 1)]
    parts += [lathe("body", [(0, 0.76), (0.15, 0.76), (0.17, 1.0), (0.165, 1.2), (0.08, 1.31), (0, 1.32)], shirt, seg=18), tube("neck", 0.05, 0.12, (0, 0, 1.34), skin, seg=10), ball("head", 0.125, (0, 0, 1.49), skin)]
    parts += [pipe("arm", [(0, s * 0.17, 1.22), (0.02, s * 0.21, 1.0), (-0.04, s * 0.2, 0.8)], 0.036, skin, 8) for s in (-1, 1)] + [from_bmesh("hair", lambda bm: (bmesh.ops.create_uvsphere(bm, u_segments=14, v_segments=8, radius=0.135), bmesh.ops.scale(bm, vec=(1, 1, 0.62), verts=bm.verts)), mat("Matte", "1C1512"), at=(0.02, 0, 1.55))]
    parts += [ball("eye", 0.018, (-0.12, s * 0.04, 1.5), mat("Matte", "FFFFFF")) for s in (-1, 1)] + [box("tie", (0.02, 0.05, 0.3), (-0.165, 0, 1.1), mat("Matte", "1D4ED8"))]
    join("Learner", parts)


@model
def EuclidStick():
    """A bamboo stick from the origin to (1, 0, 0). Stretch the part Stick along x. Its front is just behind y = 0."""
    def along(name, radius, x0, x1, colour):
        return pipe(name, [(x0, 0.16, 0), (x1, 0.16, 0)], radius, mat("Matte", colour), 12)
    parts = [along("cane", 0.13, 0, 1, "D9B26A")] + [along("joint", 0.155, x - 0.006, x + 0.006, "A97C3C") for x in (0.13, 0.31, 0.5, 0.69, 0.87)]
    join("Stick", parts, (0, 0, 0))


@model
def EuclidKnot():
    """Red string around the place where two sticks cross. It faces the viewer, and the origin is its middle."""
    red, dark = mat("Paint", "DC2626"), mat("Paint", "991B1B")
    parts = [tube("wrap", 0.27, 0.1, (0, 0.05, 0), red, axis="Y", seg=24), tube("middle", 0.13, 0.03, (0, -0.01, 0), dark, axis="Y", seg=18)]
    for r in (0.18, 0.24):
        parts.append(pipe("turn", [(r * math.cos(math.radians(15 * i)), 0.0, r * math.sin(math.radians(15 * i))) for i in range(25)], 0.018, dark, 5))
    join("Knot", parts)


@model
def EuclidKiteShop():
    """Room: the wall of a kite maker, with a pale panel to work on, finished kites on both sides, and a table top at a height of -5.6."""
    join("Wall", [box("wall", (90, 0.3, 60), (0, 1.5, 6), mat("Matte", "DDE7EC")), box("low", (90, 0.06, 7), (0, 1.32, -5), mat("Matte", "C7D6DE")), box("rail", (90, 0.14, 0.16), (0, 1.28, -1.5), mat("Matte", "F8FAFC"))])
    join("Panel", [box("frame", (13.4, 0.2, 11.8), (0, 1.1, 0.3), mat("Matte", "9C6B3E"), 0.04), box("panel", (13.0, 0.2, 11.4), (0, 1.0, 0.3), mat("Matte", "FBF7EC"))])
    join("Table", [box("top", (70, 5, 0.4), (0, -0.7, -5.95), mat("Matte", "B98A5A"), 0.04), box("edge", (70, 0.1, 0.5), (0, -3.22, -5.98), mat("Matte", "8F6539"))])
    string, cane = mat("Matte", "475569"), mat("Matte", "C89B52")
    kites = []
    for x, z, up, down, wide, one, two in ((-10.2, 2.6, 1.5, 3.0, 1.7, "F2B134", "E4572E"), (10.3, 2.4, 2.1, 2.1, 1.6, "2E86AB", "7FC8E8"), (-14.6, 1.6, 1.8, 1.8, 1.8, "059669", "A7E3C4"), (14.7, 1.9, 1.3, 2.7, 1.6, "BE185D", "F9A8D4")):
        for s, c in ((-1, one), (1, two)):
            half = side_profile("paper", [(0, up), (s * wide, 0), (0, -down)], 0.04, mat("Matte", c), bevel=0)
            half.location = (x, 1.1, z)
            kites.append(half)
        kites += [tube("spine", 0.05, up + down, (x, 1.04, z + (up - down) / 2), cane, seg=8), pipe("cross", [(x - wide, 1.03, z), (x + wide, 1.03, z)], 0.05, cane, 8)]
        tail = [(x + 0.32 * math.sin(i * 0.8), 1.08, z - down - 0.22 * i) for i in range(12)]
        kites.append(pipe("tail", tail, 0.025, string, 5))
        for i in (3, 6, 9):
            kites.append(box("bow", (0.5, 0.04, 0.2), tail[i], mat("Matte", one), 0.02))
    join("Kites", kites)
    things = []
    for x, c in ((-9.4, "DC2626"), (-8.1, "1D4ED8")):
        things += [tube("reel", 0.42, 0.7, (x, -0.6, -5.35), mat("Matte", c), seg=22), tube("end", 0.55, 0.1, (x, -0.6, -5.7), WOOD, seg=22), tube("end", 0.55, 0.1, (x, -0.6, -5.0), WOOD, seg=22)]
    for i, c in enumerate(("F2B134", "2E86AB", "E4572E")):
        y, z = -0.6 if i == 2 else -0.9 + 0.6 * i, -4.99 if i == 2 else -5.47
        things.append(pipe("roll", [(8.1, y, z), (11.5, y, z)], 0.28, mat("Matte", c), 18))
    join("Things", things)
