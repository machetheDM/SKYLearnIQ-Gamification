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


def leafy(x, y, h, leaf, bark):
    """A round garden tree."""
    parts = [tube("trunk", h * 0.045, h * 0.5, (x, y, h * 0.25), bark, seg=7, top=h * 0.03)]
    for dx, dy, dz, r in ((0, 0, 0.72, 0.27), (0.2, 0.05, 0.58, 0.2), (-0.21, 0.02, 0.6, 0.21), (0.03, -0.16, 0.56, 0.19)):
        parts.append(from_bmesh("leaf", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=h * r), leaf, at=(x + dx * h, y + dy * h, dz * h)))
    return parts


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
    join("Floor", [box("floor", (110, 60, 0.3), (0, 0, -0.15), floor)] + [box("joint", (0.05, 60, 0.01), (x * 1.6 - 54, 0, 0.003), joint) for x in range(69)])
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


# ---- the corkscrew of a fun park. The coil comes towards the viewer: its axis is y, its radius is 3 and its middle is 4.4 above the ground.
@model
def TrigonometryFunPark():
    """Room: a fun park with sky on all sides, because the learner looks along the coil, from its side and from above."""
    lawn, path, bark = mat("Matte", "8DB968"), mat("Matte", "D9CFBD"), mat("Matte", "6B4A2F")
    join("Ground", [box("lawn", (150, 150, 0.2), (0, 0, -0.12), lawn), box("path", (150, 5, 0.04), (0, 15, -0.01), path), box("path", (5, 150, 0.04), (17, 0, -0.01), path)])
    rnd, trees = random.Random(9), []
    for i in range(16):
        a = i * math.tau / 16 + 0.1
        if 3.6 < a < 5.8:
            continue
        trees += leafy(rnd.uniform(27, 33) * math.cos(a), rnd.uniform(27, 33) * math.sin(a), rnd.uniform(6, 9), mat("Matte", ("4E7F3A", "5C8C3F", "44743A")[i % 3]), bark)
    join("Trees", trees)
    tents = []
    for x, y, c, r in ((-12, 24, "DC2626", 4), (8, 27, "2563EB", 4.6), (28, 5, "DC2626", 4.4), (27, -7, "F59E0B", 3.6)):
        white = mat("Matte", "F8FAFC")
        for k in range(12):
            a, b = k * math.tau / 12, (k + 1) * math.tau / 12
            def wedge(bm, a=a, b=b, r=r):
                p = [bm.verts.new(q) for q in ((r * math.cos(a), r * math.sin(a), 0), (r * math.cos(b), r * math.sin(b), 0), (r * math.cos(b), r * math.sin(b), r * 0.55), (r * math.cos(a), r * math.sin(a), r * 0.55), (0, 0, r * 1.35))]
                bm.faces.new((p[0], p[1], p[2], p[3])); bm.faces.new((p[3], p[2], p[4]))
            tents.append(from_bmesh("tent", wedge, mat("Matte", c) if k % 2 else white, at=(x, y, 0)))
        tents += [rod((x, y, r * 1.3), (x, y, r * 1.3 + 1.2), 0.06, DARK, 6), box("flag", (0.9, 0.04, 0.5), (x + 0.48, y, r * 1.3 + 0.95), mat("Matte", c))]
    join("Tents", tents)
    sky = mat("Flat", "CDE8F7")
    join("Sky", [box("sky", (190, 0.1, 120), (0, 80, 40), sky), box("sky", (0.1, 190, 120), (80, 0, 40), sky), box("sky", (0.1, 190, 120), (-80, 0, 40), sky), box("sky", (190, 0.1, 120), (0, -80, 40), sky)])


@model
def TrigonometryArch():
    """A steel arch that holds the corkscrew. The origin is on the axis of the coil, and the ground is at z = -4.4."""
    steel = mat("Paint", "94A3B8")
    join("Arch", [ring_up(3.45, 0.1, steel, around=48)] + [rod((s * 2.2, 0, -2.66), (s * 3.2, 0, -4.4), 0.12, steel, 10) for s in (-1, 1)] + [box("foot", (0.9, 0.9, 0.18), (s * 3.2, 0, -4.32), DARK, 0.03) for s in (-1, 1)])


@model
def TrigonometryCart():
    """A small cart whose wheels stand on the origin. It drives along -y."""
    red = mat("Paint", "E11D48")
    join("Body", [box("tub", (0.62, 0.95, 0.3), (0, 0, 0.27), red, 0.07), box("nose", (0.5, 0.3, 0.2), (0, -0.58, 0.23), red, 0.06), box("back", (0.56, 0.1, 0.34), (0, 0.38, 0.52), mat("Matte", "1F2937"), 0.03)])
    join("Wheels", [tube("wheel", 0.09, 0.7, (0, y, 0.09), DARK, axis="Y", seg=12) for y in (0,)] + [box("axle", (0.7, 0.12, 0.12), (0, y, 0.09), DARK, 0.03) for y in (-0.38, 0.38)])


# ---- a sewing workshop. The cloth is the plane of the graph, from x = -7 to 7 and 8.6 high.
@model
def TrigonometryWorkshop():
    """Room: a workshop that prints wave patterns on cloth. The floor is at z = -1."""
    floor, joint, wall = mat("Matte", "B9A68C"), mat("Matte", "A39077"), mat("Matte", "F0E6D8")
    join("Floor", [box("floor", (90, 50, 0.3), (0, 0, -1.15), floor)] + [box("joint", (90, 0.05, 0.01), (0, y * 2 - 20, -0.997), joint) for y in range(20)])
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
