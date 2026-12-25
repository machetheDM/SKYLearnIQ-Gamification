"""Builds the virtual laboratory's apparatus for Unity (FBX) and the browser (GLB).

All of it:     blender --background --python blender/build_lab.py
Some of it:    ... build_lab.py -- acids common          (file names in blender/lab)
Contact sheet: ... build_lab.py -- acids --preview out.png [--only Burette,Flask]

It also writes Core/Lab/Kit/Kit_<file>.g.cs: every model's parts, anchors and inside shape. Don't edit those files.
"""
import importlib
import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from shapes import *  # noqa: E402,F403
from lab import kit  # noqa: E402

FILES = ["common", "mechanics", "waves", "electricity", "organic", "rates_equilibrium", "acids", "electrochem"] + ["atp_" + t for t in ("forces", "motion", "matter", "organic", "change", "ions")] + ["exam_" + t for t in (
    "newton", "projectile", "momentum", "energy", "waves", "electrostatics", "circuits", "electrodynamics", "organic", "rates_equilibrium", "acids", "electrochem")] + [kind + t for kind in ("maths_", "maths_exam_") for t in (
    "algebra", "patterns", "functions", "finance", "calculus", "probability", "statistics", "analytical", "trigonometry", "euclid")]
CORE = os.path.join(HERE, "..", "unity", "Assets", "Quest", "Core", "Lab", "Kit")
GLB = os.path.join(HERE, "..", "web", "lab", "models")

args = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else sys.argv[1:]
def option(name):
    if name not in args:
        return None
    i = args.index(name)
    value = args[i + 1]
    del args[i:i + 2]
    return value
sheet, only = option("--preview"), option("--only")
wanted, groups = args or FILES, []


def pascal(s):
    return "".join(w.capitalize() for w in s.split("_"))


def num(v):
    return f"{v:.4g}"


for file in wanted:
    kit.MODELS.clear()
    importlib.import_module("lab." + file)
    rows = []
    for name, make in kit.MODELS.items():
        def run(name=name, make=make):
            kit.begin(name)
            make()
        group, parts = build(name, run, "Lab", GLB)
        facts = kit.FACTS[name]
        names = sorted(p for p in parts if p != "AxisX")
        anchors = ", ".join(f'["{k}"] = new V3({num(x)}, {num(z)}, {num(y)})' for k, (x, y, z) in facts["anchors"].items())
        inner = ", ".join(num(v) for rz in facts["inner"] for v in rz)
        rows.append(f'            new Model("{name}", new[] {{ {", ".join(chr(34) + p + chr(34) for p in names)} }}, new Dictionary<string, V3> {{ {anchors} }}, new double[] {{ {inner} }}),')
        groups.append((name, group, parts))
    os.makedirs(CORE, exist_ok=True)
    with open(os.path.join(CORE, f"Kit_{file}.g.cs"), "w") as f:
        f.write("// Written by blender/build_lab.py. Do not edit.\nusing System.Collections.Generic;\n\nnamespace Quest.Lab\n{\n"
                f"    static class Kit{pascal(file)}\n    {{\n        public static readonly Model[] All =\n        {{\n" + "\n".join(rows) + "\n        };\n    }\n}\n")

if sheet:
    show = [g for g in groups if g[0] != "Bench" and (not only or g[0] in only.split(","))]
    for name, group, parts in groups:
        for o in parts.values():
            o.hide_render = (name, group, parts) not in show
    x = 0
    for name, group, parts in show:
        xs = [(o.matrix_world @ v.co).x for o in parts.values() if o.type == "MESH" for v in o.data.vertices]
        group.location.x = x - min(xs)
        x += max(xs) - min(xs) + 0.5
    top = max((o.matrix_world @ v.co).z for _, _, parts in show for o in parts.values() if o.type == "MESH" for v in o.data.vertices)
    ground = box("ground", (400, 400, 0.02), (0, 0, -0.06), mat("Matte", "8FA3AD"))
    cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam"))
    scene.collection.objects.link(cam)
    scene.camera, cam.data.type = cam, "ORTHO"
    cam.data.ortho_scale, middle = x + 0.3, Vector((x / 2 - 0.25, 0, top / 2))
    cam.location = middle + Vector((0, -30, 8))
    cam.rotation_euler = (middle - cam.location).to_track_quat("-Z", "Y").to_euler()
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN"))
    sun.data.energy, sun.rotation_euler = 3, (math.radians(45), 0, math.radians(-30))
    scene.collection.objects.link(sun)
    scene.world = bpy.data.worlds.new("Sky")
    scene.world.color = (0.8, 0.85, 0.9)
    scene.render.engine, scene.cycles.samples, scene.cycles.use_denoising = "CYCLES", 24, False
    scene.view_settings.view_transform = "Standard"
    scene.render.resolution_x, scene.render.resolution_y, scene.render.filepath = 1600, min(1600, int(1600 * (top + 0.8) / (x + 0.3))), os.path.abspath(sheet)
    bpy.ops.render.render(write_still=True)
