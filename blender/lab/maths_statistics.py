"""Models that only the Mathematics activities of the topic Statistics need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


def leafy(x, y, h, leaf, bark, wide=1.0):
    """A round tree of height h."""
    parts = [tube("trunk", h * 0.045, h * 0.5, (x, y, h * 0.25), bark, seg=7, top=h * 0.03)]
    for dx, dy, dz, r in ((0, 0, 0.72, 0.27), (0.2, 0.05, 0.58, 0.2), (-0.21, 0.02, 0.6, 0.21), (0.03, -0.16, 0.56, 0.19)):
        parts.append(from_bmesh("leaf", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=h * r * wide), leaf, at=(x + dx * h * wide, y + dy * h, dz * h)))
    return parts


# ---- the netball court of a school. 1 unit is about 25 cm: a ball is 0,9 across
@model
def StatisticsCourt():
    """Room: a netball court behind a school, with its surface at z = 0 and the school building far behind."""
    court, line, grass, bark = mat("Matte", "6FA7A0"), mat("Matte", "F3F6F4"), mat("Matte", "86AC58"), mat("Matte", "6B4A2F")
    join("Ground", [box("grass", (700, 420, 0.2), (0, 120, -0.14), grass), box("court", (74, 40, 0.2), (0, 10, -0.1), court)]
         + [box("line", (74, 0.3, 0.02), (0, y, 0.012), line) for y in (-8, 29)] + [box("line", (0.3, 37, 0.02), (x, 10.5, 0.012), line) for x in (-36, -12, 12, 36)])
    wall, stripe, glass, roof = mat("Matte", "E9D8BD"), mat("Matte", "B4532E"), mat("Matte", "54758F"), mat("Matte", "8C4632")
    parts = [box("wall", (150, 14, 13), (0, 74, 6.5), wall), box("band", (150.2, 14.2, 1.4), (0, 74, 0.7), stripe), box("roof", (154, 18, 1.2), (0, 74, 13.6), roof)]
    for i in range(13):
        x = -66 + i * 11
        parts += [box("door", (3.4, 0.2, 8), (x, 66.95, 4), mat("Matte", "2F6C8F"))] if i % 4 == 1 else [box("window", (6, 0.2, 4), (x, 66.95, 7.4), glass), box("bar", (0.3, 0.3, 4), (x, 66.85, 7.4), WHITE), box("sill", (6.6, 0.5, 0.35), (x, 66.8, 5.2), WHITE)]
    join("School", parts)
    posts = []
    for s in (-1, 1):
        posts += [tube("post", 0.22, 12.2, (s * 27, 24, 6.1), mat("Paint", "F4F4EE"), seg=12), tube("foot", 1.3, 0.3, (s * 27, 24, 0.15), DARK, seg=20)]
        posts += [pipe("ring", [(s * 27 + 0.95 * math.cos(a * math.tau / 20) - s * 1.15, 24 + 0.95 * math.sin(a * math.tau / 20), 12) for a in range(21)], 0.09, mat("Paint", "E4572E"), 8)]
    join("Posts", posts)
    rnd, trees = random.Random(4), []
    for i, x in enumerate((-98, -84, 84, 97, 112, -114)):
        trees += leafy(x, 60 + rnd.uniform(-4, 6), rnd.uniform(20, 26), mat("Matte", ("4E7F3A", "5C8C3F", "44743A")[i % 3]), bark)
    join("Trees", trees)
    join("Hills", [from_bmesh("hill", lambda bm, w=w, h=h: (bmesh.ops.create_icosphere(bm, subdivisions=3, radius=1), bmesh.ops.scale(bm, vec=(w, 24, h), verts=bm.verts)), mat("Matte", c), at=(x, 190, -4), smooth=True) for x, w, h, c in ((-110, 95, 36, "8FAE8B"), (20, 120, 30, "9DB899"), (140, 90, 40, "86A684"))])
    join("Sky", [box("sky", (900, 0.1, 460), (0, 235, 100), mat("Flat", "CBE6F6"))])


@model
def StatisticsBeam():
    """A long balance beam with a mark at every whole number from 0 to 20. The top of the mark for 10 is the origin."""
    wood, edge = mat("Matte", "F3E7CF"), mat("Matte", "B9854C")
    join("Beam", [box("beam", (21.2, 1.3, 0.98), (0, 0, -0.51), wood, 0.05), box("under", (21.24, 1.34, 0.12), (0, 0, -0.96), edge, 0.02)]
         + [box("mark", (0.05, 0.02, 0.26 if (i % 2) else 0.34), (i - 10, -0.655, -0.15 if i % 2 else -0.19), mat("Matte", "334155")) for i in range(21)]
         + [box("end", (0.3, 1.36, 1.02), (s * 10.55, 0, -0.51), mat("Paint", "1D4ED8"), 0.04) for s in (-1, 1)], (0, 0, 0))


@model
def StatisticsPivot():
    """The stand under the beam. Its sharp top is the origin and it is 2,4 high. The part Cap shows a colour when the beam is level."""
    join("Stand", [side_profile("stand", [(-1.15, -2.2), (1.15, -2.2), (0.12, -0.04), (-0.12, -0.04)], 1.5, mat("Paint", "475569"), bevel=0.04), box("base", (3.0, 2.0, 0.22), (0, 0, -2.29), DARK, 0.05)], (0, 0, 0))
    join("Cap", [side_profile("cap", [(-0.52, -0.9), (0.52, -0.9), (0.1, -0.02), (-0.1, -0.02)], 1.56, mat("Paint", "DC2626"), bevel=0.03)], (0, 0, 0))


@model
def StatisticsNetball():
    """A netball of radius 0,45. The part Skin can have any colour."""
    from mathutils import Matrix
    join("Skin", [from_bmesh("ball", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=22, v_segments=14, radius=0.45), mat("Matte", "F8FAFC"), smooth=True)], (0, 0, 0))
    seams = []
    for turn, axis in ((0, "X"), (90, "X"), (90, "Y"), (45, "X")):
        o = pipe("seam", [(0.45 * math.cos(a * math.tau / 28), 0.45 * math.sin(a * math.tau / 28), 0) for a in range(29)], 0.017, mat("Matte", "1E3A5F"), 5)
        o.data.transform(Matrix.Rotation(math.radians(turn + 12), 4, axis))
        seams.append(o)
    join("Seams", seams, (0, 0, 0))


# ---- a taxi rank on top of a painted wall. 1 unit is about 1 m
@model
def StatisticsRank():
    """Room: a street at z = 0 in front of a long wall. The face of the wall is at y = 0, and its flat top at z = 5,2 is the taxi rank."""
    top = 5.2
    street = [box("street", (400, 60, 0.2), (0, -31, -0.1), mat("Matte", "6B7280")), box("walk", (400, 3.2, 0.24), (0, -1.6, 0.02), mat("Matte", "C9C2B4")), box("kerb", (400, 0.3, 0.3), (0, -3.3, 0.02), mat("Matte", "9CA3AF"))]
    join("Street", street + [box("dash", (2.6, 0.22, 0.02), (x * 7 - 70, -11, 0.012), WHITE) for x in range(21)])
    wall = [box("wall", (400, 50, top - 0.02), (0, 25, top / 2 - 0.01), mat("Matte", "C98F6B")), box("panel", (25, 0.06, 4.72), (0, -0.02, 2.5), mat("Matte", "FBF7EC"), 0.02), box("cap", (400, 0.5, 0.26), (0, 0.1, top - 0.1), mat("Matte", "7C4A34"), 0.03), box("tar", (400, 49.4, 0.04), (0, 25.3, top), mat("Matte", "8A8F98"))]
    wall += [box("pier", (0.9, 0.3, top - 0.1), (s * x, -0.05, top / 2 - 0.05), mat("Matte", "A8704E"), 0.03) for x in (13.2, 21, 29, 37, 45) for s in (-1, 1)]
    wall += [box("bay", (0.1, 5.6, 0.02), (x * 2 - 11, 3.4, top + 0.03), WHITE) for x in range(12)]
    join("Wall", wall)
    shelter = [box("roof", (31, 5.4, 0.22), (0, 11.4, top + 4.6), mat("Paint", "0F766E"), 0.04), box("edge", (31.1, 0.12, 0.42), (0, 8.7, top + 4.6), mat("Paint", "F5B301"))]
    shelter += [tube("post", 0.13, 4.6, (x, 9.4, top + 2.3), mat("Metal", "9AA3AE"), seg=10) for x in (-14, -7, 0, 7, 14)] + [box("seat", (4.6, 0.7, 0.14), (x, 12, top + 0.8), WOOD, 0.03) for x in (-10.5, -3.5, 3.5, 10.5)]
    shelter += [box("back", (31, 0.2, 3.0), (0, 14, top + 1.5), mat("Matte", "E3D5BC"))]
    join("Shelter", shelter)
    town, rnd = [], random.Random(9)
    for x, w, h, c in ((-52, 16, 17, "D8C6AE"), (-34, 14, 25, "BFC7CF"), (-17, 15, 19, "E3CDB0"), (2, 16, 29, "C9D3DB"), (21, 14, 21, "D9BFA6"), (38, 16, 26, "CBD0C4"), (56, 15, 18, "E1D2BB")):
        town.append(box("block", (w, 10, h), (x, 46, top + h / 2), mat("Matte", c), 0.05))
        for k in range(int(h / 4)):
            town.append(box("windows", (w * 0.8, 0.1, 1.5), (x, 40.95, top + 2.6 + k * 4), mat("Matte", "6E8CA3")))
        town += [box("pillar", (0.5, 0.14, h - 1), (x + d * w * 0.2, 40.92, top + h / 2), mat("Matte", c)) for d in (-1, 0, 1)]
    join("Town", town)
    join("Sky", [box("sky", (560, 0.1, 280), (0, 90, 60), mat("Flat", "CDE7F7"))])


@model
def StatisticsTaxi():
    """A minibus taxi seen from the front, 1,66 wide. Its nose is at the origin, on the ground, and it reaches away from the viewer. The part Stripe can change its colour."""
    white, screen = mat("Paint", "F8FAFC"), mat("Matte", "2B4257")
    body = side_profile("body", [(0.05, 0.28), (4.2, 0.28), (4.25, 1.9), (4.0, 2.02), (1.25, 2.02), (0.55, 1.22), (0.02, 1.0)], 1.66, white, bevel=0.06)
    body.data.transform(Matrix.Rotation(math.pi / 2, 4, "Z"))
    glass = from_bmesh("screen", lambda bm: bm.faces.new([bm.verts.new(p) for p in ((-0.68, 0.51, 1.26), (0.68, 0.51, 1.26), (0.6, 1.13, 1.93), (-0.6, 1.13, 1.93))]), screen)
    parts = [body, glass, box("grille", (0.78, 0.05, 0.2), (0, 0.0, 0.78), DARK, 0.02), box("bumper", (1.68, 0.14, 0.24), (0, -0.02, 0.42), DARK, 0.04), box("plate", (0.5, 0.02, 0.13), (0, -0.1, 0.43), YELLOW)]
    for s in (-1, 1):
        parts += [box("lamp", (0.28, 0.05, 0.18), (s * 0.59, 0.0, 0.8), LAMP, 0.03), box("mirror", (0.14, 0.1, 0.22), (s * 0.9, 0.75, 1.36), DARK, 0.02), tube("tyre", 0.3, 0.22, (s * 0.68, 0.75, 0.3), RUBBER, "Y", 16)]
        parts[-1].data.transform(Matrix.Rotation(math.pi / 2, 4, "Z"))
    parts += [pipe("wiper", [(-0.3, 0.52, 1.29), (0.12, 0.72, 1.52)], 0.015, DARK, 5)]
    join("Body", parts, (0, 0, 0))
    join("Stripe", [box("stripe", (1.5, 0.05, 0.1), (0, 0.0, 0.62), mat("Paint", "F5B301"), 0.01), box("sign", (0.9, 0.12, 0.26), (0, 1.5, 2.15), mat("Paint", "F5B301"), 0.03)], (0, 0, 0))


# ---- a fun run. The runners come from the left, and 1 unit is about 50 cm
@model
def StatisticsRun():
    """Room: a road at z = 0 along y = -7 to -1, a finish line at x = 5, and a large white results board behind it from z = 4,4 to 34."""
    road, kerb, grass = mat("Matte", "5F6670"), mat("Matte", "D6D3CB"), mat("Matte", "7FAE54")
    join("Ground", [box("grass", (700, 420, 0.2), (0, 120, -0.16), grass), box("road", (700, 8.4, 0.2), (0, -4.2, -0.09), road), box("kerb", (700, 0.5, 0.3), (0, 0.2, -0.02), kerb), box("kerb", (700, 0.5, 0.3), (0, -8.6, -0.02), kerb)])
    checks = [box("check", (0.5, 0.7, 0.02), (4.75 + 0.5 * i, -0.35 - 0.7 * j, 0.022), WHITE if (i + j) % 2 else BLACK) for i in range(2) for j in range(12)]
    join("Finish", checks + [tube("pole", 0.14, 7.0, (5, 0.35, 3.5), mat("Metal", "9AA3AE"), seg=10)])
    frame = mat("Paint", "1E3A5F")
    join("Board", [box("panel", (47, 0.5, 31), (-1.6, 1.3, 19.4), mat("Flat", "FBFCFE"))] + [box("frame", (48.2, 0.8, 0.6), (-1.6, 1.3, z), frame, 0.05) for z in (3.7, 35.1)] + [box("frame", (0.6, 0.8, 32), (x, 1.3, 19.4), frame, 0.05) for x in (-25.4, 22.2)]
         + [box("leg", (0.9, 0.9, 4), (x, 1.5, 1.9), frame, 0.05) for x in (-21, 18)])
    rnd, trees = random.Random(8), []
    for i, x in enumerate((-66, -52, -40, 38, 50, 63, 78, -80)):
        trees += leafy(x, 26 + rnd.uniform(-4, 8), rnd.uniform(16, 24), mat("Matte", ("4E7F3A", "5C8C3F", "44743A")[i % 3]), mat("Matte", "6B4A2F"))
    join("Trees", trees)
    flags = []
    for i in range(12):
        x = -60 + i * 11
        flags += [tube("post", 0.1, 5, (x, 0.9, 2.5), WHITE, seg=8), box("flag", (2.0, 0.06, 1.2), (x + 1.05, 0.9, 4.3), mat("Paint", ("DC2626", "2563EB", "F59E0B", "10B981")[i % 4]))]
    join("Flags", flags)
    join("Hills", [from_bmesh("hill", lambda bm, w=w, h=h: (bmesh.ops.create_icosphere(bm, subdivisions=3, radius=1), bmesh.ops.scale(bm, vec=(w, 24, h), verts=bm.verts)), mat("Matte", c), at=(x, 180, -4), smooth=True) for x, w, h, c in ((-110, 95, 40, "8FAE8B"), (30, 120, 30, "9DB899"), (140, 90, 46, "86A684"))])
    join("Sky", [box("sky", (900, 0.1, 460), (0, 235, 100), mat("Flat", "CBE6F6"))])


@model
def StatisticsRunner():
    """A runner, 3,5 tall, facing right. Colour the part Shirt, and turn LegA and LegB about y."""
    skin, shorts, hair = mat("Matte", "7A4B2E"), mat("Matte", "1F2937"), mat("Matte", "1B1512")

    def small(name, r, at, m, scale=(1, 1, 1)):
        return from_bmesh(name, lambda bm: (bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r), bmesh.ops.scale(bm, vec=scale, verts=bm.verts)), m, at=at, smooth=True)
    join("Body", [box("hips", (0.44, 0.6, 0.42), (0, 0, 1.75), shorts, 0), small("head", 0.33, (0.16, 0, 3.12), skin, (1, 0.9, 1.15)), small("hair", 0.34, (0.1, 0, 3.24), hair, (1, 0.95, 0.95)),
                  pipe("arm", [(0.05, -0.42, 2.6), (-0.35, -0.5, 2.15), (0.2, -0.5, 1.95)], 0.09, skin, 5), pipe("arm", [(0.05, 0.42, 2.6), (0.2, 0.5, 2.15), (0.65, 0.45, 2.35)], 0.09, skin, 5)])
    join("Shirt", [from_bmesh("shirt", lambda bm: bmesh.ops.create_cone(bm, cap_ends=True, segments=8, radius1=0.33, radius2=0.42, depth=0.95), mat("Matte", "2563EB"), at=(0.04, 0, 2.36))], (0, 0, 0))
    for name, y in (("LegA", -0.17), ("LegB", 0.17)):
        join(name, [pipe("leg", [(0, y, 1.7), (0.12, y, 0.95), (-0.02, y, 0.16)], 0.13, skin, 6), box("shoe", (0.46, 0.2, 0.16), (0.1, y, 0.08), mat("Matte", "F97316"))], (0, y, 1.7))


# ---- the beach front, for the least squares line
@model
def StatisticsBeach():
    """Room: sand at z = 0, the sea behind it, and a large white board from z = 7 to 36 behind an ice-cream cart. 1 unit is about 50 cm."""
    sand, wet, sea, foam = mat("Matte", "EBD6A4"), mat("Matte", "D3BA86"), mat("Matte", "2E8FB5"), mat("Matte", "EAF6FA")
    join("Ground", [box("sand", (700, 90, 0.2), (0, 0, -0.1), sand), box("wet", (700, 14, 0.2), (0, 50, -0.14), wet), box("sea", (900, 200, 0.2), (0, 155, -0.3), sea)] + [box("foam", (700, 1.6, 0.1), (0, y, -0.12), foam) for y in (57, 66, 80)])
    frame = mat("Paint", "0F766E")
    join("Board", [box("panel", (47, 0.5, 30), (-1.6, 1.3, 21.4), mat("Flat", "FBFCFE"))] + [box("frame", (48.2, 0.8, 0.6), (-1.6, 1.3, z), frame, 0.05) for z in (6.2, 36.6)] + [box("frame", (0.6, 0.8, 31), (x, 1.3, 21.4), frame, 0.05) for x in (-25.4, 22.2)]
         + [box("leg", (0.9, 0.9, 6.2), (x, 1.5, 3.1), frame, 0.05) for x in (-22, 19)])
    cart = [box("body", (5.0, 2.4, 2.4), (-11, -2.4, 2.1), mat("Paint", "F9A8D4"), 0.15), box("top", (5.3, 2.7, 0.25), (-11, -2.4, 3.4), WHITE, 0.05), box("stripe", (5.02, 2.42, 0.4), (-11, -2.4, 1.5), WHITE)]
    cart += [tube("wheel", 0.75, 0.25, (x, -3.7, 0.75), DARK, "Y", 20) for x in (-12.7, -9.3)] + [tube("hub", 0.3, 0.3, (x, -3.72, 0.75), STEEL, "Y", 12) for x in (-12.7, -9.3)] + [tube("pole", 0.08, 3.4, (-11, -2.4, 4.9), STEEL, seg=8)]
    cart += [lathe("shade", [(0, 0.9), (1.6, 0.55), (3.1, 0), (3.0, -0.05), (0, 0.6)], mat("Paint", "EF4444"), at=(-11, -2.4, 5.75), seg=16, smooth=False)]
    for i, c in enumerate(("FDE68A", "F9A8D4", "A7F3D0")):
        x = -12.2 + i * 1.2
        cart += [lathe("cone", [(0, -0.75), (0.24, 0.0), (0, 0.0)], mat("Matte", "D9A05B"), at=(x, -3.75, 2.75), seg=12), ball("scoop", 0.27, (x, -3.75, 2.9), mat("Matte", c))]
    join("Cart", cart)
    shades = []
    for x, y, c in ((9, -1, "2563EB"), (17, 6, "F59E0B"), (-30, 8, "10B981"), (33, 10, "DC2626"), (-46, 16, "8B5CF6"), (50, 18, "2563EB")):
        shades += [tube("pole", 0.09, 5, (x, y, 2.5), WHITE, seg=8), lathe("shade", [(0, 0.9), (1.8, 0.55), (3.3, 0), (3.2, -0.05), (0, 0.6)], mat("Paint", c), at=(x, y, 4.6), seg=16, smooth=False), box("towel", (3.8, 1.8, 0.06), (x + 0.6, y - 2.4, 0.03), mat("Matte", "F8FAFC")), box("band", (0.6, 1.82, 0.07), (x + 1.4, y - 2.4, 0.035), mat("Paint", c))]
    join("Shades", shades)
    palms = []
    for x, y, h in ((-37, 4, 24), (30, 3, 26), (43, 8, 21)):
        palms += [pipe("trunk", [(x, y, 0), (x + 0.7, y, h * 0.5), (x + 0.2, y, h)], 0.45, mat("Matte", "8A6A45"), 8)]
        for k in range(9):
            a = k * math.tau / 9
            palms += [pipe("leaf", [(x + 0.2, y, h), (x + 0.2 + math.cos(a) * 3, y + math.sin(a) * 3, h + 1.1), (x + 0.2 + math.cos(a) * 6, y + math.sin(a) * 6, h - 1.4)], 0.42, mat("Matte", "4B8B3B"), 5)]
    join("Palms", palms)
    join("Sky", [box("sky", (900, 0.1, 460), (0, 250, 100), mat("Flat", "C4E7FA")), tube("sun", 11, 0.2, (-70, 240, 90), mat("Flat", "FFF1B8"), "Y", 32)])
