"""Models for the organic experiments."""
import random

from .kit import *  # noqa: F403

GREY, TIN = mat("Matte", "9AA3AB"), mat("Metal", "AEB6BE")
FOAM, ORANGE = mat("Matte", "F7F3E8"), mat("Paint", "EA580C")


def turned(o, axis, degrees, at=None):
    """Turn a part about its own middle, and then move it."""
    o.data.transform(Matrix.Rotation(math.radians(degrees), 4, axis))
    if at:
        o.location = at
    return o


# ---- heating and holding
@model
def WarmPlate():
    """Electric hot plate, used because it has no flame. Turn the part Knob about z, and make Light glow."""
    join("Body", [box("body", (1.5, 1.5, 0.3), (0, 0, 0.19), IVORY, 0.05), box("front", (1.36, 0.02, 0.18), (0, -0.755, 0.18), GREY), *[tube("foot", 0.08, 0.05, (x, y, 0.025), RUBBER, seg=12) for x in (-0.6, 0.6) for y in (-0.6, 0.6)]])
    lathe("Plate", [(0, 0.33), (0.58, 0.33), (0.6, 0.36), (0.58, 0.4), (0, 0.4)], mat("Metal", "5B6168"))
    join("Knob", [tube("knob", 0.085, 0.08, (0.42, -0.79, 0.18), DARK, "Y", 20), box("tick", (0.018, 0.02, 0.06), (0.42, -0.83, 0.22), WHITE)], (0.42, -0.79, 0.18))
    ball("Light", 0.035, (0.1, -0.765, 0.18), RED)
    anchor("Top", 0, 0, 0.4)
    anchor("Display", -0.32, -0.77, 0.18)


@model
def BeakerLarge():
    """600 cm³, for a water or oil bath"""
    glassware("Glass", [(0.42, 0.04), (0.46, 0.09), (0.46, 1.2)])
    join("Marks", [box("m", (0.16, 0.006, 0.011), (0, -0.487, 0.2 + i * 0.15), WHITE) for i in range(6)])
    anchor("Mouth", 0, 0, 1.23)


@model
def BoilingTube():
    """A wide test tube, 25 mm across"""
    glassware("Glass", [(0.001, 0.02), (0.07, 0.035), (0.11, 0.08), (0.122, 0.14), (0.122, 1.48)], wall=0.013, rim=0.014, seg=24)
    anchor("Mouth", 0, 0, 1.5)


@model
def SideStand():
    """Retort stand to the left of the origin, so that a hot plate fits under the clamp."""
    join("Base", [box("base", (0.95, 1.5, 0.12), (-1.4, 0, 0.06), DARK, 0.03), tube("rod", 0.045, 5.0, (-1.4, 0, 2.6), STEEL, seg=14)])
    arm = turned(tube("arm", 0.03, 1.2, (0, 0, 0), STEEL, seg=10), "Y", 90, (-0.78, 0, 0))
    join("Clamp", [box("boss", (0.2, 0.18, 0.2), (-1.4, 0, 0), DARK, 0.03), arm, box("back", (0.05, 0.36, 0.1), (-0.2, 0, 0), DARK, 0.01),
                   box("jaw", (0.32, 0.05, 0.1), (-0.05, -0.16, 0), DARK, 0.01), box("jaw", (0.32, 0.05, 0.1), (-0.05, 0.16, 0), DARK, 0.01)], (0, 0, 0))


@model
def TeatPipette():
    """Dropping pipette with its tip at the origin"""
    lathe("Glass", [(0.012, 0), (0.02, 0.35), (0.045, 0.5), (0.045, 1.0), (0.035, 1.0), (0.035, 0.5), (0.008, 0.35), (0.004, 0)], CLEAR, seg=14)
    lathe("Teat", [(0, 0.96), (0.055, 0.96), (0.06, 1.05), (0.085, 1.2), (0.07, 1.34), (0, 1.4)], mat("Matte", "C2410C"), seg=16)
    anchor("Tip", 0, 0, 0)


# ---- distilling
SLOPE = [(0.1, 1.7), (3.0, 0.62)]


def along(t):
    (x0, z0), (x1, z1) = SLOPE
    return (x0 + (x1 - x0) * t, 0, z0 + (z1 - z0) * t)


@model
def StillFlask():
    """100 cm³ distilling flask with a side arm to the right. Its lowest point is the origin."""
    r, c, neck = 0.29, 0.33, 0.1
    ring = [(max(0.001, r * math.sin(a)), c - r * math.cos(a)) for a in [math.pi * i / 16 for i in range(15)] if r * math.sin(a) > neck or a < 1]
    glassware("Glass", ring + [(neck, 0.66), (neck, 2.0)], wall=0.016, rim=0.02)
    pipe("Arm", [along(0), along(0.2)], 0.045, CLEAR)
    lathe("Bung", [(0, 1.92), (0.09, 1.92), (0.115, 2.12), (0, 2.12)], RUBBER, seg=20)
    anchor("Bulb", 0, 0, 1.68)
    anchor("Neck", 0, 0, 1.3)


@model
def StillCondenser():
    """Water-cooled condenser. Stand it at the same place as StillFlask. Drops leave at Drip."""
    a, b = Vector(along(0.24)), Vector(along(0.9))
    d = (b - a).normalized()
    pipe("Tube", bend([along(0.14), along(0.98), (3.02, 0, 0.36)], 0.12), 0.05, CLEAR)
    jacket = [(0.05, 0), (0.13, 0.08), (0.13, (b - a).length - 0.08), (0.05, (b - a).length)]
    o = lathe("Jacket", jacket, mat("Clear", "BFE3F7"), seg=24)
    o.data.transform(d.to_track_quat("Z", "Y").to_matrix().to_4x4())
    o.location = a
    low, high = Vector(along(0.84)), Vector(along(0.3))
    join("Hoses", [pipe("in", bend([low + Vector((0, 0, -0.1)), low + Vector((0, 0, -0.35)), low + Vector((0.1, 0.9, -0.5)), (2.4, 2.4, -0.45)], 0.3), 0.045, mat("Matte", "B4532A"), 10),
                   pipe("out", bend([high + Vector((0, 0, 0.1)), high + Vector((0, 0, 0.4)), high + Vector((0.05, 0.9, 0.3)), (0.9, 2.4, -0.45)], 0.3), 0.045, mat("Matte", "B4532A"), 10)])
    join("Collars", [turned(tube("c", 0.075, 0.12, (0, 0, 0), RUBBER, seg=16), "Y", 90 + math.degrees(math.atan2(-d.z, d.x)), p) for p in (along(0.235), along(0.905))])
    anchor("Middle", *along(0.57))
    anchor("Drip", 3.02, 0, 0.36)
    anchor("Start", *along(0.0))
    anchor("End", *along(0.98))


@model
def StillThermometer():
    """0 to 200 °C, with its bulb at the origin. Stretch the part Thread upwards from Zero (scale y is °C ÷ 200)."""
    lathe("Glass", [(0, -0.03), (0.036, -0.01), (0.036, 2.45), (0, 2.48)], CLEAR, seg=14)
    join("Bulb", [ball("b", 0.033, (0, 0, 0.02), RED), tube("stem", 0.012, 0.48, (0, 0, 0.27), RED, seg=8)])
    join("Thread", [tube("thread", 0.012, 1.8, (0, 0, 1.4), RED, seg=8)], (0, 0, 0.5))
    join("Marks", scale_marks(0, 0.5, 2.3, 20, DARK, long=0.05, every=5, y=-0.038, width=0.006))
    anchor("Zero", 0, 0, 0.5)
    anchor("TwoHundred", 0, 0, 2.3)


# ---- bromine water
@model
def SunLamp():
    """Bright lamp that stands in for sunlight. It shines down to the left. Show or hide the part Beam."""
    join("Body", [lathe("foot", [(0, 0), (0.42, 0), (0.42, 0.06), (0.08, 0.1), (0, 0.1)], DARK), pipe("arm", bend([(0, 0, 0.08), (0.12, 0, 1.3), (-0.1, 0, 2.3), (-0.42, 0, 2.42)], 0.35), 0.035, STEEL, 10)])
    d = Vector((-0.72, 0, -0.69)).normalized()
    turn = (-d).to_track_quat("Z", "Y").to_matrix().to_4x4()
    top = Vector((-0.42, 0, 2.42))
    for name, shape, m in (("Shade", [(0, 0.1), (0.12, 0.08), (0.36, -0.36), (0.34, -0.36), (0.1, 0.04), (0, 0.04)], mat("Paint", "1D4ED8")),
                           ("Bulb", [(0, 0.0), (0.1, -0.05), (0.17, -0.2), (0.12, -0.32), (0, -0.36)], mat("Glow", "FFF2C4")),
                           ("Beam", [(0.33, -0.36), (1.7, -2.95)], mat("Beam", "FFE9A3"))):
        o = lathe(name, shape, m, seg=24)
        o.data.transform(turn)
        o.location = top
    anchor("Bulb", *(top + d * 0.2))


@model
def DarkBox():
    """Black box, open below, that covers a TubeRack to keep light out."""
    card = mat("Matte", "1B1E24")
    join("Card", [box("top", (3.1, 0.95, 0.05), (0, 0, 1.95), card), *[box("long", (3.1, 0.05, 1.95), (0, y, 0.975), card) for y in (-0.45, 0.45)], *[box("end", (0.05, 0.95, 1.95), (x, 0, 0.975), card) for x in (-1.53, 1.53)]])
    lettering("Word", "KEEP DARK", 0.32, (0, -0.48, 1.1), WHITE)


# ---- cracking
@model
def CrackTube():
    """Hard glass tube lying along x and closed at the left: wool soaked in paraffin, then the catalyst. Colour the part Catalyst to heat it."""
    inside = [(0.001, -1.02), (0.07, -1.0), (0.11, -0.95), (0.12, -0.88), (0.12, 1.0)]
    outer = [(r + 0.014, z - (0.014 if i == 0 else 0)) for i, (r, z) in enumerate(inside)]
    turned(lathe("Glass", outer + [(0.15, 1.0), (0.15, 1.03), (0.12, 1.03)] + list(reversed(inside)), CLEAR, seg=28), "Y", 90)
    rnd = random.Random(4)
    join("Wool", [ball("w", 0.065, (-0.86 + rnd.random() * 0.3, (rnd.random() - 0.5) * 0.09, (rnd.random() - 0.5) * 0.09), FOAM) for _ in range(9)])
    bits = []
    for _ in range(22):
        o = box("p", (0.09, 0.08, 0.05), (0, 0, 0), mat("Glow", "B4674A"), 0.008)
        o.data.transform(Matrix.Rotation(rnd.random() * 6, 4, Vector((rnd.random(), rnd.random(), rnd.random() + 0.1)).normalized()))
        o.location = (-0.22 + rnd.random() * 0.5, (rnd.random() - 0.5) * 0.12, -0.065 + rnd.random() * 0.07)
        bits.append(o)
    join("Catalyst", bits)
    turned(lathe("Bung", [(0, 0), (0.1, 0), (0.135, 0.2), (0, 0.2)], RUBBER, seg=20), "Y", 90, (0.9, 0, 0))
    pipe("Outlet", [(0.86, 0, 0), (1.42, 0, 0)], 0.04, CLEAR)
    join("Crack", [pipe("c", [(x + 0.03 * ((i * 7) % 3 - 1), -0.138 * math.cos(a), 0.138 * math.sin(a)) for i, a in enumerate([-1.3 + 0.25 * k for k in range(11)])], 0.007, WHITE, 5) for x in (-0.1, 0.12, 0.3)])
    anchor("Outlet", 1.42, 0, 0)
    anchor("Wool", -0.7, 0, 0)
    anchor("Catalyst", 0.02, 0, 0)


@model
def CrackStand():
    """Retort stand whose clamp grips a tube that lies along x. Move the part Clamp up."""
    join("Base", [box("base", (1.1, 1.2, 0.12), (0, 1.0, 0.06), DARK, 0.03), tube("rod", 0.045, 3.6, (0, 0.8, 1.9), STEEL, seg=14)])
    join("Clamp", [box("boss", (0.18, 0.2, 0.2), (0, 0.8, 0), DARK, 0.03), tube("arm", 0.03, 0.6, (0, 0.46, 0), STEEL, "Y", 10), box("back", (0.1, 0.05, 0.36), (0, 0.19, 0), DARK, 0.01),
                   box("jaw", (0.1, 0.32, 0.05), (0, 0.04, 0.165), DARK, 0.01), box("jaw", (0.1, 0.32, 0.05), (0, 0.04, -0.165), DARK, 0.01)], (0, 0, 0))


@model
def GasTrough():
    """Glass trough for collecting gas over water, with a shelf that has a hole in the top and a slot on the left."""
    glassware("Glass", [(0.86, 0.04), (0.9, 0.08), (0.9, 0.85)], wall=0.03)
    def wall(bm):
        a = [math.radians(d) for d in range(-150, 151, 20)]
        rings = [[bm.verts.new((r * math.cos(t), r * math.sin(t), z)) for t in a] for r, z in ((0.3, 0.05), (0.3, 0.38), (0.26, 0.38), (0.26, 0.05))]
        for p, q in zip(rings, rings[1:] + rings[:1]):
            for i in range(len(a) - 1):
                bm.faces.new((p[i], p[i + 1], q[i + 1], q[i]))
        for i in (0, -1):
            bm.faces.new([r[i] for r in rings])
    join("Shelf", [lathe("top", [(0.05, 0.36), (0.3, 0.36), (0.3, 0.4), (0.05, 0.4), (0.05, 0.36)], IVORY, seg=24), from_bmesh("w", wall, IVORY)])
    anchor("Hole", 0, 0, 0.4)


@model
def DeliveryJ():
    """Glass delivery tube. Gas comes in at Top, and leaves at Tip under the trough's shelf."""
    pipe("Glass", bend([(-0.95, 0, 1.95), (-0.55, 0, 1.95), (-0.55, 0, 0.2), (0, 0, 0.2), (0, 0, 0.34)], 0.12), 0.04, CLEAR)
    anchor("Top", -0.95, 0, 1.95)
    anchor("Tip", 0, 0, 0.34)


@model
def GasRack():
    """Small rack for four test tubes at Tube1 to Tube4"""
    bars = [box("top", (1.75, 0.45, 0.06), (0, 0, 0.95), WOOD, 0.01), box("base", (1.75, 0.45, 0.1), (0, 0, 0.05), WOOD, 0.01)] + [box("end", (0.07, 0.45, 0.95), (s * 0.84, 0, 0.5), WOOD) for s in (-1, 1)]
    for i in range(4):
        x = -0.6 + i * 0.4
        bars.append(lathe("hole", [(0.105, 0.975), (0.13, 0.985)], DARK, at=(x, 0, 0), seg=20))
        anchor(f"Tube{i + 1}", x, 0, 0.1)
    join("Rack", bars)


@model
def TubeBung():
    """Stopper for a TestTube. Stand it at the same place as the tube."""
    lathe("Bung", [(0, 1.44), (0.078, 1.44), (0.11, 1.64), (0, 1.64)], RUBBER, seg=18)


# ---- slime
@model
def MixCup():
    """See-through plastic cup"""
    glassware("Glass", [(0.27, 0.03), (0.36, 0.85)], wall=0.014, rim=0.02, m=mat("Clear", "F1F5F9"))
    anchor("Mouth", 0, 0, 0.88)


@model
def StirStick():
    """Wooden stick with its lower end at the origin"""
    box("Stick", (0.09, 0.03, 1.5), (0, 0, 0.75), mat("Matte", "D9B77E"), 0.012)


@model
def GlueBottle():
    """White glue in a squeeze bottle. Write on the Label."""
    lathe("Body", [(0, 0), (0.3, 0), (0.32, 0.04), (0.32, 0.95), (0.12, 1.15), (0, 1.15)], mat("Paint", "F8FAFC"))
    lathe("Cap", [(0, 1.13), (0.13, 1.13), (0.11, 1.32), (0.035, 1.55), (0, 1.55)], ORANGE)
    lathe("Band", [(0.324, 0.2), (0.324, 0.78)], mat("Paint", "0E7490"))
    anchor("Label", 0, -0.335, 0.49)


RAMP = 16     # degrees


@model
def SlimeBoard():
    """A slope 40 cm long that runs down to the right, with a mark at every centimetre. Zero is at the top left."""
    c, s = math.cos(math.radians(RAMP)), math.sin(math.radians(RAMP))
    top = Vector((-2.05, 0, 1.42))
    def at(d, y, up):
        return tuple(top + Vector((c * d + s * up, y, -s * d + c * up)))
    def flat(o, d, y, up):
        return turned(o, "Y", RAMP, at(d, y, up))
    parts = [flat(box("b", (4.5, 1.1, 0.08), (0, 0, 0), WHITE, 0.01), 2.0, 0, -0.045), flat(box("e", (4.5, 0.06, 0.16), (0, 0, 0), BLUE, 0.01), 2.0, 0.55, 0)]
    parts += [box("leg", (0.1, 0.9, 1.44), (-2.1, 0, 0.68), WOOD), box("foot", (0.1, 0.9, 0.16), (1.98, 0, 0.08), WOOD)]
    join("Board", parts)
    # The scale is on a rail along the front edge, so that it faces the viewer.
    flat(box("Rail", (4.5, 0.05, 0.36), (0, 0, 0), YELLOW, 0.01), 2.0, -0.58, -0.17)
    marks = [flat(box("m", (0.014, 0.012, 0.15 if i % 10 == 0 else 0.11 if i % 5 == 0 else 0.07), (0, 0, 0), DARK), i * 0.1, -0.606, -(0.075 if i % 10 == 0 else 0.055 if i % 5 == 0 else 0.035)) for i in range(41)]
    marks += [flat(lettering("n", str(i), 0.2, (0, 0, 0), DARK), i * 0.1, -0.61, -0.25) for i in (0, 10, 20, 30, 40)]
    join("Marks", marks)
    anchor("Zero", *at(0, 0, 0))
    anchor("Forty", *at(4, 0, 0))


@model
def SlimePeg():
    """Wooden peg that grips slime at the origin. Its handle points up."""
    parts = [turned(box("leg", (0.09, 0.16, 1.0), (0, 0, 0), mat("Matte", "D9B77E"), 0.015), "Y", s * 7, (s * 0.09, 0, 0.42)) for s in (-1, 1)]
    join("Peg", parts + [tube("spring", 0.09, 0.18, (0, 0, 0.42), TIN, "Y", 16)], (0, 0, 0))


@model
def DropRule():
    """Upright ruler 40 cm tall, on a foot, for measuring how high a ball bounces"""
    join("Body", [box("rule", (0.42, 0.05, 4.1), (0, 0, 2.1), YELLOW, 0.01), box("foot", (0.9, 0.7, 0.1), (0, 0.1, 0.05), DARK, 0.02)])
    marks = [box("m", (0.24 if i % 10 == 0 else 0.17 if i % 5 == 0 else 0.1, 0.008, 0.012), (0.2 - (0.12 if i % 10 == 0 else 0.085 if i % 5 == 0 else 0.05), -0.027, 0.1 + i * 0.1), DARK) for i in range(41)]
    marks += [lettering("n", str(i), 0.17, (-0.1, -0.03, 0.1 + i * 0.1 + (0.09 if i < 40 else -0.1)), DARK) for i in (10, 20, 30, 40)]
    join("Marks", marks)
    anchor("Zero", 0, 0, 0.1)


@model
def ZoomLens():
    """A big magnifying glass that faces the viewer, for the view of the molecules. Its middle is the origin."""
    turned(lathe("Glass", [(0, -0.02), (1.32, -0.02), (1.32, 0.02), (0, 0.02)], mat("Matte", "EAF4FB"), seg=48), "X", 90, (0, 0.14, 0))
    rim = turned(lathe("rim", [(1.3, -0.1), (1.42, -0.1), (1.42, 0.1), (1.3, 0.1), (1.3, -0.1)], DARK, seg=48), "X", 90)
    handle = turned(lathe("handle", [(0, 1.38), (0.09, 1.38), (0.12, 1.6), (0.13, 2.1), (0, 2.15)], mat("Paint", "7A4A1E"), seg=18), "Y", 135)
    join("Rim", [rim, handle])


# ---- molecules
@model
def MoleculeStand():
    """Low round turntable for the molecule models. Turn the part Top about y."""
    lathe("Base", [(0, 0), (2.5, 0), (2.5, 0.12), (2.35, 0.2), (0, 0.2)], mat("Matte", "334155"), seg=64)
    join("Top", [lathe("disc", [(0, 0.2), (2.2, 0.2), (2.2, 0.27), (0, 0.27)], mat("Matte", "E2E8F0"), seg=64), *[tube("dot", 0.05, 0.02, (2.02 * math.cos(a), 2.02 * math.sin(a), 0.275), BLUE, seg=12) for a in [math.tau * i / 12 for i in range(12)]]], (0, 0, 0))


# ---- fuels. In HomeKitchen 1 unit is 10 cm; in StreetGarage 1 unit is 50 cm.
@model
def HomeKitchen():
    """A small kitchen with a table. Move the part Sash up by 0 to 2,4 to open the window."""
    wall, plaster = mat("Matte", "EFD9B4"), mat("Matte", "D98E5F")
    room = [box("table", (15, 6.2, 0.35), (0, 0.4, -0.18), mat("Matte", "A9713F"), 0.05), box("cloth", (13.4, 6.24, 0.02), (0, 0.38, 0.0), mat("Matte", "7FB2A5")), box("drop", (13.4, 0.04, 0.9), (0, -2.74, -0.45), mat("Matte", "6BA092"))]
    room += [box("floor", (60, 40, 0.2), (0, -5, -8), mat("Matte", "9C7A5B"))]
    # The wall is four pieces round a real window.
    room += [box("wl", (22, 0.3, 24), (-14.2, 7, 4), wall), box("wr", (22, 0.3, 24), (14.2, 7, 4), wall), box("wb", (6.4, 0.3, 10.6), (0, 7, -2.7), wall), box("wt", (6.4, 0.3, 8), (0, 7, 12.2), wall)]
    room += [box("skirt", (60, 0.1, 2.2), (0, 6.82, -0.2), plaster)]
    room += [box("sky", (14, 0.1, 9), (0, 10, 6), mat("Flat", "A9D5F0")), box("veld", (14, 0.1, 2.4), (0, 9.9, 2.4), mat("Flat", "93B878"))]
    room += [box("f", s, p, WHITE) for s, p in (((0.3, 0.5, 6), (-3.2, 6.9, 5.4)), ((0.3, 0.5, 6), (3.2, 6.9, 5.4)), ((6.7, 0.5, 0.3), (0, 6.9, 8.3)), ((6.9, 0.8, 0.3), (0, 6.75, 2.5)))]
    room += [box("shelf", (4.6, 1.3, 0.15), (8.2, 6.2, 5.0), WOOD)]
    for i, c in enumerate(("DC2626", "F59E0B", "2563EB", "10B981")):
        room.append(tube("tin", 0.42, 0.9 + 0.2 * (i % 2), (6.6 + i * 1.05, 6.2, 5.52 + 0.1 * (i % 2)), mat("Paint", c), seg=18))
    join("Room", room)
    def sash(z, y):
        return [box("s", (6.1, 0.12, 0.2), (0, y, z), WHITE), box("s", (6.1, 0.12, 0.2), (0, y, z + 2.7), WHITE), *[box("s", (0.2, 0.12, 2.9), (x, y, z + 1.35), WHITE) for x in (-2.95, 0, 2.95)]]
    join("TopSash", sash(5.45, 7.0))
    join("Sash", sash(2.75, 6.8), (0, 0, 0))


@model
def GasAlarm():
    """Carbon monoxide alarm. Make the part Light glow, and write on the Display."""
    join("Case", [box("case", (1.9, 0.4, 1.3), (0, 0, 0), WHITE, 0.12), box("lcd", (1.3, 0.04, 0.6), (0, -0.2, 0.16), mat("Matte", "C7D3C0")), *[box("slot", (0.05, 0.04, 0.22), (-0.6 + i * 0.12, -0.2, -0.4), GREY) for i in range(6)]])
    ball("Light", 0.1, (0.6, -0.2, -0.4), RED)
    anchor("Display", 0, -0.24, 0.16)


@model
def GasRing():
    """Gas ring on a 3 kg LPG cylinder. Flames start at Ring; a pot stands at Top."""
    lathe("Cylinder", [(0, 0), (0.95, 0), (1.0, 0.08), (1.25, 0.25), (1.3, 0.5), (1.3, 1.5), (1.15, 1.85), (0.6, 2.1), (0, 2.15)], mat("Paint", "8D99A6"), seg=36)
    join("Burner", [tube("valve", 0.18, 0.4, (0, 0, 2.3), BRASS, seg=16), tube("pipe", 0.09, 0.7, (0, 0, 2.6), BRASS, seg=14), tube("collar", 0.14, 0.16, (0, 0, 2.62), STEEL, seg=16),
                    lathe("ring", [(0, 2.9), (0.3, 2.86), (0.62, 2.95), (0.62, 3.06), (0.5, 3.1), (0, 3.08)], DARK, seg=32),
                    *[pipe("arm", bend([(0.1 * math.cos(a), 0.1 * math.sin(a), 2.75), (1.05 * math.cos(a), 1.05 * math.sin(a), 2.85), (1.0 * math.cos(a), 1.0 * math.sin(a), 3.5), (0.45 * math.cos(a), 0.45 * math.sin(a), 3.5)], 0.15), 0.05, DARK, 8) for a in [math.tau * i / 4 + 0.78 for i in range(4)]]])
    tube("Knob", 0.17, 0.2, (0, -0.32, 2.3), RED, "Y", 16)
    lettering("Word", "LPG", 0.55, (0, -1.31, 1.0), WHITE)
    anchor("Ring", 0, 0, 3.08)
    anchor("Top", 0, 0, 3.55)


@model
def WickStove():
    """Paraffin wick stove. Flames start at Ring; a pot stands at Top."""
    blue = mat("Paint", "0E7490")
    join("Body", [box("tank", (2.7, 2.7, 0.8), (0, 0, 0.55), blue, 0.12), *[box("leg", (0.12, 0.12, 3.3), (x, y, 1.65), DARK) for x in (-1.25, 1.25) for y in (-1.25, 1.25)],
                  tube("cap", 0.2, 0.12, (0.9, -0.9, 1.0), BRASS, seg=16), lathe("chimney", [(0.62, 0.95), (0.62, 2.6), (0.7, 2.6), (0.7, 0.95)], TIN, seg=36), *[box("bar", (2.6, 0.08, 0.08), (0, y, 3.3), DARK) for y in (-1.25, -0.45, 0.45, 1.25)], *[box("bar", (0.08, 2.6, 0.08), (x, 0, 3.3), DARK) for x in (-1.25, 1.25)]])
    join("Holes", [tube("h", 0.07, 0.02, (0.705 * math.sin(a), -0.705 * math.cos(a), 1.3 + 0.3 * k), BLACK, "Y", 10) for k in range(4) for a in [math.radians(d + 10 * (k % 2)) for d in (-50, -25, 0, 25, 50)]])
    lathe("Wick", [(0.4, 2.45), (0.4, 2.66), (0.55, 2.66), (0.55, 2.45)], mat("Glow", "7C3A12"), seg=30)
    tube("Knob", 0.16, 0.2, (0.95, -1.42, 0.6), RED, "Y", 16)
    lettering("Word", "PARAFFIN", 0.42, (-0.25, -1.36, 0.55), WHITE)
    anchor("Ring", 0, 0, 2.66)
    anchor("Top", 0, 0, 3.35)


@model
def CookPot():
    """Pot with a lid. Colour the part Soot from the pot's own colour to black."""
    lathe("Pot", [(0, 0.03), (1.2, 0.03), (1.3, 0.15), (1.32, 1.3), (1.38, 1.35), (0, 1.35)], mat("Metal", "C9CED6"), seg=40)
    lathe("Soot", [(0, 0), (1.22, 0), (1.325, 0.13), (1.327, 0.5)], mat("Metal", "B9BEC6"), seg=40)
    join("Lid", [lathe("l", [(1.36, 1.34), (1.34, 1.42), (0.7, 1.56), (0, 1.6)], TIN, seg=40), ball("k", 0.14, (0, 0, 1.72), BLACK), *[box("h", (0.34, 0.5, 0.12), (s * 1.45, 0, 1.0), BLACK, 0.04) for s in (-1, 1)]])
    anchor("Steam", 0.9, -0.5, 1.5)


@model
def StreetGarage():
    """A small garage, open towards the viewer, with a roller door at the back. Stretch the part Door upwards (scale y from 1 to 0,1)."""
    brick, dark = mat("Matte", "C58B64"), mat("Matte", "A9A296")
    room = [box("floor", (15, 13, 0.3), (0, 0.5, -0.15), dark), box("yard", (60, 60, 0.1), (0, 10, -0.35), mat("Matte", "B8A88A"))]
    room += [box("sl", (3.2, 0.3, 6.6), (-5.9, 6.5, 3.3), brick), box("sr", (3.2, 0.3, 6.6), (5.9, 6.5, 3.3), brick), box("lintel", (15, 0.3, 1.4), (0, 6.5, 5.9), brick), box("side", (0.3, 13, 6.6), (-7.4, 0.2, 3.3), brick)]
    room += [box("sky", (60, 0.1, 30), (0, 26, 8), mat("Flat", "A9D5F0")), box("hill", (60, 0.1, 5), (0, 25.9, 1.4), mat("Flat", "93B878"))]
    room += [tube("tyre", 0.7, 0.42, (-6.2, 5.2, 0.22 + i * 0.43), RUBBER, seg=24) for i in range(3)] + [box("bench", (2.6, 1.1, 0.15), (5.7, 5.7, 1.9), WOOD), *[box("l", (0.15, 0.9, 1.85), (x, 5.7, 0.93), WOOD) for x in (4.6, 6.8)], box("toolbox", (1.2, 0.6, 0.55), (5.6, 5.7, 2.25), RED, 0.05)]
    join("Room", room)
    slats = [box("s", (8.6, 0.1, 0.46), (0, 6.4, 0.25 + 0.5 * i), TIN) for i in range(10)] + [box("back", (8.6, 0.05, 5.0), (0, 6.46, 2.5), GREY)]
    join("Door", slats, (0, 6.4, 5.1))


@model
def TaxiVan():
    """Minibus taxi, 4,7 m long at 1 unit = 50 cm, facing right. Exhaust gas leaves at Exhaust."""
    white, glass = mat("Paint", "F8FAFC"), mat("Glass", "23394F")
    side = [(-4.6, 0.75), (-4.7, 1.2), (-4.6, 3.4), (-4.2, 3.95), (2.0, 3.95), (3.3, 2.55), (4.45, 2.2), (4.7, 1.5), (4.65, 0.75)]
    parts = [side_profile("body", side, 3.2, white, bevel=0.14), box("sill", (8.6, 3.0, 0.4), (0, 0, 0.75), DARK, 0.05), box("bump", (0.35, 3.1, 0.5), (4.6, 0, 0.9), DARK, 0.08), box("bumpb", (0.3, 3.1, 0.5), (-4.62, 0, 0.9), DARK, 0.08)]
    parts += [box("stripe", (8.4, 3.25, 0.2), (-0.1, 0, 1.75), mat("Paint", "F59E0B"))]
    parts += [box("lampf", (0.12, 0.5, 0.35), (4.62, y, 1.7), LAMP, 0.04) for y in (-1.15, 1.15)] + [box("lampb", (0.1, 0.35, 0.7), (-4.68, y, 1.9), RED, 0.03) for y in (-1.3, 1.3)]
    for s in (-1, 1):
        for x0, x1 in ((-4.3, -2.65), (-2.5, -0.85), (-0.7, 0.85)):
            parts.append(box("win", (x1 - x0, 0.04, 1.15), ((x0 + x1) / 2, s * 1.6, 2.95), glass, 0.01))
        front = side_profile("front", [(-0.75, -0.575), (-0.75, 0.575), (0.3, 0.575), (1.1, -0.45), (1.1, -0.575)], 0.04, glass, bevel=0.005)
        front.location = (1.77, s * 1.6, 2.95)
        parts += [front] + [box("line", (0.03, 0.02, 2.5), (x, s * 1.605, 2.2), GREY) for x in (-0.78, 0.94)]
    parts.append(turned(box("screen", (0.05, 2.7, 1.6), (0, 0, 0), glass, 0.01), "Y", -math.degrees(math.atan2(1.3, 1.4)), (2.72, 0, 3.27)))
    parts += [box("rear", (0.05, 2.5, 1.0), (-4.72, 0, 2.95), glass, 0.01)]
    join("Body", parts)
    wheels = []
    for x in (-3.0, 3.0):
        for y in (-1.42, 1.42):
            wheels += [tube("t", 0.68, 0.5, (x, y, 0.68), RUBBER, "Y", 28), tube("h", 0.36, 0.52, (x, y, 0.68), STEEL, "Y", 16)]
    join("Wheels", wheels)
    turned(tube("Pipe", 0.1, 0.8, (0, 0, 0), TIN, seg=12), "Y", 90, (-4.9, -0.9, 0.5))
    anchor("Exhaust", -5.32, -0.9, 0.5)
