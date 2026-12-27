"""Models that only the Mathematics activities of the topic Trigonometry need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


# ---- helpers
def ring_up(radius, thick, m, at=(0, 0, 0), around=64, sides=8):
    """A round hoop that stands up and faces the viewer."""
    def build(bm):
        rings = []
        for i in range(around):
            a = i * math.tau / around
            rings.append([bm.verts.new(((radius + thick * math.cos(b)) * math.cos(a), thick * math.sin(b), (radius + thick * math.cos(b)) * math.sin(a))) for b in (k * math.tau / sides for k in range(sides))])
        for i in range(around):
            a, b = rings[i], rings[(i + 1) % around]
            for k in range(sides):
                bm.faces.new((a[k], a[(k + 1) % sides], b[(k + 1) % sides], b[k]))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return from_bmesh("hoop", build, m, at=at, smooth=True)


def rod(a, b, radius, m, seg=8):
    return pipe("rod", [a, b], radius, m, seg)


# ---- the big wheel at the harbour. 1 unit is 4 m.
@model
def TrigonometryHarbour():
    """Room: a quay at a harbour below a flat mountain. 1 unit is 4 m. The quay is at z = 0, and the screen stands from x = -1.2 to 11.2."""
    paving, joint, water = mat("Matte", "D5CCBC"), mat("Matte", "BDB3A1"), mat("Paint", "4F9CC4")
    parts = [box("quay", (120, 34, 0.4), (0, -9, -0.2), paving)] + [box("joint", (0.08, 34, 0.02), (x * 4 - 60, -9, 0.005), joint) for x in range(31)] + [box("joint", (120, 0.08, 0.02), (0, y, 0.005), joint) for y in (-6, -1, 4)]
    join("Quay", parts + [box("edge", (120, 0.6, 0.35), (0, 7.8, 0.02), mat("Matte", "8C8374"), 0.05)] + [tube("bollard", 0.22, 0.6, (x, 7.2, 0.3), DARK, seg=12, top=0.3) for x in range(-40, 41, 8)])
    join("Water", [box("water", (400, 78, 0.2), (0, 47, -0.7), water)] + [box("glint", (w, 0.12, 0.02), (x, y, -0.59), mat("Matte", "8CC4DF")) for x, y, w in ((-24, 14, 5), (-9, 19, 7), (12, 13, 6), (22, 21, 8), (3, 26, 9), (-33, 28, 9), (34, 30, 10))])
    town, rnd = [], random.Random(4)
    for i in range(22):
        w, h = rnd.uniform(4, 7.5), rnd.uniform(3.2, 7.5)
        x = -66 + i * 6.2
        town.append(box("block", (w, 5, h), (x, 88, h / 2 - 0.6), mat("Matte", ("E8DCC8", "D8C3A5", "EFE7DA", "C9D3DB", "E3C9B0")[i % 5]), 0.05))
        town += [box("glass", (w * 0.8, 0.1, 0.5), (x, 85.4, 0.7 + k * 1.3), mat("Matte", "6C8CA3")) for k in range(int((h - 1) / 1.3))]
    join("Town", town + [box("shore", (400, 8, 0.6), (0, 87, -0.4), mat("Matte", "A9A08C"))])
    far = side_profile("far", [(-150, -1), (-120, 12), (-96, 17), (-80, 12), (-62, 26), (-48, 33), (-40, 34.5), (34, 34.5), (40, 32), (47, 22), (60, 15), (74, 24), (82, 17), (104, 8), (150, -1)], 1, mat("Matte", "8FA6B5"), at=(0, 118, 0), bevel=0.01)
    near = side_profile("near", [(-150, -1), (-100, 6), (-60, 13), (-30, 17), (0, 15), (30, 18), (60, 9), (100, 6), (150, -1)], 1, mat("Matte", "9DB39E"), at=(0, 112, 0), bevel=0.01)
    join("Mountain", [far, near])
    join("Sky", [box("sky", (560, 0.1, 260), (0, 126, 60), mat("Flat", "CBE6F6"))])
    # The frame that carries the graph
    frame = mat("Paint", "334155")
    join("Screen", [box("post", (0.35, 0.35, 12.4), (x, 0.45, 6.2), frame, 0.04) for x in (-1.15, 11.15)] + [box("bar", (12.65, 0.3, 0.3), (5, 0.45, z), frame, 0.04) for z in (0.1, 12.5)] + [box("foot", (1.4, 1.6, 0.2), (x, 0.45, 0.1), frame, 0.04) for x in (-1.15, 11.15)])


@model
def TrigonometryWheel():
    """A big wheel with a radius of 5, in the same units as its harbour. The axle is the origin and the ground is at z = -5.5. Turn the part Wheel about z."""
    white, blue = mat("Paint", "F1F5F9"), mat("Paint", "94A3B8")
    parts = [ring_up(5, 0.09, white, (0, y, 0)) for y in (0.35, 0.85)] + [ring_up(4.4, 0.05, blue, (0, 0.6, 0), 48, 6)]
    for i in range(24):
        a = i * math.tau / 24
        c, s = math.cos(a), math.sin(a)
        parts += [rod((0.3 * c, y, 0.3 * s), (5 * c, y, 5 * s), 0.03 if i % 2 else 0.05, blue, 6) for y in ((0.35, 0.85) if i % 2 == 0 else (0.6,))]
        parts += [rod((5 * c, 0.35, 5 * s), (5 * c, 0.85, 5 * s), 0.05, white, 6)]
    parts += [tube("hub", 0.5, 0.8, (0, 0.6, 0), mat("Paint", "1D4ED8"), axis="Y", seg=24)]
    join("Wheel", parts, (0, 0, 0))
    leg = mat("Paint", "64748B")
    join("Stand", [rod((0, 1.3, 0), (s * 3.1, 1.9, -5.5), 0.17, leg, 12) for s in (-1, 1)] + [box("foot", (1.2, 1.2, 0.25), (s * 3.1, 1.9, -5.4), DARK, 0.04) for s in (-1, 1)] + [tube("axle", 0.22, 1.0, (0, 1.0, 0), STEEL, axis="Y", seg=16)])


@model
def TrigonometryCabin():
    """A cabin that hangs from the origin. Colour the part Body."""
    join("Hanger", [rod((s * 0.3, 0.6, -0.32), (0, 0.6, 0), 0.03, STEEL, 6) for s in (-1, 1)] + [rod((0, 0.3, 0), (0, 0.9, 0), 0.05, STEEL, 8)])
    join("Body", [box("roof", (0.86, 0.7, 0.12), (0, 0.6, -0.34), mat("Paint", "F8FAFC"), 0.04), box("low", (0.8, 0.66, 0.34), (0, 0.6, -0.92), mat("Paint", "F8FAFC"), 0.06)])
    join("Window", [box("glass", (0.72, 0.58, 0.42), (0, 0.6, -0.58), mat("Matte", "AFCBDD"), 0.02)] + [box("post", (0.05, 0.62, 0.44), (x, 0.6, -0.58), mat("Matte", "475569")) for x in (-0.36, 0, 0.36)])


# ---- the hall of a science centre. The plane of an activity stands at y = 0.
@model
def TrigonometryHall():
    """Room: a hall in a science centre with the floor at z = 0."""
    floor, joint, wall, trim = mat("Matte", "C9A77C"), mat("Matte", "B28F64"), mat("Matte", "E9EEF3"), mat("Matte", "C4D0DB")
    join("Floor", [box("floor", (110, 30, 0.3), (0, -2, -0.15), floor)] + [box("joint", (0.05, 30, 0.01), (x * 1.6 - 54, -2, 0.003), joint) for x in range(69)])
    parts = [box("wall", (110, 0.4, 40), (0, 13, 20), wall), box("skirting", (110, 0.15, 0.6), (0, 12.75, 0.3), trim), box("band", (110, 0.1, 0.35), (0, 12.78, 9.6), mat("Matte", "7FA6D6"))]
    join("Wall", parts)
    views = []
    for x in (-16.5, 16.5, -29, 29):
        views += [box("sky", (7.5, 0.1, 6), (x, 12.75, 5.2), mat("Flat", "CFE8F7")), box("hill", (7.5, 0.05, 1.5), (x, 12.7, 2.95), mat("Matte", "93B38A"))] + [box("frame", (0.22, 0.25, 6.2), (x + d, 12.65, 5.2), trim) for d in (-3.75, 0, 3.75)] + [box("frame", (7.7, 0.25, 0.22), (x, 12.65, z), trim) for z in (2.15, 5.2, 8.25)]
    join("Windows", views)
    side = []
    for x, c in ((-10.6, "8E7CC3"), (10.6, "E0A458")):
        side += [box("plinth", (2.2, 2.2, 1.1), (x, 8.8, 0.55), mat("Matte", "F4F4EE"), 0.06)]
        side += [ball("globe", 0.95, (x, 8.8, 2.1), mat("Paint", c))] if x < 0 else [lathe("cone", [(0, 1.1), (0.9, 1.1), (0, 3.2)], mat("Paint", c), at=(x, 8.8, 0), seg=28)]
    for x, h in ((-21, 2.2), (22, 2.4)):
        side += [tube("pot", 0.6, 1.0, (x, 9.5, 0.5), mat("Matte", "B8613B"), seg=16, top=0.75)] + [ball("bush", h * 0.45, (x + dx, 9.5, 1.2 + h * dz), mat("Matte", "5C8C3F")) for dx, dz in ((0, 0.55), (0.5, 0.3), (-0.5, 0.33))]
    join("Exhibits", side)


@model
def TrigonometryDial():
    """A round board with a scale in degrees, on a stand. Its middle is the origin, its radius is 3.3 and the floor is at z = -4.2. A circle with a radius of 3 fits on it."""
    face, rim, mark = mat("Matte", "FBFCFD"), mat("Paint", "1E3A5F"), mat("Matte", "64748B")
    join("Face", [tube("face", 3.32, 0.16, (0, 0.14, 0), face, axis="Y", seg=72)])
    join("Rim", [ring_up(3.36, 0.1, rim, (0, 0.12, 0), 72)])
    ticks = []
    for i in range(72):
        a, long = i * math.tau / 72, 0.2 if i % 6 == 0 else 0.1
        t = box("tick", (long, 0.02, 0.045 if i % 6 == 0 else 0.025), (0, 0, 0), mark)
        t.data.transform(Matrix.Rotation(-a, 4, "Y") @ Matrix.Translation((3.26 - long / 2, 0.05, 0)))
        ticks.append(t)
    join("Ticks", ticks, (0, 0, 0))
    wood = mat("Matte", "8B5E3C")
    join("Stand", [rod((s * 1.2, 0.5, 0.5), (s * 2.3, 0.7, -4.2), 0.12, wood, 10) for s in (-1, 1)] + [rod((0, 0.6, 2.0), (0, 2.6, -4.2), 0.12, wood, 10), box("shelf", (3.9, 0.16, 0.14), (0, 0.6, -2.95), wood, 0.03)])


@model
def TrigonometryMirror():
    """A tall mirror that stands on edge to the viewer, along z. Its middle is the origin and it is 7.4 high."""
    join("Glass", [box("glass", (0.05, 0.42, 7.0), (0, 0, 0), mat("Metal", "BFE3F2"))])
    frame = mat("Paint", "0E7490")
    join("Frame", [box("side", (0.11, 0.08, 7.4), (0, s * 0.24, 0), frame, 0.02) for s in (-1, 1)] + [box("end", (0.11, 0.54, 0.12), (0, 0, s * 3.65), frame, 0.02) for s in (-1, 1)])


@model
def TrigonometryHand():
    """The hand of a dial from the origin to x = 1. Give the prop the length as its scale. Colour the part Arm."""
    m = mat("Paint", "2563EB")
    join("Arm", [side_profile("arm", [(0, -0.03), (0.9, -0.014), (0.985, 0), (0.9, 0.014), (0, 0.03)], 0.02, m, bevel=0.004), tube("hub", 0.05, 0.05, (0, 0, 0), m, axis="Y", seg=24)], (0, 0, 0))
    join("Pin", [tube("pin", 0.022, 0.08, (0, 0, 0), BRASS, axis="Y", seg=16)], (0, 0, 0))


@model
def TrigonometryLadder():
    """A wide ladder against the wall with four boards for formulae. It stands at the origin. Colour the parts Board1 to Board4."""
    wood, board = mat("Matte", "A97142"), mat("Paint", "E2E8F0")
    join("Rails", [box("rail", (0.18, 0.2, 7.9), (s * 1.75, 0, 3.95), wood, 0.03) for s in (-1, 1)] + [box("rung", (3.5, 0.12, 0.14), (0, 0.05, 0.45 + i * 0.86), wood, 0.03) for i in range(9)])
    for i in range(4):
        z = 1.3 + i * 1.75
        join(f"Board{i + 1}", [box("board", (3.3, 0.14, 1.05), (0, -0.14, z), board, 0.05)])
        anchor(f"Board{i + 1}", 0, -0.24, z)


@model
def TrigonometryBalance():
    """A balance. The beam turns about z at the origin, 2.6 on each side, and the floor is at z = -3.3. Move the pans with the ends of the beam."""
    iron, gold = mat("Paint", "334155"), mat("Metal", "D4A73C")
    beam = side_profile("beam", [(-2.65, -0.05), (0, -0.16), (2.65, -0.05), (2.65, 0.05), (0, 0.2), (-2.65, 0.05)], 0.16, gold, bevel=0.03)
    join("Beam", [beam] + [ball("end", 0.1, (s * 2.6, 0, 0), gold) for s in (-1, 1)] + [tube("nut", 0.2, 0.26, (0, 0, 0), iron, axis="Y", seg=20), box("needle", (0.05, 0.05, 0.75), (0, -0.12, -0.45), RED)], (0, 0, 0))
    join("Stand", [lathe("post", [(0, -3.3), (1.05, -3.3), (1.05, -3.16), (0.35, -3.02), (0.13, -2.7), (0.11, -0.3), (0.16, -0.1), (0, -0.1)], iron, seg=28), side_profile("scale", [(0.62 * math.sin(a), -0.62 * math.cos(a) - 0.2) for a in [k * 0.12 - 0.72 for k in range(13)]] + [(0.78 * math.sin(a), -0.78 * math.cos(a) - 0.2) for a in [0.72 - k * 0.12 for k in range(13)]], 0.05, mat("Matte", "F8FAFC"), at=(0, 0.12, 0), bevel=0.01)])
    for name in ("PanLeft", "PanRight"):
        x = -2.6 if name == "PanLeft" else 2.6
        join(name, [lathe("pan", [(0, -1.86), (0.95, -1.8), (1.2, -1.62), (1.24, -1.64), (0.98, -1.86), (0, -1.94)], gold, at=(x, 0, 0), seg=36)] + [rod((x, 0, -0.02), (x + 1.16 * math.cos(a), 1.16 * math.sin(a), -1.64), 0.018, iron, 6) for a in (0.5, math.pi - 0.5, math.pi * 1.5)], (x, 0, 0))


@model
def TrigonometryPlinth():
    """A long, low plinth on the floor of the hall, for the wire coil. Its top is at z = 1."""
    join("Plinth", [box("base", (11.6, 4.4, 0.86), (0, 0, 0.43), mat("Matte", "F1F5F9"), 0.05), box("top", (12, 4.8, 0.14), (0, 0, 0.93), mat("Matte", "1E3A5F"), 0.04)])


# ---- a sewing workshop. The cloth is the plane of the graph, from x = -7 to 7 and 8.6 high.
@model
def TrigonometryWorkshop():
    """Room: a workshop that prints wave patterns on cloth. The floor is at z = -1."""
    floor, joint, wall = mat("Matte", "B9A68C"), mat("Matte", "A39077"), mat("Matte", "F0E6D8")
    join("Floor", [box("floor", (90, 25, 0.3), (0, -1.5, -1.15), floor)] + [box("joint", (90, 0.05, 0.01), (0, y * 2 - 13, -0.997), joint) for y in range(12)])
    parts = [box("wall", (90, 0.4, 34), (0, 11, 16), wall), box("band", (90, 0.1, 0.5), (0, 10.76, 11.5), mat("Matte", "C2683C"))]
    for i in range(46):                                     # a border of triangles, as on painted houses
        t = side_profile("tri", [(-0.95, 0), (0.95, 0), (0, 1.1)], 0.08, mat("Matte", ("2563EB", "E0A458", "0F766E")[i % 3]), bevel=0.005)
        t.location = (i * 2 - 45, 10.72, 11.8)
        parts.append(t)
    join("Wall", parts)
    rolls, colours = [], ("DC2626", "1D4ED8", "F59E0B", "047857", "7C3AED", "0E7490")
    for s in (-1, 1):
        rolls += [box("shelf", (6.2, 1.8, 0.14), (s * 13, 9.6, z), WOOD, 0.02) for z in (0.6, 3.2, 5.8)] + [box("side", (0.14, 1.8, 7.8), (s * 13 + d, 9.6, 2.9), WOOD, 0.02) for d in (-3.1, 3.1)]
        for z in (0.67, 3.27, 5.87):
            rolls += [tube("roll", 0.42, 1.9, (s * 13 - 2.4 + k * 0.96, 9.5, z + 0.95), mat("Matte", colours[(k + int(z) + (s > 0)) % 6]), seg=18) for k in range(6)]
    join("Rolls", rolls)


@model
def TrigonometryPrinter():
    """The frame of the pattern machine, around a cloth from x = -7.2 to 7.2 and z = -0.35 to 8.3. The part Arm slides along x and the part Pen along z, both from 0."""
    frame, dark = mat("Paint", "334155"), mat("Paint", "0F766E")
    join("Frame", [box("post", (0.3, 0.4, 10.2), (s * 7.9, 0.4, 4.1), frame, 0.05) for s in (-1, 1)] + [box("rail", (16.1, 0.3, 0.26), (0, 0.4, z), frame, 0.04) for z in (-0.85, 9.05)] + [box("foot", (0.9, 2.0, 0.2), (s * 7.9, 0.4, -0.9), frame, 0.04) for s in (-1, 1)])
    join("Arm", [box("bar", (0.12, 0.1, 9.9), (0, 0.3, 4.1), STEEL, 0.02), box("slide", (0.7, 0.5, 0.45), (0, 0.4, 9.05), dark, 0.06), box("slide", (0.7, 0.5, 0.45), (0, 0.4, -0.85), dark, 0.06)], (0, 0, 0))
    join("Pen", [box("holder", (0.5, 0.24, 0.42), (0, 0.24, 0), dark, 0.05)], (0, 0, 0))


# ---- a farm in the Karoo, seen from a hill. 1 unit is 10 m, and the camp lies around x = 6, y = 4.
@model
def TrigonometryVeld():
    """Room: flat veld with a wind pump, a house, sheep and hills. The ground is at z = 0."""
    veld, light, bush = mat("Matte", "C9B77F"), mat("Matte", "D3C28E"), mat("Matte", "7E8B4E")
    rnd = random.Random(21)
    parts = [box("veld", (170, 90, 0.2), (6, 30, -0.11), veld)]
    for i in range(26):
        x, y, r = rnd.uniform(-26, 38), rnd.uniform(-7, 30), rnd.uniform(1.2, 3)
        parts.append(tube("patch", r, 0.02, (x, y, -0.006), light, seg=14))
    join("Ground", parts)
    bushes = []
    for i in range(70):
        x, y = rnd.uniform(-24, 36), rnd.uniform(-6, 34)
        if -2.5 < x < 16.5 and -3 < y < 13:
            continue
        r = rnd.uniform(0.12, 0.34)
        bushes.append(from_bmesh("bush", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r), bush, at=(x, y, r * 0.5)))
    join("Bushes", bushes)
    steel = mat("Paint", "94A3B8")
    x0, y0 = 1.0, 17
    pump = [rod((x0 + sx * 0.6, y0 + sy * 0.6, 0), (x0 + sx * 0.08, y0 + sy * 0.08, 4), 0.045, steel, 6) for sx in (-1, 1) for sy in (-1, 1)]
    pump += [box("tail", (0.05, 1.1, 0.5), (x0 + 0.1, y0 + 0.75, 4.15), mat("Paint", "DC2626"))]
    for k in range(12):
        a = k * math.tau / 12
        b = box("blade", (0.2, 0.03, 0.62), (0, 0, 0), steel)
        b.data.transform(Matrix.Translation((x0, y0 - 0.2, 4.1)) @ Matrix.Rotation(a, 4, "Y") @ Matrix.Translation((0, 0, 0.6)))
        pump.append(b)
    pump += [lathe("tank", [(0, 0), (1.0, 0), (1.0, 0.9), (0.93, 0.9), (0.93, 0.7), (0, 0.7)], mat("Matte", "B7BEC7"), at=(x0 + 2.4, y0, 0), seg=24)]
    join("WindPump", pump)
    house = [box("house", (4.2, 2.6, 1.5), (13.5, 19, 0.75), mat("Matte", "F3EBDD"), 0.04), box("porch", (4.2, 0.9, 0.08), (13.5, 17.3, 1.25), mat("Matte", "9A4B33"))]
    roof = side_profile("roof", [(-2.4, 0), (2.4, 0), (1.5, 1.1), (-1.5, 1.1)], 3.0, mat("Matte", "A9442C"), bevel=0.02)
    roof.location = (13.5, 19, 1.5)
    house += [roof] + [box("door", (0.5, 0.05, 1.0), (13.5, 17.68, 0.5), WOOD)] + [box("glass", (0.6, 0.05, 0.5), (13.5 + s * 1.3, 17.68, 0.85), mat("Matte", "4B6E8A")) for s in (-1, 1)]
    house += [tube("post", 0.04, 1.25, (13.5 + s * 1.95, 16.95, 0.62), WHITE, seg=8) for s in (-1, 1)]
    join("House", house)
    sheep = []
    for i in range(9):
        x, y = 6 + rnd.uniform(-3.4, 3.4), 15.2 + rnd.uniform(-0.8, 2.6)
        sheep += [ball("wool", 0.2, (x, y, 0.3), mat("Matte", "F5F1E8")), ball("wool", 0.17, (x + 0.16, y, 0.3), mat("Matte", "F5F1E8")), ball("head", 0.09, (x + 0.38, y, 0.38), DARK)] + [tube("leg", 0.025, 0.2, (x + d, y, 0.1), DARK, seg=5) for d in (-0.06, 0.2)]
    join("Sheep", sheep)
    hills = [side_profile("hill", pts, 0.6, mat("Matte", c), at=(6, y, 0), bevel=0.01) for pts, c, y in (([(-80, -1), (-50, 5), (-38, 8), (-22, 8), (-14, 3), (2, 3.5), (14, 9), (30, 9), (38, 4), (60, 6), (80, -1)], "A99B7D", 72), ([(-80, -1), (-60, 3), (-30, 4.5), (-8, 2), (20, 4), (44, 2.4), (62, 4.6), (80, -1)], "B7A67C", 64))]
    join("Hills", hills)
    join("Sky", [box("sky", (300, 0.1, 120), (6, 82, 30), mat("Flat", "CDE6F5"))])


@model
def TrigonometryPole():
    """A surveyor's pole that stands on the origin, 1.5 high. Colour the part Flag."""
    red, white = mat("Paint", "DC2626"), mat("Paint", "F8FAFC")
    join("Pole", [tube("band", 0.05, 0.25, (0, 0, 0.125 + i * 0.25), red if i % 2 else white, seg=10) for i in range(6)] + [lathe("foot", [(0, 0), (0.16, 0), (0.14, 0.05), (0, 0.06)], DARK, seg=14)])
    join("Flag", [box("flag", (0.52, 0.03, 0.32), (0.3, 0, 1.33), red)])


# ---- level ground around a tower, seen from any side. 1 unit is 10 m, and the tower stands at the origin.
def ring_wall(name, radius, heights, thick, m, low=-1.0):
    """A closed wall around the origin that is seen from the inside. Its top follows the heights."""
    def build(bm):
        n, rings = len(heights), []
        for i, h in enumerate(heights):
            a = i * math.tau / n
            c, s = math.cos(a), math.sin(a)
            rings.append([bm.verts.new((r * c, r * s, z)) for r, z in ((radius, low), (radius, h), (radius + thick, h), (radius + thick, low))])
        for i in range(n):
            a, b = rings[i], rings[(i + 1) % n]
            for k in range(4):
                bm.faces.new((a[k], a[(k + 1) % 4], b[(k + 1) % 4], b[k]))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return from_bmesh(name, build, m)


@model
def TrigonometryPlain():
    """Room: a level plain near Kuruman, with camel thorn trees, a village and low hills all around. The ground is at z = 0. Nothing high stands within 36 units of the origin."""
    rnd = random.Random(8)
    join("Ground", [tube("ground", 96, 0.2, (0, 0, -0.11), mat("Matte", "CDB787"), seg=64)] + [tube("patch", r, 0.02, (d * math.cos(a), d * math.sin(a), -0.006), mat("Matte", "D7C497"), seg=16) for d, a, r in ((14 + i % 4 * 13, i * math.tau / 28 + rnd.uniform(-0.05, 0.05), rnd.uniform(1.5, 3.2)) for i in range(28))])
    bushes, green = [], mat("Matte", "7E8B4E")
    for _ in range(90):
        d, a, r = rnd.uniform(11, 46), rnd.uniform(0, math.tau), rnd.uniform(0.1, 0.24)
        bushes.append(from_bmesh("bush", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r), green, at=(d * math.cos(a), d * math.sin(a), r * 0.4)))
    join("Bushes", bushes)
    trees, leaf, bark = [], mat("Matte", "6B7F3A"), mat("Matte", "6B4F35")
    for i in range(34):
        d, a, k = rnd.uniform(40, 70), (i + rnd.uniform(-0.3, 0.3)) * math.tau / 34, rnd.uniform(0.8, 1.5)
        x, y = d * math.cos(a), d * math.sin(a)
        trees.append(tube("trunk", 0.12 * k, 1.3 * k, (x, y, 0.65 * k), bark, seg=6))
        for dx, dy, z, r in ((0, 0, 1.6, 1.2), (0.8, 0.2, 1.35, 0.8), (-0.75, -0.2, 1.4, 0.85)):
            trees.append(from_bmesh("crown", lambda bm, r=r * k: (bmesh.ops.create_uvsphere(bm, u_segments=9, v_segments=5, radius=r), bmesh.ops.scale(bm, vec=(1, 1, 0.42), verts=bm.verts)), leaf, at=(x + dx * k, y + dy * k, z * k), smooth=True))
    join("Trees", trees)
    houses = []
    for i in range(13):
        x, y = -21 + i * 3.6 + rnd.uniform(-0.5, 0.5), 47 + rnd.uniform(-3, 3)
        houses += [box("house", (2.2, 1.8, 1.1), (x, y, 0.55), mat("Matte", ("F3EBDD", "E7D3B1", "D9E3E8", "F0D9C9")[i % 4])), box("roof", (2.5, 2.1, 0.14), (x, y, 1.17), mat("Matte", ("9A4B33", "64748B")[i % 2])), box("door", (0.35, 0.05, 0.75), (x + 0.4, y - 0.92, 0.38), WOOD), box("glass", (0.45, 0.05, 0.35), (x - 0.4, y - 0.92, 0.65), mat("Matte", "4B6E8A"))]
    join("Village", houses)
    n = 72
    def ridge(size, *waves):
        return [size * (1 + sum(k * math.sin(f * i * math.tau / n + p) for f, k, p in waves)) for i in range(n)]
    join("Hills", [ring_wall("hill", 80, ridge(3.4, (3, 0.5, 1), (7, 0.3, 2), (13, 0.12, 0)), 1, mat("Matte", "B3A37D")), ring_wall("far", 86, ridge(6, (2, 0.45, 0.4), (5, 0.3, 3), (11, 0.1, 1)), 1, mat("Matte", "A3A69B"))])
    join("Sky", [ring_wall("sky", 93, [45] * 48, 1, mat("Flat", "CDE6F5"))])


@model
def TrigonometryTower():
    """A slim cellphone tower at the origin. The part Mast is 1 unit high: stretch it. The part Head has its tip at the origin: move it to the top."""
    steel, red = mat("Paint", "94A3B8"), mat("Paint", "DC2626")
    def corner(k, z):
        r = 0.15 - 0.09 * z
        return (r * math.cos(k * math.tau / 3 + 0.5), r * math.sin(k * math.tau / 3 + 0.5), z)
    parts, levels = [], 8
    for k in range(3):
        parts.append(rod(corner(k, 0), corner(k, 0.985), 0.016, steel, 6))
        for i in range(levels):
            parts.append(rod(corner(k + i % 2, i / levels), corner(k + 1 - i % 2, (i + 1) / levels), 0.008, steel, 5))
    join("Mast", parts, (0, 0, 0))
    join("Head", [rod((0, 0, -0.55), (0, 0, 0), 0.018, red, 6)] + [box("panel", (0.09, 0.05, 0.42), (0.17 * math.cos(a), 0.17 * math.sin(a), -0.62), WHITE, 0.01) for a in (0.5, 2.6, 4.7)] + [rod((0, 0, -0.62), (0.17 * math.cos(a), 0.17 * math.sin(a), -0.62), 0.012, steel, 5) for a in (0.5, 2.6, 4.7)], (0, 0, 0))
    join("Base", [box("base", (0.44, 0.44, 0.03), (0, 0, 0.01), mat("Matte", "B9BEC5"), 0.005)])


@model
def TrigonometryObserver():
    """A person who looks to +x through a theodolite. The instrument stands on the origin. 1.05 units high, much larger than real. Colour the part Shirt."""
    skin, legs = mat("Matte", "7A4B2E"), mat("Matte", "334155")
    white = mat("Matte", "FFFFFF")
    x = -0.5
    join("Shirt", [lathe("shirt", [(0, 0.45), (0.13, 0.45), (0.15, 0.6), (0.14, 0.74), (0.06, 0.8), (0, 0.8)], white, at=(x, 0, 0), seg=14)] + [rod((x + 0.02, s * 0.15, 0.73), (x + 0.2, s * 0.15, 0.6), 0.045, white, 8) for s in (-1, 1)], (0, 0, 0))
    join("Body", [ball("head", 0.115, (x + 0.02, 0, 0.92), skin), ball("hair", 0.12, (x - 0.015, 0, 0.945), mat("Matte", "1B1512"))] + [tube("leg", 0.055, 0.42, (x, s * 0.07, 0.24), legs, seg=8) for s in (-1, 1)] + [rod((x + 0.2, s * 0.15, 0.6), (x + 0.42, s * 0.07, 0.68), 0.032, skin, 6) for s in (-1, 1)] + [box("shoe", (0.18, 0.09, 0.06), (x + 0.03, s * 0.07, 0.03), DARK, 0.01) for s in (-1, 1)])
    join("Theodolite", [rod((0, 0, 0.62), (0.17 * math.cos(a), 0.17 * math.sin(a), 0), 0.016, YELLOW, 6) for a in (0, 2.1, 4.2)] + [tube("plate", 0.06, 0.04, (0, 0, 0.64), DARK, seg=12), box("body", (0.1, 0.12, 0.14), (0, 0, 0.73), YELLOW, 0.015), rod((-0.09, 0, 0.72), (0.12, 0, 0.8), 0.028, DARK, 8)])


# ---- a kitchen table with matches, seen from above. 1 unit is the length of one match. The shapes lie around the origin.
@model
def TrigonometryTable():
    """Room: a table with a dark cloth in a kitchen. The cloth is at z = 0, and the things on the table stand behind y = 9."""
    top, edge, cloth, hem = mat("Matte", "A9794A"), mat("Matte", "855A33"), mat("Matte", "1F4E4A"), mat("Matte", "E0A458")
    join("Table", [box("top", (44, 32, 0.8), (3, 3, -0.45), top, 0.15)] + [box("plank", (44, 0.05, 0.01), (3, y * 4 - 13 + 4, -0.045), edge) for y in range(8)] + [box("leg", (1.6, 1.6, 16), (3 + s * 19, 3 + t * 13, -8.8), edge) for s in (-1, 1) for t in (-1, 1)])
    join("Cloth", [box("cloth", (34, 21, 0.04), (3, 2.5, -0.03), cloth)] + [box("hem", (33, 0.16, 0.02), (3, 2.5 + s * 9.9, -0.012), hem) for s in (-1, 1)] + [box("hem", (0.16, 20, 0.02), (3 + s * 16.4, 2.5, -0.012), hem) for s in (-1, 1)])
    mug = mat("Paint", "3B82F6")
    join("Mug", [lathe("mug", [(0, 0), (1.0, 0), (1.0, 2.1), (0.9, 2.1), (0.9, 1.5), (0, 1.5)], mug, at=(-6, 15, 0), seg=28), lathe("tea", [(0, 1.52), (0.9, 1.52)], mat("Matte", "8A4B22"), at=(-6, 15, 0), seg=24), pipe("ear", [(-5.05, 15, 1.7), (-4.4, 15, 1.6), (-4.4, 15, 0.6), (-5.05, 15, 0.45)], 0.12, mug, 8)])
    join("Candle", [lathe("dish", [(0, 0), (1.1, 0), (1.3, 0.3), (1.2, 0.3), (1.0, 0.1), (0, 0.1)], STEEL, at=(11, 15, 0), seg=28), tube("wax", 0.42, 3, (11, 15, 1.6), mat("Matte", "F8F1DC"), seg=18), tube("wick", 0.03, 0.3, (11, 15, 3.2), DARK, seg=6)])
    join("Floor", [box("floor", (140, 110, 0.4), (3, 10, -17), mat("Matte", "C9B79C"))])
    join("Wall", [box("wall", (140, 0.5, 70), (3, 52, 18), mat("Matte", "F0E6D8")), box("tiles", (140, 0.3, 14), (3, 51.6, -8), mat("Matte", "8FB3AE"))])


@model
def TrigonometryMatch():
    """A match from the origin to x = 1, lying on z = 0. The head is at x = 1."""
    join("Stick", [box("stick", (0.93, 0.062, 0.062), (0.465, 0, 0.032), mat("Matte", "F6E3B4"), 0.008)])
    head = ball("head", 0.062, (0, 0, 0), mat("Matte", "DC2626"))
    head.data.transform(Matrix.Diagonal((1.5, 1, 1, 1)))
    head.location = (0.915, 0, 0.062)
    join("Head", [head])


@model
def TrigonometryMatchbox():
    """A matchbox of 1.25 by 0.85 around the origin, lying on z = 0."""
    join("Box", [box("box", (1.25, 0.82, 0.32), (0, 0, 0.16), mat("Matte", "F59E0B"), 0.015), box("strip", (1.2, 0.01, 0.22), (0, -0.412, 0.16), mat("Matte", "5B2C1A")), box("label", (0.95, 0.56, 0.006), (0, 0, 0.322), mat("Matte", "FFF7ED"))] + [box("line", (0.6, 0.05, 0.006), (-0.08, y, 0.327), mat("Matte", "DC2626")) for y in (-0.12, 0.0, 0.12)] + [ball("dot", 0.07, (0.32, 0, 0.3), mat("Matte", "DC2626"))])
