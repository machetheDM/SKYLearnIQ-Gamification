"""Models that only the Mathematics exam problems of the topic Patterns need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


# ---- the mosaic panels ----------------------------------------------------------------------------------------------------
@model
def PatternsExamClinic():
    """Room: the front wall of a clinic. The wall is at y = 0 and is empty from x = -8 to 8. The panels stand on a ledge at z = 1.6."""
    wall, band, trim, glass, roof = mat("Matte", "EFD9B4"), mat("Matte", "B4552D"), mat("Matte", "0F766E"), mat("Matte", "5B7F99"), mat("Matte", "8C3B2A")
    parts = [box("wall", (64, 0.4, 9.4), (0, 0.2, 4.7), wall), box("base", (64, 0.5, 0.9), (0, 0.17, 0.45), band), box("ledge", (17, 0.5, 0.14), (0, -0.2, 1.53), mat("Matte", "7C6A55"), 0.03)]
    parts += [side_profile("bracket", [(-0.05, 0), (0.05, 0), (0.05, 0.3), (-0.05, 0.3)], 0.36, mat("Matte", "7C6A55"), bevel=0.005) for _ in range(5)]
    for i, b in enumerate(parts[-5:]):
        b.location = (-7.6 + 3.8 * i, -0.18, 1.16)
    join("Wall", parts)
    far = []
    for s in (-1, 1):
        for x in (10.4, 18.6):
            far += [box("frame", (3.0, 0.14, 2.8), (s * x, -0.05, 3.9), trim, 0.03), box("pane", (2.6, 0.16, 2.4), (s * x, -0.07, 3.9), glass), box("bar", (0.1, 0.18, 2.4), (s * x, -0.08, 3.9), trim), box("bar", (2.6, 0.18, 0.1), (s * x, -0.08, 4.3), trim), box("sill", (3.3, 0.4, 0.12), (s * x, -0.14, 2.45), band)]
        far += [box("frame", (2.6, 0.14, 4.6), (s * 14.5, -0.05, 2.3), trim, 0.03), box("door", (2.2, 0.18, 4.3), (s * 14.5, -0.07, 2.15), mat("Matte", "14532D" if s < 0 else "1E5AA8")), ball("knob", 0.09, (s * 14.5 + 0.8, -0.2, 2.1), BRASS)]
    join("Openings", far)
    painted = []                                    # a painted band of triangles, high on the wall
    for i, x in enumerate(range(-30, 31, 2)):
        for up, c in ((True, ("1E5AA8", "D9683B", "0F766E")[i % 3]), (False, ("E3B23C", "7B4B94")[i % 2])):
            t = side_profile("tri", [(-0.9, 0), (0.9, 0), (0, 0.8)] if up else [(-0.9, 0.8), (0, 0), (0.9, 0.8)], 0.04, mat("Matte", c), bevel=0.004)
            t.location = (x if up else x + 1, -0.02, 8.0)
            painted.append(t)
    join("Band", painted + [box("line", (64, 0.05, 0.09), (0, -0.02, z), band) for z in (7.85, 8.95)])
    top = [box("gutter", (66, 0.4, 0.3), (0, -0.5, 9.5), WHITE), box("sheet", (66, 6, 0.16), (0, 0, 0), roof)]
    top[1].data.transform(Matrix.Rotation(math.radians(20), 4, "X"))
    top[1].location = (0, 2.4, 10.6)
    join("Roof", top)
    join("Ground", [box("earth", (160, 70, 0.2), (0, 10, -0.16), mat("Matte", "C9A877")), box("paving", (64, 7, 0.2), (0, -3.5, -0.1), mat("Matte", "C8C2B6"))] + [box("joint", (0.05, 7, 0.02), (x, -3.5, 0.002), mat("Matte", "A59E90")) for x in range(-30, 31, 2)]
         + [box("joint", (64, 0.05, 0.02), (0, y, 0.002), mat("Matte", "A59E90")) for y in (-1.75, -3.5, -5.25)])
    tools = []                                      # below the ledge: crates of tiles, a bucket of grout
    for x, c in ((-6.6, "2563EB"), (-5.1, "F8FAFC"), (5.4, "2563EB"), (6.9, "F8FAFC")):
        tools += [box("side", (1.2, 0.05, 0.55), (x, y, 0.28), WOOD) for y in (-1.45, -0.75)] + [box("side", (0.05, 0.7, 0.55), (x + s * 0.58, -1.1, 0.28), WOOD) for s in (-1, 1)]
        tools += [box("tile", (0.3, 0.3, 0.08), (x - 0.36 + 0.36 * (i % 3), -1.28 + 0.36 * (i // 3), 0.5 + 0.03 * (i % 2)), mat("Matte", c), 0.01) for i in range(6)]
    tools += [lathe("bucket", [(0, 0), (0.3, 0), (0.4, 0.68), (0.36, 0.68), (0.28, 0.08), (0, 0.08)], mat("Matte", "334155"), at=(3.6, -1.1, 0), seg=20), tube("grout", 0.33, 0.02, (3.6, -1.1, 0.5), mat("Matte", "CBD5E1"), seg=20)]
    join("Tools", tools)
    rnd, green = random.Random(4), []
    for x in (-12.4, -8.9, 8.9, 12.4, -20.6, 20.6):
        green += [lathe("pot", [(0, 0), (0.45, 0), (0.62, 0.8), (0.54, 0.8), (0, 0.7)], mat("Matte", "9A4B33"), at=(x, -0.9, 0), seg=16)]
        green += [ball("leaf", rnd.uniform(0.34, 0.5), (x + rnd.uniform(-0.3, 0.3), -0.9 + rnd.uniform(-0.2, 0.2), rnd.uniform(1.0, 1.7)), mat("Matte", rnd.choice(("3E7B3A", "5C8C3F", "4E7F3A")))) for _ in range(6)]
    join("Plants", green)
    join("Sky", [box("sky", (340, 0.1, 190), (0, 60, 40), mat("Flat", "BFE1F5"))])


# ---- the block race -------------------------------------------------------------------------------------------------------
@model
def PatternsExamField():
    """Room: the grass inside the track of a stadium, at z = 0. It is empty from x = -9 to 9 and from y = -3 to 10."""
    light, dark, track, line = mat("Matte", "7DB45E"), mat("Matte", "72A855"), mat("Matte", "B5533A"), mat("Matte", "F3EFE6")
    join("Grass", [box("grass", (120, 34, 0.2), (0, -3.6, -0.1), light)] + [box("stripe", (4, 34, 0.02), (x, -3.6, 0.002), dark) for x in range(-56, 60, 8)])
    join("Track", [box("track", (120, 6.4, 0.2), (0, 16.6, -0.09), track)] + [box("lane", (120, 0.08, 0.02), (0, 13.5 + 1.03 * k, 0.015), line) for k in range(7)] + [box("edge", (120, 0.2, 0.12), (0, 13.35, 0.04), line)])
    seats = [box("front", (120, 0.3, 1.5), (0, 21.4, 0.75), mat("Matte", "E7E2D6")), box("apron", (120, 2, 0.2), (0, 20.6, -0.09), mat("Matte", "C9C3B8"))]
    for k in range(12):
        seats += [box("step", (120, 1, 0.5), (0, 22 + k, 1.2 + 0.5 * k), mat("Matte", "B9BDC2"))]
        seats += [box("seats", (7.4, 0.5, 0.42), (x, 22.1 + k, 1.62 + 0.5 * k), mat("Matte", ("2F6FB8", "F2B632", "2F6FB8", "D9534F")[(x // 9) % 4])) for x in range(-54, 58, 9)]
    join("Stand", seats)
    join("Roof", [box("roof", (124, 13, 0.4), (0, 29, 14), WHITE)] + [box("post", (0.5, 0.5, 13), (x, 35, 7), STEEL) for x in range(-54, 58, 18)] + [box("back", (120, 0.4, 8), (0, 35.5, 4), mat("Matte", "CDD3D9"))])
    cones = []
    for x in (-8.4, 8.6):
        for y in (-2.4, 11.2):
            cones += [tube("cone", 0.22, 0.5, (x, y, 0.27), mat("Paint", "F97316"), seg=14, top=0.05), box("foot", (0.5, 0.5, 0.04), (x, y, 0.02), mat("Paint", "F97316"))]
    join("Cones", cones)
    join("Sky", [box("sky", (420, 0.1, 220), (0, 90, 40), mat("Flat", "BFE1F5"))])


# ---- the diver at Sodwana Bay ---------------------------------------------------------------------------------------------
@model
def PatternsExamSea():
    """Room: the sea. The surface is at z = 0 and the sand at z = -9.3. The water is empty from y = -1 to 3. A boat lies at x = -1.2, behind y = 1."""
    top, deep, bands = (0x4F, 0xB3, 0xD9), (0x12, 0x3F, 0x73), 16
    water = []
    for i in range(bands):
        c = "".join(f"{round(a + (b - a) * i / (bands - 1)):02X}" for a, b in zip(top, deep))
        water.append(box("band", (120, 0.2, 0.7), (0, 9, -0.35 - 0.7 * i), mat("Flat", c)))
    join("Water", water)
    join("Surface", [box("top", (120, 9, 0.05), (0, 4.5, -0.03), mat("Flat", "A9DDF0")), box("line", (120, 0.05, 0.07), (0, 0, -0.03), mat("Flat", "E6F6FC"))])
    sand, rnd = mat("Matte", "C9B787"), random.Random(11)
    floor = [box("sand", (120, 14, 8), (0, 3, -13.3), sand)]
    for _ in range(26):                             # low hills of sand and dark rocks
        x, y = rnd.uniform(-26, 26), rnd.uniform(3.4, 8)
        floor += [lathe("hill", [(rnd.uniform(1.2, 2.6), 0), (0.9, 0.22), (0, 0.32)], sand, at=(x, y, -9.32), seg=14)]
        floor += [ball("rock", rnd.uniform(0.25, 0.6), (rnd.uniform(-26, 26), rnd.uniform(3.4, 7.5), -9.3), mat("Matte", rnd.choice(("5D6470", "4C5563", "6E6A62")))) for _ in range(2)]
    join("Floor", floor)
    coral = []
    for i in range(34):
        x, y, c = rnd.uniform(-24, 24), rnd.uniform(3, 7), mat("Matte", rnd.choice(("E4572E", "F2A541", "C94F7C", "7A5BA6", "3E9C8F")))
        if i % 3 == 0:                              # a fan of branches
            coral += [pipe("branch", [(x, y, -9.3), (x + 0.16 * k, y, -9.0), (x + 0.3 * k, y, -9.0 + rnd.uniform(0.4, 0.8))], 0.055, c, seg=6) for k in (-2, -1, 0, 1, 2)]
        elif i % 3 == 1:                            # a round coral
            coral += [ball("brain", rnd.uniform(0.3, 0.5), (x, y, -9.2), c)]
        else:                                       # tubes
            coral += [lathe("tube", [(0.08, 0), (0.14, 0.6 + 0.12 * k), (0.09, 0.6 + 0.12 * k), (0.05, 0.1)], c, at=(x + 0.24 * k, y, -9.3), seg=8) for k in range(3)]
    join("Coral", coral)
    fish = []
    for gx, gy, gz, c in ((1.2, 6, -2.2, "F4C542"), (9.4, 6, -2.6, "F08A4B"), (4.6, 7, -7.4, "F4C542")):
        for _ in range(8):
            x, y, z, m = gx + rnd.uniform(-1.2, 1.2), gy + rnd.uniform(-0.8, 0.8), gz + rnd.uniform(-0.6, 0.6), mat("Matte", c)
            fish += [side_profile("fish", [(-0.2, 0), (-0.08, 0.09), (0.1, 0.07), (0.2, 0), (0.1, -0.07), (-0.08, -0.09)], 0.06, m, at=(x, y, z), bevel=0.01), side_profile("tail", [(-0.32, 0.09), (-0.17, 0), (-0.32, -0.09)], 0.03, m, at=(x, y, z), bevel=0.005)]
    join("Fish", fish)
    white, red, dark = mat("Paint", "F8FAFC"), mat("Paint", "DC2626"), mat("Matte", "334155")
    boat = [side_profile("hull", [(-1.5, 0.42), (1.75, 0.5), (1.2, -0.22), (-1.35, -0.22)], 1.3, white, at=(-1.2, 1.9, 0)), side_profile("stripe", [(-1.5, 0.3), (1.66, 0.38), (1.6, 0.28), (-1.48, 0.2)], 1.34, mat("Paint", "F97316"), at=(-1.2, 1.9, 0), bevel=0.01),
            box("deck", (2.4, 1.1, 0.06), (-1.3, 1.9, 0.44), WOOD), box("motor", (0.28, 0.32, 0.6), (-2.85, 1.9, 0.42), dark, 0.05), box("shade", (1.5, 1.2, 0.06), (-1.45, 1.9, 1.3), mat("Paint", "1D4ED8"), 0.02)]
    boat += [tube("post", 0.03, 0.84, (-1.45 + 0.68 * s, 1.9 + 0.5 * t, 0.88), dark, seg=8) for s in (-1, 1) for t in (-1, 1)]
    boat += [box("flag", (0.5, 0.03, 0.34), (-0.42, 1.9, 1.32), red), side_profile("sash", [(-0.25, 0.17), (-0.15, 0.17), (0.25, -0.17), (0.15, -0.17)], 0.05, white, at=(-0.42, 1.9, 1.32), bevel=0.005), tube("mast", 0.025, 1.1, (-0.68, 1.9, 0.98), dark, seg=8)]
    join("Boat", boat)
    hills = [side_profile("dunes", [(-60, 0), (-60, 1.6), (-44, 2.8), (-30, 1.9), (-18, 3.1), (-4, 2.0), (8, 2.9), (22, 1.8), (36, 3.2), (60, 1.5), (60, 0)], 1, mat("Matte", "6E9A62"), at=(0, 40, 0), bevel=0.02), box("beach", (120, 1, 0.8), (0, 38, 0.4), mat("Matte", "E9D9A8"))]
    join("Land", hills + [box("far", (160, 30, 0.05), (0, 24, -0.03), mat("Flat", "6FC3DF"))])
    join("Sky", [box("sky", (340, 0.1, 190), (0, 60, 40), mat("Flat", "BFE1F5"))])


@model
def PatternsExamDiver():
    """A scuba diver who swims to +x, 1,7 long, with her middle at the origin. LegA and LegB kick about their hips. The yellow box on her arm is the dive computer."""
    suit, skin, pink, dark = mat("Matte", "1F2937"), mat("Matte", "8D5A3B"), mat("Paint", "EC4899"), mat("Matte", "0F172A")
    body = [side_profile("chest", [(-0.28, 0.1), (0.2, 0.15), (0.34, 0.08), (0.34, -0.08), (0.2, -0.14), (-0.28, -0.1)], 0.3, suit, bevel=0.05), box("vest", (0.34, 0.34, 0.27), (0.1, 0, 0.0), pink, 0.06)]
    body += [ball("head", 0.14, (0.5, 0, 0.05), skin), ball("hood", 0.145, (0.475, 0, 0.075), suit), box("mask", (0.09, 0.2, 0.1), (0.61, 0, 0.07), mat("Paint", "FACC15"), 0.02), box("glass", (0.03, 0.17, 0.07), (0.655, 0, 0.07), mat("Matte", "BAE6FD"), 0.01), box("mouth", (0.08, 0.09, 0.07), (0.63, 0, -0.04), dark, 0.02)]
    body += [pipe("hose", [(0.62, -0.05, -0.04), (0.45, -0.2, 0.02), (0.22, -0.12, 0.26)], 0.02, dark, seg=8)]
    body += [pipe("arm", [(0.24, y, -0.06), (0.42, y * 1.15, -0.24), (0.66, y * 0.9, -0.24)], 0.055, suit, seg=8) for y in (-0.19, 0.19)] + [ball("hand", 0.06, (0.7, y * 0.9, -0.24), skin) for y in (-0.19, 0.19)] + [box("computer", (0.11, 0.1, 0.06), (0.56, -0.19, -0.18), mat("Paint", "FACC15"), 0.01)]
    tank = lathe("tank", [(0, -0.33), (0.09, -0.32), (0.105, -0.26), (0.105, 0.2), (0.06, 0.29), (0.03, 0.31), (0.03, 0.36), (0, 0.36)], mat("Paint", "F8FAFC"), seg=16)
    tank.data.transform(Matrix.Rotation(math.radians(90), 4, "Y"))
    tank.location = (-0.02, 0, 0.25)
    join("Body", body + [tank], (0, 0, 0))
    for name, y in (("LegA", -0.09), ("LegB", 0.09)):
        join(name, [pipe("leg", [(-0.24, y, 0), (-0.55, y, -0.02), (-0.86, y, 0.02)], 0.065, suit, seg=10), side_profile("fin", [(-0.84, 0.05), (-1.24, 0.09), (-1.24, 0.03), (-0.84, -0.04)], 0.17, pink, at=(0, y, 0), bevel=0.01)], (-0.24, y, 0))


@model
def PatternsExamTurtle():
    """A sea turtle that swims to +x, 1,1 long, with its middle at the origin."""
    skin, shell = mat("Matte", "8FA35B"), mat("Matte", "6B4F2A")
    shape = lathe("shell", [(0, -0.1), (0.3, -0.08), (0.36, 0), (0.28, 0.12), (0.14, 0.19), (0, 0.21)], shell, seg=18)
    shape.scale = (1.15, 0.9, 1)
    parts = [shape, ball("head", 0.11, (0.53, 0, 0.04), skin), ball("neck", 0.09, (0.42, 0, 0.01), skin), ball("eye", 0.02, (0.59, -0.08, 0.07), BLACK)]
    for s in (-1, 1):
        parts += [side_profile("front", [(0.28, 0.02), (0.36, -0.04), (0.02, -0.4), (-0.06, -0.38)], 0.05, skin, at=(0, s * 0.27, 0), bevel=0.01), side_profile("back", [(-0.26, 0.02), (-0.2, -0.05), (-0.46, -0.16), (-0.5, -0.1)], 0.05, skin, at=(0, s * 0.2, 0), bevel=0.01)]
    join("Turtle", parts, (0, 0, 0))


@model
def PatternsExamRobot():
    """An underwater robot that looks to +x, 1,3 long, with its middle at the origin."""
    yellow, dark, lamp = mat("Paint", "FACC15"), mat("Matte", "1F2937"), mat("Matte", "E0F2FE")
    parts = [box("float", (1.2, 0.62, 0.26), (0, 0, 0.22), yellow, 0.05), box("frame", (1.1, 0.56, 0.06), (0, 0, -0.32), dark, 0.02), box("core", (0.8, 0.36, 0.26), (0, 0, -0.06), mat("Metal", "9CA3AF"), 0.03), tube("eye", 0.14, 0.2, (0.52, 0, -0.04), dark, seg=16), ball("lens", 0.11, (0.55, -0.05, -0.04), mat("Matte", "7DB4FF"))]
    parts += [box("post", (0.06, 0.06, 0.52), (x, y, -0.08), dark) for x in (-0.5, 0.5) for y in (-0.25, 0.25)] + [tube("lamp", 0.06, 0.08, (0.4, -0.32, z), lamp, axis="Y", seg=12) for z in (0.02, -0.18)] + [tube("ring", 0.14, 0.1, (-0.3, -0.3, -0.06), dark, axis="Y", seg=16), tube("blade", 0.05, 0.12, (-0.3, -0.3, -0.06), BRASS, axis="Y", seg=8)]
    join("Robot", parts, (0, 0, 0))


# ---- the shoe boxes in the storeroom --------------------------------------------------------------------------------------
@model
def PatternsExamStoreroom():
    """Room: the storeroom of a shoe shop. The back wall is at y = 0.6. The shelves stand in front of it, from x = -7.2 to 7.2 and from z = 0.4 to 8.6. The top right corner has a window."""
    wall, trim, floor, dark = mat("Matte", "DCE5E3"), mat("Matte", "7FA39B"), mat("Matte", "B9A184"), mat("Matte", "334155")
    join("Wall", [box("wall", (60, 0.3, 13), (0, 0.75, 6.5), wall), box("skirting", (60, 0.36, 0.4), (0, 0.72, 0.2), trim), box("rail", (60, 0.34, 0.08), (0, 0.72, 9.6), trim)])
    join("Floor", [box("floor", (60, 26, 0.2), (0, -12, -0.1), floor)] + [box("joint", (0.04, 26, 0.02), (x, -12, 0.002), mat("Matte", "9F8768")) for x in range(-28, 30, 2)])
    window = [box("frame", (3.0, 0.14, 2.0), (5.3, 0.55, 7.5), WHITE, 0.03), box("pane", (2.7, 0.16, 1.7), (5.3, 0.53, 7.5), mat("Flat", "BFE1F5")), box("bar", (0.08, 0.2, 1.7), (5.3, 0.52, 7.5), WHITE), box("bar", (2.7, 0.2, 0.08), (5.3, 0.52, 7.5), WHITE), box("sill", (3.2, 0.4, 0.1), (5.3, 0.45, 6.45), WHITE)]
    join("Window", window)
    side = []
    for s in (-1, 1):                               # a door on the left, a table with shoes on the right, and loose boxes
        for i, (x, z, w, c) in enumerate(((9.2, 0.35, 1.5, "C2410C"), (10.9, 0.35, 1.5, "0F766E"), (10.0, 1.05, 1.5, "1D4ED8"))):
            side += [box("carton", (w, 1.0, 0.66), (s * x, -0.4, z), mat("Matte", c), 0.02), box("lid", (w + 0.08, 1.08, 0.16), (s * x, -0.4, z + 0.27), WHITE, 0.02), box("label", (0.5, 0.02, 0.24), (s * x, -0.91, z - 0.06), mat("Matte", "F8FAFC"))]
    side += [box("frame", (3, 0.14, 6), (-13.8, 0.55, 3), trim, 0.03), box("door", (2.6, 0.2, 5.8), (-13.8, 0.52, 2.9), mat("Matte", "14532D")), ball("knob", 0.1, (-12.8, 0.36, 2.8), BRASS)]
    ladder = [pipe("side", [(13.2 + x, -0.9, 0), (13.2 + x, 0.4, 6.6)], 0.07, WOOD, seg=8) for x in (0, 1.3)] + [box("rung", (1.3, 0.12, 0.08), (13.85, -0.9 + 1.3 * k / 9, 6.6 * k / 9), WOOD) for k in range(1, 9)]
    join("Side", side + ladder)
    join("Lamps", [box("lamp", (4, 0.5, 0.14), (x, -2.5, 11), mat("Flat", "FFF7D6")) for x in (-7, 0, 7)] + [tube("cord", 0.02, 2, (x, -2.5, 12), dark, seg=6) for x in (-7, 0, 7)])


# ---- the water-saving chain -----------------------------------------------------------------------------------------------
@model
def PatternsExamTown():
    """Room: a dry open field between houses, at z = 0. A circle with radius 7.4 round the origin is empty. Behind it stands a water tower."""
    dry, road, line = mat("Matte", "D9C08C"), mat("Matte", "8B8E93"), mat("Matte", "F3EFE6")
    join("Ground", [box("veld", (200, 200, 0.2), (0, 0, -0.12), dry), tube("field", 7.4, 0.04, (0, 0, -0.012), mat("Matte", "CDB27A"), seg=64)])
    join("Roads", [box("road", (200, 2.6, 0.04), (0, y, -0.01), road) for y in (15.5, -15.5)] + [box("road", (2.6, 200, 0.04), (x, 0, -0.012), road) for x in (-17, 17)] + [box("dash", (1.1, 0.12, 0.02), (x, y, 0.02), line) for y in (15.5, -15.5) for x in range(-60, 62, 3)])
    rnd = random.Random(8)
    walls, roofs, tanks, green = [], [], [], []
    for x in range(-32, 33, 6):
        for y in (-26, -20.5, -11, 11.2, 20.5, 26, 32):
            if abs(abs(x) - 17) < 3.4 or (abs(x) < 9 and abs(y) < 12) and x * x + y * y < 120:
                continue
            cx, cy, w, d, h = x + rnd.uniform(-0.6, 0.6), y + rnd.uniform(-0.4, 0.4), rnd.uniform(2.6, 3.4), rnd.uniform(2.0, 2.6), rnd.uniform(1.1, 1.4)
            walls += [box("wall", (w, d, h), (cx, cy, h / 2), mat("Matte", rnd.choice(("F1E3C6", "E7C9A9", "D8E3E0", "F4F1E8", "E9B7A0")))), box("door", (0.5, 0.06, 0.85), (cx - 0.3, cy - d / 2, 0.42), mat("Matte", "7C4A2D")), box("pane", (0.6, 0.06, 0.45), (cx + 0.6, cy - d / 2, 0.75), mat("Matte", "5B7F99"))]
            roofs += [side_profile("roof", [(-w / 2 - 0.2, 0), (0, 0.75), (w / 2 + 0.2, 0)], d + 0.4, mat("Matte", rnd.choice(("9A4B33", "7F8A94", "5E7F5B", "A65D3A"))), at=(cx, cy, h), bevel=0.01)]
            tanks += [tube("tank", 0.38, 1.0, (cx + w / 2 + 0.55, cy, 0.5), mat("Matte", "2F6B4F"), seg=14), tube("lid", 0.2, 0.1, (cx + w / 2 + 0.55, cy, 1.05), mat("Matte", "24543E"), seg=10)]
            if rnd.random() < 0.6:
                gx, gy = cx - w / 2 - 0.8, cy + rnd.uniform(-1, 1)
                green += [tube("trunk", 0.08, 0.8, (gx, gy, 0.4), WOOD, seg=6)] + [lathe("leaf", [(0, 0.6), (0.62, 0.9), (0.7, 1.3), (0.4, 1.7), (0, 1.85)], mat("Matte", rnd.choice(("6E8B4A", "7D9450", "5F7F45"))), at=(gx, gy, 0), seg=9)]
    join("Walls", walls)
    join("Roofs", roofs)
    join("Tanks", tanks)
    join("Trees", green)
    tower = [lathe("bowl", [(0, 4.4), (0.5, 4.5), (1.7, 5.6), (1.7, 7.0), (0, 7.7)], mat("Matte", "DCE5EA"), at=(-12.2, 9.5, 0), seg=24), tube("core", 0.45, 4.8, (-12.2, 9.5, 2.4), mat("Matte", "C2CCD3"), seg=14), tube("band", 1.74, 0.3, (-12.2, 9.5, 6.2), mat("Matte", "1D4ED8"), seg=24)]
    join("Tower", tower)
    join("Sky", [box("sky", (460, 0.1, 240), (0, 98, 40), mat("Flat", "BFE1F5"))])


# ---- the camera at the waterhole ------------------------------------------------------------------------------------------
@model
def PatternsExamWaterhole():
    """Room: a waterhole in the bushveld. A rail lies from x = -7.4 to 7.4 at y = 0, with its top at z = 0.3. The ground in front of it is empty to y = -7, and the water lies behind y = 4.6."""
    earth, wet, water, rnd = mat("Matte", "D8B67C"), mat("Matte", "A98455"), mat("Matte", "5FA8BF"), random.Random(5)
    ground = [box("veld", (200, 200, 0.2), (0, 0, -0.12), earth)]
    for r, m, z in ((1.0, wet, 0.0), (0.9, water, 0.012)):
        pond = tube("pond", r, 0.03, (0, 0, 0), m, seg=40)
        pond.scale = (9.5, 4.2, 1)
        pond.location = (0.6, 9.4, z)
        ground.append(pond)
    join("Ground", ground)
    steel, dark = mat("Metal", "8A94A0"), mat("Matte", "5B4630")
    join("Rail", [box("bar", (14.8, 0.07, 0.12), (0, y, 0.24), steel) for y in (-0.22, 0.22)] + [box("sleeper", (0.22, 0.8, 0.18), (-7.2 + 0.96 * k, 0, 0.09), dark) for k in range(16)] + [box("stop", (0.16, 0.7, 0.5), (s * 7.45, 0, 0.3), mat("Paint", "DC2626")) for s in (-1, 1)])
    trees = []
    for x, y, h in ((-12, 7, 3.4), (-17, 15, 4.2), (12.6, 8, 3.6), (18, 17, 4.4), (-7, 20, 3.8), (6.4, 21, 4.1), (-27, 22, 4.4), (28, 24, 4.6), (1, 30, 4.4), (-15, 32, 4.6), (16, 34, 4.4)):
        green = mat("Matte", rnd.choice(("6F8F45", "7D9A4B", "5F8040")))
        trees += [pipe("trunk", [(x, y, 0), (x + 0.15, y, h * 0.55), (x - 0.5, y, h * 0.9)], 0.13, WOOD, seg=6), pipe("branch", [(x + 0.13, y, h * 0.5), (x + 0.8, y, h * 0.9)], 0.09, WOOD, seg=6)]
        trees += [lathe("crown", [(0, h * 0.84), (1.7, h * 0.9), (2.1, h), (1.2, h * 1.12), (0, h * 1.16)], green, at=(x + rnd.uniform(-0.2, 0.3), y, 0), seg=11)]
    join("Trees", trees)
    tufts = []
    for _ in range(60):
        x, y = rnd.uniform(-22, 22), rnd.uniform(-9, 26)
        if (abs(x) < 8.6 and y < 3) or ((x - 0.6) / 10) ** 2 + ((y - 9.4) / 4.8) ** 2 < 1:
            continue
        tufts += [lathe("tuft", [(0, 0), (0.12, 0), (0.3, 0.42), (0, 0.2)], mat("Matte", rnd.choice(("BFA14F", "A9984A", "8E9A4B"))), at=(x, y, 0), seg=6)]
    join("Grass", tufts)
    hills = [side_profile("hills", [(-110, 0), (-110, 5), (-70, 9), (-46, 5), (-20, 11), (4, 6), (30, 10), (60, 5), (86, 8), (110, 4), (110, 0)], 1, mat("Matte", "9A9A72"), at=(0, 88, 0), bevel=0.02)]
    join("Hills", hills)
    join("Sky", [box("sky", (460, 0.1, 240), (0, 96, 40), mat("Flat", "BFE1F5"))])


@model
def PatternsExamCamera():
    """A camera on a small cart. The wheels stand on z = 0 and the lens looks to +y, away from the learner. Its middle is x = 0."""
    dark, body, red = mat("Matte", "1F2937"), mat("Paint", "334155"), mat("Paint", "F97316")
    parts = [box("cart", (0.8, 0.62, 0.14), (0, 0, 0.2), red, 0.03)] + [tube("wheel", 0.11, 0.08, (x, y, 0.11), dark, axis="Y", seg=14) for x in (-0.26, 0.26) for y in (-0.22, 0.22)]
    parts += [tube("post", 0.07, 0.4, (0, 0, 0.46), STEEL, seg=10), box("body", (0.56, 0.5, 0.42), (0, 0, 0.86), body, 0.04), tube("lens", 0.16, 0.36, (0, 0.4, 0.86), dark, axis="Y", seg=16), box("finder", (0.2, 0.26, 0.12), (0, -0.04, 1.13), body, 0.02), box("lamp", (0.08, 0.03, 0.08), (0.17, -0.26, 0.97), mat("Flat", "4ADE80")), box("screen", (0.26, 0.03, 0.2), (-0.08, -0.26, 0.86), mat("Flat", "93C5FD"))]
    join("Camera", parts, (0, 0, 0))
