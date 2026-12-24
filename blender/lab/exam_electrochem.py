"""Models that only the electrochem exam problems need. See docs/lab-authoring.md."""
import random

from shapes import *  # noqa: F401,F403
from lab.kit import *  # noqa: F401,F403

PLATINUM, FROST = mat("Metal", "D9DCDD"), mat("Matte", "E3E7EA")
CARBON = mat("Matte", "33363B")


def part_lathe(name, profile, m, start, end, seg=30, at=(0, 0, 0), ends=True):
    """Like lathe(), but only from one angle to another, in degrees. 0 is +x and -90 is the front."""
    def build(bm):
        rows = []
        for i in range(seg + 1):
            a = math.radians(start + (end - start) * i / seg)
            rows.append([bm.verts.new((r * math.cos(a), r * math.sin(a), z)) for r, z in profile])
        for a, b in zip(rows, rows[1:]):
            for k in range(len(profile) - 1):
                if profile[k][0] < 1e-6 and profile[k + 1][0] < 1e-6:
                    continue
                bm.faces.new((a[k], b[k], b[k + 1], a[k + 1]))
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return from_bmesh(name, build, m, at=at, smooth=True)


@model
def ElectrochemLens():
    """A round window that shows the surface of an electrode greatly magnified. The middle is the origin, the inside radius
    is 0,6, and it faces the viewer. Code puts the particles in front of the part Back."""
    disc = tube("disc", 0.61, 0.02, (0, 0.13, 0), mat("Flat", "E9F3F8"), "Y", 48)
    join("Back", [disc], (0, 0, 0))
    ring = [((0.6 + 0.035 * (1 - math.cos(a)) / 1.0), 0.05 * math.sin(a)) for a in (i * math.tau / 10 for i in range(11))]
    o = lathe("rim", ring, mat("Metal", "5B6B78"), seg=48)
    o.data.transform(Matrix.Rotation(math.pi / 2, 4, "X"))
    join("Rim", [o], (0, 0, 0))


@model
def ElectrochemGasElectrode():
    """A half-cell electrode for a gas: a glass sleeve with a side arm, and a platinum wire with a small platinum plate. Its
    foot is at the origin, and it stands in a CellBeaker."""
    join("Metal", [box("plate", (0.17, 0.02, 0.22), (0, 0, 0.27), PLATINUM), tube("wire", 0.012, 1.35, (0, 0, 1.03), PLATINUM, seg=8)])
    lathe("Glass", [(0.17, 0.02), (0.155, 0.16), (0.155, 1.22), (0.13, 1.32), (0.05, 1.38), (0.05, 1.46), (0.035, 1.46), (0.035, 1.37), (0.12, 1.31), (0.14, 1.22), (0.14, 0.16), (0.155, 0.02)], CLEAR, seg=26)
    pipe("Arm", bend([(0.14, 0, 1.16), (0.42, 0, 1.16), (0.42, 0, 1.3)], 0.08, 4), 0.04, CLEAR, 12)
    join("Hose", [pipe("hose", bend([(0.42, 0, 1.27), (0.42, 0, 1.52), (0.9, 0.35, 1.52), (0.9, 0.9, 1.1)], 0.2, 5), 0.055, mat("Matte", "B9793F"), 10)])
    lathe("Cork", [(0, 1.42), (0.05, 1.42), (0.06, 1.52), (0, 1.52)], RUBBER, seg=14)
    anchor("Clip", 0, 0, 1.7)
    anchor("Plate", 0, 0, 0.27)
    anchor("Gas", 0.0, 0, 1.1)


@model
def ElectrochemCup():
    """A small sports trophy that hangs from a brass rail. Its hook is at the origin."""
    cup = [(0, -0.86), (0.13, -0.86), (0.14, -0.82), (0.05, -0.78), (0.03, -0.71), (0.035, -0.66), (0.11, -0.6), (0.165, -0.48), (0.185, -0.3), (0.2, -0.24), (0.185, -0.24), (0.168, -0.3), (0.15, -0.47), (0.1, -0.57), (0, -0.6)]
    parts = [lathe("cup", cup, STEEL, seg=30)]
    for s in (-1, 1):
        parts.append(pipe("ear", bend([(s * 0.18, 0, -0.29), (s * 0.31, 0, -0.27), (s * 0.29, 0, -0.45), (s * 0.15, 0, -0.52)], 0.07, 4), 0.017, STEEL, 8))
    join("Metal", parts, (0, 0, -0.5))
    wire = [pipe("w", [(s * 0.19, 0, -0.25), (s * 0.05, 0, -0.1), (0, 0, -0.06)], 0.01, BRASS, 6) for s in (-1, 1)]
    join("Hook", wire + [pipe("hook", [(0, 0, -0.07), (0.045, 0, -0.03), (0.05, 0, 0.02), (0.03, 0, 0.05), (0, 0, 0.055), (-0.035, 0, 0.04)], 0.014, BRASS, 8)])


@model
def ElectrochemTubes():
    """A trough with two carbon electrodes that come up through its floor into two upside-down measuring tubes. The electrodes
    are at x = -0,55 and 0,55. The gas space in a tube is 0,2 wide; it runs from z = 0,72 up to 2,6, and 1,5 of height is
    50 cm3 on the scale."""
    foot = [box("board", (2.7, 1.1, 0.1), (0, 0, 0.05), WOOD, 0.015)] + [box("leg", (0.12, 0.8, 0.3), (s * 0.95, 0, 0.25), WOOD, 0.01) for s in (-1, 1)]
    join("Foot", foot)
    walls = [box("base", (2.0, 0.84, 0.04), (0, 0, 0.42), CLEAR)] + [box("side", (0.035, 0.84, 0.86), (s * 0.985, 0, 0.83), CLEAR) for s in (-1, 1)]
    join("Trough", walls + [box("face", (2.0, 0.035, 0.86), (0, s * 0.405, 0.83), CLEAR) for s in (-1, 1)])
    rods, glass, marks = [], [], []
    for s in (-1, 1):
        x = s * 0.55
        rods += [tube("rod", 0.05, 0.62, (x, 0, 0.66), CARBON, seg=16)]
        glass.append(lathe("t", [(0.16, 0.6), (0.16, 2.52), (0.1, 2.62), (0, 2.65), (0, 2.63), (0.09, 2.6), (0.142, 2.51), (0.142, 0.6), (0.16, 0.6)], CLEAR, at=(x, 0, 0), seg=26))
        marks += [box("m", (0.12 if i % 5 == 0 else 0.07, 0.006, 0.008), (x, -0.164, 2.5 - i * 0.15), DARK) for i in range(11)]
        join("Post" + ("Left" if s < 0 else "Right"), [tube("bung", 0.09, 0.08, (x, 0, 0.4), RUBBER, seg=16), tube("stem", 0.02, 0.24, (x, 0, 0.3), BRASS, seg=8), box("arm", (0.04, 0.5, 0.03), (x, -0.25, 0.2), BRASS), *terminal(x, -0.5, 0.1, BLACK, "Left" if s < 0 else "Right")])
    join("Rods", rods)
    join("Tubes", glass)
    join("Marks", marks)
    # A clamp behind holds the tubes up.
    join("Clamp", [tube("pole", 0.03, 2.7, (0, 0.46, 1.4), STEEL, seg=10), box("bar", (1.25, 0.05, 0.06), (0, 0.46, 2.0), STEEL)] + [box("jaw", (0.05, 0.34, 0.06), (s * 0.55, 0.3, 2.0), STEEL) for s in (-1, 1)])


@model
def ElectrochemCan():
    """A metal can with its front cut away, so that the solution and the inside wall can be seen. The inside radius is 0,46.
    Coat is a layer of metal on the inside wall. Pits are holes that a reaction eats into the wall."""
    metal = mat("Metal", "A7B0B7")
    wall = [(0, 0), (0.5, 0), (0.5, 0.9), (0.52, 0.92), (0.5, 0.94), (0.465, 0.94), (0.465, 0.035), (0, 0.035)]
    join("Can", [part_lathe("wall", wall[1:7], metal, -25, 205), lathe("floor", [(0, 0), (0.5, 0), (0.5, 0.035), (0, 0.035)], metal, seg=40)], (0, 0, 0))
    rnd = random.Random(4)
    def coat(bm):
        rows = []
        for i in range(37):
            a = math.radians(-24 + 228 * i / 36)
            rows.append([bm.verts.new((r * math.cos(a), r * math.sin(a), 0.036 + j * 0.0665)) for j in range(11) for r in [0.452 - rnd.uniform(0, 0.016)]])
        for a, b in zip(rows, rows[1:]):
            for j in range(10):
                bm.faces.new((a[j], a[j + 1], b[j + 1], b[j]))
    from_bmesh("Coat", coat, mat("Metal", "8F9794"))
    def pits(bm):
        for i in range(26):
            a, z, r = math.radians(rnd.uniform(5, 175)), rnd.uniform(0.12, 0.62), rnd.uniform(0.018, 0.05)
            mid = Vector((0.447 * math.cos(a), 0.447 * math.sin(a), z))
            side, n = Vector((-math.sin(a), math.cos(a), 0)), 9
            ring = [bm.verts.new(mid + (side * math.cos(k * math.tau / n) + Vector((0, 0, 1)) * math.sin(k * math.tau / n)) * r * rnd.uniform(0.7, 1.15)) for k in range(n)]
            bm.faces.new(ring)
    from_bmesh("Pits", pits, mat("Matte", "3A3E42"))
    join("Lid", [lathe("lid", [(0, 0.94), (0.54, 0.94), (0.54, 1.02), (0.4, 1.05), (0, 1.05)], metal, seg=40), ball("knob", 0.06, (0, 0, 1.08), DARK)], (0, 0, 0))
    # A paper shield covers the cut-away front until the learner has decided.
    part_lathe("Cover", [(0.505, 0.03), (0.505, 0.9)], mat("Matte", "C9B48A"), 200, 340, 20)
    holds([(0.44, 0.036), (0.44, 0.9)])
