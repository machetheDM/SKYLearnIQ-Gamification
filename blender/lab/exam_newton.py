"""Models that only the newton exam problems need. See docs/lab-authoring.md.

In these scenes 1 unit is 20 cm, except for the planets. Every body stands on its own origin.
"""
import random

from mathutils import noise

from shapes import *  # noqa: F401,F403
from lab.kit import *  # noqa: F401,F403

PLANK, FRAME, GRIT = mat("Matte", "D7A765"), mat("Matte", "A9763C"), mat("Matte", "8D7A63")
NAVY, SLATE = mat("Paint", "2F6690"), mat("Paint", "3F5B73")


def crate(w, h, d, plank=PLANK, frame=FRAME, boards=3):
    """A slatted crate, w wide, h high and d deep, standing on z = 0."""
    t = 0.09
    parts = [box("core", (w - 0.08, d - 0.08, h - 0.06), (0, 0, h / 2), plank)]
    for i in range(1, boards):
        parts.append(box("gap", (w - 0.06, d - 0.06, 0.022), (0, 0, h * i / boards), frame))
    for x in (-1, 1):
        for y in (-1, 1):
            parts.append(box("post", (t * 1.6, t * 1.6, h), (x * (w / 2 - t * 0.8), y * (d / 2 - t * 0.8), h / 2), frame, 0.015))
    for z in (t * 0.7, h - t * 0.7):
        parts += [box("rail", (w, t, t * 1.4), (0, y * (d / 2 - t / 2), z), frame, 0.012) for y in (-1, 1)]
        parts += [box("rail", (t, d, t * 1.4), (x * (w / 2 - t / 2), 0, z), frame, 0.012) for x in (-1, 1)]
    return parts


def eye(name, x, z, side):
    """A steel ring that a string is tied to, on the side of a body. The string starts at the anchor."""
    ring = pipe("ring", [(x + side * (0.1 + 0.075 * math.cos(a)), 0, z + 0.075 * math.sin(a)) for a in [i * math.tau / 12 for i in range(13)]], 0.022, STEEL, 6)
    plate = box("plate", (0.04, 0.24, 0.24), (x + side * 0.01, 0, z), STEEL, 0.01)
    join(name, [ring, plate])
    anchor(name, x + side * 0.17, 0, z)


def body(w, h, d, hook, **kw):
    join("Box", crate(w, h, d, **kw))
    eye("Left", -w / 2, hook, -1)
    eye("Right", w / 2, hook, 1)
    anchor("Face", 0, -d / 2 - 0.02, h / 2)


@model
def NewtonCrate():
    """1,6 wide, 1,2 high and 1,3 deep. Its rings are at 0,6."""
    body(1.6, 1.2, 1.3, 0.6)


@model
def NewtonCrateBig():
    """1,9 wide, 1,6 high and 1,4 deep. Its rings are at 0,6."""
    body(1.9, 1.6, 1.4, 0.6, plank=mat("Matte", "7FA7C4"), frame=mat("Matte", "3F6C8F"))


@model
def NewtonCrateTall():
    """1,7 wide, 2,6 high and 1,4 deep. Its right ring is at 1,2. Tie a string to any height on its left side."""
    join("Box", crate(1.7, 2.6, 1.4, plank=mat("Matte", "7FA7C4"), frame=mat("Matte", "3F6C8F"), boards=5))
    eye("Right", 0.85, 1.2, 1)
    eye("Left", -0.85, 1.2, -1)
    anchor("Face", 0, -0.72, 1.3)


@model
def NewtonBlock():
    """A hanging block, 1,1 wide and 1,1 high, with a ring on top"""
    join("Box", [box("core", (1.1, 0.9, 1.1), (0, 0, 0.55), SLATE, 0.06), box("band", (1.12, 0.92, 0.07), (0, 0, 0.14), STEEL, 0.01), box("band", (1.12, 0.92, 0.07), (0, 0, 0.96), STEEL, 0.01)])
    ring = pipe("ring", [(0.09 * math.cos(a), 0, 1.2 + 0.09 * math.sin(a)) for a in [i * math.tau / 12 for i in range(13)]], 0.026, STEEL, 6)
    join("Ring", [ring, tube("plate", 0.14, 0.04, (0, 0, 1.11), STEEL, seg=14)])
    anchor("Top", 0, 0, 1.29)
    anchor("Face", 0, -0.48, 0.55)


@model
def NewtonHanger():
    """A mass hanger. It hangs from its origin, and the mass pieces stand on its plate at z = -3."""
    lathe("Plate", [(0, -3.12), (0.52, -3.12), (0.52, -3), (0, -3)], BRASS, seg=28, smooth=False)
    join("Rod", [tube("rod", 0.035, 2.8, (0, 0, -1.6), STEEL, seg=8), pipe("hook", [(0, 0, -0.22), (0.1, 0, -0.14), (0.07, 0, -0.03), (0, 0, 0)], 0.028, STEEL, 6)])


@model
def NewtonTable():
    """A strong table, 11 long. Its rough top is z = 0, and the floor is at z = -4,6. The pulley clamps to its right end, x = 0."""
    parts = [box("top", (11, 3.2, 0.32), (-5.5, 0, -0.18), WOOD, 0.03), box("apron", (10.4, 2.8, 0.5), (-5.5, 0, -0.58), mat("Matte", "9A7040"))]
    parts += [box("leg", (0.42, 0.42, 4.3), (x, y, -2.45), mat("Matte", "9A7040"), 0.03) for x in (-10.4, -0.7) for y in (-1.2, 1.2)]
    parts += [box("bar", (9.4, 0.2, 0.3), (-5.5, 1.2, -3.6), mat("Matte", "9A7040"), 0.02)]
    join("Table", parts)
    rng = random.Random(8)
    rough = [box("felt", (10.7, 2.9, 0.02), (-5.5, 0, -0.011), GRIT)]
    rough += [box("grit", (0.06 + rng.random() * 0.08, 0.04, 0.006), (-10.7 + rng.random() * 10.4, rng.random() * 2.7 - 1.35, 0.001), mat("Matte", rng.choice(("74634F", "A89379")))) for _ in range(150)]
    join("Rough", rough)


def wheel(r, name="Wheel", width=0.2):
    """A grooved pulley wheel about the origin, with holes to show that it turns"""
    o = lathe("wheel", [(0, -width / 2), (r + 0.09, -width / 2), (r + 0.09, -width / 2 + 0.04), (r - 0.03, 0), (r + 0.09, width / 2 - 0.04), (r + 0.09, width / 2), (0, width / 2)], mat("Matte", "E8E4D8"), seg=32, smooth=False)
    o.data.transform(Matrix.Rotation(math.pi / 2, 4, "X"))
    parts = [o] + [tube("hole", r * 0.2, width + 0.012, (r * 0.58 * math.cos(a), 0, r * 0.58 * math.sin(a)), DARK, "Y", 14) for a in [i * math.tau / 5 for i in range(5)]]
    join(name, parts + [tube("hub", r * 0.18, width + 0.04, (0, 0, 0), STEEL, "Y", 14)], (0, 0, 0))


@model
def NewtonPulley():
    """A pulley with a radius of 0,5 on a clamp. Its axle is the origin, and the table's end is at x = -0,95, z = -0,1."""
    wheel(0.5)
    arm = []
    for y in (-0.2, 0.2):
        arm.append(side_profile("arm", [(-1.1, -0.62), (-1.0, -0.3), (-0.1, 0.13), (0.1, 0.12), (0.12, -0.1), (-0.72, -0.72)], 0.06, BLUE, at=(0, y, 0), bevel=0.01))
    join("Frame", arm + [tube("axle", 0.05, 0.6, (0, 0, 0), STEEL, "Y", 12), box("clamp", (0.3, 0.9, 0.9), (-0.84, 0, -0.62), BLUE, 0.03)])


@model
def NewtonHoist():
    """A pulley with a radius of 1 that hangs from a ceiling beam. Its axle is the origin."""
    wheel(1.0, width=0.24)
    join("Frame", [box("side", (0.24, 0.05, 1.7), (0, y, 0.62), BLUE, 0.02) for y in (-0.22, 0.22)] + [box("cap", (0.5, 0.6, 0.16), (0, 0, 1.5), BLUE, 0.03), tube("axle", 0.08, 0.62, (0, 0, 0), STEEL, "Y", 14), tube("rod", 0.09, 0.5, (0, 0, 1.75), STEEL, seg=12)])
    join("Beam", [box("beam", (24, 1.4, 0.12), (0, 0, z), SLATE) for z in (1.95, 2.75)] + [box("web", (24, 0.16, 0.8), (0, 0, 2.35), SLATE)])


@model
def NewtonRamp():
    """A rough ramp, hinged at the origin and running 14 to the right. Its surface is z = 0."""
    parts = [box("deck", (14, 2.4, 0.24), (7, 0, -0.13), WOOD, 0.01), *[box("beam", (14, 0.16, 0.34), (7, y, -0.4), mat("Matte", "9A7040")) for y in (-1.05, 1.05)]]
    join("Board", parts)
    rng = random.Random(4)
    rough = [box("felt", (13.8, 2.2, 0.02), (7, 0, -0.011), GRIT)]
    rough += [box("grit", (0.06 + rng.random() * 0.08, 0.04, 0.006), (0.2 + rng.random() * 13.5, rng.random() * 2.1 - 1.05, 0.001), mat("Matte", rng.choice(("74634F", "A89379")))) for _ in range(170)]
    join("Rough", rough)
    hinge = tube("hinge", 0.13, 2.7, (0, 0, -0.2), STEEL, "Y", 14)
    join("Hinge", [hinge])
    anchor("Prop", 12.6, 0, -0.57)


@model
def NewtonStrut():
    """Holds up the ramp. Stretch the part Post upwards: its height is 1. Head sits on top."""
    join("Foot", [box("foot", (1.1, 2.3, 0.14), (0, 0, 0.07), DARK, 0.02), *[tube("sleeve", 0.17, 0.7, (0, y, 0.42), BLUE, seg=16) for y in (-0.8, 0.8)]])
    join("Post", [tube("post", 0.1, 1, (0, y, 0.5), STEEL, seg=14) for y in (-0.8, 0.8)], (0, 0, 0))
    join("Head", [tube("head", 0.16, 2.3, (0, 0, 0), DARK, "Y", 14)], (0, 0, 0))


@model
def NewtonFloor():
    """A rough strip of floor, 18 long, that a block stands on. Its surface is z = 0."""
    rng = random.Random(6)
    parts = [box("slab", (18, 4.4, 0.24), (0, 0, -0.121), mat("Matte", "B7AC9A"), 0.02)]
    parts += [box("grit", (0.06 + rng.random() * 0.1, 0.05, 0.006), (rng.random() * 17.6 - 8.8, rng.random() * 4.1 - 2.05, 0.001), mat("Matte", rng.choice(("93866F", "CDC3B1")))) for _ in range(230)]
    join("Slab", parts)


@model
def NewtonHall():
    """Room: a school workshop. The floor is z = 0 and the back wall is at y = 7."""
    wall, dado, line = mat("Matte", "E3EAEC"), mat("Matte", "B9CCD1"), mat("Matte", "9DB2B8")
    floor = [box("floor", (70, 40, 0.2), (0, -8, -0.1), mat("Matte", "C9C4B8"))]
    floor += [box("joint", (0.05, 40, 0.004), (x, -8, 0.001), mat("Matte", "B5AFA2")) for x in range(-32, 33, 4)] + [box("joint", (70, 0.05, 0.004), (0, y, 0.001), mat("Matte", "B5AFA2")) for y in range(-20, 8, 4)]
    join("Floor", floor)
    parts = [box("wall", (70, 0.2, 30), (0, 7.1, 15), wall), box("dado", (70, 0.06, 4.4), (0, 6.98, 2.2), dado), box("rail", (70, 0.12, 0.16), (0, 6.95, 4.45), line), box("skirt", (70, 0.14, 0.5), (0, 6.93, 0.25), line)]
    for x in (-13, 13):
        parts += [box("frame", (7.4, 0.1, 5.4), (x, 6.95, 10), WHITE), box("sky", (6.9, 0.06, 4.9), (x, 6.9, 10), mat("Flat", "BBDFF2")), box("hill", (6.9, 0.04, 1.2), (x, 6.86, 8.15), mat("Flat", "A5C58E")), box("bar", (0.14, 0.1, 4.9), (x, 6.86, 10), WHITE)]
    parts += [box("cupboard", (4.4, 1.6, 6.4), (18.5, 6, 3.2), SLATE, 0.04), box("door", (0.05, 0.04, 5.8), (18.5, 5.19, 3.2), DARK), *[box("handle", (0.08, 0.1, 0.6), (18.5 + s * 0.3, 5.15, 3.4), STEEL) for s in (-1, 1)]]
    join("Room", parts)


@model
def NewtonYard():
    """Room: the loading yard of a warehouse, outdoors. The ground is z = 0."""
    concrete = mat("Matte", "C6C3BA")
    join("Ground", [box("yard", (60, 26, 0.2), (4, -4, -0.1), concrete), box("veld", (160, 60, 0.18), (0, 30, -0.14), mat("Matte", "A5A765"))]
         + [box("joint", (0.06, 26, 0.004), (x, -4, 0.001), mat("Matte", "AFABA0")) for x in range(-24, 35, 5)] + [box("joint", (60, 0.06, 0.004), (4, y, 0.001), mat("Matte", "AFABA0")) for y in range(-14, 9, 5)])
    box("Sky", (300, 0.1, 160), (0, 80, 50), mat("Flat", "C6E3F5"))
    wall, rib = mat("Matte", "D5DEE2"), mat("Matte", "BFCBD1")
    shed = [box("wall", (26, 6, 13), (17, 13, 6.5), wall), box("roof", (27, 7, 0.4), (17, 13, 13.2), SLATE), box("door", (7, 0.1, 8), (13, 9.95, 4), rib), box("base", (26.05, 6.05, 0.9), (17, 13, 0.45), mat("Matte", "9AA8AF"))]
    shed += [box("slat", (7, 0.14, 0.07), (13, 9.93, 0.8 + i * 0.8), mat("Matte", "A9B7BE")) for i in range(9)] + [box("rib", (0.12, 0.1, 12), (4.6 + i * 1.3, 9.97, 7), rib) for i in range(19) if not 9 < 4.6 + i * 1.3 < 17]
    join("Shed", shed)
    def hills(pts, y, c):
        def build(bm):
            vs = [bm.verts.new((x, y, z)) for x, z in pts]
            bm.faces.new(vs)
            bmesh.ops.triangulate(bm, faces=bm.faces[:])
        return from_bmesh("hills", build, mat("Flat", c))
    a = hills([(90, -2), (-90, -2), (-90, 8), (-62, 13), (-44, 12.4), (-30, 7), (-12, 9), (6, 15), (30, 15.4), (44, 8), (70, 10), (90, 6)], 72, "A9C6CF")
    b = hills([(90, -2), (-90, -2), (-90, 4), (-50, 6), (-20, 3.5), (10, 5), (50, 3), (90, 5)], 64, "A8BC8C")
    for o in (a, b):          # flat pictures in the distance must face the viewer
        for p in o.data.polygons:
            if p.normal.y > 0:
                p.flip()
    join("WallHills", [a, b])


# ---- gravitation
@model
def NewtonPlanet():
    """A planet with a radius of 1 about the origin. Colour the parts Sea and Land for another planet."""
    from_bmesh("Sea", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=40, v_segments=20, radius=1), mat("Matte", "B4633F"), smooth=True)

    def land(bm):
        bmesh.ops.create_icosphere(bm, subdivisions=5, radius=1.006)
        def high(v):
            return noise.noise(v * 1.7 + Vector((3.1, 0.4, 7.7))) + 0.45 * noise.noise(v * 4.3) > 0.2
        bmesh.ops.delete(bm, geom=[f for f in bm.faces if not high(f.calc_center_median())], context="FACES")
    from_bmesh("Land", land, mat("Matte", "8C452A"), smooth=True)


@model
def NewtonSatellite():
    """A satellite about the origin, 2,2 wide over its solar panels"""
    foil, cell = mat("Metal", "D4A73C"), mat("Paint", "1E3A8A")
    parts = [box("bus", (0.46, 0.46, 0.56), (0, 0, 0), foil, 0.03), box("band", (0.48, 0.48, 0.06), (0, 0, 0.08), STEEL)]
    for s in (-1, 1):
        parts += [box("boom", (0.2, 0.05, 0.05), (s * 0.3, 0, 0), STEEL), box("panel", (0.76, 0.03, 0.42), (s * 0.76, 0, 0), cell), *[box("line", (0.012, 0.036, 0.42), (s * (0.38 + i * 0.19), 0, 0), WHITE) for i in range(5)], box("line", (0.76, 0.036, 0.012), (s * 0.76, 0, 0), WHITE)]
    parts += [lathe("dish", [(0, 0.3), (0.12, 0.33), (0.21, 0.42), (0.2, 0.43), (0.11, 0.35), (0, 0.32)], WHITE, seg=20), tube("feed", 0.015, 0.16, (0, 0, 0.42), STEEL, seg=6)]
    join("Body", parts, (0, 0, 0))
