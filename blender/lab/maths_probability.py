"""Models that only the Mathematics activities of the topic Probability need. See docs/maths-authoring.md.

Outdoors 1 unit is 1 m, but people are drawn larger than life so that they can be counted on a phone.
"""
import random

from .kit import *  # noqa: F401,F403


def bud(name, radius, at, m, squash=(1, 1, 1), u=12, v=8):
    """A ball with fewer triangles than kit.ball, for things that stand in crowds."""
    def build(bm):
        bmesh.ops.create_uvsphere(bm, u_segments=u, v_segments=v, radius=radius)
        bmesh.ops.scale(bm, vec=squash, verts=bm.verts)
    return from_bmesh(name, build, m, at=at, smooth=True)


def shrub(x, y, h, leaf, bark):
    """A round tree."""
    parts = [tube("trunk", h * 0.045, h * 0.5, (x, y, h * 0.25), bark, seg=7, top=h * 0.03)]
    for dx, dy, dz, r in ((0, 0, 0.72, 0.28), (0.2, 0.05, 0.58, 0.2), (-0.21, 0.02, 0.6, 0.21), (0.03, -0.16, 0.56, 0.19)):
        parts.append(from_bmesh("leaf", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=h * r), leaf, at=(x + dx * h, y + dy * h, dz * h)))
    return parts


def cottage(x, y, w, d, h, wall, roof, front=True):
    """A small house with a pitched roof. Its ridge runs along x."""
    parts = [box("wall", (w, d, h), (x, y, h / 2), mat("Matte", wall), 0.02)]
    top = side_profile("roof", [(-d / 2 - 0.12 * d, 0), (d / 2 + 0.12 * d, 0), (0, 0.55 * h)], w * 1.12, mat("Matte", roof), bevel=0.01)
    top.data.transform(Matrix.Rotation(math.pi / 2, 4, "Z"))
    top.location = (x, y, h)
    parts.append(top)
    if front:
        parts += [box("door", (w * 0.18, 0.03, h * 0.62), (x, y - d / 2 - 0.01, h * 0.31), mat("Matte", "6B4A2F")), box("window", (w * 0.2, 0.03, h * 0.3), (x - w * 0.3, y - d / 2 - 0.01, h * 0.55), mat("Matte", "4B6E8A")), box("window", (w * 0.2, 0.03, h * 0.3), (x + w * 0.3, y - d / 2 - 0.01, h * 0.55), mat("Matte", "4B6E8A"))]
    return parts


@model
def ProbabilityLearner():
    """A learner, 1.6 high, who faces the viewer. Colour the parts Shirt and Skin. The part Dark is hair, trousers and shoes."""
    cloth, skin, dark, shoe = mat("Matte", "E2E8F0"), mat("Matte", "8D5A3A"), mat("Matte", "1E2A3D"), mat("Matte", "17191D")
    torso = lathe("torso", [(0, 0.55), (0.2, 0.55), (0.215, 0.7), (0.23, 0.95), (0.18, 1.07), (0.08, 1.11), (0, 1.11)], cloth, seg=12)
    torso.data.transform(Matrix.Diagonal((1.1, 0.75, 1, 1)))
    sleeves = [pipe("sleeve", [(s * 0.2, 0, 1.0), (s * 0.3, -0.01, 0.84)], 0.075, cloth, seg=8) for s in (-1, 1)]
    join("Shirt", [torso] + sleeves, (0, 0, 0))
    arms = [pipe("arm", [(s * 0.29, -0.01, 0.86), (s * 0.325, -0.05, 0.62)], 0.048, skin, seg=7) for s in (-1, 1)]
    join("Skin", [bud("head", 0.215, (0, -0.01, 1.33), skin, (0.95, 0.95, 1.06)), tube("neck", 0.07, 0.12, (0, 0, 1.12), skin, seg=8)] + arms + [bud("ear", 0.045, (s * 0.205, 0, 1.32), skin, u=6, v=5) for s in (-1, 1)], (0, 0, 0))
    hair = from_bmesh("hair", lambda bm: (bmesh.ops.create_uvsphere(bm, u_segments=12, v_segments=8, radius=0.232), bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.co.z < 0.02 - 0.35 * (v.co.y > 0) * v.co.y / 0.232], context="VERTS")), shoe, at=(0, 0.015, 1.36), smooth=True)
    legs = [tube("leg", 0.085, 0.5, (s * 0.105, 0, 0.32), dark, seg=8, top=0.1) for s in (-1, 1)] + [box("shoe", (0.14, 0.27, 0.1), (s * 0.11, -0.05, 0.05), shoe, 0.03) for s in (-1, 1)]
    eyes = [bud("eye", 0.026, (s * 0.075, -0.2, 1.35), shoe, u=6, v=5) for s in (-1, 1)]
    join("Dark", [hair] + legs + eyes, (0, 0, 0))


@model
def ProbabilityBalloon():
    """A balloon on a string. The hand that holds it is the origin, and the balloon is about 1.1 above. Colour the part Balloon."""
    red = mat("Paint", "DC2626")
    join("Balloon", [bud("balloon", 0.27, (0, 0, 1.15), red, (1, 1, 1.18), 14, 10), tube("knot", 0.05, 0.06, (0, 0, 0.82), red, seg=8, top=0.02)], (0, 0, 0))
    join("String", [tube("string", 0.012, 0.8, (0, 0, 0.4), WHITE, seg=5)], (0, 0, 0))


@model
def ProbabilityField():
    """Room: a school's sports field in metres. The grass is at z = 0. The middle, x -12 to 12 and y -8 to 8, is clear."""
    grass, light, line, bark = mat("Matte", "6FA24B"), mat("Matte", "7CB057"), mat("Matte", "E9F2E2"), mat("Matte", "6B4A2F")
    parts = [box("lawn", (160, 120, 0.2), (0, 25, -0.13), grass)] + [box("band", (4, 60, 0.02), (x * 8 - 48, 14, -0.025), light) for x in range(13)]
    parts += [box("line", (44, 0.14, 0.02), (0, y, -0.012), line) for y in (-11, 13)] + [box("line", (0.14, 24, 0.02), (x, 1, -0.012), line) for x in (-22, 22)]
    join("Ground", parts)
    rnd, trees = random.Random(4), []
    for i, x in enumerate((-27, -21, -15, 15.5, 21, 27)):
        trees += shrub(x + rnd.uniform(-0.6, 0.6), 19 + rnd.uniform(-1, 3), rnd.uniform(5.5, 7.5), mat("Matte", ("4E7F3A", "5C8C3F", "44743A")[i % 3]), bark)
    join("Trees", trees)
    wall, roof, glass = mat("Matte", "B5653F"), mat("Matte", "5B6470"), mat("Matte", "4B6E8A")
    school = [box("school", (24, 6, 4.4), (0, 24, 2.2), wall, 0.04), box("roof", (25, 7, 0.4), (0, 24, 4.55), roof, 0.04), box("door", (2.2, 0.1, 2.5), (0, 20.95, 1.25), mat("Matte", "2F4156"))]
    school += [box("window", (1.7, 0.1, 1.3), (x, 20.95, 2.5), glass) for x in (-10, -7.4, -4.8, 4.8, 7.4, 10)] + [box("sill", (1.9, 0.2, 0.12), (x, 20.9, 1.78), WHITE) for x in (-10, -7.4, -4.8, 4.8, 7.4, 10)]
    join("School", school)
    posts = []
    for s in (-1, 1):
        posts += [tube("post", 0.07, 2.4, (s * 21.9, y, 1.2), WHITE, seg=8) for y in (-1.5, 3.5)] + [tube("bar", 0.07, 5, (s * 21.9, 1, 2.4), WHITE, axis="Y", seg=8)]
    join("Goals", posts)
    join("Sky", [box("sky", (320, 0.1, 190), (0, 80, 40), mat("Flat", "C6E4F6"))])


def thorn_tree(x, y, h):
    """A flat-topped thorn tree of the bushveld."""
    bark, leaf = mat("Matte", "6B4A2F"), mat("Matte", "6B8A3C")
    parts = [pipe("trunk", [(x, y, 0), (x + 0.04 * h, y, 0.35 * h), (x - 0.02 * h, y, 0.62 * h)], 0.035 * h, bark, seg=6)]
    parts += [pipe("branch", [(x + 0.03 * h, y, 0.35 * h), (x + dx * h, y + dy * h, 0.7 * h)], 0.02 * h, bark, seg=5) for dx, dy in ((0.3, 0.05), (-0.28, -0.05))]
    parts += [bud("crown", r * h, (x + dx * h, y + dy * h, z * h), leaf, (1, 1, 0.3), 10, 6) for dx, dy, z, r in ((0, 0, 0.78, 0.42), (0.3, 0.06, 0.72, 0.27), (-0.3, -0.05, 0.73, 0.29))]
    return parts


@model
def ProbabilityVeld():
    """Room: flat grassland in metres. The grass is at z = 0. The middle, x -13 to 12 and y -8 to 8, is clear."""
    rnd = random.Random(8)
    grass, patch, dry = mat("Matte", "A9B05F"), mat("Matte", "B8BB6B"), mat("Matte", "9AA653")
    parts = [box("land", (170, 130, 0.2), (0, 30, -0.13), grass)]
    for i in range(26):
        parts.append(tube("patch", rnd.uniform(2, 5), 0.02, (rnd.uniform(-34, 34), rnd.uniform(-18, 40), -0.024 + 0.0004 * i), patch if i % 2 else dry, seg=14))
    join("Ground", parts)
    tufts = []
    for i in range(70):
        x, y = rnd.uniform(-26, 26), rnd.uniform(-13, 26)
        if -13 < x < 12 and -7.5 < y < 7.5:
            continue
        tufts.append(from_bmesh("tuft", lambda bm, s=rnd.uniform(0.2, 0.4): bmesh.ops.create_cone(bm, cap_ends=False, segments=5, radius1=s * 0.5, radius2=s, depth=s * 1.4), mat("Matte", "C6BE6E"), at=(x, y, 0.15)))
    join("Tufts", tufts)
    trees = []
    for x, y, h in ((-17, 12, 4.6), (-9.5, 14.5, 5.2), (1, 13, 4.4), (10, 15, 5.4), (17, 11, 4.6), (-18, -3, 3.6), (18, -2, 3.8)):
        trees += thorn_tree(x, y, h)
    join("Trees", trees)
    hills = [bud("hill", r, (x, y, -0.5), mat("Matte", c), (1, 0.6, h), 14, 8) for x, y, r, h, c in ((-32, 46, 20, 0.42, "8C9A6B"), (4, 54, 26, 0.36, "97A377"), (38, 48, 21, 0.46, "8C9A6B"))]
    join("Hills", hills)
    join("Sky", [box("sky", (320, 0.1, 190), (0, 84, 40), mat("Flat", "CFE6F3"))])


@model
def ProbabilityBasket():
    """A wide basket on a tree stump. Balls of radius 0.24 lie in it at the height of the anchor Balls."""
    wicker, band, bark = mat("Matte", "C99A5B"), mat("Matte", "8C5A2B"), mat("Matte", "7A5636")
    join("Stump", [lathe("stump", [(0, 0), (0.55, 0), (0.45, 0.1), (0.42, 0.42), (0, 0.42)], bark, seg=14)])
    bowl = lathe("bowl", [(0, 0.42), (0.5, 0.42), (0.86, 0.62), (0.98, 0.86), (0.9, 0.86), (0.78, 0.66), (0.46, 0.5), (0, 0.5)], wicker, seg=26)
    join("Bowl", [bowl, lathe("rim", [(0.9, 0.84), (1.02, 0.84), (1.02, 0.93), (0.9, 0.93), (0.9, 0.84)], band, seg=26), lathe("belt", [(0.74, 0.52), (0.9, 0.6), (0.92, 0.66), (0.86, 0.66)], band, seg=26)])
    anchor("Balls", 0, 0, 0.8)


@model
def ProbabilityFlag():
    """A flag on a pole, 1.9 high. Colour the part Cloth."""
    join("Pole", [tube("pole", 0.035, 1.9, (0, 0, 0.95), WHITE, seg=8), bud("knob", 0.07, (0, 0, 1.92), BRASS, u=8, v=6), lathe("foot", [(0, 0), (0.18, 0), (0.12, 0.09), (0, 0.09)], DARK, seg=12)])

    def cloth(bm):
        rows = [[bm.verts.new((0.03 + 0.75 * i / 6, 0.06 * math.sin(i * 1.1), 1.32 + 0.5 * j)) for i in range(7)] for j in (0, 1)]
        for i in range(6):
            bm.faces.new((rows[0][i], rows[0][i + 1], rows[1][i + 1], rows[1][i]))
        extra = bmesh.ops.extrude_face_region(bm, geom=bm.faces[:])
        bmesh.ops.translate(bm, vec=(0, 0.02, 0), verts=[v for v in extra["geom"] if isinstance(v, bmesh.types.BMVert)])
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    join("Cloth", [from_bmesh("cloth", cloth, mat("Paint", "DC2626"))])


@model
def ProbabilityGate():
    """Two posts with a beam, 2.6 wide, across a road that runs along x. Turn the part Boom about z to open it."""
    wood = mat("Matte", "7A5636")
    join("Posts", [box("post", (0.2, 0.2, 1.7), (0, s * 1.3, 0.85), wood, 0.03) for s in (-1, 1)] + [box("cap", (0.28, 0.28, 0.1), (0, s * 1.3, 1.72), WHITE, 0.02) for s in (-1, 1)])
    join("Boom", [box("boom", (0.12, 2.6, 0.16), (0, 0, 0.95), WHITE, 0.02)] + [box("mark", (0.13, 0.3, 0.17), (0, y, 0.95), RED, 0.02) for y in (-0.9, -0.3, 0.3, 0.9)], (0, 1.3, 0.95))


@model
def ProbabilityYard():
    """Room: a paved school yard in metres. The paving is at z = 0. The middle, x -12 to 12 and y -7 to 7, is clear. A road runs behind the wall at y 13."""
    pave, joint, brick = mat("Matte", "CDBFA8"), mat("Matte", "BBAC93"), mat("Matte", "B5653F")
    parts = [box("land", (170, 130, 0.2), (0, 30, -0.16), mat("Matte", "86A85C")), box("yard", (44, 26, 0.1), (0, -2, -0.055), pave)]
    parts += [box("joint", (0.06, 26, 0.02), (x * 2, -2, -0.012), joint) for x in range(-10, 11)] + [box("joint", (44, 0.06, 0.02), (0, y * 2, -0.012), joint) for y in range(-7, 6)]
    parts += [box("road", (170, 6, 0.06), (0, 16.4, -0.03), mat("Matte", "4A4F57")), box("kerb", (170, 0.3, 0.16), (0, 13.2, 0.0), mat("Matte", "B8B2A6"))] + [box("dash", (2, 0.16, 0.02), (x * 5, 16.4, 0.006), WHITE) for x in range(-10, 11)]
    join("Ground", parts)
    wall = [box("wall", (w, 0.35, 1.0), (x, 11.2, 0.5), brick, 0.02) for x, w in ((-13.2, 17.5), (13.2, 17.5))] + [box("cap", (w, 0.5, 0.12), (x, 11.2, 1.05), mat("Matte", "E5DDCB"), 0.02) for x, w in ((-13.2, 17.7), (13.2, 17.7))]
    wall += [box("pillar", (0.7, 0.7, 1.7), (s * 4.3, 11.2, 0.85), brick, 0.03) for s in (-1, 1)] + [box("top", (0.9, 0.9, 0.14), (s * 4.3, 11.2, 1.75), mat("Matte", "E5DDCB"), 0.02) for s in (-1, 1)]
    join("Wall", wall)
    rnd, trees = random.Random(6), []
    for i, x in enumerate((-24, -17, -10.5, 11, 18, 25)):
        trees += shrub(x, 23 + rnd.uniform(-1, 3), rnd.uniform(5, 7), mat("Matte", ("4E7F3A", "5C8C3F", "44743A")[i % 3]), mat("Matte", "6B4A2F"))
    join("Trees", trees)
    join("Sky", [box("sky", (320, 0.1, 190), (0, 84, 40), mat("Flat", "C6E4F6"))])


@model
def ProbabilityPost():
    """A wooden fence post, 1.1 high, with a white top."""
    join("Post", [tube("post", 0.09, 1.0, (0, 0, 0.5), mat("Matte", "7A5636"), seg=10), bud("top", 0.12, (0, 0, 1.04), WHITE, u=10, v=6), lathe("foot", [(0, 0), (0.2, 0), (0.16, 0.08), (0, 0.08)], DARK, seg=12)])


@model
def ProbabilityGames():
    """Room: a green games table in front of a wall. The table's top is at z = -2.05, where dice of the scale 0.6 rest."""
    top, wall = -2.05, mat("Matte", "DCE6EE")
    join("Wall", [box("wall", (60, 0.2, 30), (0, 6, 4), wall), box("rail", (60, 0.3, 0.25), (0, 5.85, -0.6), mat("Matte", "F4F4EE")), box("panel", (60, 0.24, 6), (0, 5.88, -3.7), mat("Matte", "A9BDCB"))])
    join("Table", [box("felt", (15, 7, 0.1), (0, 0.5, top - 0.05), mat("Matte", "1F7A55"))] + [box("edge", (15.7, 0.4, 0.34), (0, y, top - 0.02), mat("Matte", "7A4A28"), 0.05) for y in (-3.15, 4.15)] + [box("edge", (0.4, 7.7, 0.34), (x, 0.5, top - 0.02), mat("Matte", "7A4A28"), 0.05) for x in (-7.65, 7.65)] + [box("skirt", (15.2, 7.2, 0.8), (0, 0.5, top - 0.5), mat("Matte", "5C3A20"))])


@model
def ProbabilityDie():
    """A die with sides of 1, about its middle. 1 is on top, 6 below, 2 in front, 5 behind, 3 on the right and 4 on the left. Colour the part Cube."""
    join("Cube", [box("cube", (1, 1, 1), (0, 0, 0), BLUE, 0.1)], (0, 0, 0))
    d, spots = 0.25, {1: [(0, 0)], 2: [(-1, 1), (1, -1)], 3: [(-1, 1), (0, 0), (1, -1)], 4: [(-1, -1), (-1, 1), (1, -1), (1, 1)], 5: [(-1, -1), (-1, 1), (1, -1), (1, 1), (0, 0)], 6: [(-1, y) for y in (-1, 0, 1)] + [(1, y) for y in (-1, 0, 1)]}
    pips = []
    for n, all_ in spots.items():
        for u, v in all_:
            u, v = u * d, v * d
            at = {1: (u, v, 0.5), 6: (u, v, -0.5), 2: (u, -0.5, v), 5: (u, 0.5, v), 3: (0.5, u, v), 4: (-0.5, u, v)}[n]
            flat = {1: (1, 1, 0.2), 6: (1, 1, 0.2), 2: (1, 0.2, 1), 5: (1, 0.2, 1), 3: (0.2, 1, 1), 4: (0.2, 1, 1)}[n]
            pips.append(bud("pip", 0.095, at, WHITE, flat, 10, 6))
    join("Pips", pips, (0, 0, 0))
