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


# ---- shape-prover: a farm in the Karoo, 1 unit is 10 m ------------------------------------------------------------------
@model
def AnalyticalKaroo():
    """Room: dry Karoo veld as a map in 3D. It is flat and pale from -9 to 9 and -6 to 7. Flat-topped hills stand at the back."""
    rnd = random.Random(21)
    parts = [box("veld", (130, 130, 0.2), (0, 6, -0.17), mat("Matte", "E2CDA2"))]
    for _ in range(46):
        parts.append(tube("patch", rnd.uniform(0.6, 1.9), 0.02, (rnd.uniform(-17, 17), rnd.uniform(-11, 15), -0.063 + rnd.uniform(0, 0.012)), mat("Matte", rnd.choice(("E9D8B3", "DAC395", "D9CC9E", "E6D2A6"))), seg=14))
    parts.append(box("track", (60, 0.9, 0.02), (0, 9.6, -0.045), mat("Matte", "CDB384")))
    join("Ground", parts)
    shrubs = []
    for _ in range(90):
        x, y = rnd.uniform(-20, 20), rnd.uniform(-13, 17)
        near = abs(x) < 8.6 and -5.6 < y < 6.8
        shrubs.append(bush(x, y, rnd.uniform(0.05, 0.1) if near else rnd.uniform(0.12, 0.26), mat("Matte", rnd.choice(("9AA56B", "8A9860", "A9AE79"))), 0.4))
    join("Shrubs", shrubs)
    hills = [lathe("hill", [(r, -0.2), (r * 0.62, h * 0.62), (r * 0.5, h * 0.68), (r * 0.48, h), (0, h * 1.02)], mat("Matte", c), at=(x, y, 0), seg=18) for x, y, r, h, c in ((-22, 30, 9, 4, "B98F63"), (-6, 35, 7, 3, "C39A6C"), (10, 32, 10, 4.4, "B58A5E"), (27, 34, 8, 3.4, "C09468"))]
    join("Hills", hills)
    join("Dam", [tube("water", 1.25, 0.06, (-6.6, 8.2, 0.0), mat("Paint", "7DBAD6"), seg=28), lathe("wall", [(1.25, -0.06), (1.42, -0.06), (1.42, 0.16), (1.25, 0.16)], mat("Matte", "A79C88"), at=(-6.6, 8.2, 0), seg=28)])


@model
def AnalyticalPost():
    """A wooden corner post at the origin."""
    join("Post", [tube("post", 0.08, 0.52, (0, 0, 0.23), mat("Matte", "7A5230"), seg=10), tube("cap", 0.095, 0.05, (0, 0, 0.5), mat("Matte", "F1E9DA"), seg=10)])


@model
def AnalyticalFence():
    """A fence from the origin along x, 1 unit long. Stretch the part Rails along x."""
    wood = mat("Matte", "9A6B3F")
    join("Rails", [box("rail", (1, 0.045, 0.06), (0.5, 0, z), wood) for z in (0.14, 0.32)] + [box("stake", (0.02, 0.06, 0.42), (x, 0, 0.19), wood) for x in (0.25, 0.5, 0.75)], (0, 0, 0))


@model
def AnalyticalSheep():
    """A sheep that looks along x, much larger than on the map."""
    wool, face = mat("Matte", "F7F3E9"), mat("Matte", "3B322B")
    join("Sheep", [from_bmesh("body", lambda bm: (bmesh.ops.create_icosphere(bm, subdivisions=2, radius=0.15), bmesh.ops.scale(bm, vec=(1.35, 1, 0.95), verts=bm.verts)), wool, at=(0, 0, 0.2)), from_bmesh("head", lambda bm: (bmesh.ops.create_icosphere(bm, subdivisions=1, radius=0.075), bmesh.ops.scale(bm, vec=(1.3, 0.9, 1), verts=bm.verts)), face, at=(0.22, 0, 0.27))]
         + [tube("leg", 0.02, 0.12, (a * 0.11, b * 0.07, 0.06), face, seg=6) for a in (-1, 1) for b in (-1, 1)])


@model
def AnalyticalWindpump():
    """A windpump for water, 2 units high. Turn the part Wheel about z."""
    steel, blade = mat("Metal", "B8BFC8"), mat("Paint", "E5E9EE")
    legs = [pipe("leg", [(a * 0.34, b * 0.34, 0), (a * 0.05, b * 0.05, 1.8)], 0.025, steel, 6) for a in (-1, 1) for b in (-1, 1)]
    for z in (0.5, 1.0, 1.4):
        r = 0.34 - 0.29 * z / 1.8
        legs += [pipe("bar", [(a * r, b * r, z), (c * r, d * r, z)], 0.014, steel, 5) for a, b, c, d in ((1, 1, 1, -1), (1, -1, -1, -1), (-1, -1, -1, 1), (-1, 1, 1, 1))]
    join("Tower", legs + [box("tail", (0.03, 0.6, 0.22), (0, 0.5, 1.86), mat("Paint", "B4553A")), pipe("axle", [(0, -0.14, 1.86), (0, 0.3, 1.86)], 0.03, steel, 6)])
    def fan(bm):
        for i in range(12):
            a, b = i * math.tau / 12, i * math.tau / 12 + 0.36
            pts = [(r * math.cos(t), (0.03 if t == b else -0.03) - 0.14, 1.86 + r * math.sin(t)) for r, t in ((0.12, a), (0.5, a), (0.5, b), (0.12, b))]
            bm.faces.new([bm.verts.new(p) for p in pts])
            bm.faces.new([bm.verts.new((x, y + 0.012, z)) for x, y, z in reversed(pts)])
    join("Wheel", [from_bmesh("fan", fan, blade), tube("hub", 0.08, 0.08, (0, -0.14, 1.86), steel, axis="Y", seg=12)], (0, 0, 1.86))


# ---- circle-equation: a pivot that waters a round field, 1 unit is 100 m ---------------------------------------------------
@model
def AnalyticalFields():
    """Room: dry land next to a river, with round green fields that other pivots water. The middle is flat and bare from -9 to 9 and -6 to 7."""
    rnd = random.Random(31)
    parts = [box("veld", (130, 130, 0.2), (0, 6, -0.17), mat("Matte", "D9C39A"))]
    for i in range(-5, 5):
        parts.append(box("strip", (1.96, 13, 0.02), (i * 2 + 1, 0.5, -0.06), mat("Matte", ("E3D0AA", "DCC79F")[i % 2])))
    for x, y, r, c in ((-13.6, 2.4, 3.6, "7FA650"), (-14.0, -6.4, 3.8, "93B05E"), (13.4, -4.6, 3.6, "86AB52"), (13.8, 4.4, 3.7, "A3B866"), (-20.6, -1.4, 3.2, "A3B866"), (20.6, 0.4, 3.2, "7FA650"), (1.5, -11, 3.9, "8FAE5A"), (-6.6, -11.4, 3.2, "B9BE6E"), (9.4, -12, 3.4, "7FA650")):
        parts += [tube("field", r, 0.03, (x, y, -0.05), mat("Matte", c), seg=40)] + [lathe("ring", [(r * k, -0.03), (r * k + 0.05, -0.03)], mat("Matte", "C9D08C"), at=(x, y, 0.002), seg=40) for k in (0.35, 0.68)]
    join("Ground", parts)
    water = pipe("river", bend([(-30, 10.6, -0.07), (-15, 9.2, -0.07), (-5, 10.2, -0.07), (5, 9.1, -0.07), (14, 10.4, -0.07), (30, 9.4, -0.07)], 3, 8), 0.7, mat("Paint", "6FAFD0"), 10)
    water.scale = (1, 1, 0.12)
    join("River", [water])
    trees = [bush(x + rnd.uniform(-0.3, 0.3), 9.9 + rnd.choice((-1.35, 1.35)) + 0.5 * math.sin(x * 0.33) + rnd.uniform(-0.15, 0.25), rnd.uniform(0.16, 0.34), mat("Matte", rnd.choice(("6B8F4B", "5E7F3C", "7E9C56")))) for x in range(-24, 25)]
    join("Trees", trees)
    hills = [lathe("hill", [(r, -0.2), (r * 0.7, r * 0.18), (r * 0.36, r * 0.3), (0, r * 0.34)], mat("Matte", c), at=(x, y, 0), seg=16) for x, y, r, c in ((-23, 31, 9, "B3A877"), (-6, 35, 9, "A9A06F"), (11, 32, 9, "B8AC7C"), (27, 34, 9, "ADA473"))]
    join("Hills", hills)


@model
def AnalyticalPivot():
    """The tower in the middle of the field. The long arm turns about it."""
    steel = mat("Metal", "C9CED6")
    legs = [pipe("leg", [(a * 0.2, b * 0.2, 0), (a * 0.05, b * 0.05, 0.62)], 0.022, steel, 6) for a in (-1, 1) for b in (-1, 1)]
    join("Pivot", [tube("base", 0.32, 0.06, (0, 0, 0.02), mat("Matte", "BFB8AA"), seg=20), tube("pipe", 0.04, 0.66, (0, 0, 0.34), mat("Paint", "2563EB"), seg=10), ball("top", 0.08, (0, 0, 0.66), mat("Paint", "2563EB"))] + legs)


@model
def AnalyticalSpan():
    """One part of the arm, from the origin 1 unit along x, with wheels at the end. Stretch the part Truss along x."""
    steel, blue = mat("Metal", "D5DAE1"), mat("Paint", "2563EB")
    arch = [(i / 8, 0, 0.56 + 0.1 * math.sin(math.pi * i / 8)) for i in range(9)]
    parts = [pipe("pipe", arch, 0.028, steel, 6), pipe("wire", [(0, 0, 0.56), (0.25, 0, 0.44), (0.75, 0, 0.44), (1, 0, 0.56)], 0.01, steel, 5)]
    parts += [pipe("strut", [(x, 0, 0.44), (x, 0, 0.63)], 0.01, steel, 5) for x in (0.25, 0.5, 0.75)]
    join("Truss", parts, (0, 0, 0))
    join("Wheels", [pipe("a", [(0, -0.17, 0.07), (0, 0, 0.56), (0, 0.17, 0.07)], 0.02, steel, 6)] + [tube("tyre", 0.085, 0.05, (0, y, 0.07), RUBBER, axis="Y", seg=14) for y in (-0.19, 0.19)] + [box("box", (0.09, 0.09, 0.07), (0, 0, 0.6), blue)], (0, 0, 0))


# ---- tangent-course: a ship and an island, 1 unit is 1 km -----------------------------------------------------------------
@model
def AnalyticalSea():
    """Room: the sea near the coast of the Western Cape as a map in 3D. The water is flat at z = -0.03, and the coast stands at the back."""
    rnd = random.Random(17)
    parts = [box("sea", (150, 130, 0.2), (0, 0, -0.16), mat("Matte", "6FB4D3"))]
    for _ in range(70):
        x, y = rnd.uniform(-20, 20), rnd.uniform(-14, 9.5)
        parts.append(tube("tone", rnd.uniform(0.8, 2.6), 0.01, (x, y, -0.058 + rnd.uniform(0, 0.012)), mat("Matte", rnd.choice(("78BBD8", "67ADCD", "80C1DC", "72B7D5"))), seg=16))
    join("Water", parts)
    waves = []
    for _ in range(90):
        x, y, w = rnd.uniform(-19, 19), rnd.uniform(-13, 9), rnd.uniform(0.25, 0.6)
        waves.append(pipe("wave", [(x - w, y, -0.04), (x - w * 0.5, y + 0.06, -0.04), (x, y, -0.04), (x + w * 0.5, y + 0.06, -0.04), (x + w, y, -0.04)], 0.014, mat("Matte", "C6E4F0"), 4))
    join("Waves", waves)
    beach = [box("sand", (150, 5, 0.1), (0, 12.6, -0.05), mat("Matte", "EAD9B0")), box("land", (150, 40, 0.14), (0, 34, -0.05), mat("Matte", "A9B878"))]
    for x in range(-24, 25, 2):
        if rnd.random() < 0.7:
            beach += home(x + rnd.uniform(-0.4, 0.4), 15.4 + rnd.uniform(-0.6, 1.6), 0.9, 0.6, 0.4, rnd.choice(("B4553A", "7C8A97", "9C6B4A")), "F8F4EA")
    join("Coast", beach)
    join("Mountain", [side_profile("table", [(-13, 0), (-10.5, 2.6), (-8.4, 4.3), (-7.6, 4.6), (6.4, 4.7), (7.6, 4.2), (9.6, 2.0), (12, 0)], 8, mat("Matte", "8D9A86"), at=(2, 34, 0), bevel=0.2), lathe("peak", [(5, 0), (2.6, 2.2), (0.8, 3.8), (0, 4.0)], mat("Matte", "97A48F"), at=(-14.5, 33, 0), seg=14), lathe("head", [(4.4, 0), (2.8, 1.8), (1.6, 3.2), (0, 3.6)], mat("Matte", "849179"), at=(19, 32, 0), seg=14)])


@model
def AnalyticalIsland():
    """A small rocky island with a red and white lighthouse at the origin. Turn the part Beam about y."""
    rnd = random.Random(3)
    rocks = [from_bmesh("rock", lambda bm, r=r: (bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r), bmesh.ops.scale(bm, vec=(1.2, 1, 0.55), verts=bm.verts)), mat("Matte", rnd.choice(("8C8577", "9B9484", "7D7669"))), at=(d * math.cos(a), d * math.sin(a), 0.0)) for d, a, r in [(rnd.uniform(0.15, 0.62), i * 0.75, rnd.uniform(0.16, 0.3)) for i in range(9)]]
    red, white = mat("Paint", "DC2626"), mat("Paint", "F8FAFC")
    tower = [tube("ring", 0.15 - 0.012 * i, 0.16, (0, 0, 0.2 + 0.16 * i), red if i % 2 else white, seg=16, top=0.15 - 0.012 * (i + 1)) for i in range(5)]
    join("Island", rocks + [tube("top", 0.34, 0.08, (0, 0, 0.1), mat("Matte", "A9B878"), seg=12)] + tower + [tube("deck", 0.15, 0.03, (0, 0, 0.94), mat("Matte", "2A3642"), seg=16), tube("lamp", 0.07, 0.14, (0, 0, 1.02), mat("Glow", "FDE68A"), seg=12), lathe("cap", [(0.1, 0), (0.05, 0.07), (0, 0.09)], red, at=(0, 0, 1.09), seg=14)])


@model
def AnalyticalShip():
    """A small cargo ship that sails along x. It floats at z = 0 with its middle at the origin."""
    def hull(bm):
        rows = []
        for z, k, w in ((-0.06, 0.86, 0.1), (0.1, 1.0, 0.15)):
            pts = [(-0.5 * k, -w), (0.22 * k, -w), (0.42 * k, -w * 0.55), (0.55 * k, 0), (0.42 * k, w * 0.55), (0.22 * k, w), (-0.5 * k, w)]
            rows.append([bm.verts.new((x, y, z)) for x, y in pts])
        n = len(rows[0])
        for i in range(n):
            bm.faces.new((rows[0][i], rows[0][(i + 1) % n], rows[1][(i + 1) % n], rows[1][i]))
        bm.faces.new(rows[0]), bm.faces.new(rows[1])
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    boxes = [box("load", (0.13, 0.11, 0.09), (-0.1 + 0.15 * i, y, 0.15), mat("Paint", c)) for i, y, c in ((0, -0.06, "F59E0B"), (1, -0.06, "10B981"), (2, -0.06, "DC2626"), (0, 0.06, "2563EB"), (1, 0.06, "F59E0B"), (2, 0.06, "7C3AED"))]
    join("Ship", [from_bmesh("hull", hull, mat("Paint", "B91C1C")), box("house", (0.16, 0.22, 0.2), (-0.36, 0, 0.2), mat("Paint", "F8FAFC"), 0.01), box("glass", (0.165, 0.19, 0.05), (-0.355, 0, 0.25), mat("Matte", "2A3642")), tube("funnel", 0.035, 0.12, (-0.42, 0, 0.35), mat("Paint", "2563EB"), seg=10)] + boxes)


@model
def AnalyticalBuoy():
    """A yellow buoy that marks the danger circle."""
    join("Buoy", [lathe("body", [(0, -0.04), (0.09, -0.02), (0.1, 0.05), (0.04, 0.09), (0.025, 0.2), (0, 0.2)], mat("Paint", "FACC15"), seg=12), ball("light", 0.032, (0, 0, 0.22), mat("Glow", "EF4444"))])


# ---- two-circles: wheels in a workshop, 1 unit is 10 cm. The plane of the wheels stands upright at y = 0 -------------------
@model
def AnalyticalWorkshop():
    """Room: the pale wall and the floor of a workshop. The wall lights itself, so that no shadows confuse the picture. The floor is at z = -6.4 and the wall at y = 2.4."""
    rnd = random.Random(9)
    parts = [box("wall", (70, 0.3, 34), (0, 2.6, 6), mat("Flat", "E9EEF1")), box("skirt", (70, 0.12, 0.5), (0, 2.4, -6.2), mat("Flat", "94A3B8")), box("floor", (70, 30, 0.3), (0, -8, -6.55), mat("Matte", "A9A295"))]
    parts += [box("band", (70, 0.02, 0.28), (0, 2.44, -4.9), mat("Flat", "F0B04A"))] + [box("joint", (0.04, 0.02, 28), (x * 5.2, 2.44, 8), mat("Flat", "D7DFE5")) for x in range(-6, 7)]
    join("Wall", parts)
    tools = []
    for s in (-1, 1):
        x0 = s * 13.2
        tools += [box("board", (7.2, 0.1, 6), (x0, 2.38, 1.6), mat("Matte", "C9A877"), 0.04)]
        for i in range(5):
            x = x0 - 2.6 + i * 1.3
            tools += [box("shaft", (0.2, 0.08, 1.8 + 0.25 * i), (x, 2.28, 2.6 - 0.12 * i), mat("Metal", "B8BFC8"), 0.03), tube("head", 0.3 + 0.03 * i, 0.1, (x, 2.28, 3.7), mat("Metal", "9AA3AE"), axis="Y", seg=6)]
        for i in range(4):
            tools.append(box("tin", (0.8, 0.5, 0.9), (x0 - 2 + i * 1.3, 2.1, -0.4), mat("Paint", ("DC2626", "2563EB", "10B981", "F59E0B")[i]), 0.05))
        tools += [box("bench", (8, 3, 0.3), (x0, 1.0, -3.9), WOOD, 0.04)] + [box("leg", (0.3, 0.3, 2.4), (x0 + a * 3.5, 0.2, -5.2), mat("Matte", "6B4A2F")) for a in (-1, 1)] + [box("crate", (rnd.uniform(1.2, 1.8), 1.2, rnd.uniform(0.8, 1.2)), (x0 + s * 0.9 * k, 1.0, -3.2), mat("Matte", c), 0.03) for k, c in ((-2, "B98B56"), (1, "7C8A97"))]
    join("Tools", tools)


def _disc(name, r0, r1, depth, m, seg=56, at=0.0, up=0.0):
    """A flat ring or disc that stands up and faces -y."""
    prof = [(r0, -depth / 2), (r1, -depth / 2), (r1, depth / 2), (r0, depth / 2), (r0, -depth / 2)] if r0 else [(0, -depth / 2), (r1, -depth / 2), (r1, depth / 2), (0, depth / 2)]
    o = lathe(name, prof, m, seg=seg, smooth=False)
    o.data.transform(Matrix.Translation((0, 0, up)) @ Matrix.Rotation(math.pi / 2, 4, "X"))
    o.location = (0, at, 0)
    return o


@model
def AnalyticalWheel():
    """A wheel with a rubber edge. Its radius is 1 and its middle is the origin. It turns about z in the lab."""
    paint = mat("Paint", "94A3B8")
    join("Tyre", [_disc("tyre", 0.9, 1.0, 0.3, RUBBER, 72)], (0, 0, 0))
    join("Body", [_disc("rim", 0.8, 0.9, 0.24, paint, 56), _disc("hub", 0, 0.2, 0.3, paint, 28)] + [_spoke(i * math.tau / 5, paint) for i in range(5)], (0, 0, 0))
    join("Mark", [_disc("dot", 0, 0.07, 0.06, mat("Paint", "FACC15"), 18, -0.12, 0.85)], (0, 0, 0))


def _spoke(a, m):
    o = box("spoke", (0.66, 0.14, 0.14), (0, 0, 0), m)
    o.data.transform(Matrix.Rotation(-a, 4, "Y") @ Matrix.Translation((0.5, 0, 0)))
    return o


@model
def AnalyticalHoop():
    """A large ring that other wheels roll inside. Its inner radius is 1."""
    join("Hoop", [_disc("rubber", 1.0, 1.03, 0.34, RUBBER, 80), _disc("steel", 1.03, 1.1, 0.3, mat("Paint", "94A3B8"), 80)] + [_mark(i * math.tau / 10) for i in range(10)], (0, 0, 0))


def _mark(a):
    o = _disc("bolt", 0, 0.022, 0.05, mat("Paint", "FACC15"), 10, 0)
    o.data.transform(Matrix.Translation((1.065 * math.cos(a), -0.16, 1.065 * math.sin(a))))
    return o


@model
def AnalyticalMotor():
    """An electric motor behind the wheel. Its shaft is the origin and points to the viewer."""
    join("Motor", [tube("case", 0.62, 1.1, (0, 1.15, 0), mat("Paint", "047857"), axis="Y", seg=24), tube("shaft", 0.1, 1.2, (0, 0.4, 0), STEEL, axis="Y", seg=14), box("box", (0.5, 0.5, 0.3), (0, 1.1, 0.68), mat("Matte", "2A3642"), 0.03), tube("nut", 0.13, 0.1, (0, -0.2, 0), STEEL, axis="Y", seg=6)])


@model
def AnalyticalAxle():
    """An axle that holds a wheel on the wall. It is at the origin and points to the viewer."""
    join("Axle", [tube("shaft", 0.09, 2.6, (0, 1.1, 0), STEEL, axis="Y", seg=14), tube("plate", 0.45, 0.12, (0, 2.3, 0), mat("Matte", "64748B"), axis="Y", seg=20), tube("nut", 0.13, 0.1, (0, -0.2, 0), STEEL, axis="Y", seg=6)])
