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


@model
def AnalyticalRankYard():
    """Room: the paved yard of a taxi rank from above, 1 unit is 1 m. It is flat and pale from -12 to 12 and -9 to 10. Shops stand at the back and trees at the sides."""
    rnd = random.Random(12)
    parts = [box("land", (120, 120, 0.2), (0, 6, -0.17), mat("Matte", "BCC79A")), box("yard", (31, 24, 0.06), (0, 0.5, -0.05), mat("Matte", "D3D5D3")), box("street", (120, 7, 0.04), (0, -15.5, -0.05), mat("Matte", "8C9299"))]
    for i in range(-5, 6):
        for j in range(-4, 5):
            if rnd.random() < 0.5:
                parts.append(box("slab", (2.7, 2.5, 0.01), (i * 2.8, 0.5 + j * 2.6, -0.018), mat("Matte", rnd.choice(("DADCD9", "CCCFCE", "D8D6CF")))))
    parts += [box("line", (2, 0.16, 0.01), (x, -15.5, -0.02), mat("Matte", "F5F6F7")) for x in range(-40, 41, 5)]
    join("Ground", parts)
    shops = []
    for i, (wall, sign) in enumerate((("F1E3C8", "DC2626"), ("DCE8EC", "2563EB"), ("F3D9C4", "047857"), ("EFE6D2", "D97706"), ("DDE5D5", "7C3AED"))):
        x = -14 + i * 7
        shops += [box("shop", (6.4, 4, 3.2), (x, 17, 1.6), mat("Matte", wall)), box("sign", (5.6, 0.12, 0.7), (x, 14.94, 2.7), mat("Paint", sign)), box("window", (3.2, 0.08, 1.3), (x - 1, 14.96, 1.2), mat("Matte", "5B7F95")), box("door", (1.0, 0.08, 1.9), (x + 1.9, 14.96, 0.95), mat("Matte", "6B4A2F")), box("roof", (6.6, 4.3, 0.15), (x, 17, 3.27), mat("Matte", "9AA3AA"))]
    join("Shops", shops)
    trees = []
    for x, y in [(s * rnd.uniform(18, 25), rnd.uniform(-10, 13)) for s in (-1, 1) for _ in range(9)] + [(rnd.uniform(-34, 34), rnd.uniform(24, 34)) for _ in range(16)]:
        r = rnd.uniform(0.9, 1.5)
        trees += [from_bmesh("tree", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=r), mat("Matte", rnd.choice(("5E7F3C", "6B8A45", "7E9C56"))), at=(x, y, 1.6 + r * 0.5)), tube("trunk", 0.14, 1.7, (x, y, 0.8), mat("Matte", "7A5230"), seg=7)]
    join("Trees", trees)


@model
def AnalyticalPole():
    """A steel pole with a foot. It stands at the origin and is 1 unit high. Stretch the part Pole upwards."""
    join("Pole", [tube("pole", 0.09, 1, (0, 0, 0.5), mat("Paint", "475569"), seg=12)], (0, 0, 0))
    join("Foot", [box("foot", (0.42, 0.42, 0.1), (0, 0, 0.04), mat("Matte", "A3A8AD"), 0.02)])


@model
def AnalyticalTaxi():
    """A white minibus taxi in real size, 4.2 m long. It stands at the origin and looks along x."""
    white, dark = mat("Paint", "F8FAFC"), mat("Matte", "2A3642")
    join("Taxi", [box("low", (4.2, 1.6, 0.65), (0, 0, 0.67), white, 0.08), box("cabin", (3.4, 1.5, 0.95), (-0.35, 0, 1.4), white, 0.1), box("glass", (3.0, 1.52, 0.45), (-0.35, 0, 1.45), dark, 0.03), box("front", (0.05, 1.3, 0.5), (1.36, 0, 1.42), dark), box("stripe", (4.22, 1.62, 0.14), (0, 0, 0.82), mat("Paint", "FACC15")), box("rack", (1.8, 1.1, 0.06), (-0.7, 0, 1.92), mat("Metal", "9CA3AF"))]
         + [tube("wheel", 0.33, 0.22, (a * 1.3, b * 0.72, 0.33), RUBBER, axis="Y", seg=16) for a in (-1, 1) for b in (-1, 1)] + [box("lamp", (0.04, 0.3, 0.16), (2.1, b * 0.55, 0.7), mat("Glow", "FEF3C7")) for b in (-1, 1)])


@model
def AnalyticalExamTower():
    """The control tower of an airfield, with glass all round the top. It stands at the origin and is 1.7 units high, much larger than on the map."""
    white, glass = mat("Paint", "F8FAFC"), mat("Matte", "2F5D7C")
    join("Tower", [tube("foot", 0.42, 0.08, (0, 0, 0.03), mat("Matte", "C5C9CE"), seg=24), lathe("shaft", [(0.2, 0.05), (0.14, 0.4), (0.14, 0.95), (0.3, 1.1)], white, seg=20), lathe("glass", [(0.3, 1.1), (0.38, 1.4)], glass, seg=12), lathe("roof", [(0.42, 1.4), (0.42, 1.46), (0.1, 1.53), (0, 1.53)], mat("Paint", "DC2626"), seg=20), tube("aerial", 0.012, 0.26, (0, 0, 1.64), white, seg=6)]
         + [tube("band", 0.147, 0.09, (0, 0, z), mat("Paint", "DC2626"), seg=20) for z in (0.5, 0.75)])


@model
def AnalyticalExamAircraft():
    """A small aircraft with a propeller, 1.3 units long. Its middle is the origin and it flies along x."""
    white, red, dark = mat("Paint", "F8FAFC"), mat("Paint", "7C3AED"), mat("Matte", "334155")
    body = lathe("body", [(0, -0.62), (0.035, -0.6), (0.06, -0.3), (0.13, 0.05), (0.13, 0.35), (0.08, 0.52), (0, 0.55)], white, seg=16)
    body.rotation_euler = (0, math.pi / 2, 0)
    join("Aircraft", [body, box("wing", (0.26, 1.5, 0.03), (0.14, 0, 0.11), red, 0.01), box("tail", (0.15, 0.5, 0.025), (-0.55, 0, 0.03), red, 0.01), box("fin", (0.16, 0.025, 0.24), (-0.56, 0, 0.14), red, 0.01), box("cabin", (0.24, 0.17, 0.12), (0.2, 0, 0.08), dark, 0.03),
                      box("propeller", (0.015, 0.5, 0.045), (0.57, 0, 0), dark), *[pipe("leg", [(0.15, s * 0.08, -0.08), (0.17, s * 0.2, -0.22)], 0.012, dark, 5) for s in (-1, 1)], *[tube("wheel", 0.05, 0.03, (0.17, s * 0.21, -0.23), RUBBER, axis="Y", seg=12) for s in (-1, 1)]])


@model
def AnalyticalExamDrone():
    """A drone with four rotors on a small round pad. It stands at the origin and is 0.8 units wide."""
    dark, red = mat("Matte", "334155"), mat("Paint", "BE123C")
    parts = [tube("pad", 0.46, 0.03, (0, 0, 0.0), mat("Matte", "E5E7EB"), seg=28), box("body", (0.24, 0.17, 0.09), (0, 0, 0.2), red, 0.03), *[pipe("skid", [(-0.13, s * 0.1, 0.03), (0.13, s * 0.1, 0.03)], 0.012, dark, 5) for s in (-1, 1)]]
    for x in (-0.24, 0.24):
        for y in (-0.24, 0.24):
            parts += [pipe("arm", [(0, 0, 0.21), (x, y, 0.23)], 0.018, dark, 6), tube("rotor", 0.15, 0.012, (x, y, 0.27), mat("Matte", "94A3B8"), seg=18), tube("motor", 0.03, 0.08, (x, y, 0.24), dark, seg=8), pipe("leg", [(x * 0.4, y * 0.35, 0.18), (x * 0.45, y * 0.42, 0.03)], 0.01, dark, 5)]
    join("Drone", parts)


@model
def AnalyticalExamPipe():
    """A concrete pipe with an outer radius of 1. The middle of its front end is the origin, and it lies 2.6 units back along y."""
    pale, dark = mat("Matte", "C9CDD1"), mat("Matte", "7C858E")
    pipe_ = lathe("pipe", [(0.82, 0), (1, 0), (1, 2.6), (0.82, 2.6), (0.82, 0)], pale, seg=64, smooth=False)
    inside = lathe("inside", [(0.815, 2.6), (0.815, 0.01)], dark, seg=64)
    parts = [pipe_, inside]
    for part in parts:
        part.rotation_euler = (-math.pi / 2, 0, 0)
    join("Pipe", parts)


@model
def AnalyticalExamBlock():
    """A wooden block, 1 wide, 1 high and 2.4 deep. It stands on z = 0 with its front at the origin. Stretch the part Block."""
    join("Block", [box("block", (1, 2.4, 1), (0, 1.25, 0.5), mat("Matte", "A97B4A"))], (0, 0, 0))


@model
def AnalyticalExamBeam():
    """A steel I-beam along x, 1 unit long. Its lower side starts at the origin. Stretch the part Beam along x."""
    steel = mat("Paint", "C2552D")
    join("Beam", [box("flange", (1, 0.34, 0.05), (0.5, 0.2, z), steel) for z in (0.025, 0.335)] + [box("web", (1, 0.05, 0.28), (0.5, 0.2, 0.18), steel)], (0, 0, 0))


# ---- exam-analytical-two-circles: spotlights on a stage, 1 unit is 50 cm ---------------------------------------------------
@model
def AnalyticalExamStage():
    """The stage of a school hall: a wooden floor at z = -0.03, 44 wide, with red curtains at the back (y = 12) and the dark hall in front. Its middle is the origin."""
    rnd = random.Random(11)
    boards = [box("board", (44, 1.16, 0.3), (0, -10.8 + i * 1.2, -0.2), mat("Matte", rnd.choice(("D9BC8C", "D3B483", "DEC394"))), 0.02) for i in range(20)]
    join("Floor", boards + [box("front", (44, 0.3, 2.4), (0, -11.6, -1.25), mat("Matte", "7A5634")), box("hall", (140, 90, 0.2), (0, 0, -2.6), mat("Matte", "3B4252"))])
    folds, x = [], -22.0
    while x < 22:
        folds.append(tube("fold", 0.62, 13, (x + 0.5, 12.6, 6.3), mat("Matte", rnd.choice(("A61E2E", "B3263A", "99192A"))), seg=10))
        x += 0.95
    join("Curtain", folds + [box("top", (45, 0.8, 2.2), (0, 12.0, 13.4), mat("Matte", "7F1424"), 0.1)])
    join("Chairs", [box("chair", (1.0, 0.9, 0.9), (-18 + i * 1.5, -18 - 2.6 * j, -2.0), mat("Matte", "64748B"), 0.1) for i in range(25) for j in range(3)])


@model
def AnalyticalExamSpotlight():
    """A stage light that hangs 11 above the floor and shines straight down. Its circle on the floor has a radius of 1: stretch the part Light along x and z."""
    dark = mat("Matte", "1F2937")
    join("Lamp", [tube("body", 0.5, 1.1, (0, 0, 11.5), dark, seg=20), lathe("rim", [(0.5, 11.0), (0.66, 10.8), (0.62, 10.8), (0.46, 11.0)], dark, seg=20), tube("lens", 0.45, 0.06, (0, 0, 10.98), mat("Glow", "FEF3C7"), seg=20), box("hook", (0.12, 0.12, 0.6), (0, 0, 12.3), STEEL)])
    join("Light", [lathe("light", [(0.12, 10.9), (1, 0.03)], mat("Glass", "FDE68A"), seg=48)], (0, 0, 0))


@model
def AnalyticalExamRail():
    """The rail above the stage on which the lights move. It lies along x, 44 long, at z = 12.6."""
    join("Rail", [pipe("rail", [(-22, y, z), (22, y, z)], 0.07, STEEL, 8) for y, z in ((-0.3, 12.6), (0.3, 12.6), (0, 13.1))] + [pipe("strut", [(-22 + i, -0.3, 12.6), (-21.5 + i, 0, 13.1), (-21 + i, 0.3, 12.6)], 0.035, STEEL, 5) for i in range(43)])


@model
def AnalyticalExamDancer():
    """A dancer with one arm up, 3.2 high (1,6 m on this stage). The dancer stands at the origin."""
    skin, top, skirt = mat("Matte", "7A4B2E"), mat("Matte", "7C3AED"), mat("Matte", "F59E0B")
    parts = [lathe("skirt", [(0.75, 1.25), (0.3, 1.95), (0.2, 2.0)], skirt, seg=20), lathe("chest", [(0.2, 1.95), (0.27, 2.3), (0.22, 2.55), (0.07, 2.62), (0.07, 2.75)], top, seg=16), ball("head", 0.23, (0, 0, 2.92), skin), ball("hair", 0.235, (0, 0.05, 2.99), BLACK), ball("bun", 0.1, (0, 0.14, 3.24), BLACK)]
    parts += [pipe("arm", [(-0.2, 0, 2.5), (-0.55, 0, 2.85), (-0.35, 0, 3.4)], 0.065, skin, 8), pipe("arm", [(0.2, 0, 2.5), (0.6, 0, 2.3), (0.95, -0.1, 2.5)], 0.065, skin, 8), pipe("leg", [(-0.1, 0, 1.5), (-0.1, 0, 0.06)], 0.09, skin, 8), pipe("leg", [(0.1, 0, 1.5), (0.4, 0.1, 0.85), (0.02, 0.05, 0.6)], 0.09, skin, 8)]
    join("Dancer", parts)


# ---- exam-analytical-tangent-length: a round bale in low sunlight. The plane stands upright at y = 0, and the bale has a radius of 3 -------------
@model
def AnalyticalExamField():
    """Room: a mown field in the Free State, cut open at y = 0 so that the soil under the ground shows. The ground is at z = 0, behind y = 0."""
    rnd = random.Random(21)
    parts = [box("field", (150, 90, 0.2), (0, 45.2, -0.1), mat("Matte", "D9BE6B")), box("soil", (150, 1, 12), (0, 0.72, -6.2), mat("Matte", "8A6242")), box("turf", (150, 0.02, 0.22), (0, 0.19, -0.11), mat("Matte", "A98F45"))]
    parts += [box("row", (150, 0.5, 0.05), (0, 2.5 + i * 2.2, 0.0), mat("Matte", rnd.choice(("CDB05C", "E2C97C")))) for i in range(20)]
    join("Ground", parts)
    join("Stones", [ball("stone", rnd.uniform(0.07, 0.2), (rnd.uniform(-26, 26), 0.22, rnd.uniform(-6, -0.7)), mat("Matte", "A67C58")) for _ in range(60)])
    straw, end = mat("Matte", "D2A648"), mat("Matte", "E3C06A")
    far = []
    for x, y in ((-19, 26), (-9, 34), (3, 28), (13, 37), (23, 25)):
        far += [tube("bale", 1.5, 2.2, (x, y, 1.5), straw, axis="Y", seg=20), tube("end", 1.35, 2.24, (x, y, 1.5), end, axis="Y", seg=20)]
    join("Bales", far)
    # The flat mountains of the eastern Free State.
    hills, x = [], -80
    while x < 80:
        w, h = rnd.uniform(13, 24), rnd.uniform(5, 10)
        hills.append(lathe("hill", [(w * 0.75, -0.2), (w * 0.52, h * 0.5), (w * 0.44, h * 0.62), (w * 0.42, h), (0, h)], mat("Matte", rnd.choice(("9C9A7B", "A6A07C", "8F947C"))), at=(x, 96 + rnd.uniform(-6, 6), 0), seg=16))
        x += w * 0.8
    join("Hills", hills)


@model
def AnalyticalExamBale():
    """A round bale of hay with a radius of 1, 1.5 deep. The middle of its front end is the origin. It turns about z in the lab."""
    straw, pale, dark = mat("Matte", "D2A648"), mat("Matte", "E6C675"), mat("Matte", "B98C35")
    parts = [tube("side", 1.0, 1.5, (0, 0.77, 0), straw, axis="Y", seg=64), tube("end", 0.985, 0.02, (0, 0.012, 0), pale, axis="Y", seg=64)]
    # The rolled hay shows as a spiral on the end.
    turn = [((0.06 + 0.9 * i / 170) * math.cos(i * math.tau / 26), -0.002, (0.06 + 0.9 * i / 170) * math.sin(i * math.tau / 26)) for i in range(171)]
    join("Bale", parts + [pipe("roll", turn, 0.009, dark, 5)] + [tube("net", 1.004, 0.03, (0, y, 0), mat("Matte", "E7E2C8"), axis="Y", seg=64) for y in (0.3, 0.6, 0.9, 1.2)], (0, 0, 0))


@model
def AnalyticalExamShade():
    """The shadow on the ground: 1 long to the right, from the origin, and 4.5 deep. Stretch the part Shade along x."""
    join("Shade", [box("shade", (1, 4.5, 0.03), (0.5, 2.5, 0.035), mat("Flat", "8F7A3E"))], (0, 0, 0))


@model
def AnalyticalExamSun():
    """The low sun, with a radius of 1. Its middle is the origin."""
    join("Sun", [ball("sun", 1, (0, 0, 0), mat("Flat", "FDBA3B")), tube("glow", 1.3, 0.02, (0, 0.6, 0), mat("Flat", "FDE9A9"), axis="Y", seg=40)])


@model
def AnalyticalExamSwallow():
    """A flying swallow, 1.5 wide, seen from below and in front. Its middle is the origin."""
    blue, white, rust = mat("Matte", "1E3A5F"), mat("Matte", "F8FAFC"), mat("Matte", "B45309")
    body = lathe("body", [(0, -0.42), (0.06, -0.3), (0.12, 0), (0.1, 0.22), (0.05, 0.36), (0, 0.42)], white, seg=14)
    body.rotation_euler = (0, math.pi / 2, 0)
    wings = [side_profile("wing", [(-0.12, 0.02), (0.14, 0.02), (0.02, 0.34), (-0.34, 0.74), (-0.2, 0.36)], 0.02, blue, bevel=0.004), side_profile("wing2", [(-0.1, -0.02), (0.12, -0.02), (0.0, -0.22), (-0.26, -0.42), (-0.16, -0.2)], 0.02, blue, bevel=0.004)]
    tail = [side_profile("tail", [(-0.36, 0.03), (-0.36, -0.03), (-0.72, s * 0.17), (-0.6, s * 0.06)], 0.02, blue, bevel=0.004) for s in (-1, 1)]
    join("Swallow", [body, ball("head", 0.1, (0.36, 0, 0.02), blue), ball("throat", 0.075, (0.4, -0.03, -0.03), rust)] + wings + tail)


# ---- exam-analytical-semicircle: the floor of a round hall, 1 unit is 1 m ------------------------------------------------------------------
@model
def AnalyticalExamSite():
    """Room: a building site in the eastern Free State. The land is flat at z = -0.03. A finished hut, sand and bricks stand outside x = -15 to 15 and y = -11 to 11, sandstone hills far behind."""
    rnd = random.Random(33)
    parts = [box("veld", (170, 170, 0.2), (0, 30, -0.17), mat("Matte", "B7BF7E")), box("site", (36, 27, 0.05), (0, 0, -0.055), mat("Matte", "D8C7A0"))]
    parts += [box("track", (4.5, 40, 0.03), (11, -33, -0.055), mat("Matte", "C9B78E"))]
    join("Ground", parts)
    wall, thatch, dark = mat("Matte", "E8CFA6"), mat("Matte", "9A7B45"), mat("Matte", "5B3F2A")
    huts = []
    for x, y, r in ((-14, 21, 3.6), (-5, 25, 2.9)):
        huts += [tube("wall", r, 2.5, (x, y, 1.25), wall, seg=36), tube("band", r + 0.02, 0.5, (x, y, 0.3), mat("Matte", "B4532F"), seg=36), lathe("roof", [(r * 1.22, 2.25), (r * 0.62, 4.0), (0.12, 5.3), (0, 5.4)], thatch, at=(x, y, 0), seg=32), box("door", (1.0, 0.2, 2.0), (x, y - r, 1.0), dark), box("window", (0.7, 0.2, 0.6), (x + r * 0.62, y - r * 0.79, 1.5), dark)]
    join("Huts", huts)
    heaps = [lathe("sand", [(2.6, 0), (1.5, 0.9), (0.5, 1.45), (0, 1.5)], mat("Matte", "D9B777"), at=(14, 16.5, 0), seg=20), lathe("stone", [(1.8, 0), (1.0, 0.7), (0, 1.0)], mat("Matte", "9CA3AF"), at=(18.2, 15.5, 0), seg=9, smooth=False)]
    heaps += [box("bricks", (0.62, 0.5, 0.28), (5 + i * 0.66, 17 + j * 0.54, 0.14 + k * 0.3), mat("Matte", rnd.choice(("B4532F", "A94A2B", "C1623B")))) for i in range(5) for j in range(2) for k in range(4 - (i == 4))]
    join("Heaps", heaps)
    trees = []
    for x, y in [(s * rnd.uniform(24, 38), rnd.uniform(-10, 26)) for s in (-1, 1) for _ in range(8)] + [(rnd.uniform(-50, 50), rnd.uniform(36, 55)) for _ in range(16)]:
        r = rnd.uniform(1.2, 2.2)
        trees += [from_bmesh("tree", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=r), mat("Matte", rnd.choice(("5E7F3C", "6B8A45", "7E9C56"))), at=(x, y, 1.6 + r * 0.5)), tube("trunk", 0.16, 1.8, (x, y, 0.9), mat("Matte", "7A5230"), seg=7)]
    join("Trees", trees)
    hills, x = [], -85
    while x < 85:
        w, h = rnd.uniform(13, 22), rnd.uniform(7, 13)
        hills.append(lathe("hill", [(w * 0.8, -0.2), (w * 0.55, h * 0.45), (w * 0.47, h * 0.55), (w * 0.44, h), (0, h * 1.02)], mat("Matte", rnd.choice(("D0B283", "C5A878", "B9A47F"))), at=(x, 100 + rnd.uniform(-6, 6), 0), seg=16))
        x += w * 0.85
    join("Hills", hills)


@model
def AnalyticalExamRing():
    """The first bricks of a round wall: the inner side has a radius of 1, and it is 1 high. Stretch the part Ring: x and z with the radius, y with the height."""
    rnd = random.Random(8)
    parts = []
    for k in range(3):
        for i in range(34):
            a = (i + 0.5 * (k % 2)) * math.tau / 34
            b = box("brick", (0.06, 0.172, 0.31), (1.031 * math.cos(a), 1.031 * math.sin(a), 0.16 + k / 3), mat("Matte", rnd.choice(("B4532F", "A94A2B", "C1623B", "B85C38"))))
            b.rotation_euler = (0, 0, a)
            parts.append(b)
    join("Ring", parts, (0, 0, 0))


@model
def AnalyticalExamBuildersSquare():
    """A large builder's square of wood that lies flat. Its corner is the origin, and its arms lie along x and y, 2.2 long, outside the angle."""
    wood, dark = mat("Matte", "E08A1E"), mat("Matte", "7A4A12")
    parts = [box("arm", (2.5, 0.3, 0.09), (0.95, -0.15, 0.06), wood), box("arm", (0.3, 2.5, 0.09), (-0.15, 0.95, 0.06), wood)]
    parts += [box("mark", (0.03, 0.13, 0.012), (0.2 * i, -0.07, 0.107), dark) for i in range(1, 11)] + [box("mark", (0.13, 0.03, 0.012), (-0.07, 0.2 * i, 0.107), dark) for i in range(1, 11)]
    join("Square", parts)


@model
def AnalyticalExamStoneWall():
    """One metre of a low garden wall of sandstone. It lies along x from the origin, its face is at y = 0 and it goes back to y = 0.4."""
    rnd = random.Random(4)
    parts = [box("core", (1, 0.34, 0.5), (0.5, 0.2, 0.25), mat("Matte", "BFA57A"))]
    for k in range(3):
        x = 0.0
        while x < 0.98:
            w = min(rnd.uniform(0.22, 0.4), 1 - x)
            parts.append(box("stone", (w - 0.02, 0.4, 0.17), (x + w / 2, 0.2, 0.09 + k * 0.185), mat("Matte", rnd.choice(("D9BE8E", "CDAF7C", "E2CB9F", "C4A46F"))), 0.015))
            x += w
    join("Wall", parts)


# ---- exam-analytical-kite: a school garden with a sprinkler, 1 unit is 1 m ----------------------------------------------------------------
@model
def AnalyticalExamSchoolGarden():
    """Room: the grounds of a school in the North West. The lawn is flat at z = -0.03. Classrooms stand behind y = 17, thorn trees at the sides."""
    rnd = random.Random(17)
    parts = [box("veld", (170, 170, 0.2), (0, 30, -0.18), mat("Matte", "D3C48B")), box("lawn", (42, 32, 0.05), (0, 0, -0.055), mat("Matte", "B9CC8E")), box("yard", (60, 14, 0.04), (0, 23, -0.055), mat("Matte", "D9CDB4"))]
    join("Ground", parts)
    wall, roof, glass, door = mat("Matte", "C98B5E"), mat("Matte", "7D8F69"), mat("Matte", "5B7F95"), mat("Matte", "1F5F8B")
    rooms = []
    for k, x in enumerate((-15, 0, 15)):
        rooms += [box("room", (13.6, 6, 3), (x, 24, 1.5), wall, 0.05), side_profile("roof", [(-3.7, 0), (3.7, 0), (0, 1.5)], 14.4, roof, bevel=0.02), box("sill", (13.7, 0.2, 0.25), (x, 20.95, 0.9), mat("Matte", "E9DCC3"))]
        rooms[-2].rotation_euler = (0, 0, math.pi / 2)
        rooms[-2].location = (x, 24, 3)
        rooms += [box("window", (1.7, 0.1, 1.1), (x - 5.2 + i * 2.6, 20.96, 1.7), glass) for i in (0, 1, 3, 4)] + [box("door", (1.1, 0.12, 2.1), (x, 20.95, 1.05), door)]
    join("School", rooms)
    trees = []
    for x, y in [(s * rnd.uniform(25, 36), rnd.uniform(-10, 14)) for s in (-1, 1) for _ in range(5)] + [(rnd.uniform(-50, 50), rnd.uniform(36, 60)) for _ in range(16)]:
        r = rnd.uniform(1.6, 2.6)
        trees += [lathe("tree", [(0, 2.6), (r, 2.9), (r * 0.8, 3.5), (0, 3.9)], mat("Matte", rnd.choice(("7C8F45", "6B8A45", "8A9A50"))), at=(x, y, 0), seg=12), tube("trunk", 0.14, 2.8, (x, y, 1.4), mat("Matte", "7A5230"), seg=7)]
    join("Trees", trees)


@model
def AnalyticalExamSprinkler():
    """A lawn sprinkler on a stand, 0.9 high. It stands at the origin."""
    green, dark = mat("Paint", "1D4ED8"), mat("Matte", "334155")
    join("Sprinkler", [pipe("leg", [(0, 0, 0.6), (0.34 * math.cos(a), 0.34 * math.sin(a), 0)], 0.035, dark, 6) for a in (0.3, 2.4, 4.5)] + [tube("stem", 0.05, 0.5, (0, 0, 0.6), dark, seg=10), tube("head", 0.13, 0.12, (0, 0, 0.88), green, seg=16), ball("cap", 0.09, (0, 0, 0.95), green)])


@model
def AnalyticalExamJet():
    """A jet of water that leaves the origin 0.9 high and lands 1 away on the x-axis. Stretch the part Jet along x."""
    way = [(i / 24, 0.9 + 1.9 * (i / 24) - 2.8 * (i / 24) ** 2) for i in range(25)]
    water = mat("Flat", "7DD3FC")
    join("Jet", [pipe("water", [(x, 0, max(0.02, z)) for x, z in way], 0.045, water, 6)] + [pipe("spray", [(x, s * 0.10 * x, max(0.02, z * 0.93)) for x, z in way[6:]], 0.025, water, 5) for s in (-1, 1)], (0, 0, 0))


@model
def AnalyticalExamPlants():
    """A clump of spinach and marigolds, 0.7 wide and 0.45 high. It stands at the origin."""
    rnd = random.Random(3)
    leaf, gold = mat("Matte", "3F8F46"), mat("Matte", "F59E0B")
    parts = []
    for i in range(9):
        a, d = i * 2.4, 0.09 + 0.03 * i
        parts.append(lathe("leaf", [(0.03, 0), (0.12, 0.16), (0.09, 0.28), (0, 0.36)], leaf if i % 2 else mat("Matte", "5BA552"), at=(d * math.cos(a), d * math.sin(a), 0), seg=7))
        if i % 3 == 0:
            parts.append(ball("flower", 0.075, (d * 1.1 * math.cos(a + 0.8), d * 1.1 * math.sin(a + 0.8), 0.36 + rnd.uniform(0, 0.06)), gold))
    join("Plants", parts)


@model
def AnalyticalExamLemonTree():
    """A young lemon tree, 2.4 high. It stands at the origin."""
    rnd = random.Random(6)
    parts = [tube("trunk", 0.08, 1.2, (0, 0, 0.6), mat("Matte", "7A5230"), seg=8)]
    for x, y, z, r in ((0, 0, 1.75, 0.68), (0.35, 0.1, 1.5, 0.42), (-0.35, -0.12, 1.52, 0.44)):
        parts.append(from_bmesh("crown", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=r), mat("Matte", "4F8A3C"), at=(x, y, z)))
    for _ in range(16):
        a, t = rnd.uniform(0, math.tau), rnd.uniform(-0.5, 0.8)
        parts.append(ball("lemon", 0.075, (0.67 * math.cos(a) * math.cos(t), 0.67 * math.sin(a) * math.cos(t), 1.75 + 0.67 * math.sin(t)), mat("Matte", "FACC15")))
    join("Tree", parts)


# ---- exam-analytical-inclination: an old gold mine, cut open at y = 0. The plane stands upright at y = 0, and the ground is at z = 0 -------------
@model
def AnalyticalExamMine():
    """Room: green hills near Barberton with an old mine, cut open at y = 0 so that the rock under the ground shows. The ground is at z = 0, behind y = 0.2."""
    rnd = random.Random(33)
    parts = [box("land", (170, 90, 0.2), (0, 45.2, -0.1), mat("Matte", "9DB26E")), box("turf", (170, 0.03, 0.2), (0, 0.19, -0.1), mat("Matte", "6F8A48"))]
    top = 0.0
    for deep, colour in ((0.7, "C9A06E"), (1.9, "D8BE97"), (2.1, "CDB48F"), (2.4, "BFA98C"), (12, "B09C84")):
        parts.append(box("rock", (170, 1, deep), (0, 0.72, top - deep / 2), mat("Matte", colour)))
        top -= deep
    join("Ground", parts)
    join("Stones", [ball("stone", rnd.uniform(0.05, 0.14), (rnd.uniform(-24, 24), 0.23, rnd.uniform(-7, -0.8)), mat("Matte", rnd.choice(("A98C68", "9C8465", "E2CFAF")))) for _ in range(70)])
    trees = []
    for _ in range(46):
        x, y, r = rnd.uniform(-42, 42), rnd.uniform(16, 44), rnd.uniform(0.6, 1.2)
        trees += [from_bmesh("tree", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r), mat("Matte", rnd.choice(("5E7F3C", "6B8A45", "4F7037"))), at=(x, y, r * 1.1)), tube("trunk", 0.1, r * 0.7, (x, y, r * 0.3), mat("Matte", "7A5230"), seg=6)]
    join("Trees", trees)
    hills, x = [], -90
    while x < 90:
        w, h = rnd.uniform(15, 26), rnd.uniform(5, 10)
        hills.append(lathe("hill", [(w * 0.8, -0.2), (w * 0.5, h * 0.45), (w * 0.24, h * 0.85), (0, h)], mat("Matte", rnd.choice(("7F9A64", "8BA56E", "759060"))), at=(x, 92 + rnd.uniform(-8, 8), 0), seg=16))
        x += w * 0.7
    join("Hills", hills)


@model
def AnalyticalExamHeadgear():
    """The steel frame that carries a sloping track from the ground at (-1, 0) up to the origin's top at (0, 1). Stretch the part Frame. The part Wheel is a wheel at its own middle."""
    steel, dark, parts = mat("Paint", "64748B"), mat("Paint", "475569"), []
    for y in (0.35, 1.05):
        parts += [pipe("beam", [(-1, y, 0), (0, y, 1)], 0.018, steel, 6), pipe("post", [(0, y, 0), (0, y, 1.12)], 0.018, steel, 6), pipe("back", [(0.3, y, 0), (0, y, 1.12)], 0.018, steel, 6)]
        for i in (1, 2, 3):
            parts += [pipe("leg", [(-i / 4, y, 0), (-i / 4, y, 1 - i / 4)], 0.012, dark, 5), pipe("brace", [(-i / 4, y, 0), (-(i - 1) / 4, y, 1 - (i - 1) / 4 if i > 1 else 0.75)], 0.008, dark, 5)]
    join("Frame", parts, (0, 0, 0))
    wheel = [tube("rim", 0.42, 0.06, (0, 0, 0), mat("Paint", "B91C1C"), axis="Y", seg=28), tube("face", 0.34, 0.07, (0, 0, 0), mat("Matte", "E5E7EB"), axis="Y", seg=28)]
    wheel += [box("spoke", (0.7, 0.08, 0.05), (0, 0, 0), mat("Paint", "B91C1C")), box("spoke", (0.05, 0.08, 0.7), (0, 0, 0), mat("Paint", "B91C1C")), tube("hub", 0.08, 0.12, (0, 0, 0), dark, axis="Y", seg=12)]
    join("Wheel", wheel, (0, 0, 0))


@model
def AnalyticalExamSkip():
    """A steel box on four wheels, 1 long, that runs up a sloping track along x. The track is at z = 0, and the skip is full of rock."""
    red, dark, rock = mat("Paint", "D97706"), mat("Matte", "334155"), mat("Matte", "8B7355")
    body = side_profile("body", [(-0.46, 0.1), (0.4, 0.1), (0.5, 0.52), (-0.5, 0.52)], 0.5, red, bevel=0.02)
    join("Skip", [body, box("rim", (1.04, 0.54, 0.05), (0, 0, 0.52), dark, 0.01)] + [tube("wheel", 0.1, 0.07, (sx * 0.3, sy * 0.24, 0.08), dark, axis="Y", seg=14) for sx in (-1, 1) for sy in (-1, 1)]
         + [ball("rock", r, (x, y, 0.55), rock) for x, y, r in ((-0.3, 0, 0.15), (-0.08, 0.06, 0.17), (0.16, -0.04, 0.16), (0.34, 0.05, 0.12))])


@model
def AnalyticalExamDrill():
    """A drilling rig. The hole is at the origin. The part Mast is 1 high and points up; turn it about y, and stretch it. The part Rig is the machine behind it."""
    yellow, dark, steel = mat("Paint", "EAB308"), mat("Matte", "334155"), mat("Metal", "9CA3AF")
    join("Rig", [box("body", (1.5, 0.8, 0.42), (0, 1.25, 0.5), yellow, 0.04), box("cabin", (0.5, 0.7, 0.5), (0.42, 1.25, 0.92), yellow, 0.04), box("glass", (0.36, 0.72, 0.28), (0.44, 1.25, 0.98), dark)]
         + [box("track", (1.7, 0.24, 0.32), (0, 1.25 + s * 0.42, 0.16), dark, 0.1) for s in (-1, 1)] + [tube("wheel", 0.09, 0.26, (x, 0.83, 0.16), steel, axis="Y", seg=12) for x in (-0.6, -0.2, 0.2, 0.6)], (0, 0, 0))
    join("Mast", [box("rail", (0.05, 0.05, 1), (s * 0.13, 0.42, 0.5), yellow) for s in (-1, 1)] + [pipe("brace", [(-0.13 * (1 if i % 2 else -1), 0.42, i / 7), (0.13 * (1 if i % 2 else -1), 0.42, (i + 1) / 7)], 0.014, yellow, 5) for i in range(7)]
         + [box("head", (0.32, 0.3, 0.1), (0, 0.32, 0.93), dark, 0.01)], (0, 0, 0))


@model
def AnalyticalExamRefuge():
    """A refuge chamber: a small room cut out of the rock, with a green sign and a lamp. The middle of its floor is the origin; it is 1.3 wide and stands behind y = 0.1."""
    join("Refuge", [box("dark", (1.4, 0.06, 0.95), (0, 0.2, 0.43), mat("Matte", "4B5563"), 0.02), box("wall", (1.24, 0.03, 0.8), (0, 0.16, 0.42), mat("Matte", "F1F5F9")), box("door", (0.34, 0.03, 0.58), (-0.3, 0.13, 0.3), mat("Paint", "16A34A")), box("sign", (0.42, 0.03, 0.2), (0.3, 0.13, 0.62), mat("Paint", "16A34A")),
                    box("bar", (0.26, 0.02, 0.06), (0.3, 0.11, 0.62), mat("Matte", "FFFFFF")), box("bar", (0.06, 0.02, 0.14), (0.3, 0.11, 0.62), mat("Matte", "FFFFFF")), box("bench", (0.5, 0.05, 0.08), (0.3, 0.12, 0.2), mat("Matte", "A97B4A"))])


# ---- the pattern for shweshwe cloth --------------------------------------------------------------------------------------------
@model
def AnalyticalExamPatternTable():
    """Room: the work table of a cloth designer, covered with printed blue cloth. The cloth is at z = -0.12. Put a sheet of paper on it at the origin."""
    blue, dark, white = mat("Matte", "27408B"), mat("Matte", "1D2F6B"), mat("Matte", "F4F1E6")
    join("Cloth", [box("cloth", (90, 70, 0.1), (0, 0, -0.18), blue)] + [box("band", (90, 0.5, 0.012), (0, y * 5.0, -0.122), dark) for y in range(-6, 7)])
    dots = []
    for i in range(-8, 9):
        for j in range(-9, 10):
            x, y = i * 2.0 + (j % 2), j * 1.25 + 0.6
            if abs(x) < 8.2 and abs(y) < 6.6:
                continue
            dots.append(tube("dot", 0.24, 0.02, (x, y, -0.115), white, axis="Z", seg=9))
            dots += [box("bead", (0.12, 0.12, 0.02), (x + 0.45 * math.cos(k * math.tau / 5), y + 0.45 * math.sin(k * math.tau / 5), -0.115), white, 0) for k in range(5)]
    join("Print", dots)
