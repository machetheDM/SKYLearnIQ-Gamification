"""Models that only the Mathematics exam problems of the topic Algebra need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


def exam_leaf(x, y, z, a, b, c, m, turn=0.0, lean=0.0, fine=1):
    """A flat egg: a leaf, a stone or a hull part, leaned about y and then turned about z."""
    def build(bm):
        bmesh.ops.create_icosphere(bm, subdivisions=fine, radius=1)
        bmesh.ops.scale(bm, vec=(a, b, c), verts=bm.verts)
        bmesh.ops.rotate(bm, matrix=Matrix.Rotation(math.radians(lean), 3, "Y"), verts=bm.verts)
    o = from_bmesh("leaf", build, m, at=(x, y, z), smooth=True)
    o.rotation_euler = (0, 0, turn)
    return o


# ---- the garden -----------------------------------------------------------------------------------------------------------
@model
def AlgebraExamGarden():
    """Room: the lawn behind a school. The lawn is at z = 0 and is empty in front of y = 8."""
    rnd, bark = random.Random(7), mat("Matte", "6B4A2F")
    join("Ground", [box("lawn", (160, 100, 0.2), (0, 25, -0.1), mat("Matte", "86AE5C"))])
    wall, brick, glass, roof = mat("Matte", "F3E3C3"), mat("Matte", "A65A3E"), mat("Matte", "4B6E8A"), mat("Matte", "3F6B5C")
    school = []
    for x, w in ((-13, 20), (12, 24)):
        top = side_profile("roof", [(-3.6, 0), (3.6, 0), (0, 1.7)], w + 0.8, roof, bevel=0.02)
        top.rotation_euler, top.location = (0, 0, math.pi / 2), (x, 21, 3.2)
        school += [box("block", (w, 6, 3.2), (x, 21, 1.6), wall, 0.03), box("base", (w + 0.05, 6.05, 0.9), (x, 21, 0.45), brick), top]
        for k in range(int(w // 4)):
            at = x - w / 2 + 2 + 4 * k
            school += [box("door", (1.0, 0.06, 2.1), (at, 17.95, 1.05), mat("Matte", "2F5D8A"))] if k % 3 == 1 else [box("window", (2.0, 0.06, 1.1), (at, 17.95, 1.75), glass), box("sill", (2.2, 0.12, 0.1), (at, 17.93, 1.15), wall)]
    join("School", school)
    join("Tank", [tube("tank", 1.1, 2.4, (-1.5, 19.3, 1.5), mat("Matte", "5E8C4A"), axis="Z", seg=24), box("stand", (2.4, 2.4, 0.3), (-1.5, 19.3, 0.15), brick)])
    join("Fence", [box("post", (0.12, 0.12, 1.4), (x * 2 - 32, 14, 0.7), WOOD) for x in range(33)] + [box("rail", (64, 0.06, 0.14), (0, 13.92, z), WOOD) for z in (0.45, 1.1)])
    trees = []
    for x, y, h, c in ((-17, 11, 5.4, "5C8C3F"), (16, 11.5, 6, "4E7F3A"), (25, 9, 5, "5C8C3F"), (-26, 10, 6, "4E7F3A")):
        trees += [tube("trunk", 0.24, h * 0.6, (x, y, h * 0.3), bark, axis="Z", seg=10)] + [ball("crown", rnd.uniform(1.1, 1.6), (x + rnd.uniform(-1, 1), y + rnd.uniform(-1, 1), h * 0.7 + rnd.uniform(-0.6, 0.9)), mat("Matte", c)) for _ in range(6)]
    join("Trees", trees)
    join("Sky", [box("sky", (340, 0.1, 190), (0, 74, 40), mat("Flat", "CBE7F5"))])


@model
def AlgebraExamSpinach():
    """A spinach plant, about 0.8 wide. It stands on z = 0."""
    rnd, parts = random.Random(6), []
    for i in range(9):
        a, inner = i * 2.4, i > 5
        r, lean = (0.12, -62) if inner else (0.23, -34)
        parts.append(exam_leaf(math.cos(a) * r, math.sin(a) * r, 0.24 if inner else 0.15, 0.21, 0.13, 0.03, mat("Matte", rnd.choice(("2F7A3A", "3E8E41", "55A04B"))), a, lean))
    join("Plant", parts, (0, 0, 0))


# ---- the dam with two pumps -----------------------------------------------------------------------------------------------
@model
def AlgebraExamPump():
    """An electric pump on the ground at the left of a wall at x = 0, with a pipe that goes over the wall, 4.5 high. Colour the part Body."""
    dark = mat("Matte", "334155")
    join("Body", [tube("motor", 0.42, 1.1, (-1.35, 0, 0.62), mat("Paint", "2563EB"), axis="Y", seg=20), box("case", (0.6, 0.7, 0.7), (-0.8, 0, 0.5), mat("Paint", "2563EB"), 0.08)])
    ribs = [tube("rib", 0.45, 0.05, (-1.35, y, 0.62), dark, axis="Y", seg=20) for y in (-0.36, -0.12, 0.12, 0.36)]
    join("Frame", ribs + [box("base", (1.6, 1.2, 0.14), (-1.1, 0, 0.07), dark, 0.02), box("foot", (0.5, 0.9, 0.2), (-1.35, 0, 0.2), dark), box("switch", (0.3, 0.12, 0.36), (-0.8, -0.4, 0.95), mat("Paint", "F5B81C"), 0.02)])
    join("Pipe", [pipe("pipe", bend([(-0.8, 0, 0.8), (-0.8, 0, 5.0), (0.8, 0, 5.0), (0.8, 0, 4.66)], 0.3), 0.11, STEEL, 10), tube("ring", 0.17, 0.1, (0.8, 0, 4.7), dark, seg=12), pipe("inlet", bend([(-1.0, 0.3, 0.4), (-1.0, 1.6, 0.4), (-2.6, 1.6, 0.1)], 0.3), 0.1, mat("Matte", "475569"), 8)])


# ---- the river at Port St Johns -------------------------------------------------------------------------------------------
@model
def AlgebraExamRiver():
    """Room: the sky and the green hills behind a river. The ground and the water in front of y = 42 are made in code."""
    rnd = random.Random(12)
    join("Sky", [box("sky", (340, 0.1, 190), (0, 74, 40), mat("Flat", "CBE7F5"))])
    hills = [exam_leaf(x, y, -1.5, w, 7, h, mat("Matte", c), fine=4) for x, y, w, h, c in ((-40, 52, 27, 15, "5E8A4C"), (42, 53, 28, 17, "6A9455"), (-17, 58, 20, 10, "7FA56B"), (21, 59, 21, 9.5, "88AC75"), (2, 64, 22, 9, "93B481"))]
    hills += [ball("bush", rnd.uniform(1.2, 2.4), (s * rnd.uniform(16, 60), rnd.uniform(39, 44), 0.3), mat("Matte", rnd.choice(("4C7A3C", "587F3F", "3F6D38")))) for s in (-1, 1) for _ in range(16)]
    join("Hills", hills)


@model
def AlgebraExamRiverTree():
    """A wild banana on the bank of a river, about 3 high. It stands on z = 0."""
    rnd, trunk, parts = random.Random(4), mat("Matte", "7A6248"), []
    for x, y, h in ((0, 0, 1.7), (0.55, 0.3, 1.2), (-0.5, 0.35, 1.0)):
        parts.append(tube("trunk", 0.1, h, (x, y, h / 2), trunk, axis="Z", seg=8))
        for i in range(7):
            a = i * math.tau / 7 + x
            parts.append(exam_leaf(x + math.cos(a) * 0.5, y + math.sin(a) * 0.35, h + 0.42 + 0.12 * (i % 2), 0.68, 0.17, 0.03, mat("Matte", rnd.choice(("4E8B3A", "5F9C45", "3F7A34"))), a, -38 - 8 * (i % 2)))
    join("Tree", parts, (0, 0, 0))


@model
def AlgebraExamReeds():
    """A clump of reeds, about 0,8 wide and 1 high. It stands on z = 0, so stretch it to reach the bottom of the water."""
    rnd, parts = random.Random(9), []
    for i in range(12):
        x, y, h = rnd.uniform(-0.36, 0.36), rnd.uniform(-0.3, 0.3), rnd.uniform(0.75, 1)
        parts.append(tube("stem", 0.022, h, (x, y, h / 2), mat("Matte", rnd.choice(("6E9440", "82A64B", "587F35"))), axis="Z", seg=5))
        if i % 2 == 0:
            parts.append(exam_leaf(x, y, h * 0.95, 0.045, 0.045, 0.12, mat("Matte", "A67C4A")))
        else:
            parts.append(exam_leaf(x + 0.09, y, h * 0.72, 0.16, 0.02, 0.025, mat("Matte", "82A64B"), 0, -50))
    join("Reeds", parts, (0, 0, 0))


@model
def AlgebraExamFerry():
    """
    A tourist boat with a flat bottom, seen from its front. The left side is at x = 0 and the water at z = 0. Keel and Deck are 1 wide and Keel is 1 deep: stretch them.
    Cabin is 1,7 wide around its own middle: move it.
    """
    white, blue, glass, dark = mat("Paint", "F8FAFC"), mat("Paint", "1D4ED8"), mat("Matte", "274257"), mat("Matte", "334155")
    join("Keel", [box("keel", (1, 7, 1), (0.5, 3.5, -0.5), mat("Paint", "B91C1C"))], (0, 0, 0))
    join("Deck", [box("side", (1, 7, 0.42), (0.5, 3.5, 0.21), white), box("band", (1.004, 7.02, 0.1), (0.5, 3.5, 0.32), blue), box("rail", (1, 0.05, 0.05), (0.5, 0.06, 0.84), dark)]
         + [box("post", (0.02, 0.05, 0.42), (0.02 + 0.24 * i, 0.06, 0.62), dark) for i in range(5)], (0, 0, 0))
    cabin = [box("cabin", (1.5, 4, 1.1), (0, 3.4, 0.97), white, 0.03), box("screen", (1.2, 0.05, 0.42), (0, 1.38, 1.18), glass, 0.02), box("roof", (1.72, 4.5, 0.1), (0, 3.3, 1.57), blue, 0.03),
             tube("mast", 0.03, 0.8, (0, 3, 2.0), dark, axis="Z", seg=8), box("flag", (0.42, 0.02, 0.24), (0.22, 3, 2.26), mat("Paint", "F5B81C")), box("door", (0.02, 0.06, 0.42), (0, 1.36, 1.18), white)]
    cabin += [tube("ring", 0.15, 0.06, (s * 0.55, 1.36, 0.74), mat("Paint", "EA580C"), axis="Y", seg=16) for s in (-1, 1)] + [tube("hole", 0.075, 0.07, (s * 0.55, 1.35, 0.74), white, axis="Y", seg=12) for s in (-1, 1)]
    join("Cabin", cabin, (0, 0, 0))


@model
def AlgebraExamPole():
    """A striped pole in the river. The water is at z = 0; the pole goes 6 down and 1,9 up."""
    join("Pole", [tube("band", 0.09, 0.38, (0, 0, -0.19 + 0.38 * i), mat("Paint", "DC2626" if i % 2 else "F8FAFC"), axis="Z", seg=12) for i in range(-15, 6)])


# ---- two dishes with bacteria ---------------------------------------------------------------------------------------------
@model
def AlgebraExamDish():
    """An open round dish for bacteria, 1,4 in radius. The top of the food in it is at z = 0,16. Colour the part Food."""
    rim = [(0, 0), (1.4, 0), (1.42, 0.03), (1.42, 0.34), (1.38, 0.34), (1.38, 0.05), (0, 0.05)]
    join("Glass", [lathe("glass", rim, CLEAR, seg=48), lathe("edge", [(1.375, 0.33), (1.43, 0.33), (1.43, 0.36), (1.375, 0.36), (1.375, 0.33)], mat("Matte", "9FB6C4"), seg=48)])
    join("Food", [lathe("food", [(0, 0.06), (1.37, 0.06), (1.37, 0.16), (0, 0.16)], mat("Matte", "F1E3BE"), seg=48)], (0, 0, 0))


# ---- the ladder at the fire station ---------------------------------------------------------------------------------------
@model
def AlgebraExamFireStation():
    """Room: the yard of a fire station. The concrete at z = 0 is empty in front of y = 9."""
    red, white, dark, glass = mat("Paint", "C81E1E"), mat("Matte", "F1EADB"), mat("Matte", "334155"), mat("Matte", "4B6E8A")
    join("Ground", [box("yard", (90, 60, 0.2), (0, 0, -0.1), mat("Matte", "C6C4BC")), box("veld", (240, 60, 0.2), (0, 60, -0.12), mat("Matte", "A9B46C"))]
         + [box("joint", (0.05, 32, 0.01), (x * 6, -1, 0.002), mat("Matte", "B0AEA6")) for x in range(-6, 7)] + [box("joint", (76, 0.05, 0.01), (0, y * 6, 0.002), mat("Matte", "B0AEA6")) for y in range(-2, 3)])
    hall = [box("hall", (26, 8, 5.4), (-6, 21, 2.7), mat("Matte", "B4644A")), box("band", (26.2, 8.2, 0.7), (-6, 21, 5.2), white), box("office", (12, 7, 3.4), (13, 21.5, 1.7), white), box("roof", (12.6, 7.6, 0.25), (13, 21.5, 3.5), dark)]
    for i in range(4):
        x = -15.6 + 6.4 * i
        hall += [box("frame", (5.2, 0.1, 4.3), (x, 16.97, 2.15), white), box("door", (4.7, 0.1, 4.0), (x, 16.9, 2.0), dark if i == 2 else red)]
        hall += [] if i == 2 else [box("slot", (4.7, 0.04, 0.06), (x, 16.84, 0.8 * k), mat("Matte", "8F1414")) for k in range(1, 5)]
    hall += [box("window", (2.2, 0.08, 1.2), (9.6 + 3.4 * i, 17.95, 1.9), glass) for i in range(3)]
    join("Station", hall)
    engine = [box("body", (3.6, 4, 2.0), (-2.8, 15.6, 1.65), red, 0.12), box("screen", (3.0, 0.06, 0.9), (-2.8, 13.58, 2.05), glass, 0.05), box("bumper", (3.7, 0.3, 0.4), (-2.8, 13.5, 0.7), white, 0.05), box("lights", (2.2, 0.4, 0.22), (-2.8, 14.2, 2.75), mat("Paint", "2563EB"), 0.06)]
    engine += [tube("wheel", 0.5, 0.4, (-2.8 + s * 1.45, 14.6, 0.5), mat("Matte", "17191D"), axis="X", seg=16) for s in (-1, 1)] + [ball("lamp", 0.17, (-2.8 + s * 1.35, 13.5, 1.15), mat("Paint", "FDE68A")) for s in (-1, 1)]
    join("Engine", engine)
    rnd, bark, trees = random.Random(3), mat("Matte", "6B4A2F"), []
    for x, y, h, c in ((23, 20, 6, "5C8C3F"), (-24, 22, 6.6, "4E7F3A"), (29, 26, 7, "4E7F3A")):
        trees += [tube("trunk", 0.26, h * 0.6, (x, y, h * 0.3), bark, axis="Z", seg=10)] + [ball("crown", rnd.uniform(1.2, 1.8), (x + rnd.uniform(-1.2, 1.2), y + rnd.uniform(-1, 1), h * 0.72 + rnd.uniform(-0.6, 0.9)), mat("Matte", c)) for _ in range(6)]
    join("Trees", trees)
    join("Sky", [box("sky", (340, 0.1, 190), (0, 74, 40), mat("Flat", "CBE7F5"))])


# ---- exam-algebra-digits-and-powers: two exhibits in a science centre. 1 unit is about 1 dm on the bench ---------------------
@model
def AlgebraExamNumberRoom():
    """Room: a hall of a science centre with number pictures on the walls. The floor is at z = 0, the back wall is at y = 10 and the left wall at x = -19."""
    wall, side, skirt = mat("Matte", "E4E9F2"), mat("Matte", "D3DCEA"), mat("Matte", "5B6B8C")
    join("Floor", [box("floor", (110, 70, 0.2), (30, -12, -0.1), mat("Matte", "C6B79E"))] + [box("line", (110, 0.05, 0.01), (30, y, 0.004), mat("Matte", "B3A388")) for y in range(-20, 10, 2)])
    join("Hall", [box("back", (110, 0.4, 30), (30, 10.4, 15), wall), box("left", (0.4, 70, 30), (-19.4, -12, 15), side), box("skirt", (110, 0.5, 0.9), (30, 10.3, 0.45), skirt), box("skirt", (0.5, 70, 0.9), (-19.3, -12, 0.45), skirt), box("band", (110, 0.42, 0.25), (30, 10.36, 11.2), mat("Matte", "9FB0CC")), box("band", (0.42, 70, 0.25), (-19.36, -12, 11.2), mat("Matte", "9FB0CC"))])
    # Pictures: dots in triangles and squares, the number patterns of Grade 10.
    art = []
    def picture(x, z, w, h, colour, dots, at_side=False):
        def place(a, d, b):
            return (-19.1 + d, a, b) if at_side else (a, 10.1 - d, b)
        def flat(a, b, wide, high, deep, m):
            art.append(box("art", (deep, wide, high) if at_side else (wide, deep, high), place(a, deep / 2, b), m))
        flat(x, z, w + 0.3, h + 0.3, 0.1, mat("Matte", "334155"))
        flat(x, z, w, h, 0.14, mat("Matte", "FFFFFF"))
        for a, b in dots:
            art.append(ball("dot", 0.17, place(x + a, 0.16, z + b), mat("Matte", colour)))
    picture(-13, 7, 3.4, 3.4, "DC2626", [((c - r / 2) * 0.62, (1.5 - r) * 0.62) for r in range(4) for c in range(r + 1)])
    picture(13, 7, 3.4, 3.4, "2563EB", [((c - 1.5) * 0.62, (r - 1.5) * 0.62) for r in range(4) for c in range(4)])
    picture(22, 7, 3.4, 3.4, "047857", [((c - r / 2) * 0.62, (1.5 - r) * 0.62) for r in range(4) for c in range(r + 1)])
    picture(-6, 7, 3.4, 3.4, "7C3AED", [((c - 1.5) * 0.62, (r - 1.5) * 0.62) for r in range(4) for c in range(4)], at_side=True)
    picture(2, 7, 3.4, 3.4, "D97706", [((c - r / 2) * 0.62, (1.5 - r) * 0.62) for r in range(4) for c in range(r + 1)], at_side=True)
    join("Pictures", art)


@model
def AlgebraExamLensBench():
    """A bench with a rail along x. Its top is at z = 1.6 and it is 14 long."""
    top, leg, rail = mat("Matte", "B98A54"), mat("Matte", "7A5A38"), mat("Metal", "9CA3AF")
    join("Bench", [box("top", (14, 2.6, 0.16), (0, 0, 1.52), top, 0.02)] + [box("leg", (0.22, 0.22, 1.45), (x, y, 0.72), leg) for x in (-6.5, 0, 6.5) for y in (-1.1, 1.1)] + [box("rail", (13.2, 0.07, 0.07), (0, y, 1.63), rail) for y in (-0.2, 0.2)])


@model
def AlgebraExamLamp():
    """A lamp box on a foot. Its white front looks along x and is at x = 0; the middle of the front is at z = 2.6 above the origin on the bench."""
    dark = mat("Matte", "334155")
    join("Lamp", [box("foot", (0.7, 0.8, 0.1), (-0.35, 0, 0.1), dark, 0.02), tube("post", 0.08, 1.9, (-0.35, 0, 1.0), mat("Metal", "9CA3AF"), axis="Z", seg=14), box("box", (0.75, 1.7, 1.7), (-0.43, 0, 2.6), dark, 0.05), box("front", (0.05, 1.45, 1.45), (-0.03, 0, 2.6), mat("Flat", "FFF7DB"))])


@model
def AlgebraExamLens():
    """A glass lens in a ring on a foot. Its middle is at z = 2.6 above the origin, and it looks along x."""
    steel, dark = mat("Metal", "9CA3AF"), mat("Matte", "1E3A5F")
    ring = [((1.02) * math.cos(i * math.tau / 40), (1.02) * math.sin(i * math.tau / 40)) for i in range(41)]
    join("Lens", [box("foot", (0.6, 0.9, 0.1), (0, 0, 0.1), dark, 0.02), tube("post", 0.07, 1.45, (0, 0, 0.82), steel, axis="Z", seg=14), pipe("ring", [(0, a, 2.6 + b) for a, b in ring], 0.075, dark, 8)])
    glass = lathe("glass", [(0, -0.2), (0.5, -0.15), (0.97, 0), (0.5, 0.15), (0, 0.2)], mat("Glass", "7CC4F2"), at=(0, 0, 0), seg=40)
    glass.rotation_euler, glass.location = (0, math.pi / 2, 0), (0, 0, 2.6)
    join("Glass", [glass])


@model
def AlgebraExamScreen():
    """The frame of a thin paper screen on a foot. The paper is 4.2 wide and high, at x = 0, and its middle is at z = 2.6 above the origin."""
    dark = mat("Matte", "334155")
    join("Frame", [box("side", (0.12, 0.12, 4.4), (0, s * 2.15, 2.6), dark) for s in (-1, 1)] + [box("side", (0.12, 4.42, 0.12), (0, 0, 2.6 + s * 2.15), dark) for s in (-1, 1)] + [box("foot", (0.9, 3.0, 0.08), (0, 0, 0.1), dark, 0.02), box("post", (0.12, 0.3, 0.4), (0, 0, 0.3), dark)])


@model
def AlgebraExamWheel():
    """One wheel of a counting machine, 0.84 wide. It turns about x, and its middle is the origin. Its front is at y = -0.62."""
    pale, dark = mat("Matte", "FAF6EA"), mat("Matte", "475569")
    parts = [tube("wheel", 0.62, 0.78, (0, 0, 0), pale, seg=28), tube("rim", 0.65, 0.05, (-0.4, 0, 0), dark, seg=28), tube("rim", 0.65, 0.05, (0.4, 0, 0), dark, seg=28)]
    for o in parts:
        o.rotation_euler = (0, math.pi / 2, 0)
    join("Wheel", parts)


@model
def AlgebraExamCounter():
    """The case of the counting machine: 13 wheels wide (0.9 each). The wheels stand in the slot at z = 5.6; the shelves for the blocks are at z = 3.1 and 1.6."""
    case, dark, shelf = mat("Paint", "31577F"), mat("Matte", "1F2F47"), mat("Matte", "D9C39A")
    join("Case", [box("back", (12.9, 0.3, 7.2), (0, 1.35, 3.7), case, 0.04), box("slot", (11.9, 0.1, 1.7), (0, 1.17, 5.6), dark), box("top", (12.9, 1.5, 0.2), (0, 0.7, 7.3), case, 0.04), box("lip", (12.9, 1.5, 0.16), (0, 0.7, 4.62), case, 0.03),
                  box("shelf", (12.3, 1.3, 0.12), (0, 0.6, 3.04), shelf, 0.02), box("shelf", (12.3, 1.3, 0.12), (0, 0.6, 1.54), shelf, 0.02), box("foot", (12.9, 1.6, 0.9), (0, 0.7, 0.45), dark, 0.03)]
         + [box("side", (0.2, 1.5, 7.2), (s * 6.4, 0.7, 3.7), case, 0.03) for s in (-1, 1)])
