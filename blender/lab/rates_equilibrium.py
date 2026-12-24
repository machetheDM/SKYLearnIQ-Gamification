"""Models for the rates_equilibrium experiments."""
import random

import bpy

from .kit import *  # noqa: F403

ICE, PAPER, SCREEN = mat("Glass", "CFE9F7"), mat("Matte", "FBFBF6"), mat("Flat", "F4F8FC")
CREAM, CORK = mat("Paint", "E8E4D8"), mat("Matte", "C2410C")


def lying(o, x=0.0, y=0.0, z=0.0):
    """Turn an upright tube so that it lies along x."""
    o.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    o.location = (x, y, z)
    return o


def scatter(count, inside, seed):
    """Random points in a disc, for grains and ice."""
    r = random.Random(seed)
    for _ in range(count):
        a, d = r.random() * math.tau, inside * math.sqrt(r.random())
        yield d * math.cos(a), d * math.sin(a), r


# ---- rate of reaction: the disappearing cross
@model
def WideFlask():
    """250 cm³ conical flask with a wide neck, so that you can look straight down into it"""
    glassware("Glass", [(0.45, 0.04), (0.49, 0.09), (0.475, 0.18), (0.34, 0.7), (0.32, 0.78), (0.32, 0.94)], wall=0.022)
    join("Marks", [box("m", (0.12, 0.006, 0.01), (0, -0.462 + 0.047 * i, 0.32 + i * 0.16), WHITE) for i in range(3)])
    anchor("Mouth", 0, 0, 0.97)


@model
def CrossCard():
    """White card with a black cross. The cross fits under a WideFlask."""
    box("Card", (1.5, 1.5, 0.02), (0, 0, 0.01), PAPER)
    bars = []
    for a in (45, -45):
        b = box("bar", (0.62, 0.075, 0.004), (0, 0, 0), mat("Flat", "111318"))
        b.data.transform(Matrix.Rotation(math.radians(a), 4, "Z"))
        b.location = (0, 0, 0.0225 + (a < 0) * 0.0005)
        bars.append(b)
    join("Cross", bars)


@model
def WaterBath():
    """Electric water bath. A flask stands inside at Floor. Write the temperature on Display."""
    w, d, h, t = 1.9, 1.5, 0.75, 0.1
    walls = [box("base", (w, d, 0.12), (0, 0, 0.1), CREAM, 0.02), box("front", (w, t, h), (0, -d / 2 + t / 2, 0.06 + h / 2), CREAM, 0.02), box("back", (w, t, h), (0, d / 2 - t / 2, 0.06 + h / 2), CREAM, 0.02),
             *[box("side", (t, d, h), (s * (w / 2 - t / 2), 0, 0.06 + h / 2), CREAM, 0.02) for s in (-1, 1)], *[box("foot", (0.16, 1.3, 0.06), (s * 0.75, 0, 0.03), RUBBER) for s in (-1, 1)],
             box("lcd", (0.72, 0.02, 0.3), (-0.3, -d / 2 - 0.01, 0.42), BLACK)]
    join("Body", walls)
    box("Lamp", (0.08, 0.03, 0.08), (0.75, -d / 2 - 0.01, 0.56), mat("Glow", "F97316"))
    join("Knob", [tube("k", 0.13, 0.08, (0, 0, 0), DARK, "Y", 20), box("tick", (0.025, 0.02, 0.1), (0, -0.045, 0.06), WHITE)], (0, 0, 0)).location = (0.42, -d / 2 - 0.04, 0.42)
    anchor("Display", -0.3, -d / 2 - 0.025, 0.42)
    anchor("Floor", 0, 0, 0.16)
    anchor("Water", 0, 0, 0.62)


@model
def CylinderSmall():
    """10 cm³ measuring cylinder"""
    glassware("Glass", [(0.07, 0.07), (0.07, 0.85)], wall=0.013, rim=0.015, seg=20)
    lathe("Foot", [(0, 0), (0.2, 0), (0.2, 0.04), (0.08, 0.06), (0, 0.06)], CLEAR, smooth=False, seg=6)
    join("Marks", scale_marks(0, 0.07, 0.72, 10, DARK, long=0.07, every=5, y=-0.085, width=0.007))
    anchor("Mouth", 0, 0, 0.87)


# ---- gas collection
@model
def HotPlate():
    """Small electric hot plate. A vessel stands at Top. Write the temperature on Display, and make Plate glow."""
    box("Body", (1.0, 1.05, 0.24), (0, 0, 0.14), CREAM, 0.04)
    tube("Plate", 0.4, 0.04, (0, 0, 0.28), mat("Glow", "4A3B38"), seg=30)
    join("Front", [box("lcd", (0.46, 0.02, 0.15), (-0.16, -0.53, 0.15), BLACK), tube("knob", 0.07, 0.06, (0.3, -0.54, 0.15), DARK, "Y", 16)])
    anchor("Display", -0.16, -0.545, 0.15)
    anchor("Top", 0, 0, 0.3)


@model
def FlaskSmall():
    """100 cm³ conical flask"""
    glassware("Glass", [(0.27, 0.04), (0.30, 0.08), (0.285, 0.17), (0.13, 0.68), (0.12, 0.76), (0.12, 0.96)], wall=0.02)
    anchor("Mouth", 0, 0, 0.98)


@model
def Bung():
    """Rubber stopper with a glass outlet tube. Its origin is the mouth of the flask."""
    lathe("Stopper", [(0, -0.15), (0.1, -0.15), (0.15, 0.12), (0, 0.12)], CORK, seg=24, smooth=False)
    pipe("Tube", bend([(0, 0, -0.18), (0, 0, 0.4), (0.3, 0, 0.4)], 0.16), 0.035, CLEAR, 12)
    anchor("Outlet", 0.29, 0, 0.4)


@model
def SyringeStand():
    """Holds a GasSyringe that lies along x at Cradle."""
    z = 1.75
    parts = [box("base", (1.5, 1.0, 0.1), (0, 0.45, 0.05), DARK, 0.03), tube("rod", 0.045, 2.7, (0, 0.62, 1.4), STEEL, seg=14), box("boss", (0.16, 0.2, 0.18), (0, 0.62, z), DARK, 0.03),
             tube("arm", 0.03, 0.4, (0, 0.42, z), STEEL, "Y", 10)]
    for a in range(-65, 246, 31):
        r = math.radians(a)
        b = box("ring", (0.12, 0.035, 0.125), (0, 0, 0), DARK)
        b.data.transform(Matrix.Rotation(-r, 4, "X"))
        b.location = (0, 0.2 * math.cos(r) * (1 if a < 91 else 1), z + 0.2 * -math.sin(r))
        parts.append(b)
    join("Stand", parts)
    anchor("Cradle", 0, 0, z)


@model
def SyringeCap():
    """Rubber cap that seals the nozzle of a GasSyringe. Its origin is the nozzle's tip."""
    parts = [lying(tube("cap", 0.06, 0.2, (0, 0, 0), RUBBER, seg=16), 0.05), lying(tube("end", 0.085, 0.04, (0, 0, 0), RUBBER, seg=16), -0.05)]
    join("Cap", parts)


@model
def Granules():
    """Zinc granules, about 0,2 g. The heap stands on its origin."""
    grains = []
    for i, (x, y, r) in enumerate(scatter(11, 0.17, 4)):
        g = ball("g", 0.035 + 0.02 * r.random(), (x, y, 0.035 + 0.03 * (i % 3 == 0)), mat("Metal", "9AA3AD"))
        g.scale = (1, 0.8, 0.7)
        bpy.context.view_layer.update()
        g.data.transform(Matrix.Diagonal((1, 0.8, 0.7, 1)))
        g.scale = (1, 1, 1)
        grains.append(g)
    join("Metal", grains, (0, 0, 0))


@model
def Powder():
    """A small heap of powder. Recolour the part Heap."""
    heap = [lathe("cone", [(0.2, 0), (0.16, 0.02), (0.08, 0.075), (0, 0.095)], mat("Matte", "8D949C"), seg=20)]
    for i, (x, y, r) in enumerate(scatter(26, 0.23, 8)):
        heap.append(box("grain", (0.018, 0.018, 0.014), (x, y, max(0.007, 0.1 - math.hypot(x, y) * 0.52)), mat("Matte", "8D949C")))
    join("Heap", heap, (0, 0, 0))


@model
def PowderBoat():
    """Plastic weighing boat"""
    def build(bm):
        rings = [[bm.verts.new((sx * a, sy * b, z)) for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for a, b, z in ((0.24, 0.2, 0.012), (0.33, 0.28, 0.12), (0.36, 0.31, 0.125), (0.345, 0.295, 0.108), (0.25, 0.21, 0))]
        for a, b in zip(rings, rings[1:]):
            for i in range(4):
                bm.faces.new((a[i], a[(i + 1) % 4], b[(i + 1) % 4], b[i]))
        bm.faces.new(rings[0]), bm.faces.new(rings[-1])
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    from_bmesh("Boat", build, WHITE)


@model
def Trough():
    """Glass trough for collecting gas over water. The cylinder stands on the shelf at Shelf."""
    w, d, h, t = 2.0, 1.3, 0.8, 0.04
    join("Glass", [box("b", (w, d, t), (0, 0, t / 2), CLEAR), *[box("s", (t, d, h), (s * (w / 2 - t / 2), 0, h / 2), CLEAR) for s in (-1, 1)], *[box("f", (w, t, h), (0, s * (d / 2 - t / 2), h / 2), CLEAR) for s in (-1, 1)]])
    join("Rim", [*[box("s", (0.06, d + 0.02, 0.05), (s * (w / 2 - 0.02), 0, h), CLEAR) for s in (-1, 1)], *[box("f", (w, 0.06, 0.05), (0, s * (d / 2 - 0.02), h), CLEAR) for s in (-1, 1)]])
    lathe("Shelf", [(0.09, 0.2), (0.3, 0.2), (0.3, 0.04), (0.26, 0.04), (0.26, 0.16), (0.09, 0.16), (0.09, 0.2)], IVORY, at=(0.35, 0, 0), smooth=False)
    anchor("Shelf", 0.35, 0, 0.2)


@model
def GasJar():
    """100 cm³ measuring cylinder standing upside down on its mouth, for collecting gas. Zero is at the top."""
    r, z0, top = 0.17, 0.02, 1.32
    lathe("Glass", [(r, z0), (r, top - 0.04), (r - 0.04, top), (0, top), (0, top + 0.02), (r - 0.03, top + 0.02), (r + 0.018, top - 0.03), (r + 0.018, z0), (r, z0)], CLEAR, seg=28)
    lathe("Foot", [(0, top + 0.02), (0.1, top + 0.02), (0.1, top + 0.05), (0.27, top + 0.06), (0.27, top + 0.11), (0, top + 0.11)], CLEAR, seg=6, smooth=False)
    a = 0.1 / (math.pi * r * r)      # the length that holds 100 cm³
    marks = [box("m", (0.16 if i % 5 == 0 else 0.09, 0.006, 0.01), (-0.02, -r - 0.022, top - 0.02 - a * i / 20), DARK) for i in range(21)]
    marks += [lettering("n", str(v), 0.1, (0.1, -r - 0.024, top - 0.02 - a * v / 100), DARK) for v in (20, 40, 60, 80, 100)]
    join("Marks", marks)
    anchor("Zero", 0, 0, top - 0.02)
    anchor("Hundred", 0, 0, top - 0.02 - a)


@model
def JarStand():
    """Holds a GasJar upright in front of its rod, at the height of the part Clamp."""
    join("Base", [box("base", (1.3, 0.8, 0.1), (0, 0.95, 0.05), DARK, 0.03), tube("rod", 0.04, 2.6, (0, 0.85, 1.35), STEEL, seg=14)])
    parts = [box("boss", (0.16, 0.18, 0.18), (0, 0.85, 0), DARK, 0.03), tube("arm", 0.03, 0.62, (0, 0.52, 0), STEEL, "Y", 10)]
    for i in range(9):
        a = math.radians(-20 + i * 27.5)
        b = box("ring", (0.035, 0.11, 0.1), (0, 0, 0), DARK)
        b.data.transform(Matrix.Rotation(a, 4, "Z"))
        b.location = (0.205 * math.cos(a), 0.205 * math.sin(a), 0)
        parts.append(b)
    join("Clamp", parts, (0, 0, 0))


@model
def Splint():
    """Wooden splint. Its glowing end is at the origin and it points up. Show or hide Ember and Flame."""
    join("Stick", [box("wood", (0.05, 0.025, 1.5), (0, 0, 0.83), WOOD), box("char", (0.05, 0.025, 0.1), (0, 0, 0.05), BLACK)])
    box("Ember", (0.054, 0.029, 0.07), (0, 0, 0.02), mat("Glow", "FF4A12"))
    lathe("Flame", [(0, -0.03), (0.06, 0.03), (0.075, 0.12), (0.045, 0.27), (0, 0.42)], mat("Beam", "FFB020"), seg=16)
    lathe("Heart", [(0, 0), (0.03, 0.04), (0.035, 0.1), (0, 0.24)], mat("Beam", "FFF3B0"), seg=12)


# ---- particles and graphs in the room
@model
def ParticleBox():
    """An open frame, 3,6 wide, 2,2 high and 2 deep, that stands for a closed container"""
    w, d, h = 3.6, 2.0, 2.2
    edges = [tube("e", 0.025, h, (sx * w / 2, sy * d / 2, h / 2 + 0.1), STEEL, seg=8) for sx in (-1, 1) for sy in (-1, 1)]
    edges += [lying(tube("e", 0.025, w, (0, 0, 0), STEEL, seg=8), 0, sy * d / 2, z) for sy in (-1, 1) for z in (0.1, h + 0.1)]
    edges += [tube("e", 0.025, d, (sx * w / 2, 0, z), STEEL, "Y", 8) for sx in (-1, 1) for z in (0.1, h + 0.1)]
    join("Frame", edges)
    box("Floor", (w + 0.1, d + 0.1, 0.1), (0, 0, 0.05), mat("Matte", "22303B"), 0.02)
    box("Back", (w, 0.02, h), (0, d / 2 + 0.03, h / 2 + 0.1), mat("Glass", "9CC3DD"))
    anchor("Low", -w / 2, -d / 2, 0.1)
    anchor("High", w / 2, d / 2, h + 0.1)


@model
def ParticleHeater():
    """Hot plate that stands under the particle box. Make Plate glow."""
    box("Body", (3.9, 2.3, 0.26), (0, 0, 0.13), CREAM, 0.04)
    box("Plate", (3.5, 1.9, 0.04), (0, 0, 0.28), mat("Glow", "4A3B38"))
    box("Lcd", (0.9, 0.02, 0.18), (-1.2, -1.155, 0.13), BLACK)
    anchor("Display", -1.2, -1.17, 0.13)


@model
def WallScreen():
    """A screen for a live graph, with axes from Origin to Corner"""
    join("Body", [box("bezel", (4.2, 0.12, 2.5), (0, 0, 1.25), mat("Matte", "1E2630"), 0.03), box("screen", (4.0, 0.02, 2.3), (0, -0.062, 1.25), SCREEN)])
    ink = mat("Flat", "334155")
    join("Axes", [box("x", (3.45, 0.012, 0.022), (0.12, -0.08, 0.45), ink), box("y", (0.022, 0.012, 1.75), (-1.6, -0.08, 1.32), ink)])
    anchor("Origin", -1.6, -0.09, 0.45)
    anchor("Corner", 1.8, -0.09, 2.1)
    anchor("XLabel", 0.12, -0.09, 0.26)
    anchor("Title", 0.12, -0.09, 2.25)


# ---- equilibrium
@model
def HotTube():
    """Wide test tube, 60 cm³. Stands upright on its own origin."""
    glassware("Glass", [(0.001, 0.02), (0.07, 0.04), (0.105, 0.09), (0.118, 0.16), (0.118, 1.5)], wall=0.014, rim=0.016, seg=26)
    anchor("Mouth", 0, 0, 1.53)


def tube_rack(places):
    w = 0.22 + places * 0.62
    parts = [box("base", (w, 0.62, 0.17), (0, 0, 0.085), WOOD, 0.01), *[box("end", (0.08, 0.62, 1.0), (s * (w / 2 - 0.04), 0, 0.55), WOOD, 0.01) for s in (-1, 1)]]
    parts += [box("rail", (w, 0.05, 0.08), (0, y, 0.98), WOOD, 0.01) for y in (-0.2, 0.2)]
    for i in range(places):
        x = (i - (places - 1) / 2) * 0.62
        parts += [box("bar", (0.04, 0.4, 0.05), (x + s * 0.17, 0, 0.98), WOOD) for s in (-1, 1)]
        anchor(f"Tube{i + 1}", x, 0, 0.17)
        anchor(f"Label{i + 1}", x, -0.325, 0.09)
    join("Rack", parts)
    box("Card", (w - 0.1, 0.02, 0.85), (0, 0.28, 0.52), PAPER)


@model
def BoilingRack():
    """Holds four boiling tubes at Tube1 to Tube4, with a white card behind them to show the colours."""
    tube_rack(4)


@model
def PairRack():
    """The same rack for two tubes."""
    tube_rack(2)


@model
def Ice():
    """Lumps of ice that float in a Beaker. The origin is the water's surface."""
    lumps = []
    r = random.Random(3)
    for i in range(9):
        a = i * 2.4
        d = 0.23 if i % 3 else 0.1
        b = box("ice", (0.16, 0.14, 0.13), (0, 0, 0), ICE, 0.025)
        b.data.transform(Matrix.Rotation(r.random() * 3, 4, "Z") @ Matrix.Rotation(r.random() * 0.7, 4, "X"))
        b.location = (d * math.cos(a), d * math.sin(a), -0.02 - 0.1 * (i % 2))
        lumps.append(b)
    join("Ice", lumps, (0, 0, 0))


@model
def RatePipette():
    """Plastic dropper. Its tip is at the origin. Recolour the part Fill."""
    lathe("Glass", [(0.008, 0), (0.016, 0.02), (0.022, 0.3), (0.04, 0.4), (0.04, 0.9), (0.032, 0.9), (0.032, 0.42), (0.012, 0.3), (0.006, 0)], CLEAR, seg=16)
    lathe("Fill", [(0, 0.02), (0.01, 0.03), (0.012, 0.3), (0.03, 0.42), (0.03, 0.7), (0, 0.7)], mat("Matte", "DCEBF7"), seg=14)
    lathe("Bulb", [(0.045, 0.86), (0.05, 0.9), (0.085, 1.0), (0.085, 1.2), (0.05, 1.3), (0, 1.32)], CORK, seg=18)
    anchor("Tip", 0, 0, 0)


@model
def GasTube():
    """Sealed glass tube of gas. Its own liquid fills the whole tube, so use that for the gas."""
    lathe("Glass", [(0, 0), (0.1, 0.02), (0.165, 0.1), (0.18, 0.2), (0.18, 1.1), (0.15, 1.22), (0.06, 1.3), (0.03, 1.42), (0, 1.45)], CLEAR, seg=28)
    holds([(0.001, 0.015), (0.09, 0.035), (0.15, 0.11), (0.165, 0.2), (0.165, 1.1), (0.135, 1.2), (0.045, 1.28), (0.012, 1.4)])


@model
def PistonVessel():
    """Large glass cylinder with a gas-tight piston, on a heater. Move the part Piston up: 0,75 for each dm³."""
    join("Base", [box("base", (2.7, 2.2, 0.5), (0, 0, 0.25), CREAM, 0.06), box("lcd", (1.0, 0.02, 0.26), (-0.55, -1.11, 0.27), BLACK), tube("knob", 0.13, 0.08, (0.8, -1.14, 0.27), DARK, "Y", 20)])
    lathe("Coil", [(0, 0.5), (0.9, 0.5), (0.9, 0.54), (0, 0.54)], mat("Glow", "4A3B38"), seg=36)
    lathe("Glass", [(0.96, 0.54), (0.96, 3.75), (1.0, 3.75), (1.0, 0.54)], CLEAR, seg=44)
    join("Rings", [lathe("r", [(0.96, z), (1.03, z), (1.03, z + 0.07), (0.96, z + 0.07), (0.96, z)], STEEL, seg=44) for z in (0.5, 3.72)])
    join("Piston", [lathe("disc", [(0, 0), (0.945, 0), (0.945, 0.16), (0, 0.16)], STEEL, seg=40, smooth=False), lathe("seal", [(0.945, 0.03), (0.957, 0.03), (0.957, 0.12), (0.945, 0.12)], RUBBER, seg=40),
                    tube("rod", 0.07, 1.0, (0, 0, 0.66), STEEL, seg=14), tube("grip", 0.4, 0.09, (0, 0, 1.18), DARK, seg=26)], (0, 0, 0)).location = (0, 0, 0.55)
    join("Marks", [box("m", (0.2, 0.008, 0.016), (-0.32, -0.96, 0.55 + 0.75 * i), DARK) for i in range(1, 5)] + [lettering("n", str(i), 0.2, (-0.1, -0.985, 0.55 + 0.75 * i), DARK) for i in range(1, 5)])
    valve = lying(tube("pipe", 0.05, 0.7, (0, 0, 0), BRASS, seg=12), 1.3, 0, 0.75)
    join("Valve", [valve, box("body", (0.18, 0.2, 0.2), (1.4, 0, 0.75), BRASS, 0.02), tube("wheel", 0.15, 0.04, (1.4, 0, 0.98), RED, seg=20), tube("stem", 0.03, 0.16, (1.4, 0, 0.88), STEEL, seg=10)])
    anchor("Display", -0.55, -1.13, 0.27)
    anchor("Floor", 0, 0, 0.55)
    anchor("Inlet", 1.0, 0, 0.75)
    anchor("Valve", 1.65, 0, 0.75)


# ---- a fertiliser plant. 1 unit is about 2 m here.
CONCRETE, PIPE, TANK = mat("Matte", "A7ABAA"), mat("Metal", "AEB7C0"), mat("Paint", "F1F4F6")


@model
def PlantYard():
    """Room for the ammonia plant: yard, sky, hills and cooling towers"""
    parts = [box("ground", (90, 60, 0.2), (0, 12, -0.1), mat("Matte", "B9A98A")), box("yard", (17, 8, 0.06), (0, 0, 0.0), CONCRETE)]
    parts += [box("sky", (140, 0.2, 60), (0, 41, 20), mat("Flat", "BFE0F3")), box("veld", (140, 0.3, 3.2), (0, 40.5, 1.0), mat("Flat", "B7B06E")), box("hill", (60, 0.3, 5.2), (-26, 40.7, 1.2), mat("Flat", "8FA08A"))]
    for x, y, k in ((-13, 27, 1.0), (-6.5, 30, 1.0), (12, 29, 0.9)):
        parts.append(lathe("tower", [(3 * k, 0), (2.4 * k, 3 * k), (2.0 * k, 5.4 * k), (2.05 * k, 6.6 * k), (2.25 * k, 7.6 * k), (2.1 * k, 7.6 * k), (1.9 * k, 6 * k)], mat("Matte", "C9CCCB"), at=(x, y, 0), seg=28))
    parts += [tube("stack", 0.35, 11, (3.4, 31, 5.5), mat("Matte", "BDB6AC"), seg=16, top=0.25), tube("band", 0.29, 0.6, (3.4, 31, 10), RED, seg=16)]
    for i in range(18):
        parts.append(tube("post", 0.05, 1.5, (-17 + i * 2, 10, 0.75), STEEL, seg=6))
    parts += [box("wire", (34, 0.02, 0.03), (0, 10, z), STEEL) for z in (0.5, 0.95, 1.4)]
    join("Yard", parts)
    join("Lines", [box("line", (17, 0.12, 0.01), (0, y, 0.036), YELLOW) for y in (-3.7,)])


@model
def Converter():
    """Ammonia converter, cut open in front to show the beds of catalyst. Colour and light the part Beds."""
    def shell(name, r, z0, z1, m):
        def build(bm):
            a0, a1, n = math.radians(-50), math.radians(230), 26          # open to the front
            rows = [[bm.verts.new((q * math.cos(a0 + (a1 - a0) * i / n), q * math.sin(a0 + (a1 - a0) * i / n), z)) for i in range(n + 1)] for q, z in ((r, z0), (r, z1), (r - 0.13, z1), (r - 0.13, z0))]
            for a, b in zip(rows, rows[1:] + rows[:1]):
                for i in range(n):
                    bm.faces.new((a[i], a[i + 1], b[i + 1], b[i]))
            for i in (0, n):
                bm.faces.new([row[i] for row in rows])
            bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        return from_bmesh(name, build, m, smooth=False)
    dome = [(0.78, 0), (0.74, 0.22), (0.55, 0.42), (0.25, 0.54), (0, 0.57)]
    parts = [shell("shell", 0.78, 0.75, 4.55, PIPE), lathe("top", [(r, 4.55 + z) for r, z in dome] + [(0, 4.55)], PIPE), lathe("foot", [(0, 0.75)] + [(r, 0.75 - z) for r, z in dome], PIPE),
             *[lathe("flange", [(0.78, z), (0.9, z), (0.9, z + 0.1), (0.78, z + 0.1)], STEEL) for z in (0.7, 4.5)]]
    parts += [tube("leg", 0.07, 0.95, (0.62 * math.cos(a), 0.62 * math.sin(a), 0.45), DARK, seg=10) for a in (0.8, 2.35, 3.93, 5.5)]
    join("Shell", parts)
    join("Beds", [tube("bed", 0.62, 0.72, (0, 0, z), mat("Glow", "5B4636"), seg=28) for z in (1.4, 2.62, 3.84)])
    join("Trays", [tube("tray", 0.645, 0.05, (0, 0, z + s * 0.385), STEEL, seg=28) for z in (1.4, 2.62, 3.84) for s in (-1, 1)])
    anchor("Top", 0, 0, 5.12)
    anchor("Foot", 0.78, 0, 1.0)


@model
def Compressor():
    """Turns the part Wheel about z. Gas goes in at In and out at Out."""
    parts = [box("bed", (2.2, 1.2, 0.25), (0, 0, 0.125), CONCRETE, 0.02), box("motor", (0.85, 0.75, 0.7), (-0.55, 0, 0.62), BLUE, 0.06), tube("fan", 0.3, 0.1, (-0.55, -0.4, 0.62), DARK, "Y", 20)]
    parts += [lying(tube("cylinder", 0.34, 0.9, (0, 0, 0), PIPE, seg=24), 0.55, 0, 0.7), lying(tube("end", 0.42, 0.1, (0, 0, 0), STEEL, seg=24), 1.0, 0, 0.7), lying(tube("end", 0.42, 0.1, (0, 0, 0), STEEL, seg=24), 0.12, 0, 0.7),
              tube("outlet", 0.09, 0.5, (0.55, 0, 1.2), PIPE, seg=12), *[box("fin", (0.03, 0.8, 0.8), (0.32 + i * 0.12, 0, 0.7), STEEL) for i in range(5)]]
    parts += [tube("post", 0.04, 0.7, (-0.55, -0.62, 1.25 - 0.35), STEEL, seg=8), tube("gauge", 0.28, 0.1, (-0.55, -0.62, 1.42), STEEL, "Y", 26), tube("face", 0.24, 0.02, (-0.55, -0.68, 1.42), mat("Flat", "F8FAFC"), "Y", 26)]
    for i in range(9):
        a = math.radians(225 - i * 33.75)
        b = box("tick", (0.05, 0.01, 0.015), (0, 0, 0), BLACK if i < 7 else RED)
        b.data.transform(Matrix.Rotation(-a, 4, "Y"))
        b.location = (-0.55 + 0.2 * math.cos(a), -0.693, 1.42 + 0.2 * math.sin(a))
        parts.append(b)
    join("Body", parts)
    join("Needle", [box("n", (0.19, 0.01, 0.025), (0.075, 0, 0), RED), tube("hub", 0.03, 0.02, (0, 0, 0), BLACK, "Y", 12)], (0, 0, 0)).location = (-0.55, -0.705, 1.42)
    wheel = [tube("rim", 0.33, 0.08, (0, 0, 0), DARK, "Y", 28), tube("face", 0.26, 0.09, (0, 0, 0), STEEL, "Y", 28)] + [box("spoke", (0.5 if i else 0.06, 0.1, 0.06 if i else 0.5), (0, 0, 0), DARK) for i in range(2)]
    join("Wheel", wheel, (0, 0, 0)).location = (0.0, -0.52, 0.7)
    anchor("In", -1.1, 0, 0.45)
    anchor("Out", 0.55, 0, 1.45)


@model
def Condenser():
    """Cools the gas so that ammonia becomes a liquid at the bottom. Stretch the part Level upwards."""
    parts = [*[lathe("cap", [(0.55, z), (0.62, z), (0.62, z + 0.1), (0, z + 0.1), (0, z)], STEEL) for z in (0.6, 2.7)], *[tube("leg", 0.05, 0.6, (0.45 * math.cos(a), 0.45 * math.sin(a), 0.3), DARK, seg=8) for a in (0.8, 2.35, 3.93, 5.5)]]
    join("Frame", parts)
    lathe("Glass", [(0.55, 0.7), (0.55, 2.7), (0.58, 2.7), (0.58, 0.7)], mat("Clear", "CFE6F2"), seg=32)
    coil = [(0.38 * math.cos(t * 0.5), 0.38 * math.sin(t * 0.5), 2.62 - t * 0.0145) for t in range(92)]
    pipe("Coil", coil, 0.04, mat("Metal", "5FA8D3"), 8)
    lathe("Level", [(0, 0), (0.53, 0), (0.53, 1), (0, 1)], mat("Glass", "7FD0E8"), seg=28).location = (0, 0, 0.71)
    anchor("In", -0.55, 0, 2.4)
    anchor("Out", 0.55, 0, 0.9)
    anchor("Top", 0, 0, 2.8)


@model
def AmmoniaSphere():
    """Storage sphere for liquid ammonia"""
    parts = [from_bmesh("tank", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=28, v_segments=18, radius=1.15), TANK, at=(0, 0, 1.75), smooth=True),
             *[tube("leg", 0.07, 1.7, (0.95 * math.cos(a), 0.95 * math.sin(a), 0.85), STEEL, seg=10) for a in [i * math.pi / 3 + 0.52 for i in range(6)]],
             lathe("rail", [(1.16, 1.72), (1.2, 1.72), (1.2, 1.78), (1.16, 1.78)], YELLOW), tube("vent", 0.08, 0.3, (0, 0, 3.0), STEEL, seg=12)]
    join("Tank", parts)
    join("Name", [lettering("letters", "NH", 0.6, (-0.1, -1.13, 2.14), mat("Paint", "0F766E")), lettering("three", "3", 0.36, (0.19, -1.13, 2.0), mat("Paint", "0F766E"))])
    anchor("In", -1.0, 0, 2.3)


@model
def FertiliserTruck():
    """Tanker for ammonia. It faces +x."""
    parts = [box("chassis", (3.3, 0.5, 0.12), (0, 0, 0.45), DARK), lying(tube("tank", 0.48, 2.1, (0, 0, 0), TANK, seg=26), -0.5, 0, 1.0), lying(tube("band", 0.485, 0.14, (0, 0, 0), mat("Paint", "0F766E"), seg=26), -0.5, 0, 1.0),
             *[lying(tube("end", 0.4, 0.12, (0, 0, 0), TANK, seg=26), x, 0, 1.0) for x in (-1.58, 0.58)], box("cab", (0.75, 0.95, 1.0), (1.2, 0, 0.98), mat("Paint", "0F766E"), 0.07), box("glass", (0.03, 0.8, 0.36), (1.57, 0, 1.2), GLASS),
             box("window", (0.4, 0.97, 0.3), (1.28, 0, 1.2), GLASS), box("bumper", (0.12, 0.95, 0.16), (1.58, 0, 0.5), STEEL)]
    for x in (-1.3, -0.85, 1.15):
        parts += [tube("wheel", 0.27, 0.2, (x, s * 0.42, 0.27), RUBBER, "Y", 20) for s in (-1, 1)] + [tube("hub", 0.12, 0.22, (x, s * 0.42, 0.27), STEEL, "Y", 14) for s in (-1, 1)]
    join("Truck", parts)
