"""Models that only the Mathematics exam problems of the topic Calculus need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


def shrub(x, y, r, m, z=0.7):
    return from_bmesh("shrub", lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r), m, at=(x, y, r * z))


# ---- the straight road past the bends: 1 unit is 1 km ---------------------------------------------------------------------
@model
def CalculusExamHills():
    """Room: green country as a map in 3D. The ground is at z = 0, and it is empty for 9 units to each side and 7 units to the front and back."""
    rnd = random.Random(21)
    parts = [box("veld", (150, 150, 0.2), (0, 10, -0.16), mat("Matte", "B9C98A"))]
    for i in range(-5, 5):
        for j in range(-4, 5):
            parts.append(box("field", (1.96, 1.96, 0.03), (i * 2 + 1, j * 2, -0.05), mat("Matte", rnd.choice(("BFD096", "C8D6A0", "B6C98C", "D2DAAA", "C3CF94")))))
    join("Ground", parts)
    hills = []
    for x, y, r, c in ((-27, 24, 10, "8FA86A"), (-12, 27, 9, "9DB276"), (3, 26, 11, "88A263"), (18, 27, 9, "9DB276"), (31, 23, 10, "8FA86A"), (-24, 3, 7, "A3B67C"), (25, 4, 7, "9BAF74")):
        hills.append(lathe("hill", [(r, -0.2), (r * 0.82, r * 0.12), (r * 0.5, r * 0.27), (r * 0.2, r * 0.34), (0, r * 0.35)], mat("Matte", c), at=(x, y, 0), seg=20))
    join("Hills", hills)
    greens = [mat("Matte", c) for c in ("5F8A45", "6F9950", "527C3C")]
    join("Bushes", [shrub(rnd.choice((-1, 1)) * rnd.uniform(11, 17), rnd.uniform(-10, 14), rnd.uniform(0.16, 0.4), rnd.choice(greens)) for _ in range(46)] + [shrub(rnd.uniform(-14, 14), rnd.uniform(8.5, 15), rnd.uniform(0.16, 0.4), rnd.choice(greens)) for _ in range(34)])


@model
def CalculusExamRondavel():
    """A round house with a thatched roof, 0.6 wide, on z = 0. The part Wall can take any colour."""
    join("Wall", [tube("wall", 0.22, 0.24, (0, 0, 0.12), mat("Matte", "FFFFFF"), seg=18)], (0, 0, 0))
    join("Roof", [lathe("roof", [(0.31, 0.21), (0.3, 0.25), (0.13, 0.43), (0.03, 0.51), (0, 0.52)], mat("Matte", "A98A57"), seg=18), box("door", (0.1, 0.02, 0.18), (0, -0.222, 0.09), mat("Matte", "5B3B26"))], (0, 0, 0))


@model
def CalculusExamTree():
    """A thorn tree on a map, 0.5 wide, on z = 0."""
    join("Tree", [tube("trunk", 0.03, 0.22, (0, 0, 0.11), mat("Matte", "6B4A2F"), seg=6)] + [from_bmesh("crown", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r), mat("Matte", "5F8A45"), at=p) for r, p in ((0.17, (0, 0, 0.3)), (0.12, (0.13, 0.05, 0.26)), (0.11, (-0.13, 0.03, 0.27)))])


# ---- the coast in the fog -------------------------------------------------------------------------------------------------
@model
def CalculusExamCoast():
    """Room: a clear sky with clouds over a far headland. The sea is a shape of the scene, because it rises and falls. The normal sea level is at z = 0."""
    join("Sky", [box("sky", (400, 0.1, 230), (0, 92, 30), mat("Flat", "BFE1F3"))])
    white = mat("Flat", "F6FBFE")
    puffs = []
    for x, z, k in ((-24, 17, 1.2), (-6, 21, 0.9), (13, 18, 1.3), (31, 22, 1.0)):
        puffs += [from_bmesh("puff", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=r * k), white, at=(x + dx * k, 88, z + dz * k)) for r, dx, dz in ((1.7, 0, 0), (1.2, -1.9, -0.3), (1.3, 1.9, -0.2), (0.8, 3.2, -0.6))]
    join("Clouds", puffs)


# ---- two strips of light on the wall of a school hall ---------------------------------------------------------------------
@model
def CalculusExamHallWall():
    """Room: the outside wall of a school hall in the evening. The graphs hang on it at y = 0, in the middle of the wall. The pavement is at z = -8."""
    wall, line, band = mat("Matte", "F3DDB8"), mat("Matte", "E3C99C"), mat("Matte", "B4532A")
    join("Wall", [box("wall", (60, 0.6, 16.4), (0, 0.8, 0.2), wall), box("band", (60, 0.66, 1.2), (0, 0.78, -7.4), band)] + [box("line", (60, 0.04, 0.06), (0, 0.49, z), line) for z in (-5, -2.5, 0, 2.5, 5, 7.2)])
    roof = [box("gutter", (62, 0.8, 0.4), (0, 0.3, 8.5), mat("Matte", "7A4A34"))]
    roof += [box("sheet", (1.9, 0.3, 3.4), (x * 2 - 31, 1.7, 10.2), mat("Matte", "8F3F2B" if x % 2 else "9C4731")) for x in range(32)]
    join("Roof", roof)
    glass, frame = mat("Flat", "FFE08A"), mat("Matte", "FFFFFF")
    windows = []
    for x in (-21.5, -16, 16, 21.5):
        windows += [box("frame", (3.4, 0.2, 4.6), (x, 0.5, 1.2), frame), box("glass", (3.0, 0.1, 4.2), (x, 0.38, 1.2), glass), box("bar", (0.14, 0.1, 4.2), (x, 0.32, 1.2), frame), box("bar", (3.0, 0.1, 0.14), (x, 0.32, 1.2), frame)]
    join("Windows", windows)
    join("Pavement", [box("pave", (90, 9, 0.3), (0, -3.6, -8.15), mat("Matte", "B9B2A6")), box("yard", (160, 60, 0.3), (0, -30, -8.4), mat("Matte", "C9A877")), box("grass", (160, 60, 0.3), (0, 33, -8.4), mat("Matte", "8FA860"))] + [box("joint", (0.06, 9, 0.02), (x * 3 - 45, -3.6, -7.99), mat("Matte", "9E978B")) for x in range(31)])
    steel, blue, green = mat("Matte", "C98A2B"), mat("Matte", "2563EB"), mat("Matte", "5F8A45")
    ladder = [box("rail", (0.14, 0.14, 9.5), (x, 0.1, -3.4), steel) for x in (-11.4, -10.2)] + [box("step", (1.2, 0.1, 0.1), (-10.8, 0.06, -7.6 + k * 0.8), steel) for k in range(11)]
    join("Ladder", ladder)
    pots = []
    for x in (-13.5, 11, 13.5):
        pots += [lathe("pot", [(0.45, 0), (0.7, 1.1), (0.78, 1.1), (0.78, 1.25), (0, 1.25)], mat("Matte", "B4532A"), at=(x, -0.9, -8), seg=16), shrub(x, -0.9, 0.95, green, 0), ]
        pots[-1].location = (x, -0.9, -6.1)
    join("Pots", pots)
    join("Reel", [tube("reel", 0.55, 0.12, (-8.6, -1.2, -7.4), blue, axis="Y", seg=20), tube("reel", 0.55, 0.12, (-8.6, -0.8, -7.4), blue, axis="Y", seg=20), tube("strip", 0.38, 0.4, (-8.6, -1.0, -7.4), mat("Flat", "BFE1FF"), axis="Y", seg=20)])
    join("Sky", [box("sky", (400, 0.1, 230), (0, 92, 30), mat("Flat", "8FA6D6"))])


# ---- two robots in a warehouse --------------------------------------------------------------------------------------------
@model
def CalculusExamRobot():
    """A robot that carries a carton along a track, 1.5 long, on z = 0, with its middle at x = 0. The part Body can take any colour."""
    dark, tape = mat("Matte", "1F2937"), mat("Matte", "E7D3A8")
    join("Body", [box("body", (1.5, 0.9, 0.34), (0, 0, 0.36), mat("Paint", "FFFFFF"), 0.05)], (0, 0, 0))
    wheels = [tube("wheel", 0.19, 0.12, (x, y, 0.19), dark, axis="Y", seg=16) for x in (-0.48, 0.48) for y in (-0.42, 0.42)] + [tube("hub", 0.07, 0.03, (x, -0.49, 0.19), mat("Metal", "CBD5E1"), axis="Y", seg=10) for x in (-0.48, 0.48)]
    join("Rest", wheels + [box("deck", (1.36, 0.8, 0.06), (0, 0, 0.56), dark, 0.02), box("carton", (0.92, 0.7, 0.6), (0, 0, 0.89), mat("Matte", "C89F6B"), 0.02), box("tape", (0.13, 0.72, 0.61), (0, 0, 0.89), tape), box("light", (0.05, 0.3, 0.1), (0.75, 0, 0.4), mat("Flat", "FFE08A"))], (0, 0, 0))


@model
def CalculusExamTable():
    """A packing table with a carton and a roll of tape, 1.5 wide and 1.5 high, on z = 0."""
    wood, steel = mat("Matte", "B98B56"), mat("Matte", "64748B")
    join("Table", [box("top", (1.5, 0.8, 0.1), (0, 0, 0.95), wood, 0.02)] + [box("leg", (0.09, 0.09, 0.9), (x, y, 0.45), steel) for x in (-0.65, 0.65) for y in (-0.32, 0.32)] + [box("carton", (0.6, 0.5, 0.42), (-0.3, 0, 1.21), mat("Matte", "D4B07E"), 0.02), tube("tape", 0.14, 0.12, (0.4, 0, 1.14), mat("Matte", "E7D3A8"), axis="Y", seg=16)], (0, 0, 0))
