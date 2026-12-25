"""Models that only the ions part of the ATP additions needs. See docs/lab-authoring.md."""
from shapes import *  # noqa: F401,F403
from lab.kit import *  # noqa: F401,F403

FRAME, PAPER = mat("Paint", "31445A"), mat("Flat", "F4F8FC")
STEP, LEFT = 0.4, -2.05                     # width of one pH step on the board, and where pH 0 is


def blend(a, b, t):
    return "".join(f"{round(int(a[i:i + 2], 16) * (1 - t) + int(b[i:i + 2], 16) * t):02X}" for i in (0, 2, 4))


def parts_of(bm):
    """The faces of each letter, as sets."""
    left, out = set(bm.faces), []
    while left:
        part, new = set(), [left.pop()]
        while new:
            f = new.pop()
            part.add(f)
            for e in f.edges:
                for g in e.link_faces:
                    if g in left:
                        left.discard(g)
                        new.append(g)
        out.append(part)
    return out


def loops_of(edges):
    """Edges sorted into closed loops."""
    left, out = set(edges), []
    while left:
        loop, new = [], [left.pop()]
        while new:
            e = new.pop()
            loop.append(e)
            for v in e.verts:
                for f in v.link_edges:
                    if f in left:
                        left.discard(f)
                        new.append(f)
        out.append(loop)
    return out


def painted(name, text, size, at, m, align="CENTER"):
    """Painted letters with no thickness, which use few triangles."""
    c = bpy.data.curves.new("t", "FONT")
    c.body, c.font, c.size, c.resolution_u, c.align_x, c.align_y = text, FONT, size, 1, align, "CENTER"
    o = to_mesh(name, c, m, at=at, turn=(math.pi / 2, 0, 0))
    # The export turns faces outwards, and a flat shape has no outside. So the outer edge of each letter gets a very
    # thin side.
    bm = bmesh.new()
    bm.from_mesh(o.data)
    for part in parts_of(bm):
        rim = [e for e in bm.edges if e.is_boundary and e.link_faces[0] in part]
        rim = max(loops_of(rim), key=lambda loop: max(v.co.x for e in loop for v in e.verts) - min(v.co.x for e in loop for v in e.verts))
        back = {v: bm.verts.new((v.co.x, v.co.y + 0.003, v.co.z)) for v in {v for e in rim for v in e.verts}}
        for e in rim:
            p, q = e.verts
            bm.faces.new((p, q, back[q], back[p]))
    bm.to_mesh(o.data)
    bm.free()
    return o


def sheet(bm, outline, y):
    """A flat shape with a back a little behind it. join() turns faces outwards, which needs a closed shape."""
    front, back = [bm.verts.new((x, y, z)) for x, z in outline], bm.verts.new((sum(x for x, _ in outline) / len(outline), y + 0.004, sum(z for _, z in outline) / len(outline)))
    bm.faces.new(front)
    for a, b in zip(front, front[1:] + front[:1]):
        bm.faces.new((b, a, back))


def patches(name, rows):
    """Flat coloured rectangles that face the viewer: (x0, x1, z0, z1, y, material)."""
    out = []
    for x0, x1, z0, z1, y, m in rows:
        out.append(from_bmesh("patch", lambda bm: sheet(bm, [(x, z) for x, z in ((x0, z0), (x1, z0), (x1, z1), (x0, z1))], y), m))
    return out


# The same ranges and colours as the class Indicator in AcidsBench.cs. A colourless solution is shown as white.
INDICATORS = [("METHYL ORANGE", 3.1, 4.4, "E0322B", "F07F24", "F6D32D"), ("BROMOTHYMOL BLUE", 6.0, 7.6, "F0D21E", "4CAF50", "2563C9"), ("PHENOLPHTHALEIN", 8.3, 10.0, "FFFFFF", "F0A0CB", "E0218A")]


@model
def AtpIonsScale():
    """The pH scale from 0 to 14 on two posts. Move the part Pointer along x by 0,4 for each step of pH, from pH 0. The part
    Strips shows the colours of the three indicators; the part Line belongs to it."""
    x = lambda p: LEFT + STEP * p  # noqa: E731
    top, low = 4.2, 2.5
    face = [box("board", (7.5, 0.06, 0.95), (0, 0, top + 0.13), PAPER, 0.02)]
    rows = []
    for p in range(15):
        c = "2FA84F" if p == 7 else blend("D7263D", "F7C9A8", (p / 6) ** 0.9) if p < 7 else blend("1F4FB5", "BFDCF5", ((14 - p) / 6) ** 0.9)
        rows.append((x(p) - 0.195, x(p) + 0.195, top + 0.08, top + 0.52, -0.034, mat("Flat", c)))
        face.append(painted("n", str(p), 0.36, (x(p), -0.037, top + 0.305), WHITE if p in (0, 1, 2, 7, 12, 13, 14) else DARK))
    face += patches("rows", rows)
    face += [painted("w", w, 0.27, (x(p), -0.037, top - 0.13), mat("Flat", c)) for w, p, c in (("ACIDIC", 2.6, "B91C1C"), ("NEUTRAL", 7, "15803D"), ("BASIC", 11.4, "1D4ED8"))]
    face.append(painted("ph", "pH", 0.44, (-3.05, -0.037, top + 0.3), DARK))
    join("Board", face)
    join("Posts", [box("post", (0.1, 0.07, 4.5), (s * 3.4, 0.07, 2.25), FRAME) for s in (-1, 1)] + [box("foot", (0.16, 0.9, 0.06), (s * 3.4, 0.03, 0.03), FRAME, 0.02) for s in (-1, 1)])

    strips, rows = [box("back", (7.5, 0.06, 1.42), (0, 0, low + 0.58), PAPER, 0.02)], []
    for i, (name, a, b, first, middle, last) in enumerate(INDICATORS):
        z = low + 1.02 - 0.46 * i
        edges = [-0.5] + [a + (b - a) * k / 6 for k in range(7)] + [14.5]
        for k, (p, q) in enumerate(zip(edges, edges[1:])):
            t = 0 if k == 0 else 1 if k == 7 else (k - 0.5) / 6
            c = blend(first, middle, t * 2) if t < 0.5 else blend(middle, last, t * 2 - 1)
            rows.append((x(p), x(q), z - 0.17, z + 0.17, -0.034, mat("Flat", c)))
        strips.append(painted("n", name, 0.215, (-2.37, -0.037, z), DARK, "RIGHT"))
        strips += patches("edge", [(x(-0.5) - 0.012, x(14.5) + 0.012, z - 0.185, z + 0.185, -0.032, mat("Flat", "94A3B8"))])
    join("Strips", strips + patches("rows", rows))
    # The pointer stands at pH 0.
    frame = [box("f", (0.42, 0.05, 0.035), (0, -0.06, z), BLACK) for z in (top + 0.05, top + 0.55)] + [box("f", (0.035, 0.05, 0.53), (s * 0.2, -0.06, top + 0.3), BLACK) for s in (-1, 1)]
    join("Pointer", frame, (0, 0, 0)).location = (x(0), 0, 0)
    join("Line", [box("line", (0.045, 0.05, 1.42), (0, -0.06, low + 0.58), BLACK)], (0, 0, 0)).location = (x(0), 0, 0)
    anchor("Zero", x(0), -0.07, top + 0.62)
    anchor("Face", 0, -0.04, top)


@model
def AtpIonsLadder():
    """A tall scale for oxidation numbers, from -3 at the bottom to +7 at the top. The steps are 0,4 apart, and 0 is at the
    anchor Zero. Tokens stand to the right and to the left of the post."""
    z0 = 1.65
    join("Post", [box("post", (0.62, 0.1, 4.5), (0, 0, z0 + 0.8), PAPER, 0.02), box("foot", (1.5, 0.8, 0.08), (0, 0.05, 0.04), FRAME, 0.02), box("stem", (0.16, 0.08, 0.4), (0, 0.03, 0.22), FRAME)]
         + [box("rail", (0.05, 0.14, 4.56), (s * 0.33, 0, z0 + 0.8), FRAME, 0.01) for s in (-1, 1)])
    rungs = [box("rung", (2.5 if n == 0 else 2.1, 0.035, 0.03 if n == 0 else 0.018), (0, 0.03, z0 + 0.4 * n), mat("Flat", "31445A" if n == 0 else "94A3B8")) for n in range(-3, 8)]
    join("Rungs", rungs)
    join("Numbers", [painted("n", ("+" if n > 0 else "\u2212" if n < 0 else "") + str(abs(n)), 0.34, (0, -0.08, z0 + 0.4 * n - 0.01), mat("Flat", "B91C1C" if n > 0 else "1D4ED8" if n < 0 else "111827")) for n in range(-3, 8)])
    anchor("Zero", 0, -0.05, z0)


# ---- where the everyday solutions come from
@model
def AtpIonsLemons():
    """One and a half lemons"""
    skin, flesh = mat("Paint", "F5D21C"), mat("Matte", "F7EFA3")

    def whole(bm):
        bmesh.ops.create_uvsphere(bm, u_segments=20, v_segments=12, radius=0.27)
        for v in bm.verts:
            k = abs(v.co.z) / 0.27
            v.co = Vector((v.co.z * 1.3 + (0.05 if v.co.z > 0.26 else -0.05 if v.co.z < -0.26 else 0), v.co.x * (1 - 0.12 * k), v.co.y * (1 - 0.12 * k)))
    join("Lemon", [from_bmesh("a", whole, skin, at=(-0.2, 0.18, 0.265), smooth=True), tube("tip", 0.05, 0.1, (-0.2 + 0.36, 0.18, 0.265), skin, seg=10)])
    half = lathe("half", [(0, 0.02), (0.1, 0.03), (0.2, 0.1), (0.255, 0.22), (0.262, 0.3), (0.235, 0.302), (0, 0.302)], skin, seg=28)
    parts = [half, lathe("pith", [(0.24, 0.304), (0.215, 0.306), (0, 0.306)], mat("Matte", "FCF7DC"), seg=28)]
    for i in range(9):
        a, b = math.tau * (i + 0.08) / 9, math.tau * (i + 0.92) / 9
        # A thin wedge, closed at the back like the coloured patches.
        def wedge(bm):
            ring = [bm.verts.new((r * math.cos(t), r * math.sin(t), 0.309)) for r, t in ((0.03, (a + b) / 2), (0.2, a), (0.212, (a + b) / 2), (0.2, b))]
            under = bm.verts.new((0.12 * math.cos((a + b) / 2), 0.12 * math.sin((a + b) / 2), 0.303))
            bm.faces.new(ring)
            for p, q in zip(ring, ring[1:] + ring[:1]):
                bm.faces.new((q, p, under))
        parts.append(from_bmesh("wedge", wedge, mat("Matte", "F2D94E")))
    o = join("Half", parts, (0, 0, 0))
    o.data.transform(Matrix.Rotation(math.radians(62), 4, "X"))
    o.location = (0.25, -0.12, 0.16)


@model
def AtpIonsRainGauge():
    """A plastic rain gauge with a funnel on top, on a small spike in a clay pot"""
    lathe("Glass", [(0, 0.42), (0.13, 0.42), (0.15, 1.1), (0.25, 1.32), (0.25, 1.35), (0.235, 1.35), (0.235, 1.33), (0.137, 1.1), (0.12, 0.44), (0, 0.44)], CLEAR, seg=28)
    lathe("Water", [(0, 0.445), (0.115, 0.445), (0.126, 0.82), (0, 0.82)], mat("Glass", "7FBFE3"), seg=24)
    join("Marks", [box("m", (0.12 if i % 2 else 0.07, 0.006, 0.01), (0, -0.147 - 0.002 * i, 0.5 + i * 0.09), BLUE) for i in range(7)])
    lathe("Pot", [(0, 0), (0.2, 0), (0.27, 0.34), (0.3, 0.34), (0.3, 0.42), (0, 0.42)], mat("Matte", "B5643C"), seg=24)


@model
def AtpIonsBucket():
    """A child's beach bucket with sea water, a spade and a shell"""
    lathe("Bucket", [(0, 0), (0.24, 0), (0.33, 0.52), (0.36, 0.52), (0.36, 0.56), (0.315, 0.56), (0.225, 0.02), (0, 0.02)], mat("Paint", "E0483B"), seg=30)
    lathe("Water", [(0, 0.44), (0.295, 0.44)], mat("Paint", "6FB6CF"), seg=30)
    pipe("Handle", [(0.35 * math.cos(a), 0.16 * math.sin(a), 0.54 + 0.1 * math.sin(a)) for a in (math.pi * i / 12 for i in range(13))], 0.018, WHITE, 8)
    spade = [pipe("grip", [(0.5, 0.0, 0.62), (0.52, -0.05, 0.3)], 0.025, YELLOW, 8), box("cross", (0.14, 0.04, 0.04), (0.5, 0, 0.63), YELLOW, 0.01), box("blade", (0.18, 0.03, 0.26), (0.53, -0.07, 0.15), YELLOW, 0.01)]
    join("Spade", spade)

    def shell(bm):
        rows = []
        for i in range(9):
            t = i / 8
            rows.append([bm.verts.new((0.17 * t * math.sin(a), -0.02 - 0.17 * t * math.cos(a) * 0.95, 0.02 + (0.07 * math.sin(math.pi * min(1, t * 0.9 + 0.1))) + 0.012 * (k % 2))) for k, a in enumerate(math.radians(-68 + 8.5 * j) for j in range(17))])
        for a, b in zip(rows, rows[1:]):
            for k in range(16):
                bm.faces.new((a[k], b[k], b[k + 1], a[k + 1]))
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-4)
    from_bmesh("Shell", shell, mat("Matte", "F3C9A5"), at=(-0.42, -0.2, 0))
