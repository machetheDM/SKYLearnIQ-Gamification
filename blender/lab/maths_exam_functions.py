"""Models that only the Mathematics exam problems of the topic Functions need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


# ---- the zip line over the valley -----------------------------------------------------------------------------------------
@model
def FunctionsExamRider():
    """A person in a harness who hangs from a cable at the origin, 1.9 units high. Turn the part Wheels to lie along the cable."""
    dark, steel, skin = mat("Paint", "334155"), mat("Metal", "C9CED6"), mat("Matte", "7A4B2E")
    shirt, trousers, shoe, helmet = mat("Matte", "EA580C"), mat("Matte", "1E3A5F"), mat("Matte", "F4F4EE"), mat("Paint", "FACC15")
    join("Wheels", [box("plate", (0.5, 0.06, 0.13), (0, -0.05, -0.03), dark, 0.02)] + [tube("wheel", 0.08, 0.08, (x, 0, 0.04), steel, "Y", 14) for x in (-0.15, 0.15)], (0, 0, 0))
    parts = [pipe("strap", [(0, 0, -0.08), (0, 0.02, -1.12)], 0.022, mat("Matte", "1B1512"), 6), box("bar", (0.52, 0.05, 0.05), (0, 0, -0.42), dark, 0.01)]
    parts += [ball("head", 0.14, (0, -0.02, -0.68), skin), lathe("helmet", [(0.165, 0), (0.16, 0.06), (0.12, 0.13), (0.05, 0.165), (0, 0.17)], helmet, at=(0, -0.02, -0.67), seg=18)]
    parts += [lathe("body", [(0, -0.46), (0.17, -0.46), (0.18, -0.28), (0.2, -0.08), (0.14, 0.0), (0, 0.02)], shirt, at=(0, 0, -0.86), seg=16)]
    for s in (-1, 1):
        parts += [pipe("arm", [(s * 0.17, 0, -0.93), (s * 0.27, -0.03, -0.72), (s * 0.2, 0, -0.44)], 0.05, shirt, 8), ball("hand", 0.06, (s * 0.2, 0, -0.42), skin)]
        parts += [pipe("leg", [(s * 0.09, 0, -1.27), (s * 0.13, -0.2, -1.4), (s * 0.12, -0.12, -1.78)], 0.075, trousers, 8), box("shoe", (0.13, 0.24, 0.1), (s * 0.12, -0.17, -1.84), shoe, 0.03)]
    parts += [pipe("harness", [(-0.17, -0.06, -1.24), (0, -0.19, -1.18), (0.17, -0.06, -1.24)], 0.03, mat("Paint", "DC2626"), 6)]
    join("Body", parts, (0, 0, 0))


# ---- the garden with two paths --------------------------------------------------------------------------------------------
@model
def FunctionsExamGarden():
    """Room: a botanical garden on flat land. The lawn is at z = 0 and is empty for 14 units around the origin."""
    rnd, bark = random.Random(12), mat("Matte", "6B4A2F")
    join("Ground", [box("lawn", (220, 160, 0.2), (0, 20, -0.14), mat("Matte", "9CC070"))])
    trees = []
    for i in range(15):
        x, y, h = -35 + i * 5 + rnd.uniform(-1, 1), rnd.uniform(17, 24), rnd.uniform(4.5, 7)
        trees.append(tube("trunk", 0.22, h * 0.6, (x, y, h * 0.3), bark, seg=8))
        trees += [ball("crown", rnd.uniform(1.1, 1.7), (x + rnd.uniform(-0.9, 0.9), y + rnd.uniform(-0.9, 0.9), h * 0.72 + rnd.uniform(-0.6, 0.9)), mat("Matte", ("5C8C3F", "4E7F3A", "6B9A48")[i % 3])) for _ in range(4)]
    join("Trees", trees)
    house = side_profile("roof", [(-3.4, 0), (3.4, 0), (0, 2.2)], 13, mat("Matte", "4B7F78"), bevel=0.02)
    house.rotation_euler, house.location = (0, 0, math.pi / 2), (7, 30, 3)
    join("House", [box("wall", (12, 6, 3), (7, 30, 1.5), mat("Matte", "F3E7CF"), 0.03), house] + [box("window", (1.4, 0.1, 1.3), (x, 26.97, 1.7), mat("Matte", "4B6E8A")) for x in (3, 5.6, 8.4, 11)])
    join("Sky", [box("sky", (340, 0.1, 190), (0, 90, 40), mat("Flat", "CBE7F5"))])


@model
def FunctionsExamAgapanthus():
    """An agapanthus, 0.6 high, on z = 0. The part Flower can take any colour."""
    leaf, parts = mat("Matte", "3E8E41"), []
    for i in range(6):
        t = i * math.tau / 6
        parts.append(pipe("leaf", [(0, 0, 0), (0.08 * math.cos(t), 0.08 * math.sin(t), 0.16), (0.22 * math.cos(t), 0.22 * math.sin(t), 0.1)], 0.028, leaf, 5))
    join("Leaves", parts + [tube("stalk", 0.018, 0.4, (0, 0, 0.2), leaf, seg=6)], (0, 0, 0))
    paint, heads = mat("Matte", "FFFFFF"), [(0, 0, 0.57)] + [(0.1 * math.cos(t), 0.1 * math.sin(t), 0.5 + 0.04 * (i % 2)) for i, t in enumerate(k * math.tau / 6 for k in range(6))]
    join("Flower", [from_bmesh("petal", lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=0.065), paint, at=p) for p in heads], (0, 0, 0))


# ---- the road between two wetlands ----------------------------------------------------------------------------------------
@model
def FunctionsExamWetland():
    """Room: grassland on the Highveld. The grass is at z = -0.03 and is empty for 24 units around the origin. Hills stand far behind."""
    rnd, tall = random.Random(31), []
    ground = [box("veld", (240, 200, 0.2), (0, 40, -0.14), mat("Matte", "C6C07C"))]
    for i in range(46):
        x, y = rnd.uniform(-34, 34), rnd.uniform(-17, 30)
        ground.append(tube("patch", rnd.uniform(1.0, 2.6), 0.012, (x, y, -0.036), mat("Matte", ("BDBB72", "CEC78A", "B7B66C")[i % 3]), axis="Z", seg=14))
    for i in range(60):
        a, d = rnd.uniform(0, math.pi), rnd.uniform(25, 46)
        tall.append(from_bmesh("tuft", lambda bm, r=rnd.uniform(0.4, 0.9): bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r), mat("Matte", ("A9A45C", "8F9A54", "B8AC66")[i % 3]), at=(d * math.cos(a), d * math.sin(a), 0.1)))
    join("Ground", ground)
    join("Tufts", tall)
    hills = []
    for i in range(17):
        a = math.radians(4 + i * 10.8)
        d, r = rnd.uniform(74, 88), rnd.uniform(11, 18)
        hills.append(lathe("hill", [(r * 1.5, 0), (r * 1.15, r * 0.16), (r * 0.75, r * 0.4), (r * 0.4, r * 0.55), (0, r * 0.6)], mat("Matte", ("9DAA72", "8FA06C", "A8B07A")[i % 3]), at=(d * math.cos(a), d * math.sin(a), -0.5), seg=18))
    join("Hills", hills)
    join("Sky", [box("sky", (460, 0.1, 230), (0, 112, 60), mat("Flat", "CFE8F6"))])


@model
def FunctionsExamCrane():
    """A blue crane, about 1 unit high, that stands on z = 0 and looks to the right."""
    blue, pale, dark, leg, bill = mat("Matte", "8FA9BF"), mat("Matte", "EEF2F5"), mat("Matte", "3F5266"), mat("Matte", "2B2B2B"), mat("Matte", "C98A6B")
    body = ball("body", 0.17, (0, 0, 0), blue)
    body.scale, body.rotation_euler, body.location = (1.5, 0.8, 0.85), (0, math.radians(14), 0), (0, 0, 0.55)
    parts = [body, pipe("neck", [(0.18, 0, 0.6), (0.29, 0, 0.72), (0.27, 0, 0.86), (0.31, 0, 0.98)], 0.036, blue, 8), ball("head", 0.062, (0.33, 0, 1.0), pale), pipe("bill", [(0.37, 0, 1.0), (0.48, 0, 0.975)], 0.013, bill, 6)]
    parts += [pipe("tail", [(-0.16, y, 0.56), (-0.36, y * 1.4, 0.42), (-0.46, y * 1.6, 0.16)], 0.026, dark, 6) for y in (-0.05, 0, 0.05)]
    for s in (-1, 1):
        parts += [pipe("leg", [(-0.01, s * 0.05, 0.44), (-0.03, s * 0.05, 0.23), (0.0, s * 0.05, 0)], 0.013, leg, 6), pipe("foot", [(-0.04, s * 0.05, 0.01), (0.08, s * 0.05, 0.01)], 0.012, leg, 5)]
    join("Crane", parts, (0, 0, 0))


# ---- the water slide over the arch ----------------------------------------------------------------------------------------
@model
def FunctionsExamTube():
    """A child in a swimming ring, about 1 unit high, who sits on z = 0 and slides to the right. The part Shirt can take any colour."""
    skin, hair, ring = mat("Matte", "7A4B2E"), mat("Matte", "1B1512"), mat("Paint", "F43F5E")
    parts = [pipe("ring", [(0.36 * math.cos(k * math.tau / 24), 0.36 * math.sin(k * math.tau / 24), 0.13) for k in range(25)], 0.13, ring, 10)]
    parts += [pipe("band", [(0.36 * math.cos(t) + 0.137 * math.cos(u) * math.cos(t), 0.36 * math.sin(t) + 0.137 * math.cos(u) * math.sin(t), 0.13 + 0.137 * math.sin(u)) for u in (k * math.tau / 10 for k in range(11))], 0.02, WHITE, 5) for t in (k * math.tau / 6 for k in range(6))]
    parts += [ball("head", 0.15, (-0.1, 0, 0.8), skin), ball("hair", 0.155, (-0.125, 0, 0.83), hair)]
    for s in (-1, 1):
        parts += [pipe("leg", [(-0.05, s * 0.08, 0.2), (0.3, s * 0.12, 0.33), (0.62, s * 0.12, 0.22)], 0.065, skin, 8), ball("foot", 0.075, (0.66, s * 0.12, 0.24), skin)]
        parts += [pipe("arm", [(-0.1, s * 0.15, 0.56), (0.0, s * 0.3, 0.74), (0.06, s * 0.33, 1.0)], 0.045, skin, 8), ball("hand", 0.055, (0.06, s * 0.33, 1.03), skin)]
    join("Body", parts, (0, 0, 0))
    join("Shirt", [lathe("shirt", [(0, 0.12), (0.17, 0.14), (0.17, 0.4), (0.15, 0.58), (0.06, 0.66), (0, 0.66)], mat("Matte", "FFFFFF"), at=(-0.1, 0, 0), seg=14)], (0, 0, 0))


# ---- the lights on the theatre wall ----------------------------------------------------------------------------------------
@model
def FunctionsExamTheatre():
    """Room: the wall of a youth theatre in the evening. The pavement is at z = -9, and the wall stands behind the plane at y = 1.2."""
    wall, line, trim, dark = mat("Matte", "E8D2B0"), mat("Matte", "DAC19B"), mat("Matte", "8C4A36"), mat("Matte", "33415C")
    parts = [box("wall", (34, 0.6, 18), (0, 1.5, 0), wall), box("cope", (34.8, 1.0, 0.5), (0, 1.45, 9.2), trim, 0.06), box("foot", (34.3, 0.8, 1.2), (0, 1.45, -8.4), trim)]
    parts += [box("line", (34, 0.62, 0.05), (0, 1.49, z), line) for z in (-6.4, -4.2, -2, 0.2, 2.4, 4.6, 6.8)]
    parts += [box("pillar", (1.0, 0.9, 18), (x, 1.4, 0), mat("Matte", "D9BD93"), 0.04) for x in (-16.4, -9.6, 9.6, 16.4)]
    join("Wall", parts)
    front = []
    for x in (-13, 13):
        front += [box("door", (3.2, 0.2, 3.8), (x, 1.15, -7.1), dark, 0.03), box("gap", (0.06, 0.22, 3.8), (x, 1.12, -7.1), trim), box("roof", (4.4, 1.8, 0.25), (x, 0.5, -4.9), trim, 0.05)]
        front += [box("window", (1.7, 0.16, 2.6), (x + s * 1.2, 1.16, z), mat("Flat", "FFE3A3"), 0.02) for s in (-1, 1) for z in (0.6, 5.4)]
    join("Front", front)
    join("Pavement", [box("pavement", (140, 16, 0.3), (0, -6, -9.15), mat("Matte", "9C9AA3"))] + [box("joint", (0.06, 16, 0.02), (x * 3.0, -6, -8.99), mat("Matte", "86848E")) for x in range(-16, 17)] + [box("back", (140, 40, 0.3), (0, 24, -9.2), mat("Matte", "6E7B62"))])
    homes, rnd = [], random.Random(8)
    for i, x in enumerate((-44, -33, -23, 23, 34, 45)):
        t = rnd.uniform(8, 12)
        homes.append(box("home", (8.5, 5, t), (x, 15, t / 2 - 9), mat("Matte", ("8A7F9C", "7C7391", "938AA6")[i % 3]), 0.04))
        homes += [box("window", (1.1, 0.1, 1.3), (x + u, 12.45, z - 9), mat("Flat", "FFE3A3")) for u in (-2.4, 0, 2.4) for z in (3, 5.8) if rnd.random() < 0.7]
    join("Homes", homes)
    join("Sky", [box("sky", (340, 0.1, 190), (0, 90, 40), mat("Flat", "B9B5DE"))])


# ---- the kite that folds in half --------------------------------------------------------------------------------------------
@model
def FunctionsExamKite():
    """A kite that flies far behind the plane, about 2 units wide, with its middle at the origin and its nose up to the right."""
    def cloth(name, points, colour, y):
        def build(bm):
            front, back = [bm.verts.new((x, y - 0.01, z)) for x, z in points], [bm.verts.new((x, y + 0.01, z)) for x, z in points]
            bm.faces.new(front), bm.faces.new(list(reversed(back)))
        return from_bmesh(name, build, mat("Matte", colour))
    nose, foot = (0.8, 0.8), (-0.35, -0.35)
    parts = [cloth("wing", [nose, foot, (-0.95, 0.25)], "2563EB", 0), cloth("wing", [nose, (0.25, -0.95), foot], "F59E0B", 0)]
    parts += [pipe("spine", [(0.8, 0, 0.8), (-0.35, 0, -0.35)], 0.02, DARK, 6), pipe("spar", [(-0.5, 0, 0.42), (0.42, 0, -0.5)], 0.018, DARK, 6)]
    parts.append(pipe("tail", [(-0.35 - i * 0.07 + 0.06 * math.sin(i * 0.9), 0, -0.35 - i * 0.1 - 0.06 * math.sin(i * 0.9)) for i in range(18)], 0.022, mat("Matte", "E11D48"), 6))
    join("Kite", parts, (0, 0, 0))


# ---- the steel wave at the beach --------------------------------------------------------------------------------------------
@model
def FunctionsExamRover():
    """A small robot for a beach, about 1 unit high, that stands on z = 0 and drives to the right."""
    dark, steel, body, glass = mat("Matte", "26323F"), mat("Metal", "C9CED6"), mat("Paint", "F97316"), mat("Paint", "38BDF8")
    parts = [box("body", (0.86, 0.5, 0.26), (0, 0, 0.4), body, 0.06), box("deck", (0.5, 0.4, 0.05), (-0.08, 0, 0.55), dark, 0.02), pipe("mast", [(0.2, 0, 0.53), (0.2, 0, 0.84)], 0.032, steel, 8)]
    parts += [box("head", (0.26, 0.3, 0.17), (0.23, 0, 0.92), body, 0.04), tube("eye", 0.055, 0.05, (0.37, -0.07, 0.92), glass, "X", 14), tube("eye", 0.055, 0.05, (0.37, 0.07, 0.92), glass, "X", 14), pipe("wire", [(-0.32, 0, 0.53), (-0.38, 0, 0.98)], 0.014, dark, 6), ball("tip", 0.035, (-0.38, 0, 0.99), mat("Paint", "DC2626"))]
    for s in (-1, 1):
        parts += [tube("wheel", 0.17, 0.14, (x, s * 0.3, 0.17), dark, "Y", 18) for x in (-0.32, 0, 0.32)] + [tube("hub", 0.07, 0.16, (x, s * 0.3, 0.17), steel, "Y", 12) for x in (-0.32, 0, 0.32)]
    join("Rover", parts, (0, 0, 0))


# ---- the soup in the freezer -------------------------------------------------------------------------------------------------
@model
def FunctionsExamColdRoom():
    """Room: a kitchen behind the plane. The floor is at z = -7, and the wall stands at y = 3."""
    wall, line, steel, dark = mat("Matte", "E3EDF2"), mat("Matte", "CEDCE4"), mat("Metal", "C9CED6"), mat("Matte", "5B6B7A")
    parts = [box("wall", (120, 0.4, 60), (0, 3.2, 8), wall)]
    parts += [box("line", (120, 0.42, 0.05), (0, 3.18, z * 1.6 - 7), line) for z in range(1, 16)] + [box("line", (0.05, 0.42, 26), (x * 2.4, 3.18, 6), line) for x in range(-20, 21)]
    join("Wall", parts)
    join("Floor", [box("floor", (120, 40, 0.3), (0, -13, -7.15), mat("Matte", "B7C2C8")), box("strip", (120, 0.2, 0.5), (0, 2.95, -6.75), dark)])
    rnd, goods = random.Random(5), []
    for side in (-1, 1):
        for z in (-3.4, -0.2, 3.0):
            goods.append(box("shelf", (9, 1.5, 0.14), (side * 16.5, 2.2, z), steel, 0.02))
            for i in range(6):
                x, h = side * 16.5 - 3.6 + i * 1.45, rnd.uniform(0.8, 1.5)
                if rnd.random() < 0.5:
                    goods += [tube("pot", 0.5, h * 0.7, (x, 2.2, z + 0.07 + h * 0.35), steel, seg=20), tube("lid", 0.53, 0.07, (x, 2.2, z + 0.1 + h * 0.7), dark, seg=20)]
                else:
                    goods.append(box("crate", (1.05, 1.0, h * 0.8), (x, 2.2, z + 0.07 + h * 0.4), mat("Matte", ("E8A33D", "4F9D8E", "D9694F", "7C93B8")[rnd.randrange(4)]), 0.04))
    join("Shelves", goods)


@model
def FunctionsExamFreezer():
    """An open freezer, 3.6 wide and 2.7 high, that stands on z = 0. The part Soup can take any colour, and Ice is the frost on the jar. A thermometer has its place at x = 1.15."""
    steel, inside, frost, dark = mat("Metal", "C9CED6"), mat("Matte", "D6E8F2"), mat("Matte", "F7FCFF"), mat("Matte", "334155")
    parts = [box("back", (3.4, 0.08, 2.5), (0, 0.5, 1.35), inside), box("top", (3.6, 1.1, 0.13), (0, 0, 2.635), steel, 0.03), box("foot", (3.6, 1.1, 0.16), (0, 0, 0.08), steel, 0.03)]
    parts += [box("side", (0.13, 1.1, 2.5), (s * 1.735, 0, 1.35), steel, 0.03) for s in (-1, 1)] + [box("snow", (3.34, 0.9, 0.06), (0, 0.05, 0.18), frost, 0.02)]
    for i in range(14):
        x = -1.55 + i * 0.24
        parts.append(tube("icicle", 0.035, 0.12 + 0.1 * (i * 7 % 5) / 4, (x, 0.1, 2.5 - 0.06 - 0.05 * (i * 7 % 5) / 4), frost, seg=6, top=0.012))
    parts += [box("card", (0.62, 0.06, 2.05), (1.15, 0.1, 1.33), WHITE, 0.03), box("edge", (0.68, 0.05, 2.11), (1.15, 0.13, 1.33), dark, 0.03)]
    join("Case", parts, (0, 0, 0))
    join("Soup", [lathe("soup", [(0, 0.22), (0.72, 0.22), (0.8, 0.3), (0.8, 1.42), (0.7, 1.58), (0, 1.58)], mat("Paint", "FFFFFF"), at=(-0.5, 0, 0), seg=32)], (0, 0, 0))
    join("Lid", [tube("lid", 0.66, 0.2, (-0.5, 0, 1.68), dark, seg=28), tube("ring", 0.71, 0.08, (-0.5, 0, 1.6), steel, seg=28), box("label", (0.8, 0.06, 0.5), (-0.5, -0.79, 0.86), mat("Matte", "FFF7E0"), 0.02)], (0, 0, 0))
    ice, rnd = [], random.Random(3)
    for i in range(26):
        a, z = math.radians(-168 + i * 6.2), rnd.choice((0.34, 0.46, 1.2, 1.32, 1.42)) + rnd.uniform(-0.04, 0.04)
        ice.append(from_bmesh("ice", lambda bm, r=rnd.uniform(0.07, 0.13): bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r), frost, at=(-0.5 + 0.8 * math.cos(a), 0.8 * math.sin(a), z)))
    join("Ice", ice, (0, 0, 0))


# ---- the tigerfish and the swallow ----------------------------------------------------------------------------------------
@model
def FunctionsExamFishDam():
    """Room: a dam in the dry north of Limpopo. The surface of the water is at z = 0, and the water is cut open at y = 0.6."""
    rnd = random.Random(23)
    deep = [("7FB9CF", 3.2), ("6CA9C2", 3.4), ("5A98B4", 3.8), ("4B88A6", 20)]
    parts, z = [], 0.0
    for colour, high in deep:
        parts.append(box("water", (150, 0.3, high), (0, 0.9, z - high / 2), mat("Flat", colour)))
        z -= high
    join("Water", parts + [box("surface", (150, 46, 0.1), (0, 24.1, -0.06), mat("Matte", "8CC3D6"))])
    bank = [box("bank", (180, 30, 0.9), (0, 60, 0.35), mat("Matte", "D9BE8B"))]
    for i in range(30):
        bank.append(from_bmesh("bush", lambda bm, r=rnd.uniform(0.6, 1.5): bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r), mat("Matte", ("8C9A55", "A3A560", "7B8C4C")[i % 3]), at=(rnd.uniform(-44, 44), rnd.uniform(46, 52), 1.0)))
    join("Bank", bank)
    hills = []
    for i, (x, w, h) in enumerate(((-36, 15, 6.4), (-20, 10, 4.2), (-6, 13, 5.6), (13, 12, 4.4), (27, 16, 6.8), (43, 12, 5.0))):
        hills.append(lathe("koppie", [(w * 0.62, 0), (w * 0.52, h * 0.3), (w * 0.4, h * 0.42), (w * 0.37, h * 0.86), (w * 0.3, h), (0, h * 1.02)], mat("Matte", ("C98B5B", "BC7F52", "D09A6A")[i % 3]), at=(x, 66 + (i % 2) * 5, 0.6), seg=11, smooth=False))
    join("Koppies", hills)
    trunk, crown = mat("Matte", "A98C74"), mat("Matte", "7D9150")
    baobab = [lathe("trunk", [(1.5, 0), (1.25, 0.6), (1.15, 2.6), (0.75, 3.7), (0, 3.9)], trunk, at=(-27, 48, 0.7), seg=14)]
    for k in range(7):
        a = k * math.tau / 7
        end = (-27 + 2.5 * math.cos(a), 48 + 1.2 * math.sin(a), 5.6 + 0.5 * (k % 3))
        baobab += [pipe("branch", [(-27, 48, 3.6), (-27 + 1.2 * math.cos(a), 48 + 0.6 * math.sin(a), 4.8), end], 0.2, trunk, 6), from_bmesh("leaves", lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=0.75), crown, at=end)]
    join("Baobab", baobab)
    join("Sky", [box("sky", (460, 0.1, 230), (0, 112, 40), mat("Flat", "D3EAF6"))])


@model
def FunctionsExamTigerfish():
    """A tigerfish, 1,9 units long, that swims to the right. The middle of its body is the origin."""
    silver, back, fin, line, white = mat("Paint", "D5DEE4"), mat("Paint", "6F8794"), mat("Paint", "E2572B"), mat("Matte", "334155"), mat("Matte", "FFFFFF")
    rings = [(-0.72, 0.05, 0.0), (-0.58, 0.075, 0.0), (-0.3, 0.17, 0.0), (0.0, 0.225, 0.0), (0.3, 0.22, 0.0), (0.55, 0.18, 0.0), (0.74, 0.135, -0.005), (0.88, 0.08, -0.01), (0.93, 0.03, -0.01)]

    def body(bm, top):
        sides, rows = 16, []
        for x, r, z in rings:
            rows.append([bm.verts.new((x, r * 0.55 * math.cos(a), z + r * math.sin(a))) for a in (k * math.tau / sides for k in range(sides))])
        for a, b in zip(rows, rows[1:]):
            for k in range(sides):
                if (2 <= k <= 5) == top:
                    bm.faces.new((a[k], a[(k + 1) % sides], b[(k + 1) % sides], b[k]))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)

    def blade(points, at=(0, 0, 0), thick=0.03):
        return side_profile("fin", points, thick, fin, at=at, bevel=0.006)
    parts = [from_bmesh("back", lambda bm: body(bm, True), back, smooth=True), from_bmesh("side", lambda bm: body(bm, False), silver, smooth=True)]
    parts += [blade([(-0.66, 0.03), (-0.66, -0.03), (-1.0, -0.33), (-0.84, 0.0), (-1.0, 0.33)]), blade([(0.02, 0.2), (0.24, 0.2), (0.06, 0.46), (-0.04, 0.42)]), blade([(-0.42, 0.11), (-0.32, 0.14), (-0.42, 0.24)]), blade([(-0.44, -0.1), (-0.2, -0.18), (-0.44, -0.34)]), blade([(0.0, -0.21), (0.18, -0.21), (0.0, -0.38)])]
    for s in (-1, 1):
        parts += [pipe("stripe", [(-0.5, s * 0.066 * (1 if abs(z) < 0.03 else 0.7), z * 0.5), (-0.25, s * 0.108, z), (0.05, s * 0.127, z * 1.1), (0.38, s * 0.118, z)], 0.01, line, 5) for z in (-0.07, 0.0, 0.07)]
        parts += [ball("eye", 0.036, (0.66, s * 0.075, 0.045), mat("Matte", "F2C230")), ball("pupil", 0.02, (0.665, s * 0.1, 0.047), DARK), pipe("mouth", [(0.92, s * 0.012, -0.03), (0.8, s * 0.062, -0.05), (0.7, s * 0.084, -0.065)], 0.01, DARK, 5)]
        for k in range(4):
            x = 0.73 + k * 0.05
            parts.append(lathe("tooth", [(0.012, 0), (0, 0.05)], white, at=(x, s * (0.084 - k * 0.018), -0.06 + k * 0.008), seg=5))
    join("Body", parts, (0, 0, 0))


# ---- the silver leaf ------------------------------------------------------------------------------------------------------
@model
def FunctionsExamSilverTrees():
    """Room: a lawn with silver trees below Table Mountain. The lawn is at z = 0 and is empty for 14 units around the origin."""
    rnd, bark = random.Random(41), mat("Matte", "8A7F77")
    join("Ground", [box("lawn", (260, 160, 0.2), (0, 40, -0.12), mat("Matte", "9DBF74"))] + [tube("patch", rnd.uniform(1.5, 4), 0.012, (rnd.uniform(-30, 30), rnd.uniform(-4, 34), -0.012), mat("Matte", ("94B76B", "A6C67E")[i % 2]), axis="Z", seg=16) for i in range(24)])
    trees = []
    for i, (x, y, h) in enumerate(((-17, 15, 5.4), (-22, 22, 6.4), (-12, 24, 5.0), (15, 16, 5.6), (21, 20, 6.6), (11, 26, 5.2), (28, 28, 6.4), (-30, 28, 6.0), (1, 31, 4.6))):
        trees.append(tube("trunk", 0.2, h * 0.6, (x, y, h * 0.3), bark, seg=8))
        trees += [from_bmesh("crown", lambda bm, r=rnd.uniform(0.9, 1.4): bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r), mat("Matte", ("A9BDB4", "9BB2A8", "B9CAC2")[k % 3]), at=(x + rnd.uniform(-0.9, 0.9), y + rnd.uniform(-0.6, 0.6), h * 0.6 + k * h * 0.09)) for k in range(5)]
    join("Trees", trees)
    peak = [(-72, 0), (-60, 5), (-52, 11), (-47, 8), (-40, 10), (-33, 19), (-30, 20.2), (-12, 20.6), (6, 20.3), (22, 20.7), (25, 19.5), (29, 12), (35, 9), (42, 13), (47, 12), (56, 5), (74, 0)]
    slope = [(-80, 0), (-60, 3), (-36, 8), (-10, 9), (18, 8.6), (40, 5.5), (60, 3), (80, 0)]
    join("Mountain", [side_profile("rock", peak, 4, mat("Matte", "93A0A6"), at=(0, 84, -1), bevel=0), side_profile("slope", slope, 4, mat("Matte", "8AA579"), at=(0, 76, -1), bevel=0)])
    join("Sky", [box("sky", (460, 0.1, 230), (0, 112, 60), mat("Flat", "D2E9F6"))])


@model
def FunctionsExamLeaf():
    """A leaf of metal in a flat plane. Its edges are y = x² and x = y², from (0, 0) to (1, 1), so with the scale 1/a it fits y = ax² exactly."""
    metal, vein, n = mat("Matte", "D3DEDC"), mat("Matte", "93A5A5"), 26
    low = [(i / n, (i / n) ** 2) for i in range(n + 1)]
    edge = low + [(z, x) for x, z in reversed(low[1:-1])]
    leaf = side_profile("leaf", edge, 0.03, metal, bevel=0)
    parts = [leaf, pipe("rib", [(-0.13, -0.02, -0.16), (0, -0.02, 0), (0.96, -0.02, 0.96)], 0.011, vein, 8)]
    for k in range(8):
        s = 0.08 + 0.1 * k
        # The end is on the edge y = x², a little nearer to the tip than the start, and the vein stops just before it.
        x = (math.sqrt(1 + 8 * (s + 0.1)) - 1) / 2
        ex, ez = s + 0.9 * (x - s), s + 0.9 * (x * x - s)
        parts += [pipe("vein", [(s, -0.018, s), (p, -0.018, q)], 0.005, vein, 5) for p, q in ((ex, ez), (ez, ex))]
    join("Leaf", parts, (0, 0, 0))


# ---- the footbridge at the river mouth -------------------------------------------------------------------------------------
@model
def FunctionsExamRiverMouth():
    """Room: a river of the Wild Coast in the evening. The banks and the deck of the bridge are at z = 0, and the water is 1.5 lower, between x = -5.4 and x = 5.4."""
    rnd = random.Random(52)
    grass, soil, water = mat("Matte", "7C9A62"), mat("Matte", "A98563"), mat("Matte", "7FA6BC")
    ground = []
    for s in (-1, 1):
        bank = side_profile("bank", [(s * 5.4, -1.6), (s * 5.7, -0.5), (s * 6.0, -0.08), (s * 6.6, -0.03), (s * 80, -0.03), (s * 80, -1.6)][::s], 60, soil, at=(0, 24, 0), bevel=0)
        ground += [bank, box("grass", (74, 60, 0.06), (s * 43.2, 24, -0.05), grass)]
    ground += [box("bed", (180, 60, 3), (0, 24, -4.6), mat("Matte", "6B4F3A")), box("front", (180, 0.4, 0.5), (0, -6.2, -3.1), mat("Matte", "6B4F3A"))]
    join("Ground", ground)
    join("Water", [box("water", (12, 60, 0.4), (0, 24.05, -1.7), water)] + [box("shine", (rnd.uniform(0.8, 2.2), 0.05, 0.02), (rnd.uniform(-4.2, 4.2), rnd.uniform(-5, 20), -1.49), mat("Matte", "A9C6D3")) for _ in range(26)] + [box("sea", (190, 60, 0.2), (0, 84, -0.2), mat("Matte", "7497B0"))])
    planks, steel = mat("Matte", "9A7350"), mat("Paint", "475569")
    deck = [box("deck", (14.6, 0.9, 0.12), (0, 0.75, -0.06), planks, 0.01), box("beam", (14.6, 0.08, 0.2), (0, 0.34, -0.12), steel)]
    deck += [box("gap", (0.03, 0.92, 0.01), (-7 + 0.5 * i, 0.75, 0.003), mat("Matte", "7A593C")) for i in range(29)]
    join("Deck", deck)
    trees = []
    for i, (x, y, h) in enumerate(((-15, 12, 2.6), (-19, 16, 3.2), (-11.5, 20, 2.6), (14, 13, 2.8), (18, 18, 3.4), (11.5, 24, 2.6), (24, 24, 3.6), (-26, 25, 3.4))):
        trees += [pipe("trunk", [(x, y, 0), (x + 0.1, y, h * 0.5), (x, y, h)], 0.13, mat("Matte", "5F4B3A"), 6)]
        for k in range(8):          # a wild banana, with long leaves in a fan
            a = math.pi * (k + 0.5) / 8
            trees.append(pipe("leaf", [(x, y, h * 0.9), (x + 0.7 * math.cos(a), y, h + 0.6 * math.sin(a)), (x + 1.5 * math.cos(a), y - 0.1, h + 0.85 * math.sin(a) - 0.25)], 0.12, mat("Matte", ("4F7F4A", "5E8D55")[k % 2]), 5))
    join("Trees", trees)
    hills = []
    for i, (x, w, h) in enumerate(((-46, 24, 11), (-31, 16, 8), (-21, 13, 5.2), (21, 13, 5.4), (33, 18, 9), (50, 25, 12))):
        hills.append(lathe("hill", [(w * 0.95, 0), (w * 0.72, h * 0.28), (w * 0.45, h * 0.72), (w * 0.2, h * 0.95), (0, h)], mat("Matte", ("6E8B6C", "7B9675", "658263")[i % 3]), at=(x, 58 + (i % 2) * 6, -0.3), seg=16))
    huts = []
    for x, y, z in ((-23, 40, 0), (-27.5, 42, 0), (22, 41, 0), (27, 43, 0)):
        huts += [tube("wall", 1.3, 1.8, (x, y, z + 0.9), mat("Matte", "9ED2C6"), axis="Z", seg=14), lathe("roof", [(1.75, 0), (0, 1.5)], mat("Matte", "A58A5B"), at=(x, y, z + 1.75), seg=14)]
    join("Hills", hills + huts)
    join("Sky", [box("sky", (460, 0.1, 130), (0, 112, 72), mat("Flat", "C9D5EA")), box("glow", (460, 0.1, 16), (0, 111.8, 7), mat("Flat", "F6D7BE"))])


@model
def FunctionsExamTower():
    """A tower of a footbridge. The cable lies on its top, 6 units above the ground at the origin."""
    stone, dark = mat("Matte", "B9AD9A"), mat("Matte", "8F8373")
    parts = [box("foot", (0.95, 1.7, 0.5), (0, 0.5, 0.2), dark, 0.03)]
    parts += [box("leg", (0.5, 0.34, 5.8), (0, y, 2.9), stone, 0.03) for y in (0.1, 1.4)]
    parts += [box("beam", (0.44, 1.5, 0.36), (0, 0.75, z), stone, 0.03) for z in (3.1, 5.4)] + [box("cap", (0.66, 0.5, 0.14), (0, y, 5.86), dark, 0.02) for y in (0.1, 1.4)]
    join("Tower", parts, (0, 0, 0))


@model
def FunctionsExamLamp():
    """A lamp for the top of a pole, about 0.5 units high. Its glass is at the origin."""
    dark = mat("Paint", "1F2937")
    join("Lamp", [ball("glass", 0.15, (0, 0, 0), mat("Flat", "FFE27A")), lathe("hat", [(0.24, 0), (0.1, 0.13), (0.03, 0.16), (0, 0.16)], dark, at=(0, 0, 0.1), seg=16), tube("neck", 0.06, 0.14, (0, 0, -0.18), dark, seg=10)], (0, 0, 0))


# ---- the two farewell cakes ---------------------------------------------------------------------------------------------------
@model
def FunctionsExamBakery():
    """Room: a kitchen table, seen from above. The table is at z = -1.62, and it is empty for 6 units around the origin."""
    wood, cloth, line, rnd = mat("Matte", "D8B58A"), mat("Matte", "F6EFE4"), mat("Matte", "E4D3BD"), random.Random(41)
    join("Table", [box("table", (120, 120, 0.3), (0, 0, -1.8), wood)] + [box("gap", (120, 0.05, 0.02), (0, y * 3.2 + 1.6, -1.645), mat("Matte", "C39D70")) for y in range(-12, 13)])
    join("Cloth", [box("cloth", (13.4, 13.4, 0.03), (0, 0, -1.63), cloth, 0.01)] + [box("line", (13.0, 0.09, 0.012), (0, s * 6.35, -1.61), line) for s in (-1, 1)] + [box("line", (0.09, 13.0, 0.012), (s * 6.35, 0, -1.61), line) for s in (-1, 1)])
    parts, floor = [], -1.62
    for x, y, r, m in ((-8.6, 3.4, 1.35, "8EC5D6"), (8.8, 2.9, 1.5, "E7A6B4"), (8.4, -4.2, 1.15, "B9D8A6"), (-3.4, 9.2, 1.4, "E7A6B4"), (3.6, -9.4, 1.3, "8EC5D6")):
        parts.append(lathe("bowl", [(0, 0.0), (r * 0.55, 0.0), (r, 0.9), (r * 0.94, 0.9), (r * 0.5, 0.1), (0, 0.1)], mat("Paint", m), at=(x, y, floor), seg=28))
        for i in range(16):
            a, d = rnd.uniform(0, math.tau), rnd.uniform(0, r * 0.62)
            parts.append(ball("sweet", 0.2, (x + d * math.cos(a), y + d * math.sin(a), floor + 0.32 + 0.2 * rnd.random()), mat("Paint", ("DC2626", "F59E0B", "7C3AED", "16A34A")[i % 4])))
    for x, y, c in ((-8.2, -0.6, "F59E0B"), (-9.0, -2.4, "DC2626"), (3.2, 8.8, "F59E0B")):          # reels of ribbon
        parts += [tube("reel", 0.62, 0.5, (x, y, floor + 0.25), mat("Matte", c), axis="Z", seg=24), tube("hole", 0.2, 0.54, (x, y, floor + 0.26), mat("Matte", "FFF9EF"), axis="Z", seg=16), pipe("end", [(x + 0.6, y, floor + 0.1), (x + 1.0, y - 0.4, floor + 0.05), (x + 0.8, y - 0.9, floor + 0.04)], 0.05, mat("Matte", c), 6)]
    for x, y, t in ((8.6, -0.6, 78), (-3.8, -9.0, 12)):                                                   # wooden spoons
        c, s = math.cos(math.radians(t)), math.sin(math.radians(t))
        parts += [pipe("handle", [(x - 1.5 * c, y - 1.5 * s, floor + 0.1), (x + 0.9 * c, y + 0.9 * s, floor + 0.12)], 0.09, mat("Matte", "A8743F"), 8), ball("spoon", 0.36, (x + 1.15 * c, y + 1.15 * s, floor + 0.05), mat("Matte", "A8743F"))]
    join("Things", parts)


@model
def FunctionsExamCake():
    """A square cake, 10.6 wide, whose top is at z = 0. The part Top is the smooth icing, and Edge is the row of icing around it. Both can take any colour."""
    join("Top", [box("top", (10.4, 10.4, 1.55), (0, 0, -0.79), mat("Matte", "FFFFFF"), 0.12)], (0, 0, 0))
    paint, blobs, n = mat("Matte", "FFFFFF"), [], 25
    for i in range(n):
        t = -5.13 + 10.26 * i / n
        for x, y in ((t, -5.13), (5.13, t), (-t, 5.13), (-5.13, -t)):
            blobs.append(from_bmesh("blob", lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=0.21), paint, at=(x, y, -0.02)))
    join("Edge", blobs, (0, 0, 0))
    join("Board", [box("board", (11.6, 11.6, 0.08), (0, 0, -1.58), mat("Metal", "D8DCE2"), 0.02)])


@model
def FunctionsExamPiping():
    """A bag of icing that leans to the right and away. Its tip is at the origin. The part Icing can take any colour."""
    d = Vector((0.62, 0.42, 0.66)).normalized()

    def cone(name, a, b, r0, r1, m):
        def build(bm):
            bmesh.ops.create_cone(bm, cap_ends=True, segments=20, radius1=r0, radius2=r1, depth=b - a, matrix=Matrix.Translation(d * ((a + b) / 2)) @ d.to_track_quat("Z", "Y").to_matrix().to_4x4())
        return from_bmesh(name, build, m, smooth=True)
    join("Bag", [cone("tip", 0.02, 0.42, 0.05, 0.16, mat("Metal", "C9CED6")), cone("neck", 1.9, 2.25, 0.62, 0.16, mat("Matte", "FFF9EF")), cone("knot", 2.25, 2.7, 0.16, 0.36, mat("Matte", "FFF9EF"))])
    join("Icing", [cone("bag", 0.36, 1.9, 0.17, 0.62, mat("Matte", "FFFFFF"))], (0, 0, 0))


@model
def FunctionsExamCandle():
    """A small candle with a flame. It stands on z = 0, 0.9 units high."""
    join("Candle", [tube("wax", 0.12, 0.62, (0, 0, 0.31), mat("Paint", "F43F5E"), axis="Z", seg=12), tube("band", 0.125, 0.1, (0, 0, 0.3), WHITE, axis="Z", seg=12), tube("foot", 0.19, 0.05, (0, 0, 0.025), WHITE, axis="Z", seg=12)])
    join("Flame", [lathe("flame", [(0, 0), (0.1, 0.1), (0.07, 0.22), (0, 0.34)], mat("Flat", "FFB020"), at=(0, 0, 0.64), seg=10)], (0, 0, 0))
