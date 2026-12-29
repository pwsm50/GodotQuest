#!/usr/bin/env python3
"""Makes the fonts of the interface themes (Textures/themes/fonts) from Google Fonts.

Every font gets the average width and the line height of the font it stands in for (Segoe UI for texts, Georgia for headings), so
that a theme never moves or cuts off anything in a window. The changed fonts have names of their own, as their licence asks.
Usage: python3 tools/build-theme-fonts.py <folder with the original fonts> [out]
The folder needs the files named below, from https://github.com/google/fonts, and as measures Selawik (sel/selawk.ttf and
sel/selawkb.ttf, as wide as Segoe UI) and Gelasio[wght].ttf (as wide as Georgia).
"""
import sys
from pathlib import Path
from fontTools import subset
from fontTools.ttLib import TTFont
from fontTools.varLib import instancer

FONTS = {
    "stone": (("Arimo[wght]", 700), ("Arimo[wght]", 400), ("Arimo[wght]", 700)),
    "journal": (("IMFeENsc28P", 0), ("Alegreya[wght]", 500), ("Alegreya[wght]", 800)),
    "kelethin": (("Almendra-Bold", 0), ("AlegreyaSans-Medium", 0), ("AlegreyaSans-ExtraBold", 0)),
    "neriak": (("Metamorphous-Regular", 0), ("Spectral-Medium", 0), ("Spectral-Bold", 0)),
    "kaladim": (("GermaniaOne-Regular", 0), ("BarlowSemiCondensed-Medium", 0), ("BarlowSemiCondensed-Bold", 0)),
    "felwithe": (("Cinzel[wght]", 700), ("EBGaramond[wght]", 500), ("EBGaramond[wght]", 800)),
    "cabilis": (("CaesarDressing-Regular", 0), ("Cabin[wdth,wght]", 500), ("Cabin[wdth,wght]", 700)),
    "akanon": (("SpecialElite-Regular", 0), ("ShareTechMono-Regular", 0), None),
    "velious": (("Marcellus-Regular", 0), ("QuattrocentoSans-Regular", 0), ("QuattrocentoSans-Bold", 0)),
    "fear": (("GrenzeGotisch[wght]", 700), ("Grenze[wght]", 500), ("Grenze[wght]", 700)),
    "pixel": (("PressStart2P-Regular", 0), ("VT323-Regular", 0), None),
    "clean": (("Inter[opsz,wght]", 600), ("Inter[opsz,wght]", 400), ("Inter[opsz,wght]", 700)),
}
TEXT = ("Strength Stamina Agility Dexterity Wisdom Intelligence Charisma 0123456789 1200 / 1850 Level 50 Paladin of Mithaniel Marr. "
        "A bronze long sword of the ages, +15 strength, save vs. magic. Right-click to open. Inventory Skills Spellbook")
TITLE = "Character Sheet Bestiary Quest Journal SPELLBOOK Settings Bronze Breastplate Old Sebilis Greater Faydark MERCHANT Loot"


def load(folder, spec):
    name, weight = spec
    font = TTFont(folder / f"{name}.ttf")
    if "fvar" in font:
        axes = {a.axisTag: a.defaultValue for a in font["fvar"].axes}
        axes["wght"] = weight
        if "opsz" in axes: axes["opsz"] = 18
        font = instancer.instantiateVariableFont(font, axes)
    return font


def measure(font, text):
    cmap, widths, upm = font.getBestCmap(), font["hmtx"], font["head"].unitsPerEm
    total = sum(widths[cmap[ord(c)]][0] for c in text if ord(c) in cmap) / upm
    glyphs, g = font.getGlyphSet(), cmap[ord("H")]
    from fontTools.pens.boundsPen import BoundsPen
    pen = BoundsPen(glyphs)
    glyphs[g].draw(pen)
    return total, pen.bounds[3] / upm


def main():
    folder, out = Path(sys.argv[1]), Path(sys.argv[2] if len(sys.argv) > 2 else Path(__file__).parents[1] / "Textures/themes/fonts")
    out.mkdir(parents=True, exist_ok=True)
    measures = [(load(folder, ("Gelasio[wght]", 700)), TITLE, .917, .219),
                (TTFont(folder / "sel/selawk.ttf"), TEXT, 1.079, .251), (TTFont(folder / "sel/selawkb.ttf"), TEXT, 1.079, .251)]
    for theme, parts in FONTS.items():
        for part, spec, (like, text, up, down) in zip(("title", "text", "bold"), parts, measures):
            if spec is None: continue
            font = load(folder, spec)
            wide, high = measure(font, text)
            wide0, high0 = measure(like, text)
            scale = min(wide0 / wide * .985, high0 / high * 1.12)
            upm = round(font["head"].unitsPerEm / scale)
            options = subset.Options()
            options.hinting = False
            options.name_IDs = [0, 1, 2, 3, 4, 5, 6, 13, 14]
            options.layout_features = ["kern", "mark", "mkmk", "ccmp", "locl"]
            tool = subset.Subsetter(options)
            tool.populate(unicodes=[*range(0x20, 0x180), *range(0x2010, 0x2028), 0x2030, 0x2039, 0x203A, 0x20AC, *range(0x2190, 0x2194), 0x2212, 0x2215, 0x25CF])
            tool.subset(font)
            font["head"].unitsPerEm = upm
            head, os2 = font["hhea"], font["OS/2"]
            head.ascent, head.descent, head.lineGap = round(up * upm), -round(down * upm), 0
            os2.sTypoAscender, os2.sTypoDescender, os2.sTypoLineGap = head.ascent, head.descent, 0
            os2.usWinAscent, os2.usWinDescent = head.ascent, -head.descent
            names = font["name"]
            name = f"Camp {theme.capitalize()} {part.capitalize()}"
            for record in list(names.names):
                if record.nameID not in (0, 13, 14): names.removeNames(nameID=record.nameID)
            for key, value in ((1, name), (2, "Regular"), (3, name), (4, name), (6, name.replace(" ", ""))): names.setName(value, key, 3, 1, 0x409)
            path = out / f"{theme}-{part}.ttf"
            font.save(path)
            print(f"{path.name}: scale {scale:.2f}, width {wide * scale / wide0:.2f}, capitals {high * scale / high0:.2f}, {path.stat().st_size // 1024} KB")


main()
