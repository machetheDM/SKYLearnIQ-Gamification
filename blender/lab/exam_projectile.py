"""Models that only the projectile exam problems need. See docs/lab-authoring.md.

These are places, so 1 unit is 1 m, except in the scene of the rising balloon, where it is 5 m.
"""
import random

from shapes import *  # noqa: F401,F403
from lab.kit import *  # noqa: F401,F403

SKY, HAZE, STONE = mat("Flat", "BFE0F5"), mat("Flat", "9DBBA6"), mat("Matte", "8B8378")
CONCRETE, PANE, CLOUD = mat("Matte", "C3C7CA"), mat("Matte", "3B5A73"), mat("Flat", "EEF7FD")


def plate(points, y, m):
    """An upright plate from (x, z) points, facing the viewer. Its back is smaller, so that its sides never show edge-on."""
    mx, mz = sum(p[0] for p in points) / len(points), sum(p[1] for p in points) / len(points)

    def build(bm):
        a, b = ([bm.verts.new((mx + (x - mx) * k, y + d, mz + (z - mz) * k)) for x, z in points] for d, k in ((0, 1), (1.5, 0.8)))
        n, ends = len(points), [bm.faces.new(a), bm.faces.new(b)]
        for i in range(n):
            bm.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))
        bm.normal_update()
        bmesh.ops.triangulate(bm, faces=ends)
    return from_bmesh("plate", build, m)


def sky(clouds):
    box("Sky", (300, 0.1, 180), (0, 70, 40), SKY)
    puffs = []
    for x, z, s in clouds:
        for dx, dz, r in ((0, 0, 1), (1.3, -0.25, 0.75), (-1.35, -0.3, 0.7), (0.5, 0.35, 0.8)):
            puffs.append(plate([(x + s * (dx + 1.5 * r * math.cos(a * math.tau / 18)), z + s * max(-0.45, dz + 0.72 * r * math.sin(a * math.tau / 18))) for a in range(18)], 69 - 0.05 * len(puffs), CLOUD))
    join("Clouds", puffs)


def rock(x, y, r, seed):
    rnd = random.Random(seed)

    def build(bm):
        bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r)
        for v in bm.verts:
            v.co *= rnd.uniform(0.75, 1.15)
            v.co.z *= 0.6
    return from_bmesh("rock", build, STONE, at=(x, y, r * 0.2))


def beam(a, b, r, m, seg=6):
    return pipe("beam", [a, b], r, m, seg)


@model
def ProjectileVeld():
    """Room: open veld with a gravel road and flat-topped koppies far away."""
    grass, dry, road = mat("Matte", "C7B567"), mat("Matte", "A99A4E"), mat("Matte", "D8C3A0")
    rnd = random.Random(4)
    tufts = []
    for i in range(70):
        x, y = rnd.uniform(-34, 34), rnd.choice((rnd.uniform(3, 30), rnd.uniform(-9, -3)))
        tufts.append(tube("tuft", rnd.uniform(0.15, 0.32), rnd.uniform(0.2, 0.45), (x, y, 0.12), dry, seg=5, top=0.02))
    join("Ground", [box("veld", (160, 100, 0.2), (0, 20, -0.1), grass), box("road", (160, 2.6, 0.04), (0, 8.5, 0.0), road), *[box("rut", (160, 0.25, 0.02), (0, y, 0.022), mat("Matte", "BFA87F")) for y in (7.9, 9.1)]])
    join("Tufts", tufts)
    join("Rocks", [rock(*r) for r in ((-9, 4, 0.5, 1), (-8.2, 4.4, 0.35, 2), (11, 3.2, 0.45, 3), (17, 12, 0.8, 4), (-20, 13, 0.9, 5), (5, 14, 0.5, 6))])
    join("Koppies", [plate([(-90, -3), (-90, 5), (-62, 6), (-54, 13), (-34, 13.3), (-28, 7), (-12, 4.5), (6, 5), (13, 10), (19, 10.2), (25, 5), (44, 5), (52, 15), (76, 15.4), (84, 7), (110, 6), (110, -3)], 60, mat("Flat", "B79C86")),
                     plate([(-90, -3), (-90, 3), (-40, 4), (-20, 7.5), (-10, 7.7), (-3, 3.2), (30, 2.8), (42, 5), (70, 4), (110, 3), (110, -3)], 52, mat("Flat", "A98C6C"))])
    sky([(-30, 38, 3.2), (24, 47, 3.8), (46, 30, 2.6), (-6, 60, 3)])


@model
def ProjectileField():
    """Room: a school sports field with white lines, a stand and hills."""
    green, stripe = mat("Matte", "7FA84E"), mat("Matte", "8DB55A")
    parts = [box("grass", (160, 90, 0.2), (0, 20, -0.1), green)] + [box("stripe", (4, 24, 0.02), (x, 5, 0.0), stripe) for x in range(-38, 40, 8)]
    parts += [box("line", (80, 0.14, 0.02), (0, y, 0.015), WHITE) for y in (-4, 16)] + [box("line", (0.14, 20, 0.02), (x, 6, 0.015), WHITE) for x in (-24, -6, 12, 30)]
    join("Ground", parts)
    stand, dark = mat("Matte", "9CA3AF"), mat("Matte", "475569")
    seats = [box("step", (26, 1.0, 0.5 * (i + 1)), (2, 24 + i, 0.25 * (i + 1)), stand) for i in range(6)] + [box("seat", (25, 0.35, 0.1), (2, 23.75 + i, 0.5 * (i + 1) + 0.12), (BLUE if i % 2 else YELLOW)) for i in range(6)]
    seats += [box("roof", (27, 7.5, 0.18), (2, 27, 6.4), dark), box("back", (26, 0.15, 6.2), (2, 30, 3.1), mat("Matte", "D9DEE3")), *[box("post", (0.2, 0.2, 6.4), (x, 29.6, 3.2), dark) for x in (-10.5, -2, 6, 14.5)]]
    join("Stand", seats)
    rnd, trees = random.Random(9), []
    for i in range(11):
        x, h = -46 + i * 9 + rnd.uniform(-2, 2), rnd.uniform(4.5, 7)
        if -13 < x < 17:
            continue
        trees.append(tube("trunk", 0.22, h * 0.5, (x, 30, h * 0.25), mat("Matte", "6B4A2F"), seg=6))
        for dx, dz, r in ((0, 0.72, 0.3), (0.22, 0.58, 0.22), (-0.24, 0.6, 0.23)):
            trees.append(from_bmesh("leaf", lambda bm, r=r, h=h: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=h * r), mat("Matte", "4E7F3A"), at=(x + dx * h, 30, dz * h)))
    join("Trees", trees)
    join("Hills", [plate([(-90, -4), (-90, 9), (-60, 12), (-40, 8), (-16, 11), (6, 16), (24, 15), (44, 9), (70, 13), (110, 8), (110, -4)], 62, HAZE)])
    sky([(-34, 36, 3.2), (20, 46, 3.6), (48, 34, 2.4)])


@model
def ProjectileTown():
    """Room: a pavement in town, with a street and a skyline far away. The building is another model."""
    slab, tar = mat("Matte", "A5A9AB"), mat("Matte", "4B5057")
    parts = [box("pave", (120, 12, 0.2), (0, -0.5, -0.1), mat("Matte", "BFC3C4")), box("grass", (160, 60, 0.2), (0, 35, -0.12), mat("Matte", "8FA85C")), box("road", (160, 9, 0.2), (0, -11, -0.16), tar), box("kerb", (160, 0.25, 0.16), (0, -6.5, -0.05), CONCRETE)]
    parts += [box("slab", (0.04, 12, 0.01), (x, -0.5, 0.002), slab) for x in range(-40, 41, 2)] + [box("slab", (120, 0.04, 0.01), (0, y, 0.002), slab) for y in (-4, -2, 0, 2, 4)] + [box("dash", (2, 0.16, 0.02), (x, -11, -0.05), WHITE) for x in range(-40, 41, 5)]
    join("Ground", parts)
    far, near, rnd, blocks = mat("Flat", "A9C3D6"), mat("Flat", "8FAEC4"), random.Random(12), []
    x = -85
    while x < 95:
        w, h = rnd.uniform(4, 8), rnd.uniform(8, 21)
        blocks.append(box("far", (w, 0.2, h), (x, 62, h / 2), far))
        x += w + rnd.uniform(-1, 2)
    x = -85
    while x < 95:
        w, h = rnd.uniform(5, 9), rnd.uniform(4, 12)
        blocks.append(box("near", (w, 0.2, h), (x, 56, h / 2), near))
        x += w + rnd.uniform(0, 4)
    # A tall telecoms tower and a round block, so that the skyline looks like Johannesburg.
    blocks += [box("mast", (1.6, 0.2, 30), (30, 61, 15), near), box("pod", (4.4, 0.2, 4.5), (30, 60.9, 26), near), box("pin", (0.4, 0.2, 8), (30, 61, 33), near), box("ring", (7, 0.2, 22), (-26, 61, 11), near), box("sign", (7.4, 0.2, 1.6), (-26, 60.9, 22.4), mat("Flat", "C98B86"))]
    join("Skyline", blocks)
    trees = []
    for x, y, h in ((13, 9, 5), (22, 12, 6), (-24, 11, 6), (31, 10, 5)):
        trees.append(tube("trunk", 0.16, h * 0.5, (x, y, h * 0.25), mat("Matte", "6B4A2F"), seg=6))
        for dx, dz, r in ((0, 0.75, 0.25), (0.2, 0.62, 0.18), (-0.2, 0.62, 0.19)):
            trees.append(from_bmesh("leaf", lambda bm, r=r, h=h: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=h * r), mat("Matte", "4E7F3A"), at=(x + dx * h, y, dz * h)))
    join("Trees", trees)
    sky([(-28, 40, 3), (22, 50, 3.6), (52, 36, 2.6)])


@model
def ProjectileTower():
    """A tall block. Its origin is the top of its right-hand front edge, so code puts it at the height of the problem.

    The walls go down 50 m, and the ground hides what is below it. The roof floor is 1,1 m lower than the edge, so that a
    learner who stands there holds the ball level with the top.
    """
    wide, deep, down = 8.0, 7.0, 50.0
    wall, band = mat("Matte", "C98A5B"), mat("Matte", "ECE7DA")
    x, y = -wide / 2, deep / 2
    join("Walls", [box("wall", (wide, deep, down), (x, y, -1.1 - down / 2), wall),
                   *[box("edge", s, at, wall) for s, at in (((wide, 0.25, 1.1), (x, 0.125, -0.55)), ((wide, 0.25, 1.1), (x, deep - 0.125, -0.55)), ((0.25, deep, 1.1), (-0.125, y, -0.55)), ((0.25, deep, 1.1), (0.125 - wide, y, -0.55)))]])
    trim, panes = [box("cap", (wide + 0.1, 0.35, 0.08), (x, 0.125, -0.04), band), box("cap", (0.35, deep + 0.1, 0.08), (-0.125, y, -0.04), band), box("cap", (0.35, deep + 0.1, 0.08), (0.125 - wide, y, -0.04), band)], []
    for floor in range(16):
        z = -3.0 - floor * 3.1
        trim.append(box("band", (wide + 0.12, deep + 0.12, 0.14), (x, y, z + 1.35), band))
        for i in range(3):
            wx = -1.45 - i * 2.55
            trim.append(box("sill", (1.6, 0.16, 0.1), (wx, -0.06, z - 0.78), band))
            panes += [box("pane", (1.4, 0.06, 1.45), (wx, -0.02, z), PANE), box("bar", (0.07, 0.09, 1.45), (wx, -0.03, z), WHITE)]
        for i in range(2):
            wy = 1.9 + i * 3.1
            panes += [box("pane", (0.06, 1.4, 1.45), (0.02, wy, z), PANE), box("bar", (0.09, 0.07, 1.45), (0.03, wy, z), WHITE)]
    join("Trim", trim)
    join("Windows", panes)
    join("Roof", [box("floor", (wide - 0.4, deep - 0.4, 0.1), (x, y, -1.12), mat("Matte", "8A9099")), tube("tank", 0.95, 1.9, (-6.2, 4.6, -0.12), mat("Paint", "3F7D4E"), seg=18), tube("lid", 0.95, 0.25, (-6.2, 4.6, 0.95), mat("Paint", "3F7D4E"), seg=18, top=0.4),
                  box("house", (2.2, 2, 2.2), (-3.4, 5.3, 0), mat("Matte", "B4633F")), box("houseroof", (2.5, 2.3, 0.14), (-3.4, 5.3, 1.15), CONCRETE), pipe("aerial", [(-1.6, 6, -1.1), (-1.6, 6, 2.4)], 0.04, STEEL, 6), *[box("rod", (0.9 - i * 0.2, 0.04, 0.04), (-1.6, 6, 2.3 - i * 0.3), STEEL) for i in range(3)]])


@model
def ProjectileDoor():
    """A door 2 m high with a step, to stand against a wall. Its middle is x = 0 and the wall is y = 0."""
    join("Frame", [box("side", (0.12, 0.14, 2.0), (s * 0.62, -0.07, 1.0), WHITE) for s in (-1, 1)] + [box("head", (1.38, 0.16, 0.1), (0, -0.075, 1.96), WHITE)])
    join("Leaf", [box("leaf", (1.12, 0.08, 1.9), (0, -0.04, 0.95), mat("Paint", "0F766E")), box("glass", (0.6, 0.1, 0.5), (0, -0.05, 1.45), PANE), ball("knob", 0.05, (0.42, -0.12, 0.95), BRASS)])


@model
def ProjectileBalloon():
    """Hot-air balloon with two people. Its origin is the floor of the basket, where things are dropped. It is 5,2 units high."""
    outline = [(0.42, 1.35), (0.72, 1.75), (1.22, 2.35), (1.62, 2.95), (1.82, 3.5), (1.8, 4.0), (1.58, 4.5), (1.14, 4.9), (0.6, 5.12), (0.0, 5.2)]
    colours, seg = [mat("Paint", "DC2626"), mat("Paint", "F8FAFC"), mat("Paint", "F59E0B"), mat("Paint", "1D4ED8")], 24

    def cloth(bm):
        rings = [[bm.verts.new((r * math.cos(i * math.tau / seg), r * math.sin(i * math.tau / seg), z)) for i in range(seg)] if r > 0 else [bm.verts.new((0, 0, z))] * seg for r, z in outline]
        for k, (a, b) in enumerate(zip(rings, rings[1:])):
            for i in range(seg):
                j = (i + 1) % seg
                f = bm.faces.new(list(dict.fromkeys((a[i], a[j], b[j], b[i]))))
                f.material_index = 3 if k in (3, 4) and (i // 2) % 2 else (i // 2) % 3 if k < 8 else 3
                f.smooth = True
    from_bmesh("Envelope", cloth, *colours)
    weave, rim = mat("Matte", "9A6B3A"), mat("Matte", "5B3A1E")
    basket = [box("floor", (0.72, 0.6, 0.06), (0, 0, 0.03), rim)] + [box("wall", s, at, weave) for s, at in (((0.72, 0.05, 0.42), (0, -0.28, 0.25)), ((0.72, 0.05, 0.42), (0, 0.28, 0.25)), ((0.05, 0.6, 0.42), (0.34, 0, 0.25)), ((0.05, 0.6, 0.42), (-0.34, 0, 0.25)))]
    basket += [box("rim", (0.8, 0.09, 0.06), (0, s * 0.28, 0.47), rim) for s in (-1, 1)] + [box("rim", (0.09, 0.66, 0.06), (s * 0.35, 0, 0.47), rim) for s in (-1, 1)] + [box("weave", (0.73, 0.055, 0.02), (0, -0.283, z), rim) for z in (0.14, 0.25, 0.36)]
    join("Basket", basket)
    skin = mat("Matte", "8D5B3E")
    join("People", [box("body", (0.17, 0.13, 0.4), (-0.15, 0, 0.42), mat("Matte", "FACC15"), 0.04), ball("head", 0.075, (-0.15, 0, 0.71), skin), box("body", (0.17, 0.13, 0.36), (0.14, 0.05, 0.4), mat("Matte", "10B981"), 0.04), ball("head", 0.07, (0.14, 0.05, 0.66), skin)])
    join("Ropes", [beam((x * 0.33, y * 0.26, 0.48), (x * 0.33, y * 0.28, 1.4), 0.012, DARK, 5) for x in (-1, 1) for y in (-1, 1)] + [box("frame", (0.4, 0.3, 0.05), (0, 0, 1.0), DARK), tube("burner", 0.07, 0.14, (0, 0, 1.08), STEEL, seg=10), *[beam((x * 0.33, y * 0.27, 1.0), (x * 0.18, y * 0.14, 1.0), 0.014, DARK, 5) for x in (-1, 1) for y in (-1, 1)]])
    join("Flame", [lathe("flame", [(0, 1.14), (0.06, 1.2), (0.045, 1.38), (0, 1.62)], mat("Glow", "FFB020"), seg=10)], (0, 0, 1.14))


@model
def ProjectileWindpump():
    """Farm windpump with a round dam, 7 m high. Its wheel turns about y."""
    parts, legs = [], [(sx, sy) for sx in (-1, 1) for sy in (-1, 1)]
    for sx, sy in legs:
        parts.append(beam((sx * 0.9, sy * 0.9, 0), (sx * 0.12, sy * 0.12, 6), 0.05, STEEL))
    for k in range(5):
        z0, z1 = k * 1.15, (k + 1) * 1.15
        w0, w1 = 0.9 - 0.13 * z0, 0.9 - 0.13 * z1
        for s in (-1, 1):
            parts += [beam((-w0, s * w0, z0), (w1, s * w1, z1), 0.022, STEEL, 4), beam((s * w0, -w0, z0), (s * w1, w1, z1), 0.022, STEEL, 4), beam((-w1, s * w1, z1), (w1, s * w1, z1), 0.026, STEEL, 4)]
    parts += [beam((0, -0.5, 6.15), (0, 1.9, 6.15), 0.05, STEEL), box("tail", (0.03, 0.9, 0.7), (0, 1.9, 6.2), mat("Paint", "DC2626"))]
    join("Tower", parts)
    blades = [tube("hub", 0.12, 0.14, (0, -0.55, 6.15), DARK, "Y", 12)]
    for i in range(14):
        b = box("blade", (0.27, 0.03, 0.9), (0, 0, 0), mat("Metal", "D5DAE0"))
        b.data.transform(Matrix.Rotation(math.radians(24), 4, "Z") @ Matrix.Identity(4))
        b.data.transform(Matrix.Rotation(i * math.tau / 14, 4, "Y") @ Matrix.Translation((0, 0, 0.72)))
        b.location = (0, -0.55, 6.15)
        blades.append(b)
    join("Wheel", blades, (0, -0.55, 6.15))
    join("Dam", [lathe("wall", [(1.5, 0), (1.5, 0.8), (1.4, 0.8), (1.4, 0)], CONCRETE, at=(3, 0.5, 0), seg=24), tube("water", 1.41, 0.05, (3, 0.5, 0.62), mat("Paint", "5BA4CF"), seg=24)])


@model
def ProjectileThorn():
    """Thorn tree with a flat top, 3,6 units high."""
    bark = mat("Matte", "6B5138")
    parts = [pipe("trunk", [(0, 0, 0), (0.12, 0, 0.9), (0, 0, 1.7)], 0.13, bark, 7)]
    parts += [pipe("branch", [(0, 0, 1.6), (x * 0.5, y * 0.5, 2.2), (x, y, 2.8)], 0.06, bark, 5) for x, y in ((1.3, 0.2), (-1.2, 0.3), (0.3, -0.9), (-0.3, 1.0))]
    for x, y, z, r in ((0, 0, 3.1, 1.3), (1.4, 0.2, 2.95, 1.0), (-1.35, 0.3, 2.9, 1.0), (0.4, -0.9, 2.85, 0.9), (-0.4, 1.0, 3.0, 1.0)):
        o = from_bmesh("leaf", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=r), mat("Matte", "6E8B3D"), at=(x, y, z))
        o.data.transform(Matrix.Scale(0.36, 4, (0, 0, 1)))
        parts.append(o)
    join("Tree", parts)


@model
def ProjectileLauncher():
    """Ball launcher that stands on the ground. A ball rests in the ring, with its lowest point at z = 0."""
    join("Base", [lathe("ring", [(0.62, 0), (0.62, 0.1), (0.46, 0.34), (0.38, 0.34), (0.38, 0.02), (0.62, 0)], mat("Paint", "334155"), seg=24), *[box("foot", (0.5, 0.16, 0.07), (0.72 * math.cos(a), 0.72 * math.sin(a), 0.035), DARK) for a in (0, math.pi)], box("lamp", (0.12, 0.06, 0.1), (0, -0.6, 0.12), mat("Glow", "22C55E"))])


@model
def ProjectileMast():
    """Floodlight mast of a sports field, 24 m high, with a ladder."""
    steel = mat("Metal", "9AA5AE")
    parts = [tube("pole", 0.26, 23, (0, 0, 11.5), steel, seg=12, top=0.14), tube("foot", 0.5, 0.3, (0, 0, 0.15), CONCRETE, seg=16)]
    parts += [box("bar", (3.4, 0.12, 0.12), (0, 0, z), steel) for z in (22.4, 23.3)]
    lamps = [box("lamp", (0.62, 0.3, 0.5), (x, -0.16, z), DARK) for z in (22.4, 23.3) for x in (-1.35, -0.45, 0.45, 1.35)]
    join("Pole", parts)
    join("Lamps", lamps + [box("glass", (0.52, 0.02, 0.4), (x, -0.32, z), LAMP) for z in (22.4, 23.3) for x in (-1.35, -0.45, 0.45, 1.35)])
