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
