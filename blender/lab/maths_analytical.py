"""Models that only the Mathematics activities of the topic Analytical need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


def bush(x, y, r, m, z=0.6):
    """A small round tree, seen from above on a map."""
    return from_bmesh("tree", lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r), m, at=(x, y, r * z))


def home(x, y, w, d, h, roof, wall="F1E9DA"):
    """A small house with a pointed roof. Its front faces -y."""
    top = side_profile("roof", [(-w * 0.56, 0), (w * 0.56, 0), (0, h * 0.75)], d * 1.12, mat("Matte", roof), bevel=0.005)
    top.location = (x, y, h)
    return [box("walls", (w, d, h), (x, y, h / 2), mat("Matte", wall)), top, box("door", (w * 0.16, 0.012, h * 0.62), (x, y - d / 2, h * 0.31), mat("Matte", "6B4A2F"))]


# ---- town-map: 1 unit is 100 m -------------------------------------------------
@model
def AnalyticalTown():
    """Room: the ground of a small town as a map in 3D, 1 unit is 100 m. It is flat and pale from -9 to 9 and -6 to 7, so that points and lines stay clear."""
    rnd = random.Random(8)
    parts = [box("veld", (130, 130, 0.2), (0, 6, -0.17), mat("Matte", "C6C98B"))]
    greens = ("CBD9A4", "D3DDB0", "C3D39B", "DCE0B8", "E3DCC0")
    for i in range(-6, 6):
        for j in range(-5, 7):
            parts.append(box("plot", (1.9, 1.9, 0.03), (i * 2 + 1, j * 2 + 1, -0.05), mat("Matte", rnd.choice(greens))))
    join("Ground", parts)
    water = pipe("river", bend([(-26, 9.4, -0.07), (-14, 8.2, -0.07), (-6, 9.0, -0.07), (3, 8.1, -0.07), (11, 9.3, -0.07), (26, 8.6, -0.07)], 3, 8), 0.5, mat("Paint", "8CC4DE"), 10)
    water.scale = (1, 1, 0.12)
    join("River", [water])
    houses, trees = [], []
    roofs = ("B4553A", "9C6B4A", "7C8A97", "A8443A", "C08A4E")
    for x in (-15.5, -13.8, -12.2, 12.2, 13.8, 15.5):
        for y in range(-7, 8):
            if rnd.random() < 0.72:
                houses += home(x + rnd.uniform(-0.15, 0.15), y + rnd.uniform(-0.12, 0.12), rnd.uniform(0.6, 0.85), 0.5, 0.3, rnd.choice(roofs))
            else:
                trees.append(bush(x, y, rnd.uniform(0.2, 0.32), mat("Matte", "6B8F4B")))
    for _ in range(60):
        x, y = rnd.uniform(-22, 22), rnd.choice((rnd.uniform(10.2, 19), rnd.uniform(-13, -8)))
        trees.append(bush(x, y, rnd.uniform(0.18, 0.4), mat("Matte", rnd.choice(("6B8F4B", "5E7F3C", "7E9C56")))))
    join("Houses", houses)
    join("Trees", trees)
    hills = [lathe("hill", [(r, -0.2), (r * 0.72, r * 0.2), (r * 0.38, r * 0.34), (0, r * 0.4)], mat("Matte", c), at=(x, y, 0), seg=16) for x, y, r, c in ((-24, 30, 9, "A3AF7C"), (-9, 34, 8, "94A272"), (6, 32, 10, "A9B083"), (22, 31, 8, "98A575"))]
    join("Hills", hills)


@model
def AnalyticalHomes():
    """Three small houses and two trees, about 1.4 units wide."""
    join("Homes", home(-0.42, 0.12, 0.46, 0.34, 0.22, "B4553A") + home(0.2, -0.2, 0.44, 0.32, 0.22, "7C8A97", "EADFCB") + home(0.42, 0.34, 0.42, 0.32, 0.22, "C08A4E")
         + [bush(-0.28, -0.32, 0.12, mat("Matte", "6B8F4B")), bush(-0.02, 0.38, 0.1, mat("Matte", "5E7F3C"))])


@model
def AnalyticalSchool():
    """A school with two wings and a flag. The point on the map is in front of it, at the origin."""
    red, wall = "B4553A", "F6EBD3"
    parts = home(-0.36, 0.42, 0.62, 0.4, 0.3, red, wall) + home(0.36, 0.42, 0.62, 0.4, 0.3, red, wall)
    parts += [box("hall", (0.3, 0.46, 0.42), (0, 0.42, 0.21), mat("Matte", "E9D3A6")), box("lid", (0.36, 0.52, 0.05), (0, 0.42, 0.44), mat("Matte", "8F3F2C"))]
    parts += [box("window", (0.09, 0.012, 0.1), (x, 0.215, 0.18), mat("Matte", "4B6E8A")) for x in (-0.58, -0.22, 0.22, 0.58)]
    parts += [tube("pole", 0.012, 0.8, (0.78, 0.3, 0.4), mat("Paint", "F8FAFC"), seg=6), box("flag", (0.26, 0.01, 0.16), (0.92, 0.3, 0.7), mat("Paint", "2563EB"))]
    join("School", parts)


@model
def AnalyticalClinic():
    """A clinic: a white building with a green cross on its flat roof."""
    white, green = mat("Paint", "F8FAFC"), mat("Paint", "059669")
    join("Clinic", [box("walls", (0.95, 0.5, 0.36), (0, 0.46, 0.18), white, 0.01), box("roof", (1.02, 0.58, 0.05), (0, 0.46, 0.38), mat("Matte", "D6E4EA")), box("a", (0.34, 0.11, 0.03), (0, 0.46, 0.42), green), box("b", (0.11, 0.34, 0.03), (0, 0.46, 0.42), green),
                    box("door", (0.16, 0.012, 0.24), (0, 0.205, 0.12), mat("Matte", "4B6E8A")), box("band", (0.96, 0.012, 0.05), (0, 0.206, 0.3), green), *[box("window", (0.14, 0.012, 0.11), (s * 0.3, 0.205, 0.17), mat("Matte", "4B6E8A")) for s in (-1, 1)]])


@model
def AnalyticalMarket():
    """A market with four stalls under coloured roofs."""
    parts = []
    for i, (x, y, c) in enumerate(((-0.38, 0.3, "DC2626"), (0.12, 0.3, "F59E0B"), (-0.14, 0.7, "2563EB"), (0.4, 0.68, "10B981"))):
        top = side_profile("cover", [(-0.24, 0), (0.24, 0), (0, 0.12)], 0.36, mat("Paint", c), bevel=0.004)
        top.location = (x, y, 0.3)
        parts += [top, box("table", (0.38, 0.22, 0.03), (x, y, 0.15), WOOD)] + [tube("leg", 0.012, 0.3, (x + a * 0.2, y + b * 0.14, 0.15), mat("Matte", "E5E7EB"), seg=5) for a in (-1, 1) for b in (-1, 1)]
        parts += [ball("fruit", 0.035, (x + d, y - 0.03, 0.19), mat("Paint", ("F59E0B", "DC2626", "84CC16")[(i + k) % 3])) for k, d in enumerate((-0.11, 0, 0.11))]
    join("Market", parts)


@model
def AnalyticalTank():
    """A green water tank on a stand, with a pump."""
    green = mat("Paint", "3F7D58")
    join("Tank", [tube("tank", 0.27, 0.44, (0, 0.42, 0.44), green, seg=20), lathe("lid", [(0.27, 0), (0.14, 0.09), (0, 0.11)], green, at=(0, 0.42, 0.66), seg=20), box("deck", (0.62, 0.62, 0.04), (0, 0.42, 0.2), WOOD)] + [box("leg", (0.05, 0.05, 0.2), (a * 0.26, 0.42 + b * 0.26, 0.1), mat("Matte", "8A6A45")) for a in (-1, 1) for b in (-1, 1)] + [box("pump", (0.16, 0.12, 0.12), (0.42, 0.22, 0.06), mat("Paint", "2563EB"))])


@model
def AnalyticalTap():
    """A tap with a stone basin. The part Water shows when the pipe is right."""
    stone, metal = mat("Matte", "CFC8BA"), mat("Metal", "C9CED6")
    join("Basin", [tube("basin", 0.26, 0.1, (0, 0.34, 0.05), stone, seg=20), box("post", (0.08, 0.08, 0.46), (0, 0.6, 0.23), mat("Matte", "8A6A45")), pipe("spout", bend([(0, 0.6, 0.4), (0, 0.36, 0.42), (0, 0.36, 0.32)], 0.05), 0.022, metal, 8), box("handle", (0.14, 0.03, 0.03), (0, 0.46, 0.47), mat("Paint", "2563EB"))])
    join("Water", [tube("pool", 0.21, 0.02, (0, 0.34, 0.105), mat("Paint", "6FB7DD"), seg=20), tube("stream", 0.02, 0.22, (0, 0.36, 0.21), mat("Paint", "9CD3F0"), seg=8)])


@model
def AnalyticalRank():
    """A taxi rank: a shelter with a bench, and a white minibus in the part Taxi."""
    blue, pole = mat("Paint", "2563EB"), mat("Matte", "334155")
    join("Shelter", [box("roof", (0.8, 0.34, 0.04), (0, 0.62, 0.46), blue), box("back", (0.76, 0.02, 0.26), (0, 0.76, 0.24), mat("Matte", "D6E4EA")), box("bench", (0.6, 0.12, 0.03), (0, 0.68, 0.15), WOOD)] + [tube("pole", 0.015, 0.46, (a * 0.37, y, 0.23), pole, seg=6) for a in (-1, 1) for y in (0.48, 0.77)])
    white, dark = mat("Paint", "F8FAFC"), mat("Matte", "2A3642")
    join("Taxi", [box("body", (0.56, 0.24, 0.2), (0.05, 0.3, 0.17), white, 0.03), box("glass", (0.44, 0.245, 0.07), (0.08, 0.3, 0.21), dark), box("stripe", (0.565, 0.246, 0.025), (0.05, 0.3, 0.13), mat("Paint", "FACC15"))] + [tube("wheel", 0.05, 0.03, (0.05 + a * 0.17, 0.3 + b * 0.12, 0.05), RUBBER, axis="Y", seg=12) for a in (-1, 1) for b in (-1, 1)], (0, 0, 0))
