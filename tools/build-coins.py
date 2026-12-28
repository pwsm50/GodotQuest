#!/usr/bin/env python3
"""Draws Textures/coins.ttf, a font of four colored coins: copper, silver, gold and platinum. Made up, not taken from EverQuest.
A font, so that a coin can stand in any text, also in chat, on buttons and in input fields. Scripts/UI/Coins.cs uses it.
Usage: python3 tools/build-coins.py   (needs fonttools)"""
from pathlib import Path
from fontTools.fontBuilder import FontBuilder
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.colorLib.builder import buildCOLR, buildCPAL

FIRST = 0xF0C01  # Coins.cs knows it too. No other font draws anything there.
WIDE, CX, CY, R = 850, 400, 350, 370
# Dark edge, rim, shaded face, lit face, gleam.
COINS = {
    'copper': ('4a1d0c', 'e08a58', '9c4a24', 'c8693a', 'ffd2b0'),
    'silver': ('30343a', 'c3c8ce', '737a83', '9aa1aa', 'f2f5f8'),
    'gold': ('553400', 'ffd955', 'c48a12', 'efb423', 'fff6c0'),
    'platinum': ('24506a', 'f4fcff', '8fc3da', 'c9ebf7', 'ffffff'),
}


def circle(pen, x, y, r, inward=False):
    """Eight curves. An inward one cuts a hole."""
    k = r * 0.41421
    d = r * 0.70711
    ring = [((r, k), (d, d)), ((k, r), (0, r)), ((-k, r), (-d, d)), ((-r, k), (-r, 0)),
            ((-r, -k), (-d, -d)), ((-k, -r), (0, -r)), ((k, -r), (d, -d)), ((r, -k), (r, 0))]
    turn = 1 if inward else -1
    at = lambda p: (round(x + p[0]), round(y + turn * p[1]))
    pen.moveTo(at((r, 0)))
    for off, on in ring:
        pen.qCurveTo(at(off), at(on))
    pen.closePath()


def glyph(*circles):
    pen = TTGlyphPen(None)
    for c in circles:
        circle(pen, *c)
    return pen.glyph()


shapes = {
    '.notdef': TTGlyphPen(None).glyph(),
    'edge': glyph((CX, CY, R)),
    'rim': glyph((CX, CY, R - 45)),
    'shade': glyph((CX, CY, R - 110)),
    'face': glyph((CX - 22, CY + 22, R - 142)),
    'gleam': glyph((CX - 95, CY + 100, 62)),
}
layers = list(shapes)[1:]
for name in COINS:
    shapes[name] = glyph((CX, CY, R))  # Its outline, for texts that have one.

fb = FontBuilder(1000, isTTF=True)
fb.setupGlyphOrder(list(shapes))
fb.setupCharacterMap({FIRST + i: name for i, name in enumerate(COINS)})
fb.setupGlyf(shapes)
fb.setupHorizontalMetrics({name: (WIDE, 30) for name in shapes})
# Lower than any text font, so that a coin never makes a line higher.
fb.setupHorizontalHeader(ascent=750, descent=-50)
fb.setupNameTable({'familyName': 'EverQuest Coins', 'styleName': 'Regular'})
fb.setupOS2(sTypoAscender=750, sTypoDescender=-50, usWinAscent=750, usWinDescent=50)
fb.setupPost()
fb.setupHead(unitsPerEm=1000, created=0, modified=0)
fb.font.recalcTimestamp = False
fb.font['COLR'] = buildCOLR({name: [(layer, i) for i, layer in enumerate(layers)] for name in COINS}, version=0)
fb.font['CPAL'] = buildCPAL([[tuple(int(c[i:i + 2], 16) / 255 for i in (0, 2, 4)) + (1.0,) for coin in COINS.values() for c in coin]])
for i, name in enumerate(COINS):
    for layer in fb.font['COLR'].ColorLayers[name]:
        layer.colorID += i * len(layers)
out = Path(__file__).resolve().parent.parent / 'Textures' / 'coins.ttf'
fb.save(out)
print(out, out.stat().st_size, 'bytes')
