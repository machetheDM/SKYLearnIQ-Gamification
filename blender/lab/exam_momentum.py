"""Models that only the momentum exam problems need. See docs/lab-authoring.md.

On the bench, on the hockey field and in the gym 1 unit is 10 cm. In the places (fair, park, mine, crash laboratory) 1 unit is 1 m.
"""
import random

from shapes import *  # noqa: F401,F403
from lab.kit import *  # noqa: F401,F403

SKY, GRASS, KERB, BRICK = mat("Flat", "BFE0F5"), mat("Matte", "8FA85C"), mat("Matte", "C3C7CA"), mat("Matte", "B4633F")
ALU, ORANGE, SAND = mat("Metal", "AEB6BF"), mat("Matte", "F28C28"), mat("Matte", "D9C391")


def turned(o, angle, axis):
    """Turn a mesh about its own middle."""
    o.data.transform(Matrix.Rotation(angle, 4, axis))
    return o


def along_x(o):
    return turned(o, math.pi / 2, "Y")


def words(text, size, at, m):
    """Lettering on an upright face, welded so that its normals point outwards."""
    o = lettering("words", text, size, at, m)
    bm = bmesh.new()
    bm.from_mesh(o.data)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(o.data)
    bm.free()
    return o


def plate(points, y, m, thick=0.05):
    """A thin upright plate from (x, z) points."""
    def build(bm):
        a, b = ([bm.verts.new((x, y + d, z)) for x, z in points] for d in (0, thick))
        n, ends = len(points), [bm.faces.new(a), bm.faces.new(b)]
        for i in range(n):
            bm.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))
        bm.normal_update()
        bmesh.ops.triangulate(bm, faces=ends)
    return from_bmesh("plate", build, m)


def momentum_tree(x, y, h):
    leaves = mat("Matte", "4E7F3A")
    return [tube("trunk", 0.03 * h, h * 0.6, (x, y, h * 0.3), mat("Matte", "6B4A2F"), seg=8),
            *[from_bmesh("leaf", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=r), leaves, at=(x + dx * h, y, h * k)) for dx, k, r in ((0, 0.8, h * 0.24), (0.18, 0.66, h * 0.17), (-0.2, 0.68, h * 0.18))]]


# ---- shared: a graph board
@model
def MomentumBoard():
    """A white board, 6 wide and 4,2 high, for graphs, bars and vector diagrams. Its middle is the origin. Code draws on it at z = -0,12."""
    dark = mat("Matte", "334155")
    join("Board", [box("back", (6.2, 0.08, 4.4), (0, 0.03, 0), dark, 0.03), box("white", (6, 0.03, 4.2), (0, -0.03, 0), mat("Flat", "FFFFFF"))])
    join("Legs", [box("leg", (0.12, 0.12, 5), (x, 0.4, -2.6), dark) for x in (-2.6, 2.6)] + [box("arm", (0.12, 0.4, 0.12), (x, 0.24, -1.2), dark) for x in (-2.6, 2.6)])


# ---- a spring between two trolleys, and a ramp
@model
def MomentumRampTrack():
    """Track with its running surface 0,35 above the bench: level up to x = 1, then a curve of radius 2,5, then a slope of 40 degrees."""
    r, a = 2.5, math.radians(40)
    line = [(-6.3, 0.35), (-3, 0.35), (1, 0.35)] + [(1 + r * math.sin(a * i / 8), 0.35 + r * (1 - math.cos(a * i / 8))) for i in range(1, 9)]
    x, z = line[-1]
    line.append((x + 4.6 * math.cos(a), z + 4.6 * math.sin(a)))
    under = [(px + 0.16 * math.sin(t), pz - 0.16 * math.cos(t)) for (px, pz), t in zip(line, [0, 0, 0] + [a * i / 8 for i in range(1, 9)] + [a])]
    parts = [side_profile("bed", line + under[::-1], 1.0, ALU, bevel=0.01)]
    top, low = line[-1], under[-1]
    parts += [box("foot", (0.3, 1.3, 0.2), (fx, 0, 0.1), DARK, 0.02) for fx in (-5.6, -2.6, 0.6)]
    parts += [box("post", (0.16, 0.16, low[1] - 0.12), (top[0] - 0.35, y, (low[1] - 0.12) / 2), DARK) for y in (-0.36, 0.36)] + [box("base", (0.9, 1.3, 0.12), (top[0] - 0.35, 0, 0.06), DARK, 0.02)]
    mx = (line[-2][0] + top[0]) / 2 - 0.2
    mz = line[-2][1] + (mx - line[-2][0]) * math.tan(a) - 0.2
    parts += [box("post", (0.14, 0.14, mz), (mx, y, mz / 2), DARK) for y in (-0.36, 0.36)] + [box("base", (0.7, 1.2, 0.1), (mx, 0, 0.05), DARK, 0.02)]
    join("Track", parts)
    join("Buffer", [box("stop", (0.14, 0.9, 0.75), (-6.2, 0, 0.7), DARK, 0.02), box("foam", (0.5, 0.7, 0.45), (-5.9, 0, 0.72), mat("Matte", "38BDF8"), 0.04)])


@model
def MomentumSpring():
    """Coil spring, 1 long, lying along x with its middle at the origin. Stretch the part along x."""
    n, turns = 14 * 7, 7
    coil = [(-0.48 + 0.96 * i / n, 0.17 * math.cos(i * math.tau * turns / n), 0.17 * math.sin(i * math.tau * turns / n)) for i in range(n + 1)]
    join("Coil", [pipe("coil", coil, 0.024, mat("Metal", "E8B23A"), 6), *[along_x(tube("cap", 0.2, 0.035, (x, 0, 0), DARK, seg=18)) for x in (-0.485, 0.485)]], (0, 0, 0))


@model
def MomentumLoad():
    """Steel block that lies on a trolley's tray. Stretch it upwards for a larger mass."""
    box("Block", (1.15, 0.56, 0.4), (0, 0, 0.2), STEEL, 0.03)


# ---- a hockey ball and a stick
@model
def MomentumPitch():
    """Room: a blue hockey field, a goal and a row of trees. 1 unit is 10 cm."""
    line = mat("Matte", "EEF2F6")
    box("Turf", (260, 90, 0.4), (0, 20, -0.2), mat("Matte", "2F6FA8"))
    join("Lines", [box("line", (260, 0.75, 0.02), (0, 9, 0.01), line)] + [box("grass", (400, 90, 0.4), (0, 108, -0.25), GRASS)])
    box("Sky", (700, 0.1, 340), (0, 190, 80), SKY)
    net = [pipe("goal", [(-18, 40, 0), (-18, 40, 21), (18, 40, 21), (18, 40, 0)], 0.5, WHITE, 8)]
    net += [box("net", (0.1, 0.1, 20.6), (-18 + i * 2.25, 49, 10.3), line) for i in range(1, 16)] + [box("net", (36, 0.1, 0.1), (0, 49, i * 2.25), line) for i in range(1, 10)]
    net += [box("board", (36, 0.5, 4.6), (0, 48.5, 2.3), mat("Matte", "1E3A5F"))]
    join("Goal", net)
    trees = []
    for i, x in enumerate((-110, -78, -50, 42, 74, 108)):
        trees += momentum_tree(x, 120, 44 + (i * 7) % 15)
    join("Trees", trees)


@model
def MomentumStickRig():
    """A machine that swings a hockey stick level with the ground. The stick's flat face is at x = 0 and pushes to the right."""
    rail = [box("rail", (13, 0.22, 0.3), (-0.5, 2.2, 2.7), YELLOW, 0.03), box("rail", (13, 0.22, 0.3), (-0.5, 2.2, 3.8), YELLOW, 0.03)]
    rail += [box("post", (0.4, 0.4, 4.1), (x, 2.5, 2.05), DARK, 0.03) for x in (-6.8, 5.8)] + [box("foot", (0.9, 2.4, 0.25), (x, 2.5, 0.12), DARK, 0.03) for x in (-6.8, 5.8)]
    join("Rail", rail)
    wood = mat("Paint", "C2410C")
    stick = [pipe("shaft", bend([(-0.2, 1.0, 5.0), (-0.2, 0.85, 1.4), (-0.2, 0.55, 0.45), (-0.2, -0.5, 0.42), (-0.2, -0.78, 1.0)], 0.5), 0.2, wood, 10), pipe("grip", [(-0.2, 1.01, 5.1), (-0.2, 0.93, 3.5)], 0.23, DARK, 10)]
    stick += [box("cart", (1.5, 0.5, 1.8), (-0.3, 1.8, 3.25), mat("Paint", "334155"), 0.06), *[box("clamp", (0.6, 1.0, 0.3), (-0.2, 1.2, z), STEEL, 0.03) for z in (2.8, 3.8)]]
    join("Stick", stick, (0, 0, 0))


@model
def MomentumHockeyBall():
    """Hockey ball, 7,2 cm across. Its middle is the origin."""
    b = from_bmesh("ball", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=22, v_segments=14, radius=0.36), mat("Matte", "F8FAFC"), smooth=True)
    seam = [(0.36 * math.cos(t), 0.0, 0.36 * math.sin(t)) for t in [i * math.tau / 36 for i in range(37)]]
    join("Ball", [b, pipe("seam", seam, 0.014, mat("Matte", "94A3B8"), 5)], (0, 0, 0))


# ---- a bullet and a block on a trolley
@model
def MomentumBarrel():
    """Fixed test barrel. It straddles a trolley track and its mouth is at x = 0, 1,75 above the bench."""
    parts = [along_x(tube("barrel", 0.17, 1.9, (-0.95, 0, 1.75), mat("Metal", "4B5563"), seg=18)), along_x(tube("collar", 0.24, 0.2, (-0.12, 0, 1.75), DARK, seg=18)), box("breech", (0.9, 0.7, 0.7), (-1.6, 0, 1.75), mat("Paint", "334155"), 0.06)]
    parts += [box("leg", (0.3, 0.16, 1.5), (-1.4, y, 0.75), DARK, 0.02) for y in (-0.72, 0.72)] + [box("bar", (0.3, 1.6, 0.2), (-1.4, 0, 1.4), DARK, 0.02)]
    join("Barrel", parts)


@model
def MomentumBlockTrolley():
    """Trolley with a wooden block, cut open at the front to show the inside. The block runs from x = -2 to 2 and the bullet's path is 1,4 above the wheels."""
    wood, cut = mat("Matte", "C99A5B"), mat("Matte", "E9CFA0")
    join("Block", [box("back", (4, 0.62, 1.5), (0, 0.31, 1.4), wood), box("low", (4, 0.5, 0.5), (0, -0.25, 0.9), wood), box("high", (4, 0.5, 0.5), (0, -0.25, 1.9), wood), box("inside", (3.98, 0.02, 0.5), (0, 0.0, 1.4), cut)]
         + [box("grain", (3.9, 0.012, 0.018), (0, -0.503, z), mat("Matte", "A97B40")) for z in (0.75, 0.92, 1.76, 1.95, 2.05)])
    join("Body", [box("deck", (4.3, 1.0, 0.24), (0, 0, 0.5), RED, 0.04), *[box("lip", (0.1, 1.0, 0.5), (x, 0, 0.72), RED, 0.02) for x in (-2.1, 2.1)], *[box("axle", (0.08, 0.9, 0.06), (x, 0, 0.24), STEEL) for x in (-1.4, 1.4)]])
    for name, x in (("WheelsBack", -1.4), ("WheelsFront", 1.4)):
        ws = []
        for y in (-0.36, 0.36):
            ws += [tube("tyre", 0.24, 0.1, (x, y, 0.24), RUBBER, "Y", 22), tube("hub", 0.14, 0.12, (x, y, 0.24), STEEL, "Y", 14), box("spoke", (0.05, 0.125, 0.24), (x, y, 0.24), DARK)]
        join(name, ws, (x, 0, 0.24))


@model
def MomentumBullet():
    """Bullet drawn larger than life. Its nose is at the origin and points right."""
    join("Bullet", [turned(lathe("b", [(0, -0.55), (0.13, -0.55), (0.14, -0.5), (0.14, -0.25), (0.09, -0.08), (0, 0)], mat("Metal", "C9752D"), seg=20), math.pi / 2, "Y")], (0, 0, 0))


# ---- bumper cars
@model
def MomentumFair():
    """Room: a bumper-car floor at a fair, with a fence, lights and a big wheel. 1 unit is 1 m."""
    box("Floor", (26, 9, 0.2), (0, 0.5, -0.1), mat("Matte", "5B6472"))
    join("Tiles", [box("line", (26, 0.05, 0.01), (0, y, 0.004), mat("Matte", "7C8796")) for y in (-2.5, -1, 0.5, 2, 3.5)] + [box("line", (0.05, 9, 0.01), (x, 0.5, 0.004), mat("Matte", "7C8796")) for x in range(-12, 13, 2)]
         + [box("edge", (26, 0.4, 0.28), (0, 4.9, 0.14), YELLOW, 0.04)] + [box("stripe", (0.7, 0.42, 0.29), (x, 4.9, 0.14), DARK) for x in range(-12, 13, 2)] + [box("grass", (120, 60, 0.2), (0, 30, -0.16), GRASS)])
    fence = [tube("post", 0.06, 1.1, (x, 5.6, 0.55), WHITE, seg=8) for x in range(-12, 13, 2)] + [box("rail", (26, 0.05, 0.08), (0, 5.6, z), RED) for z in (0.6, 1.05)]
    colours = ("F43F5E", "FACC15", "22C55E", "38BDF8", "A78BFA")
    for i in range(17):
        a, b = -12 + i * 1.5, -12 + (i + 1) * 1.5
        fence.append(plate([(a + 0.1, 4.55), (b - 0.1, 4.55), ((a + b) / 2, 3.85)], 5.6, mat("Matte", colours[i % 5]), 0.03))
    fence += [box("rope", (26, 0.05, 0.05), (0, 5.6, 4.56), DARK)] + [tube("pole", 0.09, 4.6, (x, 5.6, 2.3), YELLOW, seg=10) for x in (-12.6, 0.4, 12.6)]
    join("Fence", fence)
    wheel, cx, cz = [], 8, 9
    for r in (6.5, 5.6):
        wheel.append(pipe("ring", [(cx + r * math.cos(i * math.tau / 32), 30, cz + r * math.sin(i * math.tau / 32)) for i in range(33)], 0.12, mat("Matte", "E2E8F0"), 6))
    for i in range(12):
        t = i * math.tau / 12
        wheel += [pipe("spoke", [(cx, 30, cz), (cx + 6.5 * math.cos(t), 30, cz + 6.5 * math.sin(t))], 0.07, mat("Matte", "E2E8F0"), 5), box("car", (1.3, 1.0, 1.0), (cx + 6.5 * math.cos(t), 29.6, cz + 6.5 * math.sin(t) - 0.7), mat("Matte", colours[i % 5]), 0.1)]
    wheel += [pipe("leg", [(cx + d, 30.4, 0), (cx, 30.4, cz)], 0.2, mat("Matte", "64748B"), 6) for d in (-4, 4)]
    join("Wheel", wheel)
    tents = []
    for x, c in ((-16, "F43F5E"), (-9.5, "38BDF8"), (20, "FACC15")):
        tents += [box("side", (4.6, 3, 2.4), (x, 22, 1.2), mat("Matte", "F8FAFC")), tube("roof", 3.6, 2.2, (x, 22, 3.5), mat("Matte", c), seg=4, top=0.05)]
        turned(tents[-1], math.pi / 4, "Z")
    join("Tents", tents)
    box("Sky", (260, 0.1, 140), (0, 60, 40), SKY)


@model
def MomentumBumperCar():
    """Bumper car, 1,8 m long, facing right. The rubber bumper ends at x = 0,9. Colour the part Body."""
    shell = side_profile("shell", [(-0.76, 0.16), (0.74, 0.16), (0.76, 0.36), (0.5, 0.58), (0.24, 0.62), (0.12, 0.42), (-0.4, 0.38), (-0.5, 0.86), (-0.68, 0.88), (-0.78, 0.5)], 1.0, BLUE, bevel=0.05)
    join("Body", [shell])
    seat, trim = mat("Matte", "1F2937"), mat("Metal", "D7DCE2")
    parts = [box("seat", (0.44, 0.7, 0.08), (-0.18, 0, 0.42), seat, 0.02), box("back", (0.08, 0.7, 0.42), (-0.4, 0, 0.62), seat, 0.02), box("stripe", (1.3, 1.02, 0.05), (0, 0, 0.27), trim), tube("pole", 0.025, 3.2, (-0.7, 0, 2.2), trim, seg=8)]
    ring = pipe("wheel", [(0.1 + 0.05 * math.sin(t), 0.16 * math.cos(t), 0.78 + 0.15 * math.sin(t)) for t in [i * math.tau / 16 for i in range(17)]], 0.018, seat, 6)
    parts += [ring, pipe("column", [(0.32, 0, 0.58), (0.1, 0, 0.78)], 0.022, seat, 6)] + [box("lamp", (0.06, 0.16, 0.1), (0.66, y, 0.44), LAMP, 0.02) for y in (-0.3, 0.3)]
    join("Trim", parts)
    outline = [(-0.86, -0.5), (-0.78, -0.62), (0.7, -0.62), (0.88, -0.4), (0.9, 0), (0.88, 0.4), (0.7, 0.62), (-0.78, 0.62), (-0.86, 0.5), (-0.86, -0.5)]
    def tyre(bm):
        rows = [[bm.verts.new((x * k, y * k, z)) for x, y in outline[:-1]] for k, z in ((0.88, 0.09), (0.98, 0.1), (1, 0.16), (0.98, 0.24), (0.88, 0.25))]
        n = len(rows[0])
        for a, b in zip(rows, rows[1:]):
            for i in range(n):
                bm.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))
        bm.faces.new(rows[0]), bm.faces.new(rows[-1])
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    from_bmesh("Bumper", tyre, RUBBER)


# ---- a skateboarder and a heavy ball
@model
def MomentumPark():
    """Room: a smooth path in a park, with a stoep wall, trees and houses behind it. 1 unit is 1 m."""
    path, rng = mat("Matte", "C9CCCE"), random.Random(4)
    join("Ground", [box("path", (70, 3.4, 0.2), (0, 0.2, -0.1), path), box("grass", (160, 50, 0.2), (0, 26.9, -0.12), GRASS), box("front", (160, 14, 0.2), (0, -8.5, -0.12), GRASS), *[box("kerb", (70, 0.14, 0.14), (0, y, -0.03), KERB) for y in (-1.55, 1.95)]]
         + [box("joint", (0.035, 3.3, 0.006), (x, 0.2, 0.002), mat("Matte", "A9ADB0")) for x in range(-14, 15, 2)])
    join("Wall", [box("wall", (40, 0.3, 0.9), (0, 7, 0.45), mat("Matte", "E8DCC0")), box("cap", (40.2, 0.42, 0.1), (0, 7, 0.95), mat("Matte", "B4633F"))])
    houses = []
    for x, c in ((-13, "E9B949"), (-5.5, "7FB3A6"), (3.5, "D98A6A"), (12, "8FA9D0")):
        houses += [box("house", (5, 4, 2.9), (x, 17, 1.45), mat("Matte", c)), box("roof", (5.5, 4.6, 0.18), (x, 16.9, 3.0), mat("Metal", "9AA5AE")), box("door", (0.9, 0.08, 2), (x + 1.2, 14.97, 1.0), mat("Matte", "7C2D12")), box("window", (1.4, 0.08, 1), (x - 1.1, 14.97, 1.6), mat("Matte", "3B5A73"))]
    join("Houses", houses)
    join("Trees", [*momentum_tree(-9, 9.5, 5), *momentum_tree(-1, 10, 4.4), *momentum_tree(7.6, 9.6, 5.4), *momentum_tree(15, 10, 4.6)])
    join("Flowers", [ball("bush", 0.3 + rng.random() * 0.15, (-15 + i * 2.6, 6.4, 0.15), mat("Matte", ("5C8A3C", "6E9A45")[i % 2])) for i in range(12)])
    box("Sky", (300, 0.1, 160), (0, 70, 40), SKY)


@model
def MomentumSkateboard():
    """Skateboard, 0,9 m long. Its wheels stand on z = 0 and its deck is 0,13 high."""
    deck = side_profile("deck", [(-0.45, 0.18), (-0.34, 0.115), (0.34, 0.115), (0.45, 0.18), (0.45, 0.2), (0.34, 0.135), (-0.34, 0.135), (-0.45, 0.2)], 0.24, mat("Paint", "DB2777"), bevel=0.005)
    join("Deck", [deck, box("grip", (0.66, 0.22, 0.006), (0, 0, 0.138), DARK), *[box("truck", (0.08, 0.2, 0.05), (x, 0, 0.085), STEEL) for x in (-0.27, 0.27)]])
    for name, x in (("WheelsBack", -0.27), ("WheelsFront", 0.27)):
        join(name, [o for y in (-0.1, 0.1) for o in (tube("wheel", 0.045, 0.05, (x, y, 0.045), YELLOW, "Y", 16), box("mark", (0.02, 0.054, 0.07), (x, y, 0.045), DARK))], (x, 0, 0.045))


@model
def MomentumMedicineBall():
    """Heavy exercise ball, 28 cm across, in units of 10 cm. Its middle is the origin."""
    b = from_bmesh("ball", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=24, v_segments=16, radius=1.4), mat("Matte", "7C2D12"), smooth=True)
    band = lathe("band", [(1.36, -0.4), (1.375, -0.4), (1.425, 0), (1.375, 0.4), (1.36, 0.4)], ORANGE, seg=28)
    seams = [pipe("seam", [(1.4 * math.cos(t) * math.cos(a), 1.4 * math.cos(t) * math.sin(a), 1.4 * math.sin(t)) for t in [math.pi * (i / 12 - 0.5) for i in range(13)]], 0.03, DARK, 5) for a in (0.4, 0.4 + math.pi / 2, 0.4 + math.pi, 0.4 + 1.5 * math.pi)]
    join("Ball", [band, b, *[turned(s, math.pi / 2, "X") for s in seams]], (0, 0, 0))


@model
def MomentumBasketball():
    """Basketball, 24 cm across, in units of 10 cm. Its middle is the origin."""
    r = 1.2
    b = from_bmesh("ball", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=24, v_segments=16, radius=r), mat("Matte", "E8752A"), smooth=True)
    turns = [i * math.tau / 30 for i in range(31)]
    lines = [[(r * math.cos(t), 0, r * math.sin(t)) for t in turns], [(0, r * math.cos(t), r * math.sin(t)) for t in turns]]
    lines += [[(s * r * (0.62 + 0.18 * math.cos(2 * t)) * 1.0, 0, 0) for t in turns] for s in ()]
    for s in (-1, 1):
        lines.append([Vector((s * 0.75, math.cos(t), math.sin(t))).normalized() * r for t in turns])
    join("Ball", [b, *[pipe("seam", p, 0.028, BLACK, 5) for p in lines]], (0, 0, 0))


@model
def MomentumGym():
    """Room: a school hall with a wooden floor, a wall and wall bars. 1 unit is 10 cm."""
    floor, line = mat("Matte", "C9935A"), mat("Matte", "F4F4EE")
    box("Floor", (150, 70, 0.4), (0, 8, -0.2), floor)
    join("Boards", [box("seam", (150, 0.05, 0.01), (0, -18 + i * 3.2, 0.004), mat("Matte", "B27D45")) for i in range(18)] + [box("court", (150, 0.6, 0.012), (0, 9, 0.006), line), box("side", (0.6, 27, 0.012), (0, 22, 0.006), line)])
    wall = [box("wall", (150, 0.6, 60), (0, 36, 30), mat("Matte", "E6DFCF")), box("dado", (150, 0.7, 11), (0, 35.9, 5.5), mat("Matte", "2F7F78")), box("rail", (150, 0.8, 0.5), (0, 35.8, 11), WOOD)]
    for x in (-38, -14, 22):
        wall += [box("bar", (12, 0.5, 0.4), (x, 34.8, 3 + i * 2.4), WOOD) for i in range(9)] + [box("side", (0.7, 1.2, 24), (x + s * 6, 35.1, 12), WOOD) for s in (-1, 1)]
    join("Wall", wall)


# ---- cocopans at a mine
@model
def MomentumMine():
    """Room: narrow rails at a gold mine, with a headgear and mine dumps. The top of the rails is at z = 0,1. 1 unit is 1 m."""
    rng, gravel = random.Random(7), mat("Matte", "B7A995")
    join("Ground", [box("veld", (300, 90, 0.4), (0, 30, -0.35), mat("Matte", "C2B06A")), box("bed", (90, 2.4, 0.2), (0, 0, -0.12), gravel)])
    join("Rails", [box("rail", (90, 0.07, 0.1), (0, y, 0.05), mat("Metal", "7A828C")) for y in (-0.38, 0.38)] + [box("sleeper", (0.24, 1.5, 0.08), (-20 + i * 0.9, 0, -0.01), mat("Matte", "6B4A2F")) for i in range(46)]
         + [box("stone", (0.1 + rng.random() * 0.12, 0.1, 0.07), (rng.uniform(-12, 12), rng.choice((-1, 1)) * rng.uniform(0.6, 1.1), 0.0), mat("Matte", rng.choice(("9C8F7C", "CFC2AC")))) for _ in range(60)])
    steel, gear, x0 = mat("Matte", "4B5563"), [], 9
    for s in (-1, 1):
        gear += [pipe("leg", [(x0 + s * 1.6, 28 + d, 0), (x0 + s * 0.7, 28, 13)], 0.16, steel, 6) for d in (-1.2, 1.2)]
    gear += [pipe("stay", [(x0 + 8, 28 + d, 0), (x0 + 0.7, 28, 13)], 0.18, steel, 6) for d in (-1, 1)]
    gear += [box("brace", (3 - z * 0.14, 0.14, 0.14), (x0, 28, z), steel) for z in (3, 6, 9, 12)]
    for x in (x0 - 0.9, x0 + 0.9):
        gear += [pipe("sheave", [(x + 1.5 * math.cos(t), 27.7, 14 + 1.5 * math.sin(t)) for t in [i * math.tau / 24 for i in range(25)]], 0.12, RED, 6)] + [box("spoke", (2.9, 0.08, 0.08), (x, 27.7, 14), RED), box("spoke", (0.08, 0.08, 2.9), (x, 27.7, 14), RED)]
    gear += [box("house", (6, 5, 4), (x0 + 12, 28, 2), BRICK), box("roof", (6.6, 5.6, 0.25), (x0 + 12, 28, 4.1), mat("Metal", "9AA5AE")), box("shed", (7, 4, 3), (x0 - 7, 30, 1.5), mat("Metal", "A8B3BB")), box("door", (2, 0.1, 2.3), (x0 - 7, 27.95, 1.15), DARK)]
    join("Headgear", gear)
    join("Dumps", [plate([(-60, -1), (-52, 8), (-26, 8.6), (-16, -1)], 48, SAND, 3), plate([(24, -1), (31, 6), (58, 6.4), (66, -1)], 52, mat("Matte", "CDB67F"), 3), *momentum_tree(-7, 16, 4.6), *momentum_tree(-13, 20, 5.4)])
    box("Sky", (300, 0.1, 160), (0, 72, 40), SKY)


@model
def MomentumCocopan():
    """Mine tub on rails, 1,8 m between its couplings, facing right. Its wheels stand on z = 0. Show Ore for a loaded one."""
    rust, steel, rng = mat("Paint", "2563EB"), mat("Matte", "3A424C"), random.Random(5)
    tub = side_profile("tub", [(-0.42, 0.42), (0.42, 0.42), (0.74, 0.85), (0.74, 1.18), (-0.74, 1.18), (-0.74, 0.85)], 0.94, rust, bevel=0.03)
    join("Tub", [tub])
    trim = [box("rim", (1.56, 1.02, 0.07), (0, 0, 1.18), steel, 0.02), box("chassis", (1.5, 0.5, 0.12), (0, 0, 0.34), steel, 0.02), *[box("rib", (0.06, 0.98, 0.5), (x, 0, 0.95), steel) for x in (-0.3, 0.3)]]
    trim += [along_x(tube("buffer", 0.11, 0.14, (s * 0.83, 0, 0.36), STEEL, seg=16)) for s in (-1, 1)] + [box("hook", (0.12, 0.06, 0.08), (s * 0.78, 0, 0.5), YELLOW) for s in (-1, 1)]
    join("Frame", trim)
    ore = []
    for i in range(34):
        x, y = rng.uniform(-0.62, 0.62), rng.uniform(-0.38, 0.38)
        r = 0.1 + rng.random() * 0.07
        ore.append(from_bmesh("rock", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r), mat("Matte", rng.choice(("8B7E6E", "A39480", "6F665B"))), at=(x, y, 1.2 + 0.16 * (1 - abs(x) / 0.7) * (1 - abs(y) / 0.5))))
    join("Ore", ore)
    for name, x in (("WheelsBack", -0.42), ("WheelsFront", 0.42)):
        ws = []
        for y in (-0.38, 0.38):
            ws += [tube("wheel", 0.19, 0.09, (x, y, 0.19), STEEL, "Y", 22), tube("flange", 0.22, 0.025, (x, y * 0.86, 0.19), steel, "Y", 22), *[box("spoke", (0.04, 0.1, 0.3), (x, y, 0.19), steel)]]
        join(name, ws, (x, 0, 0.19))


# ---- a crash test
@model
def MomentumCrashLab():
    """Room: a crash laboratory with a concrete barrier whose face is at x = 0. 1 unit is 1 m."""
    box("Floor", (40, 14, 0.2), (0, 2, -0.1), mat("Matte", "B8BEC4"))
    stripes = [box("track", (12, 0.14, 0.01), (-6, y, 0.004), YELLOW) for y in (-1.15, 1.15)]
    join("Lines", stripes)
    wall = [box("wall", (40, 0.2, 9), (0, 7, 4.5), mat("Matte", "DDE4EA")), box("band", (40, 0.05, 0.5), (0, 6.88, 1.6), BLUE)]
    wall += [box("light", (2.6, 0.06, 0.4), (x, 6.86, 5), LAMP) for x in (-9, -4.5, 0, 4.5)]
    join("Wall", wall)
    stop = [box("block", (1.4, 3.0, 1.7), (0.78, 0, 0.85), mat("Matte", "9AA1A8"), 0.04)]
    stop += [plate([(0.2 + i * 0.28, 0.1), (0.34 + i * 0.28, 0.1), (0.48 + i * 0.28, 1.6), (0.34 + i * 0.28, 1.6)], -1.53, YELLOW, 0.02) for i in range(4)]
    join("Barrier", stop)


@model
def MomentumCrashCar():
    """Front part of a car, cut open to show the seat and the steering wheel. Its nose is at x = 0 before the crash. Squeeze the part Nose along x."""
    paint, inside, frame = mat("Paint", "2563EB"), mat("Matte", "374151"), mat("Metal", "8A939E")
    nose = side_profile("bonnet", [(-1.05, 0.32), (-0.04, 0.32), (0, 0.5), (-0.05, 0.78), (-1.05, 0.98)], 1.5, paint, holes=[[(-0.79 + 0.33 * math.cos(math.pi * i / 10), 0.33 + 0.33 * math.sin(math.pi * i / 10)) for i in range(11)]], bevel=0.02)
    join("Nose", [nose, box("bumper", (0.09, 1.54, 0.16), (-0.02, 0, 0.42), DARK, 0.03), *[box("lamp", (0.05, 0.28, 0.13), (-0.02, y, 0.66), LAMP, 0.02) for y in (-0.55, 0.55)]], (-1.05, 0, 0))
    cabin = [box("floor", (1.9, 1.5, 0.08), (-2.0, 0, 0.3), inside), box("sill", (1.9, 0.06, 0.22), (-2.0, 0.74, 0.42), paint), box("sill", (1.9, 0.06, 0.12), (-2.0, -0.74, 0.32), paint), box("far", (1.7, 0.05, 0.5), (-2.05, 0.75, 0.75), paint, 0.02)]
    cabin += [box("dash", (0.3, 1.4, 0.3), (-1.18, 0, 0.9), inside, 0.05), pipe("pillar", [(-1.1, 0.72, 1.0), (-1.65, 0.7, 1.55), (-2.95, 0.7, 1.55)], 0.035, paint, 8), box("back", (0.08, 1.5, 0.75), (-2.95, 0, 0.65), paint, 0.02), pipe("pillar", [(-2.95, 0.7, 1.55), (-2.95, 0.72, 1.0)], 0.035, paint, 8)]
    cabin += [plate([(-1.13, 1.02), (-1.1, 1.02), (-1.6, 1.5), (-1.63, 1.5)], -0.05, mat("Metal", "8A939E"), 0.75)]
    join("Cabin", cabin)
    seat = mat("Matte", "8B5E3C")
    join("Seat", [box("cushion", (0.55, 0.5, 0.16), (-2.2, -0.2, 0.52), seat, 0.05), turned(box("rest", (0.14, 0.5, 0.72), (-2.52, -0.2, 0.9), seat, 0.05), -0.16, "Y"), box("head", (0.1, 0.26, 0.18), (-2.61, -0.2, 1.36), seat, 0.04)])
    # The steering wheel's middle is at (-1.55, -0.2, 0.98). It leans back.
    ring = [(-1.55 + 0.07 * math.sin(t), -0.2 + 0.19 * math.cos(t), 0.98 + 0.18 * math.sin(t)) for t in [i * math.tau / 24 for i in range(25)]]
    join("Wheel", [pipe("rim", ring, 0.018, BLACK, 7), ball("hub", 0.06, (-1.54, -0.2, 0.98), BLACK), pipe("column", [(-1.55, -0.2, 0.98), (-1.2, -0.2, 0.86)], 0.025, frame, 7), box("spoke", (0.02, 0.36, 0.03), (-1.55, -0.2, 0.98), BLACK)])
    for name, x in (("WheelFront", -0.79),):
        ws = []
        for y in (-0.66, 0.66):
            ws += [tube("tyre", 0.29, 0.18, (x, y, 0.29), RUBBER, "Y", 24), tube("rim", 0.17, 0.19, (x, y, 0.29), STEEL, "Y", 16)]
        join(name, ws, (x, 0, 0.29))
    ws = []
    for y in (-0.6, 0.6):
        ws += [tube("tyre", 0.14, 0.12, (-2.75, y, 0.14), RUBBER, "Y", 18), tube("rim", 0.08, 0.13, (-2.75, y, 0.14), STEEL, "Y", 12)]
    join("WheelBack", ws, (-2.75, 0, 0.14))
    anchor("Wheel", -1.55, -0.2, 0.98)


@model
def MomentumAirBag():
    """Air bag, blown up, 0,5 m across. Its back is at the origin and it opens to the left. Scale the part to open it."""
    m = mat("Matte", "F1F5F9")
    bag = turned(lathe("bag", [(0, 0), (0.1, 0.0), (0.22, 0.09), (0.27, 0.2), (0.24, 0.31), (0.13, 0.38), (0, 0.4)], m, seg=26), -math.pi / 2, "Y")
    seam = pipe("seam", [(-0.2, 0.272 * math.cos(t), 0.272 * math.sin(t)) for t in [i * math.tau / 26 for i in range(27)]], 0.008, mat("Matte", "94A3B8"), 5)
    join("Bag", [bag, seam], (0, 0, 0))


@model
def MomentumDummy():
    """Crash-test dummy, sitting. The hip is at the origin and it faces right. The part Upper turns about the hip."""
    skin, joint, mark = mat("Matte", "F2B705"), mat("Matte", "1F2937"), mat("Matte", "111827")
    head = ball("head", 0.115, (0.02, 0, 0.72), skin)
    head.data.transform(Matrix.Scale(1.15, 4, (0, 0, 1)))
    def rod(a, b, r0, r1, m):
        a, b = Vector(a), Vector(b)
        o = tube("rod", r0, (b - a).length, (0, 0, 0), m, seg=12, top=r1)
        o.data.transform((b - a).to_track_quat("Z", "Y").to_matrix().to_4x4())
        o.location = (a + b) / 2
        return o
    upper = [box("chest", (0.23, 0.36, 0.34), (0, 0, 0.36), skin, 0.08), box("waist", (0.19, 0.29, 0.22), (0, 0, 0.12), joint, 0.05), tube("neck", 0.045, 0.12, (0.01, 0, 0.58), joint, seg=12), head,
             tube("dot", 0.05, 0.02, (0.02, -0.113, 0.73), mark, "Y", 16), tube("dot", 0.05, 0.02, (0.0, -0.182, 0.38), mark, "Y", 16)]
    for s in (-1, 1):
        y = s * 0.22
        upper += [ball("shoulder", 0.062, (0, y, 0.48), joint), rod((0, y, 0.48), (0.14, y, 0.25), 0.045, 0.036, skin), ball("elbow", 0.04, (0.14, y, 0.25), joint), rod((0.14, y, 0.25), (0.38, y, 0.3), 0.036, 0.028, skin), ball("hand", 0.04, (0.4, y, 0.305), skin)]
    join("Upper", upper, (0, 0, 0))
    legs = [box("hips", (0.24, 0.32, 0.18), (0, 0, 0.0), joint, 0.06)]
    for s in (-1, 1):
        y = s * 0.09
        legs += [rod((0, y, 0), (0.42, y, 0.08), 0.085, 0.06, skin), ball("knee", 0.062, (0.42, y, 0.08), joint), rod((0.42, y, 0.08), (0.66, y, -0.24), 0.055, 0.04, skin), box("foot", (0.2, 0.09, 0.07), (0.73, y, -0.26), joint, 0.025)]
    join("Legs", legs, (0, 0, 0))
