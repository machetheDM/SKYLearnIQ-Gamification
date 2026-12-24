"""Models that only the rates and equilibrium exam problems need. See docs/lab-authoring.md."""
import math
import random

import bmesh
from mathutils import Matrix

from shapes import *  # noqa: F401,F403
from lab.kit import *  # noqa: F401,F403

MARBLE, COAL = mat("Matte", "E9E6DD"), mat("Matte", "26262A")
BRICK, ENAMEL, CREAM_GREY = mat("Matte", "B5654A"), mat("Paint", "3E5C76"), mat("Matte", "E7E2D3")


def lying_x(part, x, y, z):
    """Turns an upright tube so that it lies along x, with its middle at a point."""
    part.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    part.location = (x, y, z)
    return part


def rough(name, r, at, m, seed, flat=0.75):
    """A broken lump of stone or coal with its own origin at its foot."""
    rng = random.Random(seed)

    def build(bm):
        bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r)
        for v in bm.verts:
            v.co *= 0.78 + 0.4 * rng.random()
            v.co.z = max(v.co.z * flat, -r * 0.45) + r * 0.45
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return from_bmesh(name, build, m, at=at, smooth=False)


@model
def RatesChips():
    """Marble chips on the floor of a flask. Each chip shrinks on its own: scale Chip1 to Chip7."""
    for i, (x, y, r) in enumerate([(0, 0, 0.13), (0.23, 0.05, 0.11), (-0.22, 0.08, 0.12), (0.08, -0.22, 0.115), (-0.14, -0.18, 0.1), (0.1, 0.23, 0.105), (-0.05, 0.02, 0.09)]):
        rough(f"Chip{i + 1}", r, (x, y, 0.13 if i == 6 else 0), MARBLE, i + 3)


@model
def RatesCotton():
    """Cotton wool plug for the mouth of a WideFlask. It lets gas out and keeps drops in."""
    rng = random.Random(4)
    parts = [ball("b", 0.17 + 0.05 * rng.random(), (0.19 * math.cos(i * 0.9), 0.19 * math.sin(i * 0.9), 0.0 + 0.09 * (i % 3)), mat("Matte", "FBFBF8")) for i in range(7)]
    join("Plug", parts + [ball("b", 0.2, (0, 0, 0.12), mat("Matte", "FBFBF8"))], (0, 0, 0))


@model
def RatesLens():
    """A round window that shows particles close to a solid. Inside it is 1,1 wide; the solid's surface is at z = -0,3."""
    r = 0.62
    ring = lathe("ring", [(r - 0.05, 0), (r + 0.03, 0), (r + 0.03, 0.1), (r - 0.05, 0.1), (r - 0.05, 0)], ENAMEL, seg=40)
    ring.data.transform(Matrix.Rotation(math.pi / 2, 4, "X"))
    join("Rim", [ring], (0, 0, 0))
    back = tube("Back", r - 0.02, 0.02, (0, 0.16, 0), mat("Matte", "D7EAF6"), "Y", 40)
    back.name = "Back"

    def build(bm):
        rng = random.Random(9)
        top = []
        for i in range(13):
            x = -0.5 + i / 12
            top.append((x, -0.3 + (0.05 * rng.random() if 0 < i < 12 else 0)))
        rim = [(math.cos(a) * 0.58, math.sin(a) * 0.58) for a in [math.radians(-31 - 118 * i / 12) for i in range(13)]]
        outline = top + rim
        front, rear = [bm.verts.new((x, -0.06, z)) for x, z in outline], [bm.verts.new((x, 0.13, z)) for x, z in outline]
        bm.faces.new(front), bm.faces.new(rear[::-1])
        for i in range(len(outline)):
            j = (i + 1) % len(outline)
            bm.faces.new((front[i], front[j], rear[j], rear[i]))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    from_bmesh("Marble", build, MARBLE, smooth=False)


@model
def RatesRibbon():
    """A coil of magnesium ribbon for a small flask. Scale the part Metal as it is used up."""
    def build(bm):
        rows = []
        for i in range(61):
            a, r = i * 0.36, 0.05 + i * 0.0021
            z = 0.02 + 0.012 * math.sin(i * 0.8)
            rows.append([bm.verts.new((q * math.cos(a), q * math.sin(a), z + h)) for q, h in ((r, 0), (r + 0.006, 0), (r + 0.006, 0.11), (r, 0.11))])
        for a, b in zip(rows, rows[1:]):
            for i in range(4):
                bm.faces.new((a[i], a[(i + 1) % 4], b[(i + 1) % 4], b[i]))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    from_bmesh("Metal", build, mat("Metal", "C3C9CF"))


@model
def EquilibriumFurnace():
    """Sealed furnace with a window in front and a piston that comes from the right. Inside, each dm³ is 0,9 wide.
    Move the part Piston along x: 0,9 for each dm³. Make the part Coils glow."""
    w, d, h, floor, wall = 3.9, 1.3, 1.7, 0.45, 0.16
    left = -w / 2
    parts = [box("base", (w + 0.7, d + 0.5, floor - 0.1), (0.1, 0, (floor - 0.1) / 2), ENAMEL, 0.05), box("floor", (w + 0.1, d, 0.1), (0, 0, floor - 0.05), BRICK),
             box("left", (wall, d, h), (left - wall / 2, 0, floor + h / 2), BRICK), box("top", (w + 0.3, d, wall), (0, 0, floor + h + wall / 2), BRICK),
             box("lid", (w + 0.5, d + 0.1, 0.07), (0, 0, floor + h + wall + 0.035), ENAMEL, 0.02), box("back", (w + 0.1, 0.12, h), (0, d / 2 + 0.06, floor + h / 2), mat("Matte", "8A4B38"))]
    parts += [box("post", (0.12, 0.1, h + 0.1), (s * (w / 2 + 0.06), -d / 2 - 0.02, floor + h / 2), ENAMEL, 0.02) for s in (-1, 1)]
    parts += [box("lcd", (1.1, 0.02, 0.24), (-1.2, -(d + 0.5) / 2 - 0.01, 0.18), BLACK), tube("knob", 0.1, 0.07, (0.3, -(d + 0.5) / 2 - 0.03, 0.18), DARK, "Y", 18)]
    join("Body", parts)
    rods = []
    for i in range(5):
        z = floor + 0.25 + i * 0.32
        rods.append(lying_x(tube("rod", 0.035, w - 0.2, (0, 0, 0), mat("Glow", "F97316"), seg=8), 0, d / 2 - 0.04, z))
    join("Coils", rods)
    box("Window", (w, 0.02, h), (0, -d / 2, floor + h / 2), mat("Clear", "DCEBF2"))
    rod = [box("plate", (0.12, d - 0.06, h - 0.04), (0.06, 0, floor + h / 2), STEEL, 0.02), lying_x(tube("rod", 0.07, 3.0, (0, 0, 0), STEEL, seg=14), 1.6, 0, floor + h / 2), lying_x(tube("grip", 0.26, 0.1, (0, 0, 0), DARK, seg=22), 3.1, 0, floor + h / 2)]
    join("Piston", rod, (0, 0, 0)).location = (left, 0, 0)
    anchor("Low", left, -d / 2, floor)
    anchor("High", w / 2, d / 2, floor + h)
    anchor("Display", -1.2, -(d + 0.5) / 2 - 0.025, 0.18)


@model
def EquilibriumCoal():
    """Six lumps of carbon in a row. Each shrinks on its own: scale Lump1 to Lump6."""
    for i in range(6):
        rough(f"Lump{i + 1}", 0.2 + 0.03 * (i % 2), (-0.55 + 0.22 * i, 0.14 * (-1) ** i, 0), COAL, i + 20, 0.9)


@model
def EquilibriumGlobe():
    """A sealed glass globe on an electric heater. The inside is a ball of radius 1,2 with its middle at Middle."""
    r, z = 1.2, 1.75
    profile = [(max(0.0, (r + 0.03) * math.sin(math.radians(a))), z - (r + 0.03) * math.cos(math.radians(a))) for a in range(0, 169, 8)]
    neck = [(0.2, z + r + 0.02), (0.18, z + r + 0.3), (0.0, z + r + 0.3)]
    lathe("Glass", profile + neck, CLEAR, seg=40)
    nest = [(0.55, 0.42), (1.02, 0.42), (1.12, 0.52), (1.16, 0.98), (1.1, 0.98), (1.02, 0.82), (0.8, 0.62), (0.55, 0.52), (0.55, 0.42)]
    join("Heater", [lathe("nest", nest, mat("Matte", "5A6470"), seg=40), box("base", (2.6, 2.1, 0.42), (0, 0, 0.21), CREAM_GREY, 0.06), box("lcd", (1.0, 0.02, 0.24), (-0.5, -1.06, 0.22), BLACK), tube("knob", 0.12, 0.08, (0.75, -1.08, 0.22), DARK, "Y", 20)])
    join("Tap", [tube("plug", 0.17, 0.2, (0, 0, z + r + 0.38), RUBBER, seg=20), tube("pipe", 0.05, 0.36, (0, 0, z + r + 0.6), BRASS, seg=12), lying_x(tube("pipe2", 0.05, 0.7, (0, 0, 0), BRASS, seg=12), 0.33, 0, z + r + 0.76), tube("wheel", 0.15, 0.04, (0.34, 0, z + r + 0.96), RED, seg=20), tube("stem", 0.03, 0.18, (0.34, 0, z + r + 0.87), STEEL, seg=10)])
    anchor("Middle", 0, 0, z)
    anchor("Inlet", 0, 0, z + r - 0.05)
    anchor("Display", -0.5, -1.075, 0.22)
