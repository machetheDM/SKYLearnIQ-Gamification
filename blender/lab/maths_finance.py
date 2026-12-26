"""Models that only the Mathematics activities of the topic Finance need. See docs/maths-authoring.md.

1 unit is about 1 m. The street, the taxi and the house are drawn in metres.
"""
import random

from .kit import *  # noqa: F401,F403

SKIN, HAIR = "7A4B2E", mat("Matte", "1B1512")


def sign(text, size, at, back, ink, wide, high):
    """A flat board with words, facing the viewer. at is its middle."""
    x, y, z = at
    return [box("board", (wide, 0.12, high), (x, y, z), back, 0.03), lettering("words", text, size, (x, y - 0.075, z), ink)]


def leafy(x, y, h, leaf, bark):
    parts = [tube("trunk", h * 0.04, h * 0.55, (x, y, h * 0.27), bark, seg=7, top=h * 0.028)]
    for dx, dy, dz, r in ((0, 0, 0.75, 0.25), (0.19, 0.05, 0.62, 0.19), (-0.2, 0.02, 0.63, 0.2)):
        parts.append(from_bmesh("leaf", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=h * r), leaf, at=(x + dx * h, y + dy * h, dz * h)))
    return parts


def panes(x, y, z, w, h, nx, nz, frame, glass):
    """A window with bars. x, z is its middle."""
    parts = [box("frame", (w + 0.16, 0.08, h + 0.16), (x, y, z), frame), box("glass", (w, 0.05, h), (x, y - 0.04, z), glass)]
    parts += [box("bar", (0.05, 0.05, h), (x - w / 2 + w * i / nx, y - 0.06, z), frame) for i in range(1, nx)]
    return parts + [box("bar", (w, 0.05, 0.05), (x, y - 0.06, z - h / 2 + h * i / nz), frame) for i in range(1, nz)]


@model
def FinanceStreet():
    """Room: a main street in a South African town. The pavement runs along y = 0, the tar is in front of it and the shops stand from y = 7."""
    tar, paving, joint, kerb, grass = mat("Matte", "565B62"), mat("Matte", "D6CCBA"), mat("Matte", "BEB39F"), mat("Matte", "EDE8DC"), mat("Matte", "93B06C")
    glass, frame, bark, green = mat("Matte", "3F6078"), mat("Matte", "F1EEE6"), mat("Matte", "6B4A2F"), mat("Matte", "5C8C3F")
    parts = [box("tar", (160, 60, 0.1), (0, -31.6, -0.17), tar), box("paving", (160, 8.6, 0.12), (0, 2.7, -0.07), paving), box("grass", (160, 60, 0.1), (0, 36, -0.08), grass), box("kerb", (160, 0.26, 0.2), (0, -1.62, -0.1), kerb)]
    parts += [box("joint", (0.05, 8.6, 0.02), (x * 1.6 - 40, 2.7, -0.015), joint) for x in range(51)] + [box("joint", (80, 0.05, 0.02), (0, y, -0.015), joint) for y in (0.4, 2.4, 4.4, 6.4)]
    parts += [box("line", (2.2, 0.14, 0.02), (x * 5 - 40, -6.4, -0.115), mat("Matte", "F4F4EE")) for x in range(17)] + [box("edge", (160, 0.12, 0.02), (0, -2.1, -0.115), mat("Matte", "F2C230"))]
    join("Ground", parts)
    stone, cream, navy = mat("Matte", "D8D2C4"), mat("Matte", "F2E8D2"), mat("Matte", "1E3A5F")
    bank = [box("body", (9.4, 5, 6.2), (-12.9, 9.6, 3.1), cream), box("step", (9.8, 0.9, 0.3), (-12.9, 6.75, 0.15), stone), box("step", (9.6, 0.5, 0.3), (-12.9, 6.9, 0.42), stone), box("beam", (9.9, 1.2, 0.8), (-12.9, 6.9, 5.5), stone, 0.04), box("top", (9.9, 5.4, 0.35), (-12.9, 9.5, 6.35), stone, 0.04)]
    roof = side_profile("gable", [(-4.95, 0), (4.95, 0), (0, 1.6)], 0.9, stone, bevel=0.03)
    roof.location = (-12.9, 6.9, 5.9)
    bank += [roof] + [lathe("column", [(0, 0), (0.42, 0), (0.42, 0.16), (0.3, 0.24), (0.26, 4.2), (0.4, 4.36), (0.4, 4.5), (0, 4.5)], mat("Matte", "EFEAE0"), at=(-12.9 + dx, 6.75, 0.58), seg=14) for dx in (-4.3, -2.2, 2.2, 4.3)]
    bank += [box("door", (2.0, 0.1, 3.2), (-12.9, 7.06, 2.1), mat("Matte", "5B3A24")), box("gap", (0.06, 0.12, 3.2), (-12.9, 7.02, 2.1), DARK)] + panes(-16.0, 7.08, 2.9, 1.5, 2.2, 2, 3, frame, glass) + panes(-9.8, 7.08, 2.9, 1.5, 2.2, 2, 3, frame, glass)
    bank += [lettering("name", "BANK", 0.7, (-12.9, 6.27, 5.5), navy)]
    join("Bank", bank)
    shops = []
    for x, w, h, wall, name, ink, awn in ((-1.4, 5.4, 4.6, "C98A62", "FURNITURE", "7C2D12", "B91C1C"), (4.4, 5.2, 5.2, "BCD3CC", "BAKERY", "134E4A", "0F766E")):
        shops += [box("shop", (w, 5, h), (x, 9.6, h / 2), mat("Matte", wall)), box("top", (w + 0.2, 5.2, 0.25), (x, 9.6, h + 0.1), frame)] + sign(name, 0.56, (x, 7.0, h - 0.62), frame, mat("Matte", ink), w - 0.6, 0.86)
        shops += panes(x - w * 0.16, 7.08, 1.65, w * 0.5, 1.7, 3, 1, frame, glass) + [box("door", (1.05, 0.1, 2.4), (x + w * 0.33, 7.06, 1.2), mat("Matte", ink)), box("light", (0.7, 0.12, 1.2), (x + w * 0.33, 7.04, 1.6), glass)]
        for i in range(8):
            a = box("awning", ((w - 0.3) / 8, 1.5, 0.07), (0, 0, 0), mat("Matte", awn if i % 2 else "F4F4EE"))
            a.data.transform(Matrix.Rotation(math.radians(20), 4, "X"))
            a.location = (x - (w - 0.3) / 2 + (i + 0.5) * (w - 0.3) / 8, 6.4, 2.95)
            shops.append(a)
    join("Shops", shops)
    # The taxi rank: a steel roof on posts
    rank = [box("roof", (7.4, 3.6, 0.16), (11.6, 7.6, 3.6), mat("Matte", "9A4B33")), *sign("TAXI RANK", 0.56, (11.6, 5.75, 3.62), mat("Matte", "F5B301"), DARK, 5.4, 0.8)] + [tube("post", 0.09, 3.6, (x, y, 1.8), STEEL, seg=8) for x in (8.2, 11.6, 15) for y in (6.1, 9.1)] + [box("bench", (5.4, 0.5, 0.1), (11.6, 8.6, 0.55), WOOD)] + [box("leg", (0.1, 0.4, 0.5), (x, 8.6, 0.25), DARK) for x in (9.3, 11.6, 13.9)]
    join("Rank", rank)
    homes = []
    for x, w, h, wall, top in ((-26, 8, 3.4, "EAD9B0", "A8452F"), (-35, 8, 3.4, "CFE0D6", "4B5563"), (21.5, 8, 3.4, "F0CFC0", "7A3B2E"), (31, 8, 3.4, "D7DEE8", "5F7F63")):
        roof = side_profile("roof", [(-w / 2 - 0.4, 0), (w / 2 + 0.4, 0), (w / 2 - 1.5, 1.9), (-w / 2 + 1.5, 1.9)], 6, mat("Matte", top), bevel=0.02)
        roof.location = (x, 10.5, h)
        homes += [box("home", (w, 5.4, h), (x, 10.5, h / 2), mat("Matte", wall)), roof, box("door", (1, 0.1, 2.1), (x, 7.78, 1.05), mat("Matte", "7C4A2A"))] + panes(x - 2.4, 7.78, 1.7, 1.4, 1.2, 2, 1, frame, glass) + panes(x + 2.4, 7.78, 1.7, 1.4, 1.2, 2, 1, frame, glass)
    join("Homes", homes)
    trees = []
    for x, y, h in ((-19.8, 9, 5.6), (-6.2, 9, 5.2), (-4.35, 13.5, 8), (7.4, 13.5, 7.2), (17.2, 10, 6.4), (-30.6, 12, 6), (26.4, 11, 6.5)):
        trees += leafy(x, y, h, green, bark)
    join("Trees", trees)
    hills = side_profile("hills", [(-120, 0), (120, 0), (120, 9), (84, 13), (56, 9), (30, 15), (10, 11), (-14, 17), (-34, 11), (-62, 15), (-90, 9), (-120, 12)], 0.4, mat("Flat", "A8C1BE"), bevel=0.02)
    hills.location = (0, 74, 0)
    join("Sky", [box("sky", (340, 0.1, 200), (0, 80, 40), mat("Flat", "CBE6F7")), hills])


@model
def FinanceFlag():
    """A flag on a thin pole. Its foot is the origin, and it is 1 high. Colour the part Cloth."""
    join("Pole", [tube("pole", 0.022, 1.0, (0, 0, 0.5), mat("Paint", "334155"), seg=8), lathe("foot", [(0, 0), (0.11, 0), (0.11, 0.03), (0.03, 0.05), (0, 0.05)], mat("Paint", "334155"), seg=14)])

    def cloth(bm):
        def ring(i):
            x, y = 0.02 + i * 0.07, 0.035 * math.sin(i * 1.05)
            return [bm.verts.new(v) for v in ((x, y - 0.008, 0.62), (x, y + 0.008, 0.62), (x, y + 0.008, 0.98), (x, y - 0.008, 0.98))]
        rings = [ring(i) for i in range(9)]
        for p, q in zip(rings, rings[1:]):
            for k in range(4):
                bm.faces.new((p[k], q[k], q[(k + 1) % 4], p[(k + 1) % 4]))
        bm.faces.new(rings[0]), bm.faces.new(rings[-1])
    join("Cloth", [from_bmesh("cloth", cloth, mat("Paint", "7C3AED"))])


@model
def FinanceTaxi():
    """A minibus taxi in metres, 4,7 m long, facing right. Its wheels stand on z = 0. Rust1 to Rust3 and Dents show its age. Colour the part Paint."""
    white, glass, amber, rust, k = mat("Paint", "F8FAFC"), mat("Glass", "23394F"), mat("Paint", "F59E0B"), mat("Matte", "9A5B34"), 0.5
    side = [(x * k, z * k) for x, z in [(-4.6, 0.75), (-4.7, 1.2), (-4.6, 3.4), (-4.2, 3.95), (2.0, 3.95), (3.3, 2.55), (4.45, 2.2), (4.7, 1.5), (4.65, 0.75)]]
    join("Paint", [side_profile("body", side, 1.6, white, bevel=0.07)])
    trim = [box("sill", (4.3, 1.5, 0.2), (0, 0, 0.37), DARK, 0.02), box("bump", (0.18, 1.55, 0.25), (2.3, 0, 0.45), DARK, 0.04), box("bump", (0.15, 1.55, 0.25), (-2.31, 0, 0.45), DARK, 0.04), box("stripe", (4.2, 1.63, 0.1), (-0.05, 0, 0.88), amber)]
    trim += [box("lamp", (0.06, 0.25, 0.18), (2.31, y, 0.85), LAMP, 0.02) for y in (-0.57, 0.57)] + [box("tail", (0.05, 0.18, 0.35), (-2.34, y, 0.95), RED, 0.01) for y in (-0.65, 0.65)]
    trim += [box("sign", (0.9, 0.5, 0.2), (0.3, 0, 2.08), amber, 0.03), lettering("word", "TAXI", 0.2, (0.3, -0.26, 2.08), DARK)] + [box("handle", (0.14, 0.03, 0.04), (x, -0.82, 1.08), DARK) for x in (-0.55, 0.62)] + [box("line", (0.02, 0.02, 1.2), (x, -0.803, 1.05), mat("Matte", "9CA3AF")) for x in (-0.39, 0.47)]
    for s in (-1, 1):
        trim += [box("window", ((b - a) * k, 0.03, 0.56), ((a + b) / 2 * k, s * 0.8, 1.47), glass, 0.005) for a, b in ((-4.3, -2.65), (-2.5, -0.85), (-0.7, 0.85))]
        front = side_profile("front", [(-0.375, -0.28), (-0.375, 0.28), (0.15, 0.28), (0.55, -0.22), (0.55, -0.28)], 0.03, glass, bevel=0.004)
        front.location = (0.885, s * 0.8, 1.47)
        trim.append(front)
    join("Trim", trim)
    wheels = []
    for x in (-1.5, 1.5):
        for y in (-0.7, 0.7):
            wheels += [tube("tyre", 0.34, 0.24, (x, y, 0.34), RUBBER, "Y", 24), tube("hub", 0.18, 0.26, (x, y, 0.34), STEEL, "Y", 14)]
    join("Wheels", wheels)

    def patch(name, spots, m):
        parts = []
        for x, z, r in spots:
            ring = [(x + r * f * math.cos(i * math.tau / 9), z + r * 0.72 * f * math.sin(i * math.tau / 9)) for i, f in enumerate((1, 0.8, 1.05, 0.75, 1, 0.85, 1.1, 0.8, 0.9))]
            parts.append(side_profile("patch", ring, 1.625, m, bevel=0.004))
        join(name, parts)
    patch("Rust1", [(-2.0, 0.6, 0.2), (1.0, 0.56, 0.16)], rust)
    patch("Rust2", [(-0.7, 0.58, 0.22), (2.0, 0.66, 0.17), (-1.9, 1.14, 0.13)], rust)
    patch("Rust3", [(0.2, 0.62, 0.25), (-1.0, 1.08, 0.13), (0.9, 1.02, 0.12), (-2.1, 1.75, 0.13)], mat("Matte", "7F4526"))


@model
def FinancePerson():
    """A learner in school clothes with a money bag, walking to the right. 1,6 high. The parts LegA and LegB swing about y from the hips."""
    skin, shirt, grey = mat("Matte", SKIN), mat("Matte", "F5F7FA"), mat("Matte", "475569")
    parts = [box("chest", (0.24, 0.36, 0.5), (0, 0, 1.06), shirt, 0.07), box("hips", (0.22, 0.32, 0.2), (0, 0, 0.8), grey, 0.05), tube("neck", 0.05, 0.12, (0.01, 0, 1.34), skin, seg=10), ball("head", 0.14, (0.03, 0, 1.49), skin), ball("hair", 0.143, (0.0, 0, 1.53), HAIR)]
    parts += [box("tie", (0.02, 0.05, 0.3), (0.125, 0, 1.1), mat("Matte", "B91C1C")), box("pack", (0.17, 0.3, 0.42), (-0.2, 0, 1.08), mat("Paint", "1D4ED8"), 0.05)]
    for s in (-1, 1):
        parts += [pipe("arm", [(0, s * 0.2, 1.24), (0.04, s * 0.25, 1.02), (0.2, s * 0.22, 0.92)], 0.05, shirt, 8), ball("hand", 0.05, (0.23, s * 0.21, 0.92), skin)]
        parts.append(ball("eye", 0.016, (0.16, s * 0.05, 1.51), BLACK))
    join("Body", parts, (0, 0, 0))
    for name, s in (("LegA", -1), ("LegB", 1)):
        join(name, [pipe("leg", [(0, s * 0.09, 0.78), (0.01, s * 0.09, 0.42), (0, s * 0.09, 0.08)], 0.07, grey, 10), box("shoe", (0.26, 0.11, 0.09), (0.05, s * 0.09, 0.045), BLACK, 0.02)], (0, s * 0.09, 0.78))


@model
def FinanceHouse():
    """A family house that is built up in eight rows of bricks, 5 m wide. The parts Row1 to Row8 and Roof can be shown one after the other. Its middle is the origin."""
    brick, dark = mat("Matte", "C9825B"), mat("Matte", "A9633F")
    w, d, h, n = 5.0, 3.2, 0.36, 8
    for r in range(n):
        z, parts = h * (r + 0.5), []
        # gaps for the door (rows 1 to 6) and two windows (rows 3 to 6)
        gaps = ([(-0.5, 0.5)] if r < 6 else []) + ([(-2.0, -1.0), (1.0, 2.0)] if 2 <= r < 6 else [])
        edges = sorted([-w / 2, w / 2] + [e for g in gaps for e in g])
        for a, b in zip(edges[::2], edges[1::2]):
            parts.append(box("wall", (b - a, 0.22, h - 0.03), ((a + b) / 2, -d / 2, z), brick))
            count = max(1, round((b - a) / 0.5))
            parts += [box("joint", (0.03, 0.23, h - 0.03), (a + (b - a) * (i + (0.5 if r % 2 else 0)) / count, -d / 2, z), dark) for i in range(1 if r % 2 == 0 else 0, count)]
        parts += [box("side", (0.22, d, h - 0.03), (s * (w / 2 - 0.11), 0, z), brick) for s in (-1, 1)] + [box("back", (w, 0.22, h - 0.03), (0, d / 2, z), brick)]
        join(f"Row{r + 1}", parts)
    join("Openings", [box("door", (1.0, 0.1, 6 * h), (0, -d / 2 + 0.05, 3 * h), mat("Paint", "0F766E")), ball("knob", 0.05, (0.36, -d / 2 - 0.02, 1.0), BRASS)] + [box("glass", (1.0, 0.06, 4 * h), (s * 1.5, -d / 2 + 0.05, 4 * h), mat("Matte", "5E8CA8")) for s in (-1, 1)] + [box("bar", (0.06, 0.08, 4 * h), (s * 1.5, -d / 2, 4 * h), WHITE) for s in (-1, 1)] + [box("bar", (1.0, 0.08, 0.06), (s * 1.5, -d / 2, 4 * h), WHITE) for s in (-1, 1)])
    roof = side_profile("roof", [(-w / 2 - 0.4, 0), (w / 2 + 0.4, 0), (w / 2 - 1.2, 1.25), (-w / 2 + 1.2, 1.25)], d + 0.8, mat("Matte", "8E3B2A"), bevel=0.03)
    roof.location = (0, 0, n * h)
    join("Roof", [roof, box("chimney", (0.4, 0.4, 0.8), (1.2, 0.3, n * h + 1.3), dark)])
    join("Slab", [box("slab", (w + 0.5, d + 0.5, 0.1), (0, 0, -0.04), mat("Matte", "B8B2A6"), 0.02)])


@model
def FinanceJar():
    """A tall glass jar for coins. Its inside is 1 high and has a radius of 0,5; the floor is at z = 0. Stretch it with scale and with the part Glass."""
    join("Glass", [lathe("wall", [(0, -0.03), (0.54, -0.03), (0.56, 0.0), (0.56, 1.0), (0.52, 1.0), (0.52, 0.0), (0, 0.0)], CLEAR, seg=28)], (0, 0, 0))
    join("Rim", [lathe("rim", [(0.52, 0.0), (0.585, 0.0), (0.6, 0.03), (0.585, 0.06), (0.52, 0.06)], CLEAR, seg=28)], (0, 0, 0))


@model
def FinanceBag():
    """A money bag, 1 high. Colour the part Bag."""
    cloth = mat("Matte", "2563EB")
    join("Bag", [lathe("bag", [(0, 0), (0.3, 0.0), (0.42, 0.1), (0.45, 0.28), (0.36, 0.52), (0.16, 0.7), (0.13, 0.75), (0.22, 0.92), (0.17, 0.95), (0, 0.9)], cloth, seg=18)])
    join("String", [lathe("string", [(0.13, 0.69), (0.175, 0.7), (0.175, 0.76), (0.13, 0.77)], mat("Matte", "F5D06A"), seg=16)])
    join("Mark", [lettering("R", "R", 0.42, (0, -0.46, 0.31), WHITE)])


@model
def FinanceBakkie():
    """A second-hand bakkie in metres, 5 m long, facing right. Its wheels stand on z = 0."""
    red, glass = mat("Paint", "B4232A"), mat("Glass", "23394F")
    cab = side_profile("cab", [(-0.75, 0.5), (-0.75, 1.0), (-0.6, 1.62), (-0.45, 1.7), (0.55, 1.7), (0.75, 1.62), (1.25, 1.08), (2.3, 0.98), (2.45, 0.8), (2.45, 0.5)], 1.7, red, bevel=0.06)
    parts = [cab, box("bed", (1.9, 1.7, 0.12), (-1.6, 0, 0.62), red, 0.02), box("end", (0.08, 1.7, 0.5), (-2.5, 0, 0.82), red, 0.02), box("sill", (4.6, 1.5, 0.18), (0, 0, 0.46), DARK, 0.02)] + [box("side", (1.75, 0.08, 0.5), (-1.62, s * 0.81, 0.82), red, 0.02) for s in (-1, 1)]
    parts += [box("bumper", (0.16, 1.7, 0.2), (2.42, 0, 0.55), DARK, 0.04), box("bumper", (0.12, 1.6, 0.16), (-2.56, 0, 0.55), STEEL, 0.03)] + [box("lamp", (0.05, 0.3, 0.16), (2.44, y, 0.8), LAMP, 0.02) for y in (-0.6, 0.6)]
    for s in (-1, 1):
        window = side_profile("window", [(-0.5, 1.12), (-0.42, 1.55), (0.5, 1.55), (0.68, 1.48), (1.0, 1.12)], 0.02, glass, bevel=0.003)
        window.location = (0, s * 0.855, 0)
        parts += [window, box("line", (0.02, 0.02, 0.9), (0.25, s * 0.853, 1.1), mat("Matte", "7F1D1D"))]
    join("Body", parts)
    wheels = []
    for x in (-1.6, 1.55):
        for y in (-0.76, 0.76):
            wheels += [tube("tyre", 0.36, 0.24, (x, y, 0.36), RUBBER, "Y", 24), tube("hub", 0.2, 0.26, (x, y, 0.36), STEEL, "Y", 14)]
    join("Wheels", wheels)
