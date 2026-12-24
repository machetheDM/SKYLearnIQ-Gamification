"""Models that only the acids exam problems need. See docs/lab-authoring.md."""
import random as rnd

from shapes import *  # noqa: F401,F403
from lab.kit import *  # noqa: F401,F403

PAPER, FRAME = mat("Flat", "F4F8FC"), mat("Paint", "31445A")


def curved_label(name, r, z0, z1, wide, m):
    """A label stuck on the front of a round bottle of radius r."""
    def build(bm):
        a = [bm.verts.new((r * math.sin(t), -r * math.cos(t), z)) for z in (z0, z1) for t in [math.radians(-wide + wide * i / 8) for i in range(17)]]
        for i in range(16):
            bm.faces.new((a[i], a[i + 1], a[18 + i], a[17 + i]))
    return from_bmesh(name, build, m)


def lump(name, radius, at, m, seed, stretch=(1, 1, 1)):
    """A stone with flat, uneven sides."""
    rnd.seed(seed)

    def build(bm):
        bmesh.ops.create_icosphere(bm, subdivisions=1, radius=radius)
        for v in bm.verts:
            v.co *= 0.78 + 0.4 * rnd.random()
            v.co = Vector((v.co.x * stretch[0], v.co.y * stretch[1], v.co.z * stretch[2]))
    return from_bmesh(name, build, m, at=at)


@model
def AcidsBoard():
    """The mole board: a white board on two posts, 5,4 wide and 2,5 high. The middle of its face is the anchor Face."""
    z, w, h = 4.05, 5.4, 2.5
    join("Board", [box("face", (w, 0.05, h), (0, 0, z), PAPER)])
    bars = [box("bar", (w + 0.16, 0.12, 0.09), (0, 0, z + s * (h / 2 + 0.03)), FRAME, 0.02) for s in (-1, 1)]
    bars += [box("side", (0.09, 0.12, h + 0.06), (s * (w / 2 + 0.03), 0, z), FRAME, 0.02) for s in (-1, 1)]
    posts = [box("post", (0.1, 0.07, z - h / 2), (s * 2.2, 0.03, (z - h / 2) / 2), FRAME) for s in (-1, 1)]
    feet = [box("foot", (0.16, 0.9, 0.06), (s * 2.2, 0.03, 0.03), FRAME, 0.02) for s in (-1, 1)]
    join("Frame", bars + posts + feet)
    anchor("Face", 0, -0.04, z)


@model
def AcidsTablet():
    """A round antacid tablet with a line across it, lying flat."""
    lathe("Tablet", [(0, 0), (0.17, 0), (0.2, 0.025), (0.2, 0.075), (0.17, 0.1), (0, 0.108)], mat("Matte", "FBE9F0"), seg=28)
    box("Line", (0.33, 0.014, 0.006), (0, 0, 0.107), mat("Matte", "D9A9BC"))


@model
def AcidsTabletBox():
    """The box that the tablets came in. Write on Label."""
    c = mat("Paint", "DB2777")
    join("Box", [box("box", (1.1, 0.36, 0.62), (0, 0, 0.31), mat("Paint", "FDF2F8"), 0.015), box("band", (1.104, 0.364, 0.13), (0, 0, 0.09), c), box("band2", (1.104, 0.364, 0.05), (0, 0, 0.56), c)])
    anchor("Label", 0, -0.19, 0.34)


@model
def AcidsLimestone():
    """A small heap of crushed limestone. Rock is the calcium carbonate and Sand the impurities that stay behind."""
    grey, spots = [mat("Matte", c) for c in ("E8E4D8", "D9D3C3")], [(0, 0, 0.1, 0.13), (-0.15, 0.05, 0.075, 0.1), (0.15, 0.04, 0.08, 0.1), (0.02, -0.14, 0.07, 0.09), (-0.1, -0.1, 0.06, 0.08), (0.11, -0.1, 0.055, 0.075), (0.02, 0.15, 0.07, 0.09), (0.03, 0.01, 0.2, 0.08)]
    join("Rock", [lump("rock", r, (x, y, z), grey[i % 2], i + 3, (1.15, 1, 0.85)) for i, (x, y, z, r) in enumerate(spots)], (0, 0, 0))
    rnd.seed(8)
    sand = []
    for i in range(26):
        a, d, s = rnd.random() * math.tau, 0.27 * math.sqrt(rnd.random()), 0.018 + rnd.random() * 0.02
        sand.append((d * math.cos(a), d * math.sin(a), s * 0.7 if i % 3 else 0.12 + 0.12 * (1 - d / 0.24), s))      # some lie on the lumps
    join("Sand", [lump("grain", s, (x, y, z), mat("Matte", "8A5A2B" if i % 3 else "5B3A1C"), 40 + i) for i, (x, y, z, s) in enumerate(sand)], (0, 0, 0))


@model
def AcidsCleanerBottle():
    """A plastic bottle of household cleaner with a handle. Write its name on Name and its contents on Label."""
    body = mat("Paint", "F2C94C")
    lathe("Body", [(0, 0), (0.36, 0), (0.4, 0.04), (0.4, 1.02), (0.34, 1.22), (0.17, 1.42), (0.15, 1.5), (0, 1.5)], body)
    pipe("Handle", bend([(0.3, 0, 1.24), (0.56, 0, 1.2), (0.56, 0, 0.72), (0.38, 0, 0.66)], 0.12), 0.05, body, 10)
    lathe("Cap", [(0, 1.48), (0.19, 1.48), (0.19, 1.72), (0.16, 1.76), (0, 1.76)], mat("Paint", "0F766E"))
    curved_label("Paper", 0.405, 0.16, 0.98, 62, mat("Matte", "FFFFFF"))
    curved_label("Band", 0.408, 0.66, 0.98, 62, mat("Paint", "0F766E"))
    anchor("Mouth", 0, 0, 1.5)
    anchor("Name", 0, -0.425, 0.82)
    anchor("Label", 0, -0.425, 0.42)


@model
def AcidsHotplate():
    """A laboratory hotplate. Stand a beaker at Plate, turn the part Knob, and colour the part Ring to show the heat."""
    join("Body", [box("body", (1.3, 1.3, 0.3), (0, 0, 0.21), mat("Paint", "D7DEE6"), 0.05), *[tube("foot", 0.07, 0.07, (x, y, 0.035), RUBBER, seg=12) for x in (-0.5, 0.5) for y in (-0.5, 0.5)], box("top", (1.12, 1.12, 0.04), (0, 0, 0.375), DARK, 0.01)])
    lathe("Ring", [(0.36, 0.397), (0.46, 0.397), (0.46, 0.403), (0.36, 0.403), (0.36, 0.397)], mat("Paint", "5B6672"), seg=36)
    knob = tube("knob", 0.13, 0.08, (0, 0, 0), DARK, "Y", 24)
    mark = box("mark", (0.02, 0.02, 0.1), (0, -0.045, 0.06), WHITE)
    join("Knob", [knob, mark], (0, 0, 0)).location = (0.35, -0.69, 0.21)
    anchor("Plate", 0, 0, 0.4)
