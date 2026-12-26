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
