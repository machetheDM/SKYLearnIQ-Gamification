"""Models that only the Mathematics exam problems of the topic Euclid need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


def exam_stone(x, y, z, a, b, c, m, steps=1):
    """An egg of size a by b by c, with few triangles: a stone, or a part of the crown of a tree far away."""
    def build(bm):
        bmesh.ops.create_icosphere(bm, subdivisions=steps, radius=1)
        bmesh.ops.scale(bm, vec=(a, b, c), verts=bm.verts)
    return from_bmesh("stone", build, m, at=(x, y, z), smooth=True)


def exam_ring(name, inner, outer, front, back, m, steps=72):
    """A round pipe that points at the viewer: a ring with the middle at the origin, from y = front to y = back."""
    def build(bm):
        def at(i, r, y):
            a = 2 * math.pi * i / steps
            return bm.verts.new((r * math.cos(a), y, r * math.sin(a)))
        for i in range(steps):
            for r0, y0, r1, y1 in ((inner, front, outer, front), (outer, front, outer, back), (outer, back, inner, back), (inner, back, inner, front)):
                bm.faces.new([at(i, r0, y0), at(i, r1, y1), at(i + 1, r1, y1), at(i + 1, r0, y0)])
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-4)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return from_bmesh(name, build, m)


def exam_wall(name, hole, x, z0, z1, y, thick, m, steps=72):
    """A flat wall from -x to x and from z0 to z1 with a round hole at the origin. Its front is at y."""
    def build(bm):
        def out(a):
            c, s = math.cos(a), math.sin(a)
            k = min(x / abs(c) if abs(c) > 1e-9 else 1e9, (z1 if s > 0 else -z0) / abs(s) if abs(s) > 1e-9 else 1e9)
            return (c * k, s * k)
        angles = sorted([2 * math.pi * i / steps for i in range(steps)] + [math.atan2(v, u) % (2 * math.pi) for u in (x, -x) for v in (z0, z1)])
        for a, b in zip(angles, angles[1:] + [angles[0] + 2 * math.pi]):
            if b - a < 1e-9:
                continue
            (ax, az), (bx, bz) = out(a), out(b)
            ha, hb = (hole * math.cos(a), hole * math.sin(a)), (hole * math.cos(b), hole * math.sin(b))
            rim = [ha, hb, (bx, bz), (ax, az)]
            bm.faces.new([bm.verts.new((u, y, v)) for u, v in rim])
            bm.faces.new([bm.verts.new((u, y + thick, v)) for u, v in rim])
            for p, q in ((ha, hb), ((ax, az), (bx, bz))):
                bm.faces.new([bm.verts.new((p[0], y, p[1])), bm.verts.new((p[0], y + thick, p[1])), bm.verts.new((q[0], y + thick, q[1])), bm.verts.new((q[0], y, q[1]))])
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-4)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return from_bmesh(name, build, m)


# ---- the pipe under the road ----------------------------------------------------------------------------------------------
@model
def EuclidExamRoadCut():
    """Room: the ground under a road, cut open. A concrete pipe with an inside radius of 5 points at the viewer; its middle is the origin."""
    rnd = random.Random(12)
    join("Soil", [exam_wall("soil", 5.45, 46, -34, 6.0, 0.3, 0.6, mat("Matte", "A98560"))])
    layers = [box("clay", (92, 0.3, 26), (0, 0.42, -21), mat("Matte", "8C6847")), box("gravel", (92, 5, 0.7), (0, 2.72, 6.35), mat("Matte", "B9B0A2")), box("tar", (92, 5, 0.45), (0, 2.7, 6.92), mat("Matte", "3F444C"))]
    join("Layers", layers)
    stones = []
    for _ in range(110):
        x, z = rnd.uniform(-22, 22), rnd.uniform(-15, 5.6)
        if math.hypot(x, z) < 6.1:
            continue
        stones.append(exam_stone(x, 0.3, z, rnd.uniform(0.12, 0.42), 0.08, rnd.uniform(0.09, 0.26), mat("Matte", rnd.choice(("C9B79C", "8A6F55", "D8CBB5", "776250")))))
    for _ in range(120):
        stones.append(exam_stone(rnd.uniform(-22, 22), 0.22, rnd.uniform(6.1, 6.6), rnd.uniform(0.07, 0.16), 0.05, rnd.uniform(0.06, 0.12), mat("Matte", rnd.choice(("D5CDBF", "9B9386", "EEE8DC")))))
    join("Stones", stones)
    join("Pipe", [exam_rod("pipe", 0.12, 14, mat("Metal", "8FA1B3"))], (0, 0, 0))
    join("Light", [tube("light", 5.2, 0.1, (0, 6.1, 0), mat("Flat", "EEF3F6"), axis="Y", seg=48)])
    rail = [box("rail", (90, 0.12, 0.5), (0, 4.9, 8.9), STEEL)] + [box("post", (0.25, 0.25, 2.2), (x * 5 - 40, 5.0, 8.1), WOOD) for x in range(17)]
    join("Rail", rail)
    trees = []
    for x, h, c in ((-19, 9, "5C8C3F"), (-8, 7, "4E7F3A"), (5, 8.5, "5C8C3F"), (17, 10, "4E7F3A")):
        trees += [tube("trunk", 0.35, h, (x, 24, 6 + h / 2), mat("Matte", "6B4A2F"), axis="Z", seg=8)] + [exam_stone(x + rnd.uniform(-1.8, 1.8), 24 + rnd.uniform(-1, 1), 6 + h + rnd.uniform(-1, 1.6), 2.2, 2.2, rnd.uniform(1.8, 2.4), mat("Matte", c), 2) for _ in range(6)]
    join("Trees", trees)
    join("Sky", [box("sky", (300, 0.1, 160), (0, 60, 40), mat("Flat", "CDE7F7"))])


# ---- the round window -----------------------------------------------------------------------------------------------------
@model
def EuclidExamLibraryWall():
    """Room: a sandstone wall with a round window. The glass has a radius of 5 and its middle is the origin."""
    rnd = random.Random(5)
    join("Wall", [exam_wall("wall", 5.45, 40, -30, 30, 0.5, 0.8, mat("Matte", "E7D8BC"))])
    joints, m = [], mat("Matte", "D2BF9C")
    for row in range(-9, 10):
        z = row * 2.0 + 1.0
        for x0, x1 in ((-24, -math.sqrt(max(0, 6.7 ** 2 - z * z))), (math.sqrt(max(0, 6.7 ** 2 - z * z)), 24)):
            joints.append(box("row", (x1 - x0, 0.04, 0.09), ((x0 + x1) / 2, 0.49, z), m))
        for k in range(-6, 7):
            x = k * 3.6 + (1.8 if row % 2 else 0)
            if min(math.hypot(x, z), math.hypot(x, z + 2)) > 6.7:
                joints.append(box("end", (0.09, 0.04, 2.0), (x, 0.49, z + 1), m))
    join("Joints", joints)
    stones = []
    for i in range(20):
        a, half = 2 * math.pi * i / 20, math.pi / 20 - 0.008
        def build(bm, a=a, half=half):
            ends = [(r, a + s) for r, turns in ((5.45, (-half, 0, half)), (6.6, (half, 0, -half))) for s in turns]
            front, back = ([bm.verts.new((r * math.cos(t), y, r * math.sin(t))) for r, t in ends] for y in (0.32, 0.6))
            bm.faces.new(front), bm.faces.new(back)
            for k in range(6):
                bm.faces.new((front[k], front[k - 1], back[k - 1], back[k]))
            bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        stones.append(from_bmesh("stone", build, mat("Matte", rnd.choice(("D8C4A0", "CDB68F", "E0CFAF")))))
    join("Stones", stones)
    join("Frame", [exam_ring("frame", 5.03, 5.5, 0.18, 0.7, mat("Matte", "B98B56"))])
    join("Glass", [tube("glass", 5.2, 0.05, (0, 0.6, 0), mat("Flat", "F3F7FA"), axis="Y", seg=64)])


# ---- the station clock ----------------------------------------------------------------------------------------------------
@model
def EuclidExamStationClock():
    """Room: the brick wall of a station with a round clock. Its minute marks lie on a circle with radius 5, and the middle is the origin."""
    rnd = random.Random(8)
    join("Wall", [exam_wall("wall", 7.2, 40, -30, 30, 0.6, 0.8, mat("Matte", "B4644A"))])
    rows, m = [], mat("Matte", "D2A08C")
    for row in range(-11, 12):
        z = row * 1.1
        gap = math.sqrt(max(0, 8.05 ** 2 - z * z))
        for x0, x1 in ((-18, -gap), (gap, 18)):
            if x1 - x0 > 0.1:
                rows.append(box("row", (x1 - x0, 0.04, 0.07), ((x0 + x1) / 2, 0.59, z), m))
        for k in range(-6, 7):
            x = k * 2.4 + (1.2 if row % 2 else 0)
            if min(math.hypot(x, z), math.hypot(x, z + 1.1)) > 8.05:
                rows.append(box("end", (0.07, 0.04, 1.1), (x, 0.59, z + 0.55), m))
    join("Joints", rows)
    bricks = []
    for _ in range(30):
        row, k = rnd.randint(-10, 9), rnd.randint(-6, 5)
        x, z = k * 2.4 + (1.2 if row % 2 else 0) + 1.2, row * 1.1 + 0.55
        if math.hypot(x, z) > 9.4:
            bricks.append(box("brick", (2.33, 0.03, 1.03), (x, 0.59, z), mat("Matte", rnd.choice(("A5573F", "C0735A", "9A5140")))))
    join("Bricks", bricks)
    join("Surround", [exam_ring("stone", 7.2, 8.0, 0.35, 0.9, mat("Matte", "E3D5BA"))])
    join("Frame", [exam_ring("frame", 6.85, 7.25, 0.1, 0.9, mat("Metal", "2F4A3E"))])
    join("Face", [tube("face", 6.95, 0.05, (0, 0.3, 0), mat("Flat", "FFFDF5"), axis="Y", seg=72)])
    ink, marks = mat("Matte", "475569"), []
    for hour in range(1, 13):
        a = math.pi / 2 - hour * math.pi / 6
        marks.append(lettering("number", str(hour), 0.95, (6.25 * math.cos(a), 0.26, 6.25 * math.sin(a)), ink))
    join("Numbers", marks)


# ---- the round mosaic -----------------------------------------------------------------------------------------------------
@model
def EuclidExamMosaicWall():
    """Room: the wall of a school hall with a round mosaic. The figure has a radius of 5 and its middle is the origin; two rings of tiles go around it."""
    rnd = random.Random(21)
    join("Wall", [box("wall", (80, 0.4, 60), (0, 0.8, 0), mat("Matte", "F2D7A2"))])
    join("Plaster", [tube("plaster", 7.75, 0.14, (0, 0.54, 0), mat("Matte", "D9CDB8"), axis="Y", seg=72)])
    join("Middle", [tube("middle", 6.02, 0.06, (0, 0.44, 0), mat("Flat", "FFFCF4"), axis="Y", seg=72)])

    def tile(r0, r1, a, half, m):
        def build(bm):
            ends = [(r0, a - half), (r0, a + half), (r1, a + half * 0.98), (r1, a - half * 0.98)]
            front, back = ([bm.verts.new((r * math.cos(t), y, r * math.sin(t))) for r, t in ends] for y in (0.38, 0.5))
            bm.faces.new(front)
            for k in range(4):
                bm.faces.new((front[k], front[k - 1], back[k - 1], back[k]))
            bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        return from_bmesh("tile", build, m)

    tiles, count = [], 60
    for i in range(count):
        a = 2 * math.pi * i / count
        tiles.append(tile(6.08, 6.72, a, math.pi / count - 0.006, mat("Matte", ("C2410C", "F4B740", "1E6091", "F4B740")[i % 4])))
        tiles.append(tile(6.8, 7.4, a + math.pi / count, math.pi / count - 0.006, mat("Matte", ("1E6091", "E8E2D4", "2F7D5B")[i % 3])))
    join("Tiles", tiles)
    # painted steps and triangles beside the mosaic
    paint = []
    for side in (-1, 1):
        for row in range(-6, 7):
            z, m = row * 1.5, mat("Matte", ("C2410C", "1E6091", "2F7D5B")[row % 3])
            paint.append(box("step", (1.1, 0.04, 0.7), (side * (9.6 + 0.5 * (row % 2)), 0.6, z), m))
            paint.append(box("line", (0.16, 0.04, 1.5), (side * 8.5, 0.6, z), mat("Matte", "3B2F2A")))
    join("Paint", paint)


# ---- the round mirrors ----------------------------------------------------------------------------------------------------
@model
def EuclidExamSalonWall():
    """Room: the wall of a hair salon. The hook S is at (0 ; 5.6), and the top edge of the shelf is the line z = -5.5 just behind the board."""
    join("Wall", [box("wall", (90, 0.4, 60), (0, 1.4, 0), mat("Matte", "BFDDD6"))])
    join("Panel", [box("panel", (90, 0.06, 13), (0, 1.17, -12.2), mat("Matte", "F1E7D6")), box("rail", (90, 0.12, 0.3), (0, 1.14, -5.75), mat("Matte", "E3D3B8"))])
    join("Shelf", [box("shelf", (30, 1.15, 0.42), (0, 0.63, -5.72), mat("Matte", "C08A55"))] + [box("arm", (0.3, 1.0, 1.1), (x, 0.7, -6.4), mat("Matte", "9A6B3D")) for x in (-11, -4, 4, 11)])
    join("Hook", [tube("plate", 0.42, 0.14, (0, 1.1, 5.6), STEEL, axis="Y", seg=32), tube("peg", 0.2, 0.95, (0, 0.6, 5.6), STEEL, axis="Y", seg=24)])
    things = []
    for x, h, r, c in ((-9.6, 2.3, 0.42, "7C3AED"), (-8.4, 1.7, 0.5, "F4B740"), (-7.2, 2.0, 0.36, "F8FAFC"), (8.6, 1.9, 0.5, "0E7490"), (9.9, 2.4, 0.4, "DB2777")):
        things += [tube("bottle", r, h, (x, 0.65, -5.5 + h / 2), mat("Matte", c), axis="Z", seg=24), tube("cap", r * 0.45, 0.4, (x, 0.65, -5.3 + h), mat("Matte", "334155"), axis="Z", seg=16)]
    things += [tube("jar", 0.55, 1.3, (7.2, 0.65, -4.85), mat("Matte", "CFE8F5"), axis="Z", seg=24)]
    for k, x in enumerate((6.95, 7.2, 7.45)):
        things.append(box("comb", (0.16, 0.08, 1.5 + 0.3 * k), (x, 0.65, -3.9 + 0.15 * k), mat("Matte", ("1E293B", "B45309", "BE185D")[k])))
    join("Things", things)


# ---- the board with nails and threads ---------------------------------------------------------------------------------------
@model
def EuclidExamStringBoard():
    """Room: a wooden board of 14.4 by 9.8 that leans against a classroom wall. Its front is just behind the plane, and its middle is the origin."""
    rnd = random.Random(31)
    join("Wall", [box("wall", (90, 0.4, 60), (0, 3.0, 0), mat("Matte", "CFE0EE"))])
    planks = []
    for k in range(7):
        planks.append(box("plank", (14.4, 0.4, 1.39), (0, 0.45, -4.2 + 1.4 * k), mat("Matte", ("F1DDB6", "EED7AC", "F4E3C1")[k % 3])))
        for _ in range(3):
            planks.append(box("grain", (rnd.uniform(1.5, 4.5), 0.02, 0.035), (rnd.uniform(-4.5, 4.5), 0.245, -4.2 + 1.4 * k + rnd.uniform(-0.5, 0.5)), mat("Matte", "E2C898")))
    join("Board", planks)
    side = mat("Matte", "A9713F")
    join("Frame", [box("frame", (15.2, 0.7, 0.42), (0, 0.45, z), side) for z in (-5.1, 5.1)] + [box("frame", (0.42, 0.7, 10.6), (x, 0.45, 0), side) for x in (-7.4, 7.4)])
    join("Desk", [box("desk", (60, 6.0, 0.5), (0, 0.2, -5.56), mat("Matte", "C99A66")), box("edge", (60, 0.1, 6.0), (0, -2.6, -8.8), mat("Matte", "B3844F"))])
    spools = []
    for x, y, c in ((-5.4, -1.7, "DC2626"), (-3.9, -1.5, "1D4ED8"), (4.6, -1.6, "F4B740"), (6.0, -1.4, "047857")):
        spools += [tube("spool", 0.42, 0.8, (x, y, -4.86), mat("Matte", c), axis="Z", seg=24)] + [tube("end", 0.55, 0.1, (x, y, z), mat("Matte", "E9D5B0"), axis="Z", seg=24) for z in (-5.26, -4.42)]
    join("Spools", spools)


# ---- the sailing boat -----------------------------------------------------------------------------------------------------
@model
def EuclidExamBay():
    """Room: a quiet bay with low hills. The water lies at a height of -4.45."""
    rnd = random.Random(47)
    join("Sky", [box("sky", (360, 0.1, 220), (0, 95, 40), mat("Flat", "D6ECF8"))])
    join("Sea", [box("sea", (300, 96, 0.3), (0, 42, -4.6), mat("Matte", "8EC3D9"))])
    hills = []
    for outline, y, c in (([(-90, 0), (-66, 7), (-48, 5), (-30, 10), (-10, 6.5), (8, 9), (30, 5.5), (52, 11), (74, 6), (92, 0)], 88, "B9CDD3"), ([(-80, 0), (-56, 3.4), (-34, 2.2), (-14, 4.4), (12, 2.6), (34, 5), (60, 2.4), (84, 0)], 82, "A9C3A0")):
        hill = side_profile("hill", outline, 3, mat("Matte", c), bevel=0.2)
        hill.location = (0, y, -4.7)
        hills.append(hill)
    join("Hills", hills)
    join("Waves", [box("wave", (rnd.uniform(1.0, 3.2), 0.12, 0.05), (rnd.uniform(-24, 24), rnd.uniform(-2, 40), -4.43), mat("Matte", "B9DEEC")) for _ in range(70)])


@model
def EuclidExamBoat():
    """A wooden boat from the side. The top of its hull is at -3.5. The part Mast is 1 high and stands at the origin: stretch it."""
    hull = side_profile("hull", [(-6.3, -3.42), (-4.0, -3.62), (4.4, -3.62), (6.9, -3.3), (5.6, -4.8), (-5.5, -4.8)], 2.0, mat("Paint", "B4532A"), bevel=0.06)
    hull.location = (0, 1.9, 0)
    rim = side_profile("rim", [(-6.35, -3.26), (-4.0, -3.46), (4.4, -3.46), (7.0, -3.12), (6.9, -3.36), (4.4, -3.68), (-4.0, -3.68), (-6.3, -3.46)], 2.2, mat("Paint", "F3E3C3"), bevel=0.02)
    rim.location = (0, 1.9, 0)
    join("Hull", [hull, rim])
    join("Mast", [box("mast", (0.24, 0.24, 1.0), (0, 1.0, 0.5), mat("Matte", "A9743F"))])


@model
def EuclidExamFlagpole():
    """A pole on the left of a flag. The flag's left edge is at x = -6.65."""
    join("Pole", [tube("pole", 0.16, 24, (-6.9, 0.3, -6.6), mat("Paint", "E5E7EB"), axis="Z", seg=16)] + [tube("ring", 0.24, 0.16, (-6.9, 0.3, z), mat("Metal", "B08D57"), axis="Z", seg=16) for z in (-4.1, 4.1)])


# ---- the vineyards --------------------------------------------------------------------------------------------------------
@model
def EuclidExamVineyard():
    """Room: farm land near Robertson from above. The ground is at z = 0, and the middle is bare from -7.6 to 7.6 and from -5 to 5."""
    rnd = random.Random(58)
    ground = [box("land", (150, 120, 0.2), (0, 0, -0.2), mat("Matte", "D8CFA0")), box("middle", (15.4, 10.2, 0.02), (0, 0, -0.07), mat("Matte", "E9DFBB"))]
    ground += [box("road", (150, 0.9, 0.02), (0, z, -0.07), mat("Matte", "CDB58C")) for z in (-5.75, 5.75)] + [box("road", (0.9, 120, 0.02), (x, 0, -0.065), mat("Matte", "CDB58C")) for x in (-8.4, 8.4)]
    join("Ground", ground)
    rows = []
    for x0, x1, y0, y1, c in ((-24, -9.4, -5, 5, "7C9A4B"), (9.4, 24, -5, 5, "8DA653"), (-7.6, 1.6, 6.6, 13, "8DA653"), (-7.6, 7.6, -13.5, -6.6, "7C9A4B")):
        rows.append(box("field", (x1 - x0, y1 - y0, 0.02), ((x0 + x1) / 2, (y0 + y1) / 2, -0.06), mat("Matte", "CFC98C")))
        for k in range(int((y1 - y0) / 0.62)):
            rows.append(box("row", (x1 - x0 - 0.5, 0.24, 0.22), ((x0 + x1) / 2, y0 + 0.45 + k * 0.62, 0.05), mat("Matte", c)))
    join("Rows", rows)
    house = [box("cellar", (3.6, 1.9, 1.0), (5.2, 8.4, 0.4), mat("Matte", "F8F5EC")), side_profile("roof", [(-1.95, 0.9), (0, 1.7), (1.95, 0.9)], 2.1, mat("Matte", "7A5A45"), bevel=0.02), box("barn", (1.6, 2.6, 0.9), (3.0, 10.6, 0.35), mat("Matte", "C9785A"))]
    house[1].location = (5.2, 8.4, 0)
    join("House", house)
    dam = tube("dam", 2.0, 0.03, (6.2, 12.6, -0.04), mat("Paint", "78B4D0"), axis="Z", seg=40)
    dam.scale = (1.3, 0.8, 1)
    join("Dam", [dam])
    join("Trees", [exam_stone(x + rnd.uniform(-0.2, 0.2), y + rnd.uniform(-0.15, 0.15), 0.4, r, r, r, mat("Matte", rnd.choice(("5E7F3C", "6B8F4B", "4E7038"))), 2) for x, y, r in [(-7.6 + k * 1.5, 6.25, 0.3) for k in range(3)] + [(7.6 - k * 1.3, 6.9, 0.36) for k in range(4)] + [(3.6 + k * 0.9, 14.6, 0.45) for k in range(6)] + [(sx * 9.0, y, 0.28) for sx in (-1, 1) for y in (-9, -7, 7, 9)]])


# ---- the wire artist's stall ------------------------------------------------------------------------------------------------
@model
def EuclidExamWireStall():
    """Room: the stall of a wire artist at a market. A pale panel of 14.6 by 9.8 stands behind the plane, and its middle is the origin. Wire and tools lie on the table."""
    rnd = random.Random(77)
    join("Sky", [box("sky", (120, 0.2, 70), (0, 26, 8), mat("Flat", "CFE6F2"))])
    trees = [exam_stone(x, 18 + (i % 2) * 2, -2.5 + rnd.uniform(-0.8, 1.2), rnd.uniform(3.2, 4.6), 2.5, rnd.uniform(3.4, 5.0), mat("Matte", ("7FA56C", "6F9860", "8FB37A")[i % 3]), 2) for i, x in enumerate(range(-30, 31, 6))]
    join("Trees", trees + [box("ground", (120, 40, 0.4), (0, 14, -8.6), mat("Matte", "C9B48A"))])
    # the poles of the stall and a roof of cloth in stripes
    wood = mat("Matte", "A9713F")
    join("Stall", [box("pole", (0.4, 0.4, 20), (x, 0.9, -1), wood) for x in (-8.1, 8.1)] + [box("panel", (14.6, 0.3, 9.8), (0, 0.42, 0), mat("Matte", "FBF3E4"), 0.02)] + [box("frame", (15.2, 0.5, 0.3), (0, 0.42, z), wood) for z in (-5.0, 5.0)] + [box("frame", (0.3, 0.5, 10.3), (x, 0.42, 0), wood) for x in (-7.45, 7.45)])
    join("Roof", [box("stripe", (1.5, 5, 0.12), (-9 + 1.5 * k + 0.0, -0.4, 6.9), mat("Matte", ("D9512C", "FFF4DD")[k % 2])) for k in range(13)] + [side_profile("flap", [(-0.75, 0), (0.75, 0), (0.75, -0.7), (0, -1.05), (-0.75, -0.7)], 0.08, mat("Matte", ("D9512C", "FFF4DD")[k % 2]), at=(-9 + 1.5 * k, -2.9, 6.9), bevel=0) for k in range(13)])
    join("Table", [box("top", (60, 5.2, 0.4), (0, 0.2, -5.42), mat("Matte", "C99A66")), box("cloth", (60, 0.1, 5), (0, -2.42, -8.0), mat("Matte", "2F6F73"))])
    things = []
    for x, y, c in ((-5.8, -1.5, "B87333"), (5.6, -1.6, "9AA5B1")):              # two coils of wire
        for k in range(4):
            things.append(pipe("coil", [(x + (0.62 + 0.03 * (k % 2)) * math.cos(a * math.tau / 24), y + 0.62 * math.sin(a * math.tau / 24), -5.14 + 0.13 * k) for a in range(25)], 0.06, mat("Paint", c), 6))
    for x, c in ((-3.7, "E11D48"), (-2.9, "F4B740"), (3.3, "1D4ED8")):           # flowers of wire and beads in tins
        things += [tube("tin", 0.2, 0.34, (x, -1.5, -5.05), mat("Metal", "C9CED6"), axis="Z", seg=16), pipe("stalk", [(x, -1.5, -5.0), (x + 0.06, -1.5, -4.5)], 0.025, mat("Matte", "3F7D3A"), 5), ball("bead", 0.08, (x + 0.06, -1.5, -4.42), mat("Paint", "FFF4DD"))]
        things += [ball("bead", 0.075, (x + 0.06 + 0.15 * math.cos(k * math.tau / 7), -1.5, -4.42 + 0.15 * math.sin(k * math.tau / 7)), mat("Paint", c)) for k in range(7)]
    things += [pipe("handle", [(-0.1 + s * 0.05, -1.6, -5.15), (0.35, -1.6 + s * 0.12, -5.13), (0.95, -1.6 + s * 0.3, -5.13)], 0.07, mat("Paint", "DC2626"), 6) for s in (-1, 1)] + [box("jaw", (0.42, 0.16, 0.14), (-0.3, -1.6, -5.14), mat("Metal", "8A94A0"), 0.03)]
    join("Things", things)


@model
def EuclidExamWireRing():
    """A ring of wire with beads on it. The wire is a circle with the radius 1 around the origin."""
    wire, parts = mat("Metal", "AEB6C0"), []
    parts.append(pipe("wire", [(math.cos(k * math.tau / 72), 0, math.sin(k * math.tau / 72)) for k in range(73)], 0.012, wire, 6))
    for k in range(48):
        a = (k + 0.5) * math.tau / 48
        parts.append(from_bmesh("bead", lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=0.026), mat("Paint", ("E11D48", "F4B740", "0F766E", "1D4ED8")[k % 4]), at=(math.cos(a), 0, math.sin(a)), smooth=True))
    join("Ring", parts, (0, 0, 0))


# ---- the welder's bench and the farm gate -----------------------------------------------------------------------------------
@model
def EuclidExamFarm():
    """Room: farm land near Vryburg with low hills. The road and the gate stand in front of it."""
    rnd = random.Random(71)
    join("Sky", [box("sky", (360, 0.1, 220), (0, 95, 40), mat("Flat", "DCEEF9"))])
    join("Land", [box("land", (300, 92, 0.3), (0, 47, -4.4), mat("Matte", "DCCB93"))])
    hills = []
    for outline, y, c in (([(-92, 0), (-60, 5), (-36, 3.6), (-12, 6.4), (14, 4.2), (40, 7), (66, 4), (92, 0)], 88, "B7C4C9"), ([(-84, 0), (-50, 2.6), (-20, 1.8), (10, 3.4), (44, 1.8), (84, 0)], 82, "A8B79A")):
        hill = side_profile("hill", outline, 3, mat("Matte", c), bevel=0.2)
        hill.location = (0, y, -4.5)
        hills.append(hill)
    join("Hills", hills)
    trees = []
    for x, y, s in ((-21, 38, 1.5), (-13, 52, 1.7), (9, 46, 1.6), (17, 34, 1.3), (27, 50, 1.8), (-30, 56, 1.8)):
        trees += [box("trunk", (0.24 * s, 0.24 * s, 1.7 * s), (x, y, -4.25 + 0.85 * s), mat("Matte", "7A5C3E")), exam_stone(x, y, -4.25 + 1.95 * s, 1.9 * s, 1.3 * s, 0.5 * s, mat("Matte", "7F9A4F"), 2)]
    join("Trees", trees)
    join("Fence", [box("pole", (0.16, 0.16, 1.5), (x, 22, -3.6), mat("Matte", "8B7355")) for x in range(-30, 31, 4)] + [box("wire", (64, 0.03, 0.04), (0, 22, z), mat("Metal", "9AA3AD")) for z in (-3.1, -3.5, -3.9)])


@model
def EuclidExamBench():
    """The top of a workbench, seen from above. It is just behind y = 0, and hides the farm. The tools lie outside -6.7 to 6.7 and -4.5 to 4.5."""
    join("Top", [box("board", (60, 0.2, 2.32), (0, 0.3, -21 + k * 2.4), mat("Matte", c)) for k, c in enumerate(["E4D3B5", "E9DABF", "E1CFAF", "E7D7BA"] * 5)] + [box("gap", (60, 0.1, 46), (0, 0.36, 0), mat("Matte", "BFA980"))])
    tools = [box("ruler", (0.7, 0.05, 7.4), (-8.0, 0.1, -0.3), mat("Metal", "D5DCE3"))] + [box("mark", (0.22 if k % 5 else 0.4, 0.02, 0.03), (-7.8 if k % 5 else -7.86, 0.07, -3.8 + k * 0.36), mat("Matte", "334155")) for k in range(20)]
    tools += [box("handle", (0.42, 0.3, 3.0), (8.2, 0.1, -1.6), mat("Matte", "B4532A"), 0.08), box("head", (1.9, 0.5, 0.8), (8.2, 0.05, 0.3), mat("Metal", "7B8794"), 0.06)]
    join("Tools", tools)


def exam_rod(name, radius, seg, m):
    """A round rod from the origin to (1, 0, 0)."""
    def build(bm):
        ring = [(radius * math.cos(2 * math.pi * i / seg), radius * math.sin(2 * math.pi * i / seg)) for i in range(seg)]
        ends = [[bm.verts.new((x, y, z)) for y, z in ring] for x in (0, 1)]
        for i in range(seg):
            bm.faces.new([ends[0][i], ends[1][i], ends[1][(i + 1) % seg], ends[0][(i + 1) % seg]])
        for end in ends:
            bm.faces.new(end)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return from_bmesh(name, build, m, smooth=True)


@model
def EuclidExamPipe():
    """A steel pipe from the origin to (1, 0, 0). Stretch the part Pipe along x."""
    join("Pipe", [exam_rod("pipe", 0.12, 14, mat("Metal", "8FA1B3"))], (0, 0, 0))


@model
def EuclidExamCable():
    """A steel cable from the origin to (1, 0, 0). Stretch the part Cable along x."""
    join("Cable", [exam_rod("cable", 0.05, 8, mat("Metal", "5B6673"))], (0, 0, 0))


@model
def EuclidExamGatePost():
    """The post of a gate. The part Post is 1 high and stands at the origin: stretch it. The part Cap lies on top of it."""
    join("Post", [tube("post", 0.24, 1, (0, 0.62, 0.5), mat("Paint", "6B7C8D"), axis="Z", seg=20)], (0, 0, 0))
    join("Cap", [tube("cap", 0.3, 0.14, (0, 0.62, 0), mat("Paint", "44525F"), axis="Z", seg=20)], (0, 0, 0))


# ---- the round dam ----------------------------------------------------------------------------------------------------------
@model
def EuclidExamPark():
    """Room: a park from above. The ground is at z = 0, and the middle is empty from -7.4 to 7.4 and from -4.9 to 4.9."""
    rnd = random.Random(83)
    join("Grass", [box("grass", (150, 120, 0.2), (0, 0, -0.2), mat("Matte", "BFD79A"))] + [box("mown", (1.5, 120, 0.02), (x, 0, -0.095), mat("Matte", "C8DEA5")) for x in range(-36, 37, 3)])
    trees = []
    for x, y, r in [(rnd.uniform(-22, 22), s * rnd.uniform(6.2, 15), rnd.uniform(0.5, 0.95)) for s in (-1, 1) for _ in range(16)] + [(s * rnd.uniform(8.6, 20), rnd.uniform(-5, 5), rnd.uniform(0.5, 0.9)) for s in (-1, 1) for _ in range(8)]:
        trees.append(exam_stone(x, y, 0.3, r, r, 0.5 * r, mat("Matte", rnd.choice(("6E9A4C", "7DA857", "5F8A42"))), 2))
    join("Trees", trees)


# ---- the round bead hanging ---------------------------------------------------------------------------------------------------
@model
def EuclidExamBeadWall():
    """Room: a round cloth on a wall, with radius 3.5 and its middle at (0 ; 0.75). A wooden bar touches it at (0 ; -2.75), and strings of beads hang from the bar."""
    join("Wall", [box("wall", (90, 0.4, 60), (0, 1.0, 0), mat("Matte", "F4E6D2"))])
    paint = []
    for s in (-1, 1):
        for k in range(12):
            z = -13.75 + 2.5 * k
            for size, y, c in ((1.15, 0.77, "1E293B"), (0.9, 0.75, ("1D4ED8", "DC2626", "F4B740", "047857")[k % 4]), (0.42, 0.73, "F8FAFC")):
                piece = side_profile("step", [(-size, 0), (0, -size), (size, 0), (0, size)], 0.03, mat("Matte", c), bevel=0.0)
                piece.location = (s * 9.4, y, z)
                paint.append(piece)
    join("Paint", paint)
    join("Cloth", [tube("edge", 3.56, 0.1, (0, 0.24, 0.75), mat("Matte", "B4532A"), axis="Y", seg=96), tube("cloth", 3.48, 0.1, (0, 0.2, 0.75), mat("Matte", "FFFBF0"), axis="Y", seg=96)])
    join("Cord", [pipe("cord", [(-1.1, 0.3, 4.1), (0, 0.3, 5.4), (1.1, 0.3, 4.1)], 0.045, mat("Matte", "7C5A3A"), 8), tube("nail", 0.12, 0.7, (0, 0.5, 5.42), STEEL, axis="Y", seg=16)])
    join("Bar", [pipe("bar", [(-5.5, 0.2, -2.88), (5.5, 0.2, -2.88)], 0.13, mat("Matte", "C08A55"), 16)] + [pipe("end", [(x - 0.1, 0.2, -2.88), (x + 0.1, 0.2, -2.88)], 0.2, mat("Matte", "8A5A2B"), 16) for x in (-5.55, 5.55)])
    beads = []
    for i in range(-13, 14):
        x, count = 0.4 * i, 5 - abs((i + 13) % 6 - 3)
        beads.append(tube("string", 0.018, 0.2 * count + 0.1, (x, 0.2, -3.0 - 0.1 * count), mat("Matte", "7C5A3A"), axis="Z", seg=6))
        for k in range(count):
            beads.append(tube("bead", 0.085, 0.15, (x, 0.2, -3.13 - 0.2 * k), mat("Matte", ("1D4ED8", "F4B740", "DC2626", "F8FAFC", "047857")[k % 5]), axis="Z", seg=10))
    join("Beads", beads)


# ---- the round lodge ----------------------------------------------------------------------------------------------------------
@model
def EuclidExamMeadow():
    """Room: grass with sandstone and bushes, from above. The middle is empty from -6.9 to 6.9 and from -5 to 5."""
    rnd = random.Random(97)
    join("Grass", [box("grass", (150, 120, 0.2), (0, 0, -0.4), mat("Matte", "D3DDAA"))])
    rocks, bushes = [], []
    for k in range(44):
        s = rnd.choice((-1, 1))
        x, y = (rnd.uniform(-20, 20), s * rnd.uniform(6, 14)) if k % 2 else (s * rnd.uniform(8, 20), rnd.uniform(-6, 6))
        r = rnd.uniform(0.3, 0.8)
        if k % 3:
            bushes.append(exam_stone(x, y, -0.1, r, r, 0.4 * r, mat("Matte", rnd.choice(("8DAA5B", "7C9C4E", "9DB56B"))), 2))
        else:
            rocks.append(exam_stone(x, y, -0.2, 1.3 * r, r, 0.4 * r, mat("Matte", rnd.choice(("E2C08D", "D6AF7A"))), 1))
    join("Rocks", rocks)
    join("Bushes", bushes)


@model
def EuclidExamLodge():
    """The floor and the wall of a round lodge, from above. The middle of the wall is a circle with radius 3.3 around the origin, and its top is at 0."""
    join("Floor", [tube("floor", 3.3, 0.1, (0, 0, -0.16), mat("Matte", "FFF6E3"), axis="Z", seg=96)], (0, 0, 0))
    join("Wall", [lathe("wall", [(3.2, -0.3), (3.4, -0.3), (3.4, -0.01), (3.2, -0.01), (3.2, -0.3)], mat("Matte", "C98F5A"), seg=96, smooth=False)], (0, 0, 0))
