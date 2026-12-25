"""Models that only the Mathematics activities of the topic Statistics need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


def leafy(x, y, h, leaf, bark, wide=1.0):
    """A round tree of height h."""
    parts = [tube("trunk", h * 0.045, h * 0.5, (x, y, h * 0.25), bark, seg=7, top=h * 0.03)]
    for dx, dy, dz, r in ((0, 0, 0.72, 0.27), (0.2, 0.05, 0.58, 0.2), (-0.21, 0.02, 0.6, 0.21), (0.03, -0.16, 0.56, 0.19)):
        parts.append(from_bmesh("leaf", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=h * r * wide), leaf, at=(x + dx * h * wide, y + dy * h, dz * h)))
    return parts


# ---- the netball court of a school. 1 unit is about 25 cm: a ball is 0,9 across
@model
def StatisticsCourt():
    """Room: a netball court behind a school, with its surface at z = 0 and the school building far behind."""
    court, line, grass, bark = mat("Matte", "6FA7A0"), mat("Matte", "F3F6F4"), mat("Matte", "86AC58"), mat("Matte", "6B4A2F")
    join("Ground", [box("grass", (700, 420, 0.2), (0, 120, -0.14), grass), box("court", (74, 40, 0.2), (0, 10, -0.1), court)]
         + [box("line", (74, 0.3, 0.02), (0, y, 0.012), line) for y in (-8, 29)] + [box("line", (0.3, 37, 0.02), (x, 10.5, 0.012), line) for x in (-36, -12, 12, 36)])
    wall, stripe, glass, roof = mat("Matte", "E9D8BD"), mat("Matte", "B4532E"), mat("Matte", "54758F"), mat("Matte", "8C4632")
    parts = [box("wall", (150, 14, 13), (0, 74, 6.5), wall), box("band", (150.2, 14.2, 1.4), (0, 74, 0.7), stripe), box("roof", (154, 18, 1.2), (0, 74, 13.6), roof)]
    for i in range(13):
        x = -66 + i * 11
        parts += [box("door", (3.4, 0.2, 8), (x, 66.95, 4), mat("Matte", "2F6C8F"))] if i % 4 == 1 else [box("window", (6, 0.2, 4), (x, 66.95, 7.4), glass), box("bar", (0.3, 0.3, 4), (x, 66.85, 7.4), WHITE), box("sill", (6.6, 0.5, 0.35), (x, 66.8, 5.2), WHITE)]
    join("School", parts)
    posts = []
    for s in (-1, 1):
        posts += [tube("post", 0.22, 12.2, (s * 27, 24, 6.1), mat("Paint", "F4F4EE"), seg=12), tube("foot", 1.3, 0.3, (s * 27, 24, 0.15), DARK, seg=20)]
        posts += [pipe("ring", [(s * 27 + 0.95 * math.cos(a * math.tau / 20) - s * 1.15, 24 + 0.95 * math.sin(a * math.tau / 20), 12) for a in range(21)], 0.09, mat("Paint", "E4572E"), 8)]
    join("Posts", posts)
    rnd, trees = random.Random(4), []
    for i, x in enumerate((-98, -84, 84, 97, 112, -114)):
        trees += leafy(x, 60 + rnd.uniform(-4, 6), rnd.uniform(20, 26), mat("Matte", ("4E7F3A", "5C8C3F", "44743A")[i % 3]), bark)
    join("Trees", trees)
    join("Hills", [from_bmesh("hill", lambda bm, w=w, h=h: (bmesh.ops.create_icosphere(bm, subdivisions=3, radius=1), bmesh.ops.scale(bm, vec=(w, 24, h), verts=bm.verts)), mat("Matte", c), at=(x, 190, -4), smooth=True) for x, w, h, c in ((-110, 95, 36, "8FAE8B"), (20, 120, 30, "9DB899"), (140, 90, 40, "86A684"))])
    join("Sky", [box("sky", (900, 0.1, 460), (0, 235, 100), mat("Flat", "CBE6F6"))])


@model
def StatisticsBeam():
    """A long balance beam with a mark at every whole number from 0 to 20. The top of the mark for 10 is the origin."""
    wood, edge = mat("Matte", "F3E7CF"), mat("Matte", "B9854C")
    join("Beam", [box("beam", (21.2, 1.3, 0.98), (0, 0, -0.51), wood, 0.05), box("under", (21.24, 1.34, 0.12), (0, 0, -0.96), edge, 0.02)]
         + [box("mark", (0.05, 0.02, 0.26 if (i % 2) else 0.34), (i - 10, -0.655, -0.15 if i % 2 else -0.19), mat("Matte", "334155")) for i in range(21)]
         + [box("end", (0.3, 1.36, 1.02), (s * 10.55, 0, -0.51), mat("Paint", "1D4ED8"), 0.04) for s in (-1, 1)], (0, 0, 0))


@model
def StatisticsPivot():
    """The stand under the beam. Its sharp top is the origin and it is 2,4 high. The part Cap shows a colour when the beam is level."""
    join("Stand", [side_profile("stand", [(-1.15, -2.2), (1.15, -2.2), (0.12, -0.04), (-0.12, -0.04)], 1.5, mat("Paint", "475569"), bevel=0.04), box("base", (3.0, 2.0, 0.22), (0, 0, -2.29), DARK, 0.05)], (0, 0, 0))
    join("Cap", [side_profile("cap", [(-0.52, -0.9), (0.52, -0.9), (0.1, -0.02), (-0.1, -0.02)], 1.56, mat("Paint", "DC2626"), bevel=0.03)], (0, 0, 0))


@model
def StatisticsNetball():
    """A netball of radius 0,45. The part Skin can have any colour."""
    from mathutils import Matrix
    join("Skin", [from_bmesh("ball", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=22, v_segments=14, radius=0.45), mat("Matte", "F8FAFC"), smooth=True)], (0, 0, 0))
    seams = []
    for turn, axis in ((0, "X"), (90, "X"), (90, "Y"), (45, "X")):
        o = pipe("seam", [(0.45 * math.cos(a * math.tau / 28), 0.45 * math.sin(a * math.tau / 28), 0) for a in range(29)], 0.017, mat("Matte", "1E3A5F"), 5)
        o.data.transform(Matrix.Rotation(math.radians(turn + 12), 4, axis))
        seams.append(o)
    join("Seams", seams, (0, 0, 0))
