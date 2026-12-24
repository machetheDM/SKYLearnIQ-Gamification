"""Models that only the motion part of the ATP additions needs. See docs/lab-authoring.md.

The tower, the bakkie and the road are places and vehicles, so there 1 unit is 1 m. The field models stand on the bench,
where 1 unit is 10 cm. The machines are cut-open models, each with its own scale.
"""
import random

from shapes import *  # noqa: F401,F403
from lab.kit import *  # noqa: F401,F403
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
