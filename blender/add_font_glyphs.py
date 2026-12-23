"""Add the superscript minus and capital sigma that Barlow lacks, so units such as
m·s⁻¹ and Σp show correctly in Unity on every phone. Needs: pip install fonttools
Use: python add_font_glyphs.py source.ttf output.ttf"""
import sys
from fontTools.pens.transformPen import TransformPen
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.ttLib import TTFont

font = TTFont(sys.argv[1])
cmap, glyphs = font.getBestCmap(), font.getGlyphSet()
one = font["glyf"][cmap[0x00B9]]                 # superscript one sets the height
minus = font["glyf"][cmap[0x2212]]
k = 0.62
mid_one, mid_minus = (one.yMin + one.yMax) / 2, (minus.yMin + minus.yMax) / 2 * k
pen = TTGlyphPen(glyphs)
glyphs[cmap[0x2212]].draw(TransformPen(pen, (k, 0, 0, k, 0, mid_one - mid_minus)))
name = "minussuperior"
font.setGlyphOrder(font.getGlyphOrder() + [name])
font["glyf"][name] = pen.glyph()
width, lsb = font["hmtx"][cmap[0x2212]]
font["hmtx"][name] = (int(width * k), int(lsb * k))
for table in font["cmap"].tables:
    if table.isUnicode():
        table.cmap[0x207B] = name
        table.cmap[0x03A3] = cmap[0x2211]
if "GDEF" in font and getattr(font["GDEF"].table, "GlyphClassDef", None):
    font["GDEF"].table.GlyphClassDef.classDefs[name] = 1
font.save(sys.argv[2])
