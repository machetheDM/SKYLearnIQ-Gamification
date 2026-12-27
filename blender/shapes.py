"""Shapes, materials and export shared by build_models.py and build_lab.py.

Layout: +X is right (or forward), +Y is away from the camera, Z is up. Unity and the lab code call these x, z and y.
A material is called <kind>_<colour>, and the game reads the look from that name. Kinds: Paint, Matte, Metal,
Glass (dark window), Clear (laboratory glass), Glow, Flat, Beam, Dummy.
"""
import math
import os
import random

import bpy  # first: it makes the other Blender modules available
import bmesh
from mathutils import Matrix, Vector

HERE = os.path.dirname(os.path.abspath(__file__))
QUEST = os.path.join(HERE, "..", "unity", "Assets", "Quest", "Resources", "Quest")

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
    b.inputs["Roughness"].default_value = {"Paint": 0.3, "Glass": 0.1, "Clear": 0.05, "Metal": 0.35}.get(kind, 0.85)
    b.inputs["Metallic"].default_value = 0.7 if kind == "Metal" else 0
    if kind in ("Glass", "Clear"):
        b.inputs["Alpha"].default_value = 0.35 if kind == "Glass" else 0.2
    if kind in ("Glow", "Flat"):
        b.inputs["Emission Color"].default_value = (*rgb, 1)
        b.inputs["Emission Strength"].default_value = 0.8
    m.diffuse_color = (*rgb, 0.35 if kind in ("Glass", "Clear") else 1)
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
        if axis == "X":
            bmesh.ops.rotate(bm, matrix=Matrix.Rotation(math.pi / 2, 3, "Y"), verts=bm.verts)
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


def marker():
    """Lets Unity find the +X direction however the FBX axes were converted."""
    e = bpy.data.objects.new("AxisX", None)
    e.location = (1, 0, 0)
    scene.collection.objects.link(e)


# ---- export -----------------------------------------------------------------
def build(name, make, folder="", glb=None):
    """Build one model and export it for Unity, and for the browser when glb names a folder."""
    before = set(scene.collection.all_objects)
    make()
    marker()
    made = [o for o in scene.collection.all_objects if o not in before]
    again = [o.name for o in made if "." in o.name]
    assert not again, f"{name} has parts with the same name: {again}"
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
    out = os.path.join(QUEST, "Models", folder, name + ".fbx")
    os.makedirs(os.path.dirname(out), exist_ok=True)
    bpy.ops.export_scene.fbx(filepath=out, use_selection=True, object_types={"MESH", "EMPTY"}, apply_scale_options="FBX_SCALE_UNITS",
                             axis_forward="-Z", axis_up="Y", mesh_smooth_type="FACE", bake_anim=False, add_leaf_bones=False)
    if glb:
        os.makedirs(glb, exist_ok=True)
        bpy.ops.export_scene.gltf(filepath=os.path.join(glb, name + ".glb"), use_selection=True, export_apply=False,
                                  export_animations=False, export_texcoords=False, export_yup=True)
    tris = sum(len(p.vertices) - 2 for o in made if o.type == "MESH" for p in o.data.polygons)
    print(f"{name}: {len(made)} parts, {tris} triangles, {os.path.getsize(out) // 1024} KB")
    group = bpy.data.objects.new("Preview " + name, None)        # kept only for the preview
    scene.collection.objects.link(group)
    for o in made:
        o.name = f"{name}.{o.name}"
        o.parent = group
    return group, {o.name.split(".")[1]: o for o in made}
