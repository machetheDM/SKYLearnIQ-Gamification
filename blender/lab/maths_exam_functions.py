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
