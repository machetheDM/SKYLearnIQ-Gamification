"""Models that only the Mathematics activities of the topic Functions need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


def tree(x, y, h, leaf, bark):
    """A round garden tree."""
    parts = [tube("trunk", h * 0.045, h * 0.5, (x, y, h * 0.25), bark, seg=7, top=h * 0.03)]
    for dx, dy, dz, r in ((0, 0, 0.72, 0.27), (0.2, 0.05, 0.58, 0.2), (-0.21, 0.02, 0.6, 0.21), (0.03, -0.16, 0.56, 0.19)):
        parts.append(from_bmesh("leaf", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=h * r), leaf, at=(x + dx * h, y + dy * h, dz * h)))
    return parts


@model
def FunctionsPark():
    """Room: a town park in metres. The lawn is at z = 0, and a paved strip runs along y = 0."""
    lawn, light, paving, joint, bark = mat("Matte", "7DA453"), mat("Matte", "8AB05E"), mat("Matte", "D9CFBD"), mat("Matte", "C2B7A3"), mat("Matte", "6B4A2F")
    parts = [box("lawn", (150, 110, 0.2), (0, 25, -0.12), lawn)] + [box("band", (3.2, 40, 0.02), (x, 22, -0.015), light) for x in range(-38, 40, 7)]
    parts += [box("paving", (60, 3.0, 0.1), (0, 0, -0.06), paving)] + [box("joint", (0.05, 3.0, 0.02), (x * 1.5 - 30, 0, -0.012), joint) for x in range(41)] + [box("joint", (60, 0.05, 0.02), (0, y, -0.012), joint) for y in (-0.5, 0.5)]
    parts += [box("kerb", (60, 0.16, 0.14), (0, s * 1.58, -0.03), mat("Matte", "A79C88"), 0.02) for s in (-1, 1)]
    join("Ground", parts)
    rnd, trees = random.Random(12), []
    for i, x in enumerate((-19, -13.5, -8, 9, 14, 20, 26, -26)):
        trees += tree(x + rnd.uniform(-0.6, 0.6), 13 + rnd.uniform(-1, 6), rnd.uniform(5.5, 8), mat("Matte", ("4E7F3A", "5C8C3F", "44743A")[i % 3]), bark)
    join("Trees", trees)
    rows = []
    for x, m in ((-4.4, "C0392B"), (0, "D68910"), (4.4, "8E44AD")):
        for k in range(16):
            rows += [ball("flower", rnd.uniform(0.1, 0.16), (x + rnd.uniform(-1.5, 1.5), 7.2 + rnd.uniform(-0.5, 0.5), rnd.uniform(0.2, 0.34)), mat("Matte", m))]
        rows.append(box("bed", (3.6, 1.6, 0.16), (x, 7.2, 0.04), mat("Matte", "5C4632"), 0.05))
    join("Flowers", rows)
    seats = []
    for x in (-10.5, 10.5):
        seats += [box("seat", (2.2, 0.5, 0.08), (x, 5.2, 0.5), WOOD, 0.02), box("back", (2.2, 0.08, 0.5), (x, 5.5, 0.85), WOOD, 0.02)] + [box("leg", (0.09, 0.5, 0.5), (x + s * 0.9, 5.25, 0.25), DARK) for s in (-1, 1)]
    join("Benches", seats)
    town = [box("house", (w, 5, h), (x, 34, h / 2), mat("Matte", c), 0.05) for x, w, h, c in ((-30, 9, 5, "E7D9C2"), (-17, 8, 6.5, "D9C0A3"), (-5, 10, 5.4, "EFE6D6"), (8, 8, 7, "D7C7B0"), (20, 11, 5, "E9DCC8"), (33, 9, 6, "DBC9AF"))]
    for x, w, h in ((-30, 9, 5), (-17, 8, 6.5), (-5, 10, 5.4), (8, 8, 7), (20, 11, 5), (33, 9, 6)):
        roof = side_profile("roof", [(-w / 2 - 0.4, 0), (w / 2 + 0.4, 0), (0, 2.4)], 5.6, mat("Matte", "9A4B33"), bevel=0.02)
        roof.location = (x, 34, h)
        town += [roof] + [box("window", (1.1, 0.1, 1.2), (x + dx * w, 31.45, h * 0.55), mat("Matte", "4B6E8A")) for dx in (-0.28, 0, 0.28)]
    join("Town", town)
    join("Sky", [box("sky", (320, 0.1, 190), (0, 78, 40), mat("Flat", "C6E4F6"))])


@model
def FunctionsFountain():
    """A round stone basin with a bronze nozzle in metres. The water leaves at the origin. Turn the part Nozzle about z to aim it."""
    stone, dark, water = mat("Matte", "CFC8BA"), mat("Matte", "A8A092"), mat("Paint", "6FB7DD")
    join("Basin", [lathe("wall", [(0, -0.04), (0.74, -0.04), (0.8, 0.02), (0.8, 0.2), (0.76, 0.26), (0.66, 0.26), (0.62, 0.2), (0.62, 0.06), (0, 0.06)], stone, seg=36), lathe("band", [(0.8, 0.07), (0.825, 0.09), (0.825, 0.13), (0.8, 0.15)], dark, seg=36), tube("water", 0.62, 0.02, (0, 0, 0.13), water, seg=32)])
    join("Nozzle", [lathe("nozzle", [(0, -0.05), (0.13, -0.05), (0.13, 0.05), (0.075, 0.12), (0.055, 0.26), (0.075, 0.28), (0.05, 0.3), (0, 0.3)], BRASS, seg=20)], (0, 0, 0))


@model
def FunctionsHoop():
    """A hoop on a pole that water must pass through. Its middle is the origin, and it faces along x. Stretch the part Pole downwards: 1 is 1 m."""
    ring = to_mesh_ring(0.36, 0.05, mat("Paint", "F59E0B"))
    join("Ring", [ring], (0, 0, 0))
    join("Pole", [tube("pole", 0.035, 1.0, (0, 0, -0.5), mat("Paint", "334155"), seg=10)], (0, 0, 0))
    join("Foot", [lathe("foot", [(0, 0), (0.24, 0), (0.24, 0.05), (0.06, 0.09), (0, 0.09)], mat("Paint", "334155"), seg=20)], (0, 0, 0))


def to_mesh_ring(radius, thick, m, around=36, sides=10):
    """A ring that stands up and faces along x."""
    def build(bm):
        rings = []
        for i in range(around):
            a = i * math.tau / around
            rings.append([bm.verts.new((thick * math.sin(b), (radius + thick * math.cos(b)) * math.cos(a), (radius + thick * math.cos(b)) * math.sin(a))) for b in (k * math.tau / sides for k in range(sides))])
        for i in range(around):
            a, b = rings[i], rings[(i + 1) % around]
            for k in range(sides):
                bm.faces.new((a[k], a[(k + 1) % sides], b[(k + 1) % sides], b[k]))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return from_bmesh("ring", build, m, smooth=True)


# ---- shared by the rooms below. Each one is cut open at y = 0.25, so that the plane can show what is under the ground.
def ridge(name, points, at, m, thick=0.4):
    """A far row of hills: a flat outline of (x, z) that is closed along the bottom."""
    low = min(z for _, z in points) - 30
    o = side_profile(name, [(points[0][0], low), *points, (points[-1][0], low)], thick, m, bevel=0.01)
    o.location = at
    return o


def rolling(x0, x1, step, base, high, rnd):
    return [(x0 + i * step, base + high * (0.5 + 0.5 * math.sin(i * 0.9 + 1.3 * math.sin(i * 0.37))) + rnd.uniform(-0.12, 0.12) * high) for i in range(int((x1 - x0) / step) + 1)]


def sky(colour="C6E4F6", at=78):
    return join("Sky", [box("sky", (420, 0.1, 260), (0, at, 20), mat("Flat", colour))])


def cloud(x, y, z, r):
    m = mat("Flat", "F4FAFD")
    parts = []
    for dx, dz, k in ((0, 0, 1), (1.1, -0.15, 0.75), (-1.1, -0.2, 0.7), (0.5, 0.45, 0.7), (-0.45, 0.35, 0.6)):
        o = ball("cloud", r * k, (0, 0, 0), m)
        o.data.transform(Matrix.Diagonal((1.25, 0.25, 0.62, 1)))
        o.location = (x + dx * r, y, z + dz * r)
        parts.append(o)
    return parts


# ---- function-scanner
@model
def FunctionsScanHall():
    """Room: the testing hall of a factory. The floor is at z = -5, and the wall stands behind the plane."""
    wall, low, line, floor = mat("Matte", "DCE6EC"), mat("Matte", "8FA7B5"), mat("Matte", "C3D0D8"), mat("Matte", "7F8A92")
    join("Wall", [box("wall", (70, 0.3, 30), (0, 7, 6), wall), box("low", (70, 0.34, 3.4), (0, 6.98, -3.4), low), box("rail", (70, 0.4, 0.18), (0, 6.95, -1.6), mat("Matte", "5E7480"))] + [box("joint", (0.07, 0.34, 30), (x * 4.0, 6.98, 6), line) for x in range(-8, 9)])
    join("Floor", [box("floor", (70, 24, 0.2), (0, -4, -5.1), floor)] + [box("tile", (0.05, 24, 0.02), (x * 2.0, -4, -4.99), mat("Matte", "6E7981")) for x in range(-16, 17)])
    stripes = []
    for i in range(-16, 17):
        s = box("stripe", (0.5, 0.42, 0.02), (i * 0.95, -1.7, -4.985), mat("Matte", "F2C230" if i % 2 else "23262B"))
        stripes.append(s)
    join("Stripes", stripes)
    lights = []
    for x in (-11, 0, 11):
        lights += [box("lamp", (5, 0.6, 0.16), (x, 5, 7.6), LAMP, 0.03), box("case", (5.2, 0.8, 0.12), (x, 5, 7.75), DARK, 0.02)]
    join("Lamps", lights)


@model
def FunctionsScanFrame():
    """The frame of the scanner. Its rails are at x = -6.45 and at z = 4.45."""
    steel, dark = mat("Paint", "3E5563"), mat("Paint", "2B3B45")
    parts = [box("top", (13.4, 0.34, 0.26), (0, 0.1, 4.52), steel, 0.05), box("low", (13.4, 0.34, 0.26), (0, 0.1, -4.42), steel, 0.05)]
    for s in (-1, 1):
        parts += [box("post", (0.26, 0.34, 9.6), (s * 6.55, 0.1, -0.2), steel, 0.05), box("foot", (0.7, 1.6, 0.16), (s * 6.55, 0.1, -4.92), dark, 0.04)]
    join("Frame", parts)


@model
def FunctionsScanHead():
    """A laser head that slides along a rail. It shines down from the origin."""
    red = mat("Glow", "FF5A4F")
    join("Head", [box("case", (0.62, 0.62, 0.42), (0, 0, 0.24), mat("Paint", "B91C1C"), 0.07), box("belt", (0.64, 0.64, 0.08), (0, 0, 0.24), mat("Paint", "F2C230"), 0.02), tube("lens", 0.13, 0.1, (0, 0, 0.0), DARK, seg=20), tube("eye", 0.08, 0.04, (0, 0, -0.05), red, seg=16)], (0, 0, 0))


@model
def FunctionsBin():
    """An open plastic crate for sorted cards. It stands on z = 0."""
    m, dark = mat("Paint", "2563EB"), mat("Paint", "1E3A8A")
    parts = [box("base", (2.6, 1.4, 0.1), (0, 0, 0.05), dark, 0.02)]
    for s in (-1, 1):
        parts += [box("long", (2.7, 0.1, 1.0), (0, s * 0.7, 0.55), m, 0.03), box("short", (0.1, 1.4, 1.0), (s * 1.3, 0, 0.55), m, 0.03), box("rim", (2.86, 0.18, 0.1), (0, s * 0.7, 1.06), m, 0.03)]
    join("Bin", parts, (0, 0, 0))
    anchor("Label", 0, -0.78, 0.55)
    cards = []
    for i in range(6):
        c = box(f"Card{i + 1}", (1.9, 0.06, 1.15), (0, -0.4 + i * 0.16, 0.86), WHITE, 0.01)
        cards.append(join(f"Card{i + 1}", [c, box("ink", (1.5, 0.02, 0.05), (0, -0.44 + i * 0.16, 1.24), mat("Matte", "94A3B8")), box("ink", (0.05, 0.02, 0.7), (0, -0.44 + i * 0.16, 0.95), mat("Matte", "94A3B8"))], (0, -0.4 + i * 0.16, 0.86)))


# ---- hyperbola-share
@model
def FunctionsBeach():
    """Room: a beach on the KwaZulu-Natal coast. The sand is at z = 0 behind the plane, and is cut open at y = 0.25."""
    sand, wet, sea, deep, foam = mat("Matte", "EBD9AE"), mat("Matte", "D8C294"), mat("Paint", "3FA3C4"), mat("Paint", "2C83AB"), mat("Matte", "F6FBFC")
    parts = [box("sand", (150, 16, 0.2), (0, 8.25, -0.1), sand), box("wet", (150, 3.5, 0.2), (0, 17.5, -0.12), wet)]
    parts += [box("cut", (150, 0.3, 26), (0, 0.42, -13.2), mat("Matte", "DFC995")), box("cut2", (150, 0.32, 0.5), (0, 0.41, -2.6), mat("Matte", "D3BA82")), box("cut3", (150, 0.32, 14), (0, 0.41, -14), mat("Matte", "C9AE76"))]
    join("Sand", parts)
    join("Sea", [box("sea", (260, 60, 0.2), (0, 49, -0.13), sea), box("deep", (260, 30, 0.2), (0, 64, -0.1), deep)] + [box("foam", (w, 0.5, 0.06), (x, y, 0.0), foam, 0.02) for x, y, w in ((-20, 19.4, 26), (9, 19.8, 22), (32, 19.2, 18), (-6, 23.5, 20), (22, 25, 16), (-30, 26, 20))])
    rnd, shade = random.Random(4), []
    for x, y, c in ((-12, 11, "E11D48"), (-7.5, 13.5, "2563EB"), (7.5, 13, "F59E0B"), (13.5, 11, "0D9488"), (20, 13.5, "E11D48"), (-19, 13, "0D9488")):
        shade += [tube("pole", 0.05, 2.4, (x, y, 1.2), WHITE, seg=8), lathe("top", [(0, 2.65), (1.35, 2.1), (1.36, 2.06), (0, 2.5)], mat("Matte", c), at=(x, y, 0), seg=12, smooth=False), box("towel", (0.8, 1.7, 0.04), (x + 1.4, y - 0.4, 0.03), mat("Matte", c), 0.01)]
    join("Umbrellas", shade)
    hill = [ridge("hill", rolling(-46, -10, 3, 1.5, 3.2, rnd) + [(-6, 0)], (0, 60, 0), mat("Matte", "5F8F5B"))]
    sky()
    join("Hills", hill + cloud(-16, 70, 17, 2.2) + cloud(12, 70, 20, 2.8) + cloud(30, 70, 15, 2.0))


@model
def FunctionsPerson():
    """A person as a simple figure, 1,5 units high, that stands on z = 0. The part Shirt can take any colour."""
    skin, hair, trousers, shoe = mat("Matte", "7A4B2E"), mat("Matte", "1B1512"), mat("Matte", "334155"), mat("Matte", "F4F4EE")
    join("Shirt", [lathe("shirt", [(0, 0.62), (0.2, 0.62), (0.23, 0.8), (0.24, 1.0), (0.19, 1.1), (0.08, 1.14), (0, 1.14)], mat("Matte", "FFFFFF"), seg=16)] + [tube("sleeve", 0.065, 0.36, (s * 0.265, 0, 0.9), mat("Matte", "FFFFFF"), seg=10) for s in (-1, 1)], (0, 0, 0))
    parts = [ball("head", 0.17, (0, 0, 1.31), skin), tube("neck", 0.06, 0.1, (0, 0, 1.15), skin, seg=10)] + [ball("hand", 0.062, (s * 0.265, 0, 0.7), skin) for s in (-1, 1)]
    top = ball("hair", 0.18, (0, 0.025, 1.345), hair)
    bm = bmesh.new()
    bm.from_mesh(top.data)
    bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, -0.03, 0.01), plane_no=(0, -0.7, -0.7), clear_outer=True)
    bm.to_mesh(top.data)
    bm.free()
    parts += [top] + [tube("leg", 0.085, 0.56, (s * 0.1, 0, 0.36), trousers, seg=10, top=0.1) for s in (-1, 1)] + [box("shoe", (0.14, 0.26, 0.1), (s * 0.1, -0.04, 0.05), shoe, 0.03) for s in (-1, 1)]
    join("Body", parts, (0, 0, 0))


# ---- exponential-pond
@model
def FunctionsDam():
    """Room: a farm dam with hills. The ground is at z = 0 behind the plane, and is cut open at y = 0.25."""
    veld, dry, soil, rock, water = mat("Matte", "A9B665"), mat("Matte", "C3BC78"), mat("Matte", "9A6B43"), mat("Matte", "7C5537"), mat("Paint", "4E9FBF")
    rnd = random.Random(8)
    parts = [box("veld", (150, 60, 0.2), (0, 30.25, -0.1), veld)] + [box("band", (rnd.uniform(8, 20), rnd.uniform(0.8, 2), 0.02), (rnd.uniform(-34, 34), y, 0.01), dry) for y in range(4, 40, 4)]
    join("Veld", parts + [box("soil", (150, 0.3, 3), (0, 0.42, -1.7), soil), box("rock", (150, 0.3, 24), (0, 0.42, -15), rock)])
    pond = tube("water", 11, 0.04, (3, 25, 0.03), water, seg=48)
    pond.data.transform(Matrix.Diagonal((1.7, 0.7, 1, 1)))
    join("Water", [pond])
    trees = []
    for i, (x, y, h) in enumerate(((-15, 16, 5), (-20, 22, 6), (-11, 30, 5), (17, 14, 4.6), (23, 20, 6), (29, 26, 6), (-28, 28, 7))):
        trees += tree(x, y, h, mat("Matte", ("5C7F3A", "6B8C3F", "4F7437")[i % 3]), mat("Matte", "6B4A2F"))
    join("Trees", trees)
    sky()
    join("Hills", [ridge("far", rolling(-80, 80, 6, 4, 6, rnd), (0, 70, 0), mat("Matte", "8FA9A0")), ridge("near", rolling(-76, 76, 5, 1.5, 3.6, rnd), (0, 58, 0), mat("Matte", "88A067"))] + cloud(-18, 74, 24, 2.6) + cloud(20, 74, 27, 3))


@model
def FunctionsPond():
    """A round dam of radius 1 seen from a drone: 16 plants, called Pad1 to Pad16, float on it. Turn it towards the viewer."""
    join("Bank", [lathe("bank", [(0, -0.06), (1.12, -0.06), (1.13, 0.0), (1.08, 0.05), (1.0, 0.03), (0.98, 0.0), (0, 0.0)], mat("Matte", "C9B27A"), seg=40)])
    join("Water", [tube("water", 0.99, 0.02, (0, 0, 0.012), mat("Paint", "3B8FB5"), seg=40)])
    rnd, places = random.Random(3), [(0.0, 0.0)] + [(0.42 * math.cos(a), 0.42 * math.sin(a)) for a in (i * math.tau / 5 + 0.2 for i in range(5))] + [(0.78 * math.cos(a), 0.78 * math.sin(a)) for a in (i * math.tau / 10 for i in range(10))]
    for i, (x, y) in enumerate(places):
        turn, r = rnd.uniform(0, 6), 0.215

        def leaf(bm, r=r, turn=turn):
            rim = [bm.verts.new((r * math.cos(turn + 0.25 + k * (math.tau - 0.5) / 16), r * math.sin(turn + 0.25 + k * (math.tau - 0.5) / 16), 0)) for k in range(17)]
            mid = bm.verts.new((0, 0, 0.004))
            for a, b in zip(rim, rim[1:]):
                bm.faces.new((mid, a, b))
        parts = [from_bmesh("leaf", leaf, mat("Matte", ("3F8F3A", "4C9C3F", "367F35")[i % 3]), at=(x, y, 0.035))]
        parts += [from_bmesh("bud", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r * 0.28), mat("Matte", "C77DD6"), at=(x, y, 0.05))]
        join(f"Pad{i + 1}", parts, (x, y, 0.035))


# ---- graph-shifter
@model
def FunctionsWall():
    """Room: a street wall in Soweto that gets a mural. The pavement is at z = -6, and the wall stands behind the plane."""
    plaster, line, cope, brick = mat("Matte", "EFE7D8"), mat("Matte", "DDD2BE"), mat("Matte", "B9A88C"), mat("Matte", "A65A3C")
    parts = [box("wall", (44, 0.4, 13), (0, 1.4, 0.4), plaster), box("cope", (44.6, 0.7, 0.4), (0, 1.35, 7.0), cope, 0.06), box("foot", (44.2, 0.5, 1.0), (0, 1.35, -5.6), brick)]
    parts += [box("pillar", (0.9, 0.62, 13.2), (x, 1.35, 0.4), mat("Matte", "E2D6C1"), 0.04) for x in (-21, -10.5, 10.5, 21)] + [box("line", (44, 0.42, 0.05), (0, 1.39, z), line) for z in (-3.2, 5.4)]
    join("Wall", parts)
    slabs = [box("pavement", (120, 14, 0.3), (0, -5.4, -6.15), mat("Matte", "BDB8AE"))] + [box("joint", (0.06, 14, 0.02), (x * 3.0, -5.4, -5.99), mat("Matte", "A39D92")) for x in range(-14, 15)] + [box("back", (120, 40, 0.3), (0, 24, -6.2), mat("Matte", "9DA36A"))]
    join("Pavement", slabs)
    homes, rnd = [], random.Random(5)
    for i, x in enumerate((-34, -24, -14, 14.5, 25, 36, 3)):
        c, h = ("E9C46A", "E76F51", "8AB6C9", "D9B99B", "C98BB9", "A3C48D", "F0D9B5")[i], rnd.uniform(9.5, 11.5)
        roof = side_profile("roof", [(-4.6, 0), (4.6, 0), (0, 2.2)], 5, mat("Matte", "7F5B4A"), bevel=0.02)
        roof.location = (x, 16, h - 6)
        homes += [box("home", (8.4, 5, h), (x, 16, h / 2 - 6), mat("Matte", c), 0.04), roof]
    join("Homes", homes)
    sky()
    join("Clouds", cloud(-15, 70, 26, 2.6) + cloud(14, 70, 30, 3.2))


@model
def FunctionsMural():
    """A mural on the wall, 14 by 10 with its middle at the origin. Its six parts appear one after the other."""
    def flat(name, points, y, colour):
        def build(bm):
            bm.faces.new([bm.verts.new((x, y, z)) for x, z in points])
        return from_bmesh(name, build, mat("Matte", colour))
    arc = lambda cx, cz, r, n=28, a=0.0, b=math.tau: [(cx + r * math.cos(a + (b - a) * i / n), cz + r * math.sin(a + (b - a) * i / n)) for i in range(n + 1)]  # noqa: E731
    join("Dawn", [flat("s", [(-7, z0), (7, z0), (7, z1), (-7, z1)], 0.0, c) for z0, z1, c in ((-5, 0.4, "FFD9A0"), (0.4, 2.4, "FFC48A"), (2.4, 5, "F7A97A"))])
    join("Sun", [flat("ring", arc(2.4, 1.0, 2.5), -0.01, "FFDF7E"), flat("sun", arc(2.4, 1.0, 1.9), -0.02, "FFB627")])
    join("Hills", [flat("h", [(-7, -5), (7, -5)] + [(7 - i * 0.5, 0.2 + 1.3 * math.sin(i * 0.42 + 0.4)) for i in range(29)], -0.03, "7A6FB0"), flat("h", [(-7, -5), (7, -5)] + [(7 - i * 0.5, -1.2 + 0.9 * math.sin(i * 0.33 + 2.0)) for i in range(29)], -0.04, "4C9A78")])
    join("River", [flat("r", [(-7, -5), (7, -5)] + [(7 - i * 0.5, -3.0 + 0.35 * math.sin(i * 0.8)) for i in range(29)], -0.05, "3FA7D6")])
    homes = []
    for x, c in ((-5.4, "E4572E"), (-3.6, "F2C14E"), (-1.8, "29A3A3")):
        homes += [flat("b", [(x - 0.65, -2.7), (x + 0.65, -2.7), (x + 0.65, -1.5), (x - 0.65, -1.5)], -0.06, c), flat("t", [(x - 0.9, -1.5), (x + 0.9, -1.5), (x, -0.6)], -0.07, "6B3E26"), flat("d", [(x - 0.2, -2.7), (x + 0.2, -2.7), (x + 0.2, -1.95), (x - 0.2, -1.95)], -0.08, "3B2A20")]
    join("Homes", homes)
    birds = []
    for x, z, k in ((-4.6, 3.4, 1.0), (-3.0, 2.7, 0.75), (-1.6, 3.8, 0.85), (-5.8, 2.3, 0.6)):
        birds.append(flat("bird", [(x - 0.9 * k, z + 0.35 * k), (x - 0.4 * k, z + 0.5 * k), (x, z), (x + 0.4 * k, z + 0.5 * k), (x + 0.9 * k, z + 0.35 * k), (x + 0.4 * k, z + 0.28 * k), (x, z - 0.24 * k), (x - 0.4 * k, z + 0.28 * k)], -0.09, "3A2E4D"))
    join("Birds", birds)


@model
def FunctionsPaint():
    """Three paint tins and a brush on the pavement, on z = 0."""
    parts = []
    for x, y, c in ((-0.9, 0.1, "E4572E"), (0.1, -0.2, "29A3A3"), (1.05, 0.15, "FFB627")):
        parts += [tube("tin", 0.4, 0.85, (x, y, 0.425), STEEL, seg=20), tube("paint", 0.36, 0.03, (x, y, 0.85), mat("Paint", c), seg=20), box("label", (0.5, 0.06, 0.45), (x, y - 0.385, 0.42), mat("Matte", c), 0.01)]
    parts += [box("handle", (0.9, 0.1, 0.07), (-0.15, -0.75, 0.06), WOOD, 0.02), box("head", (0.35, 0.26, 0.09), (0.45, -0.75, 0.06), mat("Matte", "29A3A3"), 0.02)]
    join("Tins", parts)


# ---- average-gradient-road
@model
def FunctionsPass():
    """Room: the Drakensberg behind a mountain road, without ground in front. The scene makes the hill itself."""
    rnd = random.Random(21)
    far = ridge("far", rolling(-90, 90, 5, 13, 12, rnd), (0, 74, 0), mat("Matte", "93A7BE"))
    wall = ridge("wall", [(-80, 9), (-62, 12), (-58, 17), (-44, 17.6), (-40, 14.5), (-34, 15), (-30, 18.6), (-14, 19), (-10, 15), (-4, 14.4), (0, 17.2), (13, 17.8), (17, 13.6), (24, 14), (28, 18), (46, 18.4), (51, 13), (80, 10)], (0, 66, 0), mat("Matte", "7C8FA6"))
    green = ridge("green", rolling(-80, 80, 4, 4.5, 4.5, rnd), (0, 58, 0), mat("Matte", "7FA06A"))
    near = ridge("near", rolling(-70, 70, 4, 0.5, 3.4, rnd), (0, 46, 0), mat("Matte", "8FB06C"))
    join("Mountains", [far, wall, green, near])
    join("Ground", [box("ground", (160, 40, 0.3), (0, 26, -0.6), mat("Matte", "9BB873"))])
    sky("BFE0F5")
    join("Clouds", cloud(-22, 77, 34, 3.4) + cloud(6, 77, 38, 3.0) + cloud(30, 77, 33, 2.8))


@model
def FunctionsGondola():
    """A cable car that hangs from the origin. Turn the part Wheels to lie along the cable."""
    red, dark = mat("Paint", "DC2626"), mat("Paint", "334155")
    join("Wheels", [box("bar", (0.62, 0.08, 0.1), (0, 0, 0), dark, 0.02)] + [tube("wheel", 0.09, 0.1, (x, 0, 0.05), STEEL, "Y", 14) for x in (-0.22, 0.22)], (0, 0, 0))
    cabin = [box("arm", (0.07, 0.07, 0.5), (0, 0, -0.27), dark, 0.01), box("cabin", (0.86, 0.6, 0.62), (0, 0, -0.82), red, 0.1), box("roof", (0.92, 0.66, 0.07), (0, 0, -0.5), dark, 0.03)] + [box("window", (0.22, 0.62, 0.25), (x, 0, -0.74), GLASS, 0.02) for x in (-0.27, 0, 0.27)]
    join("Cabin", cabin, (0, 0, 0))


# ---- compare-graphs
@model
def FunctionsSea():
    """Room: the Wild Coast at the time of the sardine run. The sea is at z = 0 and is cut open at y = 1.2."""
    top, foam, rock, grass = mat("Paint", "3C9DBF"), mat("Matte", "EAF6F9"), mat("Matte", "8C6F55"), mat("Matte", "7FA45B")
    join("Sea", [box("sea", (240, 60, 0.2), (0, 31.2, -0.1), top)] + [box("foam", (w, 0.18, 0.04), (x, y, 0.01), foam, 0.01) for x, y, w in ((-9, 4, 5), (4, 5.5, 7), (12, 8, 6), (-15, 9, 8), (-2, 12, 9), (18, 15, 9), (-22, 17, 10))])
    join("Water", [box("water", (240, 0.2, 2.2), (0, 1.5, -1.1), mat("Flat", "5DB4D0")), box("water", (240, 0.2, 2.2), (0, 1.5, -3.3), mat("Flat", "4AA0C0")), box("water", (240, 0.2, 40), (0, 1.5, -24.2), mat("Flat", "3989AB"))])
    rnd = random.Random(6)
    cliff = [ridge("cliff", [(-60, 6), (-40, 7), (-33, 6.4), (-29, 5.2), (-26, 4.6), (-24.6, 0)], (0, 52, 0), rock, 6), ridge("grass", [(-60, 6.9), (-40, 7.9), (-33, 7.1), (-29, 5.9), (-26.4, 5.1), (-26, 4.5)], (0, 53, 0), grass, 6)]
    cliff += [ridge("cliff", [(26, 0), (28, 5), (33, 6.3), (44, 7.4), (60, 8)], (0, 54, 0), rock, 6), ridge("grass", [(27.6, 4.6), (28.4, 5.6), (33, 7), (44, 8.2), (60, 9)], (0, 55, 0), grass, 6)]
    join("Cliffs", cliff)
    fish = []
    for i in range(70):
        x, z = rnd.uniform(-15, 15), rnd.uniform(-5.4, -2.6)
        f = from_bmesh("fish", lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=0.13), mat("Paint", ("B9D7E3", "8FBACB")[i % 2]))
        f.data.transform(Matrix.Diagonal((1.7, 0.4, 0.55, 1)))
        f.location = (x, 1.34, z)
        fish.append(f)
    join("Sardines", fish)
    sky("BFE3F5")
    join("Clouds", cloud(-14, 76, 21, 2.6) + cloud(16, 76, 25, 3.0) + cloud(2, 76, 17, 1.8))


def blade(name, points, m, thick=0.04, at=(0, 0, 0)):
    """A thin fin or wing from an outline of (x, z)."""
    return side_profile(name, points, thick, m, at=at, bevel=0.008)


@model
def FunctionsDolphin():
    """A dolphin, 1,9 units long, that swims to the right. The middle of its body is the origin."""
    back, belly = mat("Paint", "5B7C93"), mat("Paint", "C9D8E0")
    rings = [(-0.95, 0.03, 0.0), (-0.75, 0.07, 0.01), (-0.45, 0.16, 0.03), (-0.1, 0.235, 0.04), (0.25, 0.23, 0.03), (0.5, 0.17, 0.01), (0.64, 0.12, -0.01), (0.7, 0.06, -0.035), (0.84, 0.05, -0.05), (0.94, 0.03, -0.05)]

    def body(bm, low):
        sides, rows = 16, []
        for x, r, z in rings:
            rows.append([bm.verts.new((x, r * 0.86 * math.cos(a), z + r * math.sin(a))) for a in (k * math.tau / sides for k in range(sides))])
        for a, b in zip(rows, rows[1:]):
            for k in range(sides):
                under = 9 <= k <= 14
                if under == low:
                    bm.faces.new((a[k], a[(k + 1) % sides], b[(k + 1) % sides], b[k]))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    parts = [from_bmesh("back", lambda bm: body(bm, False), back, smooth=True), from_bmesh("belly", lambda bm: body(bm, True), belly, smooth=True)]
    parts += [blade("fin", [(-0.12, 0.2), (0.14, 0.24), (-0.02, 0.33), (-0.2, 0.47), (-0.17, 0.32)], back), ball("eye", 0.022, (0.55, -0.125, 0.03), DARK), ball("eye", 0.022, (0.55, 0.125, 0.03), DARK)]
    parts += [blade("arm", [(0.3, -0.12), (0.16, -0.16), (-0.08, -0.4), (0.02, -0.38), (0.26, -0.22)], back, at=(0, s * 0.12, 0)) for s in (-1, 1)]
    tail = box("tail", (0.24, 0.62, 0.035), (-1.02, 0, 0.0), back, 0.012)
    join("Body", parts + [tail], (0, 0, 0))


@model
def FunctionsGannet():
    """A Cape gannet, 1,3 units long, that flies to the right with its wings half open. The middle of its body is the origin."""
    white, black, yellow, blue = mat("Matte", "F8FAFC"), mat("Matte", "1F2430"), mat("Matte", "EBC05A"), mat("Matte", "9DB6C6")
    body = lathe("body", [(0, -0.5), (0.05, -0.46), (0.12, -0.2), (0.14, 0.05), (0.1, 0.27), (0.07, 0.36), (0, 0.4)], white, seg=14)
    head = lathe("head", [(0.07, 0.33), (0.085, 0.42), (0.06, 0.52), (0, 0.55)], yellow, seg=14)
    beak = lathe("beak", [(0.035, 0.52), (0.02, 0.64), (0, 0.72)], blue, seg=10)
    for o in (body, head, beak):
        o.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    parts = [body, head, beak, blade("tail", [(-0.45, -0.03), (-0.45, 0.05), (-0.72, 0.03), (-0.72, -0.01)], black, 0.12)]
    parts += [ball("eye", 0.014, (0.46, s * 0.068, 0.02), DARK) for s in (-1, 1)]
    for s in (-1, 1):
        inner = blade("inner", [(0.16, 0.05), (-0.16, 0.05), (-0.22, 0.42), (0.02, 0.44)], white, 0.03)
        outer = blade("outer", [(0.02, 0.43), (-0.22, 0.41), (-0.52, 0.86), (-0.42, 0.88)], black, 0.03)
        for o in (inner, outer):
            o.data.transform(Matrix.Rotation(-s * 0.55, 4, "X"))
            o.location = (0, s * 0.03, 0)
        parts += [inner, outer]
    join("Body", parts, (0, 0, 0))


# ---- mirror-inverse
@model
def FunctionsStudio():
    """Room: the mirror room of a science centre. The floor is at z = -6.4, and the wall stands behind the plane."""
    wall, floor, wood = mat("Matte", "E3DDF0"), mat("Matte", "C9A679"), mat("Matte", "B98E5E")
    join("Wall", [box("wall", (90, 0.3, 40), (0, 12, 8), wall), box("skirt", (90, 0.4, 0.8), (0, 11.9, -6.0), mat("Matte", "A79CC4"))] + [box("panel", (5.4, 0.2, 9), (x * 8.0, 11.85, 1.6), mat("Matte", "D3CAE6"), 0.05) for x in range(-5, 6)])
    join("Floor", [box("floor", (90, 34, 0.2), (0, -4, -6.5), floor)] + [box("plank", (90, 0.05, 0.02), (0, y * 1.5 - 20, -6.39), wood) for y in range(22)])
    lights = []
    for x in (-16, -8, 0, 8, 16):
        lights += [tube("cord", 0.03, 6, (x, 8, 12.6), DARK, seg=6), lathe("shade", [(0.12, 9.7), (0.9, 9.0), (0.92, 8.94), (0.1, 9.55)], mat("Paint", "7C3AED"), at=(x, 8, 0), seg=20), ball("bulb", 0.3, (x, 8, 9.1), LAMP)]
    join("Lights", lights)


@model
def FunctionsMirror():
    """A long mirror, 17 units, that stands on the plane along x: its silver faces look up and down. It rises 1,5 towards the viewer."""
    glass, frame = mat("Clear", "BFD8F2"), mat("Metal", "C9CED6")
    join("Glass", [box("glass", (17, 1.5, 0.05), (0, -0.85, 0), glass)], (0, 0, 0))
    join("Frame", [box("low", (17.1, 0.09, 0.13), (0, -0.1, 0), frame, 0.02), box("top", (17.1, 0.09, 0.13), (0, -1.62, 0), frame, 0.02)] + [box("end", (0.09, 1.6, 0.13), (s * 8.55, -0.86, 0), frame, 0.02) for s in (-1, 1)], (0, 0, 0))


# ---- log-ladder
@model
def FunctionsKaroo():
    """Room: a farm in the Karoo. The ground is at z = 0 behind the plane, and is cut open at y = 0.25, with water deep down."""
    veld, soil, clay, rock = mat("Matte", "CDB07A"), mat("Matte", "B27A4B"), mat("Matte", "9A6440"), mat("Matte", "7E5F4C")
    rnd = random.Random(17)
    join("Veld", [box("veld", (170, 62, 0.2), (0, 31.25, -0.1), veld), box("soil", (170, 0.3, 1.4), (0, 0.42, -0.9), soil), box("clay", (170, 0.3, 1.8), (0, 0.42, -2.5), clay), box("rock", (170, 0.3, 30), (0, 0.42, -18.4), rock)] + [box("line", (rnd.uniform(1, 4), 0.32, 0.05), (rnd.uniform(-16, 16), 0.41, rnd.uniform(-6, -0.8)), mat("Matte", "8B5A3A")) for _ in range(26)])
    bush = []
    for _ in range(34):
        x, y, r = rnd.uniform(-34, 34), rnd.uniform(3, 34), rnd.uniform(0.25, 0.6)
        bush.append(from_bmesh("bush", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r), mat("Matte", ("7E8B52", "8E9A5F", "6F7C49")[_ % 3]), at=(x, y, r * 0.5)))
    join("Bushes", bush)
    join("Koppies", [ridge("table", [(-60, 1), (-46, 2), (-40, 8.6), (-20, 9), (-14, 2.4), (-6, 1.2)], (0, 62, 0), mat("Matte", "A9826B")), ridge("cone", [(4, 1), (12, 3), (19, 8), (22, 8.2), (29, 3), (40, 1)], (0, 66, 0), mat("Matte", "B58D74")), ridge("low", rolling(-80, 80, 5, 0.6, 2.2, rnd), (0, 58, 0), mat("Matte", "BE9A76"))])
    house = side_profile("roof", [(-3.2, 0), (3.2, 0), (2.4, 1.7), (-2.4, 1.7)], 4.4, mat("Matte", "6E8F9C"), bevel=0.02)
    house.location = (15.5, 22, 2.6)
    join("Farm", [house, box("home", (5.8, 4, 2.6), (15.5, 22, 1.3), WHITE, 0.03), box("door", (0.8, 0.1, 1.7), (15.5, 19.97, 0.85), mat("Matte", "7B4A2B"))] + [box("window", (0.9, 0.1, 0.9), (15.5 + s * 1.8, 19.97, 1.5), mat("Matte", "4B6E8A")) for s in (-1, 1)] + tree(20, 23, 4.6, mat("Matte", "6E8450"), mat("Matte", "6B4A2F")))
    sky("CDE6F4")
    join("Clouds", cloud(-18, 76, 26, 2.2) + cloud(20, 76, 29, 2.6))


@model
def FunctionsLadder():
    """A steel ladder up a windpump tower. Rungs R-4 to R5 are at z = -4 to 5, and its middle is the origin."""
    steel, rung = mat("Paint", "64748B"), mat("Paint", "F59E0B")
    join("Rails", [box("rail", (0.09, 0.12, 10.6), (x, 0, 0.6), steel, 0.02) for x in (-0.36, 0.36)], (0, 0, 0))
    for k in range(-4, 6):
        bar = tube("rung", 0.055, 0.72, (0, 0, k), rung, "Y", 12)
        bar.data.transform(Matrix.Rotation(math.pi / 2, 4, "Z"))
        join(f"R{k}", [bar], (0, 0, k))
    vanes = []
    for i in range(14):
        v = box("vane", (0.34, 0.03, 0.95), (0, 0, 0.72), STEEL, 0.01)
        v.data.transform(Matrix.Rotation(i * math.tau / 14, 4, "Y") @ Matrix.Translation((0, 0, 0.72)))
        v.location = (0, 0, 0)
        vanes.append(v)
    join("Wheel", vanes + [tube("hub", 0.2, 0.16, (0, 0, 0), DARK, "Y", 16)], (0, 0, 0))
