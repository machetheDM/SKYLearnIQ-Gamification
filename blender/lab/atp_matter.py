"""Models that only the matter part of the ATP additions needs. See docs/lab-authoring.md."""
from shapes import *  # noqa: F401,F403
from lab.kit import *  # noqa: F401,F403

ENAMEL, PLASTIC = mat("Matte", "EFEBDD"), mat("Clear", "D9ECF6")


def turned(o, axis, degrees, at):
    """Turn a part about the origin and then put it at a point."""
    o.data.transform(Matrix.Translation(o.location))
    o.data.transform(Matrix.Rotation(math.radians(degrees), 4, axis))
    o.location = at
    return o


# ---- mass and atoms
@model
def AtpMatterBottle():
    """Clear plastic bottle of 500 cm³ with a wide neck. A tube of acid fits inside it."""
    glassware("Bottle", [(0.30, 0.04), (0.345, 0.09), (0.345, 1.15), (0.31, 1.29), (0.215, 1.42), (0.215, 1.6)], wall=0.016, rim=0, m=PLASTIC, seg=36)
    ridges = [lathe("ridge", [(0.236, z), (0.248, z + 0.012), (0.236, z + 0.024)], PLASTIC, seg=36) for z in (1.47, 1.52)]
    join("Thread", ridges)
    anchor("Mouth", 0, 0, 1.6)


@model
def AtpMatterCap():
    """Screw cap for the bottle. Its origin is the lower edge of the cap."""
    blue = mat("Paint", "1D4ED8")
    ribs = [tube("rib", 0.012, 0.15, (0.262 * math.cos(a), 0.262 * math.sin(a), 0.08), blue, seg=6) for a in [i * math.tau / 28 for i in range(28)]]
    join("Cap", [lathe("cap", [(0.252, 0), (0.262, 0.005), (0.262, 0.16), (0.24, 0.185), (0, 0.185), (0, 0.17), (0.252, 0.17), (0.252, 0)], blue, seg=36)] + ribs, (0, 0, 0))


@model
def AtpMatterVial():
    """Glass tube of 60 cm³ that stands inside the bottle"""
    glassware("Glass", [(0.001, 0.02), (0.07, 0.035), (0.12, 0.08), (0.14, 0.15), (0.14, 1.06)], wall=0.013, rim=0.008, seg=24)
    anchor("Mouth", 0, 0, 1.06)


@model
def AtpMatterBoard():
    """A white display board on two feet, for a picture of the atoms. Its face is 5,2 wide and 3,3 high."""
    w, h, foot = 5.2, 3.3, 0.16
    join("Frame", [box("s", (0.09, 0.14, h + 0.18), (s * (w / 2 + 0.045), 0, foot + h / 2), WOOD, 0.015) for s in (-1, 1)]
         + [box("r", (w, 0.14, 0.09), (0, 0, z), WOOD, 0.015) for z in (foot - 0.045, foot + h + 0.045)]
         + [box("leg", (0.12, 0.9, 0.1), (s * 1.9, 0, 0.05), WOOD, 0.02) for s in (-1, 1)])
    box("Face", (w, 0.05, h), (0, 0.02, foot + h / 2), mat("Matte", "D3E5F0"))
    anchor("Low", -w / 2, -0.03, foot)
    anchor("High", w / 2, -0.03, foot + h)


# ---- molar volume
@model
def AtpMatterCylinder():
    """
    A large clear cylinder with a light piston, in a jacket of water. It is 28 cm wide inside, so 1 dm³ is 0,1624 high.
    Move the part Piston up by the height of the gas.
    """
    r, z0, each = 1.4, 0.3, 1 / (math.pi * 1.4 ** 2)       # height of 1 dm³
    top = z0 + 26.5 * each
    lathe("Base", [(0, 0), (1.95, 0), (2.0, 0.04), (2.0, 0.22), (1.94, z0), (0, z0)], mat("Paint", "334155"), seg=56, smooth=False)
    lathe("Glass", [(r, z0), (r, top), (r + 0.04, top), (r + 0.04, z0)], CLEAR, seg=56)
    lathe("Jacket", [(1.86, z0), (1.86, top - 0.3), (1.9, top - 0.3), (1.9, z0)], CLEAR, seg=56)
    disc = lathe("disc", [(0, 0), (r - 0.012, 0), (r - 0.012, 0.14), (r - 0.05, 0.16), (0, 0.16)], mat("Paint", "F59E0B"), seg=56, smooth=False)
    seal = lathe("seal", [(r - 0.004, 0.02), (r - 0.004, 0.06), (r - 0.05, 0.06)], RUBBER, seg=56)
    join("Piston", [disc, seal, tube("knob", 0.09, 0.16, (0, 0, 0.24), DARK, seg=18), tube("pad", 0.17, 0.05, (0, 0, 0.33), DARK, seg=18)], (0, 0, 0)).location = (0, 0, z0)
    marks = [box("m", (0.34 if i % 5 == 0 else 0.18, 0.006, 0.016), (0.62 - (0.17 if i % 5 == 0 else 0.09), -1.92, z0 + i * each), DARK) for i in range(1, 26)]
    marks += [lettering("n", str(i), 0.24, (0.86, -1.92, z0 + i * each), DARK) for i in range(5, 26, 5)] + [lettering("u", "dm³", 0.2, (0.9, -1.92, z0 + 1.2 * each), DARK)]
    join("Marks", marks)
    rng = random.Random(6)
    ice = []
    for i in range(46):
        a, s = i * math.tau / 23 + rng.random() * 0.2, 0.13 + 0.05 * rng.random()
        o = box("ice", (s, s, s), (0, 0, 0), mat("Glass", "F1FAFF"), 0.02)
        o.data.transform(Matrix.Rotation(rng.random() * 3, 4, Vector((rng.random(), rng.random(), 1)).normalized()))
        o.location = (1.64 * math.cos(a), 1.64 * math.sin(a), top - 0.5 - (i % 2) * 0.2 - 0.08 * rng.random())
        ice.append(o)
    join("Ice", ice, (0, 0, 0))
    box("Lcd", (0.95, 0.02, 0.17), (-0.05, -1.99, 0.13), BLACK)
    join("Inlet", [turned(tube("pipe", 0.05, 0.5, (0, 0, 0), STEEL, seg=12), "Y", 90, (-2.1, 0, 0.14)), turned(tube("nut", 0.085, 0.12, (0, 0, 0), BRASS, seg=6), "Y", 90, (-2.28, 0, 0.14))])
    anchor("Inlet", -2.36, 0, 0.14)
    anchor("Display", -0.05, -2.005, 0.13)
    anchor("Floor", 0, 0, z0)
    anchor("Top", 0, 0, top)
    anchor("One", 0, 0, z0 + each)


@model
def AtpMatterGasBottle():
    """Small steel gas bottle with a valve. Turn the part Wheel about y, and recolour the part Band."""
    lathe("Steel", [(0, 0), (0.3, 0), (0.34, 0.04), (0.34, 1.05), (0.3, 1.2), (0.18, 1.32), (0.1, 1.36), (0.1, 1.42), (0, 1.42)], mat("Metal", "AEB7C0"), seg=36)
    lathe("Band", [(0.342, 0.3), (0.35, 0.31), (0.35, 0.84), (0.342, 0.85)], mat("Paint", "F4F4EE"), seg=36)
    join("Valve", [tube("neck", 0.075, 0.26, (0, 0, 1.5), BRASS, seg=14), turned(tube("out", 0.05, 0.3, (0, 0, 0), BRASS, seg=12), "Y", 90, (0.17, 0, 1.52)), turned(tube("nut", 0.08, 0.08, (0, 0, 0), BRASS, seg=6), "Y", 90, (0.32, 0, 1.52))])
    spokes = [turned(tube("s", 0.016, 0.34, (0, 0, 0), RED, seg=6), "X", 90, (0, 0, 0)), turned(tube("s", 0.016, 0.34, (0, 0, 0), RED, seg=6), "Y", 90, (0, 0, 0))]
    ring = lathe("ring", [(0.15, -0.02), (0.19, -0.02), (0.19, 0.02), (0.15, 0.02), (0.15, -0.02)], RED, seg=24)
    join("Wheel", [ring, *spokes, tube("hub", 0.04, 0.09, (0, 0, -0.02), RED, seg=10)], (0, 0, 0)).location = (0, 0, 1.68)
    anchor("Out", 0.37, 0, 1.52)
    anchor("Label", 0, -0.36, 0.58)


@model
def AtpMatterSparkTube():
    """
    Thick glass tube of 100 cm³ that stands upside down in water. Two wires go through its closed end, for a spark.
    Zero is at the top.
    """
    r, z0, top, wall = 0.17, 0.02, 1.44, 0.045
    lathe("Glass", [(r, z0), (r, top - 0.08), (r - 0.05, top - 0.02), (0, top), (0, top + 0.06), (r - 0.02, top + 0.04), (r + wall, top - 0.06), (r + wall, z0), (r, z0)], CLEAR, seg=32)
    each = 0.1 / (math.pi * r * r) / 100
    marks = [box("m", (0.17 if i % 2 == 0 else 0.1, 0.006, 0.009), (-0.03, -r - wall - 0.004, top - 0.02 - i * 5 * each), DARK) for i in range(21)]
    marks += [lettering("n", str(v), 0.095, (0.13, -r - wall - 0.006, top - 0.02 - v * each), DARK) for v in (0, 20, 40, 60, 80, 100)]
    join("Marks", marks)
    wires = [pipe("w", [(s * 0.13, 0, top + 0.16), (s * 0.13, 0, top - 0.02), (s * 0.12, 0, top - 0.12), (s * 0.03, 0, top - 0.17)], 0.011, STEEL, 8) for s in (-1, 1)]
    join("Wires", wires + [tube("post", 0.03, 0.06, (s * 0.13, 0, top + 0.17), BRASS, seg=10) for s in (-1, 1)])
    anchor("Zero", 0, 0, top - 0.02)
    anchor("Hundred", 0, 0, top - 0.02 - 100 * each)
    anchor("Left", -0.13, 0, top + 0.2)
    anchor("Right", 0.13, 0, top + 0.2)
    anchor("Gap", 0, 0, top - 0.17)


@model
def AtpMatterTrough():
    """Low glass trough of water with a clamp stand at the back, for the spark tube. The tube stands at Tube."""
    w, d, h, t = 1.7, 1.2, 0.62, 0.04
    join("Glass", [box("b", (w, d, t), (0, 0, t / 2), CLEAR), *[box("s", (t, d, h), (s * (w / 2 - t / 2), 0, h / 2), CLEAR) for s in (-1, 1)], *[box("f", (w, t, h), (0, s * (d / 2 - t / 2), h / 2), CLEAR) for s in (-1, 1)]])
    join("Rim", [*[box("s", (0.06, d + 0.02, 0.05), (s * (w / 2 - 0.02), 0, h), CLEAR) for s in (-1, 1)], *[box("f", (w, 0.06, 0.05), (0, s * (d / 2 - 0.02), h), CLEAR) for s in (-1, 1)]])
    ring = []
    for i in range(9):
        a = math.radians(-20 + i * 27.5)
        b = box("ring", (0.035, 0.13, 0.1), (0, 0, 0), DARK)
        b.data.transform(Matrix.Rotation(a, 4, "Z"))
        b.location = (0.24 * math.cos(a), 0.24 * math.sin(a), 1.61)
        ring.append(b)
    join("Stand", [box("base", (1.3, 0.7, 0.1), (0, 1.05, 0.05), DARK, 0.03), tube("rod", 0.04, 2.7, (0, 0.95, 1.35), STEEL, seg=14), box("boss", (0.16, 0.18, 0.18), (0, 0.95, 1.61), DARK, 0.03), tube("arm", 0.03, 0.68, (0, 0.58, 1.61), STEEL, "Y", 10)] + ring)
    lathe("Block", [(0.2, 0.04), (0.3, 0.04), (0.3, 0.12), (0.2, 0.12), (0.2, 0.04)], IVORY, seg=24, smooth=False)
    anchor("Tube", 0, 0, 0.12)
    anchor("Water", 0, 0, 0.44)


@model
def AtpMatterSparker():
    """Spark box with a red button. The part Button goes down by 0,03."""
    box("Case", (0.9, 0.6, 0.34), (0, 0, 0.18), mat("Paint", "1F2937"), 0.04)
    tube("Button", 0.13, 0.1, (0, -0.06, 0.38), RED, seg=24)
    join("Front", [box("plate", (0.8, 0.02, 0.2), (0, -0.3, 0.18), YELLOW), lettering("t", "SPARK", 0.16, (0, -0.315, 0.18), DARK), *terminal(-0.3, 0.17, 0.35, RED, "Red"), *terminal(0.3, 0.17, 0.35, BLACK, "Black")])


# ---- heating
@model
def AtpMatterChamber():
    """
    A chamber that can be very cold or very hot. Its front is a window. The substance is in a glass vessel inside it,
    which stands at Vessel. Make the part Coil glow.
    """
    w, d, h, grey = 2.1, 1.5, 2.35, mat("Paint", "CBD5E1")
    shell = [box("floor", (w, d, 0.42), (0, 0, 0.21), grey, 0.03), box("roof", (w, d, 0.14), (0, 0, h), grey, 0.03), box("back", (w, 0.08, h - 0.4), (0, d / 2 - 0.04, 0.4 + (h - 0.4) / 2), mat("Matte", "E8EEF3"))]
    shell += [box("side", (0.1, d, h - 0.4), (s * (w / 2 - 0.05), 0, 0.4 + (h - 0.4) / 2), grey, 0.02) for s in (-1, 1)]
    shell += [box("foot", (0.2, 0.2, 0.05), (s * 0.8, t * 0.5, 0.0), RUBBER) for s in (-1, 1) for t in (-1, 1)]
    join("Case", shell)
    box("Window", (w - 0.2, 0.02, h - 0.5), (0, -d / 2 + 0.03, 0.42 + (h - 0.5) / 2), CLEAR)
    join("Panel", [box("lcd", (0.9, 0.02, 0.24), (-0.42, -d / 2 - 0.005, 0.21), BLACK), box("lamp", (0.09, 0.02, 0.09), (0.2, -d / 2 - 0.005, 0.21), mat("Matte", "7F1D1D"))])
    join("Knob", [tube("knob", 0.13, 0.09, (0.66, -d / 2 - 0.04, 0.21), DARK, "Y", 24), box("tick", (0.03, 0.02, 0.1), (0.66, -d / 2 - 0.09, 0.27), WHITE)], (0.66, -d / 2 - 0.04, 0.21))
    turns = [(0.62 * math.cos(a) * (0.35 + 0.65 * a / 15.7), 0.52 * math.sin(a) * (0.35 + 0.65 * a / 15.7), 0.47) for a in [i * 15.7 / 60 for i in range(61)]]
    pipe("Coil", turns, 0.026, mat("Glow", "5B4A45"), 8)
    join("Shelf", [box("bar", (w - 0.2, 0.03, 0.03), (0, y, 0.55), STEEL) for y in (-0.4, -0.2, 0, 0.2, 0.4)])
    anchor("Display", -0.42, -d / 2 - 0.02, 0.21)
    anchor("Vessel", 0, 0, 0.565)
    anchor("Roof", 0, 0, h + 0.07)


@model
def AtpMatterCell():
    """Round-bottomed glass vessel of 150 cm³ with a wide neck, for the substance. A thin probe measures the temperature."""
    r, c = 0.34, 0.37
    ring = [(0.001, 0.03)] + [(r * math.sin(a), c - r * math.cos(a)) for a in [math.radians(t) for t in range(15, 151, 15)]]
    glassware("Glass", ring + [(0.15, 0.76), (0.14, 0.86), (0.14, 1.3)], wall=0.018, rim=0.02, seg=32)
    join("Probe", [tube("rod", 0.014, 1.75, (0, 0, 1.03), STEEL, seg=8), tube("tip", 0.02, 0.1, (0, 0, 0.17), DARK, seg=8), tube("grip", 0.04, 0.2, (0, 0, 1.95), DARK, seg=12)])
    anchor("Mouth", 0, 0, 1.33)
    anchor("Middle", 0, 0, c)
    anchor("Wire", 0, 0, 2.05)


@model
def AtpMatterGauge():
    """Pressure gauge from 0 to 100 kPa on a stand. Turn the part Needle about z: 135 is 0 kPa and −135 is 100 kPa."""
    face = [tube("rim", 0.62, 0.16, (0, 0, 1.6), DARK, "Y", 48), tube("face", 0.56, 0.02, (0, -0.085, 1.6), WHITE, "Y", 48)]
    join("Dial", face + [box("base", (0.9, 0.7, 0.1), (0, 0.15, 0.05), DARK, 0.03), tube("rod", 0.045, 1.0, (0, 0.05, 0.55), STEEL, seg=12)])
    marks = []
    for i in range(21):
        a = math.radians(225 - i * 13.5)
        long = 0.1 if i % 4 == 0 else 0.055
        m = box("m", (long, 0.006, 0.016), (0, 0, 0), DARK)
        m.data.transform(Matrix.Rotation(-a, 4, "Y"))
        m.location = ((0.52 - long / 2) * math.cos(a), -0.1, 1.6 + (0.52 - long / 2) * math.sin(a))
        marks.append(m)
        if i % 4 == 0:
            marks.append(lettering("n", str(i * 5), 0.13, (0.35 * math.cos(a), -0.1, 1.6 + 0.35 * math.sin(a)), DARK))
    marks.append(lettering("u", "kPa", 0.15, (0, -0.1, 1.24), DARK))
    join("Marks", marks)
    join("Needle", [side_profile("n", [(-0.028, -0.12), (0.028, -0.12), (0.006, 0.44), (-0.006, 0.44)], 0.012, RED, bevel=0.001), tube("hub", 0.045, 0.03, (0, 0, 0), DARK, "Y", 16)], (0, 0, 0)).location = (0, -0.115, 1.6)
    anchor("In", -0.62, 0, 1.6)
