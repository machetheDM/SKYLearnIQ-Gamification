"""Adds the science symbols that Barlow lacks, so that m·s⁻¹, H₂O, Φ and ⇌ look right in Unity and in the browser on
every phone. It is safe to run again: symbols that a font already has are left alone.

Needs: pip install fonttools
Use:   python blender/add_font_glyphs.py            (changes the fonts in unity/Assets/Quest/Resources/Quest/Fonts)
"""
import glob
import math
import os

from fontTools.pens.boundsPen import BoundsPen
from fontTools.pens.recordingPen import DecomposingRecordingPen
from fontTools.pens.reverseContourPen import ReverseContourPen
from fontTools.pens.transformPen import TransformPen
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.ttLib import TTFont

FONTS = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "unity", "Assets", "Quest", "Resources", "Quest", "Fonts")


class Patch:
    def __init__(self, path):
        self.path, self.font = path, TTFont(path)
        self.cmap, self.glyphs = dict(self.font.getBestCmap()), self.font.getGlyphSet()
        self.added = []

    def box(self, ch):
        pen = BoundsPen(self.glyphs)
        self.glyphs[self.cmap[ord(ch)]].draw(pen)
        return pen.bounds

    def wide(self, ch):
        return self.font["hmtx"][self.cmap[ord(ch)]][0]

    def add(self, ch, width, *draw):
        """draw: functions that take a pen."""
        if ord(ch) in self.cmap:
            return
        name, pen = f"uni{ord(ch):04X}", TTGlyphPen(None)
        for d in draw:
            d(pen)
        glyph = pen.glyph()
        self.font.setGlyphOrder(self.font.getGlyphOrder() + [name])
        self.font["glyf"][name] = glyph
        glyph.recalcBounds(self.font["glyf"])
        self.font["hmtx"][name] = (int(width), int(getattr(glyph, "xMin", 0)))
        if "GDEF" in self.font and getattr(self.font["GDEF"].table, "GlyphClassDef", None):
            self.font["GDEF"].table.GlyphClassDef.classDefs[name] = 1
        self.link(ch, name)
        self.added.append(ch)

    def link(self, ch, name):
        for table in self.font["cmap"].tables:
            if table.isUnicode():
                table.cmap[ord(ch)] = name

    def copy(self, ch, sx=1, sy=1, dx=0, dy=0):
        def draw(pen):
            out = ReverseContourPen(pen) if sx * sy < 0 else pen
            flat = DecomposingRecordingPen(self.glyphs)         # some digits are built from other glyphs
            self.glyphs[self.cmap[ord(ch)]].draw(flat)
            flat.replay(TransformPen(out, (sx, 0, 0, sy, dx, dy)))
        return draw


def shape(*points):
    """A filled polygon. Corners go clockwise."""
    points = [(round(x), round(y)) for x, y in points]

    def draw(pen):
        pen.moveTo(points[0])
        for p in points[1:]:
            pen.lineTo(p)
        pen.closePath()
    return draw


def bar(x0, y0, x1, y1):
    return shape((x0, y0), (x0, y1), (x1, y1), (x1, y0))


def patch(path):
    f = Patch(path)
    stroke = f.box("−")[3] - f.box("−")[1]
    middle, cap = (f.box("−")[3] + f.box("−")[1]) / 2, f.box("H")[3]

    # ---- raised and lowered signs. The superscript one sets the size and height.
    up = f.box("¹")
    tall = up[3] - up[1]
    k = tall / (f.box("0")[3] - f.box("0")[1])
    small = min(1, k * 1.12)
    if ord("⁰") not in f.cmap:
        f.add("⁰", f.wide("0") * small, f.copy("0", small, k, 0, up[1] - f.box("0")[1] * k))
    centre = (up[1] + up[3]) / 2
    drop = -up[1] - tall * 0.3                  # lowered digits hang a little below the line
    for low, high in zip("₀₁₂₃₄₅₆₇₈₉", "⁰¹²³⁴⁵⁶⁷⁸⁹"):
        if high == "⁰":
            f.add(low, f.wide("0") * small, f.copy("0", small, k, 0, up[1] - f.box("0")[1] * k + drop))
        else:
            f.add(low, f.wide(high), f.copy(high, dy=drop))
    s = 0.62
    for ch, base, dy in (("⁻", "−", 0), ("⁺", "+", 0), ("₋", "−", drop), ("₊", "+", drop)):
        f.add(ch, f.wide(base) * s, f.copy(base, s, s, 0, centre - (f.box(base)[1] + f.box(base)[3]) / 2 * s + dy))
    f.add("ₙ", f.wide("n") * small, f.copy("n", small, k, 0, up[1] + drop))

    # ---- Greek
    if ord("Σ") not in f.cmap:
        f.link("Σ", f.cmap[ord("∑")])
    o = f.box("O")
    stem = stroke * 0.5                          # half the upright of Φ; the round part is widened so that it stays open
    grow = max(1, (stem * 2 + (o[2] - o[0]) * 0.92) / (o[2] - o[0]) if o[2] - o[0] > stroke * 6 else 1.5)
    mid = f.wide("O") * grow / 2
    f.add("Φ", mid * 2, f.copy("O", grow, 0.74, 0, (cap - (o[1] + o[3]) * 0.74) / 2), bar(mid - stem, 0, mid + stem, cap))
    zero = f.box("0")
    f.add("θ", f.wide("0"), f.copy("0"), bar(zero[0] + stroke * 0.5, (zero[1] + zero[3]) / 2 - stroke / 2, zero[2] - stroke * 0.5, (zero[1] + zero[3]) / 2 + stroke / 2))
    y = f.box("y")
    f.add("λ", f.wide("y"), f.copy("y", 1, -1, 0, y[3]))

    # ---- arrows and signs
    w = f.wide("O") * 1.3
    a, b, half, head = w * 0.08, w * 0.92, stroke / 2, stroke * 2.1

    def arrow(x0, x1, at, h=head, t=half):
        """From x0 to x1, either way."""
        d = 1 if x1 > x0 else -1
        pts = [(x0, at - t), (x0, at + t), (x1 - d * h, at + t), (x1 - d * h, at + h), (x1, at), (x1 - d * h, at - h), (x1 - d * h, at - t)]
        return shape(*(pts if d > 0 else pts[::-1]))

    def turned(y0, y1, at):
        d = 1 if y1 > y0 else -1
        pts = [(at - half, y0), (at - half, y1 - d * head), (at - head, y1 - d * head), (at, y1), (at + head, y1 - d * head), (at + half, y1 - d * head), (at + half, y0)]
        return shape(*(pts if d > 0 else pts[::-1]))

    f.add("→", w, arrow(a, b, middle))
    f.add("←", w, arrow(b, a, middle))
    f.add("↑", head * 2.8, turned(0, cap, head * 1.4))
    f.add("↓", head * 2.8, turned(cap, 0, head * 1.4))

    def harpoon(x0, x1, at, side):
        d = 1 if x1 > x0 else -1
        t = half * 0.8
        pts = [(x0, at - t * side), (x0, at + t * side), (x1 - d * head, at + t * side), (x1 - d * head * 1.15, at + head * side), (x1, at - t * side)]
        return shape(*(pts if d * side > 0 else pts[::-1]))

    gap = stroke * 0.95
    f.add("⇌", w * 1.1, harpoon(a, b * 1.1, middle + gap, 1), harpoon(b * 1.1, a, middle - gap, -1))
    e = f.box("=")
    pitch = stroke * 1.9
    f.add("≡", f.wide("="), *[bar(e[0], middle + i * pitch - half, e[2], middle + i * pitch + half) for i in (-1, 0, 1)])
    f.add("∥", stroke * 5.4, bar(stroke * 1.1, 0, stroke * 2.1, cap), bar(stroke * 3.3, 0, stroke * 4.3, cap))
    f.add("⊥", f.wide("="), bar(e[0], 0, e[2], stroke), bar((e[0] + e[2]) / 2 - half, 0, (e[0] + e[2]) / 2 + half, cap))
    # "Proportional to" is a figure of eight whose right-hand loop is open.
    wide, tall8, line = max(f.wide("="), stroke * 7), stroke * 1.9, []
    for i in range(41):
        u = math.radians(45 + 270 * i / 40)
        x, y = wide * 0.58 + wide * 0.45 * math.cos(u), middle + tall8 * math.sin(2 * u)
        dx, dy = -wide * 0.45 * math.sin(u), 2 * tall8 * math.cos(2 * u)
        n = math.hypot(dx, dy)
        line.append((x, y, -dy / n * half * 0.8, dx / n * half * 0.8))
    f.add("∝", wide, shape(*([(x - a, y - b) for x, y, a, b in line] + [(x + a, y + b) for x, y, a, b in reversed(line)])))
    f.font.save(path)
    print(os.path.basename(path), "added", "".join(f.added) or "nothing")


for path in sorted(glob.glob(os.path.join(FONTS, "*.ttf"))):
    patch(path)
