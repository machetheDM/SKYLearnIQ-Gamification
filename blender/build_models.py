"""Builds every 3D model for the Momentum mission and exports them for Unity.

In Blender:  blender --background --python blender/build_models.py
Preview:     blender --background --python blender/build_models.py -- --preview preview.png

Layout: +X is the driving direction, Z is up, and the camera looks along +Y.
Each vehicle's contact face is at x = 0 with the body behind it (negative x).
Names matter to Unity: parts called Nose* fold in a crash, Wheel* spin, Dummy* lean.
A material is called <kind>_<colour>, and Unity reads the colour from that name.
"""
import math
import os
import random
import sys

import bpy  # first: it makes the other Blender modules available
import bmesh
from mathutils import Matrix, Vector

HERE = os.path.dirname(os.path.abspath(__file__))
QUEST = os.path.join(HERE, "..", "unity", "Assets", "Quest", "Resources", "Quest")
NOSE = 1.2  # must match Crash.Nose in the C# code
rng = random.Random(7)

bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene


# ---- materials and shapes ---------------------------------------------------
def mat(kind, colour):
    name = f"{kind}_{colour}"
    m = bpy.data.materials.get(name)
    if m:
        return m
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    srgb = [int(colour[i:i + 2], 16) / 255 for i in (0, 2, 4)]
    rgb = [c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4 for c in srgb]
    b = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    b.inputs["Base Color"].default_value = (*rgb, 1)
    b.inputs["Roughness"].default_value = {"Paint": 0.3, "Glass": 0.1, "Metal": 0.35}.get(kind, 0.85)
    b.inputs["Metallic"].default_value = 0.7 if kind == "Metal" else 0
    if kind == "Glass":
        b.inputs["Alpha"].default_value = 0.35
    if kind in ("Glow", "Flat"):
        b.inputs["Emission Color"].default_value = (*rgb, 1)
        b.inputs["Emission Strength"].default_value = 0.8
    m.diffuse_color = (*rgb, 0.35 if kind == "Glass" else 1)
    return m


RUBBER, STEEL = mat("Matte", "23262B"), mat("Metal", "C9CED6")
DARK, WHITE = mat("Matte", "2A2E34"), mat("Matte", "F4F4EE")
GLASS, LAMP = mat("Glass", "23394F"), mat("Glow", "FFF2C4")
YELLOW, BLUE = mat("Matte", "FFD21F"), mat("Paint", "2563EB")


def finish(name, mesh, *mats, at=(0, 0, 0), smooth=False):
    o = bpy.data.objects.new(name, mesh)
    o.location = at
    for m in mats:
        mesh.materials.append(m)
    if smooth:
        for p in mesh.polygons:
            p.use_smooth = True
    scene.collection.objects.link(o)
    return o


def from_bmesh(name, build, *mats, **kw):
    bm = bmesh.new()
    build(bm)
    me = bpy.data.meshes.new(name)
    bm.to_mesh(me)
    bm.free()
    return finish(name, me, *mats, **kw)


def box(name, size, at, m, bevel=0.0):
    """size and at are (x, y, z); at is the centre."""
    def build(bm):
        bmesh.ops.create_cube(bm, size=1)
        bmesh.ops.scale(bm, vec=size, verts=bm.verts)
        if bevel:
            bmesh.ops.bevel(bm, geom=bm.edges[:], offset=bevel, segments=2, affect="EDGES")
    return from_bmesh(name, build, m, at=at)


def tube(name, radius, depth, at, m, axis="Z", seg=20, top=None):
    def build(bm):
        bmesh.ops.create_cone(bm, cap_ends=True, segments=seg, radius1=radius, radius2=radius if top is None else top, depth=depth)
        if axis == "Y":
            bmesh.ops.rotate(bm, matrix=Matrix.Rotation(math.pi / 2, 3, "X"), verts=bm.verts)
    return from_bmesh(name, build, m, at=at)


def ball(name, radius, at, m):
    return from_bmesh(name, lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=16, v_segments=10, radius=radius), m, at=at, smooth=True)


def to_mesh(name, curve, m, at=(0, 0, 0), turn=(0, 0, 0)):
    """Turn a curve or text into a mesh with its rotation applied."""
    tmp = bpy.data.objects.new("tmp", curve)
    tmp.rotation_euler = turn
    scene.collection.objects.link(tmp)
    bpy.context.view_layer.update()
    me = bpy.data.meshes.new_from_object(tmp.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    me.transform(tmp.matrix_world.to_3x3().to_4x4())
    bpy.data.objects.remove(tmp)
    me.materials.clear()
    return finish(name, me, m, at=at)


def side_profile(name, outline, width, m, holes=(), at=(0, 0, 0), bevel=0.05):
    """An (x, z) outline pulled out to a width in y. Holes go right through."""
    c = bpy.data.curves.new(name, "CURVE")
    c.dimensions, c.fill_mode = "2D", "BOTH"
    c.extrude, c.bevel_depth, c.bevel_resolution, c.offset = width / 2 - bevel, bevel, 2, -bevel
    for pts in (outline, *holes):
        s = c.splines.new("POLY")
        s.points.add(len(pts) - 1)
        for p, (x, z) in zip(s.points, pts):
            p.co = (x, z, 0, 1)
        s.use_cyclic_u = True
    return to_mesh(name, c, m, at=at, turn=(math.pi / 2, 0, 0))


FONT = bpy.data.fonts.load(os.path.join(QUEST, "Fonts", "BarlowCondensed-Bold.ttf"))


def lettering(name, text, size, at, m, back=False):
    c = bpy.data.curves.new(name, "FONT")
    c.body, c.font, c.size, c.extrude, c.resolution_u = text, FONT, size, 0.004, 3
    c.align_x, c.align_y = "CENTER", "CENTER"
    return to_mesh(name, c, m, at=at, turn=(math.pi / 2, 0, math.pi if back else 0))


def join(name, parts, origin=None):
    """Join parts into one object to keep the draw count low on phones."""
    for o in bpy.context.selected_objects:
        o.select_set(False)
    for p in parts:
        p.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]
    bpy.ops.object.join()
    o = parts[0]
    o.name = o.data.name = name
    if origin is not None:
        o.data.transform(Matrix.Translation(o.location - Vector(origin)))
        o.location = origin
    return o


# ---- vehicles ---------------------------------------------------------------
def lean_in(o, belt, roof, amount):
    """Narrow the body towards the roof, as real vehicles do."""
    for v in o.data.vertices:
        z = v.co.z + o.location.z
        if z > belt:
            v.co.y *= 1 - amount * min(1, (z - belt) / (roof - belt))


def crumple_key(o):
    """A shape key that buckles the nose. Unity blends it in as the nose folds."""
    bm = bmesh.new()
    bm.from_mesh(o.data)
    for i in range(1, 12):
        bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(i * 0.1, 0, 0), plane_no=(1, 0, 0))
    for y in (-0.6, -0.3, 0, 0.3, 0.6):
        bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, y, 0), plane_no=(0, 1, 0))
    for z in (0.6, 0.8, 1.0):
        bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, 0, z), plane_no=(0, 0, 1))
    bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
    bm.to_mesh(o.data)
    bm.free()
    o.shape_key_add(name="Basis")
    key = o.shape_key_add(name="Crumple")
    noise = {}
    for i, v in enumerate(o.data.vertices):
        x, y, z = v.co
        band = round(x, 1)
        n = noise.setdefault((band, round(y, 1), round(z, 1)), rng.uniform(-1, 1))
        grow = min(1, x / 0.3)                       # firmly attached where it meets the cabin
        fold = (1 if round(band * 10) % 2 else -1) * 0.075 + n * 0.05
        out_y = math.copysign(1, y) if abs(y) > 0.5 else 0
        key.data[i].co = v.co + Vector((n * 0.05, out_y * fold, (0.6 if z > 0.8 else 0.15) * fold + 0.03)) * grow


def wheels(xs, width, r=0.36):
    for n, x in enumerate(xs):
        for side, s in (("L", 1), ("R", -1)):
            at = (x, s * (width / 2 - 0.1), r)
            parts = [tube("t", r, 0.24, at, RUBBER, "Y", 28), tube("h", r * 0.6, 0.26, at, STEEL, "Y", 18), tube("c", r * 0.2, 0.28, at, DARK, "Y", 10)]
            for k in range(5):
                a = k * math.tau / 5
                parts.append(box("n", (0.05, 0.275, 0.05), (x + math.cos(a) * r * 0.4, at[1], r + math.sin(a) * r * 0.4), DARK))
            join(f"Wheel_{n}{side}", parts, at)


def arches(xs, width, r=0.44):
    return [tube("arch", r, width + 0.012, (x, 0, 0.36), DARK, "Y", 28) for x in xs]


def dummies(seats, spread=0.42):
    skin, suit = mat("Dummy", "FFB01F"), mat("Matte", "2D3238")
    n = 0
    for x, z in seats:
        for y in (-spread, spread):
            n += 1
            join(f"Dummy_{n}", [ball("head", 0.15, (x, y, z + 0.46), skin), tube("neck", 0.05, 0.12, (x, y, z + 0.3), suit, seg=10),
                                tube("chest", 0.2, 0.42, (x, y, z + 0.08), suit, seg=14, top=0.15),
                                tube("spot", 0.05, 0.306, (x, y, z + 0.46), suit, "Y", 12)], (x, y, z - 0.12))
            box(f"Seat_{n}", (0.1, 0.46, 0.62), (x - 0.26, y, z + 0.1), DARK, 0.04)


def lamps(xs, width, z, glow=LAMP, size=0.32):
    return [box("lamp", (0.08, size, 0.17), (xs, s * (width / 2 - 0.27), z), glow, 0.03) for s in (-1, 1)]


def marker():
    """Lets Unity find the +X direction however the FBX axes were converted."""
    e = bpy.data.objects.new("AxisX", None)
    e.location = (1, 0, 0)
    scene.collection.objects.link(e)


def taxi():
    w, white = 1.9, mat("Paint", "F7F7F2")
    glass = [[(-2.35, 1.34), (-1.5, 1.34), (-2.0, 1.98), (-2.35, 1.98)], [(-3.62, 1.34), (-2.5, 1.34), (-2.5, 1.98), (-3.62, 1.98)],
             [(-4.9, 1.34), (-3.77, 1.34), (-3.77, 1.98), (-4.9, 1.98)]]
    body = side_profile("Body", [(-5.2, 0.34), (-1.2, 0.34), (-1.2, 1.24), (-1.95, 2.18), (-2.3, 2.31), (-4.95, 2.31), (-5.12, 2.2), (-5.2, 1.5)], w, white, glass)
    lean_in(body, 1.25, 2.31, 0.08)
    panes = join("Glass", [side_profile("g", g, w - 0.08, GLASS, bevel=0.005) for g in glass])
    lean_in(panes, 1.25, 2.31, 0.08)
    screen = side_profile("Windscreen", [(-1.27, 1.32), (-1.9, 2.1), (-1.86, 2.13), (-1.22, 1.34)], w - 0.3, mat("Matte", "31475C"), bevel=0.005)
    trim = [*arches((-1.68, -4.35), w), box("sill", (3.9, w + 0.02, 0.1), (-3.2, 0, 0.4), DARK), box("bumper", (0.12, w - 0.05, 0.22), (-5.22, 0, 0.5), DARK, 0.03)]
    for s in (-1, 1):
        trim += [box("mirror", (0.1, 0.16, 0.24), (-1.42, s * 1.04, 1.4), DARK, 0.03), box("rail", (2.4, 0.04, 0.05), (-3.6, s * 0.72, 2.35), STEEL),
                 box("door", (0.015, 0.012, 1.1), (-2.42, s * (w / 2 + 0.001), 0.95), DARK), box("door", (0.015, 0.012, 1.1), (-3.7, s * (w / 2 + 0.001), 0.95), DARK),
                 box("handle", (0.16, 0.03, 0.035), (-2.62, s * (w / 2 + 0.01), 1.24), STEEL), box("tail", (0.05, 0.14, 0.42), (-5.21, s * 0.82, 1.1), mat("Glow", "D3261F"), 0.02),
                 box("stripe", (3.86, 0.012, 0.36), (-3.24, s * (w / 2 + 0.002), 0.94), BLUE), box("stripe", (3.86, 0.012, 0.06), (-3.24, s * (w / 2 + 0.003), 0.73), YELLOW),
                 lettering("name", "SKYLearnIQ crash test", 0.34, (-3.1, s * (w / 2 + 0.012), 0.945), WHITE, back=s > 0)]
    join("Trim", trim)
    nose = side_profile("Nose", [(0, 0.34), (1.12, 0.4), (1.17, 0.62), (1.15, 0.92), (0.85, 1.09), (0, 1.25)], w - 0.03, white, at=(-NOSE, 0, 0))
    crumple_key(nose)
    join("NoseTrim", [box("bumper", (0.12, w - 0.02, 0.2), (-0.06, 0, 0.47), DARK, 0.04), box("grille", (0.03, 0.8, 0.16), (-0.03, 0, 0.74), DARK), *lamps(-0.05, w, 0.78)])
    wheels((-1.68, -4.35), w)
    dummies([(-2.05, 1.12), (-3.05, 1.12), (-4.3, 1.12)])


def hatch():
    """The parked car. It is hit from behind, so its contact face is the boot."""
    w, red = 1.7, mat("Paint", "D9392F")
    glass = [[(-1.95, 0.98), (-1.32, 0.98), (-1.32, 1.3), (-1.98, 1.3)], [(-2.68, 0.98), (-2.07, 0.98), (-2.07, 1.29)]]
    body = side_profile("Body", [(-3.8, 0.34), (-1.2, 0.34), (-1.2, 1.44), (-2.05, 1.44), (-2.85, 0.98), (-3.72, 0.84), (-3.8, 0.7)], w, red, glass)
    panes = join("Glass", [side_profile("g", g, w - 0.08, GLASS, bevel=0.005) for g in glass])
    screen = side_profile("Windscreen", [(-2.12, 1.42), (-2.78, 1.04), (-2.81, 1.07), (-2.13, 1.46)], w - 0.36, mat("Matte", "31475C"), bevel=0.005)
    nose = side_profile("Nose", [(0, 0.34), (1.12, 0.4), (1.17, 0.7), (1.05, 0.96), (0.62, 1.4), (0, 1.44)], w - 0.03, red, at=(-NOSE, 0, 0))
    crumple_key(nose)
    for o in (body, panes, screen, nose):
        lean_in(o, 0.95, 1.44, 0.12)
    trim = [*arches((-1.05, -3.05), w), box("bumper", (0.12, w - 0.05, 0.2), (-3.8, 0, 0.48), DARK, 0.03)]
    for s in (-1, 1):
        trim += [box("door", (0.012, 0.012, 0.6), (-2.02, s * (w / 2 + 0.001), 0.68), DARK), box("lamp", (0.08, 0.3, 0.14), (-3.78, s * 0.56, 0.7), LAMP, 0.02),
                 box("mirror", (0.12, 0.14, 0.1), (-2.5, s * 0.9, 1.0), DARK, 0.03)]
    join("Trim", trim)
    join("NoseTrim", [box("bumper", (0.12, w - 0.02, 0.2), (-0.06, 0, 0.46), DARK, 0.04), *lamps(-0.06, w, 0.76, mat("Glow", "D3261F"), 0.26)])
    wheels((-1.05, -3.05), w, 0.33)


def bakkie():
    w, green = 1.8, mat("Paint", "1F8A70")
    glass = [[(-2.72, 1.16), (-1.55, 1.16), (-1.9, 1.58), (-2.72, 1.58)]]
    cab = side_profile("Body", [(-5, 0.42), (-1.2, 0.42), (-1.2, 1.12), (-1.85, 1.76), (-2.1, 1.82), (-2.8, 1.82), (-2.95, 1.7), (-2.95, 0.72), (-5, 0.72)], w, green, glass)
    lean_in(cab, 1.12, 1.82, 0.1)
    lean_in(join("Glass", [side_profile("g", g, w - 0.08, GLASS, bevel=0.005) for g in glass]), 1.12, 1.82, 0.1)
    side_profile("Windscreen", [(-1.27, 1.2), (-1.83, 1.72), (-1.8, 1.75), (-1.23, 1.22)], w - 0.34, mat("Matte", "31475C"), bevel=0.005)
    join("Bed", [box("side", (2.05, 0.07, 0.5), (-3.97, s * (w / 2 - 0.035), 0.92), green, 0.02) for s in (-1, 1)] +
         [box("gate", (0.07, w, 0.5), (-4.97, 0, 0.92), green, 0.02), box("floor", (2, w - 0.1, 0.04), (-3.97, 0, 0.75), DARK)])
    trim = [*arches((-1.62, -4.1), w), box("bumper", (0.12, w - 0.05, 0.16), (-5.03, 0, 0.55), STEEL, 0.03), box("bar", (0.07, w - 0.3, 0.07), (-3.1, 0, 1.92), STEEL)]
    for s in (-1, 1):
        trim += [box("post", (0.07, 0.07, 1.0), (-3.1, s * 0.75, 1.42), STEEL), box("mirror", (0.1, 0.16, 0.2), (-1.5, s * 0.98, 1.22), DARK, 0.03),
                 box("door", (0.012, 0.012, 0.66), (-2.8, s * (w / 2 + 0.001), 0.8), DARK), box("handle", (0.14, 0.03, 0.03), (-2.62, s * (w / 2 + 0.01), 1.04), STEEL)]
    join("Trim", trim)
    nose = side_profile("Nose", [(0, 0.42), (1.12, 0.46), (1.17, 0.7), (1.14, 0.98), (0.9, 1.08), (0, 1.14)], w - 0.03, green, at=(-NOSE, 0, 0))
    crumple_key(nose)
    join("NoseTrim", [box("bumper", (0.12, w - 0.02, 0.2), (-0.06, 0, 0.52), STEEL, 0.04), box("grille", (0.03, 0.8, 0.2), (-0.03, 0, 0.82), DARK), *lamps(-0.05, w, 0.84)])
    wheels((-1.62, -4.1), w)
    dummies([(-2.2, 0.9)])


def drone():
    parts = [box("hull", (0.6, 0.36, 0.17), (0, 0, 0), DARK, 0.06), ball("eye", 0.13, (0, 0, -0.13), BLUE)]
    for n, (x, y) in enumerate(((-0.5, -0.45), (-0.5, 0.45), (0.5, -0.45), (0.5, 0.45))):
        parts += [tube("motor", 0.05, 0.16, (x, y, 0.06), STEEL, seg=12), box("skid", (0.04, 0.04, 0.22), (x * 0.4, y * 0.5, -0.17), DARK)]
        box(f"Blade_{n}", (0.62, 0.06, 0.015), (x, y, 0.15), STEEL)
    for a in (-1, 1):
        arm = box("arm", (1.36, 0.06, 0.05), (0, 0, 0.02), DARK)
        arm.data.transform(Matrix.Rotation(a * math.atan2(0.45, 0.5), 4, "Z"))
        parts.append(arm)
    join("Frame", parts)
    beam = tube("Beam", 1.5, 4.2, (0, 0, -2.2), mat("Beam", "FFE56B"), seg=32, top=0.03)
    bm = bmesh.new()
    bm.from_mesh(beam.data)
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if len(f.verts) > 4], context="FACES")
    bm.to_mesh(beam.data)
    bm.free()


# ---- the crash yard ---------------------------------------------------------
def hazard(at, width, height, along):
    """Black slanted stripes on a yellow plate, facing -X (along='Y') or -Y (along='X')."""
    x, y, z = at
    parts = [box("plate", (0.04, width, height) if along == "Y" else (width, 0.04, height), at, YELLOW)]
    pitch, n = 0.5, int(width / 0.5) + 3
    for i in range(-2, n):
        a = -width / 2 + i * pitch
        quad = [(a, -height / 2), (a + pitch / 2, -height / 2), (a + pitch / 2 + height * 0.7, height / 2), (a + height * 0.7, height / 2)]
        def build(bm, quad=quad):
            pts = [((x - 0.024, y + u, z + v) if along == "Y" else (x + u, y - 0.024, z + v)) for u, v in quad]
            bm.faces.new([bm.verts.new(p) for p in pts])
            axis = 1 if along == "Y" else 0
            for sign in (-1, 1):
                co = [0, 0, 0]; no = [0, 0, 0]
                co[axis] = (y if along == "Y" else x) + sign * width / 2; no[axis] = sign
                bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=co, plane_no=no, clear_outer=True)
            want = Vector((-1, 0, 0)) if along == "Y" else Vector((0, -1, 0))
            bm.normal_update()
            bmesh.ops.reverse_faces(bm, faces=[f for f in bm.faces if f.normal.dot(want) < 0])
        o = from_bmesh("stripe", build, mat("Matte", "1C1F24"))
        if len(o.data.polygons):
            parts.append(o)
        else:
            bpy.data.objects.remove(o)
    return parts


def yard():
    concrete, far = mat("Matte", "C9CCCE"), ("9CC0D8", "8FB3CC")
    ground = [box("veld", (400, 300, 0.02), (0, 0, -0.05), mat("Matte", "B8764A")), box("grass", (400, 40, 0.02), (0, 42, -0.035), mat("Matte", "C99A5B")),
              box("road", (240, 9, 0.02), (0, 0, -0.01), mat("Matte", "4B5057"))]
    ground += [box("line", (240, 0.14, 0.01), (0, y, 0.003), WHITE) for y in (-4.2, 4.2)]
    ground += [box("mark", (0.12, 1.1, 0.01), (x, -3.5, 0.004), WHITE) for x in range(-60, 61, 5)]
    join("Ground", ground)
    fence = [box("rail", (120, 0.04, 0.05), (0, 7, z), STEEL) for z in (0.7, 1.35)] + [tube("post", 0.05, 1.5, (x, 7, 0.75), STEEL, seg=8) for x in range(-60, 61, 4)]
    join("Fence", fence)
    tyres = []
    for x in range(-60, 61, 12):
        for i in range(3):
            for dx in (0, 1.05):
                bpy.ops.mesh.primitive_torus_add(major_radius=0.36, minor_radius=0.17, major_segments=18, minor_segments=8, location=(x + dx, 5.7, 0.17 + i * 0.32))
                t = bpy.context.object
                t.data.materials.append(RUBBER)
                tyres.append(t)
    join("Tyres", tyres)
    join("Wall", [box("block", (2.6, 5, 2.7), (1.36, 0, 1.35), concrete, 0.06), *hazard((0.04, 0, 1.25), 4.6, 2.1, "Y"), *hazard((1.36, -2.52, 2.3), 2.5, 0.55, "X")])
    foam = [box("block", (1.8, 4.6, 2.3), (0.9, 0, 1.15), mat("Matte", "C7362F"), 0.05)]
    foam += [box("rib", (0.12, 4.66, 2.36), (0.45 + i * 0.45, 0, 1.15), mat("Matte", "96231F"), 0.02) for i in range(3)]
    join("Foam", foam, (1.8, 0, 0))
    box("FoamBack", (1.6, 5, 2.7), (2.65, 0, 1.35), concrete, 0.06)
    join("Board", [box("panel", (4.6, 0.2, 1.95), (0, 4.6, 4.35), mat("Matte", "14213A"), 0.05), *[tube("leg", 0.09, 3.6, (x, 4.6, 1.8), STEEL, seg=12) for x in (-1.7, 1.7)]], (0, 0, 0))
    tip = tube("tip", 0.34, 0.01, (1.2, -2.9, 0.012), WHITE, seg=3)
    tip.data.transform(Matrix.Rotation(-math.pi / 2, 4, "Z"))
    join("Arrow", [box("shaft", (2, 0.16, 0.01), (0, -2.9, 0.012), WHITE), tip], (0, 0, 0))
    from_bmesh("Ring", lambda bm: bmesh.ops.bridge_loops(bm, edges=[e for radius in (1.45, 1.65) for e in {e for v in bmesh.ops.create_circle(bm, segments=40, radius=radius)["verts"] for e in v.link_edges}]), mat("Flat", "FFE14D"), at=(0, 0, 0.03))
    box("Bit", (1, 1, 1), (0, 0, 0), STEEL)
    city = []
    for x in range(-120, 120, 6):
        h = 4 + rng.random() * 10
        city.append(box("b", (3 + rng.random() * 4, 4, h), (x + rng.random() * 3, 80, h / 2), mat("Flat", rng.choice(far))))
    tower = mat("Flat", "7DA4BF")
    city += [tube("ponte", 3, 20, (20, 76, 10), tower, seg=28), tube("sign", 3.15, 2.4, (20, 76, 19.6), mat("Flat", "D9564F"), seg=28)]
    city += [tube("hillbrow", r, h, (-9, 76, z), tower, top=t) for r, h, z, t in ((0.9, 24, 12, 0.9), (1.8, 3.4, 23, 2.6), (1.8, 2, 26, 1.8), (0.25, 7, 30, 0.1))]
    join("City", city, (0, 0, 0))


# ---- export -----------------------------------------------------------------
def build(name, make):
    before = set(scene.collection.all_objects)
    make()
    marker()
    made = [o for o in scene.collection.all_objects if o not in before]
    for o in bpy.context.selected_objects:
        o.select_set(False)
    for o in made:
        if o.type == "MESH" and not o.data.shape_keys:
            bm = bmesh.new()
            bm.from_mesh(o.data)
            if o.name not in ("Beam",) and not o.name.startswith("Wall"):
                bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
            bm.to_mesh(o.data)
            bm.free()
        o.select_set(True)
    out = os.path.join(QUEST, "Models", name + ".fbx")
    os.makedirs(os.path.dirname(out), exist_ok=True)
    bpy.ops.export_scene.fbx(filepath=out, use_selection=True, object_types={"MESH", "EMPTY"}, apply_scale_options="FBX_SCALE_UNITS",
                             axis_forward="-Z", axis_up="Y", mesh_smooth_type="FACE", bake_anim=False, add_leaf_bones=False)
    tris = sum(len(p.vertices) - 2 for o in made if o.type == "MESH" for p in o.data.polygons)
    print(f"{name}: {len(made)} parts, {tris} triangles, {os.path.getsize(out) // 1024} KB")
    group = bpy.data.objects.new(name, None)        # kept only for the preview
    scene.collection.objects.link(group)
    for o in made:
        o.name = f"{name}.{o.name}"
        o.parent = group
    return group, {o.name.split(".")[1]: o for o in made}


def preview(path, models):
    def move(name, x, turn=0):
        models[name][0].location.x, models[name][0].rotation_euler.z = x, turn
    move("Taxi", 0.3)
    move("Bakkie", 0.3, math.pi)
    for name in ("Taxi", "Bakkie"):                 # show the fold at the moment of impact
        for part in ("Nose", "NoseTrim"):
            o = models[name][1][part]
            o.scale.x = 0.55
            if part == "NoseTrim":
                o.location.x -= 0.54
        models[name][1]["Nose"].data.shape_keys.key_blocks["Crumple"].value = 0.8
    move("Taxi", 0.54)
    move("Bakkie", -0.54, math.pi)
    models["Hatch"][0].location = (-9.5, 0, 0)
    models["Drone"][0].location = (2.2, 0, 4.7)
    for part in ("Wall", "Foam", "FoamBack"):
        models["Yard"][1][part].hide_render = part != "Wall"
    models["Yard"][1]["Wall"].location.x = 9
    models["Yard"][1]["Board"].location.x = -4.4
    models["Drone"][1]["Beam"].hide_render = True
    cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam"))
    scene.collection.objects.link(cam)
    cam.location, cam.data.lens, cam.data.clip_end = (3.4, -17, 4.6), 38, 400
    cam.rotation_euler = (Vector((0.2, 0, 2.0)) - cam.location).to_track_quat("-Z", "Y").to_euler()
    scene.camera = cam
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN"))
    sun.data.energy, sun.data.angle, sun.rotation_euler = 3.2, 0.03, (math.radians(48), 0, math.radians(-34))
    scene.collection.objects.link(sun)
    scene.world = bpy.data.worlds.new("Sky")
    scene.world.use_nodes = True
    bg = next(n for n in scene.world.node_tree.nodes if n.type == "BACKGROUND")
    bg.inputs[0].default_value, bg.inputs[1].default_value = (0.25, 0.55, 0.9, 1), 0.9
    scene.render.engine, scene.cycles.samples, scene.cycles.use_denoising = "CYCLES", 48, False
    scene.view_settings.view_transform = "Standard"
    scene.render.resolution_x, scene.render.resolution_y, scene.render.filepath = 1440, 760, os.path.abspath(path)
    bpy.ops.render.render(write_still=True)


args = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else sys.argv[1:]
MODELS = {n: build(n, f) for n, f in (("Taxi", taxi), ("Hatch", hatch), ("Bakkie", bakkie), ("Drone", drone), ("Yard", yard))}
if "--preview" in args:
    preview(args[args.index("--preview") + 1], MODELS)
