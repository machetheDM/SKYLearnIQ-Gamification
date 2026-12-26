"""Models that only the Mathematics exam problems of the topic Patterns need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


# ---- the mosaic panels ----------------------------------------------------------------------------------------------------
@model
def PatternsExamClinic():
    """Room: the front wall of a clinic. The wall is at y = 0 and is empty from x = -8 to 8. The panels stand on a ledge at z = 1.6."""
    wall, band, trim, glass, roof = mat("Matte", "EFD9B4"), mat("Matte", "B4552D"), mat("Matte", "0F766E"), mat("Matte", "5B7F99"), mat("Matte", "8C3B2A")
    parts = [box("wall", (64, 0.4, 9.4), (0, 0.2, 4.7), wall), box("base", (64, 0.5, 0.9), (0, 0.17, 0.45), band), box("ledge", (17, 0.5, 0.14), (0, -0.2, 1.53), mat("Matte", "7C6A55"), 0.03)]
    parts += [side_profile("bracket", [(-0.05, 0), (0.05, 0), (0.05, 0.3), (-0.05, 0.3)], 0.36, mat("Matte", "7C6A55"), bevel=0.005) for _ in range(5)]
    for i, b in enumerate(parts[-5:]):
        b.location = (-7.6 + 3.8 * i, -0.18, 1.16)
    join("Wall", parts)
    far = []
    for s in (-1, 1):
        for x in (10.4, 18.6):
            far += [box("frame", (3.0, 0.14, 2.8), (s * x, -0.05, 3.9), trim, 0.03), box("pane", (2.6, 0.16, 2.4), (s * x, -0.07, 3.9), glass), box("bar", (0.1, 0.18, 2.4), (s * x, -0.08, 3.9), trim), box("bar", (2.6, 0.18, 0.1), (s * x, -0.08, 4.3), trim), box("sill", (3.3, 0.4, 0.12), (s * x, -0.14, 2.45), band)]
        far += [box("frame", (2.6, 0.14, 4.6), (s * 14.5, -0.05, 2.3), trim, 0.03), box("door", (2.2, 0.18, 4.3), (s * 14.5, -0.07, 2.15), mat("Matte", "14532D" if s < 0 else "1E5AA8")), ball("knob", 0.09, (s * 14.5 + 0.8, -0.2, 2.1), BRASS)]
    join("Openings", far)
    painted = []                                    # a painted band of triangles, high on the wall
    for i, x in enumerate(range(-30, 31, 2)):
        for up, c in ((True, ("1E5AA8", "D9683B", "0F766E")[i % 3]), (False, ("E3B23C", "7B4B94")[i % 2])):
            t = side_profile("tri", [(-0.9, 0), (0.9, 0), (0, 0.8)] if up else [(-0.9, 0.8), (0, 0), (0.9, 0.8)], 0.04, mat("Matte", c), bevel=0.004)
            t.location = (x if up else x + 1, -0.02, 8.0)
            painted.append(t)
    join("Band", painted + [box("line", (64, 0.05, 0.09), (0, -0.02, z), band) for z in (7.85, 8.95)])
    top = [box("gutter", (66, 0.4, 0.3), (0, -0.5, 9.5), WHITE), box("sheet", (66, 6, 0.16), (0, 0, 0), roof)]
    top[1].data.transform(Matrix.Rotation(math.radians(20), 4, "X"))
    top[1].location = (0, 2.4, 10.6)
    join("Roof", top)
    join("Ground", [box("earth", (160, 70, 0.2), (0, 10, -0.16), mat("Matte", "C9A877")), box("paving", (64, 7, 0.2), (0, -3.5, -0.1), mat("Matte", "C8C2B6"))] + [box("joint", (0.05, 7, 0.02), (x, -3.5, 0.002), mat("Matte", "A59E90")) for x in range(-30, 31, 2)]
         + [box("joint", (64, 0.05, 0.02), (0, y, 0.002), mat("Matte", "A59E90")) for y in (-1.75, -3.5, -5.25)])
    tools = []                                      # below the ledge: crates of tiles, a bucket of grout
    for x, c in ((-6.6, "2563EB"), (-5.1, "F8FAFC"), (5.4, "2563EB"), (6.9, "F8FAFC")):
        tools += [box("side", (1.2, 0.05, 0.55), (x, y, 0.28), WOOD) for y in (-1.45, -0.75)] + [box("side", (0.05, 0.7, 0.55), (x + s * 0.58, -1.1, 0.28), WOOD) for s in (-1, 1)]
        tools += [box("tile", (0.3, 0.3, 0.08), (x - 0.36 + 0.36 * (i % 3), -1.28 + 0.36 * (i // 3), 0.5 + 0.03 * (i % 2)), mat("Matte", c), 0.01) for i in range(6)]
    tools += [lathe("bucket", [(0, 0), (0.3, 0), (0.4, 0.68), (0.36, 0.68), (0.28, 0.08), (0, 0.08)], mat("Matte", "334155"), at=(3.6, -1.1, 0), seg=20), tube("grout", 0.33, 0.02, (3.6, -1.1, 0.5), mat("Matte", "CBD5E1"), seg=20)]
    join("Tools", tools)
    rnd, green = random.Random(4), []
    for x in (-12.4, -8.9, 8.9, 12.4, -20.6, 20.6):
        green += [lathe("pot", [(0, 0), (0.45, 0), (0.62, 0.8), (0.54, 0.8), (0, 0.7)], mat("Matte", "9A4B33"), at=(x, -0.9, 0), seg=16)]
        green += [ball("leaf", rnd.uniform(0.34, 0.5), (x + rnd.uniform(-0.3, 0.3), -0.9 + rnd.uniform(-0.2, 0.2), rnd.uniform(1.0, 1.7)), mat("Matte", rnd.choice(("3E7B3A", "5C8C3F", "4E7F3A")))) for _ in range(6)]
    join("Plants", green)
    join("Sky", [box("sky", (340, 0.1, 190), (0, 60, 40), mat("Flat", "BFE1F5"))])


# ---- the block race -------------------------------------------------------------------------------------------------------
@model
def PatternsExamField():
    """Room: the grass inside the track of a stadium, at z = 0. It is empty from x = -9 to 9 and from y = -3 to 10."""
    light, dark, track, line = mat("Matte", "7DB45E"), mat("Matte", "72A855"), mat("Matte", "B5533A"), mat("Matte", "F3EFE6")
    join("Grass", [box("grass", (120, 34, 0.2), (0, -3.6, -0.1), light)] + [box("stripe", (4, 34, 0.02), (x, -3.6, 0.002), dark) for x in range(-56, 60, 8)])
    join("Track", [box("track", (120, 6.4, 0.2), (0, 16.6, -0.09), track)] + [box("lane", (120, 0.08, 0.02), (0, 13.5 + 1.03 * k, 0.015), line) for k in range(7)] + [box("edge", (120, 0.2, 0.12), (0, 13.35, 0.04), line)])
    seats = [box("front", (120, 0.3, 1.5), (0, 21.4, 0.75), mat("Matte", "E7E2D6")), box("apron", (120, 2, 0.2), (0, 20.6, -0.09), mat("Matte", "C9C3B8"))]
    for k in range(12):
        seats += [box("step", (120, 1, 0.5), (0, 22 + k, 1.2 + 0.5 * k), mat("Matte", "B9BDC2"))]
        seats += [box("seats", (7.4, 0.5, 0.42), (x, 22.1 + k, 1.62 + 0.5 * k), mat("Matte", ("2F6FB8", "F2B632", "2F6FB8", "D9534F")[(x // 9) % 4])) for x in range(-54, 58, 9)]
    join("Stand", seats)
    join("Roof", [box("roof", (124, 13, 0.4), (0, 29, 14), WHITE)] + [box("post", (0.5, 0.5, 13), (x, 35, 7), STEEL) for x in range(-54, 58, 18)] + [box("back", (120, 0.4, 8), (0, 35.5, 4), mat("Matte", "CDD3D9"))])
    cones = []
    for x in (-8.4, 8.6):
        for y in (-2.4, 11.2):
            cones += [tube("cone", 0.22, 0.5, (x, y, 0.27), mat("Paint", "F97316"), seg=14, top=0.05), box("foot", (0.5, 0.5, 0.04), (x, y, 0.02), mat("Paint", "F97316"))]
    join("Cones", cones)
    join("Sky", [box("sky", (420, 0.1, 220), (0, 90, 40), mat("Flat", "BFE1F5"))])
