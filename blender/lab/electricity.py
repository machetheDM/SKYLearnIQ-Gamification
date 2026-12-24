"""Models for the electricity experiments."""
from .kit import *  # noqa: F403

IRON, CARBON, ENAMEL = mat("Metal", "7C8794"), mat("Matte", "2E3238"), mat("Metal", "C8742F")
NORTH, SOUTH = mat("Paint", "DC2626"), mat("Paint", "2563EB")


def along_x(*parts):
    """Turn upright shapes so that their length lies along x."""
    for o in parts:
        o.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    return list(parts)


def along_y(*parts):
    """Turn upright shapes so that their length lies along y, with the bottom end at the front."""
    for o in parts:
        o.data.transform(Matrix.Rotation(-math.pi / 2, 4, "X"))
    return list(parts)


def arc(name, r0, r1, depth, start, end, m, at=(0, 0, 0), steps=14):
    """Part of a ring around the y axis, from one angle to another in degrees. 0 is right and 90 is up."""
    def build(bm):
        rows = []
        for i in range(steps + 1):
            a = math.radians(start + (end - start) * i / steps)
            c, s = math.cos(a), math.sin(a)
            rows.append([bm.verts.new((r * c, y, r * s)) for r, y in ((r0, -depth / 2), (r1, -depth / 2), (r1, depth / 2), (r0, depth / 2))])
        for p, q in zip(rows, rows[1:]):
            for k in range(4):
                bm.faces.new((p[k], p[(k + 1) % 4], q[(k + 1) % 4], q[k]))
        bm.faces.new(rows[0]), bm.faces.new(rows[-1])
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return from_bmesh(name, build, m, at=at)


# ---- circuits
@model
def Battery6V():
    """6 V lantern battery with spring terminals, positive on the left"""
    join("Case", [box("body", (0.92, 0.84, 0.92), (0, 0, 0.5), mat("Paint", "1F2937"), 0.04), box("top", (0.96, 0.88, 0.1), (0, 0, 0.99), BLACK, 0.03), box("foot", (0.96, 0.88, 0.08), (0, 0, 0.04), BLACK, 0.02),
                  box("band", (0.925, 0.845, 0.3), (0, 0, 0.36), mat("Paint", "F59E0B")), lettering("volts", "6 V", 0.3, (0, -0.426, 0.36), BLACK),
                  lettering("plus", "+", 0.26, (-0.27, -0.424, 0.74), WHITE), lettering("minus", "−", 0.26, (0.27, -0.424, 0.74), WHITE)])
    springs = []
    for x, n in ((-0.27, "Plus"), (0.27, "Minus")):
        springs += [lathe("spring", [(0.1 - i * 0.012, 1.03 + i * 0.022 + (0.011 if k else 0)) for i in range(5) for k in (0, 1)], STEEL, at=(x, 0, 0), seg=14), tube("tip", 0.035, 0.14, (x, 0, 1.1), BRASS, seg=10)]
        anchor(n, x, 0, 1.15)
    join("Terminals", springs)


@model
def Galvanometer():
    """Centre-zero meter. Turn the part Needle about z: −60 is full scale to the right, 60 to the left."""
    pivot = 0.42
    join("Case", [box("case", (1.6, 0.5, 1.36), (0, 0, 0.7), mat("Paint", "26313F"), 0.06), box("face", (1.4, 0.02, 1.0), (0, -0.252, 0.82), WHITE), box("skirt", (1.4, 0.03, 0.2), (0, -0.25, 0.23), BLACK),
                  *terminal(-0.45, 0, 1.38, RED, "Plus"), *terminal(0.45, 0, 1.38, BLACK, "Minus")])
    marks = [arc("arc", 0.655, 0.668, 0.012, 30, 150, BLACK, (0, -0.264, pivot), 24)]
    for i in range(-10, 11):
        a, long = math.radians(90 - 6 * i), 0.1 if i % 5 == 0 else 0.055
        o = box("tick", (0.016 if i % 5 == 0 else 0.009, 0.008, long), (0, 0, 0.665 + long / 2), BLACK)
        o.data.transform(Matrix.Translation(o.location))
        o.data.transform(Matrix.Rotation(math.pi / 2 - a, 4, "Y"))
        o.location = (0, -0.264, pivot)
        marks.append(o)
    marks += [lettering("zero", "0", 0.15, (0, -0.266, pivot + 0.53), BLACK), lettering("less", "−", 0.2, (-0.56, -0.266, pivot + 0.1), SOUTH), lettering("more", "+", 0.2, (0.56, -0.266, pivot + 0.1), NORTH)]
    join("Marks", marks)
    needle = box("needle", (0.022, 0.012, 0.66), (0, -0.282, pivot + 0.31), RED)
    join("Needle", [needle, tube("hub", 0.06, 0.04, (0, -0.28, pivot), BLACK, "Y", 16)], (0, -0.28, pivot))
    anchor("Label", 0, -0.275, 0.23)


# ---- induction
@model
def InductionCoil():
    """Coil on a clear tube along x, 0,85 above the bench. Show one of Turns200, Turns400 and Turns600."""
    z = 0.85
    frame = [box("base", (1.7, 1.2, 0.1), (0, 0, 0.05), WOOD, 0.02)]
    for s in (-1, 1):
        frame += along_x(lathe("cheek", [(0.3, -0.04), (0.6, -0.04), (0.6, 0.04), (0.3, 0.04), (0.3, -0.04)], IVORY, seg=28, smooth=False))
        frame[-1].location = (s * 0.56, 0, z)
        frame.append(box("post", (0.08, 0.34, 0.24), (s * 0.56, 0, 0.2), IVORY))
    frame += [*terminal(-0.56, -0.48, 0.1, RED, "A"), *terminal(0.56, -0.48, 0.1, BLACK, "B")]
    join("Frame", frame)
    clear, = along_x(lathe("Tube", [(0.29, -0.62), (0.31, -0.62), (0.31, 0.62), (0.29, 0.62), (0.29, -0.62)], CLEAR, seg=24))
    clear.location = (0, 0, z)
    for i, r in enumerate((0.36, 0.44, 0.52)):
        bumps = [(0.31, -0.51)] + [(r + (0.018 if k % 2 else 0), -0.51 + k * 1.02 / 28) for k in range(29)] + [(0.31, 0.51)]
        turns, = along_x(lathe(f"Turns{200 * (i + 1)}", bumps, ENAMEL, seg=22, smooth=False))
        turns.location = (0, 0, z)
    join("Ends", [pipe("w", bend([(s * 0.5, -0.2, z - 0.28), (s * 0.52, -0.45, z - 0.35), (s * 0.56, -0.48, 0.24)], 0.1, 3), 0.014, ENAMEL, 6) for s in (-1, 1)])
    anchor("Middle", 0, 0, z)


@model
def MagnetTrack():
    """Rails for the MagnetCart. The right end is at the origin."""
    join("Track", [box("bed", (3.5, 0.62, 0.05), (-1.75, 0, 0.025), IVORY, 0.01), *[box("rail", (3.5, 0.05, 0.05), (-1.75, s * 0.2, 0.07), STEEL) for s in (-1, 1)], box("stop", (0.06, 0.6, 0.16), (-3.47, 0, 0.11), DARK),
                   *[box("mark", (0.012, 0.1 if i % 5 else 0.16, 0.006), (-0.25 - i * 0.1, -0.25, 0.052), DARK) for i in range(31)]])


@model
def MagnetCart():
    """A bar magnet held in front of a small cart. The middle of the magnet is above the origin, 0,85 up. Turn Magnet by 180 about y to swap its poles."""
    z = 0.85
    body = [box("body", (0.7, 0.5, 0.12), (-1.2, 0, 0.24), mat("Paint", "0F766E"), 0.02), box("post", (0.1, 0.16, 0.6), (-1.2, 0, 0.55), STEEL), box("arm", (0.44, 0.1, 0.1), (-1.0, 0, z), STEEL), box("clamp", (0.14, 0.32, 0.42), (-0.78, 0, z), BLACK, 0.02), box("knob", (0.05, 0.2, 0.05), (-1.2, 0, 0.88), BLACK)]
    for x in (-1.42, -0.98):
        body += [tube("wheel", 0.09, 0.06, (x, s * 0.2, 0.185), RUBBER, "Y", 14) for s in (-1, 1)]
    join("Cart", body)

    def bar(name, height):
        parts = [box("n", (0.75, 0.24, 0.15), (0.375, 0, height), NORTH, 0.008), box("s", (0.75, 0.24, 0.15), (-0.375, 0, height), SOUTH, 0.008)]
        parts += [lettering("N", "N", 0.17, (0.6, -0.122, height), WHITE), lettering("S", "S", 0.17, (-0.56, -0.122, height), WHITE), lettering("N", "N", 0.17, (0.6, 0.122, height), WHITE, True), lettering("S", "S", 0.17, (-0.56, 0.122, height), WHITE, True)]
        return join(name, parts, (0, 0, z))
    bar("Magnet", z)
    bar("Magnet2", z + 0.155)
    anchor("Magnet", 0, 0, z)


# ---- the motor and generator: one frame, one coil, and a choice of rings. The axle is 1,85 above the bench and lies along y.
AXLE = 1.85


@model
def MotorFrame():
    """Base, bearings and curved magnet poles. North is on the left, so the field runs to the right."""
    board = [box("board", (4.3, 4.9, 0.16), (0, -0.35, 0.08), WOOD, 0.03)]
    for y in (-2.55, 1.85):
        board += [box("post", (0.26, 0.12, AXLE - 0.16), (0, y, AXLE / 2 + 0.04), STEEL, 0.01), box("foot", (0.7, 0.3, 0.08), (0, y, 0.2), STEEL, 0.01), tube("bearing", 0.15, 0.16, (0, y, AXLE), BRASS, "Y", 20)]
    join("Base", board)
    inner = [(1.06 * math.cos(math.radians(a)), 1.06 * math.sin(math.radians(a))) for a in range(-32, 33, 8)]
    for s, m, letter, name in ((-1, NORTH, "N", "North"), (1, SOUTH, "S", "South")):
        outline = [(s * x, AXLE + z) for x, z in inner] + [(s * 1.72, AXLE + 0.56), (s * 1.72, AXLE - 0.56)]
        face = [side_profile("pole", outline, 1.8, m, bevel=0.02), lettering("letter", letter, 0.5, (s * 1.41, -0.912, AXLE), WHITE)]
        join(name, face)
    yoke = [(-1.95, 0.16), (1.95, 0.16), (1.95, AXLE + 0.56), (1.73, AXLE + 0.56), (1.73, 0.42), (-1.73, 0.42), (-1.73, AXLE + 0.56), (-1.95, AXLE + 0.56)]
    join("Yoke", [side_profile("yoke", yoke, 1.5, IRON, bevel=0.02)])
    anchor("Axle", 0, 0, AXLE)


@model
def Armature():
    """The turning coil. Its middle is at the origin and its axle lies along y. Turn the whole prop about z."""
    w, l = 0.84, 1.02
    loops = []
    for a, b in ((0, 0), (0.07, 0), (0, 0.07), (0.07, 0.07)):
        x, y = w + a - 0.035, l + a - 0.035
        loops.append(pipe("loop", bend([(-0.13, -y, b - 0.035), (-x, -y, b - 0.035), (-x, y, b - 0.035), (x, y, b - 0.035), (x, -y, b - 0.035), (0.13, -y, b - 0.035)], 0.12, 3), 0.034, ENAMEL, 8))
    loops += [pipe("tail", bend([(s * 0.14, -l, 0), (s * 0.15, -l - 0.12, 0), (s * 0.15, -1.6, 0)], 0.06, 3), 0.035, ENAMEL, 8) for s in (-1, 1)]
    join("Coil", loops)
    join("Axle", [tube("axle", 0.05, 4.7, (0, -0.35, 0), STEEL, "Y", 12), box("web", (1.6, 0.1, 0.05), (0, 0.55, 0), IVORY), box("web", (1.6, 0.1, 0.05), (0, -0.55, 0), IVORY)])
    for s, m, n in ((-1, WHITE, "SleeveA"), (1, BLACK, "SleeveB")):
        tape = [box("tape", (0.17, 0.2, 0.17), (s * w, y, 0), m, 0.02) for y in (-0.78, 0.78)]
        join(n, tape)
    anchor("A", -w, 0, 0)
    anchor("B", w, 0, 0)
    anchor("Back", 0, l, 0)
    anchor("Front", 0.13, -l, 0)
    anchor("Ring", 0.15, -1.6, 0)


@model
def SplitRing():
    """Split-ring commutator. The gaps are at the top and bottom when the coil is flat."""
    tube("Core", 0.15, 0.5, (0, -1.8, 0), mat("Matte", "E7D9B8"), "Y", 20)
    arc("HalfA", 0.15, 0.23, 0.42, 100, 260, BRASS, (0, -1.8, 0))
    arc("HalfB", 0.15, 0.23, 0.42, -80, 80, BRASS, (0, -1.8, 0))


@model
def SlipRings():
    """Two whole rings, one for each end of the coil."""
    tube("Core", 0.15, 0.74, (0, -1.8, 0), mat("Matte", "E7D9B8"), "Y", 20)
    arc("RingA", 0.15, 0.23, 0.2, 0, 360, BRASS, (0, -1.6, 0), 24)
    arc("RingB", 0.15, 0.23, 0.2, 0, 360, BRASS, (0, -2.0, 0), 24)


@model
def Brush():
    """A carbon brush that presses on the left of a ring at the axle height. Turn it by 180 for the right side."""
    join("Arm", [pipe("spring", bend([(-1.0, 0, 0.16), (-1.0, 0, AXLE - 0.5), (-0.62, 0, AXLE), (-0.36, 0, AXLE)], 0.2, 4), 0.032, BRASS, 8), box("foot", (0.3, 0.3, 0.08), (-1.0, 0, 0.2), BLACK, 0.01), *terminal(-1.25, 0, 0.16, BRASS, "Post"), box("strap", (0.3, 0.08, 0.03), (-1.12, 0, 0.25), BRASS)])
    box("Carbon", (0.16, 0.15, 0.17), (-0.31, 0, AXLE), CARBON, 0.01)
    anchor("Tip", -0.23, 0, AXLE)


@model
def Crank():
    """Hand crank for the back of the axle. Its axle is at the origin."""
    join("Crank", [tube("hub", 0.11, 0.16, (0, 0, 0), STEEL, "Y", 16), box("arm", (0.14, 0.08, 1.25), (0, 0.02, 0.57), STEEL, 0.02), tube("pin", 0.04, 0.5, (0, 0.25, 1.12), STEEL, "Y", 10), tube("grip", 0.1, 0.44, (0, 0.34, 1.12), WOOD, "Y", 16)])


# ---- alternating current
@model
def Oscilloscope():
    """The screen is 1,2 by 0,96 around the anchor Screen: 10 divisions across and 8 up."""
    case = [box("case", (2.1, 1.1, 1.3), (0, 0, 0.68), mat("Paint", "475569"), 0.05), box("front", (1.98, 0.03, 1.18), (0, -0.55, 0.68), IVORY), box("bezel", (1.32, 0.05, 1.08), (-0.28, -0.56, 0.7), BLACK, 0.01), box("screen", (1.2, 0.02, 0.96), (-0.28, -0.582, 0.7), mat("Matte", "0B2A22"))]
    line = mat("Flat", "2F6B57")
    case += [box("v", (0.012 if i == 5 else 0.005, 0.004, 0.96), (-0.88 + i * 0.12, -0.593, 0.7), line) for i in range(11)] + [box("h", (1.2, 0.004, 0.012 if i == 4 else 0.005), (-0.28, -0.593, 0.22 + i * 0.12), line) for i in range(9)]
    for x, z, r in ((0.58, 1.08, 0.1), (0.82, 1.08, 0.1), (0.7, 0.78, 0.13)):
        case += [tube("knob", r, 0.1, (x, -0.6, z), DARK, "Y", 18), box("tick", (0.018, 0.02, r * 0.8), (x, -0.655, z + r * 0.4), WHITE)]
    for x, m, n in ((0.56, RED, "Plus"), (0.84, BLACK, "Minus")):
        case.append(tube("post", 0.06, 0.14, (x, -0.62, 0.36), m, "Y", 14))
        anchor(n, x, -0.7, 0.36)
    case += [box("foot", (0.16, 0.9, 0.05), (s * 0.85, 0, 0.02), RUBBER) for s in (-1, 1)]
    join("Case", case)
    anchor("Screen", -0.28, -0.6, 0.7)


@model
def PowerPack():
    """School power pack with an AC output (yellow) and a DC output (red and black). Turn the part Knob about z."""
    case = [box("case", (2.1, 1.1, 1.3), (0, 0, 0.68), mat("Paint", "0F766E"), 0.05), box("front", (1.98, 0.03, 1.18), (0, -0.55, 0.68), IVORY), box("lcd", (0.86, 0.02, 0.34), (-0.45, -0.572, 1.0), BLACK),
            box("acbox", (0.72, 0.01, 0.46), (-0.52, -0.567, 0.42), mat("Matte", "FDE68A")), box("dcbox", (0.72, 0.01, 0.46), (0.5, -0.567, 0.42), mat("Matte", "CBD5E1")),
            lettering("ac", "AC", 0.17, (-0.52, -0.575, 0.56), BLACK), lettering("dc", "DC", 0.17, (0.5, -0.575, 0.56), BLACK)]
    for x, m, n in ((-0.7, YELLOW, "Ac1"), (-0.34, YELLOW, "Ac2"), (0.32, RED, "Plus"), (0.68, BLACK, "Minus")):
        case.append(tube("post", 0.065, 0.14, (x, -0.62, 0.34), m, "Y", 14))
        anchor(n, x, -0.7, 0.34)
    case += [box("foot", (0.16, 0.9, 0.05), (s * 0.85, 0, 0.02), RUBBER) for s in (-1, 1)]
    join("Case", case)
    join("Knob", [tube("knob", 0.17, 0.12, (0.5, -0.62, 1.0), DARK, "Y", 24), box("tick", (0.03, 0.02, 0.12), (0.5, -0.685, 1.08), WHITE)], (0.5, -0.62, 1.0))
    anchor("Display", -0.45, -0.59, 1.0)


@model
def LightMeter():
    """Light meter with its sensor on an arm to the left"""
    head = along_x(tube("head", 0.17, 0.12, (0, 0, 0), BLACK, seg=22), tube("sensor", 0.13, 0.03, (0, 0, 0), WHITE, seg=22))
    head[0].location, head[1].location = (-0.8, 0, 0.62), (-0.87, 0, 0.62)
    join("Body", [box("body", (0.9, 0.3, 1.1), (0, 0, 0.56), mat("Paint", "334155"), 0.05), box("lcd", (0.76, 0.02, 0.34), (0, -0.155, 0.82), mat("Matte", "C7D3C0")), box("button", (0.16, 0.03, 0.1), (0, -0.155, 0.45), YELLOW),
                  pipe("arm", bend([(-0.44, 0, 0.3), (-0.62, 0, 0.3), (-0.62, 0, 0.62), (-0.76, 0, 0.62)], 0.1, 3), 0.03, STEEL, 8), *head])
    anchor("Display", 0, -0.17, 0.82)
    anchor("Sensor", -0.86, 0, 0.62)


# ---- from the power station to the home. Not to scale.
@model
def GridLand():
    """Ground, road and hills for the power line scene"""
    veld, green = mat("Matte", "B9B27A"), mat("Matte", "8FA765")
    join("Ground", [box("ground", (120, 70, 0.4), (0, 22, -0.21), veld), box("field", (9, 5, 0.02), (0.5, 9, 0), green), box("field", (5, 4, 0.02), (6.5, 6.5, 0), mat("Matte", "A79A58")), box("road", (120, 0.7, 0.02), (0, -2.9, 0), mat("Matte", "565B62")),
                    *[box("dash", (0.5, 0.05, 0.02), (-12 + i * 1.2, -2.9, 0.008), WHITE) for i in range(21)]])
    hills = []
    for x, y, r, h, c in ((-26, 44, 20, 2.9, "7F9A6A"), (4, 50, 24, 4.0, "879F72"), (32, 46, 18, 2.6, "7F9A6A"), (-8, 38, 13, 1.7, "93A877")):
        hills.append(lathe("hill", [(r * math.cos(a), h * math.sin(a)) for a in (0, 0.25, 0.5, 0.8, 1.1, math.pi / 2)], mat("Matte", c), at=(x, y, -0.2), seg=28))
    join("Hills", hills)
    trees = []
    for x, y in ((-3.2, 7.5), (-1.9, 9.8), (3.4, 5.6), (7.6, 3.4), (5.2, 9.2), (8.4, 0.8), (-7.6, 1.2)):
        trees += [tube("trunk", 0.05, 0.4, (x, y, 0.2), WOOD, seg=8), lathe("crown", [(0, 0.35), (0.3, 0.42), (0.38, 0.62), (0.22, 0.86), (0, 0.92)], mat("Matte", "5F7F45"), at=(x, y, 0), seg=10)]
    join("Trees", trees)


@model
def GridStation():
    """Coal power station with two cooling towers"""
    concrete, shade = mat("Matte", "C9C7C0"), mat("Matte", "9AA1A8")
    parts = []
    for i, (x, y) in enumerate(((-1.5, 0.5), (0.1, 0.9))):
        parts.append(lathe("tower", [(0.78, 0), (0.62, 0.7), (0.5, 1.4), (0.47, 1.75), (0.52, 2.15), (0.47, 2.15), (0.42, 1.75), (0.42, 1.2)], concrete, at=(x, y, 0), seg=26))
        anchor(f"Steam{i + 1}", x, y, 2.15)
    parts += [box("hall", (2.3, 0.8, 0.7), (0.1, -0.8, 0.35), shade), box("roof", (2.4, 0.9, 0.06), (0.1, -0.8, 0.73), WHITE), box("boiler", (0.8, 0.7, 1.35), (1.0, 0.1, 0.68), mat("Matte", "8895A3")), box("strip", (2.31, 0.81, 0.1), (0.1, -0.8, 0.5), SOUTH)]
    for i, x in enumerate((1.75, 2.1)):
        parts += [tube("stack", 0.13, 3.0, (x, 0.3, 1.5), concrete, seg=16, top=0.09), *[tube("ring", r, 0.13, (x, 0.3, z), RED, seg=16) for z, r in ((2.92, 0.097), (2.66, 0.101))]]
        anchor(f"Stack{i + 1}", x, 0.3, 3.02)
    parts += [lathe("coal", [(0, 0.45), (0.3, 0.3), (0.7, 0)], BLACK, at=(-1.7, -0.9, 0), seg=14, smooth=False)]
    join("Station", parts)
    join("Windows", [box("w", (0.13, 0.02, 0.12), (-0.88 + i * 0.22, -1.205, 0.25), mat("Glow", "FFE08A")) for i in range(10)])
    anchor("Out", 1.0, -1.1, 0.55)


@model
def GridTransformer():
    """Oil-cooled transformer. Low voltage on the left (Low) and high voltage on the right (High)."""
    grey = mat("Paint", "8A97A6")
    parts = [box("slab", (1.7, 1.2, 0.08), (0, 0, 0.04), mat("Matte", "BDBAB2")), box("tank", (1.0, 0.6, 0.75), (0, 0, 0.47), grey, 0.03)]
    parts += [box("fin", (0.05, 0.16, 0.56), (-0.42 + i * 0.12, s * 0.38, 0.46), IRON) for i in range(8) for s in (-1, 1)]
    parts += [along_x(tube("oil", 0.13, 0.7, (0, 0, 0), grey, seg=18))[0], tube("leg", 0.03, 0.26, (0.05, 0.1, 0.95), IRON, seg=8)]
    parts[-2].location = (0.05, 0.12, 1.14)
    join("Tank", parts)
    porcelain = mat("Paint", "8B4A2B")

    def bushing(x, y, height, rings):
        z = 0.84
        profile = [(0, z)] + [(r, z + height * (i + k) / rings) for i in range(rings) for k, r in ((0, 0.045), (0.35, 0.09), (0.65, 0.045))] + [(0.045, z + height), (0, z + height)]
        return [lathe("bushing", profile, porcelain, at=(x, y, 0), seg=12), tube("cap", 0.035, 0.1, (x, y, z + height + 0.03), BRASS, seg=8)]
    low = [o for y in (-0.18, 0, 0.18) for o in bushing(-0.36, y, 0.24, 2)]
    high = [o for y in (-0.2, 0, 0.2) for o in bushing(0.38, y, 0.6, 5)]
    join("LowSide", low), join("HighSide", high)
    anchor("Low", -0.36, 0, 1.16)
    for i, y in enumerate((-0.2, 0, 0.2)):
        anchor(f"High{i + 1}", 0.38, y, 1.52)
    anchor("Top", 0, 0, 1.9)


@model
def GridPylon():
    """Steel lattice pylon. The three lines hang at Line1 to Line3."""
    steel, h, parts = mat("Metal", "8D98A5"), 3.0, []

    def leg(z):
        return 0.42 - 0.3 * min(1, z / 2.1) if z < 2.1 else 0.12
    levels = [0, 0.55, 1.05, 1.5, 1.85, 2.15, 2.45, 2.75, h]
    for sx, sy in ((-1, -1), (-1, 1), (1, -1), (1, 1)):
        parts.append(pipe("leg", [(sx * leg(z), sy * leg(z), z) for z in (0, 1.05, 2.1, h)], 0.022, steel, 5))
    for a, b in zip(levels, levels[1:]):
        for s in (-1, 1):
            ra, rb = leg(a), leg(b)
            for flip in (-1, 1):
                parts += [pipe("x", [(flip * ra, s * ra, a), (-flip * rb, s * rb, b)], 0.011, steel, 4), pipe("y", [(s * ra, flip * ra, a), (s * rb, -flip * rb, b)], 0.011, steel, 4)]
    # The arms point across the line, along y.
    for i, (y, z) in enumerate(((-0.85, 2.2), (0.85, 2.2), (-0.62, 2.7))):
        s = 1 if y > 0 else -1
        parts += [pipe("arm", [(0, s * 0.1, z + 0.12), (0, y, z)], 0.018, steel, 5), pipe("arm", [(0.1, s * 0.12, z - 0.04), (0, y, z)], 0.015, steel, 5), pipe("arm", [(-0.1, s * 0.12, z - 0.04), (0, y, z)], 0.015, steel, 5)]
        parts.append(lathe("insulator", [(0, z)] + [(r, z - 0.03 - 0.05 * (k + e)) for k in range(4) for e, r in ((0, 0.02), (0.5, 0.055))] + [(0, z - 0.24)], mat("Paint", "5B3A29"), at=(0, y, 0), seg=10))
        anchor(f"Line{i + 1}", 0, y, z - 0.25)
    join("Tower", parts)


@model
def GridHouse():
    """A house. Make the part Windows glow."""
    walls, roof = mat("Matte", "EBD9B4"), mat("Matte", "A4452C")
    parts = [box("walls", (1.5, 1.1, 0.72), (0, 0, 0.36), walls), side_profile("roof", [(-0.9, 0.68), (0.9, 0.68), (0.14, 1.2), (-0.14, 1.2)], 1.36, roof, bevel=0.015), box("door", (0.24, 0.03, 0.46), (0.02, -0.555, 0.24), mat("Paint", "0F766E")), box("step", (0.4, 0.2, 0.05), (0.02, -0.64, 0.025), IVORY),
             tube("mast", 0.02, 0.4, (-0.6, 0.2, 1.05), STEEL, seg=8)]
    join("House", parts)
    frames = [box("f", (0.4, 0.02, 0.36), (x, -0.555, 0.4), WHITE) for x in (-0.44, 0.46)]
    join("Frames", frames)
    join("Windows", [box("w", (0.155, 0.02, 0.3), (x + d, -0.568, 0.4), mat("Glow", "FFE08A")) for x in (-0.44, 0.46) for d in (-0.09, 0.09)] + [box("w", (0.02, 0.3, 0.3), (-0.755, 0, 0.4), mat("Glow", "FFE08A"))])
    anchor("Supply", -0.6, 0.2, 1.24)
