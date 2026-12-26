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


@model
def FinancePump():
    """A solar pump on a farm: a panel on a post, a water tank on a stand and two rows of vines. 3,6 m wide. Its middle is the origin. Water is the flow from the tank's pipe."""
    steel, wood, soil, leaf, grape = STEEL, mat("Matte", "7A5638"), mat("Matte", "A9764A"), mat("Matte", "4D8B3B"), mat("Matte", "6B2F7A")
    tank = [lathe("tank", [(0, 1.3), (0.62, 1.3), (0.65, 1.36), (0.65, 2.3), (0.6, 2.4), (0.25, 2.6), (0.2, 2.68), (0, 2.68)], mat("Paint", "2F7D5B"), at=(-0.95, 0.2, 0), seg=26)]
    tank += [tube("ring", 0.665, 0.05, (-0.95, 0.2, z), mat("Paint", "276B4D"), seg=26) for z in (1.6, 1.85, 2.1)]
    stand = [box("top", (1.45, 1.45, 0.08), (-0.95, 0.2, 1.26), wood)] + [box("leg", (0.1, 0.1, 1.24), (-0.95 + a * 0.6, 0.2 + b * 0.6, 0.62), wood) for a in (-1, 1) for b in (-1, 1)] + [box("rail", (1.2, 0.05, 0.08), (-0.95, -0.4, 0.62), wood)]
    join("Tank", tank + stand + [pipe("pipe", [(-0.3, 0.05, 1.45), (-0.12, 0.0, 1.4), (-0.1, 0, 0.75)], 0.045, steel, 8)])
    join("Water", [pipe("water", [(-0.1, 0, 0.75), (-0.1, 0, 0.12)], 0.035, mat("Glass", "4DB6E8"), 8)])
    panel = [tube("post", 0.05, 1.5, (0.95, 0.35, 0.75), steel, seg=10)]
    face = [box("frame", (1.5, 0.06, 1.0), (0, 0, 0), WHITE, 0.01)] + [box("cell", (0.33, 0.03, 0.44), (-0.54 + 0.36 * a, -0.03, -0.235 + 0.47 * b), mat("Paint", "1E3A6E")) for a in range(4) for b in range(2)]
    for p in face:
        x, y, z = p.location
        t = math.radians(-35)
        p.location = (0.95 + x, 0.3 + y * math.cos(t) - z * math.sin(t), 1.62 + y * math.sin(t) + z * math.cos(t))
        p.rotation_euler[0] = t
    join("Panel", panel + face)
    vines = [box("bed", (3.6, 1.0, 0.08), (0, -0.55, 0.04), soil, 0.02)]
    for x in (0.25, 0.85, 1.45):
        vines += [tube("stem", 0.03, 0.55, (x, -0.55, 0.33), wood, seg=6), ball("leaf", 0.2, (x, -0.55, 0.68), leaf), ball("leaf", 0.15, (x + 0.17, -0.58, 0.6), leaf), ball("leaf", 0.15, (x - 0.17, -0.53, 0.62), leaf)]
    join("Vines", vines)
    join("Grapes", [ball("grape", 0.05, (x + dx, -0.74, 0.52 - dz), grape) for x in (0.25, 0.85, 1.45) for dx, dz in ((-0.05, 0), (0.05, 0), (0, 0.07))])
