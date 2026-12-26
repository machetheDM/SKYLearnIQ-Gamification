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
