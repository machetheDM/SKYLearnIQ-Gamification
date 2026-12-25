"""Models that only the Mathematics activities of the topic Patterns need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


def stand(x0, x1, y, rows, m, edge, deep=1.0, high=0.5):
    """Concrete steps that go up and away from the viewer. The front of the first step is at y."""
    parts, x, w = [], (x0 + x1) / 2, x1 - x0
    for k in range(rows):
        parts.append(box("step", (w, deep, high * (k + 1)), (x, y + deep * (k + 0.5), high * (k + 1) / 2 - high), m))
        parts.append(box("nose", (w, 0.07, 0.05), (x, y + deep * k + 0.03, high * k + 0.012), edge))
    return parts


@model
def PatternsStadium():
    """Room: one block of a stadium in metres. The top of step k is at height 0.5(k - 1), from y = k - 1 to y = k. The block starts at x = 0."""
    concrete, edge, dark, grass, light = mat("Matte", "B9BDC2"), mat("Matte", "E3E6E8"), mat("Matte", "7E858D"), mat("Matte", "5E9B45"), mat("Matte", "6BA84F")
    join("Stand", stand(-34, 62, 0, 11, concrete, edge) + [box("wall", (96, 0.3, 1.3), (14, -0.15, -1.15), dark), box("rail", (96, 0.06, 0.06), (14, -0.12, -0.2), STEEL)])
    aisle = []
    for k in range(11):
        aisle += [box("stair", (1.3, 0.5, 0.25), (-1.35, k + 0.25, 0.5 * k - 0.125 - 0.25 + 0.0), mat("Matte", "D9DCDF")), box("yellow", (1.3, 0.06, 0.03), (-1.35, k + 0.04, 0.5 * k + 0.045), YELLOW)]
    join("Aisle", aisle)
    seats = []                                      # the block on the other side of the aisle is full, and far enough away to be plain
    for k in range(11):
        for i in range(0, 34, 2):
            seats.append(box("far", (0.86, 0.45, 0.42), (-3.0 - i * 0.5 - 0.5, k + 0.62, 0.5 * k + 0.3), mat("Matte", "A9B4C2" if (i + k) % 3 else "98A5B5")))
    join("OtherBlock", seats)
    back = [box("back", (96, 0.4, 3.0), (14, 11.4, 6.4), mat("Matte", "CDD3D9")), box("band", (96, 0.1, 0.8), (14, 11.15, 7.3), mat("Matte", "1E5AA8"))]
    back += [box("door", (2.6, 0.1, 1.9), (x, 11.15, 5.95), DARK) for x in range(-28, 60, 14)]
    join("Back", back)
    tier = [box("tier", (96, 1.0, 0.5), (14, 11.7 + k, 7.7 + 0.5 * k), concrete) for k in range(14)]            # the upper seats, in broad bands
    for k in range(14):
        for x in range(-30, 60, 10):
            tier.append(box("band", (8.6, 0.46, 0.4), (x, 11.85 + k, 8.1 + 0.5 * k), mat("Matte", "2F6FB8" if (x // 10 + k // 5) % 3 else "E8EDF2")))
    join("UpperTier", tier)
    field = [box("grass", (120, 40, 0.1), (14, -23.6, -1.85), grass)] + [box("stripe", (6, 40, 0.02), (x, -23.6, -1.79), light) for x in range(-40, 74, 12)] + [box("track", (120, 3.4, 0.1), (14, -2.0, -1.84), mat("Matte", "B5583C"))]
    join("Field", field)
    join("Sky", [box("sky", (420, 0.1, 220), (14, 90, 40), mat("Flat", "BFE1F5"))])


@model
def PatternsFlag():
    """A small flag on a pole in metres. It stands on the origin, and its cloth points to the right."""
    join("Pole", [tube("pole", 0.045, 1.7, (0, 0, 0.85), WHITE, seg=10), ball("knob", 0.08, (0, 0, 1.74), YELLOW)])
    join("Cloth", [side_profile("cloth", [(0.04, 1.06), (0.04, 1.62), (0.86, 1.34)], 0.05, mat("Paint", "F59E0B"), bevel=0.01)])
