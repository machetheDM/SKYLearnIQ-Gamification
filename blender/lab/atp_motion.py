"""Models that only the motion part of the ATP additions needs. See docs/lab-authoring.md.

The tower, the bakkie and the road are places and vehicles, so there 1 unit is 1 m. The field models stand on the bench,
where 1 unit is 10 cm. The machines are cut-open models, each with its own scale.
"""
import random

from shapes import *  # noqa: F401,F403
from lab.kit import *  # noqa: F401,F403
from lab.electricity import CARBON, ENAMEL, arc
from lab.mechanics import front_text

for name in [n for n in MODELS if not n.startswith("AtpMotion")]:      # importing a helper also registers its file's models
    del MODELS[name]

CONCRETE = mat("Matte", "B9BDBE")


def beam(a, b, r, m, seg=4):
    return pipe("beam", [a, b], r, m, seg)


# ---- the launch tower
@model
def AtpMotionTower():
    """Steel mast, 23 m high, with a carriage that moves up and down. The launcher at the end of the arm holds a ball
    whose lowest point is level with the carriage's own zero, 2,6 m to the right of the mast. Pull the part Arm back after a launch."""
    red, white, half, bay = mat("Paint", "D9392F"), mat("Paint", "F4F4F2"), 0.55, 1.15
    legs = [(-half, -half), (half, -half), (half, half), (-half, half)]
    parts = [box("foot", (2.6, 2.6, 0.4), (0, 0, 0.2), CONCRETE, 0.04)]
    for k in range(20):
        z0, z1, m = k * bay, (k + 1) * bay, red if (k // 4) % 2 == 0 else white
        for i in range(4):
            (ax, ay), (bx, by) = legs[i], legs[(i + 1) % 4]
            parts += [beam((ax, ay, z0), (ax, ay, z1), 0.055, m), beam((ax, ay, z1), (bx, by, z1), 0.03, m)]
            parts.append(beam((ax, ay, z0) if k % 2 else (bx, by, z0), (bx, by, z1) if k % 2 else (ax, ay, z1), 0.026, m))
    top = 20 * bay
    parts += [box("cap", (1.4, 1.4, 0.1), (0, 0, top + 0.05), DARK), tube("lamp", 0.13, 0.28, (0, 0, top + 0.24), mat("Glow", "E11D48"), seg=12)]
    join("Mast", parts)
    frame, plate = mat("Paint", "334155"), mat("Paint", "FACC15")
    deck = [box("sleeve", (1.5, 0.1, 0.9), (0, s * 0.72, 0.1), plate, 0.02) for s in (-1, 1)] + [box("sleeve", (0.1, 1.5, 0.9), (s * 0.72, 0, 0.1), plate, 0.02) for s in (-1, 1)]
    deck += [box("motor", (0.5, 0.5, 0.5), (-1.02, 0, 0.1), frame, 0.05), box("rail", (1.3, 0.5, 0.36), (1.2, 0, 0.1), frame, 0.03)]
    join("Carriage", deck, (0, 0, 0))
    arm, x = [box("boom", (1.75, 0.3, 0.2), (1.35, 0, 0.1), STEEL, 0.02)], 2.6
    arm += [lathe("ring", [(0.42, z), (0.5, z), (0.5, z + 0.1), (0.42, z + 0.1), (0.42, z)], frame, at=(x, 0, 0), seg=22) for z in (-0.3, 0.1, 0.75)]
    arm += [beam((x + 0.46 * math.cos(a), 0.46 * math.sin(a), -0.25), (x + 0.46 * math.cos(a), 0.46 * math.sin(a), 0.8), 0.035, frame, 6) for a in (math.pi / 4 + i * math.pi / 2 for i in range(4))]
    arm += [box("lamp", (0.14, 0.05, 0.14), (1.9, -0.17, 0.1), mat("Glow", "22C55E"))]
    join("Arm", arm, (0, 0, 0))
    anchor("Ball", x, 0, 0)


@model
def AtpMotionPad():
    """Soft landing mat, 2 m wide. The ground is at 0, and its top is at 0 too: the mat lies in a shallow box."""
    join("Pad", [box("mat", (2.3, 2.3, 0.06), (0, 0, 0.0), mat("Matte", "2563EB"), 0.02)] + [box("stripe", (2.31, 0.12, 0.062), (0, y, 0.001), WHITE) for y in (-0.75, 0.75)])


# ---- a bakkie on a gravel road
@model
def AtpMotionBakkie():
    """Single-cab bakkie, 5,1 m long, facing right, loaded with crates of oranges. The wheels stand on z = 0 and spin about y."""
    w, paint, dark = 1.75, mat("Paint", "F1F5F9"), DARK
    window = [(-0.12, 1.12), (0.98, 1.12), (0.58, 1.62), (-0.12, 1.62)]
    cab = side_profile("cab", [(-0.34, 0.5), (2.42, 0.5), (2.55, 0.72), (2.5, 0.98), (1.38, 1.1), (0.72, 1.74), (-0.22, 1.76), (-0.34, 1.6)], w, paint, [window])
    for v in cab.data.vertices:                     # the cab gets narrower towards the roof
        z = v.co.z + cab.location.z
        if z > 1.1:
            v.co.y *= 1 - 0.13 * min(1, (z - 1.1) / 0.66)
    tub = [box("side", (2.22, 0.07, 0.56), (-1.45, s * (w / 2 - 0.035), 0.84), paint, 0.015) for s in (-1, 1)] + [box("floor", (2.22, w - 0.08, 0.08), (-1.45, 0, 0.62), dark), box("tail", (0.07, w, 0.56), (-2.55, 0, 0.84), paint, 0.015), box("head", (0.06, w, 0.6), (-0.4, 0, 0.85), paint)]
    join("Body", [cab, *tub])
    trim = [side_profile("g", window, w - 0.28, GLASS, bevel=0.004), side_profile("screen", [(1.31, 1.14), (0.76, 1.68), (0.79, 1.7), (1.36, 1.13)], w - 0.42, mat("Matte", "31475C"), bevel=0.004)]
    trim += [tube("arch", 0.46, w + 0.012, (x, 0, 0.42), dark, "Y", 26) for x in (1.58, -1.55)]
    trim += [box("chassis", (4.6, 0.8, 0.16), (0, 0, 0.46), dark), box("bumper", (0.14, w, 0.2), (2.56, 0, 0.56), dark, 0.04), box("back", (0.12, w, 0.16), (-2.62, 0, 0.55), STEEL, 0.03), box("grille", (0.03, 0.9, 0.2), (2.545, 0, 0.8), dark), pipe("exhaust", [(-1.9, -0.55, 0.36), (-2.7, -0.55, 0.36)], 0.035, STEEL, 8)]
    for s in (-1, 1):
        trim += [box("lamp", (0.06, 0.32, 0.17), (2.52, s * 0.66, 0.82), LAMP, 0.02), box("tail", (0.05, 0.14, 0.3), (-2.59, s * 0.77, 0.86), mat("Glow", "D3261F")), box("mirror", (0.1, 0.18, 0.18), (1.0, s * 0.98, 1.2), dark, 0.03),
                 box("door", (0.012, 0.012, 0.58), (-0.2, s * (w / 2 + 0.002), 0.82), dark), box("door", (0.012, 0.012, 0.5), (1.02, s * (w / 2 + 0.002), 0.86), dark), box("handle", (0.16, 0.03, 0.035), (0.02, s * (w / 2 + 0.006), 0.99), STEEL), box("stripe", (1.95, 0.01, 0.06), (-1.45, s * (w / 2 + 0.003), 0.86), mat("Paint", "EA580C"))]
    trim += [from_bmesh("face", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=12, v_segments=8, radius=0.13), mat("Matte", "7A4B2E"), at=(0.25, 0.36, 1.36), smooth=True), box("chest", (0.3, 0.42, 0.34), (0.2, 0.36, 1.08), mat("Matte", "2563EB"), 0.06)]
    join("Trim", trim)
    rng, crates = random.Random(6), []
    for ix in range(4):
        for iy in range(3):
            x, y, z = -2.22 + ix * 0.52, -0.52 + iy * 0.52, 0.66
            for tier in range(2 if ix < 3 else 1):
                z0 = z + tier * 0.34
                crates += [box("side", (0.48, 0.02, 0.3), (x, y + s * 0.23, z0 + 0.15), mat("Matte", "C99A5B")) for s in (-1, 1)] + [box("side", (0.02, 0.46, 0.3), (x + s * 0.23, y, z0 + 0.15), mat("Matte", "B88845")) for s in (-1, 1)] + [box("fill", (0.44, 0.44, 0.22), (x, y, z0 + 0.12), mat("Matte", "F08A1D"))]
            if tier == (1 if ix < 3 else 0):
                crates += [from_bmesh("orange", lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=0.1), mat("Matte", rng.choice(("F9A11B", "F08A1D"))), at=(x + dx + rng.uniform(-0.02, 0.02), y + dy, z0 + 0.27), smooth=True) for dx in (-0.12, 0.1) for dy in (-0.12, 0.1)]
    join("Load", crates)
    n = 0
    for x in (1.58, -1.55):
        for s in (-1, 1):
            n += 1
            at = (x, s * (w / 2 - 0.08), 0.37)
            spokes = [box("n", (0.07, 0.275, 0.07), (x + math.cos(k * math.tau / 5) * 0.15, at[1], 0.37 + math.sin(k * math.tau / 5) * 0.15), DARK) for k in range(5)]
            join(f"Wheel{n}", [tube("t", 0.37, 0.24, at, RUBBER, "Y", 24), tube("h", 0.22, 0.26, at, STEEL, "Y", 16), *spokes], at)
    anchor("Dust", -1.75, -0.6, 0.1)
    anchor("Smoke", -2.72, -0.55, 0.36)


@model
def AtpMotionRoad():
    """60 m of gravel road through the veld, from x = 0 to 60, with its surface at 0. Put several end to end, and tilt them for a slope.
    The bakkie drives to the right on the left-hand side of the road, with its middle at y = 0."""
    veld, gravel, rut, rng = mat("Matte", "B7A95A"), mat("Matte", "C9A27A"), mat("Matte", "B48E68"), random.Random(11)
    join("Ground", [box("veld", (60.02, 84, 12), (30, 14, -6.03), veld)])
    road = [box("road", (60.02, 8.2, 0.1), (30, -1.9, -0.04), gravel)] + [box("rut", (60.02, 0.42, 0.012), (30, y, 0.012), rut) for y in (-0.75, 0.75, -4.6, -3.1)]
    road += [box("bank", (60.02, 0.5, 0.16), (30, y, 0.02), mat("Matte", "BC966F"), 0.05) for y in (2.4, -6.2)]
    road += [box("stone", (s, s * 0.8, s * 0.5), (rng.uniform(0.2, 59.8), rng.uniform(-5.8, 2.2), 0.02), mat("Matte", rng.choice(("A98560", "D8B790", "8F7355")))) for s in (rng.uniform(0.06, 0.16) for _ in range(150))]
    join("Road", road)
    things = [box("post", (0.12, 0.12, 1.3), (2.5 + i * 5, 5.2, 0.6), mat("Matte", "6E5A40")) for i in range(12)] + [pipe("wire", [(0, 5.2, z), (60, 5.2, z)], 0.014, STEEL, 4) for z in (0.45, 0.8, 1.15)]
    while len(things) < 90:
        x, y, k = rng.uniform(1, 59), rng.uniform(-14, 44), rng.random()
        if -7 < y < 6.5:
            continue
        if k < 0.66:
            things.append(tube("tuft", 0.22 + rng.random() * 0.25, 0.5, (x, y, 0.2), mat("Matte", rng.choice(("9A9147", "87923F", "CDBB6C"))), seg=6, top=0.03))
        elif k < 0.8:
            things.append(from_bmesh("rock", lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=rng.uniform(0.3, 0.8)), mat("Matte", rng.choice(("8D7B68", "9C8A74"))), at=(x, y, 0.1)))
        elif y > 9:
            h = rng.uniform(2.6, 4.2)
            things.append(tube("trunk", 0.12, h * 0.7, (x, y, h * 0.35), mat("Matte", "6B5138"), seg=6))
            for dx, r in ((0, 1.0), (0.9, 0.75), (-0.9, 0.75)):
                o = from_bmesh("leaf", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r * h * 0.36), mat("Matte", rng.choice(("6E8B3D", "5F7F38"))), at=(x + dx * h * 0.28, y, h * 0.8))
                o.data.transform(Matrix.Scale(0.45, 4, (0, 0, 1)))
                things.append(o)
    join("Things", things)


@model
def AtpMotionPole():
    """A road-side post with a yellow board, for the letter of a point"""
    join("Pole", [tube("post", 0.05, 1.7, (0, 0, 0.85), STEEL, seg=10), box("board", (0.95, 0.06, 0.95), (0, -0.03, 2.1), YELLOW, 0.03), box("rim", (1.05, 0.04, 1.05), (0, 0.0, 2.1), DARK, 0.03)])
    anchor("Letter", 0, -0.075, 2.1)


# ---- electric fields
@model
def AtpMotionDome():
    """Hollow metal sphere of radius 1, cut open at the front so that the learner sees that nothing is inside. Its middle is
    at (0, 0, 3.35), on an insulating stand."""
    shell, inside, cut, r, mid = mat("Metal", "C9CED6"), mat("Matte", "8E97A3"), mat("Paint", "E5484D"), 1.0, 3.35

    def half(bm):
        # The part behind y = -0.12, as an outer skin, an inner skin and a cut edge.
        seg, first = 40, math.asin(0.12)
        rings = []
        for radius in (r, r - 0.07):
            rows = []
            for i in range(13):
                a = -first + (math.pi / 2 + first) * i / 12
                rows.append([bm.verts.new((radius * math.cos(a) * math.cos(k * math.tau / seg), radius * math.sin(a), radius * math.cos(a) * math.sin(k * math.tau / seg))) for k in range(seg)] if i < 12 else [bm.verts.new((0, radius, 0))] * seg)
            rings.append(rows)
        for which, rows in enumerate(rings):
            for p, q in zip(rows, rows[1:]):
                for k in range(seg):
                    f = bm.faces.new(list(dict.fromkeys((p[k], p[(k + 1) % seg], q[(k + 1) % seg], q[k]))))
                    f.material_index, f.smooth = which, True
        for k in range(seg):
            f = bm.faces.new((rings[0][0][k], rings[0][0][(k + 1) % seg], rings[1][0][(k + 1) % seg], rings[1][0][k]))
            f.material_index = 2
    from_bmesh("Shell", half, shell, inside, cut, at=(0, 0, mid))
    join("Stand", [tube("rod", 0.08, mid - r - 0.05, (0, 0.2, (mid - r + 0.05) / 2), IVORY, seg=16), tube("foot", 0.62, 0.1, (0, 0.2, 0.05), DARK, seg=28), tube("cup", 0.2, 0.12, (0, 0.2, mid - r), DARK, seg=20)])


@model
def AtpMotionPage():
    """A drawing board with a sheet of paper, 10,4 by 6,6. The middle of the paper is at (0, 0, 3.35) and it faces the viewer."""
    wood, z = mat("Matte", "A9794A"), 3.35
    parts = [box("board", (11.0, 0.16, 7.1), (0, 0.12, z), wood, 0.04), box("ledge", (11.0, 0.5, 0.12), (0, -0.1, z - 3.5), wood, 0.02)] + [box("leg", (0.3, 0.6, 0.3), (x, 0.2, 0.0), wood, 0.03) for x in (-4.6, 4.6)]
    parts += [box("clip", (0.9, 0.1, 0.3), (x, 0.0, z + 3.36), DARK, 0.03) for x in (-3.6, 3.6)] + [pipe("ring", [(x - 0.25, -0.02, z + 3.45), (x - 0.12, -0.05, z + 3.72), (x + 0.12, -0.05, z + 3.72), (x + 0.25, -0.02, z + 3.45)], 0.03, STEEL, 6) for x in (-3.6, 3.6)]
    pencil = [tube("wood", 0.06, 1.7, (0, 0, 0), YELLOW, seg=6), tube("tip", 0.06, 0.2, (0, 0, 0.95), mat("Matte", "E7C79B"), seg=6, top=0.012), tube("end", 0.062, 0.14, (0, 0, -0.9), RED, seg=8)]
    for o in pencil:
        o.data.transform(Matrix.Translation(o.location))
        o.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
        o.location = (2.9, -0.2, z - 3.38)
    join("Board", parts + pencil)
    box("Paper", (10.4, 0.02, 6.6), (0, 0.03, z), mat("Flat", "FDFDF8"))


# ---- machines, cut open. The axle lies along x at the origin, and the floor is 2,3 below it. 0° is away from the viewer.
FLOOR = -2.3


def ring(name, r0, r1, depth, start, end, m, x, steps=14):
    """Part of a ring around the x axis, from one angle to another. 0 is at the back, 90 is up and 180 is towards the viewer."""
    o = arc(name, r0, r1, depth, start, end, m, steps=steps)
    o.data.transform(Matrix.Rotation(math.pi / 2, 4, "Z"))
    o.data.transform(Matrix.Translation((x, 0, 0)))
    return o


def cone_x(name, r0, r1, x0, x1, m, seg=20, y=0, z=0):
    o = tube(name, r0, x1 - x0, (0, 0, 0), m, seg=seg, top=r1)
    o.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    o.location = ((x0 + x1) / 2, y, z)
    return o


def rod_x(name, r, x0, x1, m, seg=20, y=0, z=0):
    return cone_x(name, r, r, x0, x1, m, seg, y, z)


@model
def AtpMotionCase():
    """The back half of a machine's housing, with a pole of a magnet at the top and at the bottom"""
    grey = mat("Paint", "64748B")
    join("Shell", [ring("s", 1.68, 1.78, 4.3, -90, 90, grey, -0.55, 22)] + [ring("rib", 1.76, 1.86, 0.1, -90, 90, grey, x, 22) for x in (-2.64, 1.54)])
    ends = [ring("rim", 1.4, 1.78, 0.08, 0, 360, STEEL, x, 36) for x in (-2.68, 1.58)] + [box("spoke", (0.08, 3.0, 0.2), (x, 0, 0), STEEL) for x in (-2.68, 1.58)] + [ring("bearing", 0.13, 0.34, 0.2, 0, 360, DARK, x, 20) for x in (-2.68, 1.58)]
    join("Ends", ends)
    ring("North", 1.14, 1.64, 2.5, 48, 132, mat("Paint", "DC2626"), 0, 14)
    ring("South", 1.14, 1.64, 2.5, 228, 312, mat("Paint", "2563EB"), 0, 14)
    join("Feet", [box("foot", (0.5, 2.2, 0.12), (x, 0, FLOOR + 0.06), DARK, 0.02) for x in (-2.2, 1.1)] + [box("leg", (0.3, 1.5, 0.62), (x, 0, FLOOR + 0.42), DARK, 0.02) for x in (-2.2, 1.1)])
    anchor("N", 0, -1.0, 1.42)
    anchor("S", 0, -1.0, -1.42)


@model
def AtpMotionCover():
    """The front half of the housing"""
    grey = mat("Paint", "64748B")
    join("Shell", [ring("s", 1.68, 1.78, 4.3, 90, 270, grey, -0.55, 22)] + [ring("rib", 1.76, 1.86, 0.1, 90, 270, grey, x, 22) for x in (-2.64, 1.54)])
    join("Slots", [box("slot", (0.12, 0.06, 0.9), (x, -1.77, 0), DARK, 0.02) for x in (-2.2, -1.95, -1.7, 0.75, 1.0, 1.25)])


@model
def AtpMotionCoil():
    """The coil that turns: many turns of enamelled wire on a light frame, 1,9 wide. It lies flat at rest. Side A (white sleeves) is towards the viewer."""
    w, l, loops = 0.92, 1.12, []
    for a, b in ((0, 0), (0.08, 0), (0.04, 0.07), (0, 0.14), (0.08, 0.14)):
        x, y, z = l + a - 0.04, w + a - 0.04, b - 0.07
        loops.append(pipe("loop", bend([(-x, -0.13, z), (-x, -y, z), (x, -y, z), (x, y, z), (-x, y, z), (-x, 0.13, z)], 0.14, 3), 0.042, ENAMEL, 7))
    loops += [pipe("tail", bend([(-l, s * 0.14, 0), (-l - 0.12, s * 0.17, 0), (-1.55, s * 0.17, 0)], 0.05, 3), 0.045, ENAMEL, 7) for s in (-1, 1)]
    join("Coil", loops)
    join("Frame", [box("web", (0.08, 1.7, 0.08), (x, 0, 0), IVORY) for x in (-0.62, 0.62)] + [ring("hub", 0.09, 0.17, 0.2, 0, 360, IVORY, x, 16) for x in (-0.62, 0.62)])
    for s, m, n in ((-1, WHITE, "SleeveA"), (1, BLACK, "SleeveB")):
        join(n, [box("tape", (0.24, 0.24, 0.24), (x, s * w, 0), m, 0.02) for x in (-0.8, 0.8)])


@model
def AtpMotionShaft():
    """The steel axle"""
    join("Shaft", [rod_x("a", 0.09, -2.95, 2.3, STEEL, 16), box("key", (0.5, 0.05, 0.05), (1.95, 0, 0.09), DARK)])


@model
def AtpMotionSplit():
    """Split-ring commutator: two halves of a copper ring. The gaps are at the top and bottom when the coil is flat."""
    copper = mat("Metal", "D08A4E")
    join("Rings", [ring("a", 0.2, 0.36, 0.62, 99, 261, copper, -1.9), ring("b", 0.2, 0.36, 0.62, -81, 81, copper, -1.9)])
    rod_x("Core", 0.205, -2.25, -1.55, mat("Matte", "E7D9B8"))


@model
def AtpMotionSlip():
    """Two whole slip rings, one for each end of the coil"""
    copper = mat("Metal", "D08A4E")
    join("Rings", [ring("a", 0.2, 0.36, 0.2, 0, 360, copper, x, 28) for x in (-1.72, -2.16)])
    rod_x("Core", 0.205, -2.32, -1.55, mat("Matte", "E7D9B8"))


@model
def AtpMotionBrush():
    """A carbon brush that a spring presses down on a ring from above. Its tip is on the ring, 0,36 above the axle. Turn it by 180 about x for one from below."""
    box("Carbon", (0.17, 0.26, 0.34), (0, 0, 0.53), CARBON, 0.01)
    coil = [(0.07 * math.cos(a), 0.07 * math.sin(a), 0.7 + 0.32 * a / (8 * math.tau)) for a in (i * math.tau / 10 for i in range(81))]
    join("Holder", [pipe("spring", coil, 0.014, STEEL, 5), box("cap", (0.24, 0.34, 0.08), (0, 0, 1.05), BRASS, 0.01), *[box("guide", (0.24, 0.03, 0.62), (0, y, 0.78), BRASS) for y in (0.155,)], tube("post", 0.05, 0.14, (0, 0, 1.15), BRASS, seg=12)])
    anchor("Post", 0, 0, 1.2)


@model
def AtpMotionTurbine():
    """Steam turbine: wheels with blades that get larger from left to right, in the open lower half of a casing, with a steam pipe"""
    blade, wheels = mat("Metal", "D5DBE3"), []
    for k, r in enumerate((0.85, 1.05, 1.3, 1.6)):
        x, n = 2.35 + k * 0.52, 16 + 2 * k
        wheels.append(rod_x("hub", r * 0.5, x - 0.12, x + 0.12, STEEL, 20))
        for i in range(n):
            o = box("blade", (0.26, 0.035, r * 0.52), (0, 0, 0), blade)
            o.data.transform(Matrix.Rotation(math.radians(28), 4, "Z"))
            o.data.transform(Matrix.Translation((x, 0, r * 0.74)))
            o.data.transform(Matrix.Rotation(i * math.tau / n, 4, "X"))
            wheels.append(o)
    wheels.append(rod_x("shaft", 0.13, 1.9, 4.35, STEEL, 14))
    join("Wheel", wheels)
    grey = mat("Paint", "64748B")
    shell = [ring("c", r + 0.06, r + 0.14, 0.52, -90, 0, grey, 2.35 + k * 0.52, 12) for k, r in enumerate((0.85, 1.05, 1.3, 1.6))]
    shell += [box("foot", (0.3, 1.6, 0.12), (4.2, 0.4, FLOOR + 0.06), DARK, 0.02), box("leg", (0.16, 0.5, 2.1), (4.32, 0.4, FLOOR + 1.1), DARK, 0.02), ring("bearing", 0.13, 0.32, 0.16, 0, 360, DARK, 4.32, 18)]
    shell.append(pipe("steam", bend([(2.1, 1.0, 2.15), (2.1, 1.0, 1.0), (2.1, 0.62, 0.72)], 0.3, 5), 0.2, mat("Metal", "C2410C"), 14))
    join("Casing", shell)
    anchor("Jet", 2.1, 0.5, 0.7)


@model
def AtpMotionEngine():
    """A car engine's block with its large pulley, behind the machine, and the belt to the small pulley on the axle"""
    x, y, z, big, small = 2.25, 2.7, 0.1, 1.05, 0.55
    block = [box("block", (2.6, 1.7, 2.2), (3.8, 3.0, FLOOR + 1.3), mat("Paint", "475569"), 0.08), box("sump", (2.3, 1.4, 0.4), (3.8, 3.0, FLOOR + 0.2), DARK, 0.05), box("head", (2.5, 1.3, 0.7), (3.8, 3.0, FLOOR + 2.75), mat("Paint", "94A3B8"), 0.06), box("cover", (2.3, 0.9, 0.3), (3.8, 3.0, FLOOR + 3.2), mat("Paint", "DC2626"), 0.08)]
    block += [pipe("exhaust", bend([(3.0 + k * 0.55, 2.3, FLOOR + 2.7), (3.0 + k * 0.55, 1.75, FLOOR + 2.6), (3.0 + k * 0.55, 1.65, FLOOR + 1.6)], 0.2, 3), 0.11, mat("Metal", "8B7566"), 8) for k in range(4)]
    join("Block", block)

    def pulley(name, r, py, pz):
        parts = [rod_x("rim", r, x - 0.13, x - 0.09, STEEL, 28, py, pz), rod_x("mid", r - 0.08, x - 0.1, x + 0.1, STEEL, 28, py, pz), rod_x("rim", r, x + 0.09, x + 0.13, STEEL, 28, py, pz), rod_x("nut", 0.12, x - 0.22, x, DARK, 6, py, pz)]
        parts += [rod_x("hole", r * 0.16, x - 0.137, x - 0.12, BLACK, 12, py + math.cos(a) * r * 0.55, pz + math.sin(a) * r * 0.55) for a in (i * math.tau / 4 for i in range(4))] + [rod_x("mark", 0.05, x - 0.14, x - 0.12, YELLOW, 8, py, pz + r * 0.84)]
        return join(name, parts, (0, py, pz))
    pulley("Small", small, 0, 0)
    pulley("Large", big, y, z)
    dx, dz = y, z
    d, base = math.hypot(dx, dz), math.atan2(dz, dx)
    lean, loop = math.acos((small - big) / d), []
    for (cy, cz, r, a0, a1) in ((0, 0, small, base + lean, base + math.tau - lean), (y, z, big, base - lean, base + lean)):
        loop += [(x, cy + (r - 0.03) * math.cos(a0 + (a1 - a0) * i / 14), cz + (r - 0.03) * math.sin(a0 + (a1 - a0) * i / 14)) for i in range(15)]
    pipe("Belt", loop + [loop[0]], 0.075, mat("Matte", "111827"), 6)


@model
def AtpMotionDrill():
    """The outside of a cordless drill: gearbox, handle with a trigger and a battery pack. The part Chuck turns with the bit."""
    body, dark = mat("Paint", "0F766E"), DARK
    profile = [(1.6, 1.55), (1.95, 1.2), (2.35, 0.72), (2.6, 0.6)]
    nose = [cone_x("gear", r0, r1, x0, x1, body, 28) for (x0, r0), (x1, r1) in zip(profile, profile[1:])]
    handle = side_profile("h", [(1.55, -1.0), (2.35, -0.55), (2.15, FLOOR + 0.62), (1.35, FLOOR + 0.62)], 0.72, body)
    join("Body", nose + [handle, box("trigger", (0.2, 0.3, 0.42), (2.35, 0, -1.02), mat("Paint", "111827"), 0.05)])
    join("Pack", [box("pack", (2.2, 1.15, 0.6), (1.5, 0, FLOOR + 0.31), dark, 0.06), box("band", (2.21, 1.16, 0.1), (1.5, 0, FLOOR + 0.5), YELLOW), lettering("v", "18 V", 0.32, (1.5, -0.585, FLOOR + 0.24), WHITE)])
    helix = [(3.3 + 1.05 * i / 48, 0.06 * math.cos(i * math.tau / 12), 0.06 * math.sin(i * math.tau / 12)) for i in range(49)]
    bit = [rod_x("core", 0.05, 3.2, 4.4, STEEL, 8), pipe("flute", helix, 0.035, STEEL, 5)]
    jaws = [rod_x("chuck", 0.42, 2.6, 3.05, dark), cone_x("nose", 0.42, 0.16, 3.05, 3.33, STEEL)] + [box("grip", (0.4, 0.06, 0.06), (2.83, 0.42 * math.cos(a), 0.42 * math.sin(a)), STEEL) for a in (i * math.tau / 8 for i in range(8))]
    join("Chuck", jaws + bit)
    join("Wood", [box("plank", (0.5, 1.8, 3.4), (4.45, 0, FLOOR + 1.7), WOOD, 0.02), box("base", (1.2, 1.9, 0.14), (4.5, 0, FLOOR + 0.07), mat("Matte", "8A5A33"), 0.02)])
    anchor("Plus", 0.36, 0.2, FLOOR + 0.4)
    anchor("Minus", 0.36, -0.3, FLOOR + 0.2)
    anchor("Hole", 4.18, 0, 0)


@model
def AtpMotionFan():
    """A car's cooling fan and the radiator that it cools. The part Blades turns."""
    blades = [rod_x("hub", 0.5, 2.15, 2.5, mat("Paint", "1F2937"), 24)]
    for i in range(7):
        o = box("blade", (0.05, 0.72, 1.35), (0, 0, 0), mat("Paint", "F8FAFC" if i else "FACC15"), 0.02)
        o.data.transform(Matrix.Rotation(math.radians(-52), 4, "Z"))
        o.data.transform(Matrix.Translation((2.32, 0, 1.12)))
        o.data.transform(Matrix.Rotation(i * math.tau / 7, 4, "X"))
        blades.append(o)
    join("Blades", blades)
    frame = [box("tank", (0.5, 3.9, 0.36), (3.55, 0, z), DARK, 0.05) for z in (FLOOR + 0.3, 1.85)] + [box("side", (0.3, 0.12, 3.8), (3.55, y, FLOOR + 2.1), DARK) for y in (-1.88, 1.88)] + [tube("cap", 0.2, 0.16, (3.55, -1.2, 2.1), STEEL, seg=16)]
    frame += [box("tube", (0.16, 0.08, 3.6), (3.55, -1.7 + i * 0.283, FLOOR + 2.1), mat("Metal", "9AA5B1")) for i in range(13)] + [box("fin", (0.12, 3.6, 0.025), (3.55, 0, FLOOR + 0.6 + i * 0.25), mat("Metal", "B8C1CB")) for i in range(14)]
    join("Radiator", frame)
    anchor("Air", 2.6, 0, 0)
