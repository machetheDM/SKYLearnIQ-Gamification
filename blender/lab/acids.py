"""Models for the acids experiments. The mine scene (MineSite, TreatmentTank, LimeSilo, PhBoard, RiverBed, Fish) uses 1 unit = 1 m."""
from .kit import *  # noqa: F403

PLASTIC, PALE, CARBON = mat("Matte", "EEF2F5"), mat("Matte", "B9D7EA"), mat("Matte", "2B2D31")
CRYSTAL, CONCRETE = mat("Paint", "FBFDFF"), mat("Matte", "B4B2AB")
SCALE = [(0.95, 50), (4.75, 0)]             # height and reading at the two ends of the burette scale


def volume(inner, top):
    """The volume in cm³ up to a height, worked out like Kit/Model.cs."""
    v = 0
    for (r0, z0), (r1, z1) in zip(inner, inner[1:]):
        if top <= z0 or z1 <= z0:
            continue
        z = min(top, z1)
        r = r0 + (r1 - r0) * (z - z0) / (z1 - z0)
        v += math.pi / 3 * (z - z0) * (r0 * r0 + r0 * r + r * r) * 1000
    return v


def flat_text(text, size):
    """Letters with no thickness, as corner points and faces in (x, z)."""
    from shapes import FONT, bpy
    c = bpy.data.curves.new("t", "FONT")
    c.body, c.font, c.size, c.resolution_u, c.align_x, c.align_y = text, FONT, size, 1, "CENTER", "CENTER"
    o = bpy.data.objects.new("t", c)
    bpy.context.scene.collection.objects.link(o)
    bpy.context.view_layer.update()
    me = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    bpy.data.objects.remove(o)
    return [(v.co.x, v.co.y) for v in me.vertices], [list(p.vertices) for p in me.polygons]


def flat_letters(name, text, size, at, m):
    """Painted letters. They use far fewer triangles than lettering()."""
    points, faces = flat_text(text, size)

    def build(bm):
        v = [bm.verts.new((x, 0, z)) for x, z in points]
        for f in faces:
            bm.faces.new([v[i] for i in f])
    return from_bmesh(name, build, m, at=at)


def lump(name, radius, at, m, stretch=(1, 1, 1)):
    """A rough ball with few triangles, for leaves and stones"""
    return from_bmesh(name, lambda bm: bmesh.ops.create_icosphere(bm, subdivisions=1, radius=radius, matrix=Matrix.Diagonal((*stretch, 1))), m, at=at)


@model
def FineBurette():
    """50 cm³ with 0,1 cm³ divisions and numbers, for reading close up. Its tip is at the origin."""
    r = 0.0647                              # so that 50 cm³ fills the scale exactly
    glassware("Glass", [(0.001, 0.62), (0.03, 0.66), (r, 0.78), (r, 4.95)], wall=0.01, rim=0.014, seg=24)
    out = r + 0.0112

    def marks(bm):
        def at(deg, z):
            a = math.radians(deg)
            return bm.verts.new((out * math.sin(a), -out * math.cos(a), z))
        for i in range(501):
            z = 4.75 - 3.8 * i / 500
            kind = 2 if i % 10 == 0 else 1 if i % 5 == 0 else 0
            end, steps, half = ((-22, 1, 0.0006), (-12, 1, 0.0007), (8, 2, 0.0011))[kind]
            a = [(at(-42 + (end + 42) * k / steps, z - half), at(-42 + (end + 42) * k / steps, z + half)) for k in range(steps + 1)]
            for (p, q), (s, t) in zip(a, a[1:]):
                bm.faces.new((p, s, t, q))
        for n in range(51):
            points, faces = flat_text(str(n), 0.05)
            v = [at(math.degrees((x + 0.047) / out), y + 4.75 - 3.8 * n / 50) for x, y in points]
            for f in faces:
                bm.faces.new([v[i] for i in f])
    # shapes.build() turns loose faces to a side it guesses, except on parts whose names start with Wall.
    from_bmesh("WallMarks", marks, mat("Flat", "10203A"))
    lathe("Jet", [(0.012, 0), (0.026, 0.1), (0.03, 0.45), (0.03, 0.62), (0.018, 0.62), (0.012, 0.1), (0.008, 0)], CLEAR, seg=14)
    join("Valve", [tube("body", 0.055, 0.2, (0, 0, 0.5), IVORY, "Y", 14)])
    join("Tap", [box("handle", (0.34, 0.05, 0.07), (0, -0.14, 0.5), BLUE, 0.02), tube("axle", 0.035, 0.12, (0, -0.1, 0.5), BLUE, "Y", 12)], (0, 0, 0.5))
    anchor("Zero", 0, -0.07, 4.75)
    anchor("Fifty", 0, -0.07, 0.95)
    anchor("Tip", 0, 0, 0)
    anchor("Mouth", 0, 0, 4.98)


@model
def MeasuringFlask():
    """250 cm³ volumetric flask. The mark is exactly where it holds 250 cm³."""
    neck, low, mark = 0.066, 0.05, 1.32

    def shape(big):
        c = low + 0.86 * big
        ring = [(0.001, low), (0.5 * big, low + 0.004)]
        ring += [(big * math.cos(a), c + big * math.sin(a)) for a in (math.radians(-57 + 11.4 * i) for i in range(12))]
        z = c + big * math.sin(math.radians(68.4))
        return ring + [(0.105, z + 0.045), (0.079, z + 0.1), (neck, z + 0.17)]
    a, b = 0.3, 0.45                        # the size of bulb that makes it hold 250 cm³ at the mark
    for _ in range(50):
        big = (a + b) / 2
        a, b = (big, b) if volume(shape(big) + [(neck, 3)], mark) < 250 else (a, big)
    ring, lo = shape(big), mark
    ring.append((neck, lo + 0.42))
    glassware("Glass", ring, wall=0.016, rim=0.014)
    lathe("Mark", [(neck + 0.0175, lo - 0.002), (neck + 0.0175, lo + 0.002)], RED)
    top = lo + 0.42
    lathe("Stopper", [(0, top - 0.04), (neck - 0.004, top - 0.04), (neck, top + 0.03), (0.12, top + 0.05), (0.12, top + 0.11), (0, top + 0.12)], BLUE)
    anchor("Mark", 0, 0, lo)
    anchor("Mouth", 0, 0, top + 0.03)
    anchor("Label", 0, -0.42, 0.4)


@model
def Funnel():
    """Its stem hangs below the origin, so put it at a vessel's Mouth."""
    lathe("Glass", [(0.03, -0.42), (0.036, 0.0), (0.05, 0.05), (0.34, 0.36), (0.36, 0.36), (0.36, 0.375), (0.335, 0.375), (0.04, 0.06), (0.024, 0.0), (0.02, -0.42)], CLEAR)
    anchor("Mouth", 0, 0, 0.36)


@model
def WashBottle():
    """Plastic squeeze bottle of distilled water. Water comes from Tip, which points to the left."""
    lathe("Body", [(0, 0), (0.29, 0), (0.31, 0.03), (0.31, 0.85), (0.2, 1.02), (0.15, 1.06), (0.15, 1.12), (0, 1.12)], mat("Paint", "E6F0F7"))
    lathe("Cap", [(0, 1.1), (0.17, 1.1), (0.17, 1.26), (0.06, 1.3), (0, 1.3)], BLUE)
    pipe("Tube", bend([(0, 0, 1.28), (0, 0, 1.62), (-0.46, 0, 1.62), (-0.56, 0, 1.34)], 0.1), 0.026, PALE, 10)
    lathe("Band", [(0.313, 0.3), (0.313, 0.66)], mat("Matte", "DCEBFA"))
    anchor("Tip", -0.56, 0, 1.34)
    anchor("Label", 0, -0.33, 0.48)


@model
def WeighBoat():
    """Plastic weighing boat. Put a CrystalPile at Middle."""
    def tray(bm):
        rows = []
        for half, z in ((0.0, 0.015), (0.2, 0.015), (0.33, 0.12), (0.35, 0.12), (0.21, 0.0), (0.0, 0.0)):
            if half == 0:
                rows.append([bm.verts.new((0, 0, z))] * 16)
                continue
            ring = []
            for i in range(16):
                a = math.tau * (i + 0.5) / 16
                k = 1 / max(abs(math.cos(a)), abs(math.sin(a))) * 0.6 + 0.45
                ring.append(bm.verts.new((half * k * math.cos(a), half * k * math.sin(a), z)))
            rows.append(ring)
        for a, b in zip(rows, rows[1:]):
            for i in range(16):
                j = (i + 1) % 16
                bm.faces.new(list(dict.fromkeys((a[i], a[j], b[j], b[i]))))
    from_bmesh("Boat", tray, mat("Matte", "7FB2D9"))
    anchor("Middle", 0, 0, 0.016)


@model
def CrystalPile():
    """A heap of white crystals. Scale the part Crystals; about 5 g at full size."""
    import random as rnd
    rnd.seed(4)

    def heap(bm):
        for _ in range(110):
            a, d = rnd.random() * math.tau, 0.19 * math.sqrt(rnd.random())
            z = (0.11 * (1 - (d / 0.2) ** 1.4)) * rnd.random() ** 0.4 + 0.008
            s = 0.012 + rnd.random() * 0.014
            m = Matrix.Translation((d * math.cos(a), d * math.sin(a), z)) @ Matrix.Rotation(rnd.random() * 3, 4, "Z") @ Matrix.Rotation(rnd.random() * 3, 4, "X") @ Matrix.Diagonal((s, s * 0.7, s * 1.5, 1))
            bmesh.ops.create_cube(bm, size=1, matrix=m)
        bmesh.ops.create_cone(bm, cap_ends=True, segments=16, radius1=0.17, radius2=0.03, depth=0.09, matrix=Matrix.Translation((0, 0, 0.045)))
    from_bmesh("Crystals", heap, CRYSTAL)


@model
def ChemicalTub():
    """Wide plastic jar of a solid, open, with its lid beside it"""
    lathe("Jar", [(0, 0), (0.4, 0), (0.42, 0.03), (0.42, 0.82), (0.36, 0.86), (0.36, 0.94), (0.33, 0.94), (0.33, 0.7), (0, 0.7)], PLASTIC)
    lathe("Solid", [(0.325, 0.74), (0.2, 0.79), (0, 0.8)], CRYSTAL)
    lathe("Lid", [(0, 0), (0.4, 0), (0.4, 0.13), (0, 0.14)], BLUE, at=(0.86, 0.1, 0))

    def label(bm):
        a = [bm.verts.new((0.424 * math.sin(t), -0.424 * math.cos(t), z)) for z in (0.14, 0.74) for t in [math.radians(d) for d in range(-75, 76, 15)]]
        n = len(a) // 2
        for i in range(n - 1):
            bm.faces.new((a[i], a[i + 1], a[n + i + 1], a[n + i]))
    from_bmesh("Label", label, mat("Matte", "FFF7D6"))
    anchor("Label", 0, -0.44, 0.44)
    anchor("Mouth", 0, 0, 0.8)


@model
def Spatula():
    """Its scoop is at the origin and the handle points up to the right. Show the part Load when it carries crystals."""
    steel = [pipe("handle", [(0.03, 0, 0.02), (0.6, 0, 0.62), (1.05, 0, 1.12)], 0.02, STEEL, 8)]
    scoop = lathe("scoop", [(0, 0), (0.06, 0.01), (0.085, 0.035), (0.075, 0.035), (0.05, 0.018), (0, 0.012)], STEEL, seg=16)
    join("Steel", steel + [scoop])
    lathe("Load", [(0.07, 0.03), (0.04, 0.065), (0, 0.08)], CRYSTAL, seg=9, smooth=False)


@model
def GlassRod():
    """Stirring rod. Its lower end is at the origin."""
    lathe("Rod", [(0, -0.02), (0.022, 0), (0.026, 0.03), (0.026, 1.95), (0, 1.98)], mat("Glass", "9CC6DC"), seg=12)


@model
def DropPipette():
    """Glass dropper with a rubber bulb. Its tip is at the origin."""
    lathe("Glass", [(0.008, 0), (0.018, 0.14), (0.042, 0.24), (0.042, 0.68), (0.034, 0.68), (0.034, 0.24), (0.008, 0.14)], CLEAR, seg=14)
    lathe("Contents", [(0, 0.04), (0.01, 0.1), (0.032, 0.25), (0.032, 0.42), (0, 0.42)], mat("Matte", "F1F5F9"), seg=12)
    lathe("Bulb", [(0, 0.64), (0.055, 0.64), (0.07, 0.8), (0.066, 0.98), (0.03, 1.08), (0, 1.09)], mat("Matte", "7C2D12"), seg=16)
    anchor("Tip", 0, 0, 0)


@model
def VinegarBottle():
    """Shop bottle. Recolour the parts Band and Cap for each brand."""
    glassware("Glass", [(0.001, 0.03), (0.29, 0.035), (0.32, 0.08), (0.32, 1.25), (0.28, 1.4), (0.13, 1.68), (0.11, 1.76), (0.11, 2.0)], wall=0.014, rim=0.01)
    lathe("Cap", [(0, 1.96), (0.145, 1.96), (0.145, 2.16), (0.13, 2.18), (0, 2.18)], RED)

    def label(z0, z1, r):
        def build(bm):
            a = [bm.verts.new((r * math.sin(t), -r * math.cos(t), z)) for z in (z0, z1) for t in [math.radians(d) for d in range(-90, 91, 12)]]
            n = len(a) // 2
            for i in range(n - 1):
                bm.faces.new((a[i], a[i + 1], a[n + i + 1], a[n + i]))
        return build
    from_bmesh("Label", label(0.3, 1.15, 0.337), WHITE)
    from_bmesh("Band", label(0.86, 1.15, 0.339), RED)
    anchor("Mouth", 0, 0, 2.02)
    anchor("Name", 0, -0.35, 1.0)
    anchor("Label", 0, -0.35, 0.58)


@model
def PhMeter():
    """Bench pH meter. Write on the Display. The probe's cable starts at Socket."""
    side = [(-0.55, 0.0), (0.55, 0.0), (0.55, 0.5), (0.3, 0.56), (-0.55, 0.16)]
    body = side_profile("body", side, 1.3, mat("Paint", "E5E9EE"), bevel=0.03)
    body.data.transform(Matrix.Rotation(math.pi / 2, 4, "Z"))
    face = [(-0.5, 0.21), (0.24, 0.561)]
    slope = math.atan2(face[1][1] - face[0][1], face[1][0] - face[0][0])

    def tilt(o, y):
        o.data.transform(Matrix.Rotation(slope, 4, "X"))
        o.location = (o.location.x, y, face[0][1] + (y - face[0][0]) * math.tan(slope) - 0.018)
        return o
    parts = [tilt(box("lcd", (0.86, 0.36, 0.02), (-0.12, 0, 0), mat("Matte", "C7D3C0")), 0.02)]
    parts += [tilt(box("key", (0.15, 0.12, 0.03), (-0.45 + i * 0.22, 0, 0), BLUE if i else GREEN, 0.01), -0.34) for i in range(4)]
    join("Case", [body, *parts, tube("socket", 0.05, 0.1, (0.45, 0.45, 0.56), DARK, seg=12)])
    anchor("Socket", 0.45, 0.45, 0.62)
    # A sign always stands upright, so it goes just in front of the sloping window.
    anchor("Display", -0.12, -0.26, 0.505)


@model
def PhProbe():
    """Glass electrode. Its bulb is at the origin and its cable leaves from Cable."""
    ball("Bulb", 0.042, (0, 0, 0.03), mat("Glass", "9CC6DC"))
    join("Shaft", [tube("shaft", 0.055, 0.95, (0, 0, 0.54), mat("Matte", "31445A"), seg=16), tube("cap", 0.075, 0.3, (0, 0, 1.12), DARK, seg=16), tube("ring", 0.077, 0.04, (0, 0, 1.0), BLUE, seg=16), tube("neck", 0.03, 0.12, (0, 0, 1.31), DARK, seg=10)])
    anchor("Cable", 0, 0, 1.37)


@model
def Stirrer():
    """Magnetic stirrer. Stand a beaker at Plate, and spin the part Flea about y inside it."""
    join("Body", [box("body", (1.15, 1.25, 0.34), (0, -0.04, 0.2), mat("Paint", "D7DEE6"), 0.05), tube("plate", 0.48, 0.05, (0, 0, 0.39), WHITE, seg=36), tube("knob", 0.09, 0.06, (0.3, -0.69, 0.2), DARK, "Y", 20), tube("light", 0.025, 0.02, (-0.3, -0.67, 0.2), GREEN, "Y", 10), *[box("foot", (0.2, 0.9, 0.05), (s * 0.4, 0, 0.02), RUBBER) for s in (-1, 1)]])
    flea = tube("flea", 0.035, 0.26, (0, 0, 0), WHITE, seg=12)
    flea.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    join("Flea", [flea], (0, 0, 0))
    bpy_o = flea
    bpy_o.location = (0, 0, 0.5)
    anchor("Plate", 0, 0, 0.415)


@model
def ElectrodePair():
    """Two carbon rods in a holder that rests on a Beaker's rim. The origin is the rim's height."""
    rods = [tube("rod", 0.045, 0.85, (x, 0, -0.35), CARBON, seg=14) for x in (-0.16, 0.16)]
    join("Rods", rods)
    join("Holder", [box("bar", (0.92, 0.2, 0.08), (0, 0, 0.05), WOOD, 0.01), *terminal(-0.16, 0, 0.08, RED, "A"), *terminal(0.16, 0, 0.08, BLACK, "B")])


@model
def SideBung():
    """Rubber bung with a bent glass tube, for the Flask's Mouth. Gas leaves from End, on the right."""
    lathe("Bung", [(0, -0.12), (0.13, -0.12), (0.165, 0.1), (0, 0.1)], RUBBER, seg=20)
    pipe("Tube", bend([(0, 0, -0.16), (0, 0, 0.42), (0.42, 0, 0.42)], 0.14), 0.028, mat("Glass", "9CC6DC"), 10)
    anchor("End", 0.42, 0, 0.42)


@model
def MagnesiumCoil():
    """A piece of magnesium ribbon rolled into a loose coil"""
    def ribbon(bm):
        rows = []
        for i in range(46):
            t = i / 45
            a, r = t * math.tau * 2.3, 0.05 + 0.055 * t
            rows.append([bm.verts.new((r * math.cos(a), r * math.sin(a) * 0.9, z)) for z in (-0.028, 0.028)])
        for a, b in zip(rows, rows[1:]):
            bm.faces.new((a[0], b[0], b[1], a[1]))
    from_bmesh("Ribbon", ribbon, mat("Metal", "D5DAE0"))


@model
def AcidLens():
    """A big magnifying glass that shows particles. Its middle is at the origin and it faces the viewer."""
    def turn(o):
        o.data.transform(Matrix.Rotation(math.pi / 2, 4, "X"))
        return o
    turn(lathe("Back", [(0, -0.12), (1.0, -0.12), (1.0, -0.1), (0, -0.1)], mat("Flat", "E3F1FA"), seg=48))
    join("Rim", [turn(lathe("rim", [(0.99, -0.13), (1.09, -0.13), (1.11, 0.0), (1.09, 0.13), (0.99, 0.13), (0.99, -0.13)], mat("Metal", "8793A1"), seg=48))])
    handle = tube("handle", 0.09, 1.0, (0, 0, -1.6), mat("Paint", "1F2937"), seg=16)
    join("Handle", [handle], (0, 0, 0))


CHART = ["C4122F", "DD2E2A", "EE5A24", "F58A1F", "F9B31A", "E9D51E", "5DB546", "2A9D78", "1D8A9E", "1F6FB5", "3551A4", "47398F", "4B2A7B", "3A1C5E"]


@model
def ColourChart():
    """Universal indicator chart, pH 1 to 14. Move the part Pointer along x by 0,24 for each pH from pH 1."""
    x = lambda i: -1.56 + 0.24 * i  # noqa: E731
    parts = [box("board", (3.6, 0.05, 0.86), (0, 0, 0.55), WHITE, 0.015), box("foot", (3.0, 0.5, 0.06), (0, 0.12, 0.03), WOOD, 0.01), box("stay", (2.4, 0.06, 0.3), (0, 0.05, 0.18), WOOD)]
    for i, c in enumerate(CHART):
        parts.append(box("patch", (0.23, 0.012, 0.4), (x(i), -0.03, 0.55), mat("Matte", c)))
        parts.append(flat_letters("n", str(i + 1), 0.19, (x(i), -0.032, 0.25), DARK))
    parts.append(flat_letters("title", "UNIVERSAL INDICATOR   pH", 0.16, (0, -0.032, 0.87), DARK))
    join("Board", parts)
    frame = [box("f", (0.26, 0.03, 0.025), (0, -0.05, z), BLACK) for z in (0.34, 0.76)] + [box("f", (0.025, 0.03, 0.44), (s * 0.125, -0.05, 0.55), BLACK) for s in (-1, 1)]
    join("Pointer", frame, (0, 0, 0)).location = (x(0), 0, 0)


# ---- the mine scene: 1 unit is 1 m
@model
def MineSite():
    """Highveld gold mine: headgear, yellow tailings dump, veld and power lines"""
    veld, dry = mat("Matte", "A9A25F"), mat("Matte", "C4B06A")
    # The ground leaves a gap for the RiverBed, which must stand at y = -2,2.
    join("Ground", [box("back", (190, 130, 0.4), (0, 64.6, -0.2), veld), box("front", (150, 30, 0.4), (0, -18.92, -0.2), veld), box("yard", (17, 8, 0.06), (-1, 3.9, 0.0), mat("Matte", "BDA888"))])
    dump = lathe("dump", [(17, 0), (15, 2.2), (14.2, 2.4), (12, 5), (11.2, 5.2), (9.4, 7.4), (0, 7.6)], mat("Matte", "E0C368"), at=(30, 80, 0), seg=28, smooth=False)
    dump.scale = (1.5, 0.8, 1)
    dump.data.transform(Matrix.Diagonal((1.5, 0.8, 1, 1)))
    dump.scale = (1, 1, 1)
    hill = lathe("hill", [(40, 0), (28, 3.2), (12, 5.5), (0, 6)], mat("Matte", "93995E"), at=(-38, 84, 0), seg=24)
    steel, legs = mat("Matte", "55606B"), []
    ox, oy = 3, 100
    for a, b in (((-2.2, -2.2, 0), (-0.7, -0.7, 13)), ((2.2, -2.2, 0), (0.7, -0.7, 13)), ((-2.2, 2.2, 0), (-0.7, 0.7, 13)), ((2.2, 2.2, 0), (0.7, 0.7, 13)), ((9, -1.4, 0), (0.7, -0.7, 12.6)), ((9, 1.4, 0), (0.7, 0.7, 12.6))):
        legs.append(pipe("leg", [(ox + a[0], oy + a[1], a[2]), (ox + b[0], oy + b[1], b[2])], 0.2, steel, 6))
    for k in range(1, 6):
        z, w = k * 2.3, 2.2 - 1.5 * k * 2.3 / 13
        for s in (-1, 1):
            legs.append(box("bar", (2 * w, 0.16, 0.16), (ox, oy + s * w, z), steel))
            legs.append(pipe("cross", [(ox - s * w, oy - w, z), (ox + s * w * 1.1, oy - w * 1.1, z - 2.3)], 0.07, steel, 5))
    legs += [box("deck", (3, 2.6, 0.3), (ox, oy, 13.1), steel), *[tube("wheel", 1.5, 0.2, (ox + dx, oy + dy, 14.6), mat("Matte", "343B43"), "Y", 24) for dx, dy in ((0, -0.6), (0, 0.6))]]
    legs += [box("winder", (6, 5, 3.4), (ox + 11, oy, 1.7), mat("Matte", "A85B42")), box("roof", (6.6, 5.6, 0.3), (ox + 11, oy, 3.5), mat("Matte", "8A98A5"))]
    join("Mine", [dump, hill, *legs])
    trees = []
    for x, y, s in ((9, 26, 1.0), (13.5, 30, 1.3), (-24, 28, 1.2), (2, 40, 1.1), (-30, 36, 1.4)):
        trees.append(tube("trunk", 0.16 * s, 2.4 * s, (x, y, 1.2 * s), mat("Matte", "6B4E33"), seg=7))
        for dx, dz, r in ((0, 3.0, 1.3), (0.9, 2.6, 0.9), (-0.9, 2.7, 1.0)):
            trees.append(lump("leaf", r * s, (x + dx * s, y, dz * s), mat("Matte", "5E7A3A")))
    join("Trees", trees)
    import random as rnd
    rnd.seed(8)

    def grass(bm):
        for _ in range(130):
            x, y = rnd.uniform(-22, 22), rnd.uniform(8, 30)
            for _ in range(3):
                h, dx, dy = rnd.uniform(0.3, 0.8), rnd.uniform(-0.25, 0.25), rnd.uniform(-0.2, 0.2)
                a = [bm.verts.new(p) for p in ((x + dx - 0.05, y + dy, 0), (x + dx + 0.05, y + dy, 0), (x + dx * 2, y + dy, h))]
                bm.faces.new(a)
    from_bmesh("Grass", grass, dry)


@model
def TreatmentTank():
    """Round concrete tank. Turn the part Paddle about y. It is filled as a vessel up to its rim."""
    r, h = 2.6, 1.7
    lathe("Wall", [(r, 0.05), (r, h), (r + 0.22, h), (r + 0.22, 0), (0, 0), (0, 0.05), (r, 0.05)], CONCRETE, seg=48, smooth=False)
    holds([(r - 0.01, 0.06), (r - 0.01, h)])
    yellow = mat("Paint", "E5B011")
    bridge = [box("deck", (0.8, 2 * r + 0.7, 0.1), (0, 0, h + 0.12), mat("Matte", "7C8791")), box("motor", (0.6, 0.7, 0.55), (0, 0, h + 0.45), BLUE, 0.05)]
    for s in (-1, 1):
        bridge.append(pipe("rail", [(s * 0.38, -r - 0.3, h + 0.62), (s * 0.38, r + 0.3, h + 0.62)], 0.025, yellow, 6))
        bridge += [pipe("post", [(s * 0.38, y, h + 0.12), (s * 0.38, y, h + 0.62)], 0.02, yellow, 6) for y in (-2.6, -1.3, 1.3, 2.6)]
    bridge = join("Bridge", bridge)
    bridge.data.transform(Matrix.Rotation(math.radians(90), 4, "Z"))
    bridge.location = (0, 0, bridge.location.z)
    blades = [tube("shaft", 0.06, 1.7, (0, 0, 1.0), STEEL, seg=10), *[box("blade", (3.4, 0.07, 0.5), (0, 0, z), STEEL) for z in (1.32,)]]
    join("Paddle", blades, (0, 0, 0))
    anchor("Rim", 0, 0, h)


@model
def LimeSilo():
    """Steel silo on legs. Lime falls from Spout, on the right."""
    steel = mat("Metal", "B9C2CB")
    lathe("Silo", [(0, 2.5), (0.3, 2.5), (1.05, 3.6), (1.05, 6.3), (0.4, 6.8), (0, 6.85)], steel, seg=28)
    frame = [pipe("leg", [(sx * 0.95, sy * 0.95, 0), (sx * 0.85, sy * 0.85, 4)], 0.07, mat("Matte", "55606B"), 6) for sx in (-1, 1) for sy in (-1, 1)]
    frame += [box("ring", (1.9, 0.08, 0.1), (0, s * 0.9, 2.2), mat("Matte", "55606B")) for s in (-1, 1)]
    frame.append(pipe("chute", bend([(0, 0, 2.65), (0, 0, 2.3), (1.6, 0, 2.3), (2.1, 0, 2.05)], 0.2), 0.16, steel, 14))
    join("Frame", frame)
    flat_letters("Name", "LIME", 0.8, (0, -1.07, 5.0), BLUE)
    anchor("Spout", 2.12, 0, 2.0)


@model
def PhBoard():
    """Outdoor pH display on two posts"""
    join("Board", [box("case", (2.3, 0.22, 1.25), (0, 0, 2.35), DARK, 0.04), box("screen", (2.1, 0.02, 1.05), (0, -0.12, 2.35), BLACK), *[tube("post", 0.06, 1.8, (s * 0.8, 0.03, 0.9), STEEL, seg=8) for s in (-1, 1)]])
    anchor("Display", 0, -0.14, 2.35)


@model
def RiverBed():
    """A short piece of stream across the front, with banks, stones and reeds. The water level is z = 0,05. An outlet pipe is at Outlet."""
    import random as rnd
    rnd.seed(3)
    w = 26

    def bed(bm):
        prof = [(1.9, 0.12), (1.5, 0.05), (0.95, -0.5), (0, -0.62), (-0.95, -0.5), (-1.5, 0.05), (-2.0, 0.12)]
        rows = [[bm.verts.new((-w / 2 + w * i / 40, y + 0.16 * math.sin(i * 0.9), z)) for y, z in prof] for i in range(41)]
        for a, b in zip(rows, rows[1:]):
            for i in range(len(prof) - 1):
                bm.faces.new((a[i], b[i], b[i + 1], a[i + 1]))
    from_bmesh("Bed", bed, mat("Matte", "8D7B52"))
    stones = []
    for _ in range(26):
        stones.append(lump("stone", 1, (rnd.uniform(-8, 8), rnd.choice((-1, 1)) * rnd.uniform(1.2, 1.6), 0.02), mat("Matte", rnd.choice(("9B958A", "837D72", "B0A99B"))),
                           (rnd.uniform(0.12, 0.28), rnd.uniform(0.1, 0.2), rnd.uniform(0.08, 0.15))))
    join("Stones", stones)

    def reeds(bm):
        for cx, cy in ((-6.4, 1.6), (-5.7, 1.7), (3.9, 1.65), (5.2, 1.6), (6.4, 1.7)):
            for _ in range(16):
                x, y, h, l = cx + rnd.uniform(-0.4, 0.4), cy + rnd.uniform(-0.15, 0.15), rnd.uniform(0.7, 1.5), rnd.uniform(-0.25, 0.25)
                p = [bm.verts.new(q) for q in ((x - 0.03, y, 0), (x + 0.03, y, 0), (x + l + 0.01, y, h), (x + l - 0.01, y, h))]
                bm.faces.new(p)
    from_bmesh("Reeds", reeds, mat("Matte", "6E8F3C"))
    join("Pipe", [tube("pipe", 0.3, 1.6, (0, 2.1, 0.42), CONCRETE, "Y", 20), tube("hole", 0.23, 0.02, (0, 1.295, 0.42), DARK, "Y", 20)])
    anchor("Outlet", 0, 1.28, 0.36)


@model
def Fish():
    """A tilapia about 60 cm long (large, so that it can be seen), swimming towards +x"""
    def body(bm):
        rows, n = [], 12
        for x, hw, hh in ((-0.3, 0.012, 0.035), (-0.2, 0.03, 0.06), (-0.05, 0.06, 0.12), (0.1, 0.07, 0.13), (0.22, 0.055, 0.1), (0.3, 0.025, 0.04)):
            rows.append([bm.verts.new((x, hw * math.cos(math.tau * i / n), hh * math.sin(math.tau * i / n))) for i in range(n)])
        for a, b in zip(rows, rows[1:]):
            for i in range(n):
                bm.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))
        bm.faces.new(rows[0]), bm.faces.new(rows[-1])
        fin = lambda pts: bm.faces.new([bm.verts.new(p) for p in pts])  # noqa: E731
        fin([(-0.28, 0, 0.0), (-0.46, 0, 0.13), (-0.41, 0, 0), (-0.46, 0, -0.13)])
        fin([(-0.14, 0, 0.08), (-0.1, 0, 0.19), (0.1, 0, 0.18), (0.15, 0, 0.11)])
        fin([(-0.05, 0.05, -0.02), (-0.14, 0.17, -0.05), (0.05, 0.06, -0.04)])
        fin([(-0.05, -0.05, -0.02), (-0.14, -0.17, -0.05), (0.05, -0.06, -0.04)])
    from_bmesh("Body", body, mat("Paint", "D07A2D"), smooth=True)
    join("Eyes", [ball("eye", 0.018, (0.22, s * 0.05, 0.03), BLACK) for s in (-1, 1)])
