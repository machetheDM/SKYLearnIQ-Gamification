"""Models that only the Mathematics activities of the topic Patterns need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


def stand(x0, x1, y, rows, m, edge, deep=1.0, high=0.5):
    """Concrete steps that go up and away from the viewer. The front of the first step is at y."""
    parts, x, w = [], (x0 + x1) / 2, x1 - x0
    for k in range(rows):
        parts.append(box("step", (w, deep, high * (k + 1)), (x, y + deep * (k + 0.5), high * (k + 1) / 2 - high), m))
        parts.append(box("nose", (w, 0.07, 0.05), (x, y + deep * k + 0.03, high * k + 0.012), edge))
    return parts


@model
def PatternsStadium():
    """Room: one block of a stadium in metres. The top of step k is at height 0.5(k - 1), from y = k - 1 to y = k. The block starts at x = 0."""
    concrete, edge, dark, grass, light = mat("Matte", "B9BDC2"), mat("Matte", "E3E6E8"), mat("Matte", "7E858D"), mat("Matte", "5E9B45"), mat("Matte", "6BA84F")
    join("Stand", stand(-34, 62, 0, 11, concrete, edge) + [box("wall", (96, 0.3, 1.3), (14, -0.15, -1.15), dark), box("rail", (96, 0.06, 0.06), (14, -0.12, -0.2), STEEL)])
    aisle = []
    for k in range(11):
        aisle += [box("stair", (1.3, 0.5, 0.25), (-1.35, k + 0.25, 0.5 * k - 0.125 - 0.25 + 0.0), mat("Matte", "D9DCDF")), box("yellow", (1.3, 0.06, 0.03), (-1.35, k + 0.04, 0.5 * k + 0.045), YELLOW)]
    join("Aisle", aisle)
    seats = []                                      # the block on the other side of the aisle is full, and far enough away to be plain
    for k in range(11):
        for i in range(0, 34, 2):
            seats.append(box("far", (0.86, 0.45, 0.42), (-3.0 - i * 0.5 - 0.5, k + 0.62, 0.5 * k + 0.3), mat("Matte", "A9B4C2" if (i + k) % 3 else "98A5B5")))
    join("OtherBlock", seats)
    back = [box("back", (96, 0.4, 3.0), (14, 11.4, 6.4), mat("Matte", "CDD3D9")), box("band", (96, 0.1, 0.8), (14, 11.15, 7.3), mat("Matte", "1E5AA8"))]
    back += [box("door", (2.6, 0.1, 1.9), (x, 11.15, 5.95), DARK) for x in range(-28, 60, 14)]
    join("Back", back)
    tier = [box("tier", (96, 1.0, 0.5), (14, 11.7 + k, 7.7 + 0.5 * k), concrete) for k in range(14)]            # the upper seats, in broad bands
    for k in range(14):
        for x in range(-30, 60, 10):
            tier.append(box("band", (8.6, 0.46, 0.4), (x, 11.85 + k, 8.1 + 0.5 * k), mat("Matte", "2F6FB8" if (x // 10 + k // 5) % 3 else "E8EDF2")))
    join("UpperTier", tier)
    field = [box("grass", (120, 40, 0.1), (14, -23.6, -1.85), grass)] + [box("stripe", (6, 40, 0.02), (x, -23.6, -1.79), light) for x in range(-40, 74, 12)] + [box("track", (120, 3.4, 0.1), (14, -2.0, -1.84), mat("Matte", "B5583C"))]
    join("Field", field)
    join("Sky", [box("sky", (420, 0.1, 220), (14, 90, 40), mat("Flat", "BFE1F5"))])


@model
def PatternsFlag():
    """A small flag on a pole in metres. It stands on the origin, and its cloth points to the right."""
    join("Pole", [tube("pole", 0.045, 1.7, (0, 0, 0.85), WHITE, seg=10), ball("knob", 0.08, (0, 0, 1.74), YELLOW)])
    join("Cloth", [side_profile("cloth", [(0.04, 1.06), (0.04, 1.62), (0.86, 1.34)], 0.05, mat("Paint", "F59E0B"), bevel=0.01)])


def bush(x, y, r, z=0.0, seed=1):
    """A low round bush."""
    rnd = random.Random(seed)
    return [from_bmesh("leaf", lambda bm, k=k: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=r * k), mat("Matte", m), at=(x + rnd.uniform(-0.5, 0.5) * r, y + rnd.uniform(-0.4, 0.4) * r, z + r * 0.55))
            for k, m in ((1.0, "4E7F3A"), (0.75, "5C8C3F"), (0.7, "44743A"))]


@model
def PatternsCourtyard():
    """Room: the courtyard of a school. 1 unit is one paving tile of half a metre. The sand for the tiles is at z = 0, around the origin."""
    gravel, sand, kerb, white, trim = mat("Matte", "CFC6B4"), mat("Matte", "C9B07E"), mat("Matte", "9C9486"), mat("Matte", "F2EBDD"), mat("Matte", "2F6B5E")
    rake = [box("rake", (29.6, 0.05, 0.02), (0, -7.6 + 0.8 * k, 0.003), mat("Matte", "BFA571")) for k in range(21)]
    join("Rake", rake)
    tools = []
    for x, k, m in ((-5.6, 6, "C97B5C"), (-4.5, 4, "C97B5C"), (4.4, 5, "B8644A")):
        tools += [box("tile", (0.96, 0.96, 0.2), (x + 0.03 * ((j * 7) % 3 - 1), 5.6, 0.11 + 0.23 * j), mat("Matte", m), 0.02) for j in range(k)]
    tools += [box("level", (3.2, 0.24, 0.16), (0.2, 5.4, 0.1), mat("Paint", "F2C230"), 0.02), box("glass", (0.4, 0.26, 0.1), (0.2, 5.4, 0.14), mat("Matte", "B7E35F"))]
    tools += [lathe("bucket", [(0, 0), (0.42, 0), (0.55, 0.9), (0.5, 0.9), (0.4, 0.1), (0, 0.1)], mat("Matte", "2E3A46"), at=(6.6, 5.6, 0), seg=20), tube("water", 0.47, 0.02, (6.6, 5.6, 0.7), mat("Paint", "7FB6CF"), seg=20)]
    tools += [box("blade", (0.9, 0.6, 0.05), (-2.4, -5.0, 0.08), STEEL), tube("grip", 0.09, 0.9, (-1.4, -5.0, 0.12), WOOD, seg=8)]
    tools[-1].data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    join("Tools", tools)
    join("Ground", [box("gravel", (120, 90, 0.2), (0, 20, -0.16), gravel), box("sand", (30, 17, 0.1), (0, 0.5, -0.05), sand)]
         + [box("kerb", (31, 0.5, 0.3), (0, 0.5 + s * 8.75, 0.02), kerb, 0.04) for s in (-1, 1)] + [box("kerb", (0.5, 17, 0.3), (s * 15.25, 0.5, 0.02), kerb, 0.04) for s in (-1, 1)])
    house = [box("wall", (64, 1, 9), (0, 19, 4.5), white), box("plinth", (64, 1.2, 1.0), (0, 18.9, 0.5), mat("Matte", "A5A08F")), box("stoep", (64, 4, 0.5), (0, 16.6, 0.2), mat("Matte", "B7674F"))]
    for x in range(-28, 30, 8):
        house += [box("frame", (3.2, 0.2, 4.0), (x, 18.42, 4.6), trim), box("pane", (2.7, 0.2, 3.5), (x, 18.36, 4.6), mat("Matte", "6E97AE")), box("bar", (0.16, 0.2, 3.5), (x, 18.3, 4.6), trim), box("bar", (2.7, 0.2, 0.16), (x, 18.3, 4.9), trim)]
        house.append(tube("post", 0.22, 7.0, (x + 4, 14.9, 3.7), white, seg=12))
    house.append(box("beam", (64, 0.5, 0.5), (0, 14.9, 7.3), white))
    join("School", house)
    roof = box("roof", (66, 5.6, 0.25), (0, 0, 0), mat("Matte", "9A4B33"))
    roof.data.transform(Matrix.Rotation(math.radians(16), 4, "X"))
    roof.location = (0, 16.6, 8.2)
    join("Roof", [roof])
    green = []
    for i, (x, y, r) in enumerate(((-20, 9, 1.7), (-19, 4, 1.2), (20, 8, 1.6), (19.5, 3, 1.2), (-19, -4, 1.4), (20, -6, 1.3), (-8, 12.4, 1.0), (0, 12.6, 1.0), (8, 12.4, 1.0))):
        green += [tube("pot", r * 0.55, r * 0.7, (x, y, r * 0.35), mat("Matte", "B5623F"), seg=16, top=r * 0.75)] + bush(x, y, r, r * 0.35, i)
    join("Plants", green)
    pile = []
    for i, (x, y, k) in enumerate(((17.4, -1.5, 7), (18.6, -1.4, 5), (17.5, -2.8, 4))):
        pile += [box("tile", (0.96, 0.96, 0.17), (x + 0.03 * ((j * 7) % 3 - 1), y, 0.1 + 0.2 * j), mat("Matte", "C97B5C"), 0.02) for j in range(k)]
    join("Pile", pile)


@model
def PatternsPallet():
    """A wooden pallet for tiles. 1 unit is one tile. Its top is at z = 0.3."""
    join("Pallet", [box("slat", (1.5, 0.24, 0.07), (0, y, 0.265), WOOD) for y in (-0.6, -0.3, 0, 0.3, 0.6)] + [box("skid", (0.16, 1.44, 0.22), (x, 0, 0.12), mat("Matte", "8F6A40")) for x in (-0.62, 0, 0.62)])


@model
def PatternsCourt():
    """Room: a school court with a long painted wall in metres. The court is at z = 0. The ball bounces at y = 0 from x = 0 to 12, and the columns of the sum stand there from x = 60 to 73."""
    court, line, wall, cap = mat("Matte", "4F8A8B"), mat("Matte", "E9F1EF"), mat("Matte", "EAD9BC"), mat("Matte", "A9745A")
    join("Court", [box("court", (170, 16, 0.2), (36, 0.5, -0.1), court), box("earth", (260, 90, 0.2), (36, 30, -0.14), mat("Matte", "C2A878")), box("lawn", (260, 30, 0.2), (36, -22, -0.13), mat("Matte", "7DA453"))]
         + [box("line", (170, 0.08, 0.02), (36, y, 0.005), line) for y in (-3.4, 2.6)] + [box("line", (0.08, 6.0, 0.02), (x, -0.4, 0.005), line) for x in range(-40, 120, 8)])
    parts = [box("wall", (170, 0.4, 3.4), (36, 4.2, 1.7), wall), box("cap", (170, 0.6, 0.2), (36, 4.2, 3.45), cap), box("foot", (170, 0.5, 0.5), (36, 4.15, 0.25), cap)]
    for i, x in enumerate(range(-44, 118, 6)):                      # a painted band of triangles, as on many South African walls
        for k in range(3):
            tri = side_profile("tri", [(-0.9, 0), (0.9, 0), (0, 1.3)], 0.05, mat("Matte", ("D9683B", "2E7D9A", "E3B23C", "7B4B94")[(i + k) % 4]), bevel=0.004)
            tri.location = (x + 1.9 * k, 3.97, 1.1)
            parts.append(tri)
    join("Wall", parts)
    rnd, trees = random.Random(5), []
    for i, x in enumerate(range(-34, 112, 9)):
        h, x, y = rnd.uniform(6.5, 9.5), x + rnd.uniform(-2, 2), rnd.uniform(9, 14)
        trees.append(tube("trunk", 0.22, h * 0.55, (x, y, h * 0.27), mat("Matte", "6B4A2F"), seg=7, top=0.14))
        trees += [from_bmesh("leaf", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=h * r), mat("Matte", ("5C8C3F", "4E7F3A")[i % 2]), at=(x + dx * h, y, dz * h)) for dx, dz, r in ((0, 0.75, 0.25), (0.2, 0.62, 0.18), (-0.2, 0.64, 0.19))]
    join("Trees", trees)
    town = []
    for i, x in enumerate(range(-46, 126, 13)):
        w, h = 8 + i % 3, 5 + i % 2 * 1.5
        roof = side_profile("roof", [(-w / 2 - 0.4, 0), (w / 2 + 0.4, 0), (0, 2.2)], 6, mat("Matte", ("9A4B33", "7C8A93")[i % 2]), bevel=0.02)
        roof.location = (x, 32, h)
        town += [box("house", (w, 5.4, h), (x, 32, h / 2), mat("Matte", ("E7D9C2", "D9C0A3", "EFE6D6")[i % 3])), roof] + [box("window", (1.2, 0.1, 1.3), (x + dx * w, 29.25, h * 0.6), mat("Matte", "4B6E8A")) for dx in (-0.27, 0.27)]
    join("Town", town)
    join("Sky", [box("sky", (520, 0.1, 190), (36, 90, 50), mat("Flat", "C6E4F6"))])


@model
def PatternsBall():
    """A basketball with a radius of 0.22 m. Its middle is the origin."""
    dark = mat("Matte", "3A2417")
    parts = [ball("ball", 0.22, (0, 0, 0), mat("Matte", "E2701F"))]
    for turn in (None, "X", "Y"):
        ring = lathe("seam", [(0.216, -0.006), (0.226, -0.006), (0.226, 0.006), (0.216, 0.006), (0.216, -0.006)], dark, seg=28)
        if turn:
            ring.data.transform(Matrix.Rotation(math.pi / 2, 4, turn))
        parts.append(ring)
    join("Ball", parts)


@model
def PatternsPackhouse():
    """Room: a packhouse for oranges. The belt runs along y = 0 with its top at z = 1, from x = -8 to 7. 1 unit is about half a metre."""
    floor, wall, frame = mat("Matte", "B7BCBF"), mat("Matte", "DDE4E3"), mat("Paint", "2F6B8E")
    join("Floor", [box("floor", (90, 40, 0.2), (0, 8, -0.1), floor)] + [box("line", (90, 0.14, 0.02), (0, y, 0.005), YELLOW) for y in (-2.0, 2.4)])
    parts = [box("wall", (90, 0.3, 14), (0, 9, 7), wall), box("skirt", (90, 0.34, 1.6), (0, 8.95, 0.8), mat("Matte", "8FA9A6"))]
    for x in range(-30, 34, 6):
        parts += [box("frame", (3.8, 0.1, 2.4), (x, 8.8, 7.0), WHITE), box("pane", (3.5, 0.12, 2.1), (x, 8.76, 7.0), mat("Flat", "BFE0F2")), box("bar", (0.1, 0.14, 2.1), (x, 8.74, 7.0), WHITE)]
    join("Wall", parts)
    belt = [box("belt", (15.2, 1.5, 0.12), (-0.4, 0, 0.94), mat("Matte", "2F343B")), box("side", (15.4, 0.12, 0.34), (-0.4, -0.8, 0.88), frame), box("side", (15.4, 0.12, 0.34), (-0.4, 0.8, 0.88), frame)]
    belt += [box("leg", (0.18, 0.18, 0.8), (x, y, 0.4), frame) for x in (-7.4, -3.4, 0.6, 4.6, 6.8) for y in (-0.7, 0.7)] + [tube("roll", 0.16, 1.5, (x, 0, 0.9), STEEL, axis="Y", seg=14) for x in (-8.0, 7.2)]
    join("Belt", belt)
    racks, wood, fruit = [], mat("Matte", "C49A63"), mat("Matte", "E98A1F")
    for x in (-17, -11, -4.5, 3.5, 10, 16.5):
        for level in range(3):
            racks.append(box("shelf", (5.0, 1.8, 0.14), (x, 7.4, 0.5 + 1.6 * level), mat("Matte", "6C7A86")))
            for k in range(3):
                racks += [box("crate", (1.36, 1.3, 0.8), (x - 1.6 + 1.6 * k, 7.3, 0.98 + 1.6 * level), wood), box("top", (1.2, 1.1, 0.16), (x - 1.6 + 1.6 * k, 7.3, 1.42 + 1.6 * level), fruit)]
        racks += [box("post", (0.14, 0.14, 5.2), (x + s * 2.5, 6.6, 2.6), mat("Matte", "55616B")) for s in (-1, 1)]
    join("Racks", racks)


@model
def PatternsCrate():
    """An open wooden crate, 1.2 wide and 0.7 high. It stands on the origin."""
    wood, dark = mat("Matte", "D1A266"), mat("Matte", "A97B45")
    parts = [box("base", (1.2, 0.9, 0.06), (0, 0, 0.03), dark)]
    for z in (0.17, 0.4, 0.62):
        parts += [box("slat", (1.2, 0.05, 0.17), (0, s * 0.43, z), wood, 0.01) for s in (-1, 1)] + [box("slat", (0.05, 0.82, 0.17), (s * 0.575, 0, z), wood, 0.01) for s in (-1, 1)]
    parts += [box("post", (0.09, 0.09, 0.7), (sx * 0.52, sy * 0.36, 0.36), dark) for sx in (-1, 1) for sy in (-1, 1)]
    join("Crate", parts)


@model
def PatternsMachine():
    """The counting machine at the right end of the belt. A crate comes out of it at x = -1.3, on a belt of height 1. The anchor Screen is the middle of its screen."""
    shell, dark = mat("Paint", "2F6B8E"), mat("Matte", "22303B")
    join("Shell", [box("body", (2.6, 2.6, 2.0), (0, 0, 3.0), shell, 0.08), box("back", (2.6, 0.5, 2.2), (0, 1.05, 1.1), shell, 0.04), box("side", (0.4, 2.6, 2.2), (1.1, 0, 1.1), shell, 0.04), box("lip", (0.2, 2.4, 0.3), (-1.25, 0, 2.05), YELLOW)])
    join("Screen", [box("rim", (2.1, 0.12, 1.3), (0, -1.33, 3.05), dark, 0.03), box("glass", (1.9, 0.06, 1.1), (0, -1.39, 3.05), mat("Matte", "0F1F2B"))])
    hopper = from_bmesh("hopper", lambda bm: bmesh.ops.create_cone(bm, cap_ends=False, segments=4, radius1=0.8, radius2=1.9, depth=1.2), mat("Metal", "C9CED6"), at=(0, 0, 4.6))
    hopper.data.transform(Matrix.Rotation(math.pi / 4, 4, "Z"))
    rnd = random.Random(3)
    join("Hopper", [hopper] + [from_bmesh("fruit", lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=0.26), mat("Matte", "E98A1F"), at=(rnd.uniform(-0.85, 0.85), rnd.uniform(-0.85, 0.85), 5.0 + rnd.uniform(-0.05, 0.25)), smooth=True) for _ in range(18)])
    anchor("Screen", 0, -1.45, 3.05)


@model
def PatternsMarket():
    """Room: a stall that sells cloth in a covered market. The rails for the strips hang at height 7, around x = 0 and y = 0. 1 unit is about 30 cm."""
    rnd = random.Random(8)
    join("Floor", [box("floor", (90, 40, 0.2), (0, 6, -0.1), mat("Matte", "A98F72"))] + [box("joint", (90, 0.05, 0.02), (0, y, 0.004), mat("Matte", "93795E")) for y in range(-8, 6, 2)] + [box("joint", (0.05, 16, 0.02), (x, -2, 0.004), mat("Matte", "93795E")) for x in range(-24, 25, 2)])
    join("Wall", [box("wall", (90, 0.3, 24), (0, 5.2, 12), mat("Matte", "EADFCB")), box("low", (90, 0.36, 1.2), (0, 5.15, 0.6), mat("Matte", "7A5B45"))])
    shelf, wood = [], mat("Matte", "9B7450")
    for x0 in (-17.4, 10.4):                        # shelves with rolls of cloth, to the left and right of the strips
        shelf += [box("side", (0.25, 1.8, 9.6), (x0 + s, 4.0, 4.8), wood) for s in (0, 7)]
        for level in range(5):
            shelf.append(box("shelf", (7, 1.8, 0.18), (x0 + 3.5, 4.0, 0.3 + 1.9 * level), wood))
            for k in range(8):
                shelf.append(tube("roll", 0.36, 1.5, (x0 + 0.65 + 0.82 * k, 3.7, 0.76 + 1.9 * level), mat("Matte", rnd.choice(("B23A48", "2A6F97", "E0A030", "3E7C59", "6C4A8B", "D96C3B", "ECE3D0"))), axis="Y", seg=14))
    join("Shelves", shelf)
    join("Posts", [box("post", (0.3, 0.3, 14), (s * 8.6, 0.3, 7), wood) for s in (-1, 1)] + [box("beam", (17.5, 0.3, 0.3), (0, 0.3, 9.4), wood)])
    flags = [side_profile("flag", [(-0.55, 0), (0.55, 0), (0, -1.0)], 0.04, mat("Matte", ("D9483B", "E3B23C", "2E7D9A", "3E7C59")[i % 4]), bevel=0.004) for i in range(13)]
    for i, f in enumerate(flags):
        f.location = (-7.8 + 1.3 * i, 0.1, 9.25)
    join("Flags", flags)


@model
def PatternsRail():
    """A rail of 11 units on which strips of cloth hang. Its middle is the origin."""
    rail = tube("rail", 0.075, 11.4, (0, 0, 0), mat("Paint", "3B6FC4"), seg=12)
    rail.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    join("Rail", [rail, ball("end", 0.13, (-5.7, 0, 0), BRASS), ball("end", 0.13, (5.7, 0, 0), BRASS)])
