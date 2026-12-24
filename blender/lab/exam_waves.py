"""Models that only the waves exam problems need. See docs/lab-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


def rough(name, size, at, m, step=1.0, amount=0.35, seed=1, keep=None):
    """A rocky block. The vertices for which keep(x, y, z) is true stay flat."""
    r = random.Random(seed)

    def build(bm):
        bmesh.ops.create_cube(bm, size=1)
        bmesh.ops.scale(bm, vec=size, verts=bm.verts)
        for axis in range(3):
            cuts = max(1, round(size[axis] / step))
            for i in range(1, cuts):
                co, no = [0, 0, 0], [0, 0, 0]
                co[axis], no[axis] = -size[axis] / 2 + size[axis] * i / cuts, 1
                bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=co, plane_no=no)
        for v in bm.verts:
            if keep and keep(v.co.x + at[0], v.co.y + at[1], v.co.z + at[2]):
                continue
            v.co += Vector([r.uniform(-amount, amount) for _ in range(3)])
        bmesh.ops.triangulate(bm, faces=bm.faces)
    return from_bmesh(name, build, m, at=at)


@model
def WavesSirenPole():
    """A town siren: two horns on a steel pole, 1 unit is 2 m. It sends sound out at the anchor Horn."""
    paint = mat("Paint", "DC2626")
    parts = [box("foot", (0.5, 0.5, 0.12), (0, 0, 0.06), mat("Matte", "B9BDC4"), 0.02), tube("pole", 0.05, 2.0, (0, 0, 1.05), STEEL, seg=12), box("panel", (0.24, 0.14, 0.36), (0, -0.09, 0.8), mat("Paint", "334155"), 0.02)]
    for s in (-1, 1):
        horn = lathe("horn", [(0.0, 0.0), (0.06, 0.0), (0.07, 0.14), (0.12, 0.26), (0.23, 0.38), (0.25, 0.4), (0.23, 0.4), (0.1, 0.25), (0.0, 0.2)], paint, seg=24)
        horn.data.transform(Matrix.Rotation(s * math.pi / 2, 4, "Y"))
        horn.location = (s * 0.04, 0, 2.05)
        parts.append(horn)
    join("Body", parts + [box("hub", (0.16, 0.16, 0.2), (0, 0, 2.05), DARK, 0.02)], (0, 0, 0))
    join("Light", [ball("light", 0.07, (0, 0, 2.22), mat("Glow", "F59E0B"))], (0, 0, 2.22))
    anchor("Horn", 0, 0, 2.05)


def bogie(x):
    parts = [box("frame", (2.9, 1.9, 0.3), (x, 0, 0.72), DARK, 0.05)]
    for dx in (-0.95, 0.95):
        parts += [tube("wheel", 0.48, 1.62, (x + dx, 0, 0.48), DARK, "Y", 22), tube("rim", 0.4, 1.66, (x + dx, 0, 0.48), STEEL, "Y", 18), tube("box", 0.17, 2.0, (x + dx, 0, 0.55), DARK, "Y", 10)]
    return parts


@model
def WavesTrain():
    """An electric locomotive in metres that drives towards +x. The front is at x = 0, and it stands on rails at z = 0."""
    blue, orange, grey = mat("Paint", "1E40AF"), mat("Paint", "F97316"), mat("Paint", "CBD5E1")
    body = side_profile("Body", [(-12.6, 1.0), (-0.12, 1.0), (0.0, 1.5), (-0.1, 2.3), (-0.75, 3.55), (-1.1, 3.75), (-12.4, 3.75), (-12.6, 3.5)], 2.8, blue, bevel=0.08)
    trim = [box("band", (11.6, 2.83, 0.34), (-6.75, 0, 1.55), orange), box("skirt", (6.0, 2.2, 0.5), (-6.3, 0, 0.85), DARK, 0.05), box("buffer", (0.24, 2.5, 0.42), (-0.02, 0, 1.02), DARK, 0.05)]
    trim += [box("door", (0.75, 2.83, 1.55), (-1.95, 0, 2.55), mat("Paint", "1B3A94"), 0.01), *[box("vent", (1.3, 2.84, 0.8), (-4.2 - i * 1.75, 0, 2.75), mat("Matte", "93A3B8")) for i in range(4)]]
    trim += [box("slat", (1.3, 2.86, 0.05), (-4.2 - i * 1.75, 0, 2.5 + k * 0.17), DARK) for i in range(4) for k in range(4)]
    trim += [box("window", (0.62, 2.84, 0.6), (-1.95, 0, 2.75), mat("Matte", "27394B")), box("roof", (9.5, 1.9, 0.16), (-6.8, 0, 3.8), grey, 0.04)]
    trim += [tube("lamp", 0.16, 0.1, (0, 0, 0), LAMP, "Y", 14) for _ in range(2)]
    for lamp, s in zip(trim[-2:], (-1, 1)):
        lamp.data.transform(Matrix.Rotation(math.pi / 2, 4, "Z"))
        lamp.location = (-0.04, s * 0.95, 1.85)
    # The pantograph and the hooter
    trim += [pipe("arm", [(-9.2, s * 0.5, 3.9), (-8.0, s * 0.5, 4.5), (-9.1, s * 0.5, 5.1)], 0.04, STEEL, 8) for s in (-1, 1)] + [box("shoe", (0.3, 1.7, 0.06), (-9.1, 0, 5.13), DARK)]
    for s in (-1, 1):
        horn = lathe("hooter", [(0, 0), (0.05, 0), (0.06, 0.3), (0.14, 0.5), (0.12, 0.5), (0, 0.35)], YELLOW, seg=14)
        horn.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
        horn.location = (-1.5, s * 0.2, 3.98)
        trim.append(horn)
    screen = side_profile("Windscreen", [(-0.16, 2.35), (-0.7, 3.42), (-0.62, 3.46), (-0.08, 2.38)], 2.3, mat("Matte", "27394B"), bevel=0.01)
    trim += [body, screen, lettering("number", "19-062", 0.5, (-6.7, -1.43, 1.55), WHITE)] + bogie(-2.7) + bogie(-9.9)
    join("Body", trim, (0, 0, 0))
    anchor("Hooter", -1.0, 0, 3.98)
    anchor("Ear", -1.95, 0, 2.75)


@model
def WavesWagon():
    """A coal wagon in metres, coupled behind the locomotive. Its front is at x = 0."""
    steel, coal = mat("Paint", "7C2D12"), mat("Matte", "1F2023")
    parts = [side_profile("tub", [(-10.6, 1.05), (-0.5, 1.05), (-0.25, 3.0), (-10.85, 3.0)], 2.7, steel, bevel=0.05), box("bar", (11.3, 0.3, 0.2), (-5.4, 0, 1.0), DARK)]
    parts += [box("rib", (0.12, 2.8, 1.8), (-1.2 - i * 1.45, 0, 2.05), mat("Paint", "6B2610")) for i in range(7)]
    parts.append(rough("coal", (10.0, 2.4, 0.7), (-5.55, 0, 2.95), coal, 0.8, 0.14, 3))
    join("Body", parts + bogie(-2.4) + bogie(-8.6), (0, 0, 0))


@model
def WavesValley():
    """A railway line that runs to a tunnel in a cliff. 1 unit is 2 m. The flat rock face is at x = 9 and the rails are at z = 0."""
    veld, stone, sleeper = mat("Matte", "A9A765"), mat("Matte", "A3988A"), mat("Matte", "8B8479")
    rail, rock, shade = mat("Metal", "8E949C"), mat("Matte", "A9754F"), mat("Matte", "8D5E3E")
    ground = [box("veld", (170, 100, 0.2), (0, 26, -0.42), veld), side_profile("ballast", [(-60, -0.35), (-60, -0.12), (9.6, -0.12), (9.6, -0.35)], 2.0, stone, bevel=0.01)]
    ground += [box("sleeper", (0.13, 1.3, 0.08), (-30 + i * 0.42, 0, -0.1), sleeper) for i in range(93)]
    ground += [box("rail", (70, 0.05, 0.07), (-25.4, s * 0.41, -0.035), rail) for s in (-1, 1)]
    join("Ground", ground)
    flat_face = lambda x, y, z: abs(x - 9) < 0.01 and abs(y) < 3.4 and z < 5.6
    cliff = [rough("cliff", (20, 17, 8.6), (19, 5.5, 3.9), rock, 1.35, 0.3, 5, flat_face), rough("top", (15, 14, 3.4), (22.5, 7.5, 9.2), shade, 1.6, 0.45, 6), rough("ledge", (3.0, 4.0, 1.3), (12.6, -3.6, 0.3), shade, 0.9, 0.22, 7)]
    cliff += [rough("stone", (0.8, 0.7, 0.5), (x, y, -0.15), rock, 0.4, 0.1, 10 + i) for i, (x, y) in enumerate(((7.6, -2.3), (8.2, 2.4), (6.4, 3.0)))]
    join("Cliff", cliff)
    arch = [(-0.95, -0.12), (0.95, -0.12), (0.95, 1.9)] + [(0.95 * math.cos(a), 1.9 + 0.95 * math.sin(a)) for a in (math.pi * k / 12 for k in range(1, 12))] + [(-0.95, 1.9)]
    big = [(-1.35, -0.12), (1.35, -0.12), (1.35, 1.9)] + [(1.35 * math.cos(a), 1.9 + 1.35 * math.sin(a)) for a in (math.pi * k / 12 for k in range(1, 12))] + [(-1.35, 1.9)]
    mouth = side_profile("mouth", arch, 0.1, mat("Flat", "15110E"), bevel=0.005)
    ring = side_profile("ring", big, 0.24, mat("Matte", "CFC6B8"), holes=[arch], bevel=0.02)
    for o, x in ((mouth, 8.98), (ring, 8.9)):
        o.data.transform(Matrix.Rotation(math.pi / 2, 4, "Z"))
        o.location = (x, 0, 0)
    join("Tunnel", [mouth, ring])
    rng, bush, far = random.Random(9), mat("Matte", "6F7F45"), []
    for _ in range(26):
        x, y, s = rng.uniform(-24, 7), rng.uniform(3.2, 22), rng.uniform(0.25, 0.6)
        far.append(rough("bush", (s * 1.5, s * 1.4, s), (x, y, -0.32 + s * 0.4), bush, s * 0.7, s * 0.16, int(s * 1000)))
    for x in (-18, -10.5, -3, 4.5):
        far += [tube("mast", 0.05, 3.4, (x, 1.5, 1.4), STEEL, seg=8), box("arm", (0.05, 1.6, 0.05), (x, 0.8, 2.95), STEEL)]
    far.append(box("wire", (66, 0.016, 0.016), (-24, 0, 2.62), DARK))

    def hill(points, y, colour):
        def build(bm):
            front = bm.faces.new([bm.verts.new((x, y, z)) for x, z in points])
            back = bmesh.ops.extrude_face_region(bm, geom=[front])
            bmesh.ops.translate(bm, vec=(0, 0.01, 0), verts=[v for v in back["geom"] if isinstance(v, bmesh.types.BMVert)])
            bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4], ngon_method="EAR_CLIP")
            bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        return from_bmesh("hill", build, mat("Flat", colour))
    far += [hill([(-90, -1), (-90, 9), (-70, 14), (-58, 12), (-44, 16.5), (-30, 12), (-16, 14.5), (-4, 10), (14, 15), (40, 13), (90, 12), (90, -1)], 68, "8FA6BD"), hill([(-90, -1), (-90, 4), (-60, 7.5), (-36, 4.5), (-12, 7), (10, 4), (90, 7), (90, -1)], 48, "A8AE8A")]
    join("Far", far)


@model
def WavesElectroscope():
    """An electroscope, enlarged. Turn the part Foil about z: 0 hangs straight down, and more turns it away from the stem."""
    gold, zinc = mat("Metal", "E0AE2E"), mat("Metal", "9FB0C0")
    x0, x1, z0, z1 = -1.15, 1.15, 0.12, 2.72
    case = [box("foot", (2.9, 1.5, 0.14), (0, 0, 0.07), DARK, 0.03)] + [box("side", (0.1, 1.0, z1 - z0), (x, 0, (z0 + z1) / 2), mat("Paint", "334155"), 0.015) for x in (x0, x1)]
    case += [box("floor", (x1 - x0, 1.0, 0.08), (0, 0, z0 + 0.06), mat("Paint", "334155")), box("roof", (x1 - x0 + 0.1, 1.0, 0.1), (0, 0, z1), mat("Paint", "334155"), 0.015), box("back", (x1 - x0, 0.03, z1 - z0), (0, 0.46, (z0 + z1) / 2), mat("Matte", "E7ECF2"))]
    join("Case", case)
    join("Glass", [box("pane", (x1 - x0 - 0.1, 0.02, z1 - z0 - 0.12), (0, -0.48, (z0 + z1) / 2), CLEAR)])
    join("Plug", [tube("plug", 0.2, 0.34, (0, 0, z1 + 0.02), mat("Paint", "F59E0B"), seg=20)])
    join("Stem", [tube("rod", 0.045, 1.1, (0, 0, 2.95), BRASS, seg=12), box("strip", (0.05, 0.24, 1.9), (0, 0, 1.6), BRASS, 0.01)])
    join("Disc", [lathe("disc", [(0, 0), (0.8, 0), (0.83, 0.05), (0.8, 0.1), (0, 0.1)], zinc, at=(0, 0, 3.5), seg=40, smooth=False)], (0, 0, 3.5))
    join("Foil", [box("foil", (0.022, 0.2, 1.36), (0.04, 0, 1.6), gold)], (0.035, 0, 2.28))
    anchor("Top", 0, 0, 3.6)
    anchor("Hinge", 0.035, 0, 2.28)
