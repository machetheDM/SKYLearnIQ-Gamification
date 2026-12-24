"""Models that only the electrostatics exam problems need. See docs/lab-authoring.md."""
from shapes import *  # noqa: F401,F403
from lab.kit import *  # noqa: F401,F403

PLASTIC, FELT = mat("Paint", "F2E9D0"), mat("Matte", "2F5D50")


@model
def ElectrostaticsSphere():
    """A small metal sphere with its centre at the origin. The code colours it by its charge."""
    from_bmesh("Ball", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=28, v_segments=18, radius=0.36), mat("Paint", "C9CED6"), smooth=True)


@model
def ElectrostaticsFoam():
    """A light polystyrene ball with its centre at the origin."""
    from_bmesh("Ball", lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=28, v_segments=18, radius=0.3), mat("Matte", "F4F4EE"), smooth=True)


@model
def ElectrostaticsStand():
    """An insulating plastic stand. The rod is 1 unit long and starts at z = 0, so the code can stretch it."""
    lathe("Base", [(0, 0), (0.52, 0), (0.52, 0.07), (0.46, 0.12), (0.12, 0.14), (0.12, 0.26), (0, 0.26)], DARK, seg=36, smooth=False)
    tube("Rod", 0.055, 1, (0, 0, 0.5), PLASTIC, seg=16)
    join("Rod", [bpy.data.objects["Rod"]], (0, 0, 0))


@model
def ElectrostaticsFrame():
    """A wooden frame for hanging things from. The underside of the beam is at z = 6."""
    wood = mat("Matte", "A9794A")
    parts = [box("beam", (8.6, 0.6, 0.36), (0, 0, 6.18), wood, 0.04)]
    for x in (-4.05, 4.05):
        parts += [box("post", (0.3, 0.34, 6.0), (x, 0, 3.0), wood, 0.03), box("foot", (0.55, 1.9, 0.16), (x, 0, 0.08), mat("Matte", "8A5F38"), 0.03)]
        parts.append(side_profile("brace", [(x, 5.2), (x, 5.45), (x - math.copysign(0.75, x), 6.05), (x - math.copysign(0.95, x), 6.05)] if x < 0 else [(x, 5.45), (x, 5.2), (x - 0.95, 6.05), (x - 0.75, 6.05)], 0.16, wood, bevel=0.01))
    join("Frame", parts)


@model
def ElectrostaticsHook():
    """A brass cup hook. The thread hangs from the origin."""
    ring = [(0.075 * math.sin(math.radians(a)), 0, 0.075 - 0.075 * math.cos(math.radians(a))) for a in range(-120, 181, 20)]
    join("Hook", [pipe("ring", ring, 0.02, BRASS, seg=8), tube("shank", 0.022, 0.16, (0, 0, 0.21), BRASS, seg=10), tube("plate", 0.09, 0.03, (0, 0, 0.285), BRASS, seg=16)])


@model
def ElectrostaticsProbe():
    """A tiny charged ball on a thin insulating handle that comes from above and behind. The ball is at the origin."""
    ball("Ball", 0.13, (0, 0, 0), mat("Paint", "FACC15"))
    handle = Vector((0, 1.25, 1.55))
    join("Handle", [pipe("rod", [handle * 0.06, handle], 0.022, PLASTIC, seg=10), pipe("grip", [handle, handle * 1.42], 0.07, DARK, seg=14)])


@model
def ElectrostaticsMat():
    """A rubber mat that covers the middle of the bench."""
    join("Mat", [box("mat", (10.4, 3.4, 0.06), (0, 0, 0.03), FELT, 0.02), box("edge", (10.6, 3.6, 0.03), (0, 0, 0.015), mat("Matte", "24463D"))])


@model
def ElectrostaticsBoard():
    """A white board with a grid, lying flat, and a compass rose for directions."""
    parts = [box("board", (9.4, 7.4, 0.08), (0, 0, 0.04), mat("Matte", "F8FAFC"), 0.02), box("rim", (9.7, 7.7, 0.05), (0, 0, 0.025), mat("Paint", "475569"), 0.02)]
    line = mat("Matte", "D3DCE6")
    parts += [box("g", (0.02, 7.2, 0.01), (x, 0, 0.082), line) for x in range(-4, 5)]
    parts += [box("g", (9.2, 0.02, 0.01), (0, y, 0.082), line) for y in range(-3, 4)]
    join("Board", parts)


@model
def ElectrostaticsMeter():
    """An electric field meter: a sensor on a stalk, with its middle at (0, 0, 2.2), and a display."""
    body = mat("Paint", "1F2937")
    join("Body", [box("case", (1.9, 0.75, 1.02), (0, -0.55, 0.56), body, 0.07), box("face", (1.62, 0.03, 0.56), (0, -0.93, 0.66), mat("Flat", "D9F2DC"), 0.0),
                  tube("knob", 0.09, 0.06, (0.62, -0.94, 0.24), YELLOW, "Y", 18), box("shoe", (0.9, 0.9, 0.08), (0, 0, 0.04), DARK, 0.02)])
    join("Sensor", [tube("stalk", 0.05, 1.1, (0, 0, 1.5), PLASTIC, seg=14), tube("plate", 0.15, 0.06, (0, 0, 2.05), STEEL, seg=20), ball("tip", 0.1, (0, 0, 2.2), mat("Paint", "FACC15"))])
    anchor("Display", 0, -0.96, 0.66)
    anchor("Tip", 0, 0, 2.2)


@model
def ElectrostaticsTrack():
    """A track with a scale along its front edge. The scale starts at x = 0 and is 8 units long."""
    parts = [box("track", (9.4, 0.5, 0.1), (4.2, 0.0, 0.05), mat("Metal", "AEB6C1"), 0.02), box("scale", (8.4, 0.3, 0.06), (4.0, -1.35, 0.03), YELLOW, 0.01)]
    parts += [box("m", (0.02, 0.18 if i % 5 == 0 else 0.1, 0.01), (i * 0.2, -1.29 + (0 if i % 5 == 0 else 0.04), 0.063), BLACK) for i in range(41)]
    join("Track", parts)
