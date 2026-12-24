"""Models that only the circuits exam problems need. See docs/lab-authoring.md.

They lie along x like the lab's Resistor, with terminal A on the left and B on the right.
"""
from shapes import *  # noqa: F401,F403
from lab.kit import *  # noqa: F401,F403


def lying(*parts):
    """Turn upright shapes so that their length lies along x."""
    for o in parts:
        o.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    return list(parts)


@model
def CircuitsMeter():
    """Low bench meter with a sloping display, so that it hides nothing behind it. Recolour Case. Show PostsX when it is
    connected from left to right, and PostsZ when it is connected from front to back."""
    case = side_profile("Case", [(-0.3, 0), (0.3, 0), (0.3, 0.52), (0.14, 0.52), (-0.3, 0.2)], 0.92, YELLOW, bevel=0.025)
    case.data.transform(Matrix.Rotation(math.pi / 2, 4, "Z"))
    slope = math.atan2(0.32, 0.44)
    lcd = box("Screen", (0.82, 0.42, 0.02), (0, 0, 0), mat("Matte", "DDE8D5"), 0.005)
    lcd.data.transform(Matrix.Rotation(slope, 4, "X"))
    lcd.location = (0, -0.09, 0.372)
    join("PostsX", [*terminal(-0.42, 0.2, 0.5, RED), *terminal(0.42, 0.2, 0.5, BLACK)])
    join("PostsZ", [*terminal(0, 0.36, 0.08, RED), *terminal(0, -0.36, 0.08, BLACK), box("ledge", (0.2, 0.72, 0.08), (0, 0, 0.04), DARK)])
    anchor("A", -0.42, 0.2, 0.64)
    anchor("B", 0.42, 0.2, 0.64)
    anchor("Back", 0, 0.36, 0.22)
    anchor("Front", 0, -0.36, 0.22)
    anchor("Display", 0, -0.11, 0.39)


@model
def CircuitsBattery():
    """The part of a battery that gives energy to the charge. The positive end is on the right."""
    dark, gold = mat("Paint", "1E3A5F"), mat("Paint", "F59E0B")
    parts = []
    for x in (-0.29, 0, 0.29):
        cell = [tube("can", 0.17, 0.27, (0, 0, 0), dark, seg=24), tube("end", 0.171, 0.07, (0, 0, 0.1), gold, seg=24)]
        for o in cell:
            o.data.transform(Matrix.Translation(o.location))
            o.location = (0, 0, 0)
        for o in lying(*cell):
            o.location = (x, 0, 0.27)
            parts.append(o)
    cap = lying(tube("cap", 0.055, 0.05, (0, 0, 0), STEEL, seg=14))[0]
    cap.location = (0.455, 0, 0.27)
    join("Cells", [*parts, cap])
    join("Tray", [box("tray", (1.0, 0.44, 0.09), (0, 0, 0.045), mat("Matte", "D5DBE1"), 0.015), lettering("plus", "+", 0.24, (0.42, -0.226, 0.06), RED), lettering("minus", "−", 0.24, (-0.42, -0.226, 0.06), BLACK),
                  box("clip", (0.03, 0.2, 0.3), (-0.45, 0, 0.2), BRASS), box("clip", (0.03, 0.2, 0.3), (0.49, 0, 0.2), BRASS)])
    anchor("A", -0.47, 0, 0.27)
    anchor("B", 0.5, 0, 0.27)


@model
def CircuitsInner():
    """The internal resistance of a battery, drawn as a small coil. Make the part Coil glow when it gets hot."""
    turns = [lying(tube("t", 0.1, 0.028, (0, 0, 0), mat("Metal", "C2410C"), seg=18))[0] for _ in range(7)]
    for i, o in enumerate(turns):
        o.location = (-0.165 + i * 0.055, 0, 0.27)
    join("Coil", turns)
    core = lying(tube("core", 0.055, 0.5, (0, 0, 0), IVORY, seg=14))[0]
    core.location = (0, 0, 0.27)
    join("Core", [core, *[box("leg", (0.05, 0.14, 0.27), (s * 0.24, 0, 0.135), DARK) for s in (-1, 1)]])
    anchor("A", -0.27, 0, 0.27)
    anchor("B", 0.27, 0, 0.27)


@model
def CircuitsHeadlight():
    """A car headlight that faces the viewer. Make the part Lens glow."""
    shell = lathe("Shell", [(0, 0), (0.1, 0), (0.3, 0.2), (0.33, 0.3), (0.29, 0.3), (0.26, 0.22), (0, 0.05)], mat("Metal", "B8C2CC"), seg=28)
    shell.data.transform(Matrix.Rotation(math.pi / 2, 4, "X"))
    shell.location = (0, 0.12, 0.46)
    lens = lathe("Lens", [(0, 0.24), (0.27, 0.24), (0.27, 0.27), (0.18, 0.32), (0, 0.34)], mat("Glow", "9AA5B1"), seg=28)
    lens.data.transform(Matrix.Rotation(math.pi / 2, 4, "X"))
    lens.location = (0, 0.12, 0.46)
    join("Holder", [box("base", (1.1, 0.46, 0.08), (0, 0, 0.04), DARK, 0.01), box("stem", (0.14, 0.1, 0.24), (0, 0.06, 0.18), STEEL), *terminal(-0.42, 0, 0.08, RED, "A"), *terminal(0.42, 0, 0.08, BLACK, "B")])
    anchor("Light", 0, -0.2, 0.46)


@model
def CircuitsStarter():
    """The starter motor of a car. Turn the part Gear about x."""
    steel, dark = mat("Metal", "8794A3"), mat("Paint", "334155")
    body = lying(tube("body", 0.25, 0.62, (0, 0, 0), dark, seg=26), tube("nose", 0.16, 0.2, (0, 0, 0), steel, seg=22, top=0.2), tube("cap", 0.2, 0.05, (0, 0, 0), steel, seg=22), tube("sol", 0.11, 0.42, (0, 0, 0), steel, seg=18))
    for o, at in zip(body, ((-0.02, 0, 0.42), (0.38, 0, 0.42), (-0.35, 0, 0.42), (-0.04, 0, 0.75))):
        o.location = at
    join("Body", [*body, box("base", (1.1, 0.5, 0.08), (0, 0, 0.04), DARK, 0.01), box("cradle", (0.5, 0.3, 0.14), (0, 0, 0.14), DARK), *terminal(-0.45, -0.16, 0.08, RED, "A"), *terminal(0.45, -0.16, 0.08, BLACK, "B")])
    gear = [lying(tube("hub", 0.1, 0.12, (0, 0, 0), BRASS, seg=16))[0]]
    for i in range(9):
        a = i * math.tau / 9
        t = box("tooth", (0.12, 0.045, 0.07), (0, 0, 0.12), BRASS)
        t.data.transform(Matrix.Translation((0, 0, 0.12)))
        t.data.transform(Matrix.Rotation(a, 4, "X"))
        t.location = (0, 0, 0)
        gear.append(t)
    for o in gear:
        o.location = (0.54, 0, 0.42)
    join("Gear", gear, (0.54, 0, 0.42))


@model
def CircuitsWhiteboard():
    """A white board that stands behind the apparatus, for the circuit diagram. The white part is 6,8 wide and 3,7 high, and starts 0,3 above the bench."""
    frame = mat("Metal", "AEB8C2")
    join("Face", [box("face", (6.8, 0.06, 3.7), (0, 0.04, 2.15), mat("Matte", "FBFCFD"))])
    join("Frame", [box("rail", (7.0, 0.12, 0.1), (0, 0.03, z), frame, 0.015) for z in (0.28, 4.02)] + [box("side", (0.1, 0.12, 3.84), (s * 3.45, 0.03, 2.15), frame, 0.015) for s in (-1, 1)]
         + [box("foot", (0.12, 1.0, 0.1), (s * 3.0, 0.1, 0.05), frame, 0.015) for s in (-1, 1)] + [box("leg", (0.12, 0.08, 0.3), (s * 3.0, 0.06, 0.15), frame) for s in (-1, 1)])
