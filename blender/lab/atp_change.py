"""Models that only the change part of the ATP additions needs. See docs/lab-authoring.md."""
import random

from .kit import *  # noqa: F403

PLASTIC, CREAM, CORK, CARD = mat("Clear", "E6EEF2"), mat("Paint", "E8E4D8"), mat("Matte", "C2410C"), mat("Matte", "FBFBF6")
GAUGE, THREAD = mat("Glow", "F97316"), mat("Matte", "E9E4D4")


# ---- energy of reactions
@model
def AtpChangeCup():
    """Clear plastic cup, 250 cm³"""
    glassware("Cup", [(0.25, 0.04), (0.27, 0.08), (0.345, 0.98)], wall=0.014, rim=0.018, m=PLASTIC)
    anchor("Mouth", 0, 0, 1.0)


@model
def AtpChangeProbe():
    """Digital thermometer. The tip of its steel rod is at the origin. Write the temperature on Display."""
    join("Rod", [tube("rod", 0.022, 1.3, (0, 0, 0.67), STEEL, seg=10), lathe("tip", [(0, 0), (0.022, 0.03), (0, 0.03)], STEEL, seg=10)])
    join("Head", [box("case", (0.86, 0.16, 0.4), (0, 0, 1.46), DARK, 0.04), box("lcd", (0.76, 0.02, 0.28), (0, -0.082, 1.47), mat("Flat", "D9E4D2"))])
    anchor("Display", 0, -0.098, 1.47)


@model
def AtpChangeStage():
    """Low stage in front of a screen, for enlarged molecules. Show the part Catalyst for a catalyst's surface."""
    join("Base", [box("foot", (3.3, 1.3, 0.1), (0, 0, 0.05), DARK, 0.03), box("top", (3.1, 1.12, 0.03), (0, 0, 0.115), mat("Matte", "22303B"), 0.01)])
    grains = [lathe("g", [(0.115, 0), (0.1, 0.055), (0.06, 0.09), (0, 0.102)], mat("Metal", "D6DBE1"), at=(-1.3 + 0.2 * i, -0.4 + 0.2 * j, 0.125), seg=10) for i in range(14) for j in range(5)]
    join("Catalyst", grains)


@model
def AtpChangeGauge():
    """Upright gauge for an amount of energy. Stretch the part Fill upwards: it is 1 high at full scale."""
    join("Base", [box("foot", (0.62, 0.62, 0.12), (0, 0, 0.06), DARK, 0.03), tube("cap", 0.2, 0.05, (0, 0, 1.79), DARK, seg=24)])
    lathe("Glass", [(0.19, 0.12), (0.19, 1.77), (0.205, 1.77), (0.205, 0.12)], CLEAR, seg=28)
    lathe("Fill", [(0, 0), (0.17, 0), (0.17, 1), (0, 1)], GAUGE, seg=24, smooth=False).location = (0, 0, 0.13)
    anchor("Top", 0, 0, 1.9)


# ---- the kind of metal
@model
def AtpChangeSyringe():
    """60 cm³ plastic syringe that stands upright in a rubber stopper. Its origin is the mouth of the flask.
    Move the part Plunger up: 1 cm³ of gas is 0,0189 high."""
    r, z0 = 0.13, 0.42
    a = 0.06 / (math.pi * r * r)          # the length that holds 60 cm³
    top = z0 + a + 0.16
    lathe("Stopper", [(0, -0.15), (0.095, -0.15), (0.145, 0.12), (0, 0.12)], CORK, seg=24, smooth=False)
    lathe("Barrel", [(0.028, 0.1), (0.028, 0.32), (0.1, 0.37), (r, z0 - 0.02), (r, top), (0.21, top), (0.21, top + 0.03), (r + 0.012, top + 0.03), (r + 0.012, z0 - 0.03), (0.11, 0.35), (0.04, 0.3), (0.04, 0.1)], PLASTIC, seg=26)
    marks = [box("m", ((0.13 if i % 2 == 0 else 0.08), 0.006, 0.009), (-0.03, -r - 0.018, z0 + a * i / 12), DARK) for i in range(13)]
    marks += [lettering("n", str(v), 0.11, (0.09, -r - 0.019, z0 + a * v / 60), DARK) for v in (20, 40, 60)]
    join("Marks", marks)
    parts = [lathe("seal", [(0, 0), (r - 0.004, 0.0), (r - 0.004, 0.09), (0, 0.09)], RUBBER, seg=24, smooth=False), *[box("rod", s, (0, 0, 0.09 + (a + 0.2) / 2), WHITE) for s in ((0.15, 0.02, a + 0.2), (0.02, 0.15, a + 0.2))],
             tube("thumb", 0.16, 0.03, (0, 0, 0.09 + a + 0.21), WHITE, seg=24)]
    join("Plunger", parts, (0, 0, 0)).location = (0, 0, z0)
    anchor("Zero", 0, 0, z0)
    anchor("Sixty", 0, 0, z0 + a)


@model
def AtpChangeRail():
    """Stands behind four flasks at x = -1,8, -0,6, 0,6 and 1,8, and clips their syringes"""
    parts = [*[box("foot", (0.5, 0.9, 0.08), (s * 2.55, 0.55, 0.04), DARK, 0.02) for s in (-1, 1)], *[tube("post", 0.04, 2.1, (s * 2.55, 0.6, 1.1), STEEL, seg=12) for s in (-1, 1)], box("rail", (5.3, 0.06, 0.12), (0, 0.6, 1.82), STEEL, 0.01)]
    for x in (-1.8, -0.6, 0.6, 1.8):
        parts.append(box("arm", (0.07, 0.44, 0.07), (x, 0.36, 1.82), DARK))
        for i in range(9):
            a = math.radians(-30 + i * 30)
            b = box("clip", (0.03, 0.085, 0.1), (0, 0, 0), DARK)
            b.data.transform(Matrix.Rotation(a, 4, "Z"))
            b.location = (x + 0.165 * math.cos(a), 0.165 * math.sin(a), 1.82)
            parts.append(b)
    join("Rail", parts)
    box("Card", (5.0, 0.02, 1.25), (0, 0.75, 0.68), CARD)


@model
def AtpChangeStrip():
    """Thin strip of metal, 2,5 cm by 1 cm, on a cotton thread. Its lower edge is at the origin. Recolour the part Metal."""
    box("Metal", (0.1, 0.012, 0.25), (0, 0, 0.125), mat("Metal", "C9CED6"))
    tube("Thread", 0.006, 0.6, (0, 0, 0.55), THREAD, seg=6)


@model
def AtpChangeWool():
    """A loose ball of steel wool on a cotton thread. It hangs like an AtpChangeStrip. Recolour the part Wool."""
    r = random.Random(5)
    wires = []
    for _ in range(26):
        a, tilt, size = r.random() * math.tau, r.uniform(-1.3, 1.3), r.uniform(0.05, 0.105)
        u = Vector((math.cos(a), math.sin(a), 0))
        v = Vector((-math.sin(a) * math.cos(tilt), math.cos(a) * math.cos(tilt), math.sin(tilt)))
        middle = Vector((r.uniform(-0.025, 0.025), r.uniform(-0.025, 0.025), 0.125 + r.uniform(-0.02, 0.02)))
        start = r.random() * math.tau
        wires.append(pipe("w", [middle + (u * math.cos(start + t * 0.5) + v * math.sin(start + t * 0.5)) * size * (1 + 0.12 * math.sin(t * 1.7)) for t in range(12)], 0.0045, mat("Metal", "7C828A"), 3))
    join("Wool", wires, (0, 0, 0))
    tube("Thread", 0.006, 0.6, (0, 0, 0.52), THREAD, seg=6)


# ---- the size of Kc
@model
def AtpChangeFurnace():
    """Furnace with a front window. Turn the part Door about y to open its right side. The gas is between Low and High."""
    w, d, h, z = 3.4, 1.5, 1.7, 0.4
    case = mat("Paint", "D7DCE0")
    join("Body", [box("base", (w + 0.3, d + 0.35, z - 0.06), (0, 0, (z - 0.06) / 2), case, 0.03), box("lcd", (0.95, 0.02, 0.23), (-1.05, -d / 2 - 0.18, 0.18), BLACK), box("roof", (w + 0.16, d + 0.16, 0.1), (0, 0, z + h + 0.05), case, 0.02),
                  box("left", (0.1, d + 0.16, h), (-w / 2 - 0.03, 0, z + h / 2), case, 0.01), box("back", (w, 0.08, h), (0, d / 2 + 0.04, z + h / 2), mat("Matte", "3A3F47")), box("brick", (w, d, 0.06), (0, 0, z - 0.03), mat("Matte", "5C4A42")),
                  *[box("edge", (0.1, 0.06, h), (s * (w / 2 - 0.02), -d / 2 - 0.05, z + h / 2), case, 0.01) for s in (-1, 1)]])
    box("Window", (w - 0.14, 0.02, h), (0, -d / 2 - 0.04, z + h / 2), CLEAR)
    join("Coils", [pipe("coil", [(-w / 2 + 0.15, d / 2 - 0.05, z + 0.25 + i * 0.4), (w / 2 - 0.15, d / 2 - 0.05, z + 0.25 + i * 0.4)], 0.028, mat("Glow", "4A3B38"), 8) for i in range(4)])
    door = [box("door", (0.09, d + 0.12, h - 0.02), (0.045, -d / 2 - 0.02, h / 2), case, 0.02), box("grip", (0.07, 0.07, 0.5), (0.16, -d + 0.1, h / 2), DARK, 0.02), *[box("stay", (0.09, 0.05, 0.05), (0.11, -d + 0.1, h / 2 + s * 0.2), DARK) for s in (-1, 1)]]
    join("Door", door, (0, 0, 0)).location = (w / 2 + 0.035, d / 2 + 0.02, z)
    anchor("Display", -1.05, -d / 2 - 0.195, 0.18)
    anchor("Low", -w / 2 + 0.1, -d / 2 + 0.1, z + 0.08)
    anchor("High", w / 2 - 0.08, d / 2 - 0.18, z + h - 0.1)


@model
def AtpChangeLumps():
    """Twelve lumps of limestone in two rows on the floor of a furnace. Recolour each part, Lump1 to Lump12."""
    r = random.Random(11)
    for i in range(12):
        x, y = -1.24 + (i % 6) * 0.4 + r.uniform(-0.03, 0.03), -0.24 + (i // 6) * 0.42 + r.uniform(-0.03, 0.03)

        def build(bm):
            bmesh.ops.create_icosphere(bm, subdivisions=1, radius=0.17)
            for v in bm.verts:
                v.co *= r.uniform(0.82, 1.12)
                v.co.z = max(-0.1, v.co.z * 0.82)
        o = from_bmesh("lump", build, mat("Matte", "9A958A"))
        o.location = (x, y, 0.1)
        o.rotation_euler = (0, 0, r.uniform(0, 6))
        join(f"Lump{i + 1}", [o], (x, y, 0))
