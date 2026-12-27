"""Models that only the Mathematics exam problems of the topic Probability need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


# ---- the triathlon club -----------------------------------------------------------------------------------------------------
@model
def ProbabilityExamBottle():
    """A sports bottle, 0.86 high, that stands on z = 0. Colour the part Body."""
    dark = mat("Matte", "1E293B")
    join("Body", [lathe("body", [(0, 0), (0.19, 0), (0.21, 0.03), (0.21, 0.26), (0.18, 0.33), (0.21, 0.4), (0.21, 0.55), (0.12, 0.65), (0, 0.65)], mat("Paint", "2563EB"), seg=12)], (0, 0, 0))
    join("Lid", [lathe("lid", [(0, 0.62), (0.14, 0.62), (0.14, 0.72), (0.06, 0.75), (0.06, 0.86), (0, 0.86)], dark, seg=10)], (0, 0, 0))


@model
def ProbabilityExamBeach():
    """Room: a beach in metres. The sand is at z = 0. The middle, x -12 to 12 and y -9 to 8.5, is clear. The sea begins at y 13."""
    rnd = random.Random(4)
    join("Sand", [box("sand", (170, 70, 0.2), (0, -21.5, -0.12), mat("Matte", "DDC48C")), box("wet", (170, 1.6, 0.02), (0, 8.2, -0.02), mat("Matte", "CDB583"))])
    parts = [box("sea", (260, 60, 0.1), (0, 38.8, -0.06), mat("Matte", "2F8FB3")), box("shallow", (260, 3.6, 0.02), (0, 10.6, 0), mat("Matte", "5DB6CB"))]
    for y, z in ((8.85, 0.02), (10.6, 0.03), (13.4, 0.03)):
        parts.append(pipe("foam", [(x * 3 - 60, y + 0.35 * math.sin(x * 1.3 + y) + rnd.uniform(-0.1, 0.1), z) for x in range(41)], 0.13 if y < 9 else 0.09, WHITE, 6))
    join("Sea", parts)
    buoys, orange = [], mat("Paint", "F97316")
    for x, y in ((-9, 15), (-3, 16.5), (4, 16.5), (10, 15)):
        buoys += [tube("buoy", 0.6, 1.4, (x, y, 0.6), orange, axis="Z", seg=12, top=0.12), tube("band", 0.63, 0.25, (x, y, 0.1), WHITE, axis="Z", seg=12)]
    join("Buoys", buoys)
    camp = []
    for x, y, c in ((-12.5, 4.5, "2563EB"), (-13.5, -3, "F5B81C"), (12.5, 4, "059669"), (13.5, -3.5, "DC2626")):
        camp += [tube("pole", 0.05, 2.4, (x, y, 1.2), WHITE, axis="Z", seg=8), tube("shade", 1.7, 0.6, (x, y, 2.4), mat("Matte", c), axis="Z", seg=10, top=0.05), box("towel", (0.9, 1.9, 0.03), (x + 0.6, y - 1, 0.01), mat("Matte", "F1F5F9"))]
    join("Camp", camp)
    join("Hills", [from_bmesh("hill", lambda bm, r=r, h=h: (bmesh.ops.create_uvsphere(bm, u_segments=16, v_segments=8, radius=r), bmesh.ops.scale(bm, vec=(1, 0.4, h), verts=bm.verts)), mat("Matte", c), at=(x, y, -0.5), smooth=True) for x, y, r, h, c in ((-46, 68, 24, 0.22, "7F9A78"), (52, 70, 20, 0.2, "8AA383"))])
    join("Sky", [box("sky", (340, 0.1, 190), (0, 74, 40), mat("Flat", "CBE7F5"))])


# ---- the lockers with codes -------------------------------------------------------------------------------------------------
@model
def ProbabilityExamKey():
    """A push key, 0.84 wide and 0.76 high, that sticks out 0.4 from the panel at y = 0. Colour the part Key."""
    join("Key", [box("key", (0.84, 0.4, 0.76), (0, -0.2, 0), mat("Matte", "F1F5F9"), 0.07)], (0, 0, 0))


@model
def ProbabilityExamLockers():
    """Room: a wall of lockers in a library, with a key panel in front of it. The front of the panel is at y = 0: x -7.4 to 6.8 and z -0.3 to 5.3."""
    colours = [mat("Matte", c) for c in ("2B6C8F", "357FA3", "2F7489")]
    dark, frame = mat("Matte", "1F2937"), mat("Matte", "CBD5E1")
    join("Panel", [box("panel", (14.2, 0.5, 5.6), (-0.3, 0.25, 2.5), dark, 0.08), box("rim", (14.6, 0.4, 6.0), (-0.3, 0.32, 2.5), STEEL, 0.1)])
    join("Rows", [box("groove", (10.2, 0.02, 0.92), (0, -0.005, 0.5 + i), mat("Matte", "0F172A")) for i in range(5)])
    doors, metal = [], []
    for i in range(16):
        for k in range(8):
            x, z = -21.75 + 2.9 * i, -5.2 + 2.3 * k
            if -8.5 < x < 7.5 and 0.8 < z < 4.2:
                continue
            doors.append(box("door", (2.7, 0.1, 2.1), (x, 1.0, z), colours[(i * 5 + k * 3) % 3]))
            metal += [box("handle", (0.12, 0.14, 0.5), (x + 1.0, 0.92, z), STEEL), box("card", (0.8, 0.02, 0.34), (x - 0.5, 0.94, z + 0.55), WHITE)]
    join("Doors", doors)
    join("Metal", metal + [box("wall", (60, 0.3, 24), (0, 1.25, 3), frame)])
    join("Floor", [box("floor", (60, 14, 0.2), (0, -5.5, -6.6), mat("Matte", "B7A58A"))])


# ---- the packhouse with crates of fruit --------------------------------------------------------------------------------------
@model
def ProbabilityExamFruitCrate():
    """A crate of fruit, 1.5 wide, 1.1 deep and 0.75 high, that stands on z = 0. Colour the part Fruit."""
    wood, dark = mat("Matte", "C99A5B"), mat("Matte", "A87B42")
    parts = [box("floor", (1.46, 1.06, 0.06), (0, 0, 0.05), dark)] + [box("post", (0.12, 0.12, 0.62), (x, y, 0.31), dark) for x in (-0.68, 0.68) for y in (-0.48, 0.48)]
    for z in (0.14, 0.34, 0.54):
        parts += [box("slat", (1.5, 0.05, 0.15), (0, y, z), wood, 0.01) for y in (-0.54, 0.54)] + [box("slat", (0.05, 1.08, 0.15), (x, 0, z), wood, 0.01) for x in (-0.73, 0.73)]
    join("Crate", parts, (0, 0, 0))
    rnd, fruit, skin = random.Random(2), [], mat("Paint", "F97316")
    for i in range(5):
        for k in range(4):
            fruit.append(from_bmesh("fruit", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=10, v_segments=7, radius=0.155), skin, at=(-0.54 + 0.27 * i + rnd.uniform(-0.02, 0.02), -0.38 + 0.255 * k, 0.55 + rnd.uniform(-0.03, 0.06)), smooth=True))
    join("Fruit", fruit, (0, 0, 0))


@model
def ProbabilityExamContainer():
    """A small shipping container, 2.6 wide, 1.2 deep and 1.3 high, that stands on z = 0."""
    blue, line = mat("Paint", "1D4ED8"), mat("Paint", "1E3A8A")
    parts = [box("body", (2.5, 1.1, 1.14), (0, 0, 0.67), blue)] + [box("rib", (0.09, 1.18, 1.1), (-1.06 + 0.193 * i, 0, 0.67), blue) for i in range(12)]
    parts += [box("beam", (2.6, 0.1, 0.1), (0, y, z), line) for y in (-0.56, 0.56) for z in (0.08, 1.26)] + [box("post", (0.12, 0.12, 1.28), (x, y, 0.66), line) for x in (-1.25, 1.25) for y in (-0.55, 0.55)]
    join("Body", parts + [box("plate", (1.5, 0.03, 0.5), (0, -0.6, 0.72), WHITE), lettering("name", "EXPORT", 0.32, (0, -0.62, 0.72), line)])


@model
def ProbabilityExamPackhouse():
    """Room: the floor of a packhouse in metres. The floor is at z = 0. The middle, x -10 to 10 and y -9 to 7.5, is clear."""
    floor, wall, steel = mat("Matte", "BFC5CB"), mat("Matte", "E7E2D3"), mat("Matte", "8C99A8")
    join("Floor", [box("floor", (110, 60, 0.2), (0, 0, -0.13), floor)] + [box("joint", (0.07, 60, 0.02), (x * 6 + 3, 0, -0.022), mat("Matte", "AEB5BC")) for x in range(-8, 8)] + [box("lane", (0.22, 60, 0.02), (s * 10.6, 0, -0.018), mat("Matte", "F2B705")) for s in (-1, 1)])
    join("Wall", [box("wall", (110, 0.4, 34), (0, 15.2, 14), wall), box("skirt", (110, 0.5, 1.2), (0, 15.1, 0.6), mat("Matte", "5E8C6A"))] + [box("beam", (0.8, 0.6, 34), (x, 15.0, 14), mat("Matte", "D6CFBB")) for x in (-24, -12, 12, 24)])
    join("Doors", [box("frame", (7.2, 0.3, 7.2), (x, 14.9, 3.6), steel, 0.03) for x in (-18, 18)] + [box("slat", (6.4, 0.2, 0.44), (x, 14.7, 0.4 + 0.5 * i), mat("Matte", "AFC3B4" if i % 2 else "9FB6A6")) for x in (-18, 18) for i in range(13)])
    belt = [box("belt", (21, 1.7, 0.16), (0, 10.6, 1.25), mat("Matte", "334155"), 0.04)] + [box("side", (21.2, 0.12, 0.34), (0, y, 1.3), steel, 0.02) for y in (9.7, 11.5)] + [box("leg", (0.16, 1.7, 1.2), (x * 3.4, 10.6, 0.6), steel) for x in range(-3, 4)]
    join("Belt", belt)
    rnd = random.Random(8)
    for name, colour, n in (("Oranges", "F28C28", 34), ("Lemons", "F4D03F", 26)):
        join(name, [from_bmesh("fruit", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=7, v_segments=5, radius=0.24), mat("Paint", colour), at=(rnd.uniform(-10, 10), rnd.uniform(10.0, 11.2), 1.56), smooth=True) for _ in range(n)])
    stacks = []
    for x, y, h in ((-14.5, 8, 4), (-13.2, 4.6, 3), (13.6, 7.4, 4), (14.6, 3.8, 2), (-15, -2, 3), (15, -3, 3)):
        stacks += [box("crate", (1.9, 1.9, 0.72), (x, y, 0.55 + 0.78 * k), mat("Matte", rnd.choice(("C99A5B", "B98849", "D6AC70")))) for k in range(h)] + [box("pallet", (2.1, 2.1, 0.16), (x, y, 0.08), mat("Matte", "8A6236"))]
    join("Stacks", stacks)
    join("Sky", [box("lamp", (8, 0.8, 0.2), (x, 9, 14), WHITE) for x in (-14, 0, 14)])


# ---- the beads and the tree of threads ----------------------------------------------------------------------------------------
@model
def ProbabilityExamBead():
    """A round bead with a hole, 0.38 wide, that lies on z = 0. Colour the part Bead."""
    ring = [(0.065 + 0.0625 * (1 - math.cos(a)), 0.11 - 0.11 * math.sin(a)) for a in [2 * math.pi * i / 8 for i in range(9)]]
    join("Bead", [lathe("bead", ring, mat("Paint", "DC2626"), seg=14)], (0, 0, 0))


@model
def ProbabilityExamTray():
    """A flat wooden tray, 2.7 wide and 2.2 deep. Its inside is at z = 0.06."""
    wood, edge = mat("Matte", "E2CFA4"), mat("Matte", "8A5A2E")
    join("Tray", [box("floor", (2.6, 2.1, 0.06), (0, 0, 0.03), wood)] + [box("edge", (2.74, 0.12, 0.2), (0, y, 0.1), edge, 0.03) for y in (-1.05, 1.05)] + [box("edge", (0.12, 2.2, 0.2), (x, 0, 0.1), edge, 0.03) for x in (-1.31, 1.31)])


@model
def ProbabilityExamCraftTable():
    """Room: a long table with a cloth at a craft market. The cloth is at z = 0. The middle, x -8 to 8 and y -6.5 to 6.8, is clear."""
    cloth, dot, band = mat("Matte", "8FB3C2"), mat("Matte", "A9C7D3"), mat("Matte", "1F4E79")
    join("Table", [box("table", (60, 21, 0.5), (0, 0, -0.38), mat("Matte", "9A6B3F")), box("cloth", (40, 18.4, 0.1), (0, 0, -0.07), cloth)] + [box("band", (40, 0.5, 0.02), (0, y, -0.015), band) for y in (-8.6, 8.6)] + [box("band", (40, 0.14, 0.02), (0, y, -0.015), band) for y in (-8.0, 8.0)])
    join("Pattern", [box("dot", (0.13, 0.13, 0.01), (-19.4 + 1.85 * i + 0.92 * (k % 2), -7.4 + 1.85 * k, -0.017), dot) for i in range(21) for k in range(9)])
    spools = []
    for i, (x, y) in enumerate(((-11.5, 4.6), (-12.9, 1.6), (-11.8, -3.9), (11.8, 4.8), (13.1, 2.0), (11.6, -4.4))):
        c = mat("Paint", ("DC2626", "F5B81C", "059669", "2563EB", "DB2777", "F97316")[i])
        spools += [tube("end", 0.72, 0.16, (x, y, z), mat("Matte", "C99A5B"), seg=18) for z in (0.08, 1.52)] + [tube("thread", 0.55, 1.3, (x, y, 0.8), c, seg=18)]
    join("Spools", spools)
    pots, clay = [], mat("Matte", "8C4A2F")
    for x, y in ((-15.5, 5.2), (16, 5)):
        pots.append(lathe("pot", [(0, 0), (0.9, 0), (1.5, 0.8), (1.55, 1.4), (1.1, 2.0), (1.15, 2.2), (0.95, 2.2), (0.9, 1.9), (1.3, 1.3), (0, 0.4)], clay, at=(x, y, 0), seg=20))
    join("Pots", pots)
    join("Ground", [box("ground", (160, 100, 0.2), (0, 0, -7), mat("Matte", "B8AE93"))])


# ---- the waterholes at night -------------------------------------------------------------------------------------------------
@model
def ProbabilityExamPhoto():
    """A photo, 0.86 wide, that lies on z = 0. Colour the parts Paper and Photo, and the paw prints One, Two and Three."""
    join("Paper", [box("paper", (0.86, 0.86, 0.02), (0, 0, 0.01), mat("Paint", "F8FAFC"))], (0, 0, 0))
    join("Photo", [box("photo", (0.72, 0.72, 0.01), (0, 0, 0.022), mat("Paint", "1F2937"))], (0, 0, 0))
    for name, x, y, colour in (("One", -0.17, 0.15, "F87171"), ("Two", 0.17, 0.15, "7DB4FF"), ("Three", 0, -0.19, "4ADE9C")):
        dots = [tube("pad", 0.085, 0.01, (x, y - 0.035, 0.029), mat("Paint", colour), axis="Z", seg=10)]
        dots += [tube("toe", 0.04, 0.01, (x + dx, y + dy, 0.029), mat("Paint", colour), axis="Z", seg=7) for dx, dy in ((-0.095, 0.05), (0, 0.1), (0.095, 0.05))]
        join(name, dots, (0, 0, 0))


@model
def ProbabilityExamLookout():
    """Room: a table on a wooden lookout above a waterhole in the bushveld. The table is at z = 0. The middle, x -9 to 9 and y -7 to 7, is clear."""
    wood, dark, grass = mat("Matte", "D9BE93"), mat("Matte", "8A6236"), mat("Matte", "A9A35C")
    join("Table", [box("plank", (24, 1.96, 0.3), (0, -8 + 2 * i, -0.17), wood, 0.02) for i in range(9)] + [box("under", (24, 18, 0.2), (0, 0, -0.35), dark)])
    join("Deck", [box("deck", (70, 2.3, 0.3), (0, -16 + 2.4 * i, -7), mat("Matte", "9C7A4F" if i % 2 else "A5835A")) for i in range(14)])
    rail = [box("rail", (70, 0.5, 0.5), (0, 17.5, z), dark, 0.05) for z in (-1.5, -4)] + [box("post", (0.6, 0.6, 6.5), (x * 7, 17.5, -4.2), dark, 0.05) for x in range(-5, 6)]
    join("Rail", rail)
    join("Veld", [box("veld", (420, 220, 0.2), (0, 60, -14), grass)])
    join("Water", [tube("mud", 27, 0.3, (6, 62, -13.9), mat("Matte", "8C7448"), axis="Z", seg=28), tube("water", 24, 0.3, (6, 62, -13.8), mat("Matte", "5B93AD"), axis="Z", seg=28)])
    trees = []
    for x, y, s in ((-34, 48, 1.3), (-20, 84, 1.6), (40, 56, 1.4), (48, 88, 1.8), (-52, 70, 1.6)):
        trees += [tube("trunk", 0.8 * s, 10 * s, (x, y, -14 + 5 * s), dark, axis="Z", seg=8), tube("crown", 8 * s, 2.6 * s, (x, y, -14 + 11 * s), mat("Matte", "5F7A3A"), axis="Z", seg=12, top=5 * s)]
    join("Trees", trees)
    join("Sky", [box("sky", (700, 0.1, 340), (0, 165, 60), mat("Flat", "F3D9B1"))])


# ---- the taxi in the rain ----------------------------------------------------------------------------------------------------
@model
def ProbabilityExamTaxi():
    """A minibus taxi, 0.72 long and 0.36 wide, that stands on z = 0 and looks to y -."""
    white, glass, dark = mat("Paint", "F8FAFC"), mat("Paint", "1E293B"), mat("Matte", "111827")
    join("Body", [box("body", (0.34, 0.7, 0.2), (0, 0, 0.16), white, 0.04), box("roof", (0.3, 0.52, 0.12), (0, 0.06, 0.3), white, 0.04), box("stripe", (0.35, 0.6, 0.04), (0, 0.02, 0.15), mat("Paint", "F5B81C"))], (0, 0, 0))
    join("Glass", [box("front", (0.27, 0.06, 0.09), (0, -0.21, 0.3), glass), box("side", (0.31, 0.4, 0.07), (0, 0.08, 0.3), glass)], (0, 0, 0))
    join("Wheels", [tube("wheel", 0.065, 0.05, (x, y, 0.065), dark, axis="X", seg=10) for x in (-0.16, 0.16) for y in (-0.21, 0.22)], (0, 0, 0))


@model
def ProbabilityExamLamp():
    """A round lamp, 0.66 wide, that lies on z = 0. Colour the part Lamp."""
    join("Rim", [tube("rim", 0.33, 0.06, (0, 0, 0.03), mat("Matte", "1F2937"), axis="Z", seg=20)], (0, 0, 0))
    join("Lamp", [tube("lamp", 0.26, 0.05, (0, 0, 0.06), mat("Paint", "EF4444"), axis="Z", seg=20)], (0, 0, 0))


@model
def ProbabilityExamTrafficLight():
    """A traffic light that lies on its back, so that it can be seen from above: 0.62 wide and 1.36 long, around the origin."""
    join("Case", [box("case", (0.62, 1.36, 0.16), (0, 0, 0.08), mat("Matte", "1F2937"), 0.06), box("pole", (0.14, 0.36, 0.1), (0, -0.82, 0.05), STEEL)], (0, 0, 0))
    for name, y, colour in (("Red", 0.42, "EF4444"), ("Amber", 0, "F59E0B"), ("Green", -0.42, "22C55E")):
        join(name, [tube(name.lower(), 0.17, 0.05, (0, y, 0.17), mat("Paint", colour), axis="Z", seg=16)], (0, 0, 0))


@model
def ProbabilityExamRank():
    """Room: the open square of a taxi rank after rain, in metres. The ground is at z = 0. The middle, x -9 to 9 and y -6.5 to 6.8, is clear."""
    ground, kerb, grass = mat("Matte", "D5DADF"), mat("Matte", "9AA5B1"), mat("Matte", "7FA26A")
    join("Ground", [box("ground", (120, 70, 0.2), (0, 0, -0.13), ground)] + [box("joint", (0.05, 70, 0.02), (-28 + 4 * i, 0, -0.022), mat("Matte", "C6CDD4")) for i in range(15)] + [box("joint", (120, 0.05, 0.02), (0, -16 + 4 * i, -0.022), mat("Matte", "C6CDD4")) for i in range(9)])
    join("Puddles", [tube("puddle", r, 0.02, (x, y, -0.018), mat("Paint", "A9C3D6"), axis="Z", seg=18) for x, y, r in ((-10.4, 5.2, 1.0), (-11.6, 4.4, 0.7), (10.6, -5.6, 1.1), (11.8, -4.7, 0.6), (-10.8, -5.9, 0.8))])
    join("Kerb", [box("kerb", (120, 0.5, 0.3), (0, 8.6, 0.1), kerb), box("lawn", (120, 6, 0.2), (0, 11.8, 0.05), grass)])
    roofs = []
    for x in (-13.5, 13.5):
        roofs += [box("roof", (4.2, 7, 0.16), (x, 1, 2.6), mat("Matte", "3B7EA1"), 0.02)] + [box("rib", (4.2, 0.1, 0.06), (x, -2 + 1.0 * k, 2.72), mat("Matte", "2F6A89")) for k in range(7)] + [tube("post", 0.09, 2.6, (x + dx, 1 + dy, 1.3), STEEL, axis="Z", seg=8) for dx in (-1.8, 1.8) for dy in (-3, 3)]
    join("Shelters", roofs)
    trees = []
    for i, x in enumerate((-16, -9, -2.5, 4, 10.5, 17)):
        trees += [tube("trunk", 0.18, 2.2, (x, 11.4, 1.1), mat("Matte", "7A5230"), axis="Z", seg=8), from_bmesh("crown", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=12, v_segments=8, radius=1.5), mat("Matte", "4F7F45" if i % 2 else "5D8F4E"), at=(x, 11.4, 3.0), smooth=True)]
    join("Trees", trees)
    join("Houses", [box("house", (w, 5, h), (x, 20, h / 2), mat("Matte", c)) for x, w, h, c in ((-24, 9, 6, "E8C9A0"), (-13, 9, 8, "C9D8E2"), (-2, 9, 6.5, "E3B7A0"), (9, 9, 9, "D9DCC3"), (21, 11, 7, "C5CFE0"))])
    join("Sky", [box("sky", (300, 0.1, 140), (0, 60, 30), mat("Flat", "C9D6E2"))])


# ---- the long boat on the dam ------------------------------------------------------------------------------------------------
@model
def ProbabilityExamBoat():
    """A long boat for 11 rowers in one line, 1.2 apart, with its front to x -. The middle is the origin, the dark deck is at z = 0.2 and the rim at 0.36.
    It is 13.2 long between the ends of the rows, and 17.6 with the head and the tail. Stretch the part Hull for another number of seats."""
    paint, dark, gold = mat("Paint", "0F766E"), mat("Matte", "1F2937"), mat("Paint", "F5B81C")

    def shell(bm):
        rings = []
        for i in range(29):
            x = -7.7 + 0.55 * i
            t = max(0.0, abs(x) - 5.8) / 1.9
            w, low, top = 0.56 * (1 - t ** 2 * 0.88), -0.5 + 0.55 * t ** 2, 0.36 + 0.5 * t ** 2
            rings.append([bm.verts.new(v) for v in ((x, -w, top), (x, -w * 0.86, (low + top) / 2 - 0.1), (x, -w * 0.4, low), (x, w * 0.4, low), (x, w * 0.86, (low + top) / 2 - 0.1), (x, w, top), (x, w * 0.88, top), (x, w * 0.8, 0.2 + 0.5 * t ** 2), (x, -w * 0.8, 0.2 + 0.5 * t ** 2), (x, -w * 0.88, top))])
        for a, b in zip(rings, rings[1:]):
            for i in range(10):
                j = (i + 1) % 10
                bm.faces.new((a[i], a[j], b[j], b[i]))
        bm.faces.new(rings[0])
        bm.faces.new(rings[-1])
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    parts = [from_bmesh("hull", shell, paint)] + [box("deck", (13.4, 0.86, 0.03), (0, 0, 0.21), dark)] + [box("bench", (0.3, 0.9, 0.05), (-6 + 1.2 * i, 0, 0.245), mat("Matte", "C99A5B")) for i in range(11)]
    parts += [pipe("line", [(-5.8 + 0.58 * i, -0.575, 0.25) for i in range(21)], 0.035, gold, 6)]
    # The head of a dragon in front, and its tail at the back
    parts += [pipe("neck", [(-7.4, 0, 0.45), (-7.85, 0, 0.8), (-8.05, 0, 1.2), (-8.2, 0, 1.45)], 0.17, paint, 10), box("head", (0.62, 0.36, 0.34), (-8.4, 0, 1.55), paint, 0.1), box("jaw", (0.42, 0.28, 0.1), (-8.5, 0, 1.31), mat("Paint", "DC2626"), 0.03)]
    parts += [ball("eye", 0.07, (-8.42, y, 1.68), WHITE) for y in (-0.17, 0.17)] + [tube("horn", 0.05, 0.34, (-8.16, y, 1.86), gold, seg=7, top=0.01) for y in (-0.11, 0.11)] + [box("fin", (0.16, 0.07, 0.22), (-7.72 - 0.13 * i, 0, 0.98 + 0.24 * i), gold, 0.02) for i in range(3)]
    parts += [pipe("tail", [(7.4, 0, 0.5), (7.9, 0, 0.85), (8.2, 0, 1.35), (8.1, 0, 1.8), (8.35, 0, 2.05)], 0.1, paint, 8), box("tip", (0.34, 0.07, 0.34), (8.44, 0, 2.12), gold, 0.03)]
    join("Hull", parts, (0, 0, 0))


@model
def ProbabilityExamDam():
    """Room: a dam in a city park, with a jetty in front, in units of 70 cm. The water is at z = -0.3 and the top of the jetty, y -0.95 to -3.2, at z = -0.1.
    Behind the boat, y 1 to 3 is free for a board."""
    water, plank, post = mat("Matte", "5BA3C4"), mat("Matte", "C9A36B"), mat("Matte", "7A5230")
    join("Water", [box("water", (220, 74, 0.1), (0, 26, -0.36), water)] + [box("ripple", (w, 0.12, 0.02), (x, y, -0.3), mat("Matte", "86C0D8")) for x, y, w in ((-15, 4, 5), (13, 6, 6), (-22, 9, 7), (24, 11, 6), (-12, 15, 8), (16, 19, 9), (-30, 22, 9), (2, 13, 5), (32, 26, 10))])
    join("Jetty", [box("plank", (0.86, 2.25, 0.12), (-21.6 + 0.9 * i, -2.075, -0.16), mat("Matte", "C9A36B" if i % 2 else "BF975E"), 0.02) for i in range(49)] + [box("beam", (44, 0.12, 0.3), (0, -0.98, -0.32), post)] + [tube("post", 0.14, 0.9, (-19.8 + 4.95 * i, -3.1, 0), post, axis="Z", seg=8) for i in range(9)])
    join("Shore", [box("shore", (220, 14, 0.4), (0, -10.2, -0.4), mat("Matte", "7FA26A"))])
    trees = []
    for i, x in enumerate((-58, -47, -38, -30, -21, -13, 13, 21, 29, 40, 49, 60)):
        s = 1.5 + 0.35 * (i * 5 % 3)
        trees += [tube("trunk", 0.35 * s, 3.4 * s, (x, 66, 1.6 * s), post, axis="Z", seg=7), from_bmesh("crown", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=12, v_segments=8, radius=2.6 * s), mat("Matte", "4F7F45" if i % 2 else "5D8F4E"), at=(x, 66, 4.9 * s), smooth=True)]
    join("Trees", [box("bank", (220, 12, 1.2), (0, 68, 0.1), mat("Matte", "86A96F"))] + trees)
    join("Sky", [box("sky", (460, 0.1, 220), (0, 110, 50), mat("Flat", "CFE6F2"))])


# ---- the stand of the Grade 12 class ------------------------------------------------------------------------------------------
def bud(name, radius, at, m, squash=(1, 1, 1), u=14, v=8):
    """A ball with fewer triangles than kit.ball."""
    return from_bmesh(name, lambda bm: (bmesh.ops.create_uvsphere(bm, u_segments=u, v_segments=v, radius=radius), bmesh.ops.scale(bm, vec=squash, verts=bm.verts)), m, at=at, smooth=True)


@model
def ProbabilityExamCap():
    """A cap that hangs on a board at y = 0, 1.1 wide. The middle is the origin. Colour the part Cap."""
    cloth = mat("Matte", "F97316")
    join("Cap", [from_bmesh("dome", lambda bm: (bmesh.ops.create_uvsphere(bm, u_segments=16, v_segments=10, radius=0.42), bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.co.z < -0.01], context="VERTS")), cloth, at=(0, -0.42, -0.16), smooth=True), bud("peak", 0.42, (0, -0.72, -0.17), cloth, (0.98, 0.95, 0.13)), bud("button", 0.06, (0, -0.42, 0.27), cloth, u=8, v=6)], (0, 0, 0))


@model
def ProbabilityExamShorts():
    """A pair of shorts that hangs on a board at y = 0, 1.06 wide and 0.96 high. The middle is the origin. Colour the part Shorts."""
    cloth = mat("Matte", "64748B")
    outline = [(-0.36, 0.48), (0.36, 0.48), (0.53, -0.48), (0.08, -0.48), (0, 0.02), (-0.08, -0.48), (-0.53, -0.48)]
    shorts = side_profile("shorts", outline, 0.14, cloth, bevel=0.03)
    shorts.data.transform(Matrix.Translation((0, -0.12, 0)))
    join("Shorts", [shorts], (0, 0, 0))
    join("Band", [box("band", (0.76, 0.18, 0.1), (0, -0.12, 0.44), mat("Matte", "1F2937"), 0.02)], (0, 0, 0))


@model
def ProbabilityExamBag():
    """A cloth bag that hangs on a board at y = 0, 0.8 wide and 0.92 high with its handles. The middle is the origin. Colour the parts Bag and Print."""
    cloth = mat("Matte", "DC2626")
    join("Bag", [box("bag", (0.8, 0.16, 0.66), (0, -0.12, -0.13), cloth, 0.04), pipe("handle", [(-0.2, -0.2, 0.18), (-0.17, -0.2, 0.4), (0, -0.2, 0.46), (0.17, -0.2, 0.4), (0.2, -0.2, 0.18)], 0.03, cloth, 6)], (0, 0, 0))
    star = [((0.23 if i % 2 == 0 else 0.1) * math.sin(i * math.pi / 5), -0.13 + (0.23 if i % 2 == 0 else 0.1) * math.cos(i * math.pi / 5)) for i in range(10)]
    mark = side_profile("star", star, 0.02, mat("Matte", "F8FAFC"), bevel=0)
    mark.data.transform(Matrix.Translation((0, -0.21, 0)))
    join("Print", [mark], (0, 0, 0))


@model
def ProbabilityExamStand():
    """Room: a stand at a market day on a school field. Its white wall is at y = 0.35: x -7.8 to 7.8 and z -0.5 to 7. The grass is at z = -0.6."""
    wood, wall = mat("Matte", "B98B56"), mat("Matte", "EEF2F6")
    join("Wall", [box("wall", (15.6, 0.2, 7.5), (0, 0.46, 3.25), wall, 0.03), box("rim", (15.9, 0.14, 7.8), (0, 0.5, 3.25), wood, 0.05)] + [box("post", (0.3, 0.3, 9.6), (x, 0.6, 4.1), wood, 0.03) for x in (-8.1, 8.1)])
    join("Roof", [box("roof", (2.05, 4.6, 0.12), (-8.2 + 2.05 * i, -0.4, 8.75), mat("Matte", "DC2626" if i % 2 else "F8FAFC"), 0.02) for i in range(9)] + [box("flap", (2.05, 0.08, 0.6), (-8.2 + 2.05 * i, -2.7, 8.5), mat("Matte", "DC2626" if i % 2 else "F8FAFC"), 0.02) for i in range(9)])
    join("Grass", [box("grass", (160, 90, 0.2), (0, 25, -0.72), mat("Matte", "8DB26B"))])
    school = [box("school", (46, 5, 9), (0, 52, 3.8), mat("Matte", "D9A77A")), box("roof", (48, 7, 0.8), (0, 52, 8.6), mat("Matte", "8C4A2F"))] + [box("window", (3, 0.2, 2.6), (x * 5.4, 49.4, 4.6), mat("Matte", "9CC3D9")) for x in range(-4, 5)]
    join("School", school)
    others = []
    for x, y, c in ((-19, 9, "2563EB"), (19, 9, "059669"), (-31, 18, "F5B81C"), (31, 18, "7C3AED")):
        others += [box("table", (6, 2.4, 0.2), (x, y, 1.4), wood), box("cloth", (6.1, 0.1, 1.9), (x, y - 1.2, 0.5), mat("Matte", "F1F5F9")), tube("tent", 4.8, 1.8, (x, y, 6), mat("Matte", c), axis="Z", seg=4, top=0.1)] + [tube("pole", 0.1, 5.8, (x + dx, y + dy, 2.2), STEEL, axis="Z", seg=6) for dx in (-3.1, 3.1) for dy in (-1.8, 1.8)]
    join("Stands", others)
    join("Sky", [box("sky", (400, 0.1, 200), (0, 90, 40), mat("Flat", "CDE5F3"))])


# ---- the alarms at the water works -------------------------------------------------------------------------------------------
@model
def ProbabilityExamAlarm():
    """An alarm lamp, 1.1 high, that stands on z = 0. Colour the part Dome, and let it glow when the alarm rings."""
    dark = mat("Paint", "334155")
    join("Base", [tube("base", 0.5, 0.22, (0, 0, 0.11), dark, seg=24), tube("ring", 0.42, 0.1, (0, 0, 0.27), mat("Paint", "94A3B8"), seg=24)])
    join("Dome", [lathe("dome", [(0, 0.32), (0.36, 0.32), (0.36, 0.72), (0.3, 0.92), (0.17, 1.05), (0, 1.09)], mat("Paint", "F8FAFC"), seg=24)], (0, 0, 0))


@model
def ProbabilityExamControlRoom():
    """Room: the control room of a water works. The top of the desk is at z = 0: x -9.4 to 9.4 and y -9.2 to 8. The floor is at z = -4."""
    top, edge, floor, wall = mat("Matte", "9DB0C4"), mat("Paint", "475569"), mat("Matte", "7F8E9C"), mat("Matte", "D6E2EA")
    join("Desk", [box("top", (18.8, 17.2, 0.3), (0, -0.6, -0.17), top, 0.08), box("edge", (19.1, 17.5, 0.24), (0, -0.6, -0.34), edge, 0.08)] + [box("leg", (0.8, 0.8, 3.6), (x, y, -2.2), edge) for x in (-8.2, 8.2) for y in (-7.8, 6.6)])
    join("Floor", [box("floor", (120, 90, 0.2), (0, 0, -4.1), floor)] + [box("joint", (120, 0.06, 0.01), (0, y * 4, -3.99), mat("Matte", "738290")) for y in range(-8, 6)] + [box("joint", (0.06, 90, 0.01), (x * 4, 0, -3.99), mat("Matte", "738290")) for x in range(-12, 13)])
    join("Back", [box("wall", (120, 0.4, 40), (0, 24, 12), wall), box("band", (120, 0.1, 1.2), (0, 23.7, -3.2), mat("Matte", "7DA7BF"))])
    pipes = []
    for i, z in enumerate((-1.6, 0.4, 2.4)):
        colour = mat("Paint", ("2F6DA8", "3F8F5B", "2F6DA8")[i])
        pipes += [tube("pipe", 0.5, 120, (0, 22.6, z), colour, axis="X", seg=16)] + [tube("collar", 0.66, 0.4, (x * 7 + 2 * i, 22.6, z), STEEL, axis="X", seg=16) for x in range(-7, 8)]
    pipes += [tube("wheel", 0.9, 0.16, (x, 21.7, 0.4), mat("Paint", "C62828"), axis="Y", seg=20) for x in (-16, -4, 9, 20)]
    join("Pipes", pipes)
    tanks = [tube("tank", 2.6, 6.5, (x, 14 + (abs(x) % 3), -0.8), mat("Paint", "B8CAD6"), seg=28) for x in (-20, -14, 14, 20)] + [tube("lid", 2.7, 0.3, (x, 14 + (abs(x) % 3), 2.5), edge, seg=28) for x in (-20, -14, 14, 20)]
    join("Tanks", tanks)
