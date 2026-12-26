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


@model
def FinanceTrailer():
    """A white food trailer, 2,9 m long, facing the viewer. Its middle is the origin and its wheels stand on z = 0. Shut is the closed window. Hatch and Food show when it is open."""
    white, red, glass = mat("Paint", "F8F4EA"), mat("Paint", "C2410C"), mat("Matte", "2B3A4A")
    parts = [box("body", (2.9, 1.5, 1.55), (0, 0, 1.3), white, 0.1), box("band", (2.92, 1.52, 0.28), (0, 0, 0.72), red, 0.04), box("roof", (2.7, 1.35, 0.1), (0, 0, 2.1), red, 0.03), box("vent", (0.35, 0.35, 0.2), (0.8, 0.1, 2.24), STEEL, 0.03), box("frame", (3.2, 1.2, 0.09), (0.1, 0, 0.48), DARK)]
    parts += [pipe("bar", [(1.6, 0, 0.48), (2.15, 0, 0.48)], 0.045, DARK, 8), tube("foot", 0.035, 0.45, (2.0, 0, 0.24), STEEL, seg=8), ball("hitch", 0.075, (2.17, 0, 0.5), STEEL), lettering("name", "KOTA & CHIPS", 0.24, (0, -0.79, 1.88), red)]
    parts += [t for y in (-0.72, 0.72) for t in (tube("tyre", 0.32, 0.2, (-0.15, y, 0.32), RUBBER, "Y", 22), tube("hub", 0.16, 0.22, (-0.15, y, 0.32), STEEL, "Y", 14))]
    join("Body", parts + [box("window", (1.9, 0.06, 0.66), (-0.1, -0.74, 1.4), glass), box("shelf", (2.0, 0.26, 0.05), (-0.1, -0.86, 1.04), STEEL, 0.01)])
    join("Shut", [box("shut", (1.94, 0.05, 0.7), (-0.1, -0.78, 1.4), mat("Paint", "E7DCC4"), 0.02)] + [box("line", (1.8, 0.02, 0.02), (-0.1, -0.81, 1.22 + 0.18 * n), mat("Matte", "B8AA8A")) for n in range(3)])
    hatch = []
    for n in range(8):
        a = box("strip", (0.25, 0.75, 0.04), (0, 0, 0), red if n % 2 else WHITE)
        a.data.transform(Matrix.Rotation(math.radians(18), 4, "X"))
        a.location = (-0.975 + n * 0.25, -1.1, 1.68)
        hatch.append(a)
    join("Hatch", hatch)
    skin, bread = mat("Matte", "7A4B2E"), mat("Matte", "D69A4E")
    cook = [ball("head", 0.14, (0.3, -0.8, 1.5), skin), ball("scarf", 0.145, (0.3, -0.77, 1.55), mat("Matte", "F2B441")), box("top", (0.36, 0.1, 0.24), (0.3, -0.76, 1.2), mat("Matte", "0F766E"), 0.04)] + [ball("eye", 0.017, (0.3 + s * 0.05, -0.93, 1.52), BLACK) for s in (-1, 1)]
    join("Food", cook + [t for x in (-0.85, -0.5, -0.15) for t in (box("bread", (0.2, 0.18, 0.13), (x, -0.88, 1.13), bread, 0.03), box("chips", (0.13, 0.11, 0.08), (x, -0.88, 1.22), mat("Matte", "F5C542"), 0.01))])


@model
def FinanceMarimba():
    """A marimba on a wooden stand, 2,5 wide and 1,1 high, facing the viewer. Its middle is the origin. Notes shows when the band plays."""
    wood, dark, beater = mat("Matte", "8A5A33"), mat("Matte", "5B3A22"), mat("Paint", "DC2626")
    parts = [box("rail", (2.5, 0.07, 0.09), (0, y, 0.9 + 0.6 * y), dark, 0.01) for y in (-0.3, 0.3)]
    parts += [box("leg", (0.09, 0.08, 0.9 + 0.6 * y), (s * 1.12, y, 0.45 + 0.3 * y), dark, 0.01) for s in (-1, 1) for y in (-0.3, 0.3)] + [box("foot", (0.09, 0.8, 0.08), (s * 1.12, 0, 0.12), dark, 0.01) for s in (-1, 1)]
    lean = math.radians(32)                                     # the bars lean towards the viewer, so that you can see them from the street
    colours = ("DC2626", "EA7A17", "F2B441", "16A34A", "0F766E", "2563EB")
    for n in range(10):
        x, wide = -1.03 + 0.229 * n, 0.95 - 0.05 * n
        bar = box("bar", (0.2, wide, 0.05), (0, 0, 0), mat("Paint", ("E0A45C", "C98542")[n % 2]), 0.012)
        bar.data.transform(Matrix.Rotation(lean, 4, "X"))
        bar.location = (x, 0, 0.98)
        parts += [bar, tube("pipe", 0.095, 0.7 - 0.04 * n, (x, -0.2, 0.8 - (0.7 - 0.04 * n) / 2), mat("Paint", colours[n % 6]), seg=12)]
    for a, b in (((-0.95, -0.7, 0.95), (-0.6, -0.12, 1.0)), ((0.6, -0.7, 0.95), (0.25, -0.12, 1.0))):
        parts += [pipe("stick", [a, b], 0.016, wood, 6), ball("beater", 0.055, b, beater)]
    join("Body", parts)
    note = mat("Paint", "7C3AED")
    notes = []
    for x, z in ((-0.7, 1.55), (0.05, 1.8), (0.75, 1.5)):
        notes += [ball("head", 0.085, (x, -0.1, z), note), box("stem", (0.03, 0.03, 0.42), (x + 0.075, -0.1, z + 0.2), note), box("flag", (0.17, 0.03, 0.07), (x + 0.14, -0.1, z + 0.39), note)]
    join("Notes", notes)


@model
def FinanceTractor():
    """A farm tractor in metres, 3,9 m long and 2,7 m high, facing right. Its wheels stand on z = 0. Rust1 to Rust3 show its age."""
    red, k, glass, rim = mat("Paint", "D62828"), mat("Paint", "2B2F36"), mat("Glass", "9CC3DD"), mat("Paint", "F2B441")
    parts = [box("bonnet", (1.65, 0.78, 0.62), (0.95, 0, 1.28), red, 0.1), box("grille", (0.08, 0.6, 0.5), (1.79, 0, 1.24), k, 0.02), box("belly", (2.5, 0.42, 0.4), (0.55, 0, 0.82), k, 0.04), box("axle", (0.18, 1.5, 0.16), (1.25, 0, 0.48), k), tube("rear axle", 0.13, 1.7, (-0.85, 0, 0.88), k, "Y", 12)]
    parts += [tube("exhaust", 0.045, 1.1, (0.65, 0.28, 2.0), k, seg=10), tube("cap", 0.06, 0.12, (0.65, 0.28, 2.55), STEEL, seg=10), box("step", (0.4, 0.3, 0.06), (0.05, -0.62, 0.72), k)] + [box("lamp", (0.05, 0.16, 0.12), (1.8, y, 1.45), LAMP, 0.02) for y in (-0.26, 0.26)]
    parts += [box("floor", (1.25, 1.2, 0.12), (-0.55, 0, 1.12), red, 0.03), box("back", (0.12, 1.1, 0.5), (-1.12, 0, 1.4), red, 0.03), box("roof", (1.5, 1.35, 0.13), (-0.52, 0, 2.62), red, 0.05), box("seat", (0.4, 0.45, 0.12), (-0.72, 0, 1.5), k, 0.03), box("rest", (0.1, 0.45, 0.5), (-0.92, 0, 1.78), k, 0.03)]
    parts += [pipe("post", [(x, y, 1.15), (x + dx, y, 2.58)], 0.035, k, 8) for x, dx in ((-1.12, 0.02), (0.08, -0.05)) for y in (-0.56, 0.56)] + [pipe("steer", [(0.0, 0, 1.45), (-0.2, 0, 1.78)], 0.025, k, 8), tube("wheel", 0.17, 0.03, (-0.22, 0, 1.8), k, seg=16), box("screen", (0.03, 1.02, 1.0), (0.06, 0, 2.05), glass)]
    for y in (-0.72, 0.72):
        parts += [box("guard", (1.05, 0.4, 0.1), (-0.85, y * 0.98, 1.83), red, 0.04), box("guard", (0.1, 0.4, 0.4), (-0.33, y * 0.98, 1.63), red, 0.03)]
        for x, r, w in ((-0.85, 0.88, 0.42), (1.25, 0.48, 0.28)):
            parts += [tube("tyre", r, w, (x, y, r), RUBBER, "Y", 28), tube("rim", r * 0.58, w + 0.03, (x, y, r), rim, "Y", 20), tube("hub", r * 0.2, w + 0.07, (x, y, r), STEEL, "Y", 12)]
            for n in range(14):
                a = n * math.tau / 14
                lug = box("lug", (0.09, w * 0.96, 0.07), (0, 0, 0), RUBBER)
                lug.data.transform(Matrix.Rotation(-a, 4, "Y"))
                lug.location = (x + r * math.cos(a), y, r + r * math.sin(a))
                parts.append(lug)
    join("Body", parts)

    def patch(name, spots, m):
        out = []
        for x, z, r in spots:
            ring = [(x + r * f * math.cos(i * math.tau / 9), z + r * 0.72 * f * math.sin(i * math.tau / 9)) for i, f in enumerate((1, 0.8, 1.05, 0.75, 1, 0.85, 1.1, 0.8, 0.9))]
            out.append(side_profile("patch", ring, 0.8, m, bevel=0.004))
        join(name, out)
    patch("Rust1", [(1.5, 1.12, 0.17), (0.55, 1.42, 0.13)], mat("Matte", "9A5B34"))
    patch("Rust2", [(1.0, 1.1, 0.2), (1.45, 1.45, 0.12)], mat("Matte", "8A4F2C"))
    patch("Rust3", [(0.4, 1.12, 0.18), (1.1, 1.45, 0.15), (0.75, 1.25, 0.12)], mat("Matte", "6F3D22"))
