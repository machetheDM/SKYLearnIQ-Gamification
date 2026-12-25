"""Models that only the Mathematics activities of the topic Functions need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


def tree(x, y, h, leaf, bark):
    """A round garden tree."""
    parts = [tube("trunk", h * 0.045, h * 0.5, (x, y, h * 0.25), bark, seg=7, top=h * 0.03)]
    for dx, dy, dz, r in ((0, 0, 0.72, 0.27), (0.2, 0.05, 0.58, 0.2), (-0.21, 0.02, 0.6, 0.21), (0.03, -0.16, 0.56, 0.19)):
        parts.append(from_bmesh("leaf", lambda bm, r=r: bmesh.ops.create_icosphere(bm, subdivisions=2, radius=h * r), leaf, at=(x + dx * h, y + dy * h, dz * h)))
    return parts


@model
def FunctionsPark():
    """Room: a town park in metres. The lawn is at z = 0, and a paved strip runs along y = 0."""
    lawn, light, paving, joint, bark = mat("Matte", "7DA453"), mat("Matte", "8AB05E"), mat("Matte", "D9CFBD"), mat("Matte", "C2B7A3"), mat("Matte", "6B4A2F")
    parts = [box("lawn", (150, 110, 0.2), (0, 25, -0.12), lawn)] + [box("band", (3.2, 40, 0.02), (x, 22, -0.015), light) for x in range(-38, 40, 7)]
    parts += [box("paving", (60, 3.0, 0.1), (0, 0, -0.06), paving)] + [box("joint", (0.05, 3.0, 0.02), (x * 1.5 - 30, 0, -0.012), joint) for x in range(41)] + [box("joint", (60, 0.05, 0.02), (0, y, -0.012), joint) for y in (-0.5, 0.5)]
    parts += [box("kerb", (60, 0.16, 0.14), (0, s * 1.58, -0.03), mat("Matte", "A79C88"), 0.02) for s in (-1, 1)]
    join("Ground", parts)
    rnd, trees = random.Random(12), []
    for i, x in enumerate((-19, -13.5, -8, 9, 14, 20, 26, -26)):
        trees += tree(x + rnd.uniform(-0.6, 0.6), 13 + rnd.uniform(-1, 6), rnd.uniform(5.5, 8), mat("Matte", ("4E7F3A", "5C8C3F", "44743A")[i % 3]), bark)
    join("Trees", trees)
    rows = []
    for x, m in ((-4.4, "C0392B"), (0, "D68910"), (4.4, "8E44AD")):
        for k in range(16):
            rows += [ball("flower", rnd.uniform(0.1, 0.16), (x + rnd.uniform(-1.5, 1.5), 7.2 + rnd.uniform(-0.5, 0.5), rnd.uniform(0.2, 0.34)), mat("Matte", m))]
        rows.append(box("bed", (3.6, 1.6, 0.16), (x, 7.2, 0.04), mat("Matte", "5C4632"), 0.05))
    join("Flowers", rows)
    seats = []
    for x in (-10.5, 10.5):
        seats += [box("seat", (2.2, 0.5, 0.08), (x, 5.2, 0.5), WOOD, 0.02), box("back", (2.2, 0.08, 0.5), (x, 5.5, 0.85), WOOD, 0.02)] + [box("leg", (0.09, 0.5, 0.5), (x + s * 0.9, 5.25, 0.25), DARK) for s in (-1, 1)]
    join("Benches", seats)
    town = [box("house", (w, 5, h), (x, 34, h / 2), mat("Matte", c), 0.05) for x, w, h, c in ((-30, 9, 5, "E7D9C2"), (-17, 8, 6.5, "D9C0A3"), (-5, 10, 5.4, "EFE6D6"), (8, 8, 7, "D7C7B0"), (20, 11, 5, "E9DCC8"), (33, 9, 6, "DBC9AF"))]
    for x, w, h in ((-30, 9, 5), (-17, 8, 6.5), (-5, 10, 5.4), (8, 8, 7), (20, 11, 5), (33, 9, 6)):
        roof = side_profile("roof", [(-w / 2 - 0.4, 0), (w / 2 + 0.4, 0), (0, 2.4)], 5.6, mat("Matte", "9A4B33"), bevel=0.02)
        roof.location = (x, 34, h)
        town += [roof] + [box("window", (1.1, 0.1, 1.2), (x + dx * w, 31.45, h * 0.55), mat("Matte", "4B6E8A")) for dx in (-0.28, 0, 0.28)]
    join("Town", town)
    join("Sky", [box("sky", (320, 0.1, 190), (0, 78, 40), mat("Flat", "C6E4F6"))])


@model
def FunctionsFountain():
    """A round stone basin with a bronze nozzle in metres. The water leaves at the origin. Turn the part Nozzle about z to aim it."""
    stone, dark, water = mat("Matte", "CFC8BA"), mat("Matte", "A8A092"), mat("Paint", "6FB7DD")
    join("Basin", [lathe("wall", [(0, -0.04), (0.74, -0.04), (0.8, 0.02), (0.8, 0.2), (0.76, 0.26), (0.66, 0.26), (0.62, 0.2), (0.62, 0.06), (0, 0.06)], stone, seg=36), lathe("band", [(0.8, 0.07), (0.825, 0.09), (0.825, 0.13), (0.8, 0.15)], dark, seg=36), tube("water", 0.62, 0.02, (0, 0, 0.13), water, seg=32)])
    join("Nozzle", [lathe("nozzle", [(0, -0.05), (0.13, -0.05), (0.13, 0.05), (0.075, 0.12), (0.055, 0.26), (0.075, 0.28), (0.05, 0.3), (0, 0.3)], BRASS, seg=20)], (0, 0, 0))


@model
def FunctionsHoop():
    """A hoop on a pole that water must pass through. Its middle is the origin, and it faces along x. Stretch the part Pole downwards: 1 is 1 m."""
    ring = to_mesh_ring(0.36, 0.05, mat("Paint", "F59E0B"))
    join("Ring", [ring], (0, 0, 0))
    join("Pole", [tube("pole", 0.035, 1.0, (0, 0, -0.5), mat("Paint", "334155"), seg=10)], (0, 0, 0))
    join("Foot", [lathe("foot", [(0, 0), (0.24, 0), (0.24, 0.05), (0.06, 0.09), (0, 0.09)], mat("Paint", "334155"), seg=20)], (0, 0, 0))


def to_mesh_ring(radius, thick, m, around=36, sides=10):
    """A ring that stands up and faces along x."""
    def build(bm):
        rings = []
        for i in range(around):
            a = i * math.tau / around
            rings.append([bm.verts.new((thick * math.sin(b), (radius + thick * math.cos(b)) * math.cos(a), (radius + thick * math.cos(b)) * math.sin(a))) for b in (k * math.tau / sides for k in range(sides))])
        for i in range(around):
            a, b = rings[i], rings[(i + 1) % around]
            for k in range(sides):
                bm.faces.new((a[k], a[(k + 1) % sides], b[(k + 1) % sides], b[k]))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return from_bmesh("ring", build, m, smooth=True)
