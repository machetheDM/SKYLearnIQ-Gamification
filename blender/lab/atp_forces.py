"""Models that only the forces part of the ATP additions needs. See docs/lab-authoring.md.

On the friction bench 1 unit is 10 cm. In the places (lift, road, field, space) 1 unit is 1 m.
"""
import random

import bpy

from shapes import *  # noqa: F401,F403
from lab.kit import *  # noqa: F401,F403
ALU, KERB, GRASS, SKY = mat("Metal", "AEB6BF"), mat("Matte", "C3C7CA"), mat("Matte", "8FA85C"), mat("Flat", "BFE0F5")
TAR, SOIL = mat("Matte", "4B5057"), mat("Matte", "8A5A3A")


def turned(o, angle, axis):
    """Turn a mesh about its own middle."""
    o.data.transform(Matrix.Rotation(angle, 4, axis))
    return o


def across(o):
    """Lay an upright tube along x, keeping its middle in place."""
    return turned(o, math.pi / 2, "Y")


def outline_face(points, y, m):
    """A thin closed plate from (x, z) points, facing the viewer."""
    def build(bm):
        a, b = ([bm.verts.new((x, y + d, z)) for x, z in points] for d in (0, 0.02))
        n, ends = len(points), [bm.faces.new(a), bm.faces.new(b)]
        for i in range(n):
            bm.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))
        bm.normal_update()
        bmesh.ops.triangulate(bm, faces=ends)
    return from_bmesh("face", build, m)


def front_text(text, size, at, m, back=False):
    """Lettering on an upright face, lighter than kit's lettering()."""
    c = bpy.data.curves.new("front", "FONT")
    c.body, c.font, c.size, c.resolution_u, c.extrude = text, FONT, size, 1, 0.003
    c.align_x, c.align_y = "CENTER", "CENTER"
    o = to_mesh("front", c, m, at=at, turn=(math.pi / 2, 0, math.pi if back else 0))
    bm = bmesh.new()
    bm.from_mesh(o.data)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)     # closed pieces, so that the export keeps them facing out
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(o.data)
    bm.free()
    return o


def tree(x, y, h):
    leaves = mat("Matte", "4E7F3A")
    top = [from_bmesh("leaf", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r), leaves, at=(x + dx * h, y, h * k)) for dx, k, r in ((0, 0.8, h * 0.24), (0.18, 0.66, h * 0.17), (-0.2, 0.68, h * 0.18))]
    return [tube("trunk", 0.03 * h, h * 0.6, (x, y, h * 0.3), mat("Matte", "6B4A2F"), seg=7), *top]


def flat_disc(x, y, z, r, m, seg=40):
    """A disc that faces the viewer."""
    return outline_face([(x + r * math.cos(-t * math.tau / seg), z + r * math.sin(-t * math.tau / seg)) for t in range(seg)], y, m)


# ---- the lift. 1 unit is 1 m
FLOOR = 3.2


@model
def AtpForcesLift():
    """Lift car, open at the front. The top of its floor is z = 0. The cable is fixed at Cable. Show Wings only in orbit."""
    wall, trim = mat("Matte", "DCE5EC"), mat("Matte", "94A3B8")
    parts = [box("floor", (2.2, 1.8, 0.1), (0, 0, -0.05), mat("Matte", "64748B")), box("sill", (2.24, 0.05, 0.12), (0, -0.91, -0.05), YELLOW)]
    parts += [box("back", (2.2, 0.06, 2.4), (0, 0.87, 1.2), wall), box("ceiling", (2.2, 1.8, 0.1), (0, 0, 2.45), trim)]
    parts += [box("side", (0.06, 1.8, 2.4), (s * 1.07, 0, 1.2), wall) for s in (-1, 1)]
    parts += [box("line", (0.02, 0.02, 2.4), (x, 0.835, 1.2), trim) for x in (-0.55, 0.55)] + [box("skirt", (2.1, 0.03, 0.14), (0, 0.83, 0.07), trim)]
    parts += [across(tube("rail", 0.025, 1.9, (0, 0.76, 0.95), STEEL)), *[box("bracket", (0.04, 0.08, 0.04), (x, 0.8, 0.95), STEEL) for x in (-0.8, 0.8)]]
    parts += [box("lamp", (1.2, 0.6, 0.03), (0, 0, 2.39), LAMP), box("post", (0.07, 0.07, 2.4), (-1.07, -0.88, 1.2), trim), box("post", (0.07, 0.07, 2.4), (1.07, -0.88, 1.2), trim)]
    join("Cabin", parts)
    join("Frame", [box("beam", (2.4, 0.22, 0.14), (0, 0.1, 2.57), DARK, 0.02), box("hitch", (0.26, 0.2, 0.2), (0, 0.1, 2.72), STEEL, 0.03),
                   *[box("shoe", (0.16, 0.2, 0.22), (s * 1.16, 0.6, z), DARK, 0.02) for s in (-1, 1) for z in (0.1, 2.4)]])
    join("Display", [box("case", (1.0, 0.08, 0.42), (-0.42, 0.8, 1.93), DARK, 0.03), box("lcd", (0.9, 0.02, 0.32), (-0.42, 0.755, 1.93), BLACK), pipe("lead", [(-0.75, 0.8, 1.74), (-0.75, 0.8, 0.1), (-0.6, 0.6, 0.03), (-0.2, 0.2, 0.03)], 0.012, BLACK, 6)])
    cell = mat("Matte", "1D4ED8")
    wings = []
    for s in (-1, 1):
        wings += [across(tube("arm", 0.05, 0.5, (s * 1.35, 0.3, 1.2), STEEL)), box("wing", (2.6, 0.04, 1.3), (s * 2.9, 0.3, 1.2), cell), box("edge", (2.66, 0.03, 0.05), (s * 2.9, 0.29, 1.86), STEEL), box("edge", (2.66, 0.03, 0.05), (s * 2.9, 0.29, 0.54), STEEL)]
        wings += [box("bar", (0.03, 0.05, 1.3), (s * (1.65 + i * 0.5), 0.285, 1.2), STEEL) for i in range(6)]
    join("Wings", wings)
    anchor("Cable", 0, 0.1, 2.82)
    anchor("Display", -0.42, 0.74, 1.93)


@model
def AtpForcesScale():
    """Flat platform scale, 0,6 m wide. It stands on z = 0 and a person stands on Top."""
    join("Base", [box("base", (0.6, 0.5, 0.05), (0, 0, 0.03), DARK, 0.015), box("plate", (0.56, 0.46, 0.02), (0, 0, 0.065), STEEL, 0.005), *[box("grip", (0.03, 0.36, 0.006), (x, 0, 0.077), DARK) for x in (-0.2, -0.1, 0, 0.1, 0.2)]])
    anchor("Top", 0, 0, 0.08)


@model
def AtpForcesTower():
    """Five floors of a building, 3,2 m each, with an open lift shaft from x = -1,3 to 1,3. The floor of the middle one is z = 0. Move it up or down by one floor and it looks the same."""
    slab, wall, pane = mat("Matte", "A9B0B8"), mat("Matte", "E8DCC0"), mat("Matte", "7FA8C4")
    rails = [box("rail", (0.08, 0.1, FLOOR * 5), (s * 1.27, 0.6, FLOOR * 0.5), STEEL) for s in (-1, 1)]
    floors = []
    for i in range(-2, 3):
        z = i * FLOOR
        rails.append(box("beam", (2.7, 0.12, 0.16), (0, 1.05, z - 0.16), DARK))
        floors += [box("slab", (5.2, 2.4, 0.24), (-4.0, 0.3, z - 0.12), slab), box("wall", (5.2, 0.1, FLOOR), (-4.0, 1.45, z + FLOOR / 2 - 0.1), wall), box("edge", (0.1, 1.9, 0.02), (-1.45, 0, z + 0.004), YELLOW)]
        floors += [box("frame", (0.95, 0.06, 2.1), (-2.55, 1.38, z + 1.05), WHITE), box("door", (0.82, 0.07, 2.0), (-2.55, 1.37, z + 1.0), mat("Matte", "9A5B34")), ball("knob", 0.035, (-2.25, 1.31, z + 1.0), BRASS)]
        floors += [tube("pot", 0.17, 0.34, (-1.85, 1.0, z + 0.17), mat("Matte", "B4633F"), seg=12, top=0.21), from_bmesh("bush", lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=0.3), mat("Matte", "4E7F3A"), at=(-1.85, 1.0, z + 0.6))]
        floors += [box("frame", (1.5, 0.06, 1.3), (-4.4, 1.38, z + 1.6), WHITE), box("pane", (1.36, 0.07, 1.16), (-4.4, 1.37, z + 1.6), pane)]
    join("Rails", rails)
    join("Floors", floors)


def stars(count, seed, y, x, z0, z1):
    rng = random.Random(seed)
    def star(s, cx, cz):
        return outline_face([(cx, cz + s), (cx + s, cz), (cx, cz - s), (cx - s, cz)], y, mat("Flat", rng.choice(("FFFFFF", "DCE7FF", "FFF1D6"))))
    return [star(s * 0.6, rng.uniform(-x, x), rng.uniform(z0, z1)) for s in (rng.choice((0.12, 0.16, 0.24)) for _ in range(count))]


@model
def AtpForcesPlaces():
    """Views from the lift, far behind it: a city on the Earth, Mars, the Moon, and the Earth from an orbit. Show one at a time. The horizon is z = -1."""
    y = 60
    box("EarthSky", (240, 0.1, 140), (0, y + 6, 20), SKY)
    city, rng = [box("land", (240, 0.1, 60), (0, y + 1, -31), mat("Flat", "8FA97A")), outline_face([(-120, -1), (-120, 4), (-70, 8), (-40, 5), (-5, 9), (22, 6), (60, 10), (90, 6), (120, 8), (120, -1)], y + 4, mat("Flat", "9DBBC9"))], random.Random(6)
    for x, z, w, h, c in ((-30, -8, 16, 2.4, "7F9A6B"), (-6, -6, 22, 1.6, "A3B886"), (24, -9, 18, 3, "7F9A6B"), (8, -15, 30, 4, "A3B886"), (-24, -20, 26, 5, "9BB07E"), (34, -20, 24, 5, "85A070")):
        city.append(box("field", (w, 0.1, h), (x, y, z), mat("Flat", c)))
    for i in range(26):
        z = rng.uniform(-14, -1.6)
        city.append(turned(box("tree", (1, 0.1, 1), (rng.uniform(-40, 44), y - 0.2, z), mat("Flat", rng.choice(("5E8050", "6B8C59")))), 0.785, "Y"))
    x = -44
    while x < 60:
        w, h = rng.uniform(2.2, 4.4), rng.uniform(3, 12)
        city.append(box("block", (w, 0.1, h), (x + w / 2, y + 2 - rng.random(), h / 2 - 1.2), mat("Flat", rng.choice(("7E93A8", "8DA1B3", "A5B2BD", "B59E88")))))
        x += w + rng.uniform(0.1, 1.2)
    city += [box("mast", (0.9, 0.1, 19), (13, y, 8), mat("Flat", "8697A6")), box("pod", (3.4, 0.1, 2.6), (13, y - 0.2, 14), mat("Flat", "7688A0"))]
    join("EarthLand", city)
    box("MarsSky", (240, 0.1, 140), (0, y + 6, 20), mat("Flat", "E3B28C"))
    join("MarsLand", [box("land", (240, 0.1, 60), (0, y + 1, -31), mat("Flat", "B0562F")), outline_face([(-120, -1), (-90, 6), (-62, 7), (-50, 2), (-20, 3), (-8, 11), (14, 13), (24, 12), (34, 3), (70, 4), (84, 9), (110, 9), (120, -1)], y + 4, mat("Flat", "C4714A")),
                      *[outline_face([(x - r, z), (x - r * 0.6, z + r * 0.7), (x + r * 0.3, z + r * 0.9), (x + r, z)], y, mat("Flat", "8C4223")) for x, z, r in ((-20, -9, 2), (2, -5, 1.1), (15, -12, 2.6), (26, -6, 1.5), (-7, -14, 2))]])
    black = mat("Flat", "0B1020")
    join("MoonSky", [box("sky", (240, 0.1, 140), (0, y + 6, 20), black), *stars(60, 4, y + 5, 50, 4, 36), flat_disc(17, y + 4, 19, 3.1, mat("Flat", "3B82C4")), flat_disc(16.2, y + 3.9, 20, 1.0, mat("Flat", "6BA36B")), flat_disc(18.3, y + 3.9, 17.9, 0.8, mat("Flat", "F1F5F9")), flat_disc(17.6, y + 3.9, 20.7, 0.6, mat("Flat", "F1F5F9"))])
    grey = [box("land", (240, 0.1, 60), (0, y + 1, -31), mat("Flat", "9A9CA3")), outline_face([(-120, -1), (-80, 5), (-50, 2), (-24, 6), (2, 2), (26, 5), (48, 7), (80, 2), (120, 5), (120, -1)], y + 4, mat("Flat", "7B7E87"))]
    for x, z, r in ((-18, -7, 4), (6, -4, 2.4), (18, -11, 5), (-4, -15, 4), (33, -6, 3)):
        grey += [turned(flat_disc(0, 0, 0, 1, mat("Flat", "7B7E87"), 24), 0, "X"), flat_disc(0, 0, 0, 1, mat("Flat", "878A93"), 24)]
        for o, dz, k, d in ((grey[-2], 0, 1, 0.2), (grey[-1], -0.12 * r, 0.86, 0)):
            o.data.transform(Matrix.Diagonal((r * k, 1, r * k * 0.28, 1)))
            o.location = (x, y + d, z + dz * 0.4)
    join("MoonLand", grey)
    join("OrbitSky", [box("sky", (240, 0.1, 140), (0, y + 6, 20), black), *stars(80, 9, y + 5, 50, -4, 36)])
    # The Earth's edge, 35 units below the middle of the picture at its highest.
    def blob(cx, cz, w, h, m, seed, d):
        r = random.Random(seed)
        return outline_face([(cx + w * math.cos(-t) * k, cz + h * math.sin(-t) * k) for t, k in ((i * math.tau / 14, r.uniform(0.7, 1.1)) for i in range(14))], y - d, m)
    def cap(r, d, m):
        """Only the top of the Earth, because the rest is never in the picture."""
        arc = [math.radians(125 - 2.5 * i) for i in range(29)]
        return outline_face([(-60, -75), *((4 + r * math.cos(t), -92 + r * math.sin(t)) for t in arc), (68, -75)], y + d, m)
    earth = [cap(88.6, 3, mat("Flat", "9CC9EE")), cap(87.6, 2.6, mat("Flat", "2F78BF"))]
    earth += [blob(-10, -11, 9, 3, mat("Flat", "B99A5B"), 1, 0), blob(-7, -13.5, 6, 2, mat("Flat", "6D9A55"), 2, 0.2), blob(20, -14, 6, 2.4, mat("Flat", "6D9A55"), 3, 0)]
    earth += [blob(cx, cz, w, h, WHITE_FLAT, s, 0.5) for cx, cz, w, h, s in ((-19, -9.5, 4, 0.7, 5), (3, -8.5, 6, 0.6, 6), (10, -12, 5, 0.8, 7), (25, -10.5, 4, 0.6, 8), (-2, -16, 7, 0.9, 9))]
    join("OrbitEarth", earth)


WHITE_FLAT = mat("Flat", "F1F5F9")


# ---- the friction bench. 1 unit is 10 cm
@model
def AtpForcesRunway():
    """Rough board, 78 cm long, with its top 0,3 above the bench. Show Sand to cover it with sandpaper."""
    rng = random.Random(8)
    wood, dark = mat("Matte", "D3A469"), mat("Matte", "B98549")
    parts = [box("board", (7.8, 2.0, 0.22), (-1.6, 0, 0.19), wood, 0.02), box("stop", (0.16, 2.0, 0.55), (-5.5, 0, 0.3), dark, 0.02)]
    parts += [box("grain", (rng.uniform(0.8, 2.4), 0.02, 0.004), (rng.uniform(-4.2, 1.0), rng.uniform(-0.92, 0.92), 0.301), dark) for _ in range(26)]
    parts += [box("foot", (0.3, 1.8, 0.09), (x, 0, 0.045), DARK, 0.02) for x in (-5.0, 1.8)]
    join("Board", parts)
    sand, grit = mat("Matte", "8C6A4F"), mat("Matte", "6B4E38")
    join("Sand", [box("sheet", (7.5, 1.9, 0.012), (-1.6, 0, 0.306), sand), *[box("grit", (0.035, 0.035, 0.012), (rng.uniform(-5.2, 2.0), rng.uniform(-0.92, 0.92), 0.314), grit) for _ in range(260)]])


@model
def AtpForcesBlock():
    """Wooden block, 18 cm by 12 cm by 5 cm. Its middle is the origin and its hook is on the right. Turn it about x to stand it on its narrow side."""
    wood = mat("Matte", "A5642F")
    join("Block", [box("wood", (1.8, 1.2, 0.5), (0, 0, 0), wood, 0.03), box("grain", (1.5, 1.205, 0.02), (-0.02, 0, 0.1), mat("Matte", "8A4F22")), box("grain", (1.2, 1.205, 0.02), (0.1, 0, -0.08), mat("Matte", "8A4F22"))])
    pipe("Hook", [(0.88, 0, 0), (1.02, 0, 0), (1.1, 0, 0.07), (1.17, 0, 0), (1.1, 0, -0.07)], 0.024, STEEL, 8)
    anchor("Hook", 1.13, 0, 0)


@model
def AtpForcesMass():
    """500 g mass piece. It stands on z = 0."""
    join("Mass", [box("m", (0.76, 0.42, 0.3), (0, 0, 0.15), BRASS, 0.03), front_text("500 g", 0.21, (0, -0.214, 0.15), DARK), front_text("500 g", 0.21, (0, 0.214, 0.15), DARK, back=True)])


@model
def AtpForcesBalance():
    """Spring balance for 20 N, lying level with its hook on the left. The hook's tip is at the origin when it reads zero. Each newton moves the parts Rod and Rider 0,1 to the left.

    The zero mark is at x = 2,75 and 20 N is at 0,75."""
    clear, spring = CLEAR, mat("Metal", "8A939E")
    parts = [box("back", (2.75, 0.06, 0.66), (1.82, 0.26, 0), BLUE, 0.02), box("scale", (2.4, 0.02, 0.26), (1.78, 0.22, 0.17), IVORY)]
    parts += [box("end", (0.14, 0.52, 0.6), (x, 0, 0), BLUE, 0.03) for x in (0.45, 3.2)]
    parts += [box("face", (2.62, 0.04, 0.24), (1.82, -0.26, -0.2), IVORY)] + [box("m", (0.018, 0.01, 0.12 if i % 5 == 0 else 0.07), (2.75 - i * 0.1, -0.285, -0.08 - (0.06 if i % 5 == 0 else 0.035)), DARK) for i in range(21)]
    parts += [front_text(str(i), 0.15, (2.75 - i * 0.1, -0.285, -0.26), DARK) for i in range(0, 21, 5)] + [front_text("N", 0.15, (3.0, -0.285, -0.2), DARK)]
    parts += [pipe("ring", [(3.27, 0, 0), (3.34, 0, 0.09), (3.46, 0, 0.06), (3.46, 0, -0.06), (3.34, 0, -0.09), (3.27, 0, 0)], 0.022, STEEL, 8)]
    join("Body", parts)
    join("Tube", [across(tube("tube", 0.24, 2.6, (1.82, 0, 0.04), clear, seg=24))])
    join("Rod", [pipe("rod", [(0.12, 0, 0), (2.75, 0, 0)], 0.024, STEEL, 8), across(tube("disc", 0.19, 0.06, (2.75, 0, 0), RED, seg=20)), box("pointer", (0.03, 0.12, 0.26), (2.75, -0.24, -0.02), RED),
                 pipe("hook", [(0.14, 0, 0), (0.08, 0, 0.08), (0.0, 0, 0.07), (-0.02, 0, 0.0), (0.03, 0, -0.06)], 0.026, STEEL, 8)], (0, 0, 0))
    join("Rider", [box("rider", (0.05, 0.05, 0.14), (2.75, -0.3, 0.02), YELLOW), box("rider", (0.12, 0.05, 0.05), (2.75, -0.3, 0.11), YELLOW)], (0, 0, 0))
    # One loose turn after another, 1 unit long from the origin. Stretch it to reach from the disc to the right end.
    coil = [(i / 96, 0.12 * math.cos(i * math.tau / 8), 0.12 * math.sin(i * math.tau / 8)) for i in range(97)]
    pipe("Spring", coil, 0.016, spring, 5)
    anchor("Ring", 3.44, 0, 0)
    anchor("Disc", 2.75, 0, 0)
    anchor("End", 3.14, 0, 0)


@model
def AtpForcesWinch():
    """Slow electric winch on a post. Move Head and Drum up together. The cord leaves the drum at Cord."""
    join("Post", [box("foot", (1.1, 1.5, 0.14), (0, 0, 0.07), DARK, 0.03), tube("post", 0.09, 1.9, (0.3, 0.42, 1.0), STEEL, seg=16)])
    join("Head", [box("boss", (0.32, 0.34, 0.34), (0.3, 0.42, 0), DARK, 0.03), box("motor", (0.8, 0.5, 0.5), (0.1, 0.42, 0.0), mat("Paint", "334155"), 0.06), tube("axle", 0.05, 0.6, (0, 0.1, 0), STEEL, "Y", 12)], (0, 0, 0))
    join("Drum", [tube("drum", 0.16, 0.22, (0, 0, 0), YELLOW, "Y", 20), *[tube("rim", 0.25, 0.04, (0, y, 0), YELLOW, "Y", 24) for y in (-0.13, 0.13)], box("tick", (0.4, 0.31, 0.05), (0, 0, 0), DARK)], (0, 0, 0))
    anchor("Cord", 0, 0, 0.16)


# ---- the road and the taxi. 1 unit is 1 m
@model
def AtpForcesRoad():
    """A straight road, 200 m long, cut open at the front to show the soil under it. Move it to the left when a vehicle drives."""
    ground = [box("tar", (200, 5.4, 0.12), (0, 1.0, -0.06), TAR), box("verge", (200, 3, 0.12), (0, 5.2, -0.07), mat("Matte", "B49B6C")), box("grass", (200, 34, 0.12), (0, 23, -0.09), GRASS)]
    ground += [box("line", (200, 0.12, 0.01), (0, y, 0.004), m) for y, m in ((-1.55, YELLOW), (3.55, YELLOW))] + [box("dash", (2.2, 0.12, 0.01), (x, 1.75, 0.004), WHITE) for x in range(-98, 100, 5)]
    join("Road", ground)
    soil = [box("soil", (200, 0.1, 5), (0, -1.66, -2.62), SOIL), box("base", (200, 0.11, 0.16), (0, -1.665, -0.2), mat("Matte", "7A7F86"))]
    rng = random.Random(3)
    soil += [box("stone", (rng.uniform(0.1, 0.35), 0.12, rng.uniform(0.06, 0.16)), (rng.uniform(-60, 60), -1.67, rng.uniform(-2.4, -0.45)), mat("Matte", rng.choice(("A67B5B", "6E4529", "B79A7E")))) for _ in range(150)]
    join("Soil", soil)
    side = []
    for i, x in enumerate(range(-96, 100, 12)):
        side += [tube("pole", 0.05, 1.1, (x, 4.6, 0.5), WHITE, seg=8), box("band", (0.12, 0.12, 0.14), (x, 4.6, 0.9), RED)]
        if i % 2 == 0:
            side += tree(x + 4 + (i % 3), 10 + (i * 5) % 7, 3.6 + (i % 3) * 0.6)
    join("Side", side)


@model
def AtpForcesSkyline():
    """Room behind the road: sky, hills and houses"""
    box("Sky", (420, 0.1, 200), (0, 90, 50), SKY)
    join("Hills", [outline_face([(-200, -4), (-200, 4), (-120, 7), (-90, 5), (-40, 6), (-14, 9), (12, 9.4), (22, 6), (50, 5), (80, 7), (120, 8), (200, 5), (200, -4)], 80, mat("Flat", "9DBBA6"))])
    homes, rng = [], random.Random(5)
    for i in range(11):
        x, c = -50 + i * 10 + rng.uniform(-2, 2), rng.choice(("E9B949", "E8DCC0", "B4633F", "D9C9B0"))
        homes += [box("house", (6, 4, 2.8), (x, 60, 1.4), mat("Matte", c)), box("roof", (6.6, 4.6, 0.3), (x, 60, 2.95), mat("Matte", rng.choice(("8A3B2A", "6B7280")))), box("door", (0.9, 0.1, 1.9), (x - 1, 57.95, 0.95), DARK), box("pane", (1.3, 0.1, 1.0), (x + 1.4, 57.95, 1.6), mat("Matte", "3B5A73"))]
    join("Homes", homes)


@model
def AtpForcesBarrier():
    """Concrete barrier across the road. Its face is at x = 0."""
    stripe = [outline_face([(0.12 + i * 0.36, 0.12), (0.28 + i * 0.36, 0.12), (0.46 + i * 0.36, 1.38), (0.3 + i * 0.36, 1.38)], -1.42, YELLOW) for i in range(3)]
    join("Block", [box("block", (1.4, 2.8, 1.5), (0.7, 0, 0.75), mat("Matte", "9AA1A8"), 0.04), *stripe])


HIP_FRONT, HIP_BACK, HIP = 0.35, -1.15, 0.87      # where the dummies sit: x of the hips, and their height


@model
def AtpForcesTaxi():
    """Minibus taxi facing right, 4,75 m long, with the near side cut away. Wheels stand on z = 0. Squeeze Nose along x to crush it.

    The hips of the front dummy go at Front and those of the back dummy at Back. Each has 0,75 m of free space in front of its chest."""
    white, inside, seat, yellow = mat("Paint", "F1F5F9"), mat("Matte", "CBD5E1"), mat("Matte", "475569"), mat("Paint", "F5B301")
    line = [(-2.2, 0.42), (1.6, 0.42), (1.66, 1.15), (1.4, 1.96), (1.2, 2.08), (-2.08, 2.08), (-2.2, 1.95)]
    panes = [[(-1.95, 1.25), (-0.95, 1.25), (-0.95, 1.85), (-1.95, 1.85)], [(-0.83, 1.25), (0.2, 1.25), (0.2, 1.85), (-0.83, 1.85)], [(0.32, 1.25), (1.5, 1.25), (1.32, 1.85), (0.32, 1.85)]]
    parts = [side_profile("far", line, 0.06, white, panes, at=(0, 0.82, 0), bevel=0.01), box("stripe", (3.76, 0.02, 0.14), (-0.3, 0.785, 0.95), yellow)]
    parts += [box("floor", (3.8, 1.64, 0.1), (-0.3, 0, 0.5), mat("Matte", "64748B")), box("sill", (3.8, 0.08, 0.2), (-0.3, -0.8, 0.44), white, 0.02), box("stripe", (3.8, 0.02, 0.07), (-0.3, -0.845, 0.44), yellow)]
    parts += [box("roof", (3.4, 1.64, 0.06), (-0.48, 0, 2.06), white), box("back", (0.06, 1.64, 1.5), (-2.17, 0, 1.25), white), box("tail", (0.05, 0.2, 0.3), (-2.2, 0.6, 0.9), RED)]
    parts += [pipe("pillar", [(1.64, -0.8, 1.16), (1.36, -0.8, 1.98), (1.18, -0.8, 2.06), (-2.12, -0.8, 2.06)], 0.035, white, 8), pipe("pillar", [(-2.17, -0.8, 0.5), (-2.17, -0.8, 2.05)], 0.035, white, 8)]
    parts += [box("sign", (0.56, 0.03, 0.17), (-1.86, -0.72, 2.18), yellow, 0.01), front_text("TAXI", 0.16, (-1.86, -0.74, 2.18), DARK)]
    join("Body", parts)
    join("Glass", [side_profile("glass", [(-1.97, 1.23), (1.52, 1.23), (1.34, 1.87), (-1.97, 1.87)], 0.02, GLASS, at=(0, 0.84, 0), bevel=0.004), pipe("edge", [(1.64, 0.78, 1.16), (1.38, 0.78, 1.97)], 0.02, DARK, 6)])
    # The dashboard hangs over the knees. Its padded edge is 0,75 m in front of the front dummy's chest.
    edge = HIP_FRONT + 0.115 + 0.75
    join("Dash", [box("top", (0.4, 1.5, 0.2), (edge + 0.21, 0, HIP + 0.3), mat("Matte", "374151"), 0.05), box("under", (0.12, 1.5, 0.4), (1.56, 0, HIP + 0.02), mat("Matte", "374151"), 0.03), tube("pad", 0.09, 1.0, (edge + 0.09, -0.1, HIP + 0.34), mat("Matte", "1F2937"), "Y", 14)])
    # A padded grab rail on the back of the front seat is just as far from the back dummy.
    rail = HIP_BACK + 0.115 + 0.75
    for name, x, grab in (("SeatFront", HIP_FRONT, True), ("SeatBack", HIP_BACK, False)):
        s = [box("cushion", (0.5, 0.56, 0.16), (x, -0.15, HIP - 0.17), seat, 0.05), turned(box("rest", (0.13, 0.56, 0.66), (x - 0.245, -0.15, HIP + 0.24), seat, 0.05), -0.12, "Y"), box("head", (0.1, 0.3, 0.17), (x - 0.31, -0.15, HIP + 0.68), seat, 0.04), box("leg", (0.36, 0.4, 0.14), (x - 0.03, -0.15, 0.6), DARK, 0.02)]
        if grab:
            s += [tube("pad", 0.07, 0.6, (rail + 0.07, -0.15, HIP + 0.34), mat("Matte", "1F2937"), "Y", 14), *[box("arm", (0.36, 0.05, 0.05), (rail + 0.2, y, HIP + 0.34), STEEL) for y in (-0.38, 0.08)]]
        join(name, s)
    nose = side_profile("nose", [(0, 0.34), (0.86, 0.34), (0.95, 0.46), (0.93, 0.78), (0.8, 0.94), (0, 1.16)], 1.64, white, holes=[[(0.4 + 0.38 * math.cos(math.pi * i / 10), 0.35 + 0.38 * math.sin(math.pi * i / 10)) for i in range(11)]], bevel=0.03)
    join("Nose", [nose, box("bumper", (0.1, 1.68, 0.16), (0.91, 0, 0.46), DARK, 0.03), *[box("lamp", (0.05, 0.3, 0.15), (0.92, y, 0.7), LAMP, 0.02) for y in (-0.6, 0.6)], box("stripe", (0.5, 0.01, 0.07), (0.28, -0.823, 0.88), yellow)], (0, 0, 0))
    bpy.data.objects["Nose"].location = (1.6, 0, 0)
    for name, x in (("WheelFront", 2.0), ("WheelBack", -1.55)):
        ws = []
        for y in (-0.72, 0.72):
            ws += [tube("tyre", 0.32, 0.18, (x, y, 0.32), RUBBER, "Y", 26), tube("rim", 0.19, 0.19, (x, y, 0.32), STEEL, "Y", 18), box("spoke", (0.05, 0.2, 0.34), (x, y, 0.32), DARK), box("spoke", (0.34, 0.2, 0.05), (x, y, 0.32), DARK)]
        join(name, ws, (x, 0, 0.32))
    anchor("Front", HIP_FRONT, -0.15, HIP)
    anchor("Back", HIP_BACK, -0.15, HIP)


# ---- three changes in momentum. 1 unit is 1 m
@model
def AtpForcesRocket():
    """Second stage of a rocket with its satellite, flying to the right. Its middle is the origin and it is 4,6 m long. Stretch Flame along x."""
    white, band = mat("Paint", "F1F5F9"), mat("Paint", "1D4ED8")
    body = lathe("body", [(0, -1.55), (0.55, -1.55), (0.62, -1.45), (0.62, 1.1), (0.6, 1.25), (0.5, 1.7), (0.32, 2.1), (0.12, 2.32), (0, 2.36)], white, seg=30)
    rings = [tube("ring", 0.632, 0.14, (0, 0, z), band, seg=30) for z in (-1.2, 1.0)] + [tube("ring", 0.628, 0.04, (0, 0, z), DARK, seg=30) for z in (-0.3,)]
    nozzle = lathe("nozzle", [(0.16, -1.5), (0.2, -1.7), (0.4, -2.2), (0.37, -2.2), (0.17, -1.72), (0.13, -1.5)], mat("Metal", "6B7280"), seg=24)
    for o in (body, *rings, nozzle):
        o.data.transform(Matrix.Translation(o.location))
        o.location = (0, 0, 0)
        o.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    join("Body", [body, *rings, nozzle, front_text("SKYLearnIQ", 0.44, (-0.08, -0.634, 0), band)])
    glow = lathe("flame", [(0.34, 0), (0.42, -0.35), (0.3, -1.0), (0.0, -1.9)], mat("Flat", "FFB347"), seg=20)
    core = lathe("core", [(0.3, 0.02), (0.24, -0.4), (0.0, -1.15)], mat("Flat", "FFF6D6"), seg=16)
    for o in (glow, core):
        o.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    core.location = (0, -0.2, 0)
    join("Flame", [glow, core], (0, 0, 0))
    bpy.data.objects["Flame"].location = (-2.2, 0, 0)
    anchor("Nozzle", -2.2, 0, 0)


@model
def AtpForcesSoccerBall():
    """Soccer ball with a radius of 1, so scale it. Its middle is the origin."""
    parts = [from_bmesh("ball", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=28, v_segments=18, radius=1), mat("Matte", "F8FAFC"), smooth=True)]
    g = (1 + math.sqrt(5)) / 2
    spots = [Vector(v).normalized() for a in (-1, 1) for b in (-g, g) for v in ((0, a, b), (a, b, 0), (b, 0, a))]
    ink = mat("Matte", "1F2937")
    for n in spots:
        near = min((s for s in spots if s is not n), key=lambda s: (s - n).length)
        u = (near - n * near.dot(n)).normalized()
        w = n.cross(u)
        def patch(bm, n=n, u=u, w=w):
            c = bm.verts.new(n * 1.02)
            half = [(0.17, 0.0), (0.34, 1.0)]
            rows = [[bm.verts.new((n + (u * math.cos(t) + w * math.sin(t)) * r).normalized() * 1.012) for t in (k * math.tau / 5 for k in range(5))] for r, _ in half]
            for k in range(5):
                j = (k + 1) % 5
                bm.faces.new((c, rows[0][k], rows[0][j]))
                bm.faces.new((rows[0][k], rows[1][k], rows[1][j], rows[0][j]))
        parts.append(from_bmesh("spot", patch, ink))
    join("Ball", parts, (0, 0, 0))


@model
def AtpForcesField():
    """A school soccer field, cut open at the front to show the soil. The grass is z = 0."""
    lawn, light = mat("Matte", "6E9F4B"), mat("Matte", "7DAE57")
    join("Grass", [box("grass", (80, 40, 0.12), (0, 18.3, -0.06), lawn), *[box("band", (4, 40, 0.004), (x, 18.3, 0.002), light) for x in range(-36, 40, 8)], box("line", (80, 0.14, 0.01), (0, 2.6, 0.008), WHITE)])
    rng = random.Random(4)
    join("Soil", [box("soil", (80, 0.1, 5), (0, -1.76, -2.56), SOIL), *[box("stone", (rng.uniform(0.1, 0.35), 0.12, rng.uniform(0.06, 0.16)), (rng.uniform(-12, 12), -1.77, rng.uniform(-2.4, -0.3)), mat("Matte", rng.choice(("A67B5B", "6E4529")))) for _ in range(50)]])
    goal = [pipe("goal", [(-10, 9, 0), (-10, 9, 2.44), (-10, 16.3, 2.44), (-10, 16.3, 0)], 0.07, WHITE, 8)]
    goal += [box("net", (0.02, 0.02, 2.4), (-10.9, 9 + i * 0.73, 1.2), WHITE) for i in range(11)] + [box("net", (0.02, 7.3, 0.02), (-10.9, 12.65, i * 0.4), WHITE) for i in range(7)]
    join("Goal", goal)
    join("School", [box("wall", (24, 5, 4.4), (9, 38, 2.2), mat("Matte", "C98A5E")), box("roof", (25, 6, 0.4), (9, 38, 4.6), mat("Matte", "7A3F28")), *[box("pane", (1.6, 0.1, 1.3), (x, 35.45, 2.5), mat("Matte", "3B5A73")) for x in range(-1, 21, 3)]])
    join("Trees", [*tree(-16, 30, 7), *tree(-22, 33, 8), *tree(25, 31, 7), *tree(-8, 36, 6)])
