"""Models that only the Mathematics exam problems of the topic Trigonometry need. See docs/maths-authoring.md."""
import random

from .kit import *  # noqa: F401,F403


# ---- exam-trig-terminal-arm: a tower crane on a building site, seen from above. The jib reaches 4.6 from its tower.
@model
def TrigonometrySite():
    """Room: a building site with level ground at z = 0. Nothing stands within 8 units of the origin in x, or 6 in y, so that a plane fits there."""
    earth, track, concrete, steel = mat("Matte", "A8906B"), mat("Matte", "978060"), mat("Matte", "C9C5BC"), mat("Paint", "B4572E")
    join("Ground", [box("ground", (240, 200, 0.4), (0, 40, -0.2), earth)] + [box("track", (240, 0.5, 0.01), (0, y, 0.004), track) for y in (8.6, 10.0)])
    parts = []
    for x, y, floors in ((-15, 17, 3), (3, 20, 4), (20, 16, 2)):
        for f in range(floors):
            parts += [box("slab", (8, 5, 0.25), (x, y, 1.7 * (f + 1)), concrete, 0.03)] + [box("column", (0.35, 0.35, 1.5), (x + dx, y + dy, 1.7 * f + 0.8), concrete) for dx in (-3.6, 0, 3.6) for dy in (-2.1, 2.1)]
        parts += [pipe("bar", [(x + dx, y + dy, 1.7 * floors), (x + dx, y + dy, 1.7 * floors + 0.8)], 0.04, steel, 5) for dx in (-3.6, 0, 3.6) for dy in (-2.1, 2.1)]
    join("Building", parts)
    boxes = [box("container", (3.2, 1.4, 1.4), (x, y, 0.7), mat("Paint", c), 0.04) for x, y, c in ((-12, 9.5, "2F6DA8"), (-12, -7.5, "C2552D"), (12.4, 11.5, "3F8F5B"), (13, -6.5, "D9A441"))]
    boxes += [box("planks", (2.4, 0.9, 0.12), (12.5, 1.5, 0.1 + 0.16 * k), mat("Matte", "C99C5F")) for k in range(4)] + [tube("pipe", 0.18, 2.6, (-12.4 + 0.4 * k, 1.5, 0.18), mat("Matte", "7A8B99"), axis="Y", seg=12) for k in range(4)]
    join("Things", boxes)
    join("Far", [side_profile("hill", [(-120, -1), (-90, 6), (-55, 9), (-20, 5), (15, 8), (50, 12), (85, 6), (120, -1)], 1, mat("Matte", "8FA08A"), at=(0, 110, 0), bevel=0.01), box("sky", (500, 0.1, 220), (0, 126, 40), mat("Flat", "CBE6F6"))])


def lattice(x0, x1, z, half, m, step):
    """The open frame of a jib along x: two rails below, one above, and the bars between them."""
    parts = [pipe("rail", [(x0, s * half, z), (x1, s * half, z)], 0.025, m, 6) for s in (-1, 1)] + [pipe("rail", [(x0, 0, z + half * 1.7), (x1, 0, z + half * 1.7)], 0.025, m, 6)]
    n = max(1, round((x1 - x0) / step))
    for i in range(n):
        a, b = x0 + (x1 - x0) * i / n, x0 + (x1 - x0) * (i + 1) / n
        for s in (-1, 1):
            parts += [pipe("bar", [(a, s * half, z), ((a + b) / 2, 0, z + half * 1.7), (b, s * half, z)], 0.013, m, 4)]
        parts += [pipe("bar", [(a, -half, z), (b, half, z)], 0.013, m, 4)]
    return parts


@model
def TrigonometryCrane():
    """A tower crane, drawn low so that it covers little of the map. The tower stands at the origin. Turn the part Jib about y; its hook hangs at x = 4.6."""
    yellow, dark = mat("Paint", "F2B705"), mat("Paint", "334155")
    legs = [pipe("leg", [(a * 0.13, b * 0.13, 0), (a * 0.13, b * 0.13, 0.95)], 0.025, yellow, 6) for a in (-1, 1) for b in (-1, 1)]
    legs += [pipe("bar", [(-0.13, b * 0.13, 0.05 + 0.3 * k), (0.13, b * 0.13, 0.35 + 0.3 * k)], 0.013, yellow, 4) for b in (-1, 1) for k in range(3)]
    join("Tower", legs + [box("base", (0.7, 0.7, 0.08), (0, 0, 0.04), mat("Matte", "BFBBB2"), 0.02)])
    jib = lattice(0.1, 4.75, 1.0, 0.1, yellow, 0.36) + lattice(-1.35, -0.1, 1.0, 0.1, yellow, 0.36)
    jib += [tube("turn", 0.2, 0.09, (0, 0, 0.96), dark, seg=20), box("cab", (0.26, 0.22, 0.24), (0.3, -0.24, 0.94), mat("Paint", "F8FAFC"), 0.03), box("weight", (0.4, 0.34, 0.34), (-1.2, 0, 0.92), mat("Matte", "8F8B83"), 0.03)]
    jib += [pipe("mast", [(0, 0, 1.0), (0, 0, 1.55)], 0.03, yellow, 6)] + [pipe("rope", [(0, 0, 1.55), (x, 0, 1.17)], 0.01, dark, 4) for x in (-1.2, 2.2, 3.8)]
    jib += [box("trolley", (0.2, 0.26, 0.07), (4.6, 0, 0.96), dark, 0.02), pipe("cable", [(4.6, 0, 0.95), (4.6, 0, 0.3)], 0.012, dark, 4), tube("hook", 0.05, 0.1, (4.6, 0, 0.28), RED, seg=12)]
    join("Jib", jib, (0, 0, 0))


@model
def TrigonometryBricks():
    """A pile of bricks on a pallet, 0.7 wide."""
    brick, edge = mat("Matte", "B8553A"), mat("Matte", "9C4430")
    join("Bricks", [box("pallet", (0.74, 0.6, 0.07), (0, 0, 0.035), mat("Matte", "C99C5F"))] + [box("brick", (0.21, 0.26, 0.09), (-0.23 + 0.23 * i, -0.14 + 0.28 * j, 0.12 + 0.1 * k), brick if (i + j + k) % 2 else edge, 0.008) for i in range(3) for j in range(2) for k in range(2)])


# ---- exam-trig-reduction: a wind turbine, seen from behind. A blade is 3 long.
def blade(turn, m, length=3.0):
    """A blade from the hub, flat to the viewer, turned anticlockwise."""
    o = side_profile("blade", [(0.1, -0.07), (0.45, -0.14), (0.8, -0.15), (length, -0.012), (length, 0.012), (0.8, 0.07), (0.1, 0.07)], 0.07, m, bevel=0.015)
    o.data.transform(Matrix.Rotation(-math.radians(turn), 4, "Y"))
    return o


@model
def TrigonometryWindFarm():
    """Room: green hills near the coast with a row of wind turbines far away. The ground is at z = 0."""
    grass, white = mat("Matte", "9CB97A"), mat("Paint", "F1F5F9")
    join("Ground", [box("ground", (300, 160, 0.4), (0, 50, -0.2), grass), box("road", (300, 1.4, 0.02), (0, 9, 0.01), mat("Matte", "CDBB95"))])
    far = []
    for x, y, h, t in ((-24, 52, 9, 10), (-32, 74, 9, 50), (24, 58, 9, 80), (33, 72, 9, 35), (40, 62, 9, 100), (-39, 60, 9, 70)):
        far += [tube("tower", 0.28, h, (x, y, h / 2), white, seg=10, top=0.16), ball("hub", 0.3, (x, y - 0.4, h), white)]
        for k in range(3):
            a = math.radians(t + 120 * k)
            far.append(pipe("blade", [(x, y - 0.5, h), (x + 5.4 * math.cos(a), y - 0.5, h + 5.4 * math.sin(a))], 0.12, white, 5))
    join("Turbines", far)
    join("Hills", [side_profile("hill", [(-150, -1), (-110, 5), (-70, 9), (-30, 5), (0, 7), (35, 11), (75, 6), (110, 8), (150, -1)], 1, mat("Matte", "7FA06A"), at=(0, 90, 0), bevel=0.01), side_profile("sea", [(-150, -1), (-150, 2.4), (150, 2.4), (150, -1)], 1, mat("Matte", "7FB2CF"), at=(0, 94, 0), bevel=0.01), box("sky", (560, 0.1, 260), (0, 120, 60), mat("Flat", "CFE8F7"))])
    join("Bushes", [ball("bush", r, (x, y, r * 0.6), mat("Matte", "6F9455")) for x, y, r in ((-9, 13, 0.8), (-12.5, 16, 1.1), (8.5, 14, 0.7), (12, 17, 1.2), (17, 13, 0.8), (-18, 14, 0.9))])


@model
def TrigonometryTurbine():
    """A wind turbine from behind. The hub is the origin and the ground is at z = -5.2. Turn the part Rotor about z: its first blade lies along x and is 3 long."""
    white, grey = mat("Paint", "F8FAFC"), mat("Paint", "64748B")
    join("Tower", [tube("tower", 0.26, 5.0, (0, 0.55, -2.7), white, seg=20, top=0.15), box("house", (0.34, 0.8, 0.34), (0, 0.6, 0), mat("Paint", "E2E8F0"), 0.06), tube("base", 0.6, 0.12, (0, 0.55, -5.14), mat("Matte", "BFBBB2"), seg=24)])
    join("Rotor", [blade(120 * k, mat("Paint", c)) for k, c in enumerate(("F8FAFC", "E2E8F0", "E2E8F0"))] + [tube("hub", 0.2, 0.2, (0, 0, 0), grey, axis="Y", seg=24)], (0, 0, 0))


# ---- exam-trig-prove-identity: a lighthouse in front of a harbour wall, seen from above. The wall is the line y = 0.
@model
def TrigonometrySeaWall():
    """Room: a harbour. The water lies at z = -0.45 where y < 0. The quay is level with z = 0 where y > 0. Nothing stands in |x| < 8, y < 3."""
    water, stone, edge, wood = mat("Matte", "A9D3E6"), mat("Matte", "D6D1C6"), mat("Matte", "8C877C"), mat("Matte", "A9744A")
    join("Water", [box("water", (300, 160, 0.2), (0, -80, -0.55), water)])
    join("Quay", [box("quay", (300, 60, 1.2), (0, 30.12, -0.62), stone), box("edge", (300, 0.12, 0.7), (0, 0.06, -0.37), edge)] + [box("joint", (0.05, 60, 0.004), (x, 30.2, -0.019), mat("Matte", "C4BEB1")) for x in range(-40, 41, 5)])
    join("Bollards", [tube("post", 0.13, 0.34, (x, 0.55, 0.15), mat("Paint", "334155"), seg=14, top=0.16) for x in (-17, -13, -9, 9, 13, 17)])
    sheds = []
    for x, w, c in ((-15, 6, "B4572E"), (-7, 5, "2F6DA8"), (0.5, 6, "D9A441"), (8, 5, "3F8F5B"), (16, 7, "B4572E")):
        sheds += [box("shed", (w, 3, 2), (x, 8, 1), mat("Paint", c), 0.03), box("roof", (w + 0.3, 3.3, 0.16), (x, 8, 2.08), mat("Paint", "E2E8F0"), 0.03), box("door", (1.3, 0.06, 1.4), (x, 6.48, 0.7), mat("Paint", "F8FAFC"), 0.02)]
    join("Sheds", sheds + [box("crate", (0.7, 0.7, 0.7), (x, y, 0.35), wood, 0.03) for x, y in ((-10.5, 4.6), (-9.6, 4.8), (-10.1, 5.5), (10.8, 4.7), (11.7, 5.0), (4.4, 5.2))])
    boats = []
    for x, y, c in ((-11.5, -2.2, "C2552D"), (12, -1.6, "1D4ED8"), (13.5, -7.5, "3F8F5B"), (-14, -9, "D9A441")):
        hull = side_profile("hull", [(-1.5, 0.15), (-1.3, -0.35), (1.1, -0.35), (1.8, 0.25)], 1.1, mat("Paint", c), at=(x, y, -0.2), bevel=0.04)
        boats += [hull, box("cabin", (0.9, 0.7, 0.6), (x - 0.4, y, 0.2), mat("Paint", "F8FAFC"), 0.04), pipe("mast", [(x + 0.3, y, 0), (x + 0.3, y, 1.8)], 0.03, mat("Paint", "64748B"), 6)]
    join("Boats", boats)
    join("Far", [side_profile("hill", [(-120, -1), (-80, 7), (-40, 11), (0, 6), (40, 9), (80, 13), (120, -1)], 1, mat("Matte", "8FA08A"), at=(0, 58, 0), bevel=0.01), box("sky", (500, 0.1, 220), (0, 62, 40), mat("Flat", "CBE6F6"))])


@model
def TrigonometryLighthouse():
    """A small lighthouse in the water, drawn low so that it covers little of the map. Its middle is the origin. Turn the part Lamp about y; its front window looks away along the blender axis y."""
    white, red, dark = mat("Paint", "F8FAFC"), mat("Paint", "C62828"), mat("Paint", "334155")
    join("Tower", [tube("rock", 0.52, 0.5, (0, 0, -0.3), mat("Matte", "8C877C"), seg=18, top=0.4), tube("low", 0.3, 0.26, (0, 0, 0.06), white, seg=28, top=0.28), tube("band", 0.28, 0.22, (0, 0, 0.3), red, seg=28, top=0.26), tube("floor", 0.33, 0.05, (0, 0, 0.43), dark, seg=28)])
    join("Lamp", [tube("glass", 0.17, 0.2, (0, 0, 0.55), mat("Paint", "FDE68A"), seg=24), tube("roof", 0.21, 0.07, (0, 0, 0.68), red, seg=24, top=0.1)] + [box("window", (0.16, 0.08, 0.14), (0, s * 0.17, 0.55), mat("Paint", "FBBF24"), 0.01) for s in (-1, 1)], (0, 0, 0))


# ---- exam-trig-general-solution: a shop window with two wheels and a belt. The big wheel has a radius of 2.2 and the small one 1.1.
@model
def TrigonometryShopWindow():
    """Room: a shop window with a plain back wall. The wheels turn in front of it, around y = 0. The shelf is at z = 0."""
    wall, wood, frame = mat("Matte", "EDE7DA"), mat("Wood", "B98552"), mat("Paint", "7A4B2A")
    join("Back", [box("wall", (120, 0.3, 90), (0, 2.6, 20), wall)] + [box("line", (120, 0.02, 0.05), (0, 2.44, z), mat("Matte", "DED5C3")) for z in range(-6, 40, 3)])
    join("Shelf", [box("shelf", (120, 3.4, 0.3), (0, 0.9, -0.15), wood), box("front", (120, 0.2, 0.7), (0, -0.85, -0.3), frame, 0.03)])
    toys = [box("block", (0.7, 0.7, 0.7), (x, 1.2, z), mat("Paint", c), 0.05) for x, z, c in ((-7.6, 0.35, "2F6DA8"), (-6.8, 0.35, "D9A441"), (-7.2, 1.05, "3F8F5B"), (11.2, 0.35, "C2552D"), (12.0, 0.35, "2F6DA8"))]
    toys += [ball("ball", 0.5, (-9.2, 1.1, 0.5), mat("Paint", "C62828")), ball("ball", 0.6, (13.6, 1.1, 0.6), mat("Paint", "F2B705"))]
    join("Toys", toys)


def belt_wheel(radius, colour):
    """A wheel for a belt, flat to the viewer, with its middle at the origin. Turn the part Wheel about z."""
    m, pale = mat("Paint", colour), mat("Paint", "F8FAFC")
    parts = [tube("rim", radius, 0.16, (0, 0, 0), m, axis="Y", seg=64), tube("face", radius * 0.9, 0.02, (0, -0.09, 0), pale, axis="Y", seg=48), tube("hub", 0.15, 0.1, (0, -0.12, 0), mat("Paint", "334155"), axis="Y", seg=20)]
    parts += [pipe("spoke", [(0, -0.1, 0), (radius * 0.9 * math.cos(math.radians(t)), -0.1, radius * 0.9 * math.sin(math.radians(t)))], 0.035, m, 6) for t in range(0, 360, 45)]
    join("Wheel", parts, (0, 0, 0))


@model
def TrigonometryBeltWheel():
    """The big wheel of the shop window. Its middle is the origin and it is flat to the viewer. Turn the part Wheel about z."""
    belt_wheel(2.2, "E8C9A0")


@model
def TrigonometryBeltWheelSmall():
    """The small wheel of the shop window, half as wide as the big one. Turn the part Wheel about z."""
    belt_wheel(1.1, "BFD3E6")


# ---- exam-trig-double-in-terms: the dome of a planetarium, cut through the middle. The dome has a radius of 3.4 and its middle is the origin.
@model
def TrigonometryPlanetarium():
    """Room: a planetarium cut open. The floor is at z = 0, and the half circle of the dome lies around the origin. Everything stands behind y = 0.35."""
    sky, wall, steel, floor = mat("Flat", "D5DAF7"), mat("Matte", "E9E4D8"), mat("Paint", "475569"), mat("Matte", "B9A58C")
    def half(r, n=48):
        return [(r * math.cos(math.pi * i / n), r * math.sin(math.pi * i / n)) for i in range(n + 1)]
    join("Back", [box("wall", (160, 0.3, 90), (0, 3.4, 30), wall)])
    join("Sky", [side_profile("sky", half(3.42), 0.1, sky, at=(0, 2.2, 0), bevel=0.001)])
    join("Shell", [side_profile("shell", half(3.68) + half(3.46)[::-1], 1.9, steel, at=(0, 1.3, 0), bevel=0.02)])
    join("Floor", [box("floor", (160, 4, 0.6), (0, 2.3, -0.3), floor), box("front", (160, 0.1, 0.1), (0, 0.3, -0.05), mat("Matte", "8C7B66"))])
    stars = [ball("star", r, (x, 2.05, z), mat("Flat", "FFFFFF")) for x, z, r in ((-2.5, 1.5, 0.03), (-1.9, 2.4, 0.04), (-1.1, 1.9, 0.025), (-0.7, 2.9, 0.035), (0.1, 2.4, 0.03), (0.6, 3.0, 0.025), (1.0, 2.0, 0.03), (1.7, 2.6, 0.04), (2.3, 1.9, 0.03), (2.8, 1.1, 0.025), (-3.0, 0.7, 0.03))]
    stars += [ball("cross", 0.05, (x, 2.05, z), mat("Flat", "FFFFFF")) for x, z in ((-1.55, 1.75), (-1.35, 1.0), (-1.8, 1.4), (-1.15, 1.45))]
    join("Stars", stars)
    seats = []
    for x in (-2.75, -2.1, 2.1, 2.75):
        seats += [box("seat", (0.44, 0.4, 0.08), (x, 1.2, 0.2), mat("Matte", "9F4A54"), 0.03), box("back", (0.44, 0.08, 0.4), (x, 1.42, 0.38), mat("Matte", "9F4A54"), 0.03), box("foot", (0.08, 0.3, 0.18), (x, 1.2, 0.09), steel)]
    join("Seats", seats)


@model
def TrigonometryStarProjector():
    """The star projector of a planetarium. Its middle is the origin: two balls with holes for the light, low on the floor."""
    dark, light = mat("Paint", "64748B"), mat("Flat", "FDE68A")
    parts = [ball("ball", 0.2, (s * 0.17, 0.8, 0.26), dark) for s in (-1, 1)] + [tube("waist", 0.12, 0.3, (0, 0.8, 0.26), dark, axis="X", seg=16), tube("foot", 0.1, 0.24, (0, 0.8, 0.1), dark, seg=16), tube("base", 0.26, 0.05, (0, 0.8, 0.025), dark, seg=24)]
    parts += [ball("hole", 0.03, (s * 0.17 + 0.17 * math.cos(math.radians(t)), 0.68, 0.26 + 0.17 * math.sin(math.radians(t))), light) for s in (-1, 1) for t in range(20, 180, 40)]
    join("Projector", parts)


# ---- exam-trig-compound: a paper fan of a dancer in front of a stage curtain. The pin of the fan is the origin, and a rib is 3.4 long.
@model
def TrigonometryDanceStage():
    """Room: a stage with a pale curtain. The pin of the fan is the origin, and the floor of the stage is at z = -1.3. Everything stands behind y = 0.9."""
    cloth, fold, wood = mat("Matte", "EAD9D2"), mat("Matte", "DEC8BF"), mat("Matte", "B98B62")
    join("Curtain", [box("cloth", (120, 0.2, 60), (0, 3.4, 20), cloth)])
    join("Folds", [box("fold", (0.55, 0.06, 40), (x * 1.3, 3.29, 18.7), fold, 0.02) for x in range(-24, 25)])
    join("Floor", [box("floor", (120, 6, 0.4), (0, 2.6, -1.5), wood), box("edge", (120, 0.12, 0.5), (0, -0.4, -1.5), mat("Matte", "8A6343"))] + [box("joint", (0.03, 6, 0.004), (x * 1.1, 2.6, -1.297), mat("Matte", "9A7350")) for x in range(-30, 31)])
    join("Lamps", [tube("lamp", 0.16, 0.2, (x, 1.1, -1.2), mat("Paint", "475569"), seg=16, top=0.2) for x in (-5.4, -4.4, 4.4, 5.4)] + [tube("glass", 0.17, 0.02, (x, 1.1, -1.09), mat("Flat", "FDE68A"), seg=16) for x in (-5.4, -4.4, 4.4, 5.4)])


@model
def TrigonometryFanGrip():
    """The grip of a paper fan. The pin is the origin. Turn the part Grip about z: at 0 the fan opens along x, and the grip points the other way."""
    wood, gold = mat("Paint", "8A4B2A"), mat("Paint", "D9A441")
    join("Grip", [side_profile("grip", [(0.12, -0.05), (-0.15, -0.09), (-0.55, -0.08), (-0.62, 0), (-0.55, 0.08), (-0.15, 0.09), (0.12, 0.05)], 0.08, wood, at=(0, 0.1, 0), bevel=0.02), tube("pin", 0.09, 0.06, (0, 0.02, 0), gold, axis="Y", seg=20), pipe("cord", [(-0.6, 0.1, 0), (-0.75, 0.1, 0.03), (-0.9, 0.1, 0)], 0.02, mat("Paint", "C62828"), 6)], (0, 0, 0))


# ---- exam-trig-graph-shift: a light show in a dark school hall. The machine stands at the left, with its middle 3.9 above the floor.
@model
def TrigonometryLightHall():
    """Room: a school hall with the lights off. The floor of the stage is at z = 0. Everything stands behind y = 1.2."""
    wall, panel, wood, steel, black = mat("Matte", "3B4766"), mat("Matte", "44527A"), mat("Matte", "6E5A4B"), mat("Paint", "94A3B8"), mat("Paint", "1E293B")
    join("Back", [box("wall", (140, 0.3, 70), (0, 6, 25), wall)] + [box("panel", (3.2, 0.1, 60), (x * 6.4, 5.82, 25), panel, 0.02) for x in range(-9, 10)])
    join("Floor", [box("floor", (140, 7, 0.4), (0, 3.2, -0.2), wood), box("edge", (140, 0.1, 6), (0, -0.35, -3.0), mat("Matte", "4A3D34"))] + [box("joint", (0.03, 7, 0.004), (x * 1.4, 3.2, 0.003), mat("Matte", "5B4A3E")) for x in range(-34, 35)])
    truss = [pipe("rail", [(-40, 4.4 + dy, z), (40, 4.4 + dy, z)], 0.05, steel, 6) for dy, z in ((0, 9.2), (0, 8.7), (0.4, 8.95))]
    truss += [pipe("bar", [(x * 0.8, 4.4, 8.7), (x * 0.8 + 0.4, 4.4, 9.2), (x * 0.8 + 0.8, 4.4, 8.7)], 0.025, steel, 5) for x in range(-24, 24)]
    join("Truss", truss)
    lamps = []
    for i, x in enumerate((-11, -8, -5, -2, 1, 4, 7, 10)):
        lamps += [tube("lamp", 0.2, 0.55, (x, 4.3, 8.25), black, seg=16, top=0.13), tube("glass", 0.19, 0.03, (x, 4.3, 7.97), mat("Flat", ("F472B6", "38BDF8", "FACC15", "A78BFA")[i % 4]), seg=16)]
    join("Lamps", lamps)
    boxes = []
    for x in (-9.6, 9.6):
        boxes += [box("speaker", (1.5, 1.0, 1.9), (x, 3.0, z), black, 0.05) for z in (0.95, 2.9)] + [tube("cone", 0.5, 0.05, (x, 2.48, z), mat("Matte", "475569"), axis="Y", seg=24) for z in (0.75, 2.7)] + [tube("tweeter", 0.2, 0.05, (x, 2.48, z), mat("Matte", "64748B"), axis="Y", seg=16) for z in (1.55, 3.5)]
    join("Speakers", boxes)


@model
def TrigonometryLaser():
    """A laser on a turntable, seen from the front, with its screen. The pin of the laser is the origin, the screen is at x = 1, and the part Tube turns about it."""
    dark, green, white, steel = mat("Paint", "1E293B"), mat("Flat", "4ADE80"), mat("Flat", "F8FAFC"), mat("Paint", "94A3B8")
    join("Screen", [box("screen", (0.07, 0.5, 6.8), (1.06, 0.3, 0), white, 0.01), box("foot", (0.6, 0.9, 0.08), (1.1, 0.4, -3.85), steel, 0.02), box("post", (0.09, 0.1, 0.5), (1.1, 0.4, -3.6), steel)])
    join("Stand", [tube("table", 0.45, 0.08, (0, 0.34, 0), mat("Paint", "64748B"), axis="Y", seg=36), box("post", (0.14, 0.14, 3.8), (0, 0.55, -1.95), steel, 0.02), tube("base", 0.6, 0.08, (0, 0.55, -3.86), steel, seg=28)])
    join("Tube", [box("tube", (0.72, 0.2, 0.2), (0, 0.18, 0), dark, 0.04), tube("end", 0.06, 0.04, (0.37, 0.18, 0), green, axis="X", seg=14), tube("end", 0.06, 0.04, (-0.37, 0.18, 0), green, axis="X", seg=14), tube("pin", 0.05, 0.06, (0, 0.06, 0), mat("Paint", "FACC15"), axis="Y", seg=14)], (0, 0, 0))


@model
def TrigonometryLampWheel():
    """A wheel with a radius of 1 to its lamp, on the axle at the origin. Turn the part Wheel about z: at 0 the lamp is on the right."""
    rim, spoke = mat("Paint", "94A3B8"), mat("Paint", "CBD5E1")
    def ring(r):
        return [(r * math.cos(math.tau * i / 48), 0.22, r * math.sin(math.tau * i / 48)) for i in range(49)]
    parts = [pipe("rim", ring(1.0), 0.035, rim, 8), pipe("ring", ring(0.35), 0.02, rim, 6)] + [pipe("spoke", [(0, 0.22, 0), (math.cos(math.tau * i / 8), 0.22, math.sin(math.tau * i / 8))], 0.018, spoke, 6) for i in range(8)]
    parts += [tube("hub", 0.09, 0.14, (0, 0.2, 0), mat("Paint", "475569"), axis="Y", seg=20), ball("lamp", 0.1, (1, 0.16, 0), mat("Flat", "60A5FA"))]
    join("Wheel", parts, (0, 0, 0))


# ---- exam-trig-graphs-cross: a sewing machine, cut open. Its needle moves up and down at x = -6.35 and its thread lever at x = -4.3, around a height of 3.9.
@model
def TrigonometrySewingRoom():
    """Room: a light sewing room. The top of the table is at z = 0. Everything behind the table stands behind y = 3."""
    wall, wood, frame, white = mat("Matte", "E6EDE6"), mat("Matte", "B68B5E"), mat("Matte", "8A6343"), mat("Matte", "F8FAFC")
    join("Back", [box("wall", (140, 0.3, 70), (0, 8, 20), wall), box("band", (140, 0.1, 0.35), (0, 7.8, -0.6), mat("Matte", "9DB5A4"))])
    join("Table", [box("top", (140, 5.4, 0.4), (0, 2.2, -0.2), wood), box("edge", (140, 0.1, 6), (0, -0.55, -3.2), frame)] + [box("joint", (140, 0.03, 0.004), (0, y, 0.002), frame) for y in (0.9, 2.4, 3.9)])
    shelf = [box("shelf", (150, 1.2, 0.14), (0, 7.1, z), frame) for z in (5.9, 8.6)]
    cloths, colours = [], ("1E3A8A", "7F1D1D", "3B82F6", "78350F", "0F766E", "1D4ED8", "9F1239")
    for i in range(44):                                     # folded shweshwe cloths, each with a pale pattern on its edge
        x, c = i * 1.75 - 38, colours[(i * 5) % 7]
        for z0, n in ((5.97, 3 + i % 3), (8.67, 2 + i % 4)):
            for k in range(n):
                cloths += [box("cloth", (1.45, 0.9, 0.24), (x, 6.95, z0 + 0.13 + 0.26 * k), mat("Matte", colours[(i * 5 + k * 3) % 7]), 0.05), box("print", (1.3, 0.02, 0.05), (x, 6.49, z0 + 0.13 + 0.26 * k), white)]
    join("Shelf", shelf + cloths)
    things = [tube("spool", 0.2, 0.5, (x, 3.4, 0.27), mat("Matte", c), seg=16) for x, c in ((8.6, "DC2626"), (9.2, "F59E0B"), (9.8, "047857"))] + [tube("cap", 0.26, 0.06, (x, 3.4, z), frame, seg=16) for x in (8.6, 9.2, 9.8) for z in (0.03, 0.54)]
    join("Things", things)


@model
def TrigonometrySewingHead():
    """The body of a sewing machine from the front, cut open at x = -7.4 to -3.1, with its bed, its cloth and its spool. It stands on z = 0."""
    black, gold, plate, slot = mat("Paint", "1F2937"), mat("Paint", "D4A73C"), mat("Matte", "E5E7EB"), mat("Matte", "94A3B8")
    join("Body", [box("back", (4.3, 0.5, 6.9), (-5.25, 1.0, 3.5), black, 0.12), box("bed", (4.7, 1.5, 0.75), (-5.25, 0.45, 0.375), black, 0.08), box("line", (4.5, 0.02, 0.04), (-5.25, -0.31, 0.55), gold), box("line", (4.5, 0.02, 0.04), (-5.25, -0.31, 0.2), gold)])
    join("Plate", [box("plate", (3.9, 0.06, 5.7), (-5.25, 0.72, 3.95), plate, 0.02), box("slot", (0.2, 0.02, 5.3), (-6.35, 0.68, 3.95), slot), box("slot", (0.2, 0.02, 5.3), (-4.3, 0.68, 3.95), slot)])
    cloth = [box("cloth", (4.5, 1.1, 0.07), (-5.25, 0.25, 0.79), mat("Matte", "1D4ED8"), 0.02)] + [ball("dot", 0.045, (-7.3 + 0.32 * i, -0.3, 0.79), mat("Matte", "F8FAFC")) for i in range(14)]
    join("Cloth", cloth + [tube("pin", 0.05, 0.75, (-4.75, 0.9, 7.2), mat("Metal", "CBD5E1"), seg=10), tube("spool", 0.24, 0.5, (-4.75, 0.9, 7.25), mat("Matte", "F59E0B"), seg=18), tube("cap", 0.3, 0.06, (-4.75, 0.9, 7.0), WOOD, seg=18)])


@model
def TrigonometryHandWheel():
    """The hand wheel of a sewing machine, with the axle at the origin. Turn the part Wheel about z: at 0 its grip is at the top."""
    steel, grip = mat("Paint", "64748B"), mat("Paint", "DC9A2E")
    ring = [(0.52 * math.cos(math.tau * i / 40), 0.55, 0.52 * math.sin(math.tau * i / 40)) for i in range(41)]
    join("Wheel", [pipe("rim", ring, 0.06, steel, 8), tube("hub", 0.13, 0.16, (0, 0.55, 0), steel, axis="Y", seg=20)] + [pipe("spoke", [(0, 0.55, 0), (0.52 * math.sin(math.tau * i / 3), 0.55, 0.52 * math.cos(math.tau * i / 3))], 0.03, steel, 6) for i in range(3)] + [tube("grip", 0.1, 0.24, (0, 0.44, 0.52), grip, axis="Y", seg=16)], (0, 0, 0))


@model
def TrigonometryNeedle():
    """The needle holder of a sewing machine. The origin is the place whose height is measured; the bar goes up from it and the needle down."""
    steel, dark = mat("Paint", "94A3B8"), mat("Paint", "475569")
    join("Needle", [box("holder", (0.34, 0.3, 0.3), (0, 0.3, 0), dark, 0.04), tube("bar", 0.06, 0.9, (0, 0.3, 0.55), steel, seg=12), tube("needle", 0.028, 0.85, (0, 0.2, -0.5), steel, seg=8), tube("tip", 0.004, 0.16, (0, 0.2, -1.0), steel, seg=8, top=0.028)])


@model
def TrigonometryThreadLever():
    """The thread lever of a sewing machine. The origin is its eye, whose height is measured."""
    steel, dark = mat("Paint", "94A3B8"), mat("Paint", "475569")
    join("Lever", [box("slide", (0.32, 0.24, 0.36), (0.1, 0.5, 0), dark, 0.04), pipe("arm", [(0.1, 0.45, 0), (0.02, 0.2, 0), (-0.12, 0.12, 0)], 0.045, steel, 8)])


# ---- exam-trig-rule-proof: the painted gable of a house, straight in front. The bottom of the gable is z = 0 and the ground is at z = -2.4.
@model
def TrigonometryPaintedVillage():
    """Room: a village street on level ground at z = -2.4, with low painted walls and houses far behind the gable. Nothing stands in |x| < 7, y < 9."""
    earth, white, black = mat("Matte", "D9BE93"), mat("Matte", "FBF7EE"), mat("Matte", "3F3A36")
    join("Ground", [box("ground", (300, 160, 0.4), (0, 60, -2.6), earth), box("path", (300, 2.2, 0.02), (0, -2.6, -2.39), mat("Matte", "C9AB7C"))])
    parts = []
    for x, w, c in ((-19, 9, "2F7FA8"), (-8.5, 7, "C2552D"), (2, 9, "3F8F5B"), (13, 8, "D9A441"), (24, 9, "2F7FA8")):
        parts += [box("wall", (w, 0.4, 1.7), (x, 13, -1.55), white), box("cap", (w + 0.2, 0.6, 0.16), (x, 13, -0.66), black)]
        n = int(w / 1.5)
        for k in range(n):                                  # a row of stepped triangles on each wall
            at = x + (k - (n - 1) / 2) * 1.4
            parts += [box("step", (1.2 - 0.36 * j, 0.03, 0.3), (at, 12.78, -2.1 + 0.32 * j), mat("Matte", (c, "3F3A36", "F2C14E")[j])) for j in range(3)]
    join("Walls", parts)
    homes = []
    for x, y, c in ((-24, 24, "F1E3C6"), (-11, 28, "EBD3B0"), (6, 26, "F1E3C6"), (22, 25, "EBD3B0")):
        homes += [box("house", (6, 4, 2.6), (x, y, -1.1), mat("Matte", c)), side_profile("roof", [(-3.6, 0), (0, 2.4), (3.6, 0)], 4.8, mat("Matte", "9B7446"), at=(x, y, 0.2), bevel=0.02), box("door", (1, 0.06, 1.8), (x, y - 2.02, -1.5), mat("Matte", "7A4B2A"))]
    join("Houses", homes)
    trees = [ball("crown", r, (x, y, 0.3 + r * 0.4), mat("Matte", "7F9A5A")) for x, y, r in ((-15, 20, 1.7), (13.5, 21, 1.5), (30, 22, 2.0), (-31, 21, 1.8))]
    join("Trees", trees + [tube("trunk", 0.16, 2.6, (x, y, -1.1), mat("Matte", "7A5A3A"), seg=8) for x, y in ((-15, 20), (13.5, 21), (30, 22), (-31, 21))])
    join("Far", [side_profile("hill", [(-160, -4), (-110, 5), (-60, 9), (-15, 5), (30, 8), (80, 12), (120, 6), (160, -4)], 1, mat("Matte", "A9B58C"), at=(0, 100, 0), bevel=0.01)])


@model
def TrigonometryGableFront():
    """The door, the windows and the painted pattern on the wall below a gable. The wall is the plane y = 0 and the ground is z = 0. It is 6.4 wide."""
    black, white, wood = mat("Matte", "2B2A29"), mat("Matte", "FFFDF7"), mat("Paint", "2F7FA8")
    parts = [box("frame", (1.24, 0.05, 1.72), (0, -0.02, 0.86), black), box("door", (1.04, 0.08, 1.6), (0, -0.03, 0.8), wood, 0.02), ball("knob", 0.05, (0.38, -0.1, 0.8), mat("Paint", "F2C14E"))]
    for x in (-2.1, 2.1):
        parts += [box("frame", (1.3, 0.05, 0.96), (x, -0.02, 1.2), black), box("glass", (1.1, 0.07, 0.76), (x, -0.03, 1.2), mat("Paint", "CFE8F3")), box("bar", (0.06, 0.09, 0.76), (x, -0.04, 1.2), white), box("bar", (1.1, 0.09, 0.06), (x, -0.04, 1.2), white)]
    join("Openings", parts)
    band = []
    for k in range(8):
        x, c = -2.8 + 0.8 * k, ("C2552D", "3F8F5B", "F2C14E", "2F7FA8")[k % 4]
        band += [side_profile("edge", [(-0.38, 0), (0, 0.36), (0.38, 0)], 0.03, black, at=(x, -0.015, 1.86), bevel=0.002), side_profile("fill", [(-0.24, 0), (0, 0.23), (0.24, 0)], 0.08, mat("Matte", c), at=(x, -0.06, 1.9), bevel=0.002)]
    join("Pattern", band)


@model
def TrigonometryPlumbBob():
    """The weight of a plumb line. The string ends at the origin, and the point hangs 0.3 lower."""
    brass, steel = mat("Paint", "D4A017"), mat("Paint", "475569")
    join("Bob", [tube("cap", 0.05, 0.05, (0, 0, -0.025), steel, seg=16), tube("body", 0.1, 0.12, (0, 0, -0.11), brass, seg=24), tube("tip", 0.012, 0.14, (0, 0, -0.24), brass, seg=24, top=0.1)])


# ---- exam-trig-two-dimensions: a robot on the floor of a school hall, seen from above. The floor is z = 0.
@model
def TrigonometrySchoolHall():
    """Room: a hall with a light wooden floor at z = 0. Nothing stands within 9 units of the origin in x, or 7 in y, so that a plane fits there."""
    wood, joint, wall, dark = mat("Matte", "E9D3AE"), mat("Matte", "DFC69C"), mat("Matte", "F4EFE4"), mat("Matte", "8A6343")
    join("Floor", [box("floor", (60, 44, 0.3), (0, 0, -0.15), wood)] + [box("joint", (60, 0.03, 0.004), (0, y * 1.1, 0.001), joint) for y in range(-19, 20)])
    join("Walls", [box("wall", (60, 0.4, 8), (0, 22, 4), wall), box("wall", (0.4, 44, 8), (-30, 0, 4), wall), box("wall", (0.4, 44, 8), (30, 0, 4), wall), box("band", (60, 0.1, 1.2), (0, 21.75, 0.6), mat("Matte", "2F6DA8"))])
    seats = [box("bench", (3.6, 0.5, 0.12), (x, y, 0.5), mat("Paint", c), 0.04) for x, y, c in ((-6, 9.6, "2F6DA8"), (-1.5, 9.6, "D9A441"), (3, 9.6, "2F6DA8"), (7.5, 9.6, "3F8F5B"), (-4, -9.6, "3F8F5B"), (2, -9.6, "2F6DA8"))]
    seats += [box("leg", (0.12, 0.4, 0.46), (x + dx, y, 0.23), dark) for x, y in ((-6, 9.6), (-1.5, 9.6), (3, 9.6), (7.5, 9.6), (-4, -9.6), (2, -9.6)) for dx in (-1.5, 1.5)]
    seats += [box("mat", (2.4, 4.2, 0.2), (x, y, 0.1), mat("Matte", c), 0.05) for x, y, c in ((-13, 1, "7FA3C7"), (13.2, 3, "C77F7F"), (13.2, -4, "7FA3C7"))]
    join("Things", seats)


@model
def TrigonometryRobot():
    """A small robot that drives along the blender axis x. Its middle is the origin and it stands on z = 0. It is 0.8 long."""
    dark, body, screen = mat("Matte", "1F2937"), mat("Paint", "F2B705"), mat("Paint", "334155")
    parts = [box("body", (0.62, 0.4, 0.16), (0, 0, 0.2), body, 0.05), box("screen", (0.2, 0.26, 0.06), (-0.12, 0, 0.3), screen, 0.02), box("nose", (0.1, 0.3, 0.1), (0.34, 0, 0.18), mat("Paint", "C62828"), 0.03)]
    parts += [tube("wheel", 0.13, 0.1, (x, y, 0.13), dark, axis="Y", seg=20) for x in (-0.2, 0.2) for y in (-0.26, 0.26)] + [tube("eye", 0.04, 0.06, (0.16, y, 0.3), mat("Paint", "7DD3FC"), seg=12) for y in (-0.08, 0.08)]
    join("Robot", parts)


@model
def TrigonometryBeacon():
    """A small beacon on three legs. Its middle is the origin and it stands on z = 0."""
    dark, red = mat("Paint", "334155"), mat("Paint", "DC2626")
    join("Beacon", [pipe("leg", [(0, 0, 0.5), (0.3 * math.cos(math.tau * k / 3 + 0.5), 0.3 * math.sin(math.tau * k / 3 + 0.5), 0)], 0.03, dark, 6) for k in range(3)] + [tube("box", 0.17, 0.2, (0, 0, 0.56), mat("Paint", "F8FAFC"), seg=20), tube("lamp", 0.1, 0.12, (0, 0, 0.72), red, seg=20)])


# ---- exam-trig-tower-letters: a mast in a school park, seen from any side. 1 unit is 2 m, and the mast stands at the origin.
@model
def TrigonometrySchoolPark():
    """Room: level grass around a school, with trees, low hills and sky on all sides. The ground is at z = 0. Nothing high stands within 34 units of the origin."""
    rnd = random.Random(5)
    lawn, bark = mat("Matte", "B4CB92"), mat("Matte", "7A5A3A")
    join("Ground", [tube("ground", 96, 0.2, (0, 0, -0.11), lawn, seg=64)] + [tube("patch", r, 0.02, (d * math.cos(a), d * math.sin(a), -0.006), mat("Matte", "BDD29D"), seg=18) for d, a, r in ((13 + i % 4 * 12, i * math.tau / 24 + rnd.uniform(-0.05, 0.05), rnd.uniform(1.6, 3.4)) for i in range(24))])
    trees = []
    for i in range(38):
        d, a, k = rnd.uniform(40, 66), (i + rnd.uniform(-0.3, 0.3)) * math.tau / 38, rnd.uniform(0.9, 1.6)
        x, y = d * math.cos(a), d * math.sin(a)
        if y > 30 and abs(x) < 24:
            continue
        trees.append(tube("trunk", 0.16 * k, 2.0 * k, (x, y, k), bark, seg=6))
        for dx, dz, r in ((0, 2.6, 1.2), (0.8, 2.2, 0.8), (-0.7, 2.1, 0.9)):
            trees.append(from_bmesh("crown", lambda bm, r=r * k: bmesh.ops.create_uvsphere(bm, u_segments=9, v_segments=6, radius=r), mat("Matte", ("7D9E52", "8FAE5E", "6E8F49")[i % 3]), at=(x + dx * k, y, dz * k), smooth=True))
    join("Trees", trees)
    school = []
    for x, w, c in ((-13, 11, "F3E6CF"), (0, 12, "EBD9BC"), (13, 11, "F3E6CF")):
        school += [box("block", (w, 4, 3), (x, 48, 1.5), mat("Matte", c)), side_profile("roof", [(-w / 2 - 0.4, 0), (-w / 2 + 1.5, 1.3), (w / 2 - 1.5, 1.3), (w / 2 + 0.4, 0)], 4.8, mat("Matte", "A5523A"), at=(x, 48, 3), bevel=0.02)]
        n = int(w / 2)
        school += [box("glass", (1.1, 0.08, 1.1), (x + (k - (n - 1) / 2) * 1.9, 45.97, 1.7), mat("Matte", "6F93AB")) for k in range(n)]
    join("School", school)
    play = []
    for x, y, c in ((-35, 12, "2F6DA8"), (34, -14, "D9A441"), (-31, -24, "C2552D")):          # swings
        play += [pipe("frame", [(x - 1.8, y + s, 0), (x - 1.8, y, 2.4), (x + 1.8, y, 2.4), (x + 1.8, y + s, 0)], 0.07, mat("Paint", c), 6) for s in (-0.9, 0.9)]
        play += [pipe("rope", [(x + dx, y, 2.4), (x + dx, y, 0.6)], 0.02, DARK, 4) for dx in (-1.0, -0.5, 0.5, 1.0)] + [box("seat", (0.6, 0.25, 0.05), (x + dx, y, 0.6), WOOD) for dx in (-0.75, 0.75)]
    join("Swings", play)
    hills = [from_bmesh("hill", lambda bm, r=rnd.uniform(16, 26), k=rnd.uniform(0.14, 0.3): (bmesh.ops.create_uvsphere(bm, u_segments=20, v_segments=10, radius=r), bmesh.ops.scale(bm, vec=(1, 1, k), verts=bm.verts)), mat("Matte", ("9DB287", "A9BC93")[i % 2]), at=(84 * math.cos(i * math.tau / 18), 84 * math.sin(i * math.tau / 18), 0), smooth=True) for i in range(18)]
    join("Hills", hills)
    join("Sky", [lathe("sky", [(112, -2), (112, 60), (113, 60), (113, -2), (112, -2)], mat("Flat", "CDE6F5"), seg=48)])


@model
def TrigonometryMast():
    """A round steel mast at the origin. The part Mast is 1 unit high: stretch it. The part Head has its tip at the origin: move it to the top."""
    steel, orange = mat("Paint", "CBD5E1"), mat("Paint", "EA7317")
    join("Mast", [tube("pole", 0.075, 0.99, (0, 0, 0.495), steel, seg=18, top=0.055)], (0, 0, 0))
    join("Head", [tube("cap", 0.085, 0.16, (0, 0, -0.1), orange, seg=18), ball("knob", 0.05, (0, 0, -0.05), orange)], (0, 0, 0))
    join("Base", [tube("plate", 0.2, 0.05, (0, 0, 0.02), mat("Matte", "B9BEC5"), seg=24)] + [tube("bolt", 0.02, 0.06, (0.15 * math.cos(a), 0.15 * math.sin(a), 0.06), DARK, seg=8) for a in (0.4, 1.97, 3.54, 5.11)])


@model
def TrigonometryPeg():
    """A steel peg with a ring in the ground. The ring touches the origin."""
    orange, steel = mat("Paint", "EA7317"), mat("Paint", "64748B")
    join("Peg", [tube("plate", 0.13, 0.03, (0, 0, 0.012), steel, seg=16), tube("peg", 0.045, 0.1, (0, 0, 0.05), orange, seg=12)])


# ---- exam-trig-net-stage: a film screen in the same school park. 1 unit is 2 m.
@model
def TrigonometryFilmScreen():
    """A screen that stands in the plane y = 0. The parts Cloth, Left and Right are 1 unit high and the Cloth is 1 unit wide from x = 0: stretch them. Move Right and FootRight to the other side."""
    dark, white = mat("Paint", "334155"), mat("Matte", "F8FAFC")
    join("Cloth", [box("cloth", (1, 0.02, 1), (0.5, 0.03, 0.5), white)], (0, 0, 0))
    for name in ("Left", "Right"):
        join(name, [tube("post", 0.035, 1, (0, 0.06, 0.5), dark, seg=12)], (0, 0, 0))
    for name in ("FootLeft", "FootRight"):
        join(name, [box("foot", (0.1, 0.9, 0.05), (0, 0.3, 0.025), dark, 0.01)], (0, 0, 0))


@model
def TrigonometryProjector():
    """A film projector on a low box. The origin is on the ground in the middle of it, and the lens looks along the blender axis y."""
    dark, body = mat("Matte", "1F2937"), mat("Paint", "F8FAFC")
    join("Projector", [box("crate", (0.34, 0.3, 0.16), (0, 0, 0.08), mat("Matte", "C99C5F"), 0.015), box("body", (0.3, 0.24, 0.11), (0, 0, 0.215), body, 0.02), tube("lens", 0.045, 0.08, (0.06, 0.14, 0.22), dark, axis="Y", seg=16), box("slots", (0.12, 0.245, 0.04), (-0.07, 0, 0.215), dark, 0.005)])


@model
def TrigonometryCampChair():
    """A folding chair for a person who watches a film. It stands on the origin and looks along the blender axis y."""
    frame, cloth = mat("Paint", "64748B"), mat("Matte", "C2552D")
    join("Chair", [box("seat", (0.28, 0.26, 0.025), (0, 0, 0.24), cloth, 0.008), box("back", (0.28, 0.025, 0.24), (0, -0.14, 0.42), cloth, 0.008)] + [pipe("leg", [(s * 0.14, -0.14, 0.54), (s * 0.14, -0.14, 0.0)], 0.013, frame, 6) for s in (-1, 1)] + [pipe("leg", [(s * 0.14, 0.13, 0.24), (s * 0.14, 0.13, 0.0)], 0.013, frame, 6) for s in (-1, 1)])


# ---- exam-trig-conditions: moving artworks in an art centre. The balls slide on rails in the plane y = 0; the floor is at z = 0.
@model
def TrigonometryArtRoom():
    """Room: a bright art centre with a wooden floor. Everything stands behind y = 3."""
    wall, wood, joint, frame = mat("Matte", "E9EDF2"), mat("Matte", "BFA27C"), mat("Matte", "A88B66"), mat("Matte", "4B5563")
    join("Back", [box("wall", (160, 0.3, 80), (0, 7, 30), wall), box("skirt", (160, 0.1, 0.35), (0, 6.8, 0.17), mat("Matte", "CBD2DB"))])
    join("Floor", [box("floor", (160, 9, 0.4), (0, 3.2, -0.2), wood), box("edge", (160, 0.1, 7), (0, -1.35, -3.5), mat("Matte", "8C7150"))] + [box("joint", (160, 0.02, 0.004), (0, y, 0.002), joint) for y in (0.6, 2.2, 3.8, 5.4)])
    parts = []
    for i, (x, w, h) in enumerate(((-24, 3.4, 4.2), (-18, 4.4, 3.0), (-12.2, 3.0, 4.0), (12.4, 3.2, 4.2), (18, 4.2, 3.0), (24, 3.2, 4.0))):
        colours = (("C2552D", "F2B705", "1E3A8A"), ("0F766E", "FDE68A", "7F1D1D"), ("1D4ED8", "F97316", "F8FAFC"))[i % 3]
        parts += [box("frame", (w + 0.25, 0.12, h + 0.25), (x, 6.78, 5.2), frame, 0.03), box("canvas", (w, 0.04, h), (x, 6.7, 5.2), mat("Matte", colours[2]))]
        parts += [box("stripe", (w, 0.02, h * 0.16), (x, 6.67, 5.2 + h * (0.3 - 0.3 * k)), mat("Matte", colours[k % 2])) for k in range(3)]
    join("Paintings", parts)


@model
def TrigonometryArtRail():
    """A thin rail with a foot. It stands on the origin and is 7.3 high. A ball slides on it."""
    steel = mat("Paint", "94A3B8")
    join("Rail", [tube("rail", 0.045, 7.2, (0, 0.24, 3.7), steel, seg=12), tube("foot", 0.45, 0.1, (0, 0.24, 0.05), mat("Paint", "475569"), seg=28), tube("cap", 0.09, 0.08, (0, 0.24, 7.32), mat("Paint", "475569"), seg=14)])


@model
def TrigonometryArtBall():
    """A ball that slides on a rail. Its middle is just behind the origin. Colour the part Ball."""
    join("Ball", [ball("ball", 0.2, (0, 0.24, 0), mat("Paint", "F8FAFC"))])


@model
def TrigonometryArtMotor():
    """The motor box of the artworks. The middle of its dial is the origin and the dial has a radius of 0.62. Turn the part Dial about z: its hand points right at 0."""
    dark, white, red = mat("Paint", "334155"), mat("Paint", "F8FAFC"), mat("Paint", "7C3AED")
    join("Box", [box("box", (1.6, 0.6, 1.6), (0, 0.55, 0), dark, 0.08), box("post", (0.7, 0.4, 1.5), (0, 0.6, -1.4), dark, 0.03)])
    join("Dial", [tube("dial", 0.62, 0.06, (0, 0.2, 0), white, axis="Y", seg=48), box("hand", (0.56, 0.03, 0.07), (0.28, 0.15, 0), red), tube("pin", 0.08, 0.08, (0, 0.14, 0), dark, axis="Y", seg=16)] + [tube("mark", 0.035, 0.02, (0.52 * math.cos(math.radians(t)), 0.16, 0.52 * math.sin(math.radians(t))), dark, axis="Y", seg=10) for t in (90, 180, 270)], (0, 0, 0))


@model
def TrigonometryArtLight():
    """A light bar that shines from both ends, red at the end x > 0 and blue at the other end. Turn the part Bar about z. The stand reaches 3.9 down to the floor."""
    dark, steel = mat("Paint", "1E293B"), mat("Paint", "94A3B8")
    join("Stand", [box("post", (0.14, 0.14, 3.8), (0, 0.55, -1.95), steel, 0.02), tube("base", 0.5, 0.08, (0, 0.55, -3.86), steel, seg=28)])
    join("Bar", [box("bar", (0.9, 0.2, 0.2), (0, 0.24, 0), dark, 0.04), tube("end", 0.09, 0.1, (0.48, 0.24, 0), mat("Flat", "F87171"), axis="X", seg=16), tube("end", 0.09, 0.1, (-0.48, 0.24, 0), mat("Flat", "60A5FA"), axis="X", seg=16), tube("pin", 0.06, 0.06, (0, 0.12, 0), mat("Paint", "FACC15"), axis="Y", seg=14)], (0, 0, 0))


@model
def TrigonometryArtWall():
    """A tall grey board that stands on edge, so that we see it as a strip. Its middle line is x = 0 and it is 7.2 high from the floor."""
    join("Wall", [box("board", (0.16, 1.2, 7.1), (0, 1.1, 3.65), mat("Paint", "64748B"), 0.01), box("edge", (0.16, 0.06, 7.1), (0, 0.47, 3.65), mat("Matte", "64748B")), box("foot", (0.9, 1.0, 0.1), (0, 1.1, 0.05), mat("Paint", "475569"), 0.02)])


# ---- exam-trig-exact-values: the ladder of a fire engine. It turns in the plane y = 0 about a point 2 above the ground, and is 4.4 long.
@model
def TrigonometryFireYard():
    """Room: the yard of a fire station. The ground is at z = 0. Everything stands behind y = 7, and is pale, so that lines in front of it are easy to see."""
    wall, door, frame, roof = mat("Matte", "EFE6D8"), mat("Paint", "D9857B"), mat("Matte", "CFC6B8"), mat("Paint", "A9B4C0")
    join("Ground", [box("yard", (240, 60, 0.4), (0, 24, -0.2), mat("Matte", "C9C7C1")), box("edge", (240, 0.1, 6), (0, -6, -3.2), mat("Matte", "A5A29B"))] + [box("line", (0.12, 7, 0.01), (x, 3.2, 0.004), mat("Matte", "F3EFE4")) for x in range(-28, 29, 7)])
    parts = [box("hall", (17, 5, 4.4), (-13, 13, 2.2), wall, 0.03), box("roof", (17.6, 5.6, 0.3), (-13, 13, 4.5), roof, 0.03), box("office", (9, 5, 3), (0.4, 13, 1.5), wall, 0.03), box("roof", (9.4, 5.6, 0.25), (0.6, 13, 3.1), roof, 0.03)]
    for x in (-18.8, -13, -7.2):
        parts += [box("frame", (4.4, 0.1, 3.5), (x, 10.46, 1.75), frame), box("door", (4.0, 0.08, 3.2), (x, 10.38, 1.6), door, 0.02)] + [box("slat", (4.0, 0.03, 0.05), (x, 10.32, 0.6 + 0.65 * k), frame) for k in range(4)]
    parts += [box("window", (1.5, 0.08, 1.0), (x, 10.46, 1.8), mat("Paint", "A8CBE0"), 0.02) for x in (-1.6, 0.8, 3.2)]
    join("Station", parts)
    tower = [box("tower", (3.2, 3.2, 9), (12, 14, 4.5), wall, 0.03), box("cap", (3.6, 3.6, 0.3), (12, 14, 9.1), roof, 0.03)] + [box("window", (1.2, 0.08, 1.2), (12, 12.37, 1.8 + 2.5 * k), mat("Matte", "9AA3AD"), 0.02) for k in range(3)]
    join("Tower", tower)
    join("Far", [side_profile("hill", [(-120, -1), (-85, 5), (-45, 8), (-10, 5), (25, 9), (60, 6), (90, 8), (120, -1)], 1, mat("Matte", "A9BCA0"), at=(0, 70, 0), bevel=0.01), box("sky", (500, 0.1, 220), (0, 76, 40), mat("Flat", "D3E8F6"))])
    join("Trees", [ball("tree", r, (x, 18, 1.6 + r * 0.5), mat("Matte", "8FAE7C")) for x, r in ((19, 1.6), (23, 2.0), (-26, 1.9), (-31, 1.6))] + [tube("trunk", 0.16, 2.0, (x, 18, 1.0), mat("Matte", "8C7355"), seg=8) for x in (19, 23, -26, -31)])


@model
def TrigonometryFireEngine():
    """A fire engine that stands behind the plane y = 0. The part Ladder turns about z of the lab at (0, 0, 2) above the ground: at 0 it lies along x and is 4.4 long."""
    red, white, dark, steel, glass = mat("Paint", "C62828"), mat("Paint", "F8FAFC"), mat("Paint", "27303B"), mat("Paint", "CBD5E1"), mat("Paint", "8FB8D0")
    y = 0.95
    body = [box("body", (3.3, 1.25, 1.0), (-1.05, y, 1.0), red, 0.05), box("band", (3.32, 1.27, 0.16), (-1.05, y, 0.78), white), box("floor", (5.0, 1.1, 0.16), (-1.85, y, 0.44), dark), box("deck", (3.2, 1.2, 0.06), (-1.05, y, 1.52), steel, 0.01)]
    body += [box("locker", (0.72, 0.03, 0.56), (-2.2 + 0.82 * k, y - 0.64, 1.18), steel, 0.02) for k in range(4)]
    body += [side_profile("cab", [(-4.35, 0.5), (-4.35, 1.15), (-4.05, 1.95), (-2.85, 1.95), (-2.85, 0.5)], 1.25, red, at=(0, y, 0), bevel=0.05), side_profile("glass", [(-4.14, 1.2), (-3.92, 1.8), (-3.45, 1.8), (-3.45, 1.2)], 0.03, glass, at=(0, y - 0.64, 0), bevel=0.005), box("glass", (0.42, 0.03, 0.6), (-3.14, y - 0.64, 1.5), glass, 0.02), box("light", (0.5, 0.9, 0.12), (-3.4, y, 2.02), mat("Flat", "3B82F6"), 0.03)]
    join("Body", body)
    join("Wheels", [tube("wheel", 0.42, 0.24, (x, y - 0.55, 0.42), dark, axis="Y", seg=28) for x in (-3.6, -1.1, -0.1)] + [tube("hub", 0.2, 0.03, (x, y - 0.68, 0.42), steel, axis="Y", seg=20) for x in (-3.6, -1.1, -0.1)] + [box("leg", (0.16, 0.16, 0.5), (0.45, y - 0.62, 0.25), steel, 0.01), box("foot", (0.4, 0.4, 0.05), (0.45, y - 0.62, 0.025), dark, 0.01)])
    join("Turntable", [tube("table", 0.5, 0.12, (0, y, 1.61), dark, seg=28), box("arm", (0.3, 0.16, 0.5), (0, 0.42, 1.85), dark, 0.03), tube("pin", 0.09, 0.3, (0, 0.3, 2), steel, axis="Y", seg=16), box("block", (0.3, 0.7, 0.2), (0, 0.7, 1.72), dark, 0.02)])
    ladder = [box("rail", (4.36, 0.05, 0.045), (2.2, 0.22, 2 + s * 0.1), steel) for s in (-1, 1)]
    ladder += [pipe("bar", [(0.1 + 0.36 * k, 0.22, 2 + (0.1 if k % 2 else -0.1)), (0.46 + 0.36 * k, 0.22, 2 + (-0.1 if k % 2 else 0.1))], 0.014, steel, 5) for k in range(11)] + [box("end", (0.06, 0.4, 0.26), (4.37, 0.34, 2), red, 0.01)]
    join("Ladder", ladder, (0, 0, 2))
