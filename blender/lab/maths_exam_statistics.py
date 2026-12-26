"""Models that only the Mathematics exam problems of the topic Statistics need. See docs/maths-authoring.md."""
from .kit import *  # noqa: F401,F403


# ---- candles that burned for different times. The candles stand behind the plane on a long table, and are the points of the scatter plot
@model
def StatisticsExamHall():
    """Room: a school hall with its floor at z = 0. A long table with a light cloth has its top at z = 9 and its front at y = 0.05. A white board stands behind it."""
    frame, floor = mat("Matte", "7A5236"), mat("Matte", "B98F66")
    join("Ground", [box("floor", (300, 160, 0.2), (0, 30, -0.1), floor)] + [box("line", (300, 0.12, 0.02), (0, -40 + k * 6, 0.012), mat("Matte", "A57D56")) for k in range(22)])
    join("Table", [box("cloth", (31, 3.4, 8.6), (0, 1.76, 4.7), mat("Flat", "F4F1EA"), 0.06), box("hem", (31.1, 0.06, 0.35), (0, 0.05, 1.0), mat("Paint", "0F766E")), box("top", (31.4, 3.5, 0.14), (0, 1.8, 8.93), mat("Matte", "E3D8C3"), 0.03)])
    join("Board", [box("panel", (30, 0.3, 19.6), (0, 3.7, 18.6), mat("Flat", "FBFCFE")), box("top", (31, 0.5, 0.5), (0, 3.6, 28.6), frame, 0.04)] + [box("side", (0.5, 0.5, 20), (s * 15.2, 3.6, 18.7), frame, 0.04) for s in (-1, 1)])
    wall, rail, glass, cloth = mat("Matte", "E4DCC8"), mat("Matte", "7FA39A"), mat("Matte", "31435C"), mat("Matte", "9A3B3B")
    parts = [box("wall", (300, 1, 90), (0, 40, 45), wall), box("rail", (300, 1.1, 14), (0, 39.9, 7), rail), box("ledge", (300, 1.4, 0.8), (0, 39.8, 14.2), frame)]
    for x in (-62, -34, 34, 62):       # it is evening, and the windows are dark
        parts += [box("window", (13, 0.3, 24), (x, 39.4, 34), glass), box("bar", (0.6, 0.5, 24), (x, 39.2, 34), WHITE), box("bar", (13, 0.5, 0.6), (x, 39.2, 34), WHITE), box("sill", (15, 1.4, 0.8), (x, 39, 21.6), WHITE)]
        parts += [box("curtain", (3.2, 0.8, 28), (x + s * 8, 38.8, 33), cloth, 0.2) for s in (-1, 1)] + [box("rod", (21, 0.5, 0.5), (x, 38.7, 47.4), frame)]
    join("Wall", parts)
    chairs = []
    for i, x in enumerate((-46, -37, -28, 28, 37, 46)):
        c = mat("Paint", ("2563EB", "F59E0B")[i % 2])
        chairs += [box("seat", (5, 4.6, 0.4), (x, 22, 5.2), c, 0.1), box("back", (5, 0.4, 4), (x, 24.2, 8.6), c, 0.1)] + [tube("leg", 0.16, 5.2, (x + a * 2.2, 22 + b * 2, 2.6), STEEL, seg=8) for a in (-1, 1) for b in (-1, 1)]
    join("Chairs", chairs)


@model
def StatisticsExamCandle():
    """A candle on a small dish. The part Wax is 1 high: stretch it upwards. Move the part Wick to the top. The part Flame is on the wick."""
    join("Dish", [lathe("dish", [(0, 0), (0.36, 0), (0.42, 0.1), (0.38, 0.1), (0.34, 0.04), (0, 0.04)], mat("Metal", "C9A54A"), seg=20)], (0, 0, 0))
    join("Wax", [tube("wax", 0.27, 1, (0, 0, 0.5), mat("Matte", "F2E3BC"), seg=18)], (0, 0, 0))
    join("Wick", [tube("pool", 0.2, 0.02, (0, 0, 0.0), mat("Matte", "D8BE84"), seg=16), pipe("wick", [(0, 0, 0), (0.01, 0, 0.16), (0.06, 0, 0.27)], 0.03, BLACK, 6)], (0, 0, 0))
    join("Flame", [lathe("flame", [(0, 0.1), (0.11, 0.24), (0.13, 0.38), (0.07, 0.62), (0, 0.86)], mat("Glow", "FFC24A"), seg=14)], (0, 0, 0))


def round_ball(name, r, at, m, cuts=1):
    """A ball with few faces."""
    return from_bmesh(name, lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=cuts, radius=r), m, at=at, smooth=True)


# ---- a packhouse. The stacks of trays stand behind the plane on a low platform
@model
def StatisticsExamPackhouse():
    """Room: a packhouse with its floor at z = 0. A long platform with a light front has its top at z = 6 and its front at y = 0.05. A white board stands behind it."""
    steel, orange = mat("Metal", "9AA3AE"), mat("Paint", "E4572E")
    join("Ground", [box("floor", (300, 160, 0.2), (0, 30, -0.1), mat("Matte", "B7B3AA"))] + [box("lane", (300, 0.5, 0.02), (0, y, 0.012), YELLOW) for y in (-6, 14)])
    join("Platform", [box("front", (29, 4.4, 5.8), (0, 2.26, 2.96), mat("Flat", "F4F1EA"), 0.05), box("top", (29.3, 4.5, 0.14), (0, 2.3, 5.93), mat("Matte", "D9C7A3"), 0.03), box("band", (29.1, 0.06, 0.4), (0, 0.05, 0.9), orange)])
    join("Board", [box("panel", (28, 0.3, 19.4), (0, 4.8, 15.6), mat("Flat", "FBFCFE")), box("top", (29, 0.5, 0.5), (0, 4.7, 25.5), steel, 0.04)] + [box("side", (0.5, 0.5, 20), (s * 14.2, 4.7, 15.7), steel, 0.04) for s in (-1, 1)])
    wall = [box("wall", (300, 1, 90), (0, 40, 45), mat("Matte", "D5DDDA")), box("base", (300, 1.1, 9), (0, 39.9, 4.5), mat("Matte", "7C8F8A"))] + [box("rib", (0.7, 0.5, 80), (k * 7.5 - 146, 39.4, 49), mat("Matte", "C3CDCA")) for k in range(40)]
    for x in (-46, 46):       # open doors, with the orchard outside
        wall += [box("sky", (24, 0.3, 30), (x, 39.0, 15), mat("Flat", "CBE7F5")), box("grass", (24, 0.3, 7), (x, 38.8, 3.5), mat("Matte", "86AE5C")), box("head", (27, 1.2, 1.6), (x, 38.6, 30.8), orange)] + [box("post", (1.4, 1.2, 31), (x + s * 12.7, 38.6, 15.5), orange) for s in (-1, 1)]
        wall += [round_ball("tree", 3.4, (x + d, 38.6, 9), mat("Matte", c), 2) for d, c in ((-7.5, "4E7F3A"), (0, "44743A"), (7.5, "5C8C3F"))]
    join("Wall", wall)
    skin, crates = (mat("Matte", "3F6B2F"), mat("Matte", "557F38"), mat("Matte", "2F4F2A")), []
    for x, y in ((-24, 9), (24, 9), (-33, 16), (33, 16)):
        crates += [box("crate", (7, 5.6, 0.3), (x, y, 0.6), WOOD)] + [box("slat", (7, 0.25, 1.1), (x, y + s * 2.8, 1.4 + 1.5 * k), WOOD, 0.03) for s in (-1, 1) for k in range(3)] + [box("slat", (0.25, 5.6, 1.1), (x + s * 3.4, y, 1.4 + 1.5 * k), WOOD, 0.03) for s in (-1, 1) for k in range(3)]
        for i in range(24):
            o = round_ball("avocado", 0.75, (0, 0, 0), skin[i % 3])
            o.data.transform(Matrix.Diagonal((1.25, 0.95, 0.9, 1)))
            o.rotation_euler, o.location = (0, 0, i * 1.3), (x - 2.6 + (i % 5) * 1.3, y - 2 + (i // 5) * 1.0, 4.9 + 0.35 * math.sin(i * 2.1))
            crates.append(o)
    join("Crates", crates)


# ---- a sports field with two sand pits for the long jump. The ruler is at y = 0, and a jump of 300 cm ends at x = 0.06
@model
def StatisticsExamField():
    """Room: a sports field with grass at z = 0. 100 cm of a jump are 6 units along x. Two sand pits reach from 150 cm to 470 cm: y = 0 to 5.6 and y = 6.2 to 10.2. The take-off boards are on the left."""
    def at(cm):
        return (cm - 299) * 0.06
    left, right, kerb = at(150), at(470), mat("Matte", "F5F1E6")
    middle, wide = (left + right) / 2, right - left
    join("Ground", [box("grass", (300, 200, 0.2), (0, 40, -0.12), mat("Matte", "7FA650"))] + [box("stripe", (10, 200, 0.02), (k * 20 - 90, 40, -0.012), mat("Matte", "88AF58")) for k in range(10)])
    parts, track = [], mat("Matte", "B4583A")
    for y0, y1 in ((0, 5.6), (6.2, 10.2)):
        y, deep = (y0 + y1) / 2, y1 - y0
        parts += [box("sand", (wide, deep, 0.06), (middle, y, 0.0), mat("Matte", "EBD9AE"))]
        parts += [box("kerb", (wide + 0.6, 0.3, 0.16), (middle, k, 0.04), kerb, 0.04) for k in (y0 - 0.15, y1 + 0.15)] + [box("kerb", (0.3, deep, 0.16), (k, y, 0.04), kerb, 0.04) for k in (left - 0.15, right + 0.15)]
        parts += [box("track", (40, 2.6, 0.05), (at(0) - 20, y, 0.0), track), box("board", (1.2, 2.6, 0.08), (at(0) - 0.6, y, 0.01), WHITE)] + [box("lane", (40, 0.1, 0.06), (at(0) - 20, y + s * 1.25, 0.005), WHITE) for s in (-1, 1)]
    join("Pits", parts)
    trees = []
    for i, (x, y) in enumerate(((-34, 24), (-22, 27), (-9, 25), (4, 28), (17, 25), (30, 27), (42, 24))):
        trees += [tube("trunk", 0.45, 4, (x, y, 2), mat("Matte", "6B4A32"), seg=8), round_ball("crown", 3.6, (x, y, 6.2), mat("Matte", ("4E7F3A", "5C8C3F", "44743A")[i % 3]), 2)]
    join("Trees", trees)
    rake = [pipe("handle", [(right + 1.6, 1.2, 0.12), (right + 1.6, 7.6, 0.12)], 0.09, WOOD, 8), box("head", (1.9, 0.22, 0.16), (right + 1.6, 1.1, 0.1), STEEL)]
    join("Rake", rake)


@model
def StatisticsExamFlag():
    """A small flag beside two footprints in the sand. The jump is measured to x = 0. The part Cloth can have another colour."""
    prints, dark = [], mat("Matte", "C2A873")
    for s in (-1, 1):
        for x, a, b in ((0.1, 0.1, 0.08), (0.31, 0.13, 0.095)):
            prints.append(tube("print", 1, 0.02, (0, 0, 0), dark, seg=12))
            prints[-1].data.transform(Matrix.Translation((x, s * 0.12 - 0.24, 0.045)) @ Matrix.Diagonal((a, b, 1, 1)))
    join("Prints", prints)
    join("Pole", [tube("pole", 0.035, 1.2, (0, 0, 0.6), mat("Matte", "475569"), seg=8)])

    def cloth(bm):
        v = [bm.verts.new(p) for p in ((0, -0.02, 1.2), (0.52, -0.02, 1.0), (0, -0.02, 0.78), (0, 0.02, 1.2), (0.52, 0.02, 1.0), (0, 0.02, 0.78))]
        for f in ((0, 2, 1), (3, 4, 5), (0, 1, 4, 3), (1, 2, 5, 4), (2, 0, 3, 5)):
            bm.faces.new([v[i] for i in f])
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    join("Cloth", [from_bmesh("cloth", cloth, mat("Flat", "EA580C"))])


# ---- a school nursery with pots of spekboom. The soil in the pots is the line where the height is 0
@model
def StatisticsExamNursery():
    """Room: a nursery under shade net with its floor at z = 0. A long bench has its top at z = 7.1 and its front at y = -0.9. A white board stands behind it, from z = 7.4 to z = 19.4."""
    post, net = mat("Matte", "8A6B4A"), mat("Matte", "5F7F63")
    join("Ground", [box("floor", (300, 160, 0.2), (0, 30, -0.1), mat("Matte", "C9B08A"))] + [box("path", (300, 8, 0.02), (0, -8, 0.012), mat("Matte", "BDA27A"))])
    join("Bench", [box("top", (27, 3.6, 0.3), (0, 0.9, 6.95), WOOD, 0.05), box("front", (27, 0.12, 1.1), (0, -0.86, 6.3), mat("Matte", "A47A4B"), 0.03)] + [box("leg", (0.5, 0.5, 6.8), (x, y, 3.4), post) for x in (-12.6, -4.2, 4.2, 12.6) for y in (-0.5, 2.3)])
    join("Board", [box("panel", (25.5, 0.2, 12), (-0.4, 2.2, 13.4), mat("Flat", "FBFCFE")), box("rim", (26.1, 0.3, 0.3), (-0.4, 2.2, 19.5), post, 0.04)] + [box("side", (0.3, 0.3, 12.3), (-0.4 + s * 12.9, 2.2, 13.4), post, 0.04) for s in (-1, 1)])
    wall = [box("net", (300, 0.6, 70), (0, 42, 35), net)] + [box("post", (0.9, 0.9, 70), (k * 20 - 150, 41.4, 35), post) for k in range(16)] + [box("beam", (300, 0.7, 0.9), (0, 41.3, z), post) for z in (14, 34, 54)]
    join("Wall", wall)
    rows, green = [], (mat("Matte", "6FA04A"), mat("Matte", "588A3C"), mat("Matte", "7FB05A"))
    for y in (22, 32):
        rows += [box("bed", (130, 5, 3), (0, y, 1.5), mat("Matte", "7A5236"))] + [round_ball("bush", 2 + 0.5 * math.sin(i * 2.4 + y), (i * 5.2 - 62, y, 4.2), green[(i + y) % 3], 2) for i in range(25)]
    join("Beds", rows)


@model
def StatisticsExamSpekboom():
    """A spekboom cutting in a pot. The soil is at z = 0. The part Stem is 1 high: stretch it. The parts Leaves0 to Leaves6 end at their own z = 0: Leaves0 belongs at the top of the plant, and the others below it."""
    leaf = (mat("Matte", "5E9C3E"), mat("Matte", "79B54E"))
    join("Pot", [lathe("pot", [(0, -1.5), (0.33, -1.5), (0.42, -0.28), (0.47, -0.28), (0.47, 0.06), (0.41, 0.06), (0.4, -0.02), (0, -0.02)], mat("Flat", "F6E9D2"), seg=18), tube("soil", 0.4, 0.04, (0, 0, 0), mat("Matte", "5A4030"), seg=16)])
    join("Stem", [tube("stem", 0.05, 1, (0, 0, 0.5), mat("Matte", "9B4A3A"), seg=8)], (0, 0, 0))
    for k in range(7):
        some = []
        for i in range(5 if k else 4):
            a, r = i * math.tau / (5 if k else 4) + k * 0.7, 0.29 if k else 0.17
            o = round_ball("leaf", 1, (0, 0, 0), leaf[(i + k) % 2])
            o.data.transform(Matrix.Translation((r * math.cos(a), r * math.sin(a), -0.13)) @ Matrix.Rotation(a, 4, "Z") @ Matrix.Diagonal((0.24, 0.2, 0.13, 1)))
            some.append(o)
        if not k:
            o = round_ball("tip", 1, (0, 0, 0), leaf[1])
            o.data.transform(Matrix.Translation((0, 0, -0.1)) @ Matrix.Diagonal((0.09, 0.09, 0.1, 1)))
            some.append(o)
        join(f"Leaves{k}", some, (0, 0, 0))


# ---- a block of 50 flats beside a white wall. The bottom of the lowest floor is the line where the frequency is 0, and one floor (5 flats) is 1 high
@model
def StatisticsExamFlats():
    """Room: a street with a low garden wall. Its top is at z = 2.6 and its front at y = 0.05. The flats stand on it from x = -10.2 to x = -5.2, with 10 floors of 1 from z = 2.6. The windows are dark, 0.62 wide and 0.6 high, with their glass at y = 0.5. A white wall stands to the right."""
    brick, slab, glass, frame = mat("Matte", "C98F6B"), mat("Matte", "E9DFCF"), mat("Matte", "26364F"), mat("Matte", "F1ECE2")
    join("Ground", [box("street", (300, 60, 0.2), (0, -14, -0.1), mat("Matte", "8D9299")), box("grass", (300, 160, 0.2), (0, 96, -0.1), mat("Matte", "86AE5C")), box("path", (300, 8, 0.1), (0, -3, 0.0), mat("Matte", "C9C3B6"))] + [box("line", (5, 0.4, 0.02), (k * 12 - 90, -16, 0.012), WHITE) for k in range(16)])
    join("Garden", [box("front", (22, 5.6, 2.5), (-0.4, 2.86, 1.25), mat("Flat", "F4F1EA"), 0.05), box("top", (22.3, 5.8, 0.14), (-0.4, 2.9, 2.53), mat("Matte", "CFC3AC"), 0.03)])
    join("Side", [box("wall", (13.8, 0.3, 12.2), (3.4, 5.0, 8.7), mat("Flat", "FBFCFE")), box("cap", (14.2, 0.6, 0.3), (3.4, 5.0, 14.9), brick, 0.04)])
    parts = [box("body", (5.3, 1.6, 10.3), (-7.7, 1.42, 7.75), brick), box("roof", (5.6, 1.9, 0.24), (-7.7, 1.4, 12.95), slab, 0.03)] + [box("slab", (5.36, 0.1, 0.09), (-7.7, 0.62, 2.6 + k), slab) for k in range(1, 11)]
    for floor in range(10):
        for k in range(5):
            parts += [box("frame", (0.76, 0.08, 0.74), (-9.7 + k, 0.6, 3.12 + floor), frame), box("glass", (0.62, 0.04, 0.6), (-9.7 + k, 0.54, 3.12 + floor), glass)]
    parts += [tube("tank", 0.62, 1.0, (-6.6, 1.5, 13.5), mat("Matte", "3F7F5F"), seg=18), pipe("aerial", [(-9.2, 1.4, 13), (-9.2, 1.4, 14.3)], 0.04, STEEL, 6)]
    join("Flats", parts)
    trees, purple = [], (mat("Matte", "8E6BBF"), mat("Matte", "7C5AAE"), mat("Matte", "9F7FCB"))
    for i, x in enumerate((-52, -40, -28, -17, 17, 29, 41, 53)):       # jacarandas
        y = 22 + 5 * (i % 2)
        trees += [tube("trunk", 0.5, 6, (x, y, 3), mat("Matte", "5E4634"), seg=8)] + [round_ball("crown", 3.7, (x + d, y, 7.6 + h), purple[(i + k) % 3], 2) for k, (d, h) in enumerate(((-2.4, 0), (2.4, 0.2), (0, 2)))]
    join("Trees", trees)


# ---- a stall with watermelons. The melons lie on the table, and the white board of the scatter plot stands behind them
@model
def StatisticsExamStall():
    """Room: a stall beside a road. The table has its top at z = 5 and reaches from y = -2.7 to y = 1.3. A white board stands on it at y = 0.6, from z = 5 to z = 19."""
    pole, cloth = mat("Matte", "7A5236"), mat("Flat", "F4F1EA")
    join("Ground", [box("sand", (300, 160, 0.2), (0, 20, -0.1), mat("Matte", "D9B98A")), box("road", (300, 9, 0.04), (0, 27, 0.0), mat("Matte", "7C8087"))] + [box("line", (5, 0.4, 0.02), (k * 12 - 138, 27, 0.03), WHITE) for k in range(24)])
    join("Table", [box("cloth", (28.4, 4, 4.8), (0, -0.7, 2.45), cloth, 0.05), box("top", (28.7, 4.1, 0.14), (0, -0.7, 4.93), mat("Matte", "C9A574"), 0.03), box("hem", (28.5, 0.06, 0.4), (0, -2.72, 0.9), mat("Paint", "DC4C3E"))])
    join("Board", [box("panel", (28, 0.2, 14), (0, 0.7, 12), mat("Flat", "FBFCFE")), box("top", (28.8, 0.4, 0.4), (0, 0.7, 19.1), pole, 0.04)] + [box("side", (0.4, 0.4, 19.2), (s * 14.2, 0.7, 9.6), pole, 0.04) for s in (-1, 1)])
    field = [box("field", (300, 40, 0.3), (0, 56, 0), mat("Matte", "7FA650"))] + [box("row", (300, 1.6, 0.5), (0, 40 + 5 * k, 0.2), mat("Matte", "5F8F3C")) for k in range(7)]
    join("Field", field)
    hills = [from_bmesh("hill", lambda bm, r=r: bmesh.ops.create_cone(bm, cap_ends=True, segments=20, radius1=r, radius2=r * 0.45, depth=h), mat("Matte", c), at=(x, 92, h / 2)) for x, r, h, c in ((-62, 40, 17, "A98F78"), (8, 46, 12, "B79E86"), (66, 38, 20, "9F8670"))]
    join("Hills", hills)
    trees = []
    for i, (x, y) in enumerate(((-31, 17), (30, 18), (-46, 36), (45, 37))):       # flat thorn trees
        trees += [tube("trunk", 0.4, 7, (x, y, 3.5), pole, seg=8)]
        for d, w, z in ((0, 4.6, 7.6), (-2.6, 3, 6.8), (2.7, 3.2, 7.0)):
            o = round_ball("crown", 1, (0, 0, 0), mat("Matte", ("5E8A3C", "6F9A48")[i % 2]), 2)
            o.data.transform(Matrix.Diagonal((w, w * 0.9, 1.1, 1)))
            o.location = (x + d, y, z)
            trees.append(o)
    join("Trees", trees)


@model
def StatisticsExamMelon():
    """A watermelon, 1 wide, that lies on z = 0. Scale it to its width."""
    def stripes(which):
        def build(bm):
            n, m = 32, 12
            turn = Matrix.Rotation(math.radians(74), 3, "Y") @ Matrix.Rotation(0.12, 3, "X")

            def at(i, k):
                a, b = math.tau * (i + 0.28 * math.sin(k * 2.2 + i)) / n, math.pi * k / m
                return turn @ Vector((0.5 * math.sin(b) * math.cos(a), 0.5 * math.sin(b) * math.sin(a), 0.5 * math.cos(b))) + Vector((0, 0, 0.5))
            for i in range(n):
                if (i % 4 == 0) == which:
                    rows = [(bm.verts.new(at(i, k)), bm.verts.new(at((i + 1) % n if i + 1 < n else 0, k))) for k in range(m + 1)]
                    for k in range(m):
                        bm.faces.new((rows[k][0], rows[k + 1][0], rows[k + 1][1], rows[k][1]))
            bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
        return build
    join("Melon", [from_bmesh("light", stripes(False), mat("Matte", "6DA544"), smooth=True), from_bmesh("dark", stripes(True), mat("Matte", "24592B"), smooth=True), pipe("stalk", [(0.47, 0, 0.63), (0.55, 0.01, 0.68), (0.58, 0.02, 0.74)], 0.022, mat("Matte", "8C8A45"), 6)], (0, 0, 0))
