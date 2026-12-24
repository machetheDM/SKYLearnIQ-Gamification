"""Models for the electrochem experiments."""
import random

import bpy

from .kit import *  # noqa: F403

ZINC, CARBON, PLASTIC = mat("Metal", "AEB6BD"), mat("Matte", "33363B"), mat("Matte", "E3E7EA")


# ---- shapes for metal that grows or wears away
def rough(name, size, at, m, bumps=0.02, cuts=7, seed=1):
    """A box with an uneven surface, for a deposit or a badly cast bar."""
    rnd = random.Random(seed)
    def build(bm):
        bmesh.ops.create_cube(bm, size=1)
        bmesh.ops.subdivide_edges(bm, edges=bm.edges[:], cuts=cuts, use_grid_fill=True)
        bmesh.ops.scale(bm, vec=size, verts=bm.verts)
        for v in bm.verts:
            v.co += Vector([rnd.uniform(-1, 1) for _ in range(3)]) * bumps
    return from_bmesh(name, build, m, at=at)


def needles(name, width, z0, z1, count, m, long=0.07, seed=2, depth=0.02):
    """Fine crystals growing out of a flat strip between two heights, with side branches like fern leaves."""
    rnd = random.Random(seed)
    def build(bm):
        for i in range(count):
            side = rnd.choice((-1, 1))
            if rnd.random() < 0.6:
                p, d = Vector((side * width / 2, rnd.uniform(-depth, depth), rnd.uniform(z0, z1))), Vector((side, rnd.uniform(-0.6, 0.6), rnd.uniform(-0.7, 0.4)))
            else:
                p, d = Vector((rnd.uniform(-width / 2, width / 2), side * depth, rnd.uniform(z0, z1))), Vector((rnd.uniform(-0.6, 0.6), side, rnd.uniform(-0.7, 0.4)))
            d.normalize()
            a = d.orthogonal().normalized()
            b, r, tip = d.cross(a), 0.007, p + d * long * rnd.uniform(0.4, 1)
            base = [bm.verts.new(p + (a * math.cos(k * math.tau / 3) + b * math.sin(k * math.tau / 3)) * r) for k in range(3)]
            top = bm.verts.new(tip)
            for k in range(3):
                bm.faces.new((base[k], base[(k + 1) % 3], top))
            q = p.lerp(tip, 0.45)
            for way in (a, -a):
                leaf = [bm.verts.new(v) for v in (q, q + (d * 0.4 + way).normalized() * long * 0.35, q + d * 0.012, q - b * 0.008)]
                bm.faces.new((leaf[0], leaf[1], leaf[2]))
                bm.faces.new((leaf[3], leaf[2], leaf[1]))
    return from_bmesh(name, build, m)


def clip(x, z, colour=DARK):
    """A crocodile clip holding the top of an electrode, with its anchor for the lead."""
    anchor("Clip", x, 0, z + 0.3)
    return join("Clip", [box("jaw", (0.07, 0.09, 0.16), (x, 0, z + 0.07), STEEL, 0.012), tube("boot", 0.036, 0.17, (x, 0, z + 0.22), colour, seg=14), tube("spring", 0.045, 0.1, (x, 0, z + 0.1), STEEL, "Y", 12)])


# ---- galvanic cells
@model
def CellBeaker():
    """500 cm³, wide enough for an electrode and a salt bridge"""
    glassware("Glass", [(0.39, 0.04), (0.42, 0.08), (0.42, 1.0)])
    join("Marks", [box("m", (0.15 if i % 2 else 0.1, 0.006, 0.01), (0, -0.448, 0.22 + i * 0.13), WHITE) for i in range(5)])
    anchor("Mouth", 0, 0, 1.03)


@model
def MetalStrip():
    """Electrode for a half-cell. Its foot is at the origin. The part Dipped is under the solution: scale it as the metal
    dissolves. The part Coat is metal that has been deposited."""
    box("Dipped", (0.34, 0.05, 0.48), (0, 0, 0.24), ZINC, 0.004)
    box("Top", (0.34, 0.05, 0.82), (0, 0, 0.88), ZINC, 0.004)
    rough("Coat", (0.36, 0.07, 0.48), (0, 0, 0.235), COPPER, 0.012, 9, 4)
    join("Bar", [box("bar", (0.98, 0.08, 0.06), (0.1, 0.07, 0.93), WOOD, 0.01), box("bar2", (0.98, 0.05, 0.06), (0.1, -0.055, 0.93), WOOD, 0.01)])
    clip(0, 1.24)


@model
def SaltBridge():
    """Glass U-tube for two CellBeaker with their middles 2 apart"""
    path = bend([(-0.74, 0, 0.2), (-0.74, 0, 1.4), (0.74, 0, 1.4), (0.74, 0, 0.2)], 0.3, 8)
    pipe("Filling", path, 0.055, mat("Matte", "EFF3F4"), 12)
    pipe("Glass", path, 0.08, CLEAR, 16)
    join("Plugs", [ball("wool", 0.078, (s * 0.74, 0, 0.21), WHITE) for s in (-1, 1)])
    anchor("Left", -0.74, 0, 0.2)
    anchor("Right", 0.74, 0, 0.2)


@model
def MeterStool():
    """A small wooden stool that lifts a meter above the apparatus"""
    join("Stand", [box("top", (1.35, 0.6, 0.07), (0, 0, 1.465), WOOD, 0.015), box("foot", (1.35, 0.6, 0.06), (0, 0, 0.03), WOOD, 0.015)]
         + [box("leg", (0.07, 0.5, 1.4), (s * 0.6, 0, 0.75), WOOD, 0.01) for s in (-1, 1)])
    anchor("Top", 0, 0, 1.5)


@model
def CellFan():
    """Small electric motor with a fan. Turn the part Fan about z."""
    join("Body", [box("base", (0.95, 0.46, 0.08), (0, 0, 0.04), WOOD, 0.01), box("post", (0.16, 0.14, 0.24), (0, 0.05, 0.2), PLASTIC, 0.01),
                  tube("motor", 0.13, 0.3, (0, 0.04, 0.42), STEEL, "Y", 20), tube("cap", 0.132, 0.06, (0, 0.17, 0.42), BLACK, "Y", 20), tube("shaft", 0.016, 0.2, (0, -0.16, 0.42), BRASS, "Y", 8),
                  *terminal(-0.36, 0, 0.08, BLACK, "A"), *terminal(0.36, 0, 0.08, RED, "B")])
    parts = [tube("hub", 0.045, 0.06, (0, -0.24, 0.42), RED, "Y", 14)]
    for i in range(3):
        b = box("blade", (0.11, 0.012, 0.24), (0, 0, 0), RED, 0.004)
        b.data.transform(Matrix.Rotation(i * math.tau / 3, 4, "Y") @ Matrix.Translation((0, 0, 0.15)) @ Matrix.Rotation(0.5, 4, "Z"))
        b.location = (0, -0.24, 0.42)
        parts.append(b)
    join("Fan", parts, (0, -0.24, 0.42))


# ---- test tube work
@model
def RedoxTube():
    """Wide test tube. It stands upright on its own origin, in a RedoxRack."""
    glassware("Glass", [(0.001, 0.02), (0.07, 0.04), (0.115, 0.09), (0.13, 0.15), (0.13, 1.5)], wall=0.014, rim=0.016, seg=28)
    anchor("Mouth", 0, 0, 1.53)


@model
def RedoxRack():
    """Holds five boiling tubes at Tube1 to Tube5."""
    wood = [box("base", (3.3, 0.56, 0.1), (0, 0, 0.05), WOOD, 0.012)] + [box("end", (0.08, 0.5, 1.1), (s * 1.6, 0, 0.6), WOOD) for s in (-1, 1)]
    # The top bar is two rails with cross pieces, so that the tubes go through it.
    wood += [box("rail", (3.2, 0.06, 0.07), (0, s * 0.2, 1.14), WOOD, 0.01) for s in (-1, 1)]
    for i in range(6):
        wood.append(box("cross", (0.3, 0.36, 0.05), (-1.55 + i * 0.62, 0, 1.14), WOOD, 0.01))
    for i in range(5):
        wood.append(lathe("dent", [(0.14, 0.101), (0.17, 0.104)], DARK, at=(-1.24 + i * 0.62, 0, 0), seg=20))
        anchor(f"Tube{i + 1}", -1.24 + i * 0.62, 0, 0.1)
    join("Rack", wood)


@model
def RedoxStrip():
    """Metal strip for a boiling tube. Needles are crystals and Coat is a thin deposit; both can be scaled and coloured."""
    box("Metal", (0.15, 0.025, 1.55), (0, 0, 0.775), ZINC, 0.004)
    rough("Coat", (0.162, 0.038, 0.86), (0, 0, 0.43), COPPER, 0.007, 9, 5)
    needles("Needles", 0.15, 0.0, 0.84, 330, mat("Metal", "D5DADF"), 0.075)


@model
def RedoxPipette():
    """Dropping pipette. Its tip is at the origin. The part Fill is the liquid inside."""
    lathe("Glass", [(0.012, 0), (0.02, 0.02), (0.024, 0.3), (0.06, 0.42), (0.06, 1.25), (0.05, 1.25), (0.05, 0.43), (0.016, 0.3), (0.012, 0)], CLEAR, seg=18)
    lathe("Fill", [(0, 0.02), (0.014, 0.05), (0.016, 0.3), (0.048, 0.43), (0.048, 0.95), (0, 0.95)], mat("Matte", "D8E08A"), seg=16)
    lathe("Teat", [(0.066, 1.17), (0.07, 1.3), (0.095, 1.42), (0.095, 1.58), (0.05, 1.69), (0, 1.71)], mat("Matte", "B4231F"), seg=18)


@model
def RedoxBung():
    """Rubber stopper for a boiling tube, with its underside at the origin"""
    lathe("Rubber", [(0, 0), (0.12, 0), (0.15, 0.2), (0, 0.2)], mat("Matte", "7D3B2C"), seg=22)


# ---- electrolysis
@model
def GraphiteRod():
    """Carbon electrode with its foot at the origin. Scale the part Copper to show the deposit."""
    tube("Rod", 0.05, 1.3, (0, 0, 0.65), CARBON, seg=18)
    def coat(bm):
        rnd, rings = random.Random(3), []
        for j in range(13):
            ring = []
            for i in range(18):
                r, a = 0.056 + rnd.uniform(0, 0.012), i * math.tau / 18
                ring.append(bm.verts.new((r * math.cos(a), r * math.sin(a), 0.004 + j * 0.0425)))
            rings.append(ring)
        for a, b in zip(rings, rings[1:]):
            for i in range(18):
                bm.faces.new((a[i], a[(i + 1) % 18], b[(i + 1) % 18], b[i]))
        bm.faces.new(rings[0])
    from_bmesh("Copper", coat, mat("Matte", "A9572E"))
    clip(0, 1.26)


@model
def RodHolder():
    """Plastic strip across a beaker that holds two carbon rods at x = -0,2 and 0,2"""
    join("Strip", [box("strip", (1.06, 0.2, 0.06), (0, 0, 1.06), PLASTIC, 0.012)] + [tube("ring", 0.075, 0.12, (s * 0.2, 0, 1.08), RUBBER, seg=16) for s in (-1, 1)])


@model
def RedoxLitmus():
    """Damp litmus paper in tweezers. The foot of the paper is at the origin."""
    box("Paper", (0.12, 0.008, 0.34), (0, 0, 0.17), mat("Matte", "4B6FC4"))
    legs = [pipe("leg", [(0, s * 0.008, 0.3), (0.06, s * 0.03, 0.42), (0.32, s * 0.055, 0.78), (0.62, s * 0.012, 1.12)], 0.013, STEEL, 8) for s in (-1, 1)]
    join("Tweezers", legs + [ball("end", 0.028, (0.62, 0, 1.12), STEEL)])


# ---- refining and plating
@model
def PlateTank():
    """Glass tank with two brass rails to hang electrodes on. The inside is 2,0 wide, 0,8 deep and 1,15 high."""
    walls = [box("base", (2.08, 0.88, 0.04), (0, 0, 0.02), CLEAR)]
    walls += [box("side", (0.04, 0.88, 1.2), (s * 1.02, 0, 0.6), CLEAR) for s in (-1, 1)] + [box("face", (2.08, 0.04, 1.2), (0, s * 0.42, 0.6), CLEAR) for s in (-1, 1)]
    join("Glass", walls)
    join("Rails", [tube("rail", 0.028, 1.15, (s * 0.55, 0, 1.24), BRASS, "Y", 12) for s in (-1, 1)] + [ball("knob", 0.045, (s * 0.55, y, 1.24), BRASS) for s in (-1, 1) for y in (-0.58, 0.58)])
    anchor("Left", -0.55, -0.6, 1.24)
    anchor("Right", 0.55, -0.6, 1.24)


def hook(z):
    """Hangs an electrode from a rail that runs through the origin."""
    return pipe("Hook", [(0, 0, z), (0, 0, -0.08), (0.045, 0, -0.03), (0.05, 0, 0.02), (0.03, 0, 0.05), (0, 0, 0.055), (-0.035, 0, 0.04)], 0.014, BRASS, 8)


@model
def ImpureBar():
    """Cast bar of impure copper. It hangs from the origin. Scale the part Bar as it dissolves."""
    rough("Bar", (0.2, 0.6, 0.72), (0, 0, -0.56), mat("Metal", "85482A"), 0.013, 7, 8)
    hook(-0.24)


@model
def MetalSheet():
    """Thin sheet of pure metal, hanging from the origin. Scale the part Sheet in x as metal is added."""
    rough("Sheet", (0.05, 0.6, 0.72), (0, 0, -0.56), COPPER, 0.0035, 7, 9)
    hook(-0.22)


@model
def PlatingSpoon():
    """Tablespoon hanging by its handle from the origin, with its bowl turned towards the viewer"""
    def build(bm):
        rings = []
        for j in range(15):
            t = j / 14
            w, deep = 0.125 * math.sin(math.pi * (0.02 + 0.94 * t)) ** 0.55, 0.06 * math.sin(math.pi * (0.02 + 0.96 * t))
            rings.append([bm.verts.new((w * math.cos(a), deep * math.sin(a), -1.04 + t * 0.4)) for a in [math.pi * k / 12 for k in range(13)]])
        for a, b in zip(rings, rings[1:]):
            for k in range(12):
                bm.faces.new((a[k], a[k + 1], b[k + 1], b[k]))
    bowl = from_bmesh("bowl", build, STEEL, smooth=True)
    bowl.modifiers.new("thick", "SOLIDIFY").thickness = 0.014
    bpy.context.view_layer.update()
    solid = bpy.data.meshes.new_from_object(bowl.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    bowl.modifiers.clear()
    bowl.data = solid
    handle = side_profile("handle", [(-0.02, -0.66), (0.02, -0.66), (0.02, -0.45), (0.05, -0.22), (0.045, -0.14), (0, -0.1), (-0.045, -0.14), (-0.05, -0.22), (-0.02, -0.45)], 0.022, STEEL, bevel=0.005)
    join("Metal", [bowl, handle], (0, 0, 0)).data.transform(Matrix.Rotation(math.radians(-35), 4, "Z"))
    hook(-0.13)


@model
def Sludge():
    """Dark mud with specks of silver and gold that collects under the anode. Scale it from the origin."""
    def heap(bm):
        rnd, rings = random.Random(6), []
        for r, z in ((1, 0), (0.86, 0.035), (0.6, 0.075), (0.3, 0.1), (0.1, 0.11)):
            ring = []
            for i in range(22):
                a, k = i * math.tau / 22, r * (1 + rnd.uniform(-0.09, 0.09))
                ring.append(bm.verts.new((k * 0.3 * math.cos(a), k * 0.36 * math.sin(a), z * (1 + rnd.uniform(-0.2, 0.2)))))
            rings.append(ring)
        for a, b in zip(rings, rings[1:]):
            for i in range(22):
                bm.faces.new((a[i], a[(i + 1) % 22], b[(i + 1) % 22], b[i]))
        bm.faces.new(rings[-1])
    parts, rnd = [from_bmesh("mud", heap, mat("Matte", "3A322C"))], random.Random(7)
    for i in range(26):
        a, r = rnd.uniform(0, math.tau), rnd.uniform(0.05, 0.8)
        at = (r * 0.3 * math.cos(a), r * 0.36 * math.sin(a), 0.115 * (1 - r) + 0.018)
        parts.append(from_bmesh("speck", lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=0.011), (BRASS, STEEL)[i % 2], at=at))
    join("Heap", parts, (0, 0, 0))


@model
def MembraneCell():
    """Bench model of a chlor-alkali cell. Left: anode and salt water. Right: cathode and sodium hydroxide. The gases
    collect in the tall tubes, 0 at the top. The tubes are 0,28 wide inside; 1,62 of height is 100 cm³."""
    frame = [box("base", (3.0, 1.15, 0.1), (0, 0, 0.05), mat("Matte", "46535C"), 0.02)]
    frame += [box("end", (0.1, 0.92, 1.12), (s * 1.3, 0, 0.66), PLASTIC, 0.015) for s in (-1, 1)]
    frame += [box("lid", (2.7, 0.92, 0.09), (0, 0, 1.24), PLASTIC, 0.015), box("floor", (2.6, 0.86, 0.05), (0, 0, 0.125), PLASTIC)]
    frame += [box("seal", (0.08, 0.86, 0.07), (0, 0, z), PLASTIC) for z in (0.17, 1.17)]
    frame += [tube("bolt", 0.035, 0.06, (x, y, 1.3), STEEL, seg=6) for x in (-1.24, 1.24) for y in (-0.38, 0.38)]
    join("Frame", frame)
    join("Glass", [box("pane", (2.5, 0.03, 1.06), (0, s * 0.42, 0.67), CLEAR) for s in (-1, 1)])
    box("Membrane", (0.035, 0.8, 0.98), (0, 0, 0.67), mat("Glass", "D9A45B"))
    for name, x, m in (("Anode", -0.42, mat("Metal", "6B7078")), ("Cathode", 0.42, mat("Metal", "B9B7A6"))):
        bars = [box("bar", (0.02, 0.022, 0.82), (x, -0.3 + i * 0.075, 0.64), m) for i in range(9)]
        bars += [box("tie", (0.024, 0.63, 0.022), (x, 0, 0.27 + i * 0.105), m) for i in range(8)]
        join(name, bars + [tube("stem", 0.02, 0.36, (x, -0.3, 1.2), m, seg=10)])
        join("Post" + name, terminal(x, -0.3, 1.3, RED if x < 0 else BLACK, "Plus" if x < 0 else "Minus"))
    tubes, taps, marks = [], [], []
    for s in (-1, 1):
        x = s * 0.92
        tubes.append(lathe("t", [(0.154, 1.28), (0.154, 3.0), (0.04, 3.12), (0.04, 3.34), (0.026, 3.34), (0.026, 3.1), (0.14, 2.99), (0.14, 1.28), (0.154, 1.28)], CLEAR, at=(x, 0, 0), seg=26))
        taps += [tube("body", 0.055, 0.16, (x, 0, 3.22), IVORY, "Y", 14), box("key", (0.2, 0.04, 0.05), (x, -0.1, 3.22), BLUE, 0.01), tube("collar", 0.19, 0.08, (x, 0, 1.31), RUBBER, seg=22)]
        marks += [box("m", (0.12 if i % 5 == 0 else 0.07, 0.006, 0.008), (x, -0.158, 3.0 - i * 0.162), DARK) for i in range(11)]
        anchor("GasLeft" if s < 0 else "GasRight", x, 0, 3.0)
        anchor("TapLeft" if s < 0 else "TapRight", x, 0, 3.36)
    join("Tubes", tubes)
    join("Taps", taps)
    join("Marks", marks)
    # Pipes: brine in and out on the left, water in and sodium hydroxide out on the right.
    stubs = []
    for s in (-1, 1):
        for z, m in ((0.95, BLUE), (0.32, mat("Paint", "64748B"))):
            o = tube("stub", 0.055, 0.34, (0, 0, 0), m, seg=14)
            o.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
            o.location = (s * 1.48, 0, z)
            stubs.append(o)
    join("Pipes", stubs)
    anchor("Water", 1.55, 0, 0.95)


@model
def RedoxSplint():
    """Wooden splint that burns at its left end. The flame is at the origin."""
    parts = [tube("wood", 0.014, 1.0, (0, 0, 0), WOOD, seg=6), tube("tip", 0.016, 0.08, (0, 0, 0), BLACK, seg=6)]
    for o, x in zip(parts, (0.52, 0.03)):
        o.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
        o.location = (x, 0, 0)
    join("Wood", parts)
    lathe("Flame", [(0, -0.03), (0.035, 0.03), (0.03, 0.1), (0, 0.22)], mat("Beam", "FFB02E"), seg=14)


# ---- the aluminium smelter. Here 1 unit is 1 m.
CONCRETE, SHELL = mat("Matte", "9AA0A3"), mat("Paint", "4B6478")


@model
def SmelterHall():
    """Pot room: floor, wall, a row of other cells behind, and an overhead crane"""
    parts = [box("floor", (60, 26, 0.3), (0, 5, -0.15), CONCRETE), box("front", (60, 0.2, 8), (0, -8, -4.1), mat("Matte", "7F868A")), box("wall", (60, 0.3, 14), (0, 16, 7), mat("Matte", "B9C6CC"))]
    parts += [box("rib", (0.14, 0.2, 14), (-28 + i * 2.0, 15.8, 7), mat("Matte", "A4B3BA")) for i in range(29)]
    parts += [box("window", (50, 0.1, 1.6), (0, 15.7, 9.4), mat("Flat", "E8F4FB"))]
    parts += [box("line", (60, 0.16, 0.012), (0, -2.9, 0.006), mat("Matte", "E7B416"))]
    join("Hall", parts)
    row = []
    for i in range(5):
        x = -17 + i * 8.5
        row += [box("pot", (5.8, 3, 1.7), (x, 11, 0.85), SHELL, 0.06), box("hood", (5.2, 2.6, 0.9), (x, 11, 2.15), mat("Metal", "A9B4BB"), 0.2), box("beam", (5.4, 0.5, 0.35), (x, 11, 3.6), mat("Matte", "C9A227"))]
        row += [box("rod", (0.14, 0.14, 1.6), (x + d, 10.4, 3.2), STEEL) for d in (-1.9, -1.1, -0.3, 0.5, 1.3, 2.1)]
    join("Potline", row)
    crane = [box("rail", (60, 0.5, 0.5), (0, 13.5, 6.7), mat("Matte", "C9A227")), box("trolley", (2.4, 1.4, 0.9), (6.5, 12.6, 7.1), mat("Matte", "C9A227"), 0.06), tube("cable", 0.04, 2.0, (6.5, 12.4, 5.8), DARK, seg=8), box("hook", (0.5, 0.3, 0.4), (6.5, 12.4, 4.7), DARK, 0.05)]
    join("Crane", crane)


@model
def SmelterPot():
    """A Hall-Héroult cell cut open at the front. Metal and Bath are scaled in height from their undersides. Anodes hang
    from the beam: move Anodes down, and scale Carbon as it burns."""
    d = 3.0
    join("Shell", [box("floor", (5.9, d, 0.14), (0, 0, 0.27), SHELL), box("back", (5.9, 0.14, 1.75), (0, d / 2, 1.1), SHELL)]
         + [box("side", (0.14, d, 1.75), (s * 2.88, 0, 1.1), SHELL) for s in (-1, 1)] + [box("lip", (0.5, d, 0.1), (s * 2.75, 0, 1.98), SHELL) for s in (-1, 1)]
         + [box("leg", (0.3, d, 0.2), (x, 0, 0.1), DARK) for x in (-2.4, -0.8, 0.8, 2.4)])
    brick = mat("Matte", "C08A5E")
    join("Brick", [box("floor", (5.6, d - 0.1, 0.26), (0, 0, 0.47), brick)] + [box("side", (0.3, d - 0.1, 1.33), (s * 2.65, 0, 1.26), brick) for s in (-1, 1)]
         + [box("joint", (5.58, 0.012, 0.012), (0, -d / 2 + 0.045, 0.47), IVORY)] + [box("joint", (0.012, 0.012, 0.24), (-2.6 + i * 0.4, -d / 2 + 0.045, 0.47), IVORY) for i in range(14)])
    join("Cathode", [box("block", (5.0, d - 0.12, 0.4), (0, 0, 0.8), CARBON, 0.01)] + [box("wall", (0.22, d - 0.12, 0.85), (s * 2.39, 0, 1.4), CARBON, 0.01) for s in (-1, 1)])
    bars = [box("bar", (0.75, 0.16, 0.14), (s * 2.85, y, 0.76), STEEL) for s in (-1, 1) for y in (-1.3, 0, 1.2)]
    join("Collector", bars)
    anchor("Minus", -3.22, -1.3, 0.76)
    join("Metal", [box("pool", (4.52, d - 0.16, 1), (0, 0, 1.5), mat("Glow", "E9DCD2"))], (0, 0, 1.0))
    join("Bath", [box("bath", (4.52, d - 0.2, 1), (0, 0, 1.5), mat("Glow", "FF8427"))], (0, 0, 1.0))
    crust = [rough("c", (0.34, d - 0.2, 0.13), (s * 2.1, 0, 1.86), mat("Matte", "D8D3CB"), 0.025, 5, 11 + s) for s in (-1, 1)]
    crust += [rough("c", (0.3, d - 0.2, 0.09), (0, 0, 1.85), mat("Matte", "D8D3CB"), 0.02, 5, 14)]
    join("Crust", crust)
    carbon, rods = [], []
    for s in (-1, 1):
        for y in (-0.8, 0.68):
            carbon.append(box("block", (1.55, 1.24, 0.8), (s * 1.02, y, 1.8), CARBON, 0.03))
            rods += [box("yoke", (1.2, 0.16, 0.16), (s * 1.02, y, 2.46), STEEL, 0.02), box("rod", (0.16, 0.16, 1.7), (s * 1.02, y, 3.35), mat("Metal", "D7DBDF"), 0.01)]
            rods += [tube("stub", 0.075, 0.26, (s * 1.02 + a, y, 2.3), STEEL, seg=12) for a in (-0.45, 0, 0.45)]
            rods += [box("clamp", (0.34, 0.3, 0.2), (s * 1.02, y, 3.65), RED, 0.03)]
    join("Carbon", carbon, (0, 0, 2.2))
    join("Rods", rods, (0, 0, 2.2))
    join("Beam", [box("beam", (5.0, 0.34, 0.4), (0, y, 3.95), mat("Matte", "C9A227"), 0.03) for y in (-0.8, 0.68)] + [box("cross", (0.3, 1.8, 0.3), (s * 2.35, 0, 3.95), mat("Matte", "C9A227"), 0.03) for s in (-1, 1)]
         + [box("post", (0.24, 0.24, 2.1), (s * 2.75, 1.2, 3.05), mat("Matte", "C9A227")) for s in (-1, 1)])
    anchor("Plus", -2.5, -0.9, 3.95)
    hopper = [lathe("bin", [(0.07, 2.6), (0.3, 3.05), (0.3, 3.8), (0.27, 3.8), (0.27, 3.05), (0.05, 2.6)], mat("Metal", "B5BEC4"), at=(0, -1.25, 0), seg=20), tube("spout", 0.07, 0.5, (0, -1.25, 2.38), STEEL, seg=12), lathe("alumina", [(0, 3.7), (0.27, 3.66)], WHITE, at=(0, -1.25, 0), seg=20)]
    join("Hopper", hopper)
    anchor("Spout", 0, -1.25, 2.13)
    join("Duct", [pipe("duct", bend([(-1.6, 1.3, 2.5), (-1.6, 1.3, 4.6), (-5.2, 1.3, 4.6)], 0.5), 0.24, mat("Metal", "A9B4BB"), 16)])
    anchor("Duct", -1.6, 1.3, 2.5)


@model
def TapLadle():
    """Ladle and pipe that suck the molten metal out of the cell. The foot of the pipe is at the origin."""
    path = bend([(0, 0, 0), (0, 0, 2.0), (2.2, 0, 2.0), (2.2, 0, 1.45)], 0.35, 6)
    pipe("Pipe", path, 0.075, mat("Metal", "8B939A"), 12)
    lathe("Ladle", [(0, -0.75), (0.72, -0.75), (0.82, 0.75), (0.86, 0.75), (0.86, 0.9), (0.3, 1.25), (0.15, 1.25), (0.15, 1.45), (0, 1.45)], mat("Paint", "8A5A33"), at=(2.2, 0, 0), seg=28)
    join("Wheels", [box("cart", (1.7, 1.2, 0.12), (2.2, 0, -0.8), DARK, 0.02)] + [tube("wheel", 0.13, 0.1, (2.2 + s * 0.6, y, -0.87), RUBBER, "Y", 16) for s in (-1, 1) for y in (-0.6, 0.6)])


# ---- the harbour. Here 1 unit is 1 m, the sea floor is y = 0 and the water is 3 deep.
def hull(x, z):
    """Half the ship's width at x along its length and at height z, and the height of the keel there."""
    t = max(0.0, min(1.0, (x + 3.5) / 5.5))              # 0 amidships, 1 at the stern
    keel = 0.55 + 2.15 * t ** 2.6
    fine = 0.16 + 0.8 * t ** 1.3
    beam = 1.55 * (1 - 0.32 * t ** 2.2)
    return beam * max(0.0, (z - keel) / (4.7 - keel)) ** fine, keel


def skin(name, z0, z1, m, rows=7, out=0.0):
    def build(bm):
        for side in (-1, 1):
            grid = []
            for i in range(25):
                x = -8 + 11.4 * i / 24
                low = max(z0, hull(x, 0)[1])
                line = []
                for j in range(rows + 1):
                    z = low + (max(z1, low + 0.001) - low) * (j / rows) ** 1.4
                    line.append(bm.verts.new((x, side * (hull(x, z)[0] + out), z)))
                grid.append(line)
            for a, b in zip(grid, grid[1:]):
                for j in range(rows):
                    bm.faces.new((a[j], b[j], b[j + 1], a[j + 1]) if side < 0 else (a[j], a[j + 1], b[j + 1], b[j]))
            if side < 0:
                front = grid[-1]
            else:
                for j in range(rows):
                    bm.faces.new((front[j], grid[-1][j], grid[-1][j + 1], front[j + 1]))
    return from_bmesh(name, build, m, smooth=True)


def patch(name, x, z, w, h, m, seed, out=0.02, ragged=0.22, core=None):
    """An uneven spot that lies on the near side of the hull. It can be scaled from its own middle."""
    rnd = random.Random(seed)
    waves = [(k, rnd.uniform(0, math.tau), ragged * 1.3 / k ** 0.7) for k in (2, 3, 5, 7, 11)]
    edge = [1 + sum(size * math.sin(k * i * math.tau / 32 + lag) for k, lag, size in waves) * 0.6 for i in range(32)]
    def build(bm):
        rings = []
        for r in (0.001, 0.35, 0.62, 1):
            ring = []
            for i in range(32):
                a = i * math.tau / 32
                px, pz = x + w * r * edge[i] * math.cos(a), z + h * r * edge[i] * math.sin(a)
                ring.append(bm.verts.new((px, -hull(px, pz)[0] - out, pz)))
            rings.append(ring)
        for n, (a, b) in enumerate(zip(rings, rings[1:])):
            for i in range(32):
                bm.faces.new((a[i], a[(i + 1) % 32], b[(i + 1) % 32], b[i])).material_index = 0 if n == 2 else 1
    return from_bmesh(name, build, m, core or m, smooth=True)


@model
def HarbourView():
    """Sea floor, quay, Table Mountain and sky"""
    join("Ground", [box("sand", (60, 22, 0.3), (0, 6, -0.15), mat("Matte", "C9B48A")), box("front", (60, 0.2, 10), (0, -5.05, -5.1), mat("Matte", "A8946C"))]
         + [rough("rock", (0.7, 0.5, 0.4), (x, y, 0.08), mat("Matte", "7D7B70"), 0.08, 2, i) for i, (x, y) in enumerate(((-4.6, -1.6), (-4.0, -1.2), (4.9, 0.8), (1.0, 3.0)))])
    quay = [box("wall", (60, 1.2, 4.1), (0, 9, 2.05), CONCRETE), box("cap", (60, 1.4, 0.25), (0, 8.95, 4.2), mat("Matte", "BFC4C6"))]
    quay += [lathe("bollard", [(0, 0), (0.16, 0), (0.13, 0.3), (0.2, 0.42), (0, 0.46)], DARK, at=(x, 8.7, 4.3), seg=14) for x in (-7, -1, 5)]
    for i, c in enumerate(("B4462F", "2F6DA8", "D9A441", "3E8E63", "B4462F")):
        quay.append(box("container", (2.6, 1.4, 1.2), (-9.5 + i * 2.9 + (i // 3) * 2, 12, 4.7), mat("Matte", c)))
    join("Quay", quay)
    # Table Mountain: Devil's Peak, the flat top, and Lion's Head.
    top = [(-34, 0), (-28, 2.2), (-23, 7.4), (-20.5, 9.2), (-18, 7.2), (-16, 8.0), (-14.5, 10.6), (3, 10.8), (5, 9.4), (8, 5.4), (11, 4.2), (13.5, 7.2), (14.6, 7.5), (16.5, 4.6), (22, 2.6), (32, 0)]
    def ridge(bm):
        a = [bm.verts.new((x, 40, 3 + z)) for x, z in top]
        bm.faces.new(a)
    join("Mountain", [from_bmesh("ridge", ridge, mat("Flat", "8FA6B8")), box("sky", (140, 0.1, 70), (0, 44, 14), mat("Flat", "CDE6F5"))])


@model
def ShipStern():
    """The back of a steel ship, seen from its left side. Rust1 to Rust7, Creep and Zinc can be scaled; the coats can be
    coloured or hidden."""
    skin("Under", 0, 3.05, mat("Matte", "8B9299"))
    skin("Topside", 3.05, 4.7, mat("Paint", "1F3F66"), 4)
    join("Line", [skin("line", 2.98, 3.14, WHITE, 1, 0.012)])
    def deck(bm):
        near = [bm.verts.new((-8 + 11.4 * i / 24, -hull(-8 + 11.4 * i / 24, 4.7)[0], 4.7)) for i in range(25)]
        far = [bm.verts.new((v.co.x, -v.co.y, 4.7)) for v in near]
        for i in range(24):
            bm.faces.new((near[i], near[i + 1], far[i + 1], far[i]))
    rail = [from_bmesh("deck", deck, mat("Matte", "7A6A55"))]
    for i in range(11):
        x = -7.6 + i * 1.08
        rail.append(tube("post", 0.02, 0.5, (x, -hull(x, 4.7)[0] + 0.08, 4.95), WHITE, seg=6))
    for h in (4.98, 5.2):
        rail.append(pipe("wire", [(-7.6 + i * 1.08, -hull(-7.6 + i * 1.08, 4.7)[0] + 0.08, h) for i in range(11)], 0.013, WHITE, 5))
    rail += [box("house", (3.2, 1.7, 1.3), (-5.6, 0.1, 5.3), WHITE, 0.05)]
    join("Deck", rail)
    # Shaft, propeller and rudder
    primer = mat("Matte", "7C3A2E")
    shaft = tube("shaft", 0.12, 1.9, (0, 0, 0), primer, seg=14)
    shaft.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    shaft.location = (1.35, 0, 1.55)
    join("Gear", [side_profile("rudder", [(0, 0), (0.75, 0.1), (0.8, 1.7), (0.05, 1.75)], 0.12, primer, at=(2.55, 0, 0.75), bevel=0.03), shaft,
                  tube("post", 0.07, 0.5, (2.75, 0, 2.65), primer, seg=10), box("strut", (0.2, 0.1, 1.0), (1.95, 0, 2.15), primer, 0.03)], (0, 0, 0))
    blades = [ball("hub", 0.16, (2.3, 0, 1.55), STEEL)]
    for k in range(4):
        def blade(bm):
            pts = [(0.0, 0.05), (0.2, 0.3), (0.24, 0.55), (0.12, 0.74), (-0.1, 0.72), (-0.2, 0.5), (-0.14, 0.25), (0, 0.05)][:7]
            v = [bm.verts.new((0.16 * (py / 0.24) * 0.6 * (1 - pz * 0.4), py, pz)) for py, pz in pts]
            bm.faces.new(v)
        o = from_bmesh("blade", blade, STEEL)
        o.modifiers.new("t", "SOLIDIFY").thickness = 0.035
        bpy.context.view_layer.update()
        solid = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get()))
        o.modifiers.clear()
        o.data = solid
        o.data.transform(Matrix.Rotation(k * math.pi / 2 + 0.3, 4, "X"))
        o.location = (2.3, 0, 1.55)
        blades.append(o)
    join("Propeller", blades, (2.3, 0, 1.55))
    rust = mat("Matte", "9C5A2C")
    for i, (x, z, w, h) in enumerate(((-3.1, 1.9, 0.62, 0.36), (-1.9, 2.45, 0.5, 0.26), (-0.7, 1.75, 0.55, 0.3), (0.35, 2.35, 0.5, 0.3), (-2.2, 1.2, 0.5, 0.24), (1.25, 2.72, 0.42, 0.18), (-4.2, 2.6, 0.5, 0.26))):
        o = patch(f"Rust{i + 1}", x, z, w, h, mat("Matte", ("9C5A2C", "A5632F", "8F4F26")[i % 3]), 20 + i, 0.03 + i * 0.002, core=mat("Matte", "6F3716"))
        middle(o, x, z)
    # A long scrape, the rust that creeps out from it, and drips under it.
    o = patch("Scrape", -1.35, 2.05, 0.78, 0.055, mat("Metal", "C9CED6"), 31, 0.05, 0.5)
    middle(o, -1.35, 2.05)
    o = patch("Creep", -1.35, 2.0, 0.95, 0.2, rust, 32, 0.045, 0.4)
    middle(o, -1.35, 2.0)
    blocks = []
    for x, z in ((-0.35, 1.45), (0.55, 1.95), (1.05, 2.3), (-2.4, 1.6)):
        y, dy = hull(x, z)[0], (hull(x + 0.05, z)[0] - hull(x - 0.05, z)[0]) / 0.1
        b = box("zinc", (0.46, 0.12, 0.17), (0, 0, 0), mat("Metal", "C3CAD0"), 0.03)
        b.data.transform(Matrix.Rotation(-math.atan(dy), 4, "Z"))
        b.location = (x, -y - 0.07, z)
        blocks.append(b)
    for i, b in enumerate(blocks):
        join(f"Zinc{i + 1}", [b])
        anchor(f"Zinc{i + 1}", *b.location)
    y = hull(-0.2, 2.35)[0]
    join("Copper", [box("plate", (0.75, 0.07, 0.5), (0, 0, 0), COPPER, 0.02)] + [ball("rivet", 0.03, (sx * 0.3, -0.04, sz * 0.18), BRASS) for sx in (-1, 1) for sz in (-1, 1)], (0, 0, 0))
    plate = next(o for o in bpy.context.scene.collection.objects if o.name == "Copper")
    slope = (hull(-0.15, 2.35)[0] - hull(-0.25, 2.35)[0]) / 0.1
    plate.data.transform(Matrix.Rotation(-math.atan(slope), 4, "Z"))
    plate.location = (-0.2, -y - 0.05, 2.35)
    anchor("Copper", *plate.location)
    for name, x, z in (("SpotA", -3.1, 1.9), ("SpotB", -1.9, 2.45), ("SpotC", -0.7, 1.75), ("SpotD", 0.35, 2.35), ("SpotE", -2.2, 1.2), ("Scrape", -1.35, 2.05)):
        anchor(name, x, -hull(x, z)[0] - 0.06, z)


def middle(o, x, z):
    """Moves a hull patch's origin to its own middle, so that it grows from there."""
    c = Vector((x, -hull(x, z)[0] - 0.02, z))
    o.data.transform(Matrix.Translation(-c))
    o.location = c
