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
