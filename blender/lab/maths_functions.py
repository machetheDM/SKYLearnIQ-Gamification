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
    """A round dam of radius 1 seen from a drone: 32 plants, called Pad1 to Pad32, float on it. Turn it towards the viewer."""
    join("Bank", [lathe("bank", [(0, -0.06), (1.12, -0.06), (1.13, 0.0), (1.08, 0.05), (1.0, 0.03), (0.98, 0.0), (0, 0.0)], mat("Matte", "C9B27A"), seg=40)])
    join("Water", [tube("water", 0.99, 0.02, (0, 0, 0.012), mat("Paint", "3B8FB5"), seg=40)])
    rnd, places = random.Random(3), [(0.0, 0.0)] + [(0.33 * math.cos(a), 0.33 * math.sin(a)) for a in (i * math.tau / 6 + 0.2 for i in range(6))] + [(0.62 * math.cos(a), 0.62 * math.sin(a)) for a in (i * math.tau / 11 for i in range(11))] + [(0.87 * math.cos(a), 0.87 * math.sin(a)) for a in (i * math.tau / 14 + 0.1 for i in range(14))]
    for i, (x, y) in enumerate(places):
        turn, r = rnd.uniform(0, 6), 0.158 if i < 7 else 0.15 if i < 18 else 0.105

        def leaf(bm, r=r, turn=turn):
            rim = [bm.verts.new((r * math.cos(turn + 0.25 + k * (math.tau - 0.5) / 16), r * math.sin(turn + 0.25 + k * (math.tau - 0.5) / 16), 0)) for k in range(17)]
            mid = bm.verts.new((0, 0, 0.004))
            for a, b in zip(rim, rim[1:]):
                bm.faces.new((mid, a, b))
        parts = [from_bmesh("leaf", leaf, mat("Matte", ("3F8F3A", "4C9C3F", "367F35")[i % 3]), at=(x, y, 0.035))]
        parts += [from_bmesh("bud", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r * 0.28), mat("Matte", "C77DD6"), at=(x, y, 0.05))]
        join(f"Pad{i + 1}", parts, (x, y, 0.035))
