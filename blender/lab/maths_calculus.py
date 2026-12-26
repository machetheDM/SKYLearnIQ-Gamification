"""Models that only the Mathematics activities of the topic Calculus need. See docs/maths-authoring.md. 1 unit is 1 m unless a model says otherwise."""
import random

from .kit import *  # noqa: F401,F403


def leaves(x, y, z, r, m):
    """A rough round ball of leaves."""
    return from_bmesh("leaf", lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=r), m, at=(x, y, z))


def garden_tree(x, y, h, m, bark):
    return [tube("trunk", h * 0.045, h * 0.55, (x, y, h * 0.27), bark, seg=7, top=h * 0.03)] + [leaves(x + dx * h, y + dy * h, dz * h, r * h, m) for dx, dy, dz, r in ((0, 0, 0.72, 0.27), (0.2, 0.05, 0.58, 0.2), (-0.2, 0.02, 0.6, 0.21))]


def palm(x, y, h, green, bark):
    """A palm tree with nine bent leaves."""
    parts = [pipe("trunk", [(x, y, 0), (x + 0.12, y, h * 0.4), (x + 0.05, y, h * 0.75), (x + 0.2, y, h)], 0.13, bark, 7)]
    for k in range(9):
        a = k * math.tau / 9 + 0.2

        def leaf(bm, a=a):
            row = []
            for t in range(6):
                d, z = t * 0.42, 0.55 * math.sin(t * 0.62) - 0.12 * t * t * 0.35
                w = (0.05, 0.24, 0.3, 0.25, 0.15, 0.02)[t]
                row.append([bm.verts.new((d * math.cos(a) - s * w * math.sin(a), d * math.sin(a) + s * w * math.cos(a), z - (0 if s == 0 else 0.12))) for s in (-1, 0, 1)])
            for p, q in zip(row, row[1:]):
                bm.faces.new((p[0], p[1], q[1], q[0])), bm.faces.new((p[1], p[2], q[2], q[1]))
        parts.append(from_bmesh("leaf", leaf, green, at=(x + 0.2, y, h)))
    return parts


def sky(colour, width=340, far=80, high=190, name="Sky"):
    join(name, [box("sky", (width, 0.1, high), (0, far, 40), mat("Flat", colour))])


@model
def CalculusSkatePark():
    """Room: a skate park next to the beach. The concrete floor is at z = 0."""
    floor, line, sand, sea, foam = mat("Matte", "C4C8CC"), mat("Matte", "A9AFB5"), mat("Matte", "E9D6A6"), mat("Matte", "3E9CC0"), mat("Matte", "F2FAFC")
    join("Ground", [box("floor", (80, 13, 0.2), (0, 2.5, -0.11), floor)] + [box("joint", (0.05, 13, 0.02), (x * 4 - 40, 2.5, -0.012), line) for x in range(21)] + [box("joint", (80, 0.05, 0.02), (0, y, -0.012), line) for y in (-3, 1, 5)] + [box("sand", (200, 16, 0.2), (0, 17, -0.16), sand), box("sea", (320, 52, 0.2), (0, 51, -0.2), sea), box("foam", (320, 0.7, 0.05), (0, 25.2, -0.08), foam), box("foam", (320, 0.3, 0.05), (0, 28.5, -0.08), foam)])
    wall = [box("wall", (13, 0.35, 1.5), (x, 8.6, 0.7), mat("Matte", c), 0.04) for x, c in ((-26, "F4B942"), (-13, "4FB0AE"), (0, "E76F51"), (13, "7A6FB3"), (26, "F4B942"))]
    rnd = random.Random(8)
    for x, c in ((-26, "E76F51"), (-13, "F6E7CB"), (0, "F9D56E"), (13, "F6E7CB"), (26, "4FB0AE")):
        wall += [tube("spot", rnd.uniform(0.2, 0.5), 0.02, (x + d * 2.6, 8.41, rnd.uniform(0.6, 0.9)), mat("Matte", c), axis="Y", seg=20) for d in (-2, -1, 0, 1, 2)]
    join("Mural", wall)
    green, bark = mat("Matte", "4C8B4A"), mat("Matte", "8A6B4C")
    join("Palms", [p for x, y, h in ((-17, 11.5, 6.4), (-8.5, 12.5, 5.6), (8, 12, 6.2), (15.5, 11, 5.4), (22, 13, 6.6), (-25, 12.5, 6)) for p in palm(x, y, h, green, bark)])
    ship = side_profile("hull", [(-4, 0), (3.6, 0), (4.6, 1.3), (-4.4, 1.3)], 1.6, mat("Matte", "8C2F39"), bevel=0.05)
    ship.location = (-20, 62, 0)
    join("Ship", [ship, box("deck", (6, 1.3, 0.9), (-20.4, 62, 1.7), mat("Matte", "D8913A")), box("bridge", (1.1, 1.3, 2), (-23, 62, 2.2), WHITE)])
    sky("CBE7F5")


def house(x, y, w, d, h, wall, roof, name="house"):
    """A small house with a pitched roof, a door and two windows on its front."""
    top = side_profile("roof", [(-w / 2 - 0.35, 0), (w / 2 + 0.35, 0), (0, w * 0.24)], d + 0.6, mat("Matte", roof), bevel=0.02)
    top.location = (x, y, h)
    f = y - d / 2 - 0.02
    return [box(name, (w, d, h), (x, y, h / 2), mat("Matte", wall), 0.03), top, box("door", (0.9, 0.06, 2.0), (x, f, 1.0), mat("Matte", "7A4A2B")), *[box("window", (1.1, 0.06, 1.0), (x + s * w * 0.3, f, 1.5), mat("Matte", "4B6E8A")) for s in (-1, 1)], *[box("sill", (1.25, 0.1, 0.08), (x + s * w * 0.3, f - 0.03, 0.96), WHITE) for s in (-1, 1)]]


@model
def CalculusGarden():
    """Room: a garden behind a house, where new lawn is laid. The bare soil is at z = 0."""
    soil, path, bark = mat("Matte", "B08D66"), mat("Matte", "D7D0C2"), mat("Matte", "6B4A2F")
    rnd = random.Random(5)
    join("Ground", [box("lawn", (160, 90, 0.2), (0, 20, -0.14), mat("Matte", "86AE5C")), box("soil", (13, 10.5, 0.2), (0, 0.6, -0.1), soil, 0.03)]
         + [box("slab", (1.1, 1.1, 0.08), (-13.5 + 0.1 * (k % 2), -5 + k * 1.35, -0.02), path, 0.03) for k in range(9)] + [ball("stone", rnd.uniform(0.04, 0.09), (rnd.uniform(-6, 6), rnd.uniform(-4, 5.4), 0), mat("Matte", "9A7A56")) for _ in range(40)])
    join("Edging", [box("edge", (13.4, 0.16, 0.2), (0, y, 0), path, 0.03) for y in (-4.7, 5.9)] + [box("edge", (0.16, 10.8, 0.2), (x, 0.6, 0), path, 0.03) for x in (-6.6, 6.6)])
    join("House", house(-9, 19, 12, 6, 3.4, "F0DFC2", "9A4B33") + house(9.5, 22, 10, 6, 3.2, "DCE7E3", "5B6B73", "home"))
    join("Fence", [box("post", (0.14, 0.14, 1.5), (x * 1.6 - 32, 12.5, 0.7), WOOD) for x in range(41)] + [box("rail", (64, 0.07, 0.16), (0, 12.4, z), WOOD) for z in (0.45, 1.15)])
    join("Trees", garden_tree(-15, 9, 6, mat("Matte", "5C8C3F"), bark) + garden_tree(15, 10, 6.6, mat("Matte", "4E7F3A"), bark) + garden_tree(3, 15, 7, mat("Matte", "4E7F3A"), bark))
    # a wheelbarrow with rolls of new lawn
    roll, dirt = mat("Matte", "6FA548"), mat("Matte", "7A5A3C")
    barrow = [side_profile("tray", [(-0.9, 0.9), (0.9, 0.9), (0.6, 0.4), (-0.55, 0.4)], 1.0, mat("Paint", "2563EB"), bevel=0.02), tube("wheel", 0.3, 0.14, (0.95, 0, 0.3), RUBBER, axis="Y", seg=20)]
    barrow += [pipe("bar", [(-1.7, s * 0.42, 0.78), (-0.6, s * 0.42, 0.5), (0.95, s * 0.12, 0.3)], 0.035, STEEL, 8) for s in (-1, 1)] + [box("leg", (0.06, 0.06, 0.45), (-0.5, s * 0.42, 0.22), STEEL) for s in (-1, 1)]
    barrow += [tube("turf", 0.2, 0.9, (dx, 0, z), roll, axis="Y", seg=16) for dx, z in ((-0.42, 0.98), (0.0, 0.98), (0.42, 0.98), (-0.2, 1.32), (0.2, 1.32))] + [tube("end", 0.13, 0.92, (dx, 0, z), dirt, axis="Y", seg=14) for dx, z in ((-0.42, 0.98), (0.0, 0.98), (0.42, 0.98), (-0.2, 1.32), (0.2, 1.32))]
    b = join("Barrow", barrow, (0, 0, 0))
    b.location = (-9.6, 4.2, -0.02)
    sky("CBE4F3")


@model
def CalculusNight():
    """Room: hills, a few lit farmhouses, stars and a moon. Everything is Flat, so that it stays dark. The road stands at y = 0."""
    rnd = random.Random(7)
    stars = [box("star", (s, 0.02, s), (rnd.uniform(-46, 46), 77, rnd.uniform(9, 46)), mat("Flat", c)) for s, c in [(rnd.choice((0.1, 0.13, 0.2)), rnd.choice(("FFFFFF", "DCE6FF", "FFF1C9"))) for _ in range(170)]]
    join("Stars", stars)
    join("Moon", [ball("moon", 2.6, (17, 74, 26), mat("Flat", "F4EFD8")), ball("crater", 0.5, (16.2, 71.6, 26.8), mat("Flat", "DDD6B8")), ball("crater", 0.35, (17.9, 71.6, 25.4), mat("Flat", "DDD6B8"))])

    def ridge(name, y, base, seed, colour, high):
        r = random.Random(seed)
        pts, x = [(-90, -12)], -90
        while x < 90:
            pts.append((x, base + high * (math.sin(x * 0.07 + seed) + 0.5 * math.sin(x * 0.17 + 2 * seed)) + r.uniform(-0.2, 0.2)))
            x += 2.5
        pts.append((90, -12))
        o = side_profile(name, pts, 1.0, mat("Flat", colour), bevel=0.0)
        o.location = (0, y, 0)
        return o
    join("Far", [ridge("far", 60, 7.5, 3, "22345C", 2.4)])
    join("Near", [ridge("near", 42, 2.8, 5, "192848", 1.5)])
    farm = []
    for x, z, y in ((-15, 3.0, 40), (-13.6, 2.9, 40), (6, 3.3, 40), (19, 3.6, 40), (20.2, 3.6, 40)):
        farm += [box("hut", (1.5, 0.3, 1.0), (x, y, z), mat("Flat", "0F1A33")), box("light", (0.34, 0.1, 0.4), (x, y - 0.3, z), mat("Flat", "FFD66B"))]
    join("Farms", farm)
    join("Ground", [box("ground", (200, 60, 0.2), (0, 20, -9), mat("Flat", "101B33"))])
    sky("131E3D", far=80, high=220)


@model
def CalculusReflector():
    """A round reflector on a pole. Its middle is the origin, and it faces the viewer. Stretch the part Pole downwards: 1 is 1 m."""
    join("Pole", [tube("pole", 0.045, 1.0, (0, 0.06, -0.5), mat("Paint", "94A3B8"), seg=10)], (0, 0, 0))
    join("Rim", [tube("rim", 0.42, 0.06, (0, 0.03, 0), WHITE, axis="Y", seg=28)], (0, 0, 0))
    join("Disc", [tube("disc", 0.34, 0.05, (0, -0.01, 0), mat("Paint", "DC2626"), axis="Y", seg=28)], (0, 0, 0))
    join("Dot", [tube("dot", 0.12, 0.05, (0, -0.03, 0), WHITE, axis="Y", seg=20)], (0, 0, 0))


@model
def CalculusWorkshop():
    """Room: a workshop. The top of the workbench is at z = 0, and the wall with tools stands behind it. 1 unit is 10 cm."""
    top, wall, board = mat("Matte", "C99E68"), mat("Matte", "E6DFD2"), mat("Matte", "8FA6A0")
    join("Table", [box("plank", (44, 3.2, 0.5), (0, -6.4 + 3.24 * k, -0.25), mat("Matte", c), 0.03) for k, c in enumerate(("C99E68", "C2965F", "CDA36F", "C49A63", "C99E68", "BF945D"))])
    join("Wall", [box("wall", (120, 0.4, 60), (0, 14, 10), wall), box("tray", (30, 1.2, 0.3), (0, 13, 2.2), WOOD, 0.03), box("board", (34, 0.3, 10), (0, 13.7, 9), board, 0.04)])
    grip, blade = mat("Paint", "DC2626"), STEEL
    tools = []
    for k, x in enumerate((-13, -10.6, -8.4)):          # spanners and a screwdriver
        tools += [box("shaft", (0.45, 0.14, 4 - 0.6 * k), (x, 13.4, 9), blade, 0.04), tube("eye", 0.62, 0.16, (x, 13.4, 11.2 - 0.3 * k), blade, axis="Y", seg=16), tube("hole", 0.3, 0.2, (x, 13.38, 11.2 - 0.3 * k), board, axis="Y", seg=12), tube("end", 0.55, 0.16, (x, 13.4, 6.9 + 0.3 * k), blade, axis="Y", seg=16)]
    tools += [box("handle", (0.6, 0.3, 4.4), (-4.6, 13.4, 8.2), WOOD, 0.1), box("head", (2.6, 0.6, 1.0), (-4.6, 13.3, 10.8), DARK, 0.1)]                # hammer
    saw = side_profile("saw", [(-3.6, 0.1), (3.4, -0.9), (3.4, 1.0), (-3.6, 1.0)], 0.1, blade, bevel=0.0)
    saw.location = (2.6, 13.4, 9.4)
    tools += [saw, box("grip", (1.8, 0.34, 2.2), (6.9, 13.35, 9.4), WOOD, 0.3), box("slot", (0.8, 0.4, 1.1), (6.9, 13.3, 9.4), board, 0.15)]
    for x in (10.6, 12.4):
        tools += [box("grip", (0.6, 0.4, 2.2), (x, 13.4, 7.4), grip, 0.15), box("blade", (0.22, 0.14, 2.8), (x, 13.4, 9.8), blade)]
    join("Tools", tools)
    tins = []
    for x, c in ((-13, "2563EB"), (-11.2, "10B981"), (-9.4, "F59E0B"), (9.6, "7C3AED"), (11.4, "DC2626"), (13.2, "0E7490")):
        tins += [tube("tin", 0.75, 1.5, (x, 12.9, 3.1), mat("Paint", c), seg=20), tube("lid", 0.77, 0.12, (x, 12.9, 3.86), STEEL, seg=20)]
    join("Tins", tins)


@model
def CalculusFair():
    """Room: a fun fair on a lawn, with a big wheel and tents. The lawn is at z = 0."""
    rnd = random.Random(3)
    join("Ground", [box("lawn", (200, 100, 0.2), (0, 28, -0.12), mat("Matte", "86B060")), box("path", (200, 4, 0.05), (0, 7, -0.02), mat("Matte", "DCCFB4"))])
    tents = []
    for x, a in ((-18, "DC2626"), (-11.5, "2563EB"), (10, "F59E0B"), (16.5, "0E9F6E"), (24, "DC2626"), (-26, "7C3AED")):
        for k in range(8):
            tents.append(box("cloth", (0.6, 3, 2.1), (x - 2.1 + 0.6 * k, 12, 1.05), WHITE if k % 2 else mat("Matte", a)))
        tents += [lathe("top", [(3.4, 0), (1.4, 1.2), (0, 2.4)], mat("Matte", a), at=(x, 12, 2.05), seg=10, smooth=False), tube("pole", 0.04, 0.7, (x, 12, 4.7), STEEL, seg=6), box("flag", (0.6, 0.03, 0.34), (x + 0.32, 12, 4.86), YELLOW)]
    join("Tents", tents)
    cx, cz, r = 3.5, 7.4, 6.2
    wheel = [pipe("rim", [(cx + q * math.cos(k * math.tau / 36), y, cz + q * math.sin(k * math.tau / 36)) for k in range(37)], 0.1, mat("Paint", "E2E8F0"), 6) for y in (22, 23.2) for q in (r, r * 0.55)]
    for k in range(12):
        a = k * math.tau / 12
        wheel += [pipe("spoke", [(cx, 22.6, cz), (cx + r * math.cos(a), 22, cz + r * math.sin(a))], 0.05, mat("Paint", "E2E8F0"), 5), box("cabin", (1.0, 1.0, 0.9), (cx + r * math.cos(a), 22.6, cz + r * math.sin(a) - 0.7), mat("Paint", ("DC2626", "2563EB", "F59E0B", "0E9F6E")[k % 4]), 0.1)]
    wheel += [pipe("leg", [(cx + s * 3, y, 0), (cx, 22.6, cz)], 0.16, mat("Paint", "94A3B8"), 7) for s in (-1, 1) for y in (21.4, 23.8)]
    join("BigWheel", wheel)
    bark = mat("Matte", "6B4A2F")
    join("Trees", [p for x, y, h in ((-34, 20, 8), (-22, 24, 7), (-6, 27, 7.5), (14, 26, 8), (22, 23, 7), (33, 20, 8.5)) for p in garden_tree(x, y, h, mat("Matte", rnd.choice(("4E7F3A", "5C8C3F"))), bark)])
    sky("C3E2F6")


@model
def CalculusCart():
    """A roller coaster cart with two riders, 1,1 long, facing right. It rolls on z = 0."""
    red, skin, hair = mat("Paint", "DC2626"), mat("Matte", "8D5B3F"), mat("Matte", "1B1512")
    body = side_profile("body", [(-0.55, 0.12), (0.5, 0.12), (0.62, 0.3), (0.4, 0.5), (0.1, 0.36), (-0.35, 0.36), (-0.55, 0.62)], 0.62, red, bevel=0.03)
    join("Body", [body, box("stripe", (1.0, 0.64, 0.05), (0.0, 0, 0.2), YELLOW)])
    join("Wheels", [tube("wheel", 0.1, 0.08, (x, y, 0.1), DARK, axis="Y", seg=14) for x in (-0.36, 0.36) for y in (-0.3, 0.3)])
    join("Riders", [p for x, c in ((-0.3, "FACC15"), (0.08, "0E9F6E")) for p in (box("chest", (0.18, 0.34, 0.3), (x, 0, 0.5), mat("Matte", c), 0.05), ball("head", 0.12, (x + 0.01, 0, 0.78), skin), ball("hair", 0.122, (x - 0.015, 0, 0.805), hair), *[pipe("arm", [(x, s * 0.17, 0.6), (x + 0.1, s * 0.2, 0.8), (x + 0.14, s * 0.19, 0.98)], 0.035, skin, 6) for s in (-1, 1)])])


@model
def CalculusVillage():
    """Room: green hills with round huts and a clinic, cut open in front, so that a second graph can stand below the ground at z = 0."""
    rnd = random.Random(12)
    join("Ground", [box("veld", (220, 80, 0.4), (0, 40.6, -0.22), mat("Matte", "9DB565")), box("soil", (220, 1, 30), (0, 1.3, -15.3), mat("Matte", "B4875A")), box("clay", (220, 1, 30), (0, 1.25, -17.2), mat("Matte", "9A6F48")), box("road", (220, 2.6, 0.05), (0, 5.4, -0.02), mat("Matte", "D8BE97"))])
    hills = [from_bmesh("hill", lambda bm, r=r: bmesh.ops.create_uvsphere(bm, u_segments=28, v_segments=14, radius=r), mat("Matte", c), at=(x, y, -r * 0.72), smooth=True) for x, y, r, c in ((-34, 58, 32, "86A85A"), (4, 66, 38, "7D9F55"), (40, 60, 34, "8CAE5E"))]
    join("Hills", hills)
    huts = []
    for x, y, r, c in ((-20, 16, 1.9, "E8C9A0"), (-14.5, 19, 1.7, "A9D3C6"), (-25, 21, 1.8, "F1E4CC"), (13, 20, 1.8, "F1E4CC"), (19, 16, 2.0, "A9D3C6"), (25, 19, 1.7, "E8C9A0")):
        huts += [tube("wall", r, 2.0, (x, y, 1.0), mat("Matte", c), seg=20), lathe("thatch", [(r + 0.45, 0), (r * 0.5, 1.15), (0, 1.9)], mat("Matte", "A88950"), at=(x, y, 1.9), seg=20), box("door", (0.75, 0.1, 1.6), (x, y - r, 0.8), mat("Matte", "5B3A22"))]
    join("Huts", huts)
    clinic = house(-4, 17, 9, 5, 3.0, "F8FAFC", "4B6E8A", "clinic") + [box("cross", (1.0, 0.08, 0.3), (-4, 14.4, 2.55), mat("Paint", "DC2626")), box("cross", (0.3, 0.09, 1.0), (-4, 14.4, 2.55), mat("Paint", "DC2626"))]
    join("Clinic", clinic)
    join("Trees", [p for x, y, h in ((-31, 14, 5), (5.5, 21, 5.5), (31, 14, 5.4), (9, 25, 6)) for p in garden_tree(x, y, h, mat("Matte", "5C8C3F"), mat("Matte", "6B4A2F"))])
    sky("C9E5F5")


@model
def CalculusDrone():
    """A drone with four rotors and a medicine box, 1,5 wide. Its middle is the origin. Turn Rotor1 to Rotor4 about z."""
    arms = [pipe("arm", [(0, 0, 0.05), (sx * 0.55, sy * 0.4, 0.12)], 0.045, DARK, 7) for sx in (-1, 1) for sy in (-1, 1)] + [tube("motor", 0.08, 0.16, (sx * 0.55, sy * 0.4, 0.16), STEEL, seg=12) for sx in (-1, 1) for sy in (-1, 1)]
    join("Body", [box("shell", (0.5, 0.4, 0.2), (0, 0, 0.06), WHITE, 0.07), box("band", (0.52, 0.42, 0.05), (0, 0, 0.05), BLUE), ball("eye", 0.06, (0.27, 0, 0.04), DARK)] + arms, (0, 0, 0))
    join("Load", [box("box", (0.42, 0.34, 0.3), (0, 0, -0.2), mat("Paint", "F8FAFC"), 0.03), box("cross", (0.2, 0.36, 0.06), (0, 0, -0.2), RED), box("cross", (0.06, 0.361, 0.2), (0, 0, -0.2), RED)], (0, 0, 0))
    for n, (sx, sy) in enumerate(((-1, -1), (1, -1), (-1, 1), (1, 1))):
        join(f"Rotor{n + 1}", [box("blade", (0.56, 0.05, 0.012), (sx * 0.55, sy * 0.4, 0.26), mat("Matte", "475569")), tube("cap", 0.04, 0.05, (sx * 0.55, sy * 0.4, 0.27), RED, seg=10)], (sx * 0.55, sy * 0.4, 0.26))


@model
def CalculusFarm():
    """Room: a Karoo farm with a windpump and koppies. The ground is at z = 0."""
    rnd = random.Random(9)
    join("Ground", [box("veld", (220, 100, 0.2), (0, 28, -0.12), mat("Matte", "C9B27A")), box("slab", (7.4, 5.6, 0.16), (0, 0.4, -0.02), mat("Matte", "BFC3C7"), 0.03)] + [leaves(x, y, 0.1, r, mat("Matte", c)) for x, y, r, c in [(rnd.uniform(-40, 40), rnd.uniform(6, 34), rnd.uniform(0.25, 0.6), rnd.choice(("8D9A5B", "7B8A50", "A09A62"))) for _ in range(46)]])
    kop = []
    for x, y, w, h, c in ((-34, 62, 26, 9, "A88762"), (0, 70, 34, 7, "9C7D5C"), (36, 60, 24, 11, "A88762")):
        kop.append(from_bmesh("koppie", lambda bm, w=w, h=h: bmesh.ops.create_cone(bm, cap_ends=True, segments=16, radius1=w * 0.62, radius2=w * 0.34, depth=h), mat("Matte", c), at=(x, y, h / 2 - 0.2)))
    join("Koppies", kop)
    px, py, tall = -13, 12, 7.2
    pump = [pipe("leg", [(px + sx, py + sy, 0), (px + sx * 0.12, py + sy * 0.12, tall)], 0.06, STEEL, 6) for sx in (-1, 1) for sy in (-1, 1)] + [box("brace", (2 * k, 0.05, 0.05), (px, py - k, tall * (1 - k) / 0.88), STEEL) for k in (0.8, 0.55, 0.32)]
    for k in range(14):
        a = k * math.tau / 14
        pump.append(from_bmesh("blade", lambda bm, a=a: bm.faces.new([bm.verts.new((q * math.cos(a + d), 0.12 * d, q * math.sin(a + d))) for q, d in ((0.35, -0.1), (1.5, -0.16), (1.5, 0.16), (0.35, 0.1))]), mat("Metal", "D6DCE2"), at=(px, py - 0.35, tall + 0.1)))
    pump += [ball("hub", 0.14, (px, py - 0.35, tall + 0.1), DARK), box("tail", (1.5, 0.05, 0.9), (px + 1.5, py + 0.2, tall + 0.1), RED)]
    join("Windpump", pump)
    join("House", house(13, 20, 10, 6, 3.2, "F5EEDC", "7D8C94"))
    join("Trees", [p for x, y, h in ((21, 18, 6), (6, 24, 6.5), (-22, 22, 6)) for p in garden_tree(x, y, h, mat("Matte", "6E8B4A"), mat("Matte", "6B4A2F"))])
    sky("BFE0F4")
