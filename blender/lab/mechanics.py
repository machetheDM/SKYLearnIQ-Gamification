"""Models for the mechanics experiments.

Bench models use the kit's scale: 1 unit is 10 cm. The street, the stairs and the mountain pass are places, not bench
apparatus, so in those models (Learner, Ball, BalconyStreet, Stairs, RaceClock, Truck, EscapeBed, PassRoad, Pass) 1 unit is 1 m.
"""
import random

import bpy

from .kit import *  # noqa: F403
from shapes import FONT

ALU, BRICK, SKIN = mat("Metal", "AEB6BF"), mat("Matte", "A5583A"), mat("Matte", "8D5B3E")
ORANGE, KERB = mat("Matte", "F28C28"), mat("Matte", "C3C7CA")


def across(o):
    """Lay an upright tube along x, keeping its middle in place."""
    o.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    return o


def solid(o):
    """Weld lettering into closed pieces. Loose faces could be turned inside out when the model is exported."""
    bm = bmesh.new()
    bm.from_mesh(o.data)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(o.data)
    bm.free()
    return o


def flat_text(text, size, at, m):
    """Lettering that lies on a surface and reads from the front."""
    c = bpy.data.curves.new("flat", "FONT")
    c.body, c.font, c.size, c.resolution_u, c.extrude = text, FONT, size, 1, 0.002
    c.align_x, c.align_y = "CENTER", "CENTER"
    return solid(to_mesh("flat", c, m, at=at))


def front_text(text, size, at, m, back=False):
    """Lettering on an upright face, lighter than kit's lettering() for long scales."""
    c = bpy.data.curves.new("front", "FONT")
    c.body, c.font, c.size, c.resolution_u, c.extrude = text, FONT, size, 1, 0.003
    c.align_x, c.align_y = "CENTER", "CENTER"
    return solid(to_mesh("front", c, m, at=at, turn=(math.pi / 2, 0, math.pi if back else 0)))


def limb(a, b, r0, r1, m, seg=12):
    """A tapered arm or leg between two points, round at both ends."""
    a, b = Vector(a), Vector(b)
    o = tube("limb", r0, (b - a).length, (0, 0, 0), m, seg=seg, top=r1)
    o.data.transform((b - a).to_track_quat("Z", "Y").to_matrix().to_4x4())
    o.location = (a + b) / 2
    for p in o.data.polygons:
        p.use_smooth = len(p.vertices) == 4
    ends = []
    for at, r in ((a, r0), (b, r1)):
        ends.append(from_bmesh("end", lambda bm, r=r: bmesh.ops.create_uvsphere(bm, u_segments=10, v_segments=6, radius=r), m, at=at, smooth=True))
    return [o, *ends]


def outline_face(points, y, m, name="face"):
    """A thin plate from (x, z) points, facing the viewer. It is closed, so that its normals point outwards."""
    def build(bm):
        a, b = ([bm.verts.new((x, y + d, z)) for x, z in points] for d in (0, 0.02))
        n, ends = len(points), [bm.faces.new(a), bm.faces.new(b)]
        for i in range(n):
            bm.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))
        bm.normal_update()
        bmesh.ops.triangulate(bm, faces=ends)
    return from_bmesh(name, build, m)


# ---- trolleys and light gates
@model
def TrolleyTrack():
    """Low-friction track, 1,08 m long, with buffers. Its running surface is 0,35 above the bench."""
    n, long = 54, 10.8
    parts = [box("bed", (long, 1.0, 0.13), (0, 0, 0.255), ALU, 0.01), box("web", (long, 0.5, 0.1), (0, 0, 0.16), ALU)]
    parts += [box("rail", (long, 0.05, 0.03), (0, y, 0.335), STEEL) for y in (-0.32, 0.32)]
    parts += [box("foot", (0.3, 1.3, 0.1), (x, 0, 0.06), DARK, 0.02) for x in (-4.6, 0, 4.6)]
    parts += [box("scale", (long, 0.012, 0.11), (0, -0.503, 0.258), IVORY)]
    parts += [box("m", (0.012, 0.006, 0.07 if i % 5 == 0 else 0.035), (-5.4 + i * 0.2, -0.511, 0.312 - (0.035 if i % 5 == 0 else 0.0175)), DARK) for i in range(n + 1)]
    join("Track", parts)
    ends = []
    for s in (-1, 1):
        ends += [box("stop", (0.12, 0.9, 0.62), (s * 5.36, 0, 0.62), DARK, 0.02), across(tube("pad", 0.12, 0.12, (s * 5.25, 0, 0.72), RED))]
    join("Buffers", ends)


@model
def Trolley():
    """Dynamics trolley, 17 cm long, facing right. Its wheels stand on z = 0. Show only the parts the experiment uses."""
    paint = BLUE
    join("Body", [box("deck", (1.7, 0.78, 0.2), (0, 0, 0.28), paint, 0.04), box("nose", (0.08, 0.6, 0.3), (0.81, 0, 0.36), paint, 0.02), box("tail", (0.08, 0.6, 0.3), (-0.81, 0, 0.36), paint, 0.02)])
    join("Trim", [box("tray", (1.3, 0.6, 0.02), (0, 0, 0.386), DARK), *[box("axle", (0.06, 0.84, 0.05), (x, 0, 0.13), STEEL) for x in (-0.55, 0.55)],
                  *[tube("pin", 0.02, 0.62, (x, 0, 0.68), STEEL, seg=8) for x in (-0.36, 0.36)]])
    for name, x in (("WheelsBack", -0.55), ("WheelsFront", 0.55)):
        ws = []
        for y in (-0.36, 0.36):
            ws += [tube("tyre", 0.13, 0.07, (x, y, 0.13), RUBBER, "Y", 20), tube("hub", 0.08, 0.08, (x, y, 0.13), STEEL, "Y", 14)]
            ws += [box("spoke", (0.03, 0.085, 0.13), (x, y, 0.13), DARK)]
        join(name, ws, (x, 0, 0.13))
    # The card is 10 cm wide. Its middle is over the middle of the trolley.
    join("Card", [box("card", (1.0, 0.02, 0.5), (0, 0, 1.2), ORANGE), front_text("10 cm", 0.24, (0, -0.013, 1.2), DARK), front_text("10 cm", 0.24, (0, 0.013, 1.2), DARK, back=True)])
    for n, y in ((1, -0.24), (2, 0.24)):
        join(f"Mass{n}", [box("m", (0.52, 0.24, 0.26), (0, y, 0.53), STEEL, 0.02), front_text("250 g", 0.15, (0, y - 0.123, 0.53), DARK), front_text("250 g", 0.15, (0, y + 0.123, 0.53), DARK, back=True)])
    join("Magnet", [across(tube("mag", 0.09, 0.08, (0.89, y, 0.4), RED, seg=16)) for y in (-0.18, 0.18)])
    join("Velcro", [box("pad", (0.1, 0.5, 0.26), (0.9, 0, 0.38), mat("Matte", "6B7280"), 0.02)])
    coil = [(0.85 + 0.5 * i / 72, 0.1 * math.cos(i * math.tau / 12), 0.4 + 0.1 * math.sin(i * math.tau / 12)) for i in range(73)]
    s = pipe("spring", coil, 0.016, STEEL, 6)
    join("Spring", [s, across(tube("cap", 0.13, 0.03, (1.35, 0, 0.4), DARK, seg=16))], (0.85, 0, 0.4))


@model
def LightGate():
    """Light gate that stands over the TrolleyTrack. The beam runs across the track at Beam. Make Light glow when it is cut."""
    parts = [box("post", (0.16, 0.12, 2.1), (0, y, 1.05), BLACK, 0.02) for y in (-0.68, 0.68)] + [box("top", (0.16, 1.48, 0.14), (0, 0, 2.12), BLACK, 0.02)]
    parts += [box("foot", (0.6, 0.24, 0.07), (0, y, 0.035), DARK, 0.02) for y in (-0.72, 0.72)] + [box("eye", (0.24, 0.08, 0.24), (0, y, 1.55), DARK, 0.02) for y in (-0.6, 0.6)]
    join("Frame", parts)
    ball("Light", 0.075, (0, -0.75, 2.12), mat("Glow", "7F1D1D"))
    anchor("Beam", 0, 0, 1.55)
    anchor("Plug", 0, -0.86, 0.06)
    anchor("Top", 0, 0, 2.2)


@model
def GateTimer():
    """Electronic timer with a display for each light gate"""
    join("Case", [box("case", (3.3, 0.9, 0.86), (0, 0, 0.45), mat("Paint", "334155"), 0.05), box("face", (3.16, 0.02, 0.74), (0, -0.455, 0.45), IVORY),
                  *[box("lcd", (1.36, 0.02, 0.36), (x, -0.47, 0.37), BLACK) for x in (-0.76, 0.76)], front_text("GATE 1", 0.18, (-0.76, -0.47, 0.68), DARK), front_text("GATE 2", 0.18, (0.76, -0.47, 0.68), DARK)])
    anchor("Display1", -0.76, -0.485, 0.37)
    anchor("Display2", 0.76, -0.485, 0.37)
    anchor("Plug1", -1.66, 0.1, 0.4)
    anchor("Plug2", 1.66, 0.1, 0.4)


# ---- Newton's cradle
@model
def CradleFrame():
    """Frame of a large Newton's cradle. The balls hang from z = 2,75."""
    parts = [box("base", (3.6, 1.9, 0.16), (0, 0, 0.08), mat("Paint", "4A2C17"), 0.04)]
    for y in (-0.72, 0.72):
        parts.append(pipe("rail", bend([(-1.55, y, 0.1), (-1.55, y, 2.75), (1.55, y, 2.75), (1.55, y, 0.1)], 0.2), 0.05, STEEL))
        parts += [tube("eye", 0.03, 0.08, (-0.8 + i * 0.4, y, 2.72), BRASS, seg=8) for i in range(5)]
    join("Frame", parts)


@model
def CradleBall():
    """One steel ball on two threads. Its origin is the point it swings about; the ball hangs 2 units (20 cm) below."""
    shine = from_bmesh("ball", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=28, v_segments=16, radius=0.2), STEEL, at=(0, 0, -2), smooth=True)
    join("Ball", [shine, tube("lug", 0.035, 0.05, (0, 0, -1.79), BRASS, seg=10), *[pipe("thread", [(0, 0, -1.78), (0, y, -0.02)], 0.009, mat("Matte", "E5E7EB"), 5) for y in (-0.72, 0.72)]], (0, 0, 0))
    join("Putty", [ball("putty", 0.1, (0.2, 0, -2), mat("Matte", "E879A6"))], (0, 0, 0))


# ---- free fall
@model
def TickerStand():
    """Tall stand with a ticker-timer. The paper tape runs straight down through the timer at Strike."""
    top = 9.7
    parts = [box("base", (2.2, 1.7, 0.14), (0.3, 0.3, 0.07), DARK, 0.03), tube("rod", 0.055, 10.7, (0.55, 0.85, 5.4), STEEL, seg=14)]
    parts += [box("boss", (0.22, 0.24, 0.24), (0.55, 0.85, top), DARK, 0.03), tube("arm", 0.035, 0.7, (0.55, 0.5, top), STEEL, "Y", 10)]
    parts += [box("boss", (0.2, 0.22, 0.2), (0.55, 0.85, 10.5), DARK, 0.03), tube("arm", 0.03, 0.8, (0.55, 0.46, 10.5), STEEL, "Y", 10), across(tube("roller", 0.15, 0.32, (0, 0.09, 10.5), IVORY, seg=20)),
              across(tube("axle", 0.03, 0.75, (0.2, 0.09, 10.5), STEEL, seg=8))]
    join("Stand", parts)
    join("Timer", [box("board", (1.5, 0.06, 0.9), (0.25, 0.13, top), WOOD, 0.02), across(tube("coil", 0.17, 0.42, (0.72, -0.08, top), COPPER, seg=18)), *[across(tube("cheek", 0.21, 0.04, (x, -0.08, top), BLACK, seg=18)) for x in (0.5, 0.94)],
                   box("guide", (0.3, 0.05, 0.05), (0, -0.02, top + 0.3), STEEL), box("guide", (0.3, 0.05, 0.05), (0, -0.02, top - 0.3), STEEL), box("anvil", (0.24, 0.12, 0.16), (0, 0.06, top), STEEL)]
         + terminal(0.72, 0.1, top + 0.44, RED, "Red") + terminal(0.92, 0.1, top + 0.44, BLACK, "Black"))
    join("Arm", [box("strip", (0.52, 0.03, 0.05), (0.24, -0.16, top), STEEL), tube("pin", 0.035, 0.07, (0, -0.13, top), DARK, "Y", 10)], (0.5, -0.16, top))
    join("Clip", [box("jaw", (0.12, 0.05, 0.3), (0, -0.07, 10.12), RED, 0.01), box("jaw", (0.12, 0.05, 0.3), (0, 0.03, 10.12), RED, 0.01)], (0, 0, 10.12))
    anchor("Strike", 0, -0.06, top)
    anchor("Roller", 0, 0.09, 10.5)


@model
def DropMass():
    """Mass piece with a hook. Scale it for a different mass. The tape is fixed at Hook."""
    lathe("Body", [(0, 0), (0.3, 0), (0.32, 0.03), (0.32, 0.6), (0.28, 0.66), (0.1, 0.68), (0.06, 0.74), (0, 0.74)], BRASS, seg=28, smooth=False)
    pipe("Hook", [(0, 0, 0.72), (0, 0, 0.8), (0.07, 0, 0.87), (0, 0, 0.94), (-0.07, 0, 0.87)], 0.018, STEEL, 8)
    anchor("Hook", 0, 0, 0.94)


@model
def FoamTray():
    """Soft landing for falling masses"""
    wall = mat("Matte", "7C5A36")
    join("Tray", [box("floor", (1.9, 1.7, 0.08), (0, 0, 0.04), wall), *[box("side", (1.9, 0.08, 0.6), (0, s * 0.81, 0.3), wall) for s in (-1, 1)], *[box("side", (0.08, 1.7, 0.6), (s * 0.91, 0, 0.3), wall) for s in (-1, 1)]])
    box("Foam", (1.72, 1.52, 0.62), (0, 0, 0.36), mat("Matte", "38BDF8"), 0.05)


@model
def MetreRule():
    """Wooden metre rule lying flat. The zero mark is at the origin and the scale runs right to 10 units. It is read from above."""
    parts = [box("wood", (10.3, 0.34, 0.06), (5, 0, 0.03), mat("Matte", "E3C083"), 0.005)]
    parts += [box("m", (0.014, 0.17 if i % 10 == 0 else 0.13 if i % 5 == 0 else 0.08, 0.004), (i * 0.1, 0.17 - (0.085 if i % 10 == 0 else 0.065 if i % 5 == 0 else 0.04), 0.062), DARK) for i in range(101)]
    parts += [flat_text(str(i * 10), 0.17, (i, -0.08, 0.064), DARK) for i in range(11)]
    join("Rule", parts)


@model
def TapeReader():
    """A clear cursor that slides along the tape. The red line is the place it reads."""
    join("Frame", [box("bar", (0.5, 0.06, 0.05), (0, y, 0.12), DARK, 0.01) for y in (-0.52, 0.42)] + [box("side", (0.05, 0.94, 0.05), (x, -0.05, 0.12), DARK, 0.01) for x in (-0.24, 0.24)] + [tube("knob", 0.09, 0.12, (0, -0.6, 0.14), RED, seg=16)])
    box("Line", (0.016, 0.9, 0.01), (0, -0.05, 0.1), RED)


# ---- the rough incline
@model
def InclineBase():
    """Base on two trestles, 1,2 above the bench, so stand it at that height. The InclineBoard turns about the Hinge."""
    parts = [box("base", (9.6, 2.0, 0.14), (4.5, 0, 0.07), WOOD, 0.02), across(tube("hinge", 0.09, 1.7, (0, 0, 0.3), STEEL))]
    parts[1].data.transform(Matrix.Rotation(math.pi / 2, 4, "Z"))
    parts += [box("lug", (0.24, 0.16, 0.3), (0, y, 0.24), STEEL) for y in (-0.92, 0.92)]
    disc = [(0, 0.3)] + [(2.5 * math.cos(math.radians(a)), 0.3 + 2.5 * math.sin(math.radians(a))) for a in range(0, 46, 5)]
    parts.append(outline_face(disc, 1.05, IVORY))
    for a in range(0, 46, 5):
        r = math.radians(a)
        m = box("m", (0.3 if a % 10 == 0 else 0.18, 0.012, 0.022), (0, 0, 0), DARK)
        m.data.transform(Matrix.Rotation(-r, 4, "Y"))
        m.location = (2.32 * math.cos(r), 1.04, 0.3 + 2.32 * math.sin(r))
        parts.append(m)
        if a % 10 == 0 and a:
            parts.append(front_text(str(a) + "°", 0.24, (1.95 * math.cos(r), 1.04, 0.3 + 1.95 * math.sin(r)), DARK))
    parts += [box("trestle", (0.35, 1.7, 1.1), (x, 0, -0.55), mat("Matte", "8A6238"), 0.02) for x in (0.9, 8.1)] + [box("foot", (0.8, 1.9, 0.12), (x, 0, -1.14), DARK, 0.02) for x in (0.9, 8.1)]
    join("Base", parts)
    anchor("Hinge", 0, 0, 0.3)


@model
def InclineBoard():
    """Rough board, hinged at the origin and running right. Its top surface is at 0,1. It carries the winch and the speed sensor."""
    parts = [box("board", (9.2, 1.7, 0.2), (4.6, 0, 0), WOOD, 0.01), box("rough", (8.9, 1.5, 0.012), (4.6, 0, 0.104), mat("Matte", "9A7B52"))]
    parts += [box("m", (0.02, 0.012, 0.16 if i % 5 == 0 else 0.09), (0.9 + i * 0.2, -0.856, 0.02), DARK) for i in range(36)]
    rng = random.Random(3)
    parts += [box("grit", (0.05 + rng.random() * 0.05, 0.03, 0.008), (0.4 + rng.random() * 8.3, rng.random() * 1.4 - 0.7, 0.113), mat("Matte", "7D6240")) for _ in range(90)]
    join("Board", parts)
    join("Winch", [box("case", (0.6, 0.7, 0.55), (8.85, 0.42, 0.4), mat("Paint", "334155"), 0.05), tube("axle", 0.05, 0.6, (8.85, 0, 0.45), STEEL, "Y", 12)])
    join("Drum", [tube("drum", 0.16, 0.24, (8.85, 0, 0.45), YELLOW, "Y", 20), *[tube("rim", 0.22, 0.04, (8.85, y, 0.45), YELLOW, "Y", 20) for y in (-0.13, 0.13)], box("tick", (0.36, 0.3, 0.05), (8.85, 0, 0.45), DARK)], (8.85, 0, 0.45))
    join("Sensor", [box("case", (0.3, 0.7, 0.6), (0.2, 0, 0.42), GREEN, 0.05), across(tube("eye", 0.17, 0.05, (0.37, 0, 0.44), DARK))])
    anchor("Pull", 8.85, 0, 0.61)
    anchor("Top", 9.2, 0, 0)


@model
def Jack():
    """Holds up the incline. Stretch the part Post upwards: its height is 1."""
    join("Foot", [box("foot", (0.7, 1.5, 0.12), (0, 0, 0.06), DARK, 0.02), tube("sleeve", 0.14, 0.5, (0, 0, 0.3), STEEL, seg=18)])
    join("Post", [tube("post", 0.085, 1, (0, 0, 0.5), ALU, seg=16)], (0, 0, 0))
    join("Head", [box("head", (0.5, 1.4, 0.1), (0, 0, -0.05), DARK, 0.02)], (0, 0, 0))


@model
def SlideBlock():
    """2 kg block: wood with a steel slab on top, and a hook facing right"""
    join("Block", [box("wood", (1.2, 0.8, 0.42), (0, 0, 0.21), mat("Matte", "D9A866"), 0.02)])
    join("Load", [box("steel", (0.96, 0.7, 0.3), (0, 0, 0.57), STEEL, 0.02), front_text("2 kg", 0.27, (0, -0.353, 0.57), DARK), box("strap", (0.1, 0.82, 0.01), (0.36, 0, 0.725), DARK), box("strap", (0.1, 0.82, 0.01), (-0.36, 0, 0.725), DARK)])
    pipe("Hook", [(0.6, 0, 0.5), (0.72, 0, 0.5), (0.78, 0, 0.56), (0.72, 0, 0.62)], 0.022, STEEL, 8)
    anchor("Hook", 0.76, 0, 0.51)


# ---- places, where 1 unit is 1 m
@model
def Learner():
    """A learner in sports kit, 1,66 m tall, facing right. Every joint is a part, so code can pose the figure."""
    shirt, shorts, shoe, hair = mat("Matte", "FACC15"), mat("Matte", "1E3A8A"), mat("Matte", "F4F4EE"), mat("Matte", "1B1512")
    torso = [box("chest", (0.22, 0.36, 0.36), (0, 0, 1.2), shirt, 0.08), box("waist", (0.2, 0.31, 0.2), (0, 0, 0.99), shirt, 0.06), box("hips", (0.21, 0.32, 0.16), (0, 0, 0.88), shorts, 0.06),
             tube("neck", 0.05, 0.12, (0.01, 0, 1.41), SKIN, seg=12), front_text("12", 0.16, (0, -0.187, 1.2), shorts)]
    torso[-1].hide_render = False
    head = ball("head", 0.115, (0.02, 0, 1.545), SKIN)
    head.data.transform(Matrix.Scale(1.12, 4, (0, 0, 1)))
    cap = ball("hair", 0.121, (0.005, 0, 1.57), hair)
    cap.data.transform(Matrix.Scale(1.05, 4, (0, 0, 1)))
    bm = bmesh.new()
    bm.from_mesh(cap.data)
    bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0.03, 0, 0.01), plane_no=(0.55, 0, -0.8), clear_outer=True)
    bm.to_mesh(cap.data)
    bm.free()
    face = [ball("nose", 0.018, (0.135, 0, 1.54), SKIN), *[ball("eye", 0.013, (0.115, s * 0.042, 1.565), hair) for s in (-1, 1)], *[ball("ear", 0.026, (0.01, s * 0.115, 1.545), SKIN) for s in (-1, 1)]]
    join("Torso", [*torso, head, cap, *face], (0, 0, 0.86))
    for side, s in (("L", 1), ("R", -1)):
        y = s * 0.085
        join("Thigh" + side, [*limb((0, y, 0.86), (0, y, 0.47), 0.082, 0.056, SKIN), *limb((0, y, 0.87), (0, y, 0.62), 0.094, 0.088, shorts)], (0, y, 0.86))
        join("Shin" + side, [*limb((0, y, 0.47), (0, y, 0.08), 0.055, 0.037, SKIN), tube("sock", 0.046, 0.1, (0, y, 0.12), shoe, seg=12)], (0, y, 0.47))
        join("Foot" + side, [box("shoe", (0.25, 0.09, 0.075), (0.05, y, 0.05), shoe, 0.03), box("sole", (0.26, 0.092, 0.025), (0.05, y, 0.0125), BLUE, 0.01)], (0, y, 0.08))
        y = s * 0.225
        join("Arm" + side, [*limb((0, y, 1.33), (0, y, 1.08), 0.05, 0.036, SKIN), *limb((0, y, 1.335), (0, y, 1.2), 0.066, 0.06, shirt)], (0, y, 1.33))
        join("Hand" + side, [*limb((0, y, 1.08), (0, y, 0.85), 0.036, 0.028, SKIN), ball("hand", 0.043, (0, y, 0.82), SKIN)], (0, y, 1.08))
    anchor("Hip", 0, 0, 0.86)


@model
def Ball():
    """Tennis ball, drawn larger than life (0,36 m across) so that it can be seen from far away. Its middle is the origin."""
    b = from_bmesh("ball", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=20, v_segments=12, radius=0.18), mat("Matte", "C6F135"), smooth=True)
    seam = [(0.183 * math.cos(t) * math.cos(0.9 * math.cos(2 * t) * 0.6), 0.183 * math.sin(t) * math.cos(0.9 * math.cos(2 * t) * 0.6), 0.183 * math.sin(0.9 * math.cos(2 * t) * 0.6)) for t in [i * math.tau / 40 for i in range(41)]]
    join("Ball", [b, pipe("seam", seam, 0.008, WHITE, 5)], (0, 0, 0))


def tree(x, y, h, m=None):
    leaves = m or mat("Matte", "4E7F3A")
    trunk = pipe("trunk", [(x, y, 0), (x + 0.1, y, h * 0.35), (x, y, h * 0.6)], 0.13, mat("Matte", "6B4A2F"), 8)
    top = [from_bmesh("leaf", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=r), leaves, at=(x + dx, y + dy, h * k)) for dx, dy, k, r in ((0, 0, 0.8, h * 0.24), (h * 0.18, 0.1, 0.66, h * 0.17), (-h * 0.2, 0, 0.68, h * 0.18))]
    return [trunk, *top]


@model
def BalconyStreet():
    """Room: a block of flats with a balcony, a spaza shop and the pavement. The ball falls at x = 0."""
    sky, wall, pane = mat("Flat", "BFE0F5"), mat("Matte", "B4633F"), mat("Matte", "3B5A73")
    join("Ground", [box("pave", (60, 9, 0.2), (0, -1, -0.1), mat("Matte", "BFC3C4")), box("grass", (90, 40, 0.2), (0, 20, -0.12), mat("Matte", "8FA85C")), box("road", (90, 8, 0.2), (0, -9.5, -0.14), mat("Matte", "4B5057")), box("kerb", (90, 0.2, 0.16), (0, -5.5, -0.04), KERB)]
         + [box("slab", (0.03, 9, 0.01), (x, -1, 0.002), mat("Matte", "A5A9AB")) for x in range(-14, 15)] + [box("slab", (60, 0.03, 0.01), (0, y, 0.002), mat("Matte", "A5A9AB")) for y in (-4, -2, 0, 2)])
    box("Sky", (260, 0.1, 160), (0, 60, 40), sky)
    x0 = -1.75      # the end wall of the flats; the balcony reaches out from it
    flats = [box("wall", (10, 6, 11), (x0 - 5, 1.2, 5.5), wall), box("roof", (10.6, 6.6, 0.35), (x0 - 5, 1.2, 11.15), mat("Matte", "6B7280")), box("plinth", (10.04, 6.04, 0.6), (x0 - 5, 1.2, 0.3), mat("Matte", "7A3F28"))]
    for floor in range(3):
        z = floor * 3.65 + 1.9
        flats += [box("band", (10.03, 6.03, 0.12), (x0 - 5, 1.2, z + 1.72), IVORY)] if floor < 2 else []
        for x in (-7.6, -4.6):
            flats += [box("frame", (1.5, 0.08, 1.4), (x, -1.82, z), WHITE), box("pane", (1.3, 0.1, 1.2), (x, -1.83, z), pane), box("bar", (0.07, 0.12, 1.2), (x, -1.84, z), WHITE)]
    join("Flats", flats)
    # The balcony floor is at 4,9 m. A learner's hands release the ball 1,1 m higher, at 6 m.
    bal = [box("floor", (1.4, 3, 0.2), (x0 + 0.7, 0, 4.8), KERB, 0.02), box("door", (0.06, 1.2, 2.2), (x0 + 0.02, 0, 6.0), pane), box("rail", (0.05, 3, 0.06), (x0 + 1.36, 0, 5.85), STEEL)]
    bal += [box("rail", (1.36, 0.05, 0.06), (x0 + 0.7, y, 5.85), STEEL) for y in (-1.47, 1.47)]
    bal += [box("bar", (0.03, 0.03, 0.95), (x0 + 1.36, -1.47 + i * 0.21, 5.38), STEEL) for i in range(15)] + [box("bar", (0.03, 0.03, 0.95), (x0 + 0.1 + i * 0.21, y, 5.38), STEEL) for y in (-1.47, 1.47) for i in range(6)]
    join("Balcony", bal)
    shop = [box("shop", (3.6, 2.6, 2.6), (5.4, 6, 1.3), mat("Matte", "E9B949")), box("roof", (4.0, 3.2, 0.12), (5.4, 5.8, 2.7), mat("Metal", "9AA5AE")), box("hatch", (1.8, 0.1, 0.95), (5.1, 4.68, 1.45), DARK), box("counter", (2.0, 0.4, 0.08), (5.1, 4.55, 0.95), WOOD), box("door", (0.7, 0.06, 1.9), (6.6, 4.68, 0.95), mat("Matte", "9A3412")), box("board", (2.4, 0.08, 0.5), (5.2, 4.66, 2.28), RED), front_text("SPAZA SHOP", 0.42, (5.2, 4.61, 2.28), WHITE)]
    join("Shop", shop)
    join("Trees", [*tree(9.5, 8, 5), *tree(2.2, 12, 6), *tree(14, 11, 6.5)])
    join("Hills", [outline_face([(-60, -4), (-60, 5), (-34, 9), (-22, 6), (-8, 8), (4, 13), (16, 13.4), (22, 9), (34, 7), (48, 10), (70, 6), (70, -4)], 58, mat("Flat", "9DBBA6"))])


@model
def Stairs():
    """Room: 18 outdoor school steps, each 0,17 m high and 0,28 m deep. The first riser is at x = -2,6."""
    tread, riser, wall = mat("Matte", "D6D3CB"), mat("Matte", "A9A59B"), mat("Matte", "E8DCC0")
    x0, n, up, go = -2.6, 18, 0.17, 0.28
    box("Ground", (60, 14, 0.2), (0, 0, -0.1), mat("Matte", "B9AFA0"))
    steps = [box("s", (go, 2.0, up * (i + 1)), (x0 + go * (i + 0.5), 0, up * (i + 1) / 2), riser) for i in range(n)]
    steps += [box("t", (go + 0.02, 2.02, 0.03), (x0 + go * (i + 0.5) - 0.01, 0, up * (i + 1) - 0.014), tread) for i in range(n)]
    steps += [box("edge", (0.045, 2.03, 0.032), (x0 + go * i, 0, up * (i + 1) - 0.013), YELLOW if i in (0, n - 1) else tread) for i in range(n)]
    top = x0 + go * n
    steps += [box("landing", (8, 2.0, up * n), (top + 4, 0, up * n / 2), riser), box("floor", (8, 2.02, 0.03), (top + 4, 0, up * n - 0.014), tread)]
    join("Steps", steps)
    rails = []
    for y in (0.95,):
        rails.append(pipe("rail", bend([(x0 - 0.5, y, 0), (x0 - 0.5, y, 0.95), (x0, y, 1.0), (top, y, up * n + 0.95), (top + 7, y, up * n + 0.95)], 0.1), 0.03, BLUE, 8))
        rails += [tube("post", 0.02, 0.92, (x0 + go * i, y, up * i + 0.5), BLUE, seg=6) for i in range(1, n + 1, 3)] + [tube("post", 0.02, 0.95, (top + 1.4 * i, y, up * n + 0.47), BLUE, seg=6) for i in range(1, 5)]
    join("Rail", rails)
    back = [box("wall", (40, 0.2, 14), (0, 1.6, 7), wall), box("band", (40, 0.03, 0.5), (0, 1.48, 0.25), mat("Matte", "A5583A"))]
    for x in (-8.5, 4.6, 8.4):
        back += [box("frame", (2.2, 0.06, 1.5), (x, 1.48, 5.6), WHITE), box("pane", (2.0, 0.07, 1.3), (x, 1.47, 5.6), mat("Matte", "557A94")), box("bar", (0.07, 0.09, 1.3), (x, 1.46, 5.6), WHITE)]
    join("Wall", back)


@model
def RaceClock():
    """Large digital timer on a wall. Its middle is the origin."""
    join("Case", [box("case", (1.75, 0.14, 0.72), (0, 0, 0), YELLOW, 0.04), box("face", (1.6, 0.03, 0.56), (0, -0.07, 0), BLACK), tube("button", 0.05, 0.05, (0.62, 0, 0.38), RED, seg=12)])
    anchor("Display", 0, -0.095, 0)


@model
def Truck():
    """Loaded three-axle tipper truck, 8,4 m long, facing right. Its wheels stand on z = 0. Wheel parts spin."""
    red, steel, load = mat("Paint", "D9392F"), mat("Matte", "3A424C"), mat("Matte", "C08A4E")
    w = 2.4
    cab = side_profile("cab", [(2.0, 0.95), (4.15, 0.85), (4.3, 1.5), (4.22, 1.95), (3.98, 2.95), (3.75, 3.05), (2.0, 3.05)], w, red, [[(2.45, 1.95), (3.82, 1.95), (3.62, 2.75), (2.45, 2.75)]])
    join("Body", [cab, side_profile("bin", [(-4.1, 1.35), (1.55, 1.35), (1.75, 2.75), (-4.3, 2.75)], w, mat("Paint", "F2B233"), bevel=0.04)])
    trim = [side_profile("glass", [(2.45, 1.95), (3.82, 1.95), (3.62, 2.75), (2.45, 2.75)], w - 0.1, GLASS, bevel=0.005), side_profile("screen", [(4.23, 2.0), (4.0, 2.85), (4.03, 2.87), (4.27, 2.02)], w - 0.3, mat("Matte", "31475C"), bevel=0.005)]
    trim += [tube("arch", 0.68, w + 0.012, (3.05, 0, 0.6), DARK, "Y", 28)]
    trim += [box("chassis", (8.0, 0.9, 0.28), (-0.1, 0, 1.0), steel), box("bumper", (0.24, w, 0.34), (4.25, 0, 0.72), DARK, 0.04), box("grille", (0.04, 1.3, 0.42), (4.29, 0, 1.32), DARK), box("tank", (0.95, 0.5, 0.5), (0.95, -0.92, 0.85), STEEL, 0.08), box("guard", (2.7, w, 0.05), (-2.35, 0, 1.2), DARK, 0.02)]
    trim += [box("rib", (0.09, w + 0.05, 1.3), (x, 0, 2.05), mat("Paint", "D99A1E")) for x in (-3.6, -2.4, -1.2, 0, 1.2)] + [box("lip", (6.0, w + 0.06, 0.09), (-1.28, 0, 2.74), mat("Paint", "D99A1E"))]
    for s in (-1, 1):
        trim += [box("lamp", (0.05, 0.34, 0.2), (4.3, s * 0.88, 1.05), LAMP, 0.02), box("mirror", (0.1, 0.12, 0.5), (3.95, s * 1.36, 2.3), DARK, 0.03), box("door", (0.02, 0.012, 1.7), (2.35, s * (w / 2 + 0.002), 1.9), DARK), box("tail", (0.06, 0.3, 0.16), (-4.13, s * 0.95, 1.05), mat("Glow", "D3261F")),
                 front_text("SKYLearnIQ", 0.85, (-1.25, -w / 2 - 0.032, 2.1), DARK) if s < 0 else box("step", (0.5, 0.2, 0.06), (3.0, 1.2, 0.6), DARK)]
    join("Trim", trim)
    def heap(bm):
        rows = []
        for i in range(9):
            x = -4.1 + i * 5.6 / 8
            rows.append([bm.verts.new((x, y, 2.72 + (0.62 * math.sin(math.pi * i / 8) ** 0.7 * math.cos(y / 1.15 * math.pi / 2) ** 0.8 if 0 < i < 8 and abs(y) < 1.1 else 0))) for y in (-1.12, -0.6, 0, 0.6, 1.12)])
        for a, b in zip(rows, rows[1:]):
            for j in range(4):
                bm.faces.new((a[j], a[j + 1], b[j + 1], b[j]))
    from_bmesh("Load", heap, load)
    for n, x in (("Front", 3.05), ("Middle", -1.7), ("Back", -3.05)):
        ws = []
        for s in (-1, 1):
            y = s * (w / 2 - 0.15)
            ws += [tube("tyre", 0.52, 0.36, (x, y, 0.52), RUBBER, "Y", 26), tube("rim", 0.3, 0.38, (x, y, 0.52), STEEL, "Y", 18), tube("hub", 0.11, 0.42, (x, y, 0.52), DARK, "Y", 10)]
            ws += [box("nut", (0.07, 0.4, 0.07), (x + 0.2 * math.cos(k * math.tau / 6), y, 0.52 + 0.2 * math.sin(k * math.tau / 6)), DARK) for k in range(6)]
        join("Wheels" + n, ws, (x, 0, 0.52))
    anchor("Smoke", -2.4, -1.2, 0.5)
    anchor("Front", 3.05, -1.0, 0.1)
    anchor("Back", -2.4, -1.0, 0.1)


def veld(x0, x1, seed, clear):
    """Grass tufts, rocks and aloes on a hillside, away from the road between y = -clear and clear."""
    rng, parts = random.Random(seed), []
    while len(parts) < 44:
        x, y = rng.uniform(x0, x1), rng.uniform(-17, 40)
        if -clear < y < clear + 1:
            continue
        k = rng.random()
        if k < 0.6:
            parts.append(tube("tuft", 0.3 + rng.random() * 0.3, 0.5, (x, y, 0.22), mat("Matte", rng.choice(("A8A24E", "8C9A45", "B9AC5E"))), seg=6, top=0.04))
        elif k < 0.85:
            r = 0.3 + rng.random() * 0.9
            parts.append(from_bmesh("rock", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r), mat("Matte", rng.choice(("8D7B68", "9C8A74"))), at=(x, y, 0.1)))
        elif y > 0:
            parts += [tube("stem", 0.14, 1.5, (x, y, 0.75), mat("Matte", "6E5A40"), seg=6), from_bmesh("aloe", lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=0.62), mat("Matte", "6E8F5E"), at=(x, y, 1.7)), tube("bloom", 0.07, 1.0, (x, y, 2.6), mat("Matte", "E4572E"), seg=6, top=0.02)]
    return parts


HILL = mat("Matte", "A79A54")


@model
def EscapeBed():
    """Escape road: 100 m of loose gravel starting at the origin and running right, on a hillside. Boards show the distance in metres."""
    gravel, dark, rng = mat("Matte", "CDBB95"), mat("Matte", "C3B088"), random.Random(2)
    join("Hill", [box("hill", (196, 96, 14), (92, 22, -7.12), HILL)] + veld(2, 135, 11, 4.5))
    join("Gravel", [box("bed", (100, 5.2, 0.3), (50, 0, -0.12), gravel)] + [box("ripple", (0.35, 5.0, 0.03), (0.8 + i * 2.2, 0, 0.04), dark) for i in range(45)]
         + [box("stone", (0.12 + rng.random() * 0.2, 0.1 + rng.random() * 0.2, 0.09), (rng.random() * 99 + 0.5, rng.random() * 4.8 - 2.4, 0.05), mat("Matte", rng.choice(("A8966F", "E0D2B0", "94845F")))) for _ in range(58)])
    parts = [box("kerb", (100, 0.35, 0.3), (50, y, 0.02), KERB) for y in (-2.8, 2.8)]
    for i in range(1, 11):
        parts.append(tube("post", 0.07, 1.1, (i * 10, 3.5, 0.55), WHITE, seg=8))
        parts.append(tube("band", 0.075, 0.2, (i * 10, 3.5, 0.9), RED, seg=8))
        if i % 2 == 0:
            parts += [box("leg", (0.12, 0.12, 2.6), (i * 10, 4.1, 1.3), STEEL), box("board", (3.0, 0.1, 1.3), (i * 10, 4.0, 3.0), mat("Matte", "166534")), front_text(f"{i * 10} m", 1.0, (i * 10, 3.86, 3.0), WHITE)]
    join("Boards", parts)


@model
def PassRoad():
    """The last 130 m of road before the escape road. It ends at the origin and is laid level: code tilts it."""
    tar = mat("Matte", "474C53")
    join("Hill", [box("hill", (156, 96, 14), (-72, 22, -7.13), HILL)] + veld(-125, -6, 5, 6))
    road = [box("road", (150, 8.4, 0.26), (-75, 0.6, -0.12), tar)] + [box("edge", (150, 0.14, 0.012), (-75, y, 0.014), WHITE) for y in (-3.2, 4.4)]
    road += [box("dash", (3, 0.14, 0.012), (-3 - i * 7, 0.6, 0.014), WHITE) for i in range(19)]
    join("Road", road)
    rail = [box("rail", (118, 0.08, 0.32), (-66, 5.3, 0.62), STEEL)] + [box("post", (0.14, 0.14, 0.8), (-8 - i * 6, 5.4, 0.4), STEEL) for i in range(20)]
    join("Rail", rail)
    sign = [box("leg", (0.16, 0.16, 3.4), (-22 + dx, 6.3, 1.7), STEEL) for dx in (-2.2, 2.2)] + [box("board", (6.4, 0.12, 2.6), (-22, 6.2, 4.2), YELLOW), box("frame", (6.6, 0.1, 2.8), (-22, 6.24, 4.2), DARK),
            front_text("ESCAPE ROAD", 1.25, (-22, 6.05, 4.75), DARK), front_text("FAILED BRAKES", 0.85, (-22, 6.05, 3.6), RED)]
    join("Sign", sign)


@model
def SandDrum():
    """Crash drum filled with sand, at the end of the escape road"""
    lathe("Drum", [(0, 0), (0.5, 0), (0.52, 0.04), (0.52, 1.2), (0.5, 1.25), (0, 1.25)], YELLOW, seg=18, smooth=False)
    lathe("Band", [(0.527, 0.45), (0.527, 0.8)], RED, seg=18)


@model
def Pass():
    """Room: the sky and the mountains behind the escape road"""
    box("Sky", (900, 0.1, 420), (0, 200, 60), mat("Flat", "B7DCF3"))
    far = [(-330, -160), (-330, 26), (-280, 30), (-262, 44), (-205, 46), (-190, 30), (-150, 24), (-128, 40), (-120, 52), (-66, 54), (-52, 38), (-20, 28), (8, 34), (22, 50), (34, 62), (92, 63), (104, 46), (140, 32), (178, 38), (196, 50), (250, 52), (268, 34), (330, 28), (330, -160)]
    join("Far", [outline_face(far, 185, mat("Flat", "8FAFC9"))])
    mid = [(-330, -160), (-330, 8), (-250, 14), (-200, 22), (-160, 12), (-100, 6), (-60, 14), (-24, 22), (16, 20), (60, 8), (110, 10), (150, 20), (210, 24), (260, 12), (330, 10), (330, -160)]
    join("Middle", [outline_face(mid, 160, mat("Flat", "7F9E86"))])
