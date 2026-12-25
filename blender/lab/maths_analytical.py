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


# ---- inclination-ramp: a truck with a boom, 1 unit is 1 m. The boom turns about the origin, 1.7 m above the road ----------
@model
def AnalyticalStreet():
    """Room: a street at the end of the day, in metres. The road is at z = -1.7, and a row of shops stands behind it."""
    rnd = random.Random(4)
    low = -1.7
    parts = [box("pavement", (90, 40, 0.2), (0, 18.6, low - 0.06), mat("Matte", "CDBFA9")), box("road", (90, 8, 0.2), (0, -1.2, low - 0.1), mat("Matte", "5B6470")), box("kerb", (90, 0.3, 0.16), (0, 2.85, low + 0.02), mat("Matte", "E2DACB")), box("near", (90, 30, 0.2), (0, -20.2, low - 0.08), mat("Matte", "B9AF8E"))]
    parts += [box("dash", (1.6, 0.14, 0.02), (x * 3.6, -1.4, low + 0.01), mat("Matte", "F3E9C6")) for x in range(-11, 12)]
    join("Ground", parts)
    shops, x = [], -24.0
    colours = ("E8B66B", "7FB7BE", "D98C6A", "E9D8A6", "9BB07A", "C98BA5", "89A6CF")
    awnings = ("DC2626", "2563EB", "047857", "B45309", "7C3AED")
    i = 0
    while x < 24:
        w, h = rnd.uniform(4.2, 6), rnd.uniform(3.4, 4.8)
        cx = x + w / 2
        shops += [box("wall", (w - 0.08, 5, h), (cx, 9.5, low + h / 2), mat("Matte", colours[i % 7])), box("top", (w + 0.04, 5.2, 0.22), (cx, 9.5, low + h), mat("Matte", "F1E9DA")), box("shade", (w * 0.8, 1.1, 0.1), (cx, 6.6, low + 2.5), mat("Matte", awnings[i % 5])),
                  box("door", (1.0, 0.06, 2.0), (cx - w * 0.24, 6.98, low + 1.0), mat("Matte", "4B3A2F")), box("pane", (w * 0.42, 0.06, 1.3), (cx + w * 0.16, 6.98, low + 1.35), mat("Matte", "F6E3A8")), box("sign", (w * 0.62, 0.06, 0.45), (cx, 6.97, low + h - 0.55), mat("Matte", "FFFFFF"))]
        x += w
        i += 1
    join("Shops", shops)
    trees = []
    for x in (-13.5, -4.6, 5.2, 14):
        trees += [tube("trunk", 0.12, 2.0, (x, 4.6, low + 1.0), mat("Matte", "6B4A2F"), seg=7), from_bmesh("leaf", lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=1.0), mat("Matte", "5F8A4A"), at=(x, 4.6, low + 2.6))]
    join("Trees", trees)
    join("Sky", [box("sky", (320, 0.1, 60), (0, 70, 58), mat("Flat", "BCD3EC")), box("mid", (320, 0.1, 16), (0, 69.9, 20), mat("Flat", "D9DDEA")), box("glow", (320, 0.1, 34), (0, 69.8, -4), mat("Flat", "F6DDC0"))])


@model
def AnalyticalTruck():
    """A small white truck of the municipality. The boom turns about the origin, on a post on the back of the truck."""
    white, yellow, dark = mat("Paint", "F8FAFC"), mat("Paint", "F59E0B"), mat("Matte", "2A3642")
    low = -1.7
    parts = [box("deck", (4.6, 1.5, 0.22), (0.1, 0.1, low + 0.72), white, 0.03), box("cab", (1.25, 1.5, 0.72), (-1.95, 0.1, low + 1.12), white, 0.1), box("glass", (0.8, 1.52, 0.3), (-1.98, 0.1, low + 1.22), dark, 0.03), box("nose", (0.5, 1.46, 0.4), (-2.6, 0.1, low + 0.8), white, 0.06),
             box("stripe", (3.1, 1.52, 0.09), (0.8, 0.1, low + 0.72), yellow), box("lamp", (0.4, 0.3, 0.1), (-1.9, 0.1, low + 1.52), yellow, 0.03), tube("post", 0.3, 0.75, (0, 0.1, low + 1.15), yellow, seg=18), box("yoke", (0.5, 0.6, 0.34), (0, 0.1, -0.1), yellow, 0.05)]
    for x in (-1.95, 0.9, 1.7):
        for y in (-0.62, 0.82):
            parts += [tube("tyre", 0.36, 0.26, (x, y, low + 0.36), RUBBER, axis="Y", seg=18), tube("rim", 0.18, 0.28, (x, y, low + 0.36), STEEL, axis="Y", seg=14)]
    for x in (-0.9, 2.3):
        parts += [box("leg", (0.12, 0.12, 0.62), (x, -0.86, low + 0.34), yellow), box("foot", (0.42, 0.3, 0.06), (x, -0.86, low + 0.04), dark)]
    join("Truck", parts)


@model
def AnalyticalBoom():
    """A boom of three parts that slide out of each other. It points along x and turns about the origin. Move the parts Mid and Tip along x."""
    yellow, grey, light = mat("Paint", "F59E0B"), mat("Paint", "94A3B8"), mat("Paint", "E2E8F0")
    join("Base", [box("base", (3.3, 0.34, 0.34), (1.45, 0.1, 0), yellow, 0.03), tube("pin", 0.24, 0.5, (0, 0.1, 0), DARK, axis="Y", seg=18)], (0, 0, 0))
    join("Mid", [box("mid", (3.2, 0.25, 0.25), (1.6, 0.1, 0), grey, 0.02)], (0, 0, 0))
    join("Tip", [box("tip", (3.1, 0.17, 0.17), (1.55, 0.1, 0), light, 0.02), tube("pin", 0.13, 0.28, (3.1, 0.1, 0), DARK, axis="Y", seg=14)], (0, 0, 0))


@model
def AnalyticalBasket():
    """A basket with a worker. It hangs from the origin, which is the end of the boom."""
    orange, skin, vest = mat("Paint", "F97316"), mat("Matte", "7A4A2E"), mat("Paint", "D9F03A")
    join("Basket", [box("floor", (0.9, 0.6, 0.06), (0, 0.32, -1.22), DARK), box("front", (0.9, 0.05, 0.5), (0, 0.03, -0.95), orange, 0.02), box("back", (0.9, 0.05, 0.5), (0, 0.61, -0.95), orange, 0.02), box("s1", (0.05, 0.6, 0.5), (-0.43, 0.32, -0.95), orange, 0.02), box("s2", (0.05, 0.6, 0.5), (0.43, 0.32, -0.95), orange, 0.02), box("arm", (0.08, 0.08, 0.75), (0, 0.06, -0.36), DARK)])
    join("Worker", [tube("body", 0.17, 0.5, (0.1, 0.34, -0.72), vest, seg=14), box("belt", (0.36, 0.36, 0.06), (0.1, 0.34, -0.72), mat("Paint", "F8FAFC"), 0.02), ball("head", 0.13, (0.1, 0.34, -0.36), skin), lathe("hat", [(0.19, -0.02), (0.15, 0.0), (0.14, 0.08), (0.08, 0.14), (0, 0.15)], mat("Paint", "2563EB"), at=(0.1, 0.34, -0.33), seg=16), pipe("hand", [(0.24, 0.34, -0.56), (0.32, 0.26, -0.36), (0.2, 0.2, -0.1)], 0.05, vest, 8)])


@model
def AnalyticalLamp():
    """A street light. The lamp is at the origin and the pole goes down behind it. Stretch the part Pole downwards: 1 is 1 m."""
    grey = mat("Paint", "475569")
    join("Head", [box("case", (0.62, 0.34, 0.1), (0, 0.12, 0.13), grey, 0.03), pipe("arm", bend([(0, 0.2, 0.16), (0, 0.9, 0.3), (0, 0.9, 0.0)], 0.2), 0.05, grey, 8)], (0, 0, 0))
    join("Glass", [box("glass", (0.5, 0.26, 0.08), (0, 0.12, 0.05), mat("Glow", "8B95A3"), 0.03)], (0, 0, 0))
    join("Pole", [tube("pole", 0.07, 1.0, (0, 0.9, -0.5), grey, seg=10)], (0, 0, 0))
    join("Foot", [tube("foot", 0.18, 0.3, (0, 0.9, 0.15), grey, seg=12)], (0, 0, 0))
