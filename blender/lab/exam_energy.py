"""Models that only the energy exam problems need. See docs/lab-authoring.md.

Everything here is a place or a thing in it, so 1 unit is 1 m, except EnergyLauncher, EnergyBlock and EnergyCarpet, which
stand on the bench, where 1 unit is 10 cm. Parts that code stretches have a length or height of 1.
"""
import random

from shapes import *  # noqa: F401,F403
from lab.kit import *  # noqa: F401,F403
from lab.mechanics import KERB, across, front_text, outline_face, tree

for name in [n for n in MODELS if not n.startswith("Energy")]:      # importing the helpers also registers their file's models
    del MODELS[name]

CONCRETE, PLANK, CARD = mat("Matte", "B9BDBE"), mat("Matte", "C99A5B"), mat("Matte", "C89B66")
SKY, SOIL, SAND = mat("Flat", "BFE0F5"), mat("Matte", "A9764A"), mat("Matte", "CDB78C")


def grit(rng, count, x0, x1, half, z=0.0, colours=("7D7466", "A0978A"), size=0.05):
    """Small specks that show a rough surface."""
    return [box("grit", (size * (0.6 + rng.random()), size * (0.5 + rng.random()), 0.006), (rng.uniform(x0, x1), rng.uniform(-half, half), z), mat("Matte", rng.choice(colours))) for _ in range(count)]


# ---- the parcel depot
@model
def EnergyDepot():
    """Room: a parcel depot. The floor is at 0 and the back wall is 4 m behind the middle."""
    wall, rib, floor = mat("Matte", "D5DEE4"), mat("Matte", "C3CED6"), mat("Matte", "C6C5BF")
    join("Floor", [box("floor", (60, 26, 0.2), (0, -6, -0.1), floor)] + [box("joint", (0.03, 26, 0.004), (x, -6, 0.001), mat("Matte", "ADACA6")) for x in range(-24, 27, 4)] + [box("line", (60, 0.12, 0.005), (0, 2.1, 0.002), YELLOW)])
    parts = [box("wall", (60, 0.2, 16), (0, 4.6, 8), wall), box("band", (60, 0.06, 1.0), (0, 4.48, 0.5), mat("Matte", "5B7A94")), box("beam", (60, 0.3, 0.35), (0, 4.4, 6.6), mat("Matte", "94A3AF"))]
    parts += [box("rib", (0.08, 0.05, 16), (x * 0.9, 4.48, 8), rib) for x in range(-24, 25)]
    door = -5.2
    parts += [box("frame", (4.0, 0.14, 4.0), (door, 4.44, 2.0), mat("Matte", "52606D")), box("door", (3.6, 0.16, 3.8), (door, 4.42, 1.9), mat("Matte", "9FB4C3"))] + [box("slat", (3.6, 0.18, 0.03), (door, 4.42, 0.3 + i * 0.3), mat("Matte", "7F96A6")) for i in range(12)]
    parts += [box("sign", (3.0, 0.1, 0.62), (door, 4.36, 4.6), BLUE), front_text("DISPATCH", 0.52, (door, 4.29, 4.6), WHITE)]
    join("Wall", parts)
    rng, shelf = random.Random(4), []
    for x0 in (1.0, 4.2):
        shelf += [box("post", (0.08, 0.08, 3.6), (x0 + dx, y, 1.8), mat("Matte", "2F5D8A")) for dx in (0, 3.0) for y in (3.3, 4.2)]
        for level in (0.35, 1.45, 2.55):
            shelf.append(box("shelf", (3.1, 1.0, 0.07), (x0 + 1.5, 3.75, level), mat("Matte", "E08A2E")))
            x = x0 + 0.25
            while x < x0 + 2.6:
                w, h = rng.uniform(0.35, 0.65), rng.uniform(0.3, 0.7)
                shelf += [box("box", (w, 0.6, h), (x + w / 2, 3.7, level + 0.04 + h / 2), mat("Matte", rng.choice(("C89B66", "B98A55", "D3AC7B")))), box("tape", (0.05, 0.61, h + 0.004), (x + w / 2, 3.7, level + 0.04 + h / 2), mat("Matte", "E5D3AF"))]
                x += w + rng.uniform(0.06, 0.25)
    join("Shelves", shelf)


CHUTE = 3.0


@model
def EnergyChute():
    """Smooth steel chute. The surface is z = (1 - x/3)², so stretch the part Chute upwards to the height you need. It ends at x = 3."""
    n, steel, side = 24, mat("Metal", "D5DCE3"), mat("Paint", "2F6FB0")
    curve = [(CHUTE * i / n, (1 - i / n) ** 2) for i in range(n + 1)]
    frame = [(-1.3, 0), (-1.3, 0.985), *[(x, max(0.002, z - 0.012)) for x, z in curve], (CHUTE, 0)]
    parts = [outline_face(frame, y, side) for y in (-0.52, 0.5)]

    def sheet(bm):
        rows = [(-1.3, 1.0), *curve, (CHUTE + 0.02, 0.0)]
        top = [[bm.verts.new((x, y, z + 0.004)) for y in (-0.54, 0.54)] for x, z in rows]
        low = [[bm.verts.new((x, y, z - 0.02)) for y in (-0.54, 0.54)] for x, z in rows]
        for a, b, c, d in zip(top, top[1:], low, low[1:]):
            bm.faces.new((a[0], b[0], b[1], a[1])), bm.faces.new((c[0], c[1], d[1], d[0]))
            bm.faces.new((a[0], c[0], d[0], b[0])), bm.faces.new((a[1], b[1], d[1], c[1]))
        bm.faces.new((top[0][0], top[0][1], low[0][1], low[0][0])), bm.faces.new((top[-1][0], low[-1][0], low[-1][1], top[-1][1]))
    parts.append(from_bmesh("sheet", sheet, steel))
    parts += [box("back", (0.04, 1.02, 0.98), (-1.29, 0, 0.49), side)] + [box("stripe", (0.5, 0.012, 0.05), (-1.0 + i * 0.62, -0.53, 0.12 + 0.3 * max(0, 1 - i * 0.35)), WHITE) for i in range(3)]
    join("Chute", parts, (0, 0, 0))


@model
def EnergyMat():
    """A rough strip of floor from x = 0 to 1, with its top at 0,012. Stretch the part Mat along x."""
    rng = random.Random(8)
    join("Mat", [box("mat", (1, 1.5, 0.012), (0.5, 0, 0.005), mat("Matte", "8F8778"))] + [box("g", (0.006, 0.05, 0.004), (rng.random(), rng.uniform(-0.7, 0.7), 0.012), mat("Matte", rng.choice(("6F675A", "B3AA9A")))) for _ in range(130)], (0, 0, 0))


@model
def EnergyParcel():
    """Cardboard parcel, 0,6 m long, standing on z = 0"""
    tape = mat("Matte", "E9D8B4")
    join("Parcel", [box("card", (0.6, 0.5, 0.44), (0, 0, 0.22), CARD, 0.012), box("tape", (0.606, 0.07, 0.446), (0, 0, 0.22), tape), box("label", (0.3, 0.008, 0.2), (0, -0.252, 0.2), WHITE)])
    anchor("Middle", 0, 0, 0.22)
    anchor("Label", 0, -0.262, 0.2)


@model
def EnergyCrate():
    """Wooden crate, 0,7 m long, standing on z = 0, with a hook on its right"""
    dark = mat("Matte", "A87B45")
    parts = [box("core", (0.64, 0.5, 0.46), (0, 0, 0.26), mat("Matte", "8A6236"))]
    for z in (0.1, 0.265, 0.43):
        parts += [box("slat", (0.7, 0.02, 0.135), (0, y, z), PLANK, 0.006) for y in (-0.265, 0.265)] + [box("slat", (0.02, 0.5, 0.135), (x, 0, z), PLANK, 0.006) for x in (-0.34, 0.34)]
    parts += [box("post", (0.07, 0.02, 0.5), (x, y, 0.26), dark, 0.005) for x in (-0.3, 0.3) for y in (-0.283, 0.283)]
    parts += [box("lid", (0.7, 0.17, 0.025), (0, y, 0.51), PLANK, 0.006) for y in (-0.185, 0, 0.185)] + [box("skid", (0.7, 0.08, 0.03), (0, y, 0.015), dark) for y in (-0.2, 0.2)]
    join("Crate", parts)
    pipe("Hook", [(0.34, 0, 0.27), (0.4, 0, 0.27), (0.44, 0, 0.31), (0.4, 0, 0.35), (0.35, 0, 0.35)], 0.016, STEEL, 8)
    anchor("Middle", 0, 0, 0.26)
    anchor("Label", 0, -0.297, 0.27)
    anchor("Hook", 0.42, 0, 0.31)
    anchor("Top", 0, 0, 0.523)


@model
def EnergyBag():
    """A 5 kg bag to put on a crate"""
    b = from_bmesh("bag", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=16, v_segments=10, radius=0.24), mat("Matte", "F1E7CF"), at=(0, 0, 0.1), smooth=True)
    b.data.transform(Matrix.Diagonal((1.05, 0.85, 0.45, 1)))
    join("Bag", [b, box("band", (0.2, 0.42, 0.02), (0, 0, 0.2), mat("Matte", "C0392B")), across(tube("tie", 0.035, 0.08, (0.27, 0, 0.1), mat("Matte", "E0D2AE"), seg=8))])


@model
def EnergyWedge():
    """A slope from (0, 0) up to (1, 1), 1,6 m deep. Stretch the part Wedge along x and upwards to get any angle."""
    rng = random.Random(6)

    def prism(bm):
        a, b = ([bm.verts.new((x, y, z)) for x, z in ((0, 0), (1, 0), (1, 1))] for y in (-0.8, 0.8))
        bm.faces.new(a), bm.faces.new(b)
        for i in range(3):
            j = (i + 1) % 3
            bm.faces.new((a[i], a[j], b[j], b[i]))
    body = from_bmesh("prism", prism, CONCRETE)

    def top(bm):
        low = [bm.verts.new(p) for p in ((0, -0.8, 0), (0, 0.8, 0), (1, 0.8, 1), (1, -0.8, 1))]
        high = [bm.verts.new((v.co.x, v.co.y, v.co.z + 0.006)) for v in low]
        bm.faces.new(low), bm.faces.new(high)
        for i in range(4):
            j = (i + 1) % 4
            bm.faces.new((low[i], low[j], high[j], high[i]))
        for _ in range(170):
            x, y = rng.uniform(0.01, 0.98), rng.uniform(-0.74, 0.72)
            bm.faces.new([bm.verts.new((x + dx, y + dy, x + dx + 0.0085)) for dx, dy in ((0, 0), (0.007, 0), (0.007, 0.06), (0, 0.06))])
        for f in bm.faces:
            if len(f.verts) == 4 and abs(f.calc_area() - 0.06 * 0.007 * math.sqrt(2)) < 1e-4:
                f.material_index = 1
    join("Wedge", [body, from_bmesh("top", top, mat("Matte", "9A9183"), mat("Matte", "736B5E"))], (0, 0, 0))


@model
def EnergyPlatform():
    """A block 1 m long, 1 m high and 1,6 m deep, from x = 0. Stretch the part Platform."""
    join("Platform", [box("body", (1, 1.6, 1), (0.5, 0, 0.5), CONCRETE), box("edge", (1, 0.02, 0.06), (0.5, -0.805, 0.955), YELLOW)], (0, 0, 0))


@model
def EnergyRollers():
    """Roller table, 5 m long, that ends at x = 0. The rollers' tops are at 0. Turn the part Rollers' look with glow only."""
    parts = [box("rail", (5, 0.05, 0.12), (-2.5, y, -0.07), mat("Paint", "2F6FB0")) for y in (-0.42, 0.42)]
    parts += [tube("roller", 0.045, 0.8, (-0.06 - i * 0.12, 0, -0.045), STEEL, "Y", 10) for i in range(41)]
    join("Rollers", parts, (0, 0, 0))


# ---- the building site
@model
def EnergySite():
    """Room: a building site. The ground is at 0. Everything stands more than 3 m behind the middle."""
    rng = random.Random(9)
    join("Ground", [box("sand", (90, 60, 0.2), (0, 15, -0.1), SAND)] + [tube("patch", 0.5 + rng.random(), 0.012, (rng.uniform(-16, 16), rng.uniform(-5, 9), i * 0.0006 - 0.004), mat("Matte", rng.choice(("C2AB7F", "D8C49B"))), seg=12) for i in range(26)])
    box("Sky", (300, 0.1, 160), (0, 70, 40), SKY)
    brick, dark = mat("Matte", "B4633F"), mat("Matte", "9C5234")
    house = [box("wall", (7.5, 0.3, 3.0), (-6.5, 7.5, 1.5), brick), box("wall", (2.2, 0.3, 1.6), (-1.7, 7.5, 0.8), brick), box("side", (0.3, 5, 3.4), (-10.2, 10, 1.7), dark), box("slab", (11, 6, 0.2), (-5.4, 10, 0.1), CONCRETE)]
    house += [box("mortar", (7.52, 0.31, 0.03), (-6.5, 7.5, 0.3 * i), mat("Matte", "CDB9A5")) for i in range(1, 10)] + [box("mortar", (2.22, 0.31, 0.03), (-1.7, 7.5, 0.3 * i), mat("Matte", "CDB9A5")) for i in range(1, 6)]
    house += [box("frame", (1.7, 0.34, 1.3), (x, 7.5, 1.75), WHITE) for x in (-8.3, -5.0)] + [box("pane", (1.5, 0.36, 1.1), (x, 7.5, 1.75), mat("Matte", "3B5A73")) for x in (-8.3, -5.0)] + [box("bar", (0.06, 0.38, 1.1), (x, 7.5, 1.75), WHITE) for x in (-8.3, -5.0)]
    join("House", house)
    poles = [tube("pole", 0.04, 5.2, (x, y, 2.6), STEEL, seg=8) for x in (-10.5, -7.7, -4.9, -2.6) for y in (6.3, 7.1)]
    poles += [box("board", (8.2, 0.85, 0.06), (-6.55, 6.7, z), PLANK) for z in (2.0, 4.0)] + [box("rail", (8.2, 0.05, 0.05), (-6.55, 6.3, z), STEEL) for z in (2.95, 4.9)]
    join("Scaffold", poles)
    stuff = [box("pallet", (1.5, 1.1, 0.12), (6.5, 6.5, 0.06), WOOD)]
    stuff += [box("bag", (0.7, 0.45, 0.17), (6.15 + (i % 2) * 0.73, 6.3 + 0.48 * (j % 2), 0.2 + 0.17 * k), mat("Matte", "D7D2C6"), 0.04) for k in range(4) for i in range(2) for j in range(2)]
    stuff += [box("bricks", (0.24, 0.11, 0.075), (9.3 + 0.25 * (i % 5), 6.6 + 0.12 * j, 0.04 + 0.08 * k), brick) for k in range(5) for i in range(5) for j in range(2)]
    stuff.append(tube("heap", 1.7, 1.1, (12.6, 8.5, 0.55), mat("Matte", "B79B69"), seg=18, top=0.15))
    join("Stuff", stuff)
    join("Trees", [*tree(4.4, 13, 5), *tree(15, 14, 6), *tree(-14, 12, 5.5)])
    join("Hills", [outline_face([(-90, -4), (-90, 6), (-50, 10), (-32, 7), (-10, 8), (6, 12), (24, 12.4), (34, 8), (52, 7), (70, 10), (100, 6), (100, -4)], 66, mat("Flat", "9DBBA6"))])


@model
def EnergyWinch():
    """Electric motor with a drum for the rope. The rope leaves from the anchor Rope, towards the left. It stands on z = 0."""
    green = mat("Paint", "2E8B57")
    motor = across(tube("motor", 0.2, 0.5, (0.1, 0.42, 0.42), green, seg=20))
    motor.data.transform(Matrix.Rotation(math.pi / 2, 4, "Z"))
    parts = [box("base", (0.9, 1.1, 0.1), (0, 0, 0.05), DARK, 0.02), box("gear", (0.32, 0.14, 0.4), (0, 0.24, 0.34), DARK, 0.02), motor, box("post", (0.12, 0.06, 0.45), (0, -0.28, 0.3), DARK)]
    parts += [box("fin", (0.42, 0.012, 0.42), (0.1, 0.3 + i * 0.05, 0.42), green) for i in range(6)] + [box("sign", (0.4, 0.02, 0.18), (0, -0.33, 0.44), YELLOW), front_text("MOTOR", 0.14, (0, -0.345, 0.44), DARK)]
    join("Motor", parts)
    drum = [tube("drum", 0.14, 0.4, (0, -0.02, 0.42), mat("Matte", "C9A46A"), "Y", 20)] + [tube("rim", 0.21, 0.03, (0, y, 0.42), STEEL, "Y", 20) for y in (-0.22, 0.18)] + [box("spoke", (0.34, 0.034, 0.04), (0, -0.222, 0.42), RED)]
    join("Drum", drum, (0, 0, 0.42))
    anchor("Rope", -0.05, 0, 0.55)


@model
def EnergyStone():
    """The block of unknown mass: a dark stone block, 0,6 m long, standing on z = 0"""
    join("Stone", [box("stone", (0.6, 0.5, 0.42), (0, 0, 0.21), mat("Matte", "4B6B8A"), 0.03), box("band", (0.606, 0.09, 0.424), (0, 0, 0.21), mat("Matte", "F2F4F7"))])
    anchor("Middle", 0, 0, 0.21)
    anchor("Label", 0, -0.262, 0.21)


# ---- the farm, cut open to show the borehole
@model
def EnergyFarm():
    """Room: a farm, cut open in front of the borehole. Ground level is 0. The hole is at x = 0 and its water starts at -7,2."""
    join("Veld", [box("veld", (60, 40, 0.2), (0, 20.45, -0.1), mat("Matte", "A8A85A"))] + [tube("tuft", 0.12, 0.3, (x, y, 0.12), mat("Matte", c), seg=5, top=0.02) for x, y, c in ((-5.4, 1.2, "8C9A45"), (-4.2, 2.6, "B9AC5E"), (-2.2, 3.2, "8C9A45"), (2.4, 4.0, "B9AC5E"), (6.4, 1.0, "8C9A45"), (-6.6, 4.2, "8C9A45"), (7.4, 3.4, "B9AC5E"))])
    box("Sky", (300, 0.1, 160), (0, 80, 40), SKY)
    join("Hills", [outline_face([(-110, -4), (-110, 8), (-60, 13), (-44, 9), (-20, 10), (-6, 17), (18, 17.5), (28, 10), (52, 8), (70, 13), (110, 8), (110, -4)], 76, mat("Flat", "9DBBA6"))])
    rng, wide = random.Random(5), 40
    layers, z = [], 0
    for thick, colour in ((0.7, "6B4B2E"), (2.4, "A9764A"), (2.3, "C08F5C"), (1.8, "9B8468")):
        for x0, x1 in ((-wide, -0.42), (0.42, wide)):
            layers.append(box("layer", (x1 - x0, 1.0, thick), ((x0 + x1) / 2, 0.5, z - thick / 2), mat("Matte", colour)))
        z -= thick
    layers += [box("behind", (0.9, 0.1, 7.2), (0, 0.95, -3.6), mat("Matte", "5A4632"))]
    layers += [from_bmesh("rock", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r), mat("Matte", rng.choice(("8D7B68", "B8A58D", "7A6A58"))), at=(x, 0.03, y))
               for x, y, r in [(s * rng.uniform(0.9, 8), rng.uniform(-6.9, -1.0), rng.uniform(0.1, 0.24)) for s in (-1, 1) for _ in range(16)]]
    layers += [box("bed", (2 * wide, 1.0, 3), (0, 0.5, -9.9), mat("Matte", "6F6254"))]
    join("Earth", layers)
    join("Water", [box("water", (2 * wide, 0.96, 1.2), (0, 0.5, -7.8), mat("Matte", "3E8FCB"))] + [box("wave", (0.7, 0.02, 0.04), (x * 1.5 + 0.4 * (k % 2), 0.01, -7.4 - k * 0.3), mat("Matte", "9CD0F0")) for x in range(-9, 10) for k in range(3)])
    tank = [lathe("tank", [(0, 0), (1.15, 0), (1.15, 2.0), (1.0, 2.25), (0.3, 2.4), (0, 2.4)], mat("Matte", "4F8F6B"), at=(3.4, 2.0, 1.2), seg=24)] + [tube("rib", 1.18, 0.05, (3.4, 2.0, 1.5 + i * 0.4), mat("Matte", "437C5C"), seg=24) for i in range(5)]
    tank += [box("deck", (2.7, 2.7, 0.12), (3.4, 2.0, 1.14), WOOD)] + [box("leg", (0.16, 0.16, 1.1), (3.4 + dx, 2 + dy, 0.55), WOOD) for dx in (-1.1, 1.1) for dy in (-1.1, 1.1)]
    join("Tank", tank)
    pipe("Feed", bend([(0.3, 0.5, 0.62), (0.95, 0.5, 0.62), (0.95, 1.2, 0.62), (0.95, 1.2, 3.75), (3.0, 2.0, 3.75), (3.0, 2.0, 3.5)], 0.15), 0.07, STEEL, 10)
    join("Trees", [*tree(-6.5, 9, 4.6), *tree(8.5, 12, 5.4)])


@model
def EnergyPump():
    """Electric pump over the borehole. Ground level is 0."""
    parts = [box("slab", (1.7, 0.95, 0.14), (0, 0.5, 0.07), CONCRETE, 0.02), box("body", (0.6, 0.6, 0.6), (0, 0.5, 0.44), mat("Paint", "D9392F"), 0.05), tube("flange", 0.36, 0.07, (0, 0.5, 0.77), DARK, seg=20), tube("motor", 0.27, 0.62, (0, 0.5, 1.1), BLUE, seg=20), tube("cap", 0.29, 0.07, (0, 0.5, 1.43), DARK, seg=20)]
    parts += [box("fin", (0.62 * abs(math.cos(a)) + 0.02, 0.62 * abs(math.sin(a)) + 0.02, 0.5), (0, 0.5, 1.1), BLUE) for a in (0, math.pi / 2)]
    parts += [box("box", (0.24, 0.12, 0.3), (0, 0.14, 1.1), YELLOW, 0.02), across(tube("out", 0.1, 0.3, (0.38, 0.5, 0.62), STEEL, seg=14))]
    join("Pump", parts)
    join("Fan", [box("blade", (0.44, 0.07, 0.03), (0, 0.5, 1.48), WHITE), box("blade", (0.07, 0.44, 0.03), (0, 0.5, 1.48), WHITE)], (0, 0.5, 1.48))


@model
def EnergyPipe():
    """Clear rising pipe from ground level down 7,6 m, with its strainer in the water"""
    lathe("Glass", [(0.24, -7.6), (0.24, 0.1)], CLEAR, at=(0, 0.5, 0), seg=20)
    join("Rings", [lathe("ring", [(0.235, z), (0.275, z), (0.275, z + 0.07), (0.235, z + 0.07), (0.235, z)], STEEL, at=(0, 0.5, 0), seg=20) for z in (-7.62, -5.1, -2.6, -0.1)])


# ---- the wrecking ball
@model
def EnergyCrane():
    """Crawler crane, facing left. The end of its boom is at the anchor Tip, 11 m above the ground and above x = 0."""
    yellow, tracks = mat("Paint", "F2B233"), mat("Matte", "2B3036")
    parts = [side_profile("track", [(7.2, 0.1), (11.6, 0.1), (12.0, 0.5), (11.6, 0.95), (7.2, 0.95), (6.8, 0.5)], 0.7, tracks, at=(0, y, 0)) for y in (-1.2, 1.2)]
    parts += [tube("wheel", 0.3, 0.74, (x, y, 0.52), STEEL, "Y", 14) for x in (7.4, 8.4, 9.4, 10.4, 11.4) for y in (-1.2, 1.2)]
    parts += [box("deck", (3.6, 2.2, 0.35), (9.6, 0, 1.25), DARK), box("house", (3.0, 2.2, 1.6), (10.2, 0, 2.2), yellow, 0.06), box("weight", (0.7, 2.3, 1.2), (11.8, 0, 2.0), DARK, 0.05)]
    parts += [side_profile("cab", [(7.5, 1.45), (8.7, 1.45), (8.7, 3.35), (7.9, 3.35), (7.5, 2.5)], 1.0, yellow, at=(0, -0.65, 0)), side_profile("window", [(7.6, 2.0), (8.5, 2.0), (8.5, 3.2), (7.98, 3.2), (7.6, 2.5)], 1.04, mat("Matte", "31475C"), at=(0, -0.65, 0), bevel=0.005)]
    parts.append(front_text("SKYLearnIQ", 0.6, (10.2, -1.115, 2.2), DARK))
    join("Body", parts)
    # A lattice boom from the deck to the tip.
    a, b, side = Vector((8.8, 0, 1.6)), Vector((0.1, 0, 11.1)), []
    d = (b - a).normalized()
    up, n = Vector((-d.z, 0, d.x)), 14
    def width(t):
        return 0.12 + 0.3 * min(1, 6 * t, 5 * (1 - t))
    corner = lambda t, s, y: a.lerp(b, t) + up * (s * width(t)) + Vector((0, y * width(t), 0))  # noqa: E731
    for s in (-1, 1):
        for y in (-1, 1):
            side.append(pipe("chord", [corner(t, s, y) for t in (0, 0.17, 0.8, 1)], 0.05, yellow, 6))
    for i in range(n):
        t0, t1 = i / n, (i + 1) / n
        k = 1 if i % 2 else -1
        side += [pipe("lace", [corner(t0, -k, y), corner(t1, k, y)], 0.03, yellow, 5) for y in (-1, 1)]
        side += [pipe("lace", [corner(t0, s, -k), corner(t1, s, k)], 0.03, yellow, 5) for s in (-1, 1)]
    side += [tube("pulley", 0.3, 0.16, (0.16, 0, 11.1), DARK, "Y", 18), pipe("stay", [(11.4, 0, 2.9), (10.6, 0, 5.4), (0.4, 0, 11.3)], 0.035, DARK, 6), pipe("mast", [(9.6, 0, 2.9), (10.6, 0, 5.4)], 0.07, yellow, 8)]
    join("Boom", side)
    anchor("Tip", 0, 0, 11)


@model
def EnergyWrecker():
    """Steel wrecking ball, 1 m across. Its middle is the origin, and the cable joins at the anchor Eye."""
    join("Ball", [from_bmesh("ball", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=24, v_segments=16, radius=0.5), mat("Metal", "5B6470"), smooth=True), tube("neck", 0.16, 0.2, (0, 0, 0.54), DARK, seg=14), tube("eye", 0.09, 0.16, (0, 0, 0.7), STEEL, seg=12)], (0, 0, 0))
    anchor("Eye", 0, 0, 0.76)


@model
def EnergyWall():
    """Old brick wall 0,6 m thick. Its struck face is at x = 0, with the middle of the blow at the anchor Hit. Pieces B0 to B8 can move."""
    brick, dark, lime = mat("Matte", "B4633F"), mat("Matte", "9A5033"), mat("Matte", "D6C6B4")
    rng = random.Random(12)
    front, back = -0.78, 1.82      # the wall ends just in front of the loose pieces, so that the ball can be seen going in
    deep, middle = back - front, (back + front) / 2
    fixed = [box("low", (0.6, deep, 1.0), (0.3, middle, 0.5), brick), box("high", (0.6, deep, 1.6), (0.3, middle, 3.3), brick), box("side", (0.6, 1.05, 1.5), (0.3, 1.295, 1.75), brick)]
    fixed += [box("course", (0.61, deep + 0.01, 0.025), (0.3, middle, 0.25 * i), lime) for i in range(1, 17) if not 1.0 < 0.25 * i < 2.5]
    fixed += [box("course", (0.61, 1.06, 0.025), (0.3, 1.295, 0.25 * i), lime) for i in range(5, 10)]
    fixed += [box("end", (0.012, 0.02, 0.23), (0.09 + 0.25 * j + (0.12 if i % 2 else 0), front - 0.003, 0.125 + 0.25 * i), lime) for i in range(16) if not 4 <= i < 10 for j in range(2)]
    fixed += [box("jag", (0.5, rng.uniform(0.3, 0.8), 0.14), (0.3, rng.uniform(-0.4, 1.4), 4.16), dark) for _ in range(5)]
    join("Wall", fixed)
    for i in range(9):
        y, z = -0.5 + (i % 3) * 0.5, 1.25 + (i // 3) * 0.5
        join(f"B{i}", [box("lump", (0.58, 0.49, 0.49), (0.3, y, z), brick if i % 2 else dark, 0.03), box("line", (0.59, 0.495, 0.02), (0.3, y, z), lime)], (0.3, y, z))
    anchor("Hit", 0, 0, 1.75)


# ---- on the bench, where 1 unit is 10 cm
@model
def EnergyLauncher():
    """Spring launcher. Its plunger ends at x = 0, which is where the block leaves it. Pull the part Plunger back to the left."""
    join("Case", [box("base", (2.2, 1.3, 0.12), (-1.75, 0, 0.06), DARK, 0.02), box("body", (1.5, 0.9, 0.72), (-2.05, 0, 0.48), mat("Paint", "D9392F"), 0.06), front_text("SPRING", 0.34, (-2.05, -0.456, 0.48), WHITE), tube("knob", 0.13, 0.1, (-2.05, 0, 0.88), YELLOW, seg=16)])
    join("Plunger", [across(tube("rod", 0.09, 1.3, (-0.73, 0, 0.45), STEEL, seg=14)), across(tube("pad", 0.24, 0.1, (-0.05, 0, 0.45), DARK, seg=20))], (0, 0, 0.45))


@model
def EnergyBlock():
    """Painted block for the bench, 0,9 long. Its left end is the origin, so that x is the distance from point A."""
    join("Block", [box("wood", (0.9, 0.8, 0.6), (0.45, 0, 0.3), mat("Matte", "E3B04B"), 0.03), box("band", (0.12, 0.81, 0.61), (0.45, 0, 0.3), mat("Matte", "7A4A12"))])
    anchor("Middle", 0.45, 0, 0.3)


@model
def EnergyCarpet():
    """Rough carpet strip, 10 long from x = 0, with its top at 0,03 and a scale in centimetres along the front"""
    rng = random.Random(3)
    parts = [box("strip", (10.6, 1.5, 0.03), (5.0, 0, 0.015), mat("Matte", "4F7A5B"))] + grit(rng, 260, -0.2, 10.2, 0.7, 0.031, ("3F6449", "6A9576"), 0.06)
    parts += [box("rule", (10.4, 0.3, 0.035), (5.0, -0.95, 0.0175), IVORY)] + [box("m", (0.014, 0.14 if i % 10 == 0 else 0.07, 0.004), (i / 10, -0.85, 0.037), DARK) for i in range(101) if i % 2 == 0]
    join("Carpet", parts)
