"""Models that only the Mathematics activities of the topic Algebra need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


def algebra_bush(x, y, z, size, m, rnd, count=5):
    """A loose round bush, or the crown of a tree."""
    parts = []
    for _ in range(count):
        r = size * rnd.uniform(0.45, 0.62)
        parts.append(from_bmesh("leaf", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=r), m,
                                at=(x + rnd.uniform(-0.5, 0.5) * size, y + rnd.uniform(-0.4, 0.4) * size, z + rnd.uniform(-0.25, 0.3) * size)))
    return parts


def algebra_tree(x, y, h, m, bark, rnd):
    return [tube("trunk", h * 0.05, h * 0.6, (x, y, h * 0.3), bark, seg=7, top=h * 0.03)] + algebra_bush(x, y, h * 0.75, h * 0.42, m, rnd)


# ---- the tiled stoep ----------------------------------------------------------------------------------------------------
@model
def AlgebraStoep():
    """Room: the stoep of a house. 1 unit is 30 cm, a small tile. The floor is at z = 0 and the wall stands 11 units back."""
    rnd = random.Random(4)
    floor, edge, wall, white = mat("Matte", "C9C2B4"), mat("Matte", "B4AC9C"), mat("Matte", "F1E4CC"), mat("Matte", "FBF7EE")
    parts = [box("slab", (70, 40, 0.3), (5, 2, -0.15), floor)]
    parts += [box("line", (0.06, 40, 0.01), (x, 2, 0.003), edge) for x in range(-28, 40, 8)] + [box("line", (70, 0.06, 0.01), (5, y, 0.003), edge) for y in (-10, -2, 6)]
    parts += [box("grass", (120, 26, 0.3), (5, -26, -0.6), mat("Matte", "7DA453"))]
    join("Floor", parts)
    house = [box("wall", (60, 0.6, 9.5), (5, 11.2, 4.6), wall), box("skirt", (60, 0.7, 1.3), (5, 11.1, 0.65), mat("Matte", "9A4B33"))]
    # A painted band of steps and diamonds, as on many decorated homesteads.
    for i, x in enumerate(range(-22, 33, 2)):
        if 1.2 < x < 6.8:
            continue
        m = mat("Matte", ("2F6DB5", "E8B23A", "2E8B57")[i % 3])
        house += [box("step", (1.6, 0.06, 0.35), (x, 10.86, 1.75), m), box("step", (1.0, 0.06, 0.35), (x, 10.86, 2.1), m), box("step", (0.4, 0.06, 0.35), (x, 10.86, 2.45), m)]
    house += [box("line", (60, 0.07, 0.12), (5, 10.85, 1.45), mat("Matte", "23262B")), box("line", (60, 0.07, 0.12), (5, 10.85, 2.75), mat("Matte", "23262B"))]
    join("House", house)
    things = [box("frame", (3.8, 0.3, 7.2), (4, 10.8, 3.6), white), box("door", (3.2, 0.2, 6.9), (4, 10.7, 3.45), mat("Paint", "1F6F6B"), 0.03)]
    things += [box("panel", (1.2, 0.1, 2.4), (4 + s * 0.75, 10.58, z), mat("Paint", "2A8580"), 0.03) for s in (-1, 1) for z in (1.8, 5.0)] + [ball("knob", 0.12, (5.3, 10.55, 3.3), BRASS)]
    for x in (-7, 14):
        things += [box("frame", (5.4, 0.3, 3.8), (x, 10.8, 5.2), white), box("pane", (4.9, 0.2, 3.3), (x, 10.7, 5.2), mat("Matte", "4B6E8A")), box("bar", (0.12, 0.3, 3.3), (x, 10.65, 5.2), white), box("sill", (5.8, 0.6, 0.18), (x, 10.65, 3.25), white)]
    join("Openings", things)
    pots = []
    for x, y, s in ((-1.6, 9.5, 1.0), (9.4, 9.5, 1.15), (-12.5, 9.4, 1.3), (19.5, 9.4, 1.2)):
        pots += [lathe("pot", [(0, 0), (0.6 * s, 0), (0.85 * s, 1.3 * s), (0.95 * s, 1.3 * s), (0.95 * s, 1.5 * s), (0.75 * s, 1.5 * s), (0.7 * s, 1.3 * s), (0, 1.3 * s)], mat("Matte", "B4552D"), at=(x, y, 0), seg=20)]
        pots += algebra_bush(x, y, 2.2 * s, 1.5 * s, mat("Matte", rnd.choice(("4E7F3A", "5C8C3F"))), rnd, 4)
    join("Pots", pots)


def algebra_tile(name, face, inlay, dark):
    """A square tile of 1 by 1 with a joint around it. Stretch the part Tile to its real size."""
    t = 0.18
    join(name, [box("body", (0.97, 0.97, t), (0, 0, t / 2), face, 0.012), box("inlay", (0.74, 0.74, 0.012), (0, 0, t + 0.002), dark), box("inlay", (0.68, 0.68, 0.016), (0, 0, t + 0.004), inlay)], (0, 0, 0))


@model
def AlgebraTileLarge():
    """The large floor tile, x by x."""
    algebra_tile("Tile", mat("Matte", "C8623A"), mat("Matte", "D97B52"), mat("Matte", "9E4524"))


@model
def AlgebraTileStrip():
    """The strip, 1 by x. It is x long in the direction away from the viewer."""
    algebra_tile("Tile", mat("Matte", "2F6DB5"), mat("Matte", "5A93D6"), mat("Matte", "1F4E87"))


@model
def AlgebraTileSmall():
    """The small tile, 1 by 1."""
    algebra_tile("Tile", mat("Matte", "E8B23A"), mat("Matte", "F6CF6E"), mat("Matte", "B98316"))


# ---- the valley and its water level ---------------------------------------------------------------------------------------
def algebra_koppie(x, y, w, h, m, rnd):
    """A flat-topped hill, w wide and h high, with a rough outline."""
    def build(bm):
        n, rings = 14, []
        for t, r in ((0, 1), (0.45, 0.74), (0.8, 0.5), (1, 0.4)):
            rings.append([bm.verts.new((math.cos(i * math.tau / n) * w * r * rnd.uniform(0.93, 1.07), math.sin(i * math.tau / n) * w * 0.6 * r * rnd.uniform(0.93, 1.07), h * t)) for i in range(n)])
        for a, b in zip(rings, rings[1:]):
            for i in range(n):
                bm.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))
        bm.faces.new(rings[-1])
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return from_bmesh("koppie", build, m, at=(x, y, 0))


def algebra_aloe(x, y, z, s):
    parts = [tube("stem", 0.12 * s, 0.9 * s, (x, y, z + 0.45 * s), mat("Matte", "7A6248"), seg=7)]
    for i in range(11):
        a, r = i * 2.4, 0.75 * s
        parts.append(pipe("leaf", [(x, y, z + 0.85 * s), (x + math.cos(a) * r * 0.6, y + math.sin(a) * r * 0.6, z + (1.15 + 0.03 * i) * s), (x + math.cos(a) * r, y + math.sin(a) * r, z + (1.0 + 0.06 * i) * s)], 0.055 * s, mat("Matte", "5E8C5A"), seg=5))
    parts.append(tube("flower", 0.09 * s, 0.7 * s, (x, y, z + 1.75 * s), mat("Matte", "E2542B"), seg=7, top=0.02 * s))
    return parts


@model
def AlgebraKloof():
    """Room: hills behind a valley that the lab draws itself. The banks of the valley are 5 units high, and it ends 16 units back."""
    rnd = random.Random(9)
    join("Sky", [box("sky", (320, 0.1, 190), (0, 90, 40), mat("Flat", "CBE6F5"))])
    join("Veld", [box("veld", (260, 70, 1), (0, 51, 4.5), mat("Matte", "B7A65A")), box("bank", (260, 1, 60), (0, 16.6, -25), mat("Matte", "8C6B43"))])
    hills = [algebra_koppie(x, y, w, h, mat("Matte", c), rnd) for x, y, w, h, c in ((-34, 62, 20, 15, "8D7A55"), (4, 70, 26, 12, "9A875F"), (38, 60, 17, 17, "857350"), (-9, 46, 9, 9, "7F7A48"), (20, 44, 8, 8.5, "88824E"))]
    for h in hills:
        h.location.z = 4
    join("Koppies", hills)
    plants = []
    for x, y, s in ((-12, 20, 1.5), (-7.5, 23, 1.2), (8.5, 21, 1.6), (13, 24, 1.3), (17, 19, 1.4), (-17, 22, 1.5)):
        plants += algebra_aloe(x, y, 5, s)
    for x, y, h in ((-22, 30, 6), (-3, 31, 5), (12, 33, 6.5), (26, 28, 5.5), (3.5, 36, 5)):
        plants += [o for o in algebra_tree(x, y, h, mat("Matte", rnd.choice(("6E7F35", "5C7331"))), mat("Matte", "5F4A34"), rnd)]
        for o in plants[-6:]:
            o.location.z += 5
    join("Plants", plants)


@model
def AlgebraReeds():
    """Reeds that stand at the edge of the water. Their foot is the origin."""
    rnd = random.Random(3)
    parts = []
    for i in range(12):
        x, y, h = rnd.uniform(-0.28, 0.28), rnd.uniform(-0.3, 0.3), rnd.uniform(0.6, 1.1)
        parts.append(pipe("reed", [(x, y, -0.15), (x * 1.2, y, h * 0.6), (x * 1.7, y * 1.2, h)], 0.018, mat("Matte", rnd.choice(("5E8C3A", "79A349"))), seg=4))
        if i % 3 == 0:
            parts.append(tube("head", 0.035, 0.2, (x * 1.7, y * 1.2, h), mat("Matte", "7A4A26"), seg=6))
    join("Reeds", parts, (0, 0, 0))


@model
def AlgebraHippo():
    """A hippo that lies in the water, seen from the side. The water comes to z = 0, and its nose points to -X."""
    skin, dark, pink = mat("Matte", "8B7580"), mat("Matte", "3B3035"), mat("Matte", "C79A97")

    def egg(x, y, z, a, b, c, m):
        return from_bmesh("egg", lambda bm: (bmesh.ops.create_uvsphere(bm, u_segments=16, v_segments=10, radius=1), bmesh.ops.scale(bm, vec=(a, b, c), verts=bm.verts)), m, at=(x, y, z), smooth=True)
    parts = [egg(0.35, 0, -0.05, 0.85, 0.5, 0.42, skin), egg(-0.55, 0, 0.12, 0.42, 0.34, 0.3, skin), egg(-0.92, 0, 0.02, 0.3, 0.3, 0.23, skin), egg(-0.9, 0, -0.1, 0.28, 0.28, 0.12, pink)]
    for s in (-1, 1):
        parts += [egg(-0.42, s * 0.2, 0.42, 0.06, 0.05, 0.1, skin), egg(-0.66, s * 0.2, 0.36, 0.09, 0.08, 0.09, skin), ball("eye", 0.045, (-0.72, s * 0.25, 0.39), dark), ball("nose", 0.035, (-1.12, s * 0.12, 0.17), dark)]
    join("Body", parts, (0, 0, 0))


# ---- the tunnel, the giraffe and the flags ----------------------------------------------------------------------------------
def algebra_egg(x, y, z, a, b, c, m, turn=0.0, seg=14):
    """A stretched ball, turned about the y-axis by some degrees."""
    def build(bm):
        bmesh.ops.create_uvsphere(bm, u_segments=seg, v_segments=9, radius=1)
        bmesh.ops.scale(bm, vec=(a, b, c), verts=bm.verts)
        bmesh.ops.rotate(bm, matrix=Matrix.Rotation(math.radians(turn), 3, "Y"), verts=bm.verts)
    return from_bmesh("egg", build, m, at=(x, y, z), smooth=True)


@model
def AlgebraVeld():
    """Room: open grassland with far hills. The ground is at z = 0."""
    rnd = random.Random(21)
    join("Sky", [box("sky", (320, 0.1, 190), (0, 80, 40), mat("Flat", "CDE7F6"))])
    ground = [box("veld", (260, 110, 1), (0, 28, -0.52), mat("Matte", "C2B062")), box("track", (260, 2.6, 0.02), (0, 0.6, -0.012), mat("Matte", "CDB98A"))]
    for _ in range(46):
        x, y = rnd.uniform(-22, 22), rnd.uniform(3, 30)
        ground.append(tube("tuft", 0.16, rnd.uniform(0.3, 0.55), (x, y, 0.15), mat("Matte", rnd.choice(("A89A48", "B7A855", "8F9A4A"))), seg=5, top=0.02))
    join("Ground", ground)
    join("Koppies", [algebra_koppie(x, y, w, h, mat("Matte", c), rnd) for x, y, w, h, c in ((-36, 62, 18, 9, "97875C"), (0, 70, 24, 7.5, "A39465"), (40, 64, 19, 10, "8F8058"), (18, 48, 8, 4.5, "8C8752"), (-16, 50, 9, 5, "868250"))])
    trees = []
    for x, y, h in ((-13, 17, 4.2), (-9.4, 24, 4.6), (9.5, 20, 4.4), (14.5, 15, 4), (3, 30, 4.8), (20, 24, 5), (-20, 26, 5)):
        # Umbrella thorn trees: a flat crown on a bent trunk.
        trees += [pipe("trunk", [(x, y, 0), (x + 0.15, y, h * 0.45), (x - 0.1, y, h * 0.85)], h * 0.035, mat("Matte", "5F4A34"), seg=6), pipe("limb", [(x + 0.12, y, h * 0.45), (x + h * 0.25, y, h * 0.85)], h * 0.02, mat("Matte", "5F4A34"), seg=5)]
        trees += [algebra_egg(x + dx * h, y, h * (0.92 + dz), h * r, h * r * 0.8, h * 0.09, mat("Matte", rnd.choice(("6A7F3A", "5C7331"))), seg=10) for dx, dz, r in ((0, 0.04, 0.42), (-0.3, -0.02, 0.26), (0.3, -0.01, 0.28))]
    join("Trees", trees)


@model
def AlgebraTrain():
    """A blue and yellow train that runs to the right. Its nose is at x = 0 and its wheels stand on z = 0."""
    blue, yellow, glass, dark = mat("Paint", "1D4ED8"), mat("Paint", "F5B81C"), mat("Matte", "22303F"), mat("Matte", "2A2E34")
    parts = []
    for k, x in enumerate((-0.75, -2.25, -3.75)):
        if k == 0:
            nose = side_profile("nose", [(-1.42, 0.12), (-0.02, 0.12), (0, 0.3), (-0.22, 0.62), (-0.4, 0.74), (-1.42, 0.74)], 0.5, blue, bevel=0.03)
            parts += [nose, box("screen", (0.16, 0.4, 0.16), (-0.24, 0, 0.55), glass, 0.02), box("band", (1.3, 0.515, 0.09), (-0.76, 0, 0.26), yellow)]
        else:
            parts += [box("car", (1.42, 0.5, 0.62), (x, 0, 0.43), blue, 0.03), box("band", (1.4, 0.515, 0.09), (x, 0, 0.26), yellow)]
        for i in range(4):
            wx = x - 0.45 + i * 0.3
            if k or i < 3:
                parts.append(box("window", (0.2, 0.515, 0.17), (wx, 0, 0.55), glass))
        for dx in (-0.45, 0.4):
            parts += [tube("wheel", 0.09, 0.06, (x + dx + s * 0.1, y, 0.09), dark, axis="Y", seg=10) for s in (-1, 1) for y in (-0.2, 0.2)]
    join("Train", parts, (0, 0, 0))


@model
def AlgebraGiraffe():
    """A giraffe that walks to the right, 1 unit high. The top of its head is at x = 0, z = 1. Turn LegA and LegB about y to walk."""
    skin, spot, dark = mat("Matte", "E9C27A"), mat("Matte", "A4632B"), mat("Matte", "4A3426")
    parts = [algebra_egg(-0.3, 0, 0.475, 0.15, 0.062, 0.08, skin, 14), algebra_egg(-0.19, 0, 0.53, 0.07, 0.055, 0.085, skin)]
    parts += [pipe("neck", [(-0.2, 0, 0.5), (-0.13, 0, 0.66), (-0.065, 0, 0.92)], 0.034, skin, seg=9), algebra_egg(-0.03, 0, 0.925, 0.062, 0.027, 0.03, skin, 22), pipe("mane", [(-0.235, 0, 0.56), (-0.165, 0, 0.68), (-0.095, 0, 0.93)], 0.012, spot, seg=5)]
    parts += [pipe("horn", [(-0.055, s * 0.016, 0.94), (-0.06, s * 0.02, 0.99)], 0.006, dark, seg=5) for s in (-1, 1)] + [ball("tip", 0.0095, (-0.06, s * 0.02, 0.991), dark) for s in (-1, 1)] + [algebra_egg(-0.085, s * 0.035, 0.935, 0.022, 0.006, 0.012, skin, 10, 8) for s in (-1, 1)] + [ball("eye", 0.0075, (-0.03, s * 0.0265, 0.94), dark) for s in (-1, 1)]
    parts.append(pipe("tail", [(-0.44, 0, 0.47), (-0.47, 0, 0.38), (-0.465, 0, 0.28)], 0.007, dark, seg=5))
    rnd = random.Random(2)
    for x, z, r in ((-0.38, 0.47, 0.03), (-0.31, 0.5, 0.034), (-0.32, 0.43, 0.026), (-0.24, 0.47, 0.032), (-0.25, 0.54, 0.022), (-0.185, 0.555, 0.026), (-0.172, 0.49, 0.022), (-0.41, 0.42, 0.018)):
        parts += [algebra_egg(x, s * 0.052, z, r, 0.014, r * 0.9, spot, rnd.uniform(0, 60), 8) for s in (-1, 1)]
    for t in (0.18, 0.36, 0.54, 0.72, 0.88):
        x, z = (-0.2 + 0.07 * t / 0.45, 0.5 + 0.16 * t / 0.45) if t < 0.45 else (-0.13 + 0.065 * (t - 0.45) / 0.55, 0.66 + 0.26 * (t - 0.45) / 0.55)
        parts += [algebra_egg(x, s * 0.026, z, 0.017, 0.011, 0.02, spot, rnd.uniform(0, 60), 8) for s in (-1, 1)]
    join("Body", parts, (0, 0, 0))
    for name, x, ys in (("LegA", -0.19, (-0.035, 0.03)), ("LegB", -0.38, (-0.035, 0.03))):
        legs = []
        for i, y in enumerate(ys):
            dx = (0.03, -0.03)[i]
            legs += [pipe("leg", [(x, y, 0.47), (x + dx * 0.5, y, 0.24), (x + dx, y, 0.02)], 0.0165, skin, seg=7), tube("hoof", 0.02, 0.03, (x + dx, y, 0.015), dark, seg=8)]
        join(name, legs, (x, 0, 0.47))


@model
def AlgebraGirl():
    """A learner in a school uniform who stretches one arm up. Her fingertips are at x = 0, z = 1. Turn LegA and LegB about y to walk."""
    skin, shirt, skirt, hair, shoe = mat("Matte", "7A4B2E"), mat("Matte", "F6F6F2"), mat("Matte", "1F3A6E"), mat("Matte", "1D1715"), mat("Matte", "17191D")
    parts = [lathe("skirt", [(0, 0.3), (0.1, 0.3), (0.062, 0.47), (0, 0.47)], skirt, at=(-0.06, 0, 0), seg=14), lathe("shirt", [(0, 0.46), (0.06, 0.46), (0.068, 0.58), (0.05, 0.655), (0, 0.665)], shirt, at=(-0.06, 0, 0), seg=14)]
    parts += [tube("neck", 0.02, 0.05, (-0.06, 0, 0.67), skin, seg=8), algebra_egg(-0.055, 0, 0.74, 0.048, 0.046, 0.058, skin), algebra_egg(-0.064, 0, 0.757, 0.051, 0.05, 0.053, hair), ball("bun", 0.026, (-0.085, 0, 0.815), hair)]
    parts += [ball("eye", 0.006, (-0.012, s * 0.018, 0.745), hair) for s in (-1, 1)]
    parts += [pipe("sleeve", [(-0.06, -0.055, 0.63), (-0.035, -0.075, 0.7)], 0.026, shirt, seg=8), pipe("arm", [(-0.04, -0.074, 0.69), (-0.01, -0.07, 0.83), (0, -0.05, 0.96)], 0.0155, skin, seg=7), algebra_egg(0, -0.048, 0.972, 0.012, 0.016, 0.028, skin, 0, 8)]
    parts += [pipe("sleeve", [(-0.06, 0.055, 0.63), (-0.075, 0.075, 0.56)], 0.026, shirt, seg=8), pipe("arm", [(-0.073, 0.074, 0.565), (-0.07, 0.085, 0.46), (-0.04, 0.085, 0.37)], 0.0155, skin, seg=7)]
    join("Body", parts, (0, 0, 0))
    for name, y in (("LegA", -0.032), ("LegB", 0.032)):
        join(name, [pipe("leg", [(-0.06, y, 0.32), (-0.06, y, 0.04)], 0.019, skin, seg=7), box("sock", (0.044, 0.044, 0.09), (-0.06, y, 0.08), shirt, 0.01), box("shoe", (0.085, 0.045, 0.04), (-0.045, y, 0.02), shoe, 0.012)], (-0.06, y, 0.32))
