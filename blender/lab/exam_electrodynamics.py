"""Models that only the electrodynamics exam problems need. See docs/lab-authoring.md."""
from shapes import *  # noqa: F401,F403
from shapes import finish, scene
from lab.kit import *  # noqa: F401,F403
from lab.kit import _now  # noqa: F401
import bpy

AXLE = 1.85                                 # the height of the lab's Brush model
PLAIN, SILVER, COPPERY = mat("Paint", "8A94A3"), mat("Metal", "D7DDE5"), mat("Metal", "D9731A")


@model
def ElectrodynamicsFrame():
    """An open machine for looking into: a base, two magnet poles far apart, and a bearing at the back only.
    Colour the parts PoleL and PoleR. Show one of LeftN, LeftS and one of RightN, RightS, or none for unknown poles."""
    wood = mat("Matte", "C49A66")
    join("Base", [box("board", (5.7, 5.5, 0.16), (0, -0.5, 0.08), wood, 0.03), *[box("foot", (1.0, 1.5, 1.0), (s * 2.14, 0.1, 0.66), mat("Metal", "6B7683"), 0.03) for s in (-1, 1)]])
    parts = [box("post", (0.5, 0.36, AXLE - 0.3), (0, 1.9, (AXLE - 0.3) / 2 + 0.1), STEEL, 0.03), box("block", (0.66, 0.62, 0.62), (0, 1.9, AXLE), STEEL, 0.05), tube("bearing", 0.17, 0.7, (0, 1.9, AXLE), BRASS, "Y", 24)]
    join("Bearing", parts)
    r = 1.62
    arc = [(r * math.cos(math.radians(a)), r * math.sin(math.radians(a))) for a in range(-24, 25, 6)]
    for s, name in ((-1, "L"), (1, "R")):
        outline = [(s * x, AXLE + z) for x, z in arc] + [(s * 2.62, AXLE + 0.7), (s * 2.62, AXLE - 0.7)]
        side_profile("Pole" + name, outline, 2.0, PLAIN, bevel=0.03, at=(0, 0.1, 0))
        for letter in "NS":
            word = "Left" if s < 0 else "Right"
            join(word + letter, [lettering("front", letter, 0.8, (s * 2.1, -0.912, AXLE - 0.02), WHITE)])


@model
def ElectrodynamicsCoil():
    """One thick loop: half of it copper (SideA, on the left) and half of it silver (SideB). The middle is at the origin and the axle lies along y.
    Each end runs forward to its own ring: A to the ring at 2,0 and B to the ring at 2,4."""
    w, l, r = 1.22, 1.15, 0.075
    pipe("SideA", bend([(-0.15, -2.06, 0), (-0.15, -l, 0), (-w, -l, 0), (-w, l, 0), (0, l, 0)], 0.16, 4), r, COPPERY, 12)
    pipe("SideB", bend([(0.15, -2.46, 0), (0.15, -l, 0), (w, -l, 0), (w, l, 0), (0, l, 0)], 0.16, 4), r, SILVER, 12)
    join("Axle", [tube("axle", 0.05, 4.0, (0, 0.0, 0), STEEL, "Y", 12), tube("nose", 0.05, 0.9, (0, -2.15, 0), STEEL, "Y", 12), tube("hub", 0.11, 0.14, (0, l, 0), BLACK, "Y", 16)])
    anchor("A", -w, 0, 0)
    anchor("B", w, 0, 0)


# ---- hands for the left-hand and right-hand rules
def hand(right):
    """First finger away from the viewer, thumb up, and the second finger out of the palm: left for a right hand."""
    m = 1 if right else -1
    skin, before = mat("Matte", "A9714B"), set(scene.collection.all_objects)

    def limb(points, radii):
        for (a, ra), (b, rb) in zip(zip(points, radii), list(zip(points, radii))[1:]):
            a, b = Vector(a), Vector(b)
            n = max(2, int((b - a).length / 0.05))
            for i in range(n + 1):
                t = i / n
                c = a.lerp(b, t)
                ball("b", ra + (rb - ra) * t, (c.x * m, c.y, c.z), skin)
    # palm: from the knuckles at y = 0 back to the wrist
    for z in (0.1, -0.02, -0.14, -0.26, -0.36):
        limb([(0, 0, z), (0.02, -0.55, z * 0.72 - 0.04)], [0.115, 0.13])
    limb([(0.02, -0.55, -0.1), (0.02, -0.95, -0.1)], [0.17, 0.155])
    limb([(0.02, -0.55, -0.02), (0.02, -0.95, -0.06)], [0.15, 0.14])
    limb([(0, 0, 0.12), (0, 0.4, 0.13), (0, 0.78, 0.13)], [0.108, 0.098, 0.08])                      # first finger
    limb([(-0.02, 0.02, -0.03), (-0.1, 0.1, -0.03), (-0.5, 0.12, -0.03), (-0.84, 0.12, -0.03)], [0.11, 0.105, 0.098, 0.08])      # second finger
    for z in (-0.19, -0.345):
        limb([(0, 0, z), (-0.06, 0.13, z), (-0.32, 0.12, z), (-0.36, -0.08, z), (-0.16, -0.16, z)], [0.1, 0.1, 0.09, 0.085, 0.08])   # two fingers curled in
    limb([(0, -0.42, 0.04), (-0.03, -0.32, 0.24), (-0.03, -0.3, 0.5), (-0.03, -0.3, 0.8)], [0.13, 0.12, 0.1, 0.085])               # thumb
    balls = [o for o in scene.collection.all_objects if o not in before]
    whole = join("Skin", balls)
    for kind, name in (("REMESH", "a"), ("SMOOTH", "b"), ("DECIMATE", "c")):
        mod = whole.modifiers.new(name, kind)
        if kind == "REMESH":
            mod.mode, mod.voxel_size = "VOXEL", 0.034
        elif kind == "SMOOTH":
            mod.factor, mod.iterations = 0.6, 7
        else:
            mod.ratio = 0.42
    bpy.context.view_layer.update()
    me = bpy.data.meshes.new_from_object(whole.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    me.transform(whole.matrix_world)
    old = whole.data
    bpy.data.objects.remove(whole)
    bpy.data.meshes.remove(old)
    me.materials.clear()
    skinned = finish("tmp", me, skin, smooth=True)
    skinned.name = "Hand"
    nail = mat("Matte", "E3B79B")
    nails = [box("nail", (0.03, 0.13, 0.09), (0.0, 0, 0), nail, 0.012) for _ in range(1)]
    nails[0].data.transform(Matrix.Translation((0.075 * m, 0.76, 0.14)))
    nails.append(box("nail", (0.13, 0.03, 0.09), (0, 0, 0), nail, 0.012))
    nails[1].data.transform(Matrix.Translation((-0.82 * m, 0.193, -0.03)))
    nails.append(box("nail", (0.03, 0.09, 0.13), (0, 0, 0), nail, 0.012))
    nails[2].data.transform(Matrix.Translation((0.045 * m, -0.3, 0.77)))
    join("Nails", nails)
    cuff = tube("cuff", 0.25, 0.3, (0.02 * m, -1.05, -0.09), mat("Matte", "1E3A8A"), "Y", 24)
    edge = tube("edge", 0.262, 0.06, (0.02 * m, -0.9, -0.09), WHITE, "Y", 24)
    join("Cuff", [cuff, edge])
    anchor("Thumb", -0.03 * m, -0.3, 0.88)
    anchor("First", 0, 0.86, 0.13)
    anchor("Second", -0.92 * m, 0.12, -0.03)


@model
def ElectrodynamicsRightHand():
    """Fleming's right hand, for a generator"""
    hand(True)


@model
def ElectrodynamicsLeftHand():
    """Fleming's left hand, for a motor"""
    hand(False)


@model
def ElectrodynamicsBoard():
    """A wide screen on two legs, for a graph. The middle of the screen, 5,3 by 2,5, is at the anchor Screen."""
    join("Screen", [box("case", (5.7, 0.14, 2.9), (0, 0.09, 0), mat("Paint", "334155"), 0.05), box("face", (5.46, 0.02, 2.66), (0, 0.015, 0), mat("Flat", "F8FAFC"))])
    join("Legs", [box("leg", (0.14, 0.12, 5), (s * 2.1, 0.24, -2.5), STEEL, 0.02) for s in (-1, 1)])
    anchor("Screen", 0, 0, 0)
