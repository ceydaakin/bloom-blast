#!/usr/bin/env python3
"""Builds the Bloom Blast logo and app icon as SVG, then renders PNGs with rsvg-convert.

Text uses Fredoka Bold (SIL OFL, Google Fonts), converted to outline paths with fontTools: the SVG needs
no installed font and renders the same everywhere (rsvg on macOS ignores fontconfig). Poppy's head is the
Kenney rabbit, embedded as an image.

Outputs:  docs/logo.svg, docs/logo.png         (README)
          Assets/Art/UI/logo.png               (title on the home screen)
          docs/icon.svg, Assets/Art/UI/icon.png (1024x1024 app icon)
Usage:    python3 tools/make_logo.py   (run tools/fetch_assets.py first)
"""
import base64
import subprocess
from pathlib import Path

from fontTools.pens.svgPathPen import SVGPathPen
from fontTools.ttLib import TTFont

ROOT = Path(__file__).resolve().parent.parent
FONT = ROOT / "Assets/Art/UI/Fredoka-Bold.ttf"
POPPY = ROOT / "Assets/Art/Character/poppy.png"
DOCS = ROOT / "docs"
UI = ROOT / "Assets/Art/UI"

INK = "#5a3a26"        # warm brown outline, same as the in-game text colour
PETAL = "#ff8fb1"
PETAL_DARK = "#e5668f"
LEAF = "#7cc04b"
LEAF_DARK = "#4f8f2e"


def data_uri(path: Path) -> str:
    return "data:image/png;base64," + base64.b64encode(path.read_bytes()).decode()


def flower(cx: float, cy: float, r: float, rotate: float = 0) -> str:
    petals = "".join(
        f'<ellipse cx="{cx}" cy="{cy - r * 0.62}" rx="{r * 0.42}" ry="{r * 0.6}" '
        f'transform="rotate({rotate + i * 72} {cx} {cy})" fill="{PETAL}" stroke="{INK}" stroke-width="{r * 0.09}"/>'
        for i in range(5)
    )
    return petals + (
        f'<circle cx="{cx}" cy="{cy}" r="{r * 0.36}" fill="#ffd23f" stroke="{INK}" stroke-width="{r * 0.09}"/>'
    )


def leaf(x: float, y: float, s: float, rotate: float) -> str:
    return (
        f'<path d="M{x},{y} q{s * 0.5},{-s * 0.9} {s * 1.4},{-s * 0.6} q{-s * 0.4},{s * 0.9} {-s * 1.4},{s * 0.6}z" '
        f'transform="rotate({rotate} {x} {y})" fill="{LEAF}" stroke="{INK}" stroke-width="{s * 0.12}"/>'
    )


def text_path(text: str, x: float, baseline: float, size: float) -> str:
    """Outline path for `text`, centred on x, using the font's own advances and kerning-free layout."""
    font = TTFont(str(FONT))
    glyphs = font.getGlyphSet()
    cmap = font.getBestCmap()
    scale = size / font["head"].unitsPerEm
    names = [cmap[ord(ch)] for ch in text]
    width = sum(glyphs[n].width for n in names) * scale
    cursor = x - width / 2
    parts = []
    for name in names:
        pen = SVGPathPen(glyphs)
        glyphs[name].draw(pen)
        # Font units are y-up; flip into SVG's y-down space at the baseline.
        parts.append(f'<path transform="translate({cursor:.1f},{baseline}) scale({scale:.4f},{-scale:.4f})" d="{pen.getCommands()}"/>')
        cursor += glyphs[name].width * scale
    return "".join(parts)


def word(text: str, x: float, y: float, size: float, fill: str) -> str:
    """Bubble lettering: a thick outline under the coloured face."""
    shape = text_path(text, x, y, size)
    stroke = size * 0.16 * 1000 / size  # stroke width is in font units after scale(); keep it ~16% of size
    return (
        f'<g fill="{INK}" stroke="{INK}" stroke-width="{stroke * 1.0:.0f}" stroke-linejoin="round">{shape}</g>'
        f'<g fill="{fill}">{shape}</g>'
    )


def logo_svg() -> str:
    w, h = 1200, 560
    return f'''<svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="{w}" height="{h}" viewBox="0 0 {w} {h}">
  <!-- Glyph paths are drawn y-flipped (font units are y-up), so the text gradients list y1=1 to y2=0. -->
  <defs>
    <linearGradient id="bloom" x1="0" y1="1" x2="0" y2="0">
      <stop offset="0" stop-color="#ffb3c9"/><stop offset="1" stop-color="{PETAL_DARK}"/>
    </linearGradient>
    <linearGradient id="blast" x1="0" y1="1" x2="0" y2="0">
      <stop offset="0" stop-color="#ffe066"/><stop offset="1" stop-color="#f5a623"/>
    </linearGradient>
  </defs>
  {leaf(1065, 300, 50, 160)}
  {word("Bloom", 720, 235, 230, "url(#bloom)")}
  {word("Blast", 720, 470, 230, "url(#blast)")}
  {flower(1090, 120, 62, 20)}{flower(1120, 470, 44, 0)}
  <image x="20" y="170" width="330" height="330" xlink:href="{data_uri(POPPY)}"/>
  {flower(300, 160, 48, 15)}
</svg>'''


def icon_svg() -> str:
    s = 1024
    return f'''<svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="{s}" height="{s}" viewBox="0 0 {s} {s}">
  <defs>
    <linearGradient id="sky" x1="0" y1="0" x2="0" y2="1">
      <stop offset="0" stop-color="#bfe9ff"/><stop offset="0.62" stop-color="#e6f7ff"/>
      <stop offset="0.62" stop-color="{LEAF}"/><stop offset="1" stop-color="{LEAF_DARK}"/>
    </linearGradient>
  </defs>
  <rect width="{s}" height="{s}" fill="url(#sky)"/>
  {flower(190, 760, 110, 10)}{flower(840, 790, 90, 40)}{flower(860, 230, 70, 0)}
  <image x="212" y="150" width="600" height="600" xlink:href="{data_uri(POPPY)}"/>
</svg>'''


def render(svg: str, svg_path: Path, png_paths: list, width: int) -> None:
    svg_path.parent.mkdir(parents=True, exist_ok=True)
    svg_path.write_text(svg)
    for png in png_paths:
        png.parent.mkdir(parents=True, exist_ok=True)
        subprocess.run(["rsvg-convert", "-w", str(width), "-o", str(png), str(svg_path)], check=True)


def main() -> None:
    for required in (FONT, POPPY):
        if not required.exists():
            raise SystemExit(f"{required} missing: run tools/fetch_assets.py first")
    render(logo_svg(), DOCS / "logo.svg", [DOCS / "logo.png", UI / "logo.png"], 1200)
    render(icon_svg(), DOCS / "icon.svg", [UI / "icon.png"], 1024)
    print("logo and icon written")


if __name__ == "__main__":
    main()
