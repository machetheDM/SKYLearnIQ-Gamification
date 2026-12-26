"""Models that only the Mathematics exam problems of the topic Finance need. See docs/maths-authoring.md."""
from .kit import *  # noqa: F401,F403


@model
def FinanceStudent():
    """A student with a book, facing the viewer, 1,7 high. Gown and Cap are for the day when she finishes: hide them before that."""
    skin, hair, top, jeans, k = mat("Matte", "7A4B2E"), mat("Matte", "1B1512"), mat("Matte", "F2B441"), mat("Matte", "33548A"), mat("Matte", "20242E")
    parts = [box("chest", (0.36, 0.22, 0.52), (0, 0, 1.1), top, 0.07), box("hips", (0.32, 0.21, 0.2), (0, 0, 0.82), jeans, 0.05), tube("neck", 0.05, 0.14, (0, 0, 1.4), skin, seg=10), ball("head", 0.14, (0, 0, 1.55), skin), ball("hair", 0.15, (0, 0.035, 1.59), hair), ball("bun", 0.075, (0, 0.05, 1.75), hair)]
    for s in (-1, 1):
        parts += [pipe("arm", [(s * 0.19, 0, 1.3), (s * 0.25, -0.02, 1.08), (s * 0.12, -0.2, 1.0)], 0.05, top, 8), ball("hand", 0.05, (s * 0.1, -0.22, 1.0), skin), ball("eye", 0.017, (s * 0.052, -0.13, 1.57), BLACK)]
        parts += [pipe("leg", [(s * 0.09, 0, 0.8), (s * 0.095, 0, 0.44), (s * 0.1, 0, 0.08)], 0.075, jeans, 10), box("shoe", (0.11, 0.27, 0.09), (s * 0.1, -0.05, 0.045), WHITE, 0.02)]
    parts += [box("book", (0.27, 0.05, 0.2), (0, -0.24, 1.08), mat("Paint", "0F766E"), 0.01), box("pages", (0.25, 0.03, 0.17), (0, -0.235, 1.1), WHITE)]
    join("Body", parts)
    gown = [lathe("gown", [(0.17, 1.37), (0.26, 1.3), (0.27, 1.0), (0.36, 0.3), (0.34, 0.3), (0.2, 1.0), (0.17, 1.3)], k, seg=20)]
    gown += [pipe("sash", [(s * 0.13, -0.17, 1.35), (s * 0.1, -0.29, 1.15), (s * 0.12, -0.31, 0.8)], 0.035, mat("Paint", "B91C1C"), 8) for s in (-1, 1)]
    join("Gown", gown + [pipe("sleeve", [(s * 0.2, 0, 1.31), (s * 0.29, -0.03, 1.08), (s * 0.16, -0.2, 1.0)], 0.075, k, 8) for s in (-1, 1)])
    join("Cap", [tube("band", 0.15, 0.1, (0, 0.01, 1.68), k, seg=18), box("board", (0.42, 0.42, 0.025), (0, 0.01, 1.745), k), pipe("cord", [(0, 0.01, 1.77), (0.18, -0.12, 1.765), (0.2, -0.15, 1.56)], 0.012, mat("Paint", "F5C542"), 6)])
