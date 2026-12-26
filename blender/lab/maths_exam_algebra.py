"""Models that only the Mathematics exam problems of the topic Algebra need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


def exam_leaf(x, y, z, a, b, c, m, turn=0.0, lean=0.0):
    """A flat egg: a leaf, a stone or a hull part, leaned about y and then turned about z."""
    def build(bm):
        bmesh.ops.create_icosphere(bm, subdivisions=1, radius=1)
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
