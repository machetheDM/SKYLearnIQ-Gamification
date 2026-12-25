"""Adds the mathematical signs and Greek letters that Barlow lacks to the lab's fonts, and writes the width of every
character for the lab's own layout of mathematics (Core/Lab/Maths/Widths.g.cs). Safe to run again.

The new shapes come from Noto Sans and Noto Sans Math, which have the same SIL Open Font License as Barlow.
Needs: pip install fonttools, and the two npm packages unpacked in one folder:
    npm pack @fontsource/noto-sans @fontsource/noto-sans-math      (then unpack each into its own folder)
Use:   python blender/add_math_glyphs.py <that folder>
"""
import glob
import os
import sys

from fontTools.pens.recordingPen import DecomposingRecordingPen
from fontTools.pens.transformPen import TransformPen
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.ttLib import TTFont

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "unity", "Assets", "Quest")
FONTS = os.path.join(ROOT, "Resources", "Quest", "Fonts")
GREEK, SIGNS = "αβγδεφωσρψ", "∠∴∈∉ℝℤℕℚ∪∩∅⇒⇔≅△"


def find(name):
    found = glob.glob(os.path.join(sys.argv[1], "**", name), recursive=True)
    if not found:
        sys.exit(name + " was not found")
    return TTFont(found[0])


def add(font, source, chars, scale):
    cmap, theirs, glyphs, added = font.getBestCmap(), source.getBestCmap(), source.getGlyphSet(), ""
    for ch in chars:
        if ord(ch) in cmap:
            continue
        name, pen, flat = f"uni{ord(ch):04X}", TTGlyphPen(None), DecomposingRecordingPen(glyphs)
        glyphs[theirs[ord(ch)]].draw(flat)
        flat.replay(TransformPen(pen, (scale, 0, 0, scale, 0, 0)))
        glyph = pen.glyph()
        font.setGlyphOrder(font.getGlyphOrder() + [name])
        font["glyf"][name] = glyph
        glyph.recalcBounds(font["glyf"])
        font["hmtx"][name] = (round(source["hmtx"][theirs[ord(ch)]][0] * scale), int(getattr(glyph, "xMin", 0)))
        if "GDEF" in font and getattr(font["GDEF"].table, "GlyphClassDef", None):
            font["GDEF"].table.GlyphClassDef.classDefs[name] = 1
        for table in font["cmap"].tables:
            if table.isUnicode():
                table.cmap[ord(ch)] = name
        added += ch
    return added


signs = find("noto-sans-math-latin-400-normal.woff")
rows = []
for file, weight in (("Barlow-Medium", 500), ("Barlow-Bold", 700), ("BarlowCondensed-Bold", 700)):
    path = os.path.join(FONTS, file + ".ttf")
    font, greek = TTFont(path), find(f"noto-sans-greek-{weight}-normal.woff")
    new = add(font, greek, GREEK, 0.95) + add(font, signs, SIGNS, 0.95)
    if new:
        font.save(path)
    print(file, "added", new or "nothing")
    if "Condensed" not in file:
        cmap = font.getBestCmap()
        wide = {}
        for code in sorted(cmap):
            if code >= 32 and code != 0xFEFF and code < 0xD800:
                wide.setdefault(font["hmtx"][cmap[code]][0], []).append(code)
        rows.append((file.split("-")[1], wide))

with open(os.path.join(ROOT, "Core", "Lab", "Maths", "Widths.g.cs"), "w", encoding="utf8", newline="\n") as out:
    out.write("// Made by blender/add_math_glyphs.py from the lab's fonts. Do not edit.\nnamespace Quest.Lab\n{\n    static partial class Widths\n    {\n")
    for name, wide in rows:
        out.write(f"        // Each item is a width in thousandths of the letter size, then the characters that have it.\n        const string {name}Table = \n")
        items = [f"{w}:" + " ".join(f"{c:x}" for c in codes) for w, codes in sorted(wide.items())]
        out.write(" +\n".join('            "' + i + ';"' for i in items) + ";\n")
    out.write("    }\n}\n")
