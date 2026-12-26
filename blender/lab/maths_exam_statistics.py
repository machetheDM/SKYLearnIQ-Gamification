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
