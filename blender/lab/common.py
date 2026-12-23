"""Apparatus that several experiments share."""
from .kit import *  # noqa: F403


@model
def Bench():
    """The laboratory: worktop, splashback, wall, window and shelves."""
    top, side, wall = mat("Matte", "3B4A54"), mat("Matte", "D9DEE2"), mat("Matte", "DCE6EC")
    join("Worktop", [box("top", (30, 9, 0.4), (0, 0.5, -0.2), top, 0.05), box("front", (30, 0.1, 6), (0, -3.6, -3.4), side), box("lip", (30, 0.14, 0.7), (0, 4.9, 0.35), top)])
    room = [box("wall", (60, 0.2, 24), (0, 9, 5), wall), box("floor", (60, 40, 0.2), (0, -8, -9), mat("Matte", "A9A296"))]
    room += [box("frame", (9.4, 0.12, 6.4), (-9, 8.86, 7.2), WHITE), box("sky", (8.8, 0.06, 5.8), (-9, 8.79, 7.2), mat("Flat", "A9D5F0")), box("bar", (0.16, 0.1, 5.8), (-9, 8.74, 7.2), WHITE)]
    room += [box("hill", (8.8, 0.04, 1.3), (-9, 8.76, 4.95), mat("Flat", "93B878"))]
    for z in (5.4, 8.4):
        room.append(box("shelf", (11, 1.5, 0.16), (8.5, 8.2, z), WOOD))
    for i in range(9):
        c = mat("Matte", ("8C4A1E", "E7ECEF", "2563EB", "8C4A1E", "10B981", "E7ECEF", "8C4A1E", "D9A441", "E7ECEF")[i])
        x, z = 4.1 + i * 1.1, 5.48 if i % 2 else 8.48
        room += [tube("jar", 0.36, 1.1, (x, 8.2, z + 0.55), c, seg=16), tube("lid", 0.2, 0.26, (x, 8.2, z + 1.2), DARK, seg=12)]
    join("Room", room)


@model
def Beaker():
    """250 cm³"""
    glass = glassware("Glass", [(0.32, 0.04), (0.35, 0.08), (0.35, 0.95)])
    marks = [box("m", (0.14, 0.006, 0.01), (0, -0.377, 0.2 + i * 0.13), WHITE) for i in range(5)]
    join("Marks", marks)
    anchor("Mouth", 0, 0, 0.98)


@model
def BeakerSmall():
    """100 cm³"""
    glassware("Glass", [(0.23, 0.04), (0.255, 0.07), (0.255, 0.68)], wall=0.02)
    anchor("Mouth", 0, 0, 0.7)


@model
def Flask():
    """250 cm³ conical (Erlenmeyer) flask"""
    glassware("Glass", [(0.38, 0.04), (0.42, 0.09), (0.4, 0.2), (0.17, 0.98), (0.15, 1.08), (0.15, 1.32)])
    anchor("Mouth", 0, 0, 1.36)


@model
def VolumetricFlask():
    """250 cm³"""
    ring = [(0.001, 0.05), (0.24, 0.06), (0.38, 0.2), (0.41, 0.4), (0.36, 0.6), (0.2, 0.78), (0.09, 0.9), (0.07, 1.0), (0.07, 1.85)]
    glassware("Glass", ring, wall=0.02)
    lathe("Mark", [(0.094, 1.5), (0.094, 1.515)], RED)
    lathe("Stopper", [(0, 1.8), (0.062, 1.8), (0.075, 1.9), (0.13, 1.92), (0.13, 1.99), (0, 2.0)], BLUE)
    anchor("Mouth", 0, 0, 1.88)


@model
def TestTube():
    """Stands upright on its own origin. Put it in a TubeRack at an anchor."""
    glassware("Glass", [(0.001, 0.02), (0.05, 0.035), (0.075, 0.075), (0.083, 0.12), (0.083, 1.5)], wall=0.012, rim=0.012, seg=24)
    anchor("Mouth", 0, 0, 1.52)


@model
def TubeRack():
    """Holds six test tubes at Tube1 to Tube6."""
    bars = [box("top", (2.7, 0.5, 0.06), (0, 0, 0.95), WOOD, 0.01), box("base", (2.7, 0.5, 0.1), (0, 0, 0.05), WOOD, 0.01)]
    bars += [box("end", (0.08, 0.5, 0.95), (s * 1.31, 0, 0.5), WOOD) for s in (-1, 1)]
    for i in range(6):
        x = -1.05 + i * 0.42
        bars.append(lathe("hole", [(0.105, 0.975), (0.13, 0.985)], DARK, at=(x, 0, 0), seg=20))
        anchor(f"Tube{i + 1}", x, 0, 0.1)
    join("Rack", bars)


@model
def Burette():
    """50 cm³. Zero is at the top. Its tip is at the origin, so hang it above a flask."""
    glassware("Glass", [(0.001, 0.62), (0.03, 0.66), (0.055, 0.76), (0.055, 4.95)], wall=0.012, rim=0.012, seg=24)
    inner = FACTS["Burette"]["inner"]
    join("Marks", scale_marks(0.0, 4.75, 0.95, 50, DARK, long=0.09, every=10, y=-0.066, width=0.006))
    lathe("Jet", [(0.012, 0), (0.026, 0.1), (0.03, 0.45), (0.03, 0.62), (0.018, 0.62), (0.012, 0.1), (0.008, 0)], CLEAR, seg=14)
    join("Valve", [tube("body", 0.055, 0.2, (0, 0, 0.5), IVORY, "Y", 14)])
    join("Tap", [box("handle", (0.34, 0.05, 0.07), (0, -0.14, 0.5), BLUE, 0.02), tube("axle", 0.035, 0.12, (0, -0.1, 0.5), BLUE, "Y", 12)], (0, 0, 0.5))
    anchor("Zero", 0, -0.07, 4.75)
    anchor("Fifty", 0, -0.07, 0.95)
    anchor("Tip", 0, 0, 0)
    anchor("Mouth", 0, 0, 4.98)


@model
def Stand():
    """Retort stand. The rod is at the back; the clamp holds something above the origin."""
    join("Base", [box("base", (1.5, 1.1, 0.12), (0, 0.35, 0.06), DARK, 0.03), tube("rod", 0.045, 6.6, (0, 0.72, 3.4), STEEL, seg=14)])
    join("Clamp", [box("boss", (0.16, 0.2, 0.2), (0, 0.72, 0), DARK, 0.03), tube("arm", 0.03, 0.56, (0, 0.42, 0), STEEL, "Y", 10),
                   box("jaw", (0.05, 0.22, 0.1), (-0.09, 0.05, 0), DARK, 0.01), box("jaw", (0.05, 0.22, 0.1), (0.09, 0.05, 0), DARK, 0.01),
                   box("back", (0.24, 0.05, 0.1), (0, 0.17, 0), DARK, 0.01)], (0, 0, 0))


@model
def Pipette():
    """25 cm³. Its tip is at the origin."""
    glassware("Glass", [(0.012, 0.02), (0.02, 0.3), (0.028, 0.9), (0.1, 1.1), (0.115, 1.25), (0.115, 1.95), (0.1, 2.1), (0.028, 2.3), (0.028, 3.4)], wall=0.01, rim=0, seg=20)
    lathe("Mark", [(0.041, 2.75), (0.041, 2.77)], RED, seg=20)
    ball("Bulb", 0.24, (0, 0, 3.62), mat("Matte", "C2410C"))
    anchor("Tip", 0, 0, 0)


@model
def Cylinder():
    """100 cm³ measuring cylinder"""
    glassware("Glass", [(0.135, 0.09), (0.135, 2.0)], wall=0.016)
    lathe("Foot", [(0, 0), (0.32, 0), (0.32, 0.05), (0.15, 0.075), (0, 0.075)], CLEAR, smooth=False)
    join("Marks", scale_marks(0, 0.09, 1.84, 20, DARK, long=0.13, every=2, y=-0.15, width=0.008))
    anchor("Mouth", 0, 0, 2.02)


@model
def Thermometer():
    """Bulb at the origin. Stretch the part Thread upwards to raise the reading (scale y from 0,02 to 1)."""
    lathe("Glass", [(0, -0.02), (0.035, 0), (0.035, 2.7), (0, 2.74)], CLEAR, seg=14)
    ball("Bulb", 0.032, (0, 0, 0.02), RED)
    join("Thread", [tube("thread", 0.011, 2.4, (0, 0, 1.25), RED, seg=8)], (0, 0, 0.05))
    join("Marks", scale_marks(0, 0.45, 2.45, 20, DARK, long=0.045, every=2, y=-0.037, width=0.006))
    anchor("Zero", 0, 0, 0.45)
    anchor("Hundred", 0, 0, 2.45)


@model
def Balance():
    """Electronic balance"""
    join("Body", [box("body", (1.5, 1.6, 0.4), (0, 0, 0.22), IVORY, 0.06), box("window", (0.95, 0.03, 0.22), (-0.15, -0.8, 0.23), BLACK), tube("neck", 0.1, 0.1, (0, 0.15, 0.46), STEEL)])
    lathe("Pan", [(0, 0.5), (0.58, 0.5), (0.6, 0.53), (0, 0.53)], STEEL, at=(0, 0.15, 0))
    anchor("Pan", 0, 0.15, 0.53)
    anchor("Display", -0.15, -0.82, 0.23)


@model
def Burner():
    """Bunsen burner. Show or hide the parts Flame and Cone."""
    join("Body", [lathe("base", [(0, 0), (0.36, 0), (0.36, 0.06), (0.1, 0.14), (0, 0.14)], DARK), tube("barrel", 0.065, 0.95, (0, 0, 0.6), BRASS, seg=16), tube("collar", 0.09, 0.16, (0, 0, 0.28), STEEL, seg=16), tube("inlet", 0.045, 0.4, (0, 0.25, 0.19), BRASS, "Y", 10)])
    lathe("Flame", [(0.05, 1.08), (0.1, 1.25), (0.09, 1.5), (0.04, 1.8), (0, 1.95)], mat("Beam", "4C8DFF"), seg=18).location = (0, 0, 0)
    lathe("Cone", [(0.045, 1.08), (0.05, 1.2), (0, 1.42)], mat("Beam", "BFE3FF"), seg=14)
    anchor("Top", 0, 0, 1.08)


@model
def Tripod():
    """Tripod with gauze, to stand over a Burner."""
    legs = [pipe("leg", [(0.55 * math.cos(a), 0.55 * math.sin(a), 2.0), (0.68 * math.cos(a), 0.68 * math.sin(a), 0)], 0.03, DARK, 8) for a in (math.pi / 2, math.pi * 7 / 6, math.pi * 11 / 6)]
    join("Frame", legs + [lathe("ring", [(0.52, 1.98), (0.6, 1.98), (0.6, 2.03), (0.52, 2.03), (0.52, 1.98)], DARK), box("gauze", (1.2, 1.2, 0.02), (0, 0, 2.05), STEEL), tube("ceramic", 0.36, 0.025, (0, 0, 2.06), IVORY)])
    anchor("Top", 0, 0, 2.07)


@model
def GasSyringe():
    """100 cm³, lying along x with its nozzle at the left. Move the part Plunger by 0 to 1,6 along x."""
    glass = tube("Glass", 0.17, 2.0, (0.1, 0, 0), CLEAR)
    glass.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    nozzle = tube("n", 0.035, 0.35, (-1.05, 0, 0), CLEAR)
    nozzle.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    join("Nozzle", [nozzle])
    rod = [tube("head", 0.15, 0.1, (0, 0, 0), RUBBER), tube("rod", 0.045, 2.0, (0, 0, 0), STEEL), tube("grip", 0.2, 0.05, (0, 0, 0), STEEL)]
    for o, x in zip(rod, (-0.8, 0.25, 1.25)):
        o.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
        o.location.x = x
    join("Plunger", rod, (0, 0, 0))
    join("Marks", [box("m", (0.008, 0.006, 0.14 if i % 5 == 0 else 0.08), (-0.75 + i * 0.16, -0.175, 0), DARK) for i in range(11)])
    anchor("Nozzle", -1.22, 0, 0)
    anchor("Zero", -0.75, -0.18, 0)


@model
def Stopwatch():
    join("Body", [tube("case", 0.42, 0.14, (0, 0, 0.47), YELLOW, "Y", 32), box("face", (0.56, 0.02, 0.26), (0, -0.08, 0.47), BLACK), tube("button", 0.05, 0.14, (0, 0, 0.94), STEEL, seg=12), box("foot", (0.5, 0.3, 0.06), (0, 0, 0.03), DARK, 0.01)])
    anchor("Display", 0, -0.095, 0.47)


@model
def Dropper():
    """Dropper bottle for indicators. Recolour the part Contents."""
    glassware("Glass", [(0.2, 0.03), (0.2, 0.5), (0.09, 0.64), (0.09, 0.72)], wall=0.02, rim=0, m=mat("Glass", "7A4A1E"))
    lathe("Contents", [(0, 0.04), (0.18, 0.04), (0.18, 0.3), (0, 0.3)], mat("Matte", "F1F5F9"))
    lathe("Cap", [(0, 0.7), (0.12, 0.7), (0.12, 0.84), (0.06, 0.86), (0.07, 1.1), (0, 1.14)], DARK)


@model
def Bottle():
    """Reagent bottle. Recolour the part Label or put a sign at its anchor."""
    lathe("Glass", [(0, 0), (0.32, 0), (0.34, 0.03), (0.34, 0.85), (0.14, 1.08), (0.14, 1.2), (0, 1.2)], mat("Paint", "7A4A1E"))
    lathe("Lid", [(0, 1.18), (0.17, 1.18), (0.17, 1.36), (0, 1.37)], DARK)
    def label(bm):
        a = [bm.verts.new((0.346 * math.sin(t), -0.346 * math.cos(t), z)) for z in (0.24, 0.72) for t in [math.radians(d) for d in range(-60, 61, 12)]]
        n = len(a) // 2
        for i in range(n - 1):
            bm.faces.new((a[i], a[i + 1], a[n + i + 1], a[n + i]))
    from_bmesh("Label", label, WHITE)
    anchor("Label", 0, -0.36, 0.48)


@model
def Dish():
    """Shallow glass dish or watch glass"""
    glassware("Glass", [(0.42, 0.03), (0.48, 0.06), (0.5, 0.2)], wall=0.02, rim=0.01)
    anchor("Mouth", 0, 0, 0.2)


@model
def Tile():
    """White tile"""
    box("Tile", (1.3, 1.3, 0.05), (0, 0, 0.025), WHITE, 0.01)


# ---- electricity
@model
def Meter():
    """Digital multimeter. Recolour Case, and write on the Display."""
    box("Case", (1.0, 0.32, 1.35), (0, 0, 0.7), YELLOW, 0.06)
    knob = [tube("knob", 0.2, 0.06, (0, -0.19, 0.62), DARK, "Y", 24), box("tick", (0.03, 0.02, 0.14), (0, -0.225, 0.7), WHITE)]
    join("Front", [box("panel", (0.84, 0.02, 1.16), (0, -0.165, 0.7), DARK), box("lcd", (0.72, 0.02, 0.34), (0, -0.18, 1.06), mat("Matte", "C7D3C0")), *terminal(-0.26, -0.03, 1.37, RED, "Plus"), *terminal(0.26, -0.03, 1.37, BLACK, "Minus")])
    join("Knob", knob, (0, -0.19, 0.62))
    anchor("Display", 0, -0.2, 1.06)


@model
def Cell():
    """1,5 V D cell lying in a holder, positive on the right"""
    body = [tube("body", 0.17, 0.85, (-0.03, 0, 0.27), mat("Paint", "1F2937"), "X" if False else "Z", 24), tube("band", 0.172, 0.26, (0.27, 0, 0.27), BRASS), tube("cap", 0.06, 0.06, (0.43, 0, 0.27), STEEL)]
    for o in body:
        o.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    join("Battery", body)
    join("Holder", [box("base", (1.3, 0.44, 0.08), (0, 0, 0.04), WOOD, 0.01), box("clip", (0.03, 0.2, 0.36), (-0.48, 0, 0.24), BRASS), box("clip", (0.03, 0.2, 0.36), (0.48, 0, 0.24), BRASS), *terminal(-0.57, 0, 0.08, BLACK, "Minus"), *terminal(0.57, 0, 0.08, RED, "Plus")])


@model
def Resistor():
    """Resistor on a board with terminals A (left) and B (right)"""
    body = lathe("Body", [(0, -0.24), (0.08, -0.24), (0.1, -0.18), (0.075, -0.1), (0.075, 0.1), (0.1, 0.18), (0.08, 0.24), (0, 0.24)], mat("Matte", "D8B98A"), seg=18)
    body.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    body.location = (0, 0, 0.22)
    bands = [tube("band", 0.079, 0.035, (x, 0, 0.22), c, seg=18) for x, c in ((-0.08, mat("Matte", "7C3F13")), (0, BLACK), (0.08, RED))]
    for o in bands:
        o.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    leads = tube("lead", 0.015, 0.76, (0, 0, 0.22), STEEL, seg=8)
    leads.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    join("Bands", bands)
    join("Board", [box("base", (1.1, 0.42, 0.08), (0, 0, 0.04), WOOD, 0.01), leads, *terminal(-0.42, 0, 0.08, RED, "A"), *terminal(0.42, 0, 0.08, BLACK, "B")])
    anchor("Label", 0, -0.22, 0.05)


@model
def Rheostat():
    """Sliding rheostat. Move the part Slider by -0,75 to 0,75 along x."""
    coil = tube("coil", 0.17, 1.9, (0, 0, 0.32), COPPER, seg=24)
    coil.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    turns = []
    for i in range(38):
        t = tube("t", 0.177, 0.02, (-0.93 + i * 0.05, 0, 0.32), mat("Metal", "8F4E28"), seg=20)
        t.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
        turns.append(t)
    rail = tube("rail", 0.025, 2.1, (0, 0, 0.62), STEEL, seg=10)
    rail.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    join("Body", [coil, *turns, rail, *[box("end", (0.06, 0.4, 0.7), (s * 1.02, 0, 0.37), BLACK, 0.01) for s in (-1, 1)], *terminal(-1.02, 0, 0.72, RED, "A"), *terminal(1.02, 0, 0.72, BLACK, "B")])
    join("Slider", [box("block", (0.16, 0.16, 0.16), (0, 0, 0.62), BLACK, 0.02), box("brush", (0.05, 0.05, 0.12), (0, 0, 0.52), BRASS)], (0, 0, 0))


@model
def Switch():
    """Knife switch. Turn the part Lever about z: 0 is closed, 45 is open."""
    join("Base", [box("base", (1.1, 0.44, 0.08), (0, 0, 0.04), IVORY, 0.01), box("hinge", (0.06, 0.14, 0.16), (-0.24, 0, 0.16), BRASS), box("jaw", (0.05, 0.14, 0.14), (0.26, 0, 0.15), BRASS), *terminal(-0.42, 0, 0.08, RED, "A"), *terminal(0.42, 0, 0.08, BLACK, "B")])
    join("Lever", [box("blade", (0.56, 0.05, 0.05), (0.04, 0, 0.21), BRASS), box("grip", (0.2, 0.09, 0.09), (0.38, 0, 0.21), BLACK, 0.02)], (-0.24, 0, 0.21))


@model
def Lamp():
    """Torch bulb in a holder. Make the part Filament glow."""
    lathe("Bulb", [(0.06, 0.4), (0.09, 0.46), (0.15, 0.62), (0.13, 0.75), (0, 0.8)], CLEAR, seg=20)
    pipe("Filament", [(-0.05, 0, 0.46), (-0.05, 0, 0.62), (-0.025, 0, 0.66), (0, 0, 0.62), (0.025, 0, 0.66), (0.05, 0, 0.62), (0.05, 0, 0.46)], 0.009, mat("Glow", "8A6A3A"), 6)
    join("Holder", [box("base", (1.1, 0.5, 0.08), (0, 0, 0.04), WOOD, 0.01), tube("screw", 0.075, 0.34, (0, 0, 0.25), BRASS, seg=16), *terminal(-0.42, 0, 0.08, RED, "A"), *terminal(0.42, 0, 0.08, BLACK, "B")])


@model
def PowerSupply():
    """Low-voltage DC supply. Turn the part Knob about z, and write on the Display."""
    join("Case", [box("case", (2.0, 1.2, 1.2), (0, 0, 0.62), mat("Paint", "334155"), 0.05), box("face", (1.86, 0.02, 1.04), (0, -0.605, 0.62), IVORY), box("lcd", (0.8, 0.02, 0.32), (-0.42, -0.62, 0.88), BLACK), *[box("foot", (0.2, 0.9, 0.04), (s * 0.7, 0, 0.0), RUBBER) for s in (-1, 1)]]
         + [o for x, m, n in ((-0.6, RED, "Plus"), (-0.2, BLACK, "Minus")) for o in (tube("post", 0.07, 0.14, (x, -0.68, 0.32), m, "Y", 14),)])
    join("Knob", [tube("knob", 0.18, 0.12, (0.5, -0.67, 0.72), DARK, "Y", 24), box("tick", (0.03, 0.02, 0.13), (0.5, -0.74, 0.8), WHITE)], (0.5, -0.67, 0.72))
    anchor("Plus", -0.6, -0.76, 0.32)
    anchor("Minus", -0.2, -0.76, 0.32)
    anchor("Display", -0.42, -0.64, 0.88)
