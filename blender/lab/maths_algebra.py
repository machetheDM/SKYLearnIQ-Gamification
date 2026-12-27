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
    """Room: open grassland with far hills. The ground is at z = 0 and is cut off at y = -0.92, so that a plane in front of it can show what is under it."""
    rnd = random.Random(21)
    join("Sky", [box("sky", (320, 0.1, 190), (0, 80, 40), mat("Flat", "CDE7F6"))])
    ground = [box("veld", (260, 84, 0.3), (0, 41.08, -0.17), mat("Matte", "C2B062")), box("track", (260, 1.9, 0.02), (0, 0.05, -0.012), mat("Matte", "CDB98A")), box("soil", (260, 84, 30), (0, 41.1, -15.3), mat("Matte", "A47E52"))]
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


# ---- the hall with the crates ---------------------------------------------------------------------------------------------
@model
def AlgebraHall():
    """Room: the packing hall of a fresh produce market. The floor is at z = 0 and the back wall is 14 units away. 1 unit is 50 cm."""
    rnd = random.Random(8)
    floor, stripe, wall, steel = mat("Matte", "BFC4C9"), mat("Matte", "F2C230"), mat("Matte", "DDE6EC"), mat("Matte", "8A98A5")
    join("Floor", [box("floor", (120, 60, 0.2), (0, 0, -0.1), floor)] + [box("stripe", (0.16, 40, 0.01), (x, -6, 0.004), stripe) for x in (-13, 13)] + [box("stripe", (26.2, 0.16, 0.01), (0, 11, 0.004), stripe)])
    parts = [box("wall", (120, 0.4, 24), (0, 14.4, 12), wall), box("skirt", (120, 0.5, 2.2), (0, 14.3, 1.1), mat("Matte", "5E7F95"))] + [box("post", (0.5, 0.6, 24), (x, 14.1, 12), steel) for x in range(-36, 37, 9)]
    for x in (-13.5, 13.5):
        parts += [box("frame", (6.4, 0.3, 8.2), (x, 14.0, 4.1), mat("Matte", "44525E"))] + [box("slat", (5.8, 0.2, 0.62), (x, 13.85, 0.4 + 0.68 * i), mat("Matte", "A9B7C2")) for i in range(11)]
    join("Hall", parts)
    goods = []
    for x, y, n, c in ((-6.5, 12.4, 3, "6BA84F"), (-3.6, 12.6, 4, "C0392B"), (4.2, 12.5, 3, "E08A2C"), (7.0, 12.3, 5, "8E5BA6"), (-20, 11, 4, "D9A93A"), (20, 11, 4, "6BA84F")):
        goods.append(box("pallet", (2.4, 2.0, 0.3), (x, y, 0.15), WOOD))
        for i in range(n):
            goods += [box("crate", (1.1, 1.8, 0.62), (x + s * 0.58, y, 0.62 + i * 0.66), mat("Matte", ("3F6E8C", "2F5870")[i % 2]), 0.03) for s in (-1, 1)]
        for _ in range(16):
            goods.append(from_bmesh("fruit", lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=0.22), mat("Matte", c), at=(x + rnd.uniform(-0.9, 0.9), y + rnd.uniform(-0.7, 0.7), 0.66 * n + 0.38), smooth=True))
    join("Goods", goods)


@model
def AlgebraPallet():
    """A wooden pallet, 1 by 1. Stretch the part Wood. Its top is at z = 0.24."""
    join("Wood", [box("board", (0.13, 1.0, 0.05), (-0.435 + 0.174 * i, 0, 0.215), WOOD, 0.006) for i in range(6)] + [box("beam", (1.0, 0.09, 0.14), (0, y, 0.12), mat("Matte", "9A7244")) for y in (-0.44, 0, 0.44)] + [box("foot", (1.0, 0.09, 0.05), (0, y, 0.025), WOOD) for y in (-0.44, 0, 0.44)], (0, 0, 0))


# ---- the sewing room ------------------------------------------------------------------------------------------------------
@model
def AlgebraSewing():
    """Room: a wall in a sewing room, on which cloths of about 5 to 14 units wide hang from the origin. 1 unit is 10 cm."""
    rnd = random.Random(5)
    wall, rail, wood = mat("Matte", "EFE7DA"), mat("Matte", "D9CDB8"), WOOD
    join("Wall", [box("wall", (120, 0.4, 70), (5, 0.6, 5), wall)] + [box("plank", (120, 0.05, 0.05), (5, 0.38, z), rail) for z in range(-26, 40, 3)])
    shelf = []
    for x0 in (-15.5, 19.5):
        shelf += [box("shelf", (9, 2.2, 0.25), (x0, -0.6, z), wood, 0.03) for z in (1, 6.5, 12)]
        for z in (1.12, 6.62, 12.12):
            for i in range(5):
                c, h = mat("Matte", rnd.choice(("1E3A8A", "8C2F39", "2F7A5B", "C98A2B", "6B3FA0", "C2553A"))), rnd.uniform(3.2, 4.2)
                shelf += [tube("roll", 0.62, h, (x0 - 3.4 + 1.7 * i, -0.6, z + h / 2), c, seg=14), tube("core", 0.16, h + 0.3, (x0 - 3.4 + 1.7 * i, -0.6, z + h / 2 + 0.05), mat("Matte", "E9DFC8"), seg=8)]
    join("Shelves", shelf)
    join("Table", [box("top", (90, 7, 0.4), (5, -3, -4.6), wood, 0.05), box("under", (90, 6.6, 24), (5, -2.6, -16.8), mat("Matte", "9A7244"))])


# ---- the balance with weights and balloons ----------------------------------------------------------------------------------
@model
def AlgebraBalance():
    """A shop balance with its pans on top. The beam turns about y at (0, 0, 2.2), and its ends are 3 units from the middle."""
    body, dark = mat("Paint", "1F6F6B"), mat("Matte", "23262B")
    join("Base", [box("foot", (4.2, 1.8, 0.35), (0, 0, 0.18), body, 0.08), lathe("post", [(0, 0.3), (0.62, 0.3), (0.34, 1.2), (0.26, 2.2), (0, 2.3)], body, seg=20), box("plate", (1.5, 0.08, 0.7), (0, -0.92, 0.18), mat("Matte", "0F4744"), 0.0)] + [tube("rubber", 0.2, 0.08, (x, y, 0.02), dark, seg=10) for x in (-1.8, 1.8) for y in (-0.6, 0.6)])
    join("Beam", [box("beam", (6.1, 0.26, 0.24), (0, 0, 2.2), BRASS, 0.05), tube("axle", 0.26, 0.6, (0, 0, 2.2), STEEL, axis="Y", seg=18)] + [tube("pin", 0.13, 0.5, (x, 0, 2.2), STEEL, axis="Y", seg=12) for x in (-3, 3)], (0, 0, 2.2))


@model
def AlgebraPan():
    """A pan of the balance. The pin of the beam is the origin, and the pan's top is at z = 0.62."""
    join("Pan", [tube("stem", 0.08, 0.6, (0, 0, 0.3), STEEL, seg=10), lathe("pan", [(0, 0.54), (1.15, 0.54), (1.3, 0.72), (1.24, 0.74), (1.1, 0.62), (0, 0.62)], STEEL, seg=32)], (0, 0, 0))


@model
def AlgebraBalloon():
    """A balloon on a string that lifts exactly as much as one weight pulls down. The string's foot is the origin and it is 2 units long."""
    red = mat("Paint", "E11D48")
    skin = lathe("skin", [(0, 1.98), (0.06, 2.0), (0.05, 2.06), (0.22, 2.24), (0.4, 2.55), (0.43, 2.8), (0.34, 3.05), (0.18, 3.17), (0, 3.2)], red, seg=20)
    join("Balloon", [skin, ball("shine", 0.05, (-0.2, -0.32, 2.9), WHITE)], (0, 0, 2))
    join("String", [tube("string", 0.012, 2.0, (0, 0, 1.0), mat("Matte", "475569"), seg=5)], (0, 0, 0))


# ---- roads that meet --------------------------------------------------------------------------------------------------------
@model
def AlgebraMap():
    """Room: farmland seen from a hill, 1 unit is 1 km. The middle, 9 units each way, stays clear for the roads."""
    rnd = random.Random(31)
    ground = [box("land", (160, 120, 0.4), (0, 14, -0.24), mat("Matte", "A9BE77"))]
    fields = ("B9C77F", "9DB56A", "C6C184", "93AD62", "B2BF74")
    for i in range(-5, 6):
        for j in range(-3, 6):
            ground.append(box("field", (6.6, 5.6, 0.02), (i * 7 + rnd.uniform(-0.2, 0.2), j * 6 + 1, -0.035), mat("Matte", rnd.choice(fields))))
    join("Ground", ground)
    trees, homes = [], []
    for _ in range(70):
        x, y = rnd.uniform(-26, 26), rnd.uniform(-11, 30)
        if abs(x) < 9.6 and -8 < y < 9.6:
            continue
        h = rnd.uniform(0.7, 1.3)
        trees += [tube("trunk", 0.05, h * 0.5, (x, y, h * 0.25), mat("Matte", "5F4A34"), seg=5), from_bmesh("leaf", lambda bm, h=h: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=h * 0.4), mat("Matte", rnd.choice(("4E7F3A", "5C8C3F", "6A9145"))), at=(x, y, h * 0.7))]
    for x, y in ((-12, 11), (-10.6, 12.4), (-13.4, 12.6), (11.5, 11.4), (13, 12.6), (12.4, -4), (-12.6, -2), (-13.9, -0.6), (3, 13), (4.6, 13.8), (1.6, 14)):
        roof = side_profile("roof", [(-0.62, 0), (0.62, 0), (0, 0.42)], 1.1, mat("Matte", rnd.choice(("9A4B33", "7D8A95", "A65A3C"))), bevel=0.01)
        roof.location = (x, y, 0.55)
        homes += [box("house", (1.05, 0.95, 0.55), (x, y, 0.27), mat("Matte", rnd.choice(("EFE6D6", "E7D9C2", "DDE4E8")))), roof]
    join("Trees", trees)
    join("Homes", homes)
    join("Hills", [algebra_koppie(x, y, w, h, mat("Matte", c), rnd) for x, y, w, h, c in ((-38, 58, 18, 9, "8FA06A"), (0, 66, 24, 8, "9CAA78"), (36, 60, 19, 10, "87996A"))] + [box("sky", (300, 0.1, 170), (0, 84, 30), mat("Flat", "CDE7F6"))])


@model
def AlgebraTaxi():
    """A white minibus taxi, about 1.2 units long. Its nose points to +X and its middle is the origin."""
    white, glass, dark, yellow = mat("Paint", "F8FAFC"), mat("Matte", "22303F"), mat("Matte", "1B1E22"), mat("Paint", "F5B81C")
    parts = [side_profile("body", [(-0.6, 0.1), (0.58, 0.1), (0.6, 0.3), (0.46, 0.36), (0.32, 0.58), (-0.58, 0.58), (-0.6, 0.5)], 0.5, white, bevel=0.03)]
    parts += [box("side", (0.24, 0.512, 0.16), (x, 0, 0.46), glass, 0.0) for x in (-0.42, -0.14, 0.13)] + [box("band", (1.16, 0.512, 0.05), (-0.01, 0, 0.27), yellow)]
    def slanted(bm):
        bmesh.ops.create_cube(bm, size=1)
        bmesh.ops.scale(bm, vec=(0.02, 0.42, 0.24), verts=bm.verts)
        bmesh.ops.rotate(bm, matrix=Matrix.Rotation(math.radians(-32), 3, "Y"), verts=bm.verts)
    screen = from_bmesh("screen", slanted, glass, at=(0.4, 0, 0.47))
    parts += [screen] + [tube("wheel", 0.11, 0.08, (x, y, 0.11), dark, axis="Y", seg=12) for x in (-0.36, 0.36) for y in (-0.22, 0.22)] + [ball("lamp", 0.035, (0.59, y, 0.24), LAMP) for y in (-0.17, 0.17)]
    join("Taxi", parts, (0, 0, 0))


@model
def AlgebraFlag():
    """A flag that marks a place on the map. Its foot is the origin, and it is 1.7 units high."""
    join("Pole", [tube("pole", 0.035, 1.7, (0, 0, 0.85), STEEL, seg=8), lathe("foot", [(0, 0), (0.18, 0), (0.18, 0.05), (0.05, 0.09), (0, 0.09)], mat("Matte", "334155"), seg=14)], (0, 0, 0))
    join("Cloth", [side_profile("cloth", [(0.03, 1.15), (0.85, 1.4), (0.03, 1.68)], 0.03, mat("Paint", "E11D48"), bevel=0.005)], (0, 0, 0))


# ---- the block and the pit, and the shared bus --------------------------------------------------------------------------------
@model
def AlgebraYard():
    """Room: the far side of a school yard. The lab draws the ground up to 8 units back; from there it goes on at z = 0."""
    rnd = random.Random(17)
    grass, wall, roofs, glass, white = mat("Matte", "9DB86A"), mat("Matte", "E9D3B4"), mat("Matte", "9A4B33"), mat("Matte", "4B6E8A"), mat("Matte", "FBF7EE")
    join("Far", [box("sky", (320, 0.1, 190), (0, 90, 40), mat("Flat", "CBE6F5")), box("grass", (260, 82, 0.3), (0, 49, -0.15), grass), box("path", (260, 2.2, 0.02), (0, 19, 0.01), mat("Matte", "D9CFBD"))])
    school = [box("wall", (34, 5, 4.6), (2, 26, 2.3), wall), box("skirt", (34.1, 5.1, 0.9), (2, 26, 0.45), roofs), box("roof", (35.6, 7, 0.35), (2, 25.6, 4.75), mat("Matte", "7D8A95"))]
    for i in range(8):
        x = -12.2 + i * 4.06
        school += [box("frame", (2.3, 0.1, 1.7), (x, 23.48, 2.5), white), box("pane", (2.0, 0.14, 1.4), (x, 23.46, 2.5), glass), box("bar", (0.08, 0.18, 1.4), (x, 23.45, 2.5), white), tube("post", 0.13, 4.6, (x + 2.03, 22.3, 2.3), white, seg=8)]
    join("School", school)
    join("Koppies", [algebra_koppie(x, y, w, h, mat("Matte", c), rnd) for x, y, w, h, c in ((-40, 66, 18, 10, "8D8A5C"), (6, 74, 26, 11, "98946A"), (44, 66, 18, 9, "868457"))])
    trees = []
    for x, y, h in ((-19, 17, 5.5), (-24, 25, 6.5), (23, 18, 6), (29, 27, 7), (-15, 30, 7)):
        trees += algebra_tree(x, y, h, mat("Matte", rnd.choice(("4E7F3A", "5C8C3F"))), mat("Matte", "5F4A34"), rnd)
    join("Trees", trees)


@model
def AlgebraPupil():
    """A learner as a simple figure, 1 unit high. The part Coat takes a colour."""
    join("Coat", [lathe("coat", [(0, 0), (0.17, 0), (0.2, 0.08), (0.15, 0.55), (0.08, 0.66), (0, 0.68)], mat("Matte", "2563EB"), seg=10)], (0, 0, 0))
    join("Head", [from_bmesh("head", lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=0.155), mat("Matte", "7A4B2E"), at=(0, 0, 0.8), smooth=True), from_bmesh("hair", lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=0.155), mat("Matte", "1D1715"), at=(0, 0.03, 0.845), smooth=True)], (0, 0, 0))
