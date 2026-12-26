"""Models that only the Mathematics exam problems of the topic Probability need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


# ---- the triathlon club -----------------------------------------------------------------------------------------------------
@model
def ProbabilityExamBottle():
    """A sports bottle, 0.86 high, that stands on z = 0. Colour the part Body."""
    dark = mat("Matte", "1E293B")
    join("Body", [lathe("body", [(0, 0), (0.19, 0), (0.21, 0.03), (0.21, 0.26), (0.18, 0.33), (0.21, 0.4), (0.21, 0.55), (0.12, 0.65), (0, 0.65)], mat("Paint", "2563EB"), seg=12)], (0, 0, 0))
    join("Lid", [lathe("lid", [(0, 0.62), (0.14, 0.62), (0.14, 0.72), (0.06, 0.75), (0.06, 0.86), (0, 0.86)], dark, seg=10)], (0, 0, 0))


@model
def ProbabilityExamBeach():
    """Room: a beach in metres. The sand is at z = 0. The middle, x -12 to 12 and y -9 to 8.5, is clear. The sea begins at y 13."""
    rnd = random.Random(4)
    join("Sand", [box("sand", (170, 70, 0.2), (0, -21.5, -0.12), mat("Matte", "DDC48C")), box("wet", (170, 1.6, 0.02), (0, 8.2, -0.02), mat("Matte", "CDB583"))])
    parts = [box("sea", (260, 60, 0.1), (0, 38.8, -0.06), mat("Matte", "2F8FB3")), box("shallow", (260, 3.6, 0.02), (0, 10.6, 0), mat("Matte", "5DB6CB"))]
    for y, z in ((8.85, 0.02), (10.6, 0.03), (13.4, 0.03)):
        parts.append(pipe("foam", [(x * 3 - 60, y + 0.35 * math.sin(x * 1.3 + y) + rnd.uniform(-0.1, 0.1), z) for x in range(41)], 0.13 if y < 9 else 0.09, WHITE, 6))
    join("Sea", parts)
    buoys, orange = [], mat("Paint", "F97316")
    for x, y in ((-9, 15), (-3, 16.5), (4, 16.5), (10, 15)):
        buoys += [tube("buoy", 0.6, 1.4, (x, y, 0.6), orange, axis="Z", seg=12, top=0.12), tube("band", 0.63, 0.25, (x, y, 0.1), WHITE, axis="Z", seg=12)]
    join("Buoys", buoys)
    camp = []
    for x, y, c in ((-12.5, 4.5, "2563EB"), (-13.5, -3, "F5B81C"), (12.5, 4, "059669"), (13.5, -3.5, "DC2626")):
        camp += [tube("pole", 0.05, 2.4, (x, y, 1.2), WHITE, axis="Z", seg=8), tube("shade", 1.7, 0.6, (x, y, 2.4), mat("Matte", c), axis="Z", seg=10, top=0.05), box("towel", (0.9, 1.9, 0.03), (x + 0.6, y - 1, 0.01), mat("Matte", "F1F5F9"))]
    join("Camp", camp)
    join("Hills", [from_bmesh("hill", lambda bm, r=r, h=h: (bmesh.ops.create_uvsphere(bm, u_segments=16, v_segments=8, radius=r), bmesh.ops.scale(bm, vec=(1, 0.4, h), verts=bm.verts)), mat("Matte", c), at=(x, y, -0.5), smooth=True) for x, y, r, h, c in ((-46, 68, 24, 0.22, "7F9A78"), (52, 70, 20, 0.2, "8AA383"))])
    join("Sky", [box("sky", (340, 0.1, 190), (0, 74, 40), mat("Flat", "CBE7F5"))])
