"""Models that only the Mathematics exam problems of the topic Analytical need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


@model
def AnalyticalLand():
    """Room: farm land seen from above, 1 unit is 1 km. The land is flat at z = -0.03 from -14 to 14 and -12 to 14, with fields and hills around it."""
    rnd = random.Random(5)
    veld, colours = mat("Matte", "B9BE7C"), ("A7B46A", "C9C184", "9DAE68", "D2C78E", "AEBB74", "BFB573")
    parts, x = [box("veld", (120, 120, 0.2), (0, 4, -0.16), veld)], -21.0
    while x < 21:
        w, y = rnd.uniform(2.6, 4.4), -17.0
        while y < 22:
            h = rnd.uniform(2.2, 4.6)
            parts.append(box("field", (w - 0.12, h - 0.12, 0.03), (x + w / 2, y + h / 2, -0.055), mat("Matte", rnd.choice(colours))))
            y += h
        x += w
    join("Ground", parts)
    trees = []
    for _ in range(70):
        x, y = rnd.uniform(-20, 20), rnd.uniform(-15, 20)
        r = rnd.uniform(0.09, 0.17)
        trees.append(from_bmesh("tree", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r), mat("Matte", rnd.choice(("5E7F3C", "6B8A45", "4F7037"))), at=(x, y, r * 0.6)))
    join("Trees", trees)
    hills = []
    for i in range(26):
        a = math.radians(-20 + i * 9)
        d, r = rnd.uniform(27, 34), rnd.uniform(4, 8)
        hills.append(lathe("hill", [(r, -0.2), (r * 0.72, r * 0.2), (r * 0.38, r * 0.36), (0, r * 0.42)], mat("Matte", rnd.choice(("9AA873", "A6AC78", "8F9F70"))), at=(d * math.cos(a), 4 + d * math.sin(a), 0), seg=14))
    join("Hills", hills)


@model
def AnalyticalMast():
    """A red and white radio mast. It stands at the origin and is 3 units high, much larger than it would be on the map."""
    red, white = mat("Paint", "DC2626"), mat("Paint", "F8FAFC")
    parts, levels = [box("foot", (0.62, 0.62, 0.06), (0, 0, 0.0), mat("Matte", "C5C9CE"), 0.01)], 7
    def corner(k, z):
        r = 0.24 * (1 - z / 3.3)
        return (r * (1, 1, -1, -1)[k % 4], r * (1, -1, -1, 1)[k % 4], z)
    for i in range(levels):
        z0, z1, m = 0.03 + i * 0.37, 0.03 + (i + 1) * 0.37, red if i % 2 == 0 else white
        for k in range(4):
            parts += [pipe("leg", [corner(k, z0), corner(k, z1)], 0.022, m, 6), pipe("brace", [corner(k, z0), corner(k + 1, z1)], 0.012, m, 5), pipe("ring", [corner(k, z1), corner(k + 1, z1)], 0.012, m, 5)]
    parts += [tube("tip", 0.02, 0.4, (0, 0, 2.82), white, seg=8), lathe("dish", [(0, 0), (0.12, 0.03), (0.17, 0.09), (0.12, 0.05), (0, 0.02)], white, at=(0.0, -0.12, 2.2), seg=18), ball("light", 0.05, (0, 0, 3.04), mat("Glow", "EF4444"))]
    join("Mast", parts)
    anchor("Top", 0, 0, 3.04)


@model
def AnalyticalFarm():
    """A small farmhouse with a red roof and a water tank, drawn larger than it is."""
    roof = side_profile("roof", [(-0.42, 0.34), (0.42, 0.34), (0, 0.62)], 0.62, mat("Matte", "B45339"), bevel=0.01)
    join("House", [box("walls", (0.72, 0.5, 0.36), (0, 0, 0.17), mat("Matte", "F1E9DA"), 0.01), roof, box("door", (0.12, 0.02, 0.22), (0, -0.255, 0.11), mat("Matte", "6B4A2F")), *[box("window", (0.13, 0.02, 0.11), (s * 0.21, -0.255, 0.2), mat("Matte", "4B6E8A")) for s in (-1, 1)], tube("tank", 0.13, 0.34, (0.56, 0.1, 0.17), mat("Paint", "3F7D58"), seg=14)])


@model
def AnalyticalGate():
    """A white farm gate between two posts. Its middle is the origin and it lies along x, 0.6 units wide."""
    white, wood = mat("Paint", "F8FAFC"), mat("Matte", "7A5230")
    join("Gate", [tube("post", 0.06, 0.62, (s * 0.3, 0, 0.27), wood, seg=10) for s in (-1, 1)] + [box("bar", (0.54, 0.03, 0.05), (0, 0, z), white) for z in (0.12, 0.25, 0.38)]
         + [pipe("brace", [(-0.26, -0.02, 0.1), (0.26, -0.02, 0.4)], 0.018, white, 6)] + [box("side", (0.035, 0.035, 0.33), (s * 0.25, 0, 0.25), white) for s in (-1, 1)])
