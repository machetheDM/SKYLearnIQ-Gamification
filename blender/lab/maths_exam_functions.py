"""Models that only the Mathematics exam problems of the topic Functions need. See docs/maths-authoring.md."""
from .kit import *  # noqa: F401,F403


# ---- the zip line over the valley -----------------------------------------------------------------------------------------
@model
def FunctionsExamRider():
    """A person in a harness who hangs from a cable at the origin, 1.9 units high. Turn the part Wheels to lie along the cable."""
    dark, steel, skin = mat("Paint", "334155"), mat("Metal", "C9CED6"), mat("Matte", "7A4B2E")
    shirt, trousers, shoe, helmet = mat("Matte", "EA580C"), mat("Matte", "1E3A5F"), mat("Matte", "F4F4EE"), mat("Paint", "FACC15")
    join("Wheels", [box("plate", (0.5, 0.06, 0.13), (0, -0.05, -0.03), dark, 0.02)] + [tube("wheel", 0.08, 0.08, (x, 0, 0.04), steel, "Y", 14) for x in (-0.15, 0.15)], (0, 0, 0))
    parts = [pipe("strap", [(0, 0, -0.08), (0, 0.02, -1.12)], 0.022, mat("Matte", "1B1512"), 6), box("bar", (0.52, 0.05, 0.05), (0, 0, -0.42), dark, 0.01)]
    parts += [ball("head", 0.14, (0, -0.02, -0.68), skin), lathe("helmet", [(0.165, 0), (0.16, 0.06), (0.12, 0.13), (0.05, 0.165), (0, 0.17)], helmet, at=(0, -0.02, -0.67), seg=18)]
    parts += [lathe("body", [(0, -0.46), (0.17, -0.46), (0.18, -0.28), (0.2, -0.08), (0.14, 0.0), (0, 0.02)], shirt, at=(0, 0, -0.86), seg=16)]
    for s in (-1, 1):
        parts += [pipe("arm", [(s * 0.17, 0, -0.93), (s * 0.27, -0.03, -0.72), (s * 0.2, 0, -0.44)], 0.05, shirt, 8), ball("hand", 0.06, (s * 0.2, 0, -0.42), skin)]
        parts += [pipe("leg", [(s * 0.09, 0, -1.27), (s * 0.13, -0.2, -1.4), (s * 0.12, -0.12, -1.78)], 0.075, trousers, 8), box("shoe", (0.13, 0.24, 0.1), (s * 0.12, -0.17, -1.84), shoe, 0.03)]
    parts += [pipe("harness", [(-0.17, -0.06, -1.24), (0, -0.19, -1.18), (0.17, -0.06, -1.24)], 0.03, mat("Paint", "DC2626"), 6)]
    join("Body", parts, (0, 0, 0))
