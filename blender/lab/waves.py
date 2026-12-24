"""Models for the waves, light and matter experiments."""
import random

from .kit import *  # noqa: F403

NIGHT, CREAM, LEAF, TRUNK = mat("Matte", "2A2F45"), mat("Matte", "EFE6D2"), mat("Matte", "4D7C3A"), mat("Matte", "6B4A2F")
SCREEN = mat("Flat", "0B0F17")


# ---- helpers ----------------------------------------------------------------
def along(o):
    """Lay an upright round shape along x."""
    o.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    return o


def rod(name, radius, length, at, m, seg=16, top=None):
    return along(tube(name, radius, length, at, m, seg=seg, top=top))


def flat(name, points, y, m):
    """A thin (x, z) shape facing the viewer. It has a back and sides, so that its faces are never turned the wrong way."""
    def build(bm):
        front = bm.faces.new([bm.verts.new((x, y, z)) for x, z in points])
        back = bmesh.ops.extrude_face_region(bm, geom=[front])
        bmesh.ops.translate(bm, vec=(0, 0.01, 0), verts=[v for v in back["geom"] if isinstance(v, bmesh.types.BMVert)])
        bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4], ngon_method="EAR_CLIP")
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return from_bmesh(name, build, m)


def blob(name, radii, at, m, seg=12, rings=8, turn=0.0):
    """A stretched ball, turned about y (in degrees)."""
    def build(bm):
        bmesh.ops.create_uvsphere(bm, u_segments=seg, v_segments=rings, radius=1)
        bmesh.ops.scale(bm, vec=radii, verts=bm.verts)
        bmesh.ops.rotate(bm, matrix=Matrix.Rotation(math.radians(turn), 3, "Y"), verts=bm.verts)
    return from_bmesh(name, build, m, at=at, smooth=True)


def leaning(o, angle, axis="Y"):
    """Turn a shape about its own middle, in degrees."""
    o.data.transform(Matrix.Rotation(math.radians(angle), 4, axis))
    return o


def light_colour(nm):
    """The colour of one wavelength, the same as VisibleLight.Colour in C#."""
    if nm < 440:
        r, g, b = (440 - nm) / 60, 0, 1
    elif nm < 490:
        r, g, b = 0, (nm - 440) / 50, 1
    elif nm < 510:
        r, g, b = 0, 1, (510 - nm) / 20
    elif nm < 580:
        r, g, b = (nm - 510) / 70, 1, 0
    elif nm < 645:
        r, g, b = 1, (645 - nm) / 65, 0
    else:
        r, g, b = 1, 0, 0
    k = 0.3 + 0.7 * (nm - 380) / 40 if nm < 420 else 0.3 + 0.7 * (750 - nm) / 50 if nm > 700 else 1
    return "".join(f"{round(255 * (max(0, c) * k) ** 0.8):02X}" for c in (r, g, b))


# ---- people -----------------------------------------------------------------
def person(shirt, trousers, skin="7A4B2E", listening=False, ranger=False):
    """1,65 m tall in metres, facing the viewer."""
    skin, shirt, trousers, hair = mat("Matte", skin), mat("Matte", shirt), mat("Matte", trousers), mat("Matte", "1B1512")
    parts = [box("hips", (0.32, 0.19, 0.2), (0, 0, 0.82), trousers, 0.05), box("chest", (0.38, 0.21, 0.46), (0, 0, 1.1), shirt, 0.07), tube("neck", 0.05, 0.12, (0, 0, 1.36), skin, seg=10)]
    for s in (-1, 1):
        parts += [pipe("leg", [(s * 0.09, 0, 0.8), (s * 0.095, -0.01, 0.42), (s * 0.1, 0, 0.06)], 0.07, trousers, 10), box("shoe", (0.1, 0.25, 0.08), (s * 0.1, -0.05, 0.04), BLACK, 0.02)]
    up = [(0.2, 0, 1.27), (0.36, -0.03, 1.17), (0.4, -0.06, 1.42), (0.18, -0.04, 1.52)] if listening else [(0.2, 0, 1.27), (0.3, -0.12, 1.08), (0.14, -0.3, 1.28), (0.05, -0.32, 1.42)] if ranger else [(0.2, 0, 1.27), (0.27, 0, 1.0), (0.26, -0.06, 0.78)]
    left = [(-x, y, z) for x, y, z in up] if ranger else [(-0.2, 0, 1.27), (-0.27, 0, 1.0), (-0.26, -0.06, 0.76)]
    for arm in (up, left):
        bent = bend(arm, 0.06, 3)
        cut = len(bent) * 2 // 3
        parts += [pipe("sleeve", bent[:cut + 1], 0.052, shirt, 8), pipe("arm", bent[cut:], 0.038, skin, 8), blob("hand", (0.05, 0.03, 0.06), arm[-1], skin, 8, 6)]
    parts += [blob("head", (0.105, 0.115, 0.135), (0, 0, 1.52), skin), blob("hair", (0.113, 0.118, 0.12), (0, 0.022, 1.56), hair)]
    if ranger:
        parts += [lathe("hat", [(0, 0.12), (0.1, 0.12), (0.115, 0.02), (0.21, 0.0), (0.2, -0.015), (0, -0.01)], mat("Matte", "4B5A34"), at=(0, 0, 1.6), seg=18), box("goggles", (0.18, 0.16, 0.07), (0, -0.16, 1.52), BLACK, 0.015)]
        parts += [tube("tube", 0.035, 0.1, (s * 0.045, -0.28, 1.52), DARK, "Y", 12) for s in (-1, 1)]
    else:
        parts += [blob("eye", (0.014, 0.01, 0.018), (s * 0.04, -0.11, 1.53), BLACK, 6, 4) for s in (-1, 1)]
        parts += [box("tie", (0.045, 0.012, 0.3), (0, -0.108, 1.14), mat("Matte", "B91C1C")), box("collar", (0.16, 0.03, 0.04), (0, -0.095, 1.32), WHITE)]
    join("Body", parts, (0, 0, 0))


@model
def Listener():
    """A learner with a hand at the ear. In metres, so use a scale."""
    person("F1F5F9", "475569", listening=True)
    anchor("Ear", 0.12, 0, 1.52)


@model
def Ranger():
    """A game ranger looking through night-vision goggles, facing the viewer"""
    person("5B6B3E", "3F4A2C", ranger=True)
    anchor("Goggles", 0, -0.33, 1.52)


# ---- the Doppler street (vehicles in metres, driving towards +x) ------------
def road_wheels(xs, width, r=0.36):
    n = 0
    for x in xs:
        for s in (1, -1):
            n += 1
            at = (x, s * (width / 2 - 0.12), r)
            parts = [tube("t", r, 0.24, at, RUBBER, "Y", 22), tube("h", r * 0.62, 0.26, at, STEEL, "Y", 16), tube("c", r * 0.2, 0.28, at, DARK, "Y", 8)]
            for k in range(5):
                a = k * math.tau / 5
                parts.append(box("n", (0.06, 0.275, 0.06), (x + math.cos(a) * r * 0.4, at[1], r + math.sin(a) * r * 0.4), DARK))
            join(f"Wheel{n}", parts, at)


def narrow(o, belt, roof, amount):
    for v in o.data.vertices:
        z = v.co.z + o.location.z
        if z > belt:
            v.co.y *= 1 - amount * min(1, (z - belt) / (roof - belt))
    return o


@model
def Ambulance():
    """Flash the parts LampA and LampB. Turn Wheel1 to Wheel4 about z."""
    w, white, red, lime = 2.0, mat("Paint", "F8FAFC"), mat("Paint", "DC2626"), mat("Paint", "D9E021")
    glass = [[(1.2, 1.42), (2.02, 1.42), (1.52, 2.12), (1.2, 2.12)]]
    narrow(side_profile("Body", [(-2.9, 0.36), (2.78, 0.36), (2.93, 0.6), (2.88, 1.05), (2.25, 1.36), (1.62, 2.34), (1.25, 2.56), (-2.75, 2.56), (-2.9, 2.42)], w, white, glass), 1.4, 2.56, 0.07)
    narrow(join("Glass", [side_profile("g", g, w - 0.08, GLASS, bevel=0.005) for g in glass]), 1.4, 2.56, 0.07)
    side_profile("Windscreen", [(2.23, 1.42), (1.66, 2.3), (1.69, 2.33), (2.28, 1.42)], w - 0.36, mat("Matte", "31475C"), bevel=0.005)
    trim = [tube("arch", 0.44, w + 0.012, (x, 0, 0.36), DARK, "Y", 24) for x in (1.95, -1.85)]
    trim += [box("bumper", (0.14, w - 0.05, 0.24), (2.86, 0, 0.52), DARK, 0.04), box("back", (0.1, w - 0.05, 0.2), (-2.9, 0, 0.5), DARK, 0.03), box("grille", (0.05, 0.9, 0.18), (2.89, 0, 0.84), DARK, 0.01), box("base", (0.42, 1.5, 0.1), (0.95, 0, 2.6), DARK, 0.02)]
    for s in (-1, 1):
        y = s * (w / 2 + 0.004)
        trim += [box("lamp", (0.08, 0.34, 0.18), (2.87, s * 0.72, 0.86), LAMP, 0.03), box("tail", (0.05, 0.14, 0.4), (-2.9, s * 0.86, 1.2), mat("Glow", "D3261F"), 0.02), box("mirror", (0.1, 0.18, 0.28), (1.85, s * 1.08, 1.5), DARK, 0.03)]
        trim += [box("stripe", (5.3, 0.012, 0.1), (-0.12, y, 1.02), red), box("door", (0.015, 0.012, 1.5), (1.1, y, 1.2), DARK), box("door", (0.015, 0.012, 1.5), (-0.2, y, 1.2), DARK), box("handle", (0.16, 0.03, 0.035), (1.28, y, 1.22), STEEL)]
        trim += [box("check", (0.4, 0.012, 0.2), (-2.55 + i * 0.4, y, 0.83 if i % 2 else 0.63), lime if i % 2 else red) for i in range(11) if not (-2.32 < -2.55 + i * 0.4 < -1.4 and i % 2 == 0)]
    # The far side is never seen, so only this side has lettering.
    y = -(w / 2 + 0.004)
    trim += [lettering("name", "AMBULANCE", 0.46, (-1.05, y + 0.022, 2.02), red), lettering("number", "10177", 0.34, (-0.75, y, 1.42), mat("Matte", "1E3A8A"))]
    trim += [leaning(box("star", (0.1, 0.012, 0.4), (-2.2, y, 1.42), BLUE), k * 60) for k in range(3)]
    join("Trim", trim)
    for n, y in (("LampA", -0.48), ("LampB", 0.48)):
        join(n, [box("lamp", (0.34, 0.52, 0.2), (0.95, y, 2.74), mat("Glow", "7F1D1D"), 0.05)], (0.95, y, 2.74))
    road_wheels((1.95, -1.85), w)
    anchor("Siren", 1.2, 0, 2.6)


@model
def FamilyCar():
    """A hatchback with a driver. Turn Wheel1 to Wheel4 about z."""
    w, paint = 1.7, mat("Paint", "0E7490")
    glass = [[(0.0, 0.98), (0.82, 0.98), (0.36, 1.33), (0.0, 1.33)], [(-1.3, 0.98), (-0.1, 0.98), (-0.1, 1.33), (-0.95, 1.33)]]
    narrow(side_profile("Body", [(-1.9, 0.34), (1.85, 0.34), (1.98, 0.55), (1.9, 0.78), (1.15, 0.92), (0.45, 1.45), (-1.05, 1.47), (-1.75, 1.0), (-1.95, 0.9)], w, paint, glass), 0.95, 1.47, 0.13)
    narrow(join("Glass", [side_profile("g", g, w - 0.08, GLASS, bevel=0.005) for g in glass]), 0.95, 1.47, 0.13)
    narrow(side_profile("Windscreen", [(1.1, 0.98), (0.5, 1.42), (0.53, 1.45), (1.16, 0.97)], w - 0.36, mat("Matte", "31475C"), bevel=0.005), 0.95, 1.47, 0.13)
    trim = [tube("arch", 0.4, w + 0.012, (x, 0, 0.33), DARK, "Y", 24) for x in (1.2, -1.2)] + [box("bumper", (0.12, w - 0.05, 0.2), (1.93, 0, 0.46), DARK, 0.03), box("back", (0.12, w - 0.05, 0.2), (-1.92, 0, 0.5), DARK, 0.03)]
    for s in (-1, 1):
        trim += [box("lamp", (0.08, 0.32, 0.14), (1.9, s * 0.6, 0.68), LAMP, 0.02), box("tail", (0.06, 0.26, 0.14), (-1.92, s * 0.62, 0.8), mat("Glow", "D3261F"), 0.02), box("mirror", (0.1, 0.14, 0.11), (0.85, s * 0.9, 0.98), DARK, 0.02),
                 box("door", (0.012, 0.012, 0.5), (-0.05, s * (w / 2 + 0.002), 0.68), DARK), box("handle", (0.14, 0.03, 0.03), (0.1, s * (w / 2 + 0.004), 0.84), STEEL)]
    join("Trim", trim)
    join("Driver", [blob("head", (0.11, 0.11, 0.14), (0.12, -0.36, 1.17), mat("Matte", "7A4B2E")), box("chest", (0.24, 0.4, 0.4), (0.08, -0.36, 0.86), mat("Matte", "F1F5F9"), 0.06)])
    road_wheels((1.2, -1.2), w, 0.33)
    anchor("Ear", 0.12, -0.36, 1.17)


def house(x, y, w, d, h, wall, roof, door="7C4A2A"):
    """A small house with its ridge along x, in units of 2 m."""
    parts = [box("walls", (w, d, h), (x, y, h / 2), wall)]
    def build(bm):
        a, b, o, top = w / 2 + 0.12, d / 2 + 0.14, h - 0.02, h + d * 0.3
        v = [bm.verts.new(p) for p in ((x - a, y - b, o), (x + a, y - b, o), (x + a, y + b, o), (x - a, y + b, o), (x - a, y, top), (x + a, y, top))]
        for f in ((0, 1, 5, 4), (2, 3, 4, 5), (0, 4, 3), (1, 2, 5), (3, 2, 1, 0)):
            bm.faces.new([v[i] for i in f])
    parts.append(from_bmesh("roof", build, roof))
    front = y - d / 2 - 0.01
    parts += [box("door", (0.42, 0.03, 0.95), (x + w * 0.12, front, 0.48), mat("Matte", door))]
    for dx in (-w * 0.28, w * 0.36):
        parts += [box("frame", (0.62, 0.03, 0.52), (x + dx, front, 0.82), WHITE), box("pane", (0.52, 0.04, 0.42), (x + dx, front, 0.82), mat("Matte", "5B7C93"))]
    return parts


def tree(x, y, h, leaves, seed):
    r = random.Random(seed)
    parts = [tube("trunk", 0.09, h * 0.6, (x, y, h * 0.3), TRUNK, seg=8, top=0.06)]
    for i in range(6):
        a = i * math.tau / 5
        out = 0 if i == 5 else h * 0.2
        parts.append(blob("leaves", (h * 0.24, h * 0.22, h * 0.19), (x + math.cos(a) * out, y + math.sin(a) * out, h * (0.86 if i == 5 else 0.66 + r.random() * 0.1)), leaves, 8, 6))
    return parts


@model
def Street():
    """A street in a South African town. 1 unit is 2 m. Traffic keeps left, so the far lane (y = 0) drives towards +x."""
    tar, grass, paving = mat("Matte", "55595F"), mat("Matte", "9DB06B"), mat("Matte", "C9BFAE")
    line, yellow = mat("Matte", "F4F4EE"), mat("Matte", "F2C230")
    ground = [box("grass", (160, 90, 0.1), (0, 20, -0.08), grass), box("tar", (160, 3.7, 0.06), (0, -0.85, -0.03), tar), box("pavement", (160, 1.5, 0.1), (0, 1.75, 0.025), paving), box("kerb", (160, 0.1, 0.11), (0, 0.97, 0.025), mat("Matte", "E3DED2"))]
    ground += [box("edge", (160, 0.06, 0.004), (0, y, 0.003), yellow) for y in (0.82, -2.52)]
    ground += [box("dash", (1.2, 0.06, 0.004), (x * 2.4, -0.85, 0.003), line) for x in range(-14, 15)]
    join("Ground", ground)
    parts = house(-6.6, 4.9, 3.2, 2.2, 1.3, mat("Matte", "F3E3C3"), mat("Matte", "A8452F")) + house(5.2, 5.0, 3.0, 2.2, 1.3, mat("Matte", "BFD8D2"), mat("Matte", "5F7F63"), "2F4B7C")
    parts += house(10.2, 5.4, 3.0, 2.2, 1.3, mat("Matte", "F0CFC0"), mat("Matte", "7A3B2E")) + house(-12.2, 5.4, 3.2, 2.2, 1.3, mat("Matte", "D5DBE4"), mat("Matte", "6B7280"))
    for i, x in enumerate((-19, 17, 23)):
        parts += house(x, 5.4, 3.2, 2.2, 1.3, mat("Matte", ("E8DDB5", "D7E3C4", "EAD3DB")[i]), mat("Matte", ("7A3B2E", "4B5563", "A8452F")[i]))
    # The spaza shop
    parts += [box("shop", (2.5, 1.7, 1.35), (-0.9, 4.6, 0.675), mat("Matte", "F59E0B")), leaning(box("roof", (2.9, 2.2, 0.06), (-0.9, 4.5, 1.46), mat("Metal", "B6BEC6")), -5, "X"), box("counter", (1.1, 0.16, 0.06), (-1.3, 3.66, 0.62), WOOD),
              box("hatch", (1.0, 0.03, 0.5), (-1.3, 3.74, 0.9), mat("Matte", "3A2A1E")), box("door", (0.46, 0.03, 0.98), (-0.05, 3.74, 0.49), mat("Matte", "1D4ED8")), box("board", (2.3, 0.05, 0.36), (-0.9, 3.5, 1.72), WHITE), lettering("name", "SPAZA SHOP", 0.34, (-0.9, 3.46, 1.72), RED)]
    parts += [box("crate", (0.24, 0.02, 0.1), (-1.6 + i * 0.3, 3.73, 0.76), mat("Matte", c)) for i, c in enumerate(("DC2626", "10B981", "FACC15"))]
    parts += tree(2.6, 4.6, 2.3, mat("Matte", "8E6BB5"), 1) + tree(-3.7, 5.6, 2.4, LEAF, 2) + tree(8, 4.4, 2.1, LEAF, 3) + tree(-9.3, 4.7, 2.2, mat("Matte", "8E6BB5"), 4) + tree(13.3, 4.7, 2.2, LEAF, 5) + tree(-15.6, 4.7, 2.2, LEAF, 6)
    for x in (-11, -4.6, 3.8, 11.6):
        parts += [tube("pole", 0.045, 3.4, (x, 2.35, 1.7), STEEL, seg=8), box("arm", (0.05, 0.9, 0.05), (x, 1.95, 3.38), STEEL), box("head", (0.14, 0.34, 0.07), (x, 1.5, 3.36), WHITE)]
    parts.append(box("wall", (60, 0.1, 0.5), (0, 7.4, 0.25), mat("Matte", "D8C7A6")))
    parts += [flat("hill", [(-90, -1), (-90, 5), (-62, 9), (-44, 6), (-28, 10.5), (-12, 10.5), (-4, 6.5), (18, 8.5), (30, 11.5), (52, 6), (90, 9), (90, -1)], 60, mat("Flat", "9FB4C0")),
              flat("near", [(-90, -1), (-90, 3), (-50, 4.6), (-20, 2.6), (8, 4.4), (40, 3), (90, 4.8), (90, -1)], 45, mat("Flat", "A9BC8E"))]
    join("Town", parts)


# ---- the school hall for measuring the Doppler effect (1 unit is 40 cm) -----
@model
def SchoolHall():
    wall, wood = mat("Matte", "EDE6D6"), mat("Matte", "C79A62")
    planks = [box("floor", (60, 36, 0.2), (0, 4, -0.1), wood)] + [box("gap", (60, 0.03, 0.004), (0, -12 + i * 1.1, 0.002), mat("Matte", "A87C48")) for i in range(22)]
    join("Floor", planks)
    room = [box("wall", (60, 0.3, 22), (0, 12, 11), wall), box("skirting", (60, 0.1, 0.5), (0, 11.8, 0.25), TRUNK)]
    room += [box("stage", (17, 3.6, 2.2), (0, 10.2, 1.1), mat("Matte", "9A6A3C")), box("edge", (17.2, 3.7, 0.16), (0, 10.15, 2.24), WOOD), box("dark", (15, 0.1, 9), (0, 11.7, 6.6), mat("Matte", "3A1518")), box("pelmet", (17, 0.6, 1.5), (0, 11, 10.8), mat("Matte", "8E1F2B"))]
    for s in (-1, 1):
        room += [tube("fold", 0.36, 8.4, (s * (8.0 - i * 0.62), 11.0, 6.5), mat("Matte", "A32635" if i % 2 else "8E1F2B"), seg=10) for i in range(5)]
        for k in (0, 1):
            x = s * (12.6 + k * 5.6)
            room += [box("frame", (4.0, 0.12, 5.6), (x, 11.8, 6.6), WHITE), box("sky", (3.6, 0.1, 5.2), (x, 11.72, 6.6), mat("Flat", "BFE0F3")), box("bar", (0.14, 0.1, 5.2), (x, 11.66, 6.6), WHITE), box("bar", (3.6, 0.1, 0.14), (x, 11.66, 6.6), WHITE)]
    room.append(lettering("name", "SCHOOL HALL", 0.9, (0, 10.66, 10.8), mat("Matte", "F2C230")))
    join("Hall", room)


@model
def SoundTrack():
    """Rails with a motor at the left. The trolley runs with its wheels at z = 0,5, from x = -5,6 to 4,4."""
    parts = [box("rail", (12, 0.1, 0.1), (-0.4, s * 0.42, 0.45), STEEL) for s in (-1, 1)] + [box("sleeper", (0.14, 1.1, 0.08), (-6 + i * 1.4, 0, 0.36), DARK) for i in range(9)]
    parts += [box("leg", (0.1, 0.9, 0.34), (x, 0, 0.17), DARK) for x in (-6.0, -2.4, 1.6, 5.2)]
    parts += [box("motor", (0.8, 0.9, 0.7), (-6.75, 0, 0.6), BLUE, 0.06), tube("drum", 0.2, 0.5, (-6.2, 0, 0.62), STEEL, "Y", 16), tube("pulley", 0.16, 0.3, (5.55, 0, 0.6), STEEL, "Y", 16), box("stop", (0.1, 1.0, 0.4), (5.4, 0, 0.6), RED, 0.02)]
    parts += [box("tick", (0.03, 0.05, 0.12), (-5 + i, -0.49, 0.45), DARK) for i in range(11)]
    join("Track", parts)
    join("Cable", [rod("cable", 0.015, 11.6, (-0.3, 0, 0.68), DARK, 6)])
    for n, x in (("Gate1", -1.2), ("Gate2", 1.2)):
        join(n, [box("post", (0.12, 0.12, 1.5), (x, s * 0.75, 0.75), YELLOW, 0.02) for s in (-1, 1)] + [box("top", (0.12, 1.62, 0.12), (x, 0, 1.5), YELLOW, 0.02), box("eye", (0.06, 0.06, 0.1), (x, -0.66, 0.9), RED)], (x, 0, 0))
    anchor("Start", -5.4, 0, 0.5)
    anchor("End", 4.2, 0, 0.5)


@model
def SoundTrolley():
    """A battery loudspeaker on a trolley. The speaker faces +x."""
    parts = [box("deck", (1.3, 0.76, 0.1), (0, 0, 0.24), RED, 0.02), box("speaker", (0.56, 0.62, 0.7), (0.2, 0, 0.64), BLACK, 0.04), box("battery", (0.42, 0.5, 0.3), (-0.38, 0, 0.44), BLUE, 0.03), box("flag", (0.03, 0.03, 0.75), (-0.55, 0, 0.66), STEEL)]
    cone = lathe("cone", [(0, 0.0), (0.09, 0.03), (0.24, 0.1), (0.27, 0.1), (0.27, 0.06)], mat("Matte", "9CA3AF"), seg=24)
    along(cone).location = (0.42, 0, 0.62)
    parts += [cone, box("panel", (0.98, 0.06, 0.3), (-0.02, -0.33, 0.44), mat("Matte", "C7D3C0"), 0.01)]
    join("Body", parts)
    n = 0
    for x in (-0.45, 0.45):
        for s in (-1, 1):
            n += 1
            join(f"Wheel{n}", [tube("w", 0.13, 0.08, (x, s * 0.42, 0.13), RUBBER, "Y", 16), tube("h", 0.06, 0.1, (x, s * 0.42, 0.13), STEEL, "Y", 6)], (x, s * 0.42, 0.13))
    anchor("Speaker", 0.55, 0, 0.62)
    anchor("Display", -0.02, -0.37, 0.44)


@model
def Microphone():
    """On a floor stand, facing -x at the height of the speaker"""
    parts = [tube("foot", 0.45, 0.06, (0, 0, 0.03), DARK, seg=24), tube("pole", 0.04, 1.1, (0, 0, 0.55), STEEL, seg=10), rod("body", 0.08, 0.5, (-0.12, 0, 1.12), DARK, 14, 0.06), blob("mesh", (0.15, 0.14, 0.14), (-0.4, 0, 1.12), STEEL)]
    join("Body", parts)
    anchor("Plug", 0.13, 0, 1.12)


@model
def FrequencyMeter():
    """A bench instrument with a large display"""
    parts = [box("case", (2.3, 1.0, 1.15), (0, 0, 0.62), mat("Paint", "334155"), 0.06), box("lcd", (1.9, 0.03, 0.62), (0, -0.5, 0.78), BLACK), *[box("foot", (0.2, 0.7, 0.08), (s * 0.8, 0, 0.03), RUBBER) for s in (-1, 1)], tube("knob", 0.1, 0.08, (0.7, -0.53, 0.26), STEEL, "Y", 16), lettering("name", "FREQUENCY METER", 0.16, (-0.3, -0.505, 0.27), WHITE)]
    join("Case", parts)
    anchor("Display", 0, -0.53, 0.78)
    anchor("Plug", 1.0, -0.5, 0.26)


# ---- spectra ----------------------------------------------------------------
@model
def Rainbow():
    """A spectrum from 350 to 850 nm along x from -3,75 to 3,75, and 1 high. White light, black, or both ends invisible."""
    x = lambda nm: (nm - 600) / 500 * 7.5
    steps = 62
    strips = []
    for i in range(steps):
        a, b = 380 + 370 * i / steps, 380 + 370 * (i + 1) / steps
        strips.append(box("s", (x(b) - x(a), 0.02, 1), (x((a + b) / 2), 0, 0.5), mat("Flat", light_colour((a + b) / 2))))
    join("White", strips, (0, 0, 0))
    join("Black", [box("b", (x(750) - x(380), 0.02, 1), (x(565), 0.004, 0.5), mat("Flat", "05070B"))], (0, 0, 0))
    grey, dark = mat("Flat", "6B7280"), mat("Flat", "596072")
    ends = []
    for a, b in ((350, 380), (750, 850)):
        ends.append(box("e", (x(b) - x(a), 0.02, 1), (x((a + b) / 2), 0, 0.5), grey))
        n = round((b - a) / 10)
        ends += [box("h", (0.05, 0.022, 1), (x(a + 5 + i * 10), 0, 0.5), dark) for i in range(n)]
    join("Invisible", ends, (0, 0, 0))


# ---- the night sky (red shift and night vision) -----------------------------
@model
def NightSky():
    """Dark sky all round, stars, and open ground"""
    rng = random.Random(11)
    def dome(bm):
        bmesh.ops.create_uvsphere(bm, u_segments=32, v_segments=20, radius=120)
        bmesh.ops.reverse_faces(bm, faces=bm.faces)
    from_bmesh("WallSky", dome, mat("Flat", "0C1226"))
    def stars(bm):
        for _ in range(520):
            up, a = rng.uniform(-0.02, 0.9), rng.uniform(0, math.tau)
            d = Vector((math.cos(a) * math.sqrt(1 - up * up), math.sin(a) * math.sqrt(1 - up * up), up)) * 110
            size = rng.choice((0.12, 0.16, 0.16, 0.2, 0.3))
            q = (-d).to_track_quat("Z", "Y")
            v = [bm.verts.new(d + q @ Vector((math.cos(k * math.tau / 5) * size, math.sin(k * math.tau / 5) * size, 0))) for k in range(5)]
            bm.faces.new(v)
    from_bmesh("WallStars", stars, mat("Flat", "E6ECFF"))
    join("Ground", [tube("ground", 100, 0.2, (0, 0, -0.1), mat("Matte", "232B2A"), seg=48), flat("koppie", [(-90, -1), (-90, 3), (-70, 7), (-52, 7.4), (-44, 3), (-20, 2), (0, 3.2), (24, 2.2), (40, 8), (56, 8.4), (66, 4), (90, 5), (90, -1)], 70, mat("Flat", "111827"))])


@model
def Galaxy():
    """A spiral galaxy seen at a slant, about 2 across, with its middle at the origin"""
    rng = random.Random(4)
    tilt = Matrix.Rotation(math.radians(58), 3, "X")
    def stars(n, size, radius, spread, thick):
        def build(bm):
            for _ in range(n):
                t = rng.random() ** 0.7
                arm = rng.choice((0, math.pi))
                a = arm + t * 5.2 + rng.gauss(0, spread)
                r = 0.1 + t * radius
                p = tilt @ Vector((r * math.cos(a), r * math.sin(a), rng.gauss(0, thick)))
                s = size * rng.uniform(0.6, 1.3)
                v = [bm.verts.new(p + Vector(q) * s) for q in ((1, 1, 1), (1, -1, -1), (-1, 1, -1), (-1, -1, 1))]
                for f in ((0, 1, 2), (0, 3, 1), (0, 2, 3), (1, 3, 2)):
                    bm.faces.new([v[i] for i in f])
        return build
    join("Arms", [from_bmesh("blue", stars(330, 0.011, 0.95, 0.28, 0.02), mat("Flat", "9DB8FF")), from_bmesh("white", stars(260, 0.012, 0.8, 0.4, 0.025), mat("Flat", "F4F1FF")), from_bmesh("pink", stars(50, 0.016, 0.85, 0.16, 0.01), mat("Flat", "FF9DB5"))])
    def middle(bm):
        bmesh.ops.create_uvsphere(bm, u_segments=14, v_segments=8, radius=1)
        bmesh.ops.scale(bm, vec=(0.17, 0.17, 0.1), verts=bm.verts)
        bmesh.ops.rotate(bm, matrix=tilt, verts=bm.verts)
    from_bmesh("Middle", middle, mat("Flat", "FFF0C9"))
    def haze(bm):
        ring = [tilt @ Vector((math.cos(k * math.tau / 32), math.sin(k * math.tau / 32), 0)) for k in range(32)]
        bm.faces.new([bm.verts.new(p * 0.42) for p in ring])
        bm.faces.new([bm.verts.new(p * 0.68 - Vector((0, 0.002, 0))) for p in ring])
    from_bmesh("Haze", haze, mat("Beam", "2F3E78"))


@model
def Telescope():
    """A large telescope in its dome, like SALT near Sutherland"""
    white, base = mat("Matte", "C8D0DA"), mat("Matte", "9AA5B1")
    parts = [lathe("house", [(0, 0), (0.86, 0), (0.86, 0.62), (0.92, 0.64), (0.92, 0.7), (0, 0.7)], base, seg=28, smooth=False)]
    dome = lathe("dome", [(0.86, 0.7), (0.84, 0.92), (0.72, 1.22), (0.5, 1.44), (0.24, 1.55), (0, 1.58)], white, seg=20, smooth=False)
    parts += [dome, box("door", (0.3, 0.05, 0.42), (0, -0.86, 0.21), DARK), box("tower", (0.24, 0.24, 1.9), (1.05, 0.2, 0.95), base), box("cap", (0.3, 0.3, 0.08), (1.05, 0.2, 1.92), white)]
    slit = [leaning(box("slit", (0.34, 0.05, 0.62), (-0.5, -0.36, 1.2), mat("Flat", "FFD98A")), 0)]
    slit[0].data.transform(Matrix.Rotation(math.radians(-45), 4, "X"))
    slit[0].data.transform(Matrix.Rotation(math.radians(-54), 4, "Z"))
    parts += slit
    parts.append(lathe("koppie", [(0, 0.01), (1.35, 0), (2.0, -0.35), (3.4, -1.4), (5.2, -2.6)], mat("Matte", "2B3432"), seg=24))
    join("Building", parts)
    anchor("Opening", -0.5, -0.36, 1.25)


# ---- the photoelectric effect -----------------------------------------------
@model
def Photocell():
    """A demonstration photocell lying along x: light falls on Plate and electrons cross to Collector."""
    y = 2.5
    def glass_wall(bm):
        prof = [(0.12, -2.45), (0.5, -2.4), (0.76, -2.2), (0.85, -1.9), (0.85, 1.9), (0.76, 2.2), (0.5, 2.4), (0.12, 2.45)]
        rings = [[bm.verts.new((px, r * math.cos(k * math.tau / 36), y + r * math.sin(k * math.tau / 36))) for k in range(36)] for r, px in prof]
        for a, b in zip(rings, rings[1:]):
            for k in range(36):
                bm.faces.new((a[k], a[(k + 1) % 36], b[(k + 1) % 36], b[k]))
    from_bmesh("Glass", glass_wall, CLEAR, smooth=True)
    plate = rod("plate", 0.62, 0.06, (-1.75, 0, y), mat("Metal", "C9CED6"), 36)
    join("Plate", [plate], (-1.75, 0, y))
    collector = lathe("ring", [(0.3, -0.03), (0.62, -0.03), (0.62, 0.03), (0.3, 0.03), (0.3, -0.03)], STEEL, seg=36, smooth=False)
    along(collector).location = (1.75, 0, y)
    mesh = [box("wire", (0.012, 0.012, 0.62), (1.75, d, y), STEEL) for d in (-0.2, -0.1, 0, 0.1, 0.2)] + [box("wire", (0.012, 0.62, 0.012), (1.75, 0, y + d), STEEL) for d in (-0.2, -0.1, 0, 0.1, 0.2)]
    join("Collector", [collector, *mesh])
    ends = []
    for s in (-1, 1):
        ends += [rod("cap", 0.2, 0.28, (s * 2.5, 0, y), BRASS, 20), rod("lead", 0.04, 0.8, (s * 2.1, 0, y), STEEL, 10), rod("knob", 0.07, 0.16, (s * 2.7, 0, y), RED if s > 0 else BLACK, 12)]
    join("Ends", ends)
    legs = []
    for x in (-1.98, 1.98):
        legs += [box("foot", (0.36, 1.3, 0.1), (x, 0.1, 0.05), DARK, 0.02), box("post", (0.12, 0.12, 1.5), (x, 0.35, 0.82), DARK, 0.01), lathe("saddle", [(0.86, -0.07), (0.92, -0.07), (0.92, 0.07), (0.86, 0.07), (0.86, -0.07)], DARK, seg=32, smooth=False)]
        along(legs[-1]).location = (x, 0, y)
    join("Stand", legs)
    anchor("PlateFace", -1.71, 0, y)
    anchor("CollectorFace", 1.72, 0, y)
    anchor("PlatePost", -2.78, 0, y)
    anchor("CollectorPost", 2.78, 0, y)


@model
def LightSource():
    """A lamp that gives one frequency at a time. It shines along -x from the anchor Lens and hangs from its own stand. Colour the part Lens."""
    parts = [box("house", (1.15, 0.8, 0.8), (0.75, 0, 0), mat("Paint", "374151"), 0.06), rod("barrel", 0.26, 0.42, (0.05, 0, 0), DARK, 24), box("scale", (0.62, 0.02, 0.2), (0.78, -0.41, 0.06), IVORY)]
    parts += [box("vent", (0.7, 0.5, 0.02), (0.78, 0, 0.41 + i * 0.0), BLACK) for i in range(1)] + [box("fin", (0.04, 0.6, 0.12), (0.5 + i * 0.14, 0, 0.45), BLACK) for i in range(5)] + [box("tick", (0.012, 0.03, 0.12), (0.52 + i * 0.065, -0.42, 0.06), BLACK) for i in range(9)]
    join("House", parts)
    join("Lens", [rod("lens", 0.21, 0.04, (-0.17, 0, 0), mat("Glow", "FFFFFF"), 24)], (0, 0, 0))
    anchor("Lens", -0.2, 0, 0)
    anchor("Middle", 0.75, 0, 0)


@model
def LampPole():
    """Holds the LightSource behind the photocell. The top is at z = 5."""
    join("Pole", [box("foot", (1.1, 1.0, 0.1), (0, 0, 0.05), DARK, 0.02), tube("pole", 0.055, 5.0, (0, 0, 2.5), STEEL, seg=12)])


# ---- the spectroscope bench -------------------------------------------------
@model
def DischargeTube():
    """A gas discharge tube on its high-voltage stand. Colour the part Gas. The part Cover hides the tube."""
    join("Stand", [box("base", (1.1, 0.9, 0.42), (0, 0.05, 0.21), mat("Paint", "334155"), 0.04), box("back", (0.14, 0.12, 2.3), (0, 0.32, 1.4), DARK, 0.02), box("low", (0.2, 0.42, 0.16), (0, 0.14, 0.52), DARK, 0.02), box("high", (0.2, 0.42, 0.16), (0, 0.14, 2.42), DARK, 0.02), tube("switch", 0.06, 0.06, (0.32, -0.42, 0.22), RED, "Y", 12)])
    lathe("Glass", [(0, 0.6), (0.085, 0.62), (0.085, 1.0), (0.035, 1.1), (0.035, 1.85), (0.085, 1.95), (0.085, 2.32), (0, 2.34)], CLEAR, seg=18)
    lathe("Gas", [(0, 0.66), (0.062, 0.68), (0.062, 1.0), (0.022, 1.1), (0.022, 1.85), (0.062, 1.95), (0.062, 2.28), (0, 2.3)], mat("Glow", "FFFFFF"), seg=14)
    join("Cover", [box("front", (0.62, 0.04, 2.1), (0, -0.3, 1.47), mat("Matte", "1F2937")), box("side", (0.04, 0.62, 2.1), (-0.31, 0, 1.47), mat("Matte", "1F2937")), box("top", (0.66, 0.66, 0.05), (0, 0, 2.54), mat("Matte", "1F2937")), lettering("mark", "?", 0.8, (0, -0.33, 1.6), YELLOW)])
    anchor("Slit", 0.1, 0, 1.45)


@model
def WhiteLamp():
    """A white lamp in a housing, shining towards +x"""
    join("House", [box("base", (0.9, 0.7, 0.1), (0, 0, 0.05), DARK, 0.02), tube("post", 0.05, 0.9, (0, 0, 0.55), STEEL, seg=10), box("house", (0.8, 0.7, 0.8), (0, 0, 1.45), mat("Paint", "374151"), 0.06), rod("barrel", 0.24, 0.3, (0.5, 0, 1.45), DARK, 22)])
    join("Lens", [rod("lens", 0.2, 0.03, (0.65, 0, 1.45), mat("Glow", "FFFFFF"), 22)])
    anchor("Lens", 0.67, 0, 1.45)


@model
def GasCell():
    """A glass cell of cool gas, for absorption. Colour the part Gas."""
    join("Stand", [box("base", (0.7, 0.6, 0.08), (0, 0, 0.04), DARK, 0.02), tube("post", 0.045, 1.0, (0, 0, 0.55), STEEL, seg=10), box("cradle", (0.6, 0.3, 0.06), (0, 0, 1.08), DARK, 0.01)])
    join("Glass", [rod("wall", 0.34, 1.0, (0, 0, 1.45), CLEAR, 28)])
    join("Gas", [rod("gas", 0.3, 0.94, (0, 0, 1.45), mat("Beam", "BBD4F0"), 24)])


@model
def Spectroscope():
    """Light enters the slit at the left. A diffraction grating on the table spreads it, and a camera at the right sees the spectrum."""
    body = [lathe("foot", [(0, 0), (0.75, 0), (0.75, 0.08), (0.14, 0.18), (0.14, 1.0), (0.62, 1.04), (0.62, 1.12), (0, 1.12)], DARK, seg=30, smooth=False)]
    body += [rod("collimator", 0.13, 1.3, (-1.05, 0, 1.45), BRASS, 20), rod("ring", 0.16, 0.1, (-0.45, 0, 1.45), DARK, 20), rod("slit", 0.17, 0.08, (-1.72, 0, 1.45), DARK, 20), box("arm", (1.1, 0.1, 0.08), (-0.8, 0, 1.08), DARK), box("rest", (0.1, 0.1, 0.24), (-1.1, 0, 1.22), DARK)]
    join("Body", body)
    join("Grating", [box("glass", (0.03, 0.5, 0.5), (0, 0, 1.45), mat("Glass", "9FC5E8")), box("frame", (0.06, 0.6, 0.05), (0, 0, 1.2), DARK), box("frame", (0.06, 0.6, 0.05), (0, 0, 1.7), DARK), box("frame", (0.06, 0.05, 0.5), (0, 0.29, 1.45), DARK), box("frame", (0.06, 0.05, 0.5), (0, -0.29, 1.45), DARK)])
    # The camera looks back at the grating along the middle of the first order, 20 degrees from the straight line.
    a = math.radians(20)
    cam = [box("case", (0.62, 0.5, 0.46), (1.75, 0, 1.45), DARK, 0.05), rod("lens", 0.2, 0.2, (1.36, 0, 1.45), BLACK, 22), rod("rim", 0.21, 0.03, (1.26, 0, 1.45), STEEL, 22), tube("post", 0.05, 1.2, (1.75, 0, 0.62), STEEL, seg=10), box("foot", (0.6, 0.5, 0.06), (1.75, 0, 0.03), DARK, 0.01)]
    c = join("Camera", cam, (0, 0, 0))
    c.data.transform(Matrix.Rotation(-a, 4, "Z"))
    anchor("Slit", -1.76, 0, 1.45)
    anchor("Grating", 0.02, 0, 1.45)
    anchor("Plug", 2.05 * math.cos(a), -2.05 * math.sin(a), 1.45)


@model
def BigScreen():
    """A large monitor, 8,4 wide and 3,7 high, standing with its lower edge at z = 1,75. Draw on it at y = -0,06."""
    join("Frame", [box("back", (8.7, 0.2, 4.0), (0, 0.08, 3.6), BLACK, 0.05), box("neck", (0.9, 0.24, 1.7), (0, 0.2, 0.9), DARK, 0.03), box("foot", (3.4, 1.4, 0.1), (0, 0.2, 0.05), DARK, 0.03)])
    join("Screen", [box("screen", (8.4, 0.02, 3.7), (0, -0.03, 3.6), SCREEN)])


# ---- night vision -----------------------------------------------------------
def rhino(hide, horn, foot):
    """The parts of a white rhino that faces +x, and its horns"""
    parts = [blob("body", (1.05, 0.52, 0.6), (0, 0, 1.12), hide, 18, 12), blob("rump", (0.6, 0.5, 0.62), (-0.62, 0, 1.12), hide, 14, 10), blob("chest", (0.56, 0.48, 0.6), (0.66, 0, 1.18), hide, 14, 10), blob("hump", (0.42, 0.3, 0.3), (0.8, 0, 1.56), hide, 12, 8), blob("neck", (0.56, 0.3, 0.36), (1.16, 0, 1.18), hide, 12, 8, 24),
             blob("head", (0.55, 0.23, 0.25), (1.62, 0, 0.86), hide, 14, 8, 36), blob("mouth", (0.22, 0.21, 0.18), (1.98, 0, 0.62), hide, 12, 8)]
    for x, y in ((-0.75, 0.24), (-0.65, -0.26), (0.62, 0.24), (0.74, -0.26)):
        parts += [tube("leg", 0.16, 0.8, (x, y, 0.42), hide, seg=12, top=0.22), tube("foot", 0.18, 0.12, (x, y, 0.06), foot, seg=12)]
    for s in (-1, 1):
        parts.append(leaning(tube("ear", 0.07, 0.26, (1.3, s * 0.17, 1.33), hide, seg=8, top=0.02), 12))
        parts.append(blob("eye", (0.03, 0.02, 0.03), (1.6, s * 0.215, 0.98), BLACK, 8, 6))
    parts.append(pipe("tail", [(-1.18, 0, 1.3), (-1.28, 0, 1.0), (-1.26, 0, 0.72)], 0.035, hide, 6))
    def spike(name, x, z, h, r, lean):
        o = lathe(name, [(r, 0), (r * 0.75, h * 0.35), (r * 0.4, h * 0.7), (0, h)], horn, seg=12)
        leaning(o, lean).location = (x, 0, z)
        return o
    return parts, [spike("front", 2.0, 0.76, 0.72, 0.12, 24), spike("rear", 1.78, 0.98, 0.34, 0.1, 22)]


@model
def Rhino():
    """About 3,6 long, facing the viewer's right. Colour the parts Body and Horns."""
    body, horns = rhino(mat("Matte", "6E6A66"), mat("Matte", "C9BFA8"), mat("Matte", "4A4744"))
    join("Body", body, (0, 0, 0))
    join("Horns", horns, (0, 0, 0))


@model
def ThornTree():
    """A flat-topped acacia, about 4 high. Colour the parts Trunk and Leaves."""
    trunk = mat("Matte", "4A3A2C")
    join("Trunk", [pipe("t", bend(p, 0.4, 3), r, trunk, 8) for p, r in (([(0, 0, 0), (0.1, 0, 1.4), (-0.1, 0, 2.2)], 0.13), ([(-0.05, 0, 1.9), (-0.7, 0.1, 2.7), (-1.4, 0, 3.3)], 0.07), ([(-0.05, 0, 2.0), (0.6, 0, 2.7), (1.3, 0.1, 3.3)], 0.07), ([(-0.1, 0, 2.1), (0, 0.2, 2.9), (0.1, 0.2, 3.5)], 0.06))])
    join("Leaves", [blob("l", (rx, rx * 0.8, 0.2), (x, y, z), mat("Matte", "4C6B38"), 12, 6) for x, y, z, rx in ((-1.4, 0, 3.4, 0.9), (1.3, 0.1, 3.4, 0.95), (0, 0.2, 3.6, 1.1), (-0.6, -0.4, 3.55, 0.8), (0.7, 0.5, 3.6, 0.8))])


@model
def ImageTube():
    """The tube inside night-vision goggles, cut open and much enlarged. Light comes in at the left and the picture is on Screen at the right."""
    y, half = 0, []
    def shell(name, profile, m, a0, a1, seg=28):
        """An open part of a tube around x: profile is (radius, x)."""
        def build(bm):
            rings = [[bm.verts.new((px, r * math.cos(math.radians(a0 + (a1 - a0) * k / seg)), r * math.sin(math.radians(a0 + (a1 - a0) * k / seg)))) for k in range(seg + 1)] for r, px in profile]
            for a, b in zip(rings, rings[1:]):
                for k in range(seg):
                    bm.faces.new((a[k], a[k + 1], b[k + 1], b[k]))
        return from_bmesh(name, build, m, smooth=False)
    # Open towards the viewer (-y) and upwards, so the electrons can be seen.
    case = [shell("case", [(0.95, -2.6), (1.05, -2.6), (1.05, 2.3), (0.95, 2.3), (0.95, -2.6)], mat("Paint", "3B4636"), -62, 128)]
    case += [shell("rim", [(0.95, x - 0.06), (1.12, x - 0.06), (1.12, x + 0.06), (0.95, x + 0.06), (0.95, x - 0.06)], BLACK, -62, 128) for x in (-2.55, 2.25)]
    case += [box("foot", (0.2, 0.9, 0.16), (x, 0.1, -1.06), DARK, 0.02) for x in (-1.8, 1.6)] + [box("cut", (4.9, 0.1, 0.012), (-0.15, 0.47, -0.885), BRASS)]
    join("Case", case)
    lens = lathe("Lens", [(0, -0.16), (0.5, -0.12), (0.9, 0), (0.5, 0.12), (0, 0.16)], CLEAR, seg=32)
    along(lens).location = (-2.4, 0, 0)
    join("Cathode", [rod("cathode", 0.88, 0.05, (-1.0, 0, 0), mat("Paint", "B58A4A"), 36)], (-1.0, 0, 0))
    join("Screen", [rod("screen", 0.88, 0.06, (1.5, 0, 0), mat("Glow", "14532D"), 36)], (1.5, 0, 0))
    anchor("Lens", -2.6, 0, 0)
    anchor("Cathode", -0.97, 0, 0)
    anchor("Screen", 1.46, 0, 0)
    anchor("Out", 2.4, 0, 0)


@model
def GoggleView():
    """What the ranger sees: a round picture of the bush, 3,4 across, with its middle at the origin. Colour every part."""
    r = 1.6
    def disc(name, points, y, colour):
        return flat(name, points, y, mat("Flat", colour))
    ring = [(r * math.cos(k * math.tau / 48), r * math.sin(k * math.tau / 48)) for k in range(48)]
    disc("Sky", ring, 0, "0F3D22")
    low = [(math.cos(a) * r, math.sin(a) * r) for a in (math.radians(192 + i * 156 / 24) for i in range(25))]
    disc("Ground", low, -0.01, "1F6B3A")
    join("Moon", [disc("m", [(-0.85 + 0.17 * math.cos(k * math.tau / 20), 0.95 + 0.17 * math.sin(k * math.tau / 20)) for k in range(20)], -0.02, "9AF5B5")])
    def flatten(o, size, x, y, z):
        """Press a model flat, so it looks drawn on the picture."""
        o.data.transform(Matrix.Translation((x, y, z)) @ Matrix.Diagonal((size, 0.004, size, 1)))
        return o
    skin = mat("Flat", "6EE7A0")
    body, horns = rhino(skin, mat("Flat", "B9FFD2"), mat("Flat", "3FAF6C"))
    flatten(join("Animal", body, (0, 0, 0)), 0.56, -0.2, -0.05, -0.72)
    flatten(join("Horns", horns, (0, 0, 0)), 0.56, -0.2, -0.05, -0.72)
    crown = [blob("l", (rx, 0.1, 0.13), (x, 0, z), mat("Flat", "17502C"), 12, 6) for x, z, rx in ((-1.12, 0.42, 0.3), (-0.62, 0.42, 0.34), (-0.86, 0.5, 0.4))]
    crown += [pipe("t", p, 0.035, mat("Flat", "17502C"), 6) for p in ([(-0.85, 0, -0.4), (-0.84, 0, 0.1)], [(-0.84, 0, 0.08), (-1.1, 0, 0.42)], [(-0.84, 0, 0.08), (-0.62, 0, 0.42)])]
    flatten(join("Tree", crown, (0, 0, 0)), 1, 0, -0.025, 0)
    rim = lathe("Rim", [(r - 0.02, -0.08), (r + 0.16, -0.08), (r + 0.16, 0.08), (r - 0.02, 0.08), (r - 0.02, -0.08)], BLACK, seg=48, smooth=False)
    rim.data.transform(Matrix.Rotation(math.pi / 2, 4, "X"))
