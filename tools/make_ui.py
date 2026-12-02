#!/usr/bin/env python3
"""Draw the UI kit, the world backdrops and the story art from the design tokens.

The look follows the storybook redesign (docs/art-and-ui.md): cream panels with a thin sand ring,
one orange colour for "the next action", bark-brown ink, and a soft sky with sand hills.

Every shape is written as SVG and rendered with rsvg-convert at 3 sprite pixels per design point.
Stretchable shapes also get their 9-slice border written to Assets/Art/UI/slices.json, which
Assets/Editor/ArtImporter.cs applies on import. The tough crate is still drawn with PIL from the
normal crate tile.

Usage: python3 tools/make_ui.py   (needs rsvg-convert and Pillow)
"""
import json
import subprocess
from pathlib import Path

from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parent.parent
ART = ROOT / "Assets" / "Art"
UI = ART / "UI"
TILES = ART / "Tiles"
WORLD = ART / "World"
STORY = ART / "Story"
SCALE = 3          # sprite pixels per design point (Image.pixelsPerUnitMultiplier in the client)
SS = 4             # supersampling for the PIL-drawn tough crate

# Design tokens (Qualia design system, see docs/art-and-ui.md).
INK = "#2E2006"
MUTED = "#6B6457"
SAND = "#D3C4A9"
CREAM = "#FBF0DC"
PANEL = "#FDF6EA"
ORANGE = "#F34612"
ORANGE_RING = "#C9380B"
ORANGE_DEPTH = "#A8300A"
SKY = ("rgb(247,240,222)", "rgb(196,213,227)", "rgb(134,169,201)")
HILL_FAR, HILL_MID, HILL_NEAR = "#E3D3B2", "#D8C49D", "#EBDDC0"
STAR_PATH = "M12 2.5l2.9 6 6.6.9-4.8 4.6 1.2 6.5L12 17.4 6.1 20.5l1.2-6.5L2.5 9.4l6.6-.9z"


def render(svg: str, out: Path, w_pt: float, h_pt: float, scale: int = SCALE) -> None:
    """Renders an SVG whose viewBox is in design points to a PNG at `scale` pixels per point."""
    out.parent.mkdir(parents=True, exist_ok=True)
    doc = (f'<svg xmlns="http://www.w3.org/2000/svg" width="{w_pt * scale}" height="{h_pt * scale}" '
           f'viewBox="0 0 {w_pt} {h_pt}">{svg}</svg>')
    subprocess.run(["rsvg-convert", "-o", str(out)], input=doc.encode(), check=True)


def box(w, h, r, fill, ring=None, depth=0, depth_fill=None, gloss=False):
    """A rounded box with an optional 1-point ring and a solid depth below (the design's 0 Npx 0 shadow).

    Returns (svg, width, height, 9-slice border in sprite pixels: left, bottom, right, top)."""
    parts = []
    if depth:
        parts.append(f'<rect x="0" y="{depth}" width="{w}" height="{h}" rx="{r}" fill="{depth_fill}"/>')
    parts.append(f'<rect x="0" y="0" width="{w}" height="{h}" rx="{r}" fill="{fill}"/>')
    if gloss:
        parts.append('<defs><linearGradient id="g" x1="0" y1="0" x2="0" y2="1">'
                     '<stop offset="0" stop-color="#fff" stop-opacity="0.24"/>'
                     '<stop offset="0.52" stop-color="#fff" stop-opacity="0"/></linearGradient></defs>'
                     f'<rect x="0" y="0" width="{w}" height="{h}" rx="{r}" fill="url(#g)"/>')
    if ring:
        parts.append(f'<rect x="0.5" y="0.5" width="{w - 1}" height="{h - 1}" rx="{r - 0.5}" '
                     f'fill="none" stroke="{ring}" stroke-width="1"/>')
    side = r * SCALE   # exactly the corner, so a pill or circle still slices
    return "".join(parts), w, h + depth, [side, side + depth * SCALE, side, side]


def icon(path_d, colour, width=2.0, fill="none"):
    return (f'<path d="{path_d}" fill="{fill}" stroke="{colour}" stroke-width="{width}" '
            f'stroke-linecap="round" stroke-linejoin="round"/>')


def kit():
    """name -> (svg, width pt, height pt, border or None)."""
    soft = "rgba(46,32,6,0.10)"
    items = {
        "panel": box(84, 84, 28, PANEL, SAND, 4, "rgba(46,32,6,0.14)"),
        "card": box(64, 64, 20, PANEL, SAND, 3, soft),
        "tile": box(48, 48, 16, "#F4E9D5"),
        "bubble": box(48, 48, 16, "#FFFFFF", SAND),
        "bubble_cream": box(48, 48, 16, PANEL, SAND),
        "pill": box(44, 44, 22, PANEL, SAND, 3, soft),
        "button": box(64, 64, 20, ORANGE, ORANGE_RING, 5, ORANGE_DEPTH, gloss=True),
        "pill_dark": box(40, 40, 12, INK),
        "pill_outline": box(36, 36, 12, "none", SAND),
        "pip": box(16, 8, 4, "#FFFFFF"),
        "tray": box(64, 64, 24, SAND, "#B9A684", 6, "#B9A684"),
    }
    icons = {
        "icon_pause": icon("M9 5v14M15 5v14", INK, 2.4),
        "icon_back": icon("M15 5l-7 7 7 7", INK, 2.2),
        "icon_close": icon("M6 6l12 12M18 6L6 18", INK, 2.2),
        "icon_check": icon("M5 12.5l4.5 4.5L19 7.5", INK, 2.6),
        "icon_lock": '<rect x="5" y="11" width="14" height="9" rx="2" fill="none" stroke="#6B6457" stroke-width="2"/>'
                     + icon("M8 11V8a4 4 0 0 1 8 0v3", MUTED, 2),
        "icon_moves": icon("M9 4h6M12 4v3M12 21a7 7 0 1 0 0-14 7 7 0 0 0 0 14zM12 11v3l2 2", "#FBF0DC", 2),
        "star": f'<path d="{STAR_PATH}" fill="{ORANGE}" stroke="{ORANGE_RING}" stroke-width="1.2" stroke-linejoin="round"/>',
        "star_white": f'<path d="{STAR_PATH}" fill="#FFFFFF"/>',
        "star_big": f'<path d="{STAR_PATH}" fill="{ORANGE}" stroke="{ORANGE_DEPTH}" stroke-width="0.7" stroke-linejoin="round"/>'
                    '<path d="M9.2 8.9l1.6-3.3" stroke="#FFFFFF" stroke-opacity="0.55" stroke-width="0.9" stroke-linecap="round"/>',
    }
    for name, svg in icons.items():
        items[name] = (f'<g transform="scale(1)">{svg}</g>', 24, 24, None)
    items["shadow"] = ('<defs><radialGradient id="s"><stop offset="0" stop-color="#2E2006" stop-opacity="0.24"/>'
                       '<stop offset="1" stop-color="#2E2006" stop-opacity="0"/></radialGradient></defs>'
                       '<ellipse cx="50" cy="8" rx="50" ry="8" fill="url(#s)"/>', 100, 16, None)
    items["halo"] = ('<circle cx="50" cy="50" r="48" fill="none" stroke="rgba(243,70,18,0.35)" '
                     'stroke-width="1" stroke-dasharray="4 4"/>', 100, 100, None)
    items["disc"] = (f'<circle cx="50" cy="50" r="49.5" fill="{PANEL}" stroke="{SAND}" stroke-width="1"/>', 100, 100, None)
    return items


def sky(w, h, hills_top):
    """The design's sky gradient with three sand hills starting `hills_top` points down."""
    t = hills_top
    return (f'<defs><linearGradient id="sky" x1="0" y1="0" x2="0" y2="1">'
            f'<stop offset="0" stop-color="{SKY[0]}"/><stop offset="0.46" stop-color="{SKY[1]}"/>'
            f'<stop offset="0.62" stop-color="{SKY[2]}"/></linearGradient></defs>'
            f'<rect width="{w}" height="{h}" fill="url(#sky)"/>'
            f'<ellipse cx="{w * 0.36}" cy="{t + 150}" rx="{w * 0.67}" ry="150" fill="{HILL_FAR}"/>'
            f'<ellipse cx="{w * 0.92}" cy="{t + 155}" rx="{w * 0.54}" ry="130" fill="{HILL_MID}"/>'
            f'<ellipse cx="{w * 0.51}" cy="{t + 290}" rx="{w * 0.67}" ry="210" fill="{HILL_NEAR}"/>'
            f'<rect y="{t + 170}" width="{w}" height="{max(0, h - t - 170)}" fill="#F2E7D1"/>')


def world():
    """Camera backdrop (cover-fit by Backdrop.cs) and the framed scene card used by Tasks and Task done."""
    render(sky(390, 844, 420), WORLD / "sky.png", 390, 844, 2)
    render(sky(360, 300, 150), UI / "scene.png", 360, 300)


def story():
    """The prologue's three panel backdrops; Poppy, Hoot, crates and rain are animated on top."""
    w, h = 358, 196
    storm = (f'<defs><linearGradient id="n" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="rgb(52,66,92)"/>'
             f'<stop offset="1" stop-color="rgb(86,108,140)"/></linearGradient></defs>'
             f'<rect width="{w}" height="{h}" fill="url(#n)"/>'
             '<path d="M262 16l-16 30h14l-12 28 26-38h-14l12-20z" fill="#FDF6EA" opacity="0.9"/>'
             '<ellipse cx="80" cy="200" rx="190" ry="62" fill="rgb(60,74,96)"/>'
             '<ellipse cx="300" cy="212" rx="170" ry="66" fill="rgb(48,60,80)"/>')
    render(storm, STORY / "storm.png", w, h)
    tree = ('<rect x="38" y="44" width="12" height="60" rx="5" fill="rgb(40,32,24)"/>'
            '<ellipse cx="44" cy="36" rx="44" ry="34" fill="rgb(44,64,58)"/>'
            '<ellipse cx="20" cy="46" rx="22" ry="18" fill="rgb(38,56,50)"/>'
            '<circle cx="62" cy="30" r="4" fill="#C9380B"/><circle cx="32" cy="24" r="4" fill="#C9380B"/>')
    render(tree, STORY / "storm_tree.png", 88, 104)
    morning = (f'<defs><linearGradient id="m" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="{SKY[0]}"/>'
               f'<stop offset="1" stop-color="{SKY[1]}"/></linearGradient></defs>'
               f'<rect width="{w}" height="{h}" fill="url(#m)"/>'
               f'<ellipse cx="90" cy="198" rx="150" ry="70" fill="{HILL_FAR}"/>'
               f'<ellipse cx="290" cy="200" rx="140" ry="60" fill="{HILL_MID}"/>')
    render(morning, STORY / "morning.png", w, h)
    sunrise = (f'<defs><linearGradient id="d" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="{PANEL}"/>'
               f'<stop offset="1" stop-color="{SKY[0]}"/></linearGradient></defs>'
               f'<rect width="{w}" height="{h}" fill="url(#d)"/>'
               f'<ellipse cx="180" cy="220" rx="220" ry="60" fill="{HILL_NEAR}"/>')
    render(sunrise, STORY / "sunrise.png", w, h)
    rain = "".join(f'<path d="M{x} {y}l-6 22" stroke="#FFFFFF" stroke-opacity="0.28" stroke-width="1"/>'
                   for x in range(6, 358, 14) for y in ((x * 37) % 60 - 30, (x * 37) % 60 + 70, (x * 37) % 60 + 170))
    render(rain, STORY / "rain.png", w, h)
    # The garden journey's winding dotted path between five area nodes (Journey screen).
    path = ("M40 24 C40 100 350 80 350 152 C350 230 40 210 40 280 C40 350 350 340 350 408 "
            "C350 480 40 470 40 536 L40 600")
    render(f'<path d="{path}" fill="none" stroke="{SAND}" stroke-width="4" stroke-dasharray="2 12" stroke-linecap="round"/>',
           STORY / "journey_path.png", 390, 620, 2)


def rays():
    """Soft orange rays behind the win star and in the prologue's sunrise."""
    blades = "".join(f'<path d="M50 50L46 0h8z" transform="rotate({a} 50 50)"/>' for a in range(0, 360, 30))
    render(f'<g fill="rgba(243,70,18,0.16)">{blades}</g>', UI / "rays.png", 100, 100, 8)


def board_frame():
    """The board tray (sand, ringed), sliced by a SpriteRenderer: 100 px = 1 board cell."""
    svg, w, h, _ = box(100, 100, 30, SAND, None)
    svg += '<rect x="2" y="2" width="96" height="96" rx="28" fill="none" stroke="#B9A684" stroke-width="4"/>'
    render(svg, TILES / "frame.png", w, h, 1)
    return [40, 40, 40, 40]


def tough_crate():
    """The normal crate with two iron straps and rivets: reads as 'stronger' at a glance."""
    crate = Image.open(TILES / "crate.png").convert("RGBA")
    w, h = crate.size
    big = crate.resize((w * SS, h * SS), Image.LANCZOS)
    d = ImageDraw.Draw(big)
    strap, rivet = "#6b4a33", "#d9c2a3"
    for cx in (0.3, 0.7):
        x0, x1 = (cx - 0.07) * w * SS, (cx + 0.07) * w * SS
        d.rectangle([x0, 0.06 * h * SS, x1, 0.94 * h * SS], fill=strap)
        for cy in (0.2, 0.8):
            r = 0.035 * w * SS
            px, py = cx * w * SS, cy * h * SS
            d.ellipse([px - r, py - r, px + r, py + r], fill=rivet)
    return big.resize((w, h), Image.LANCZOS)


def main():
    slices = []
    for name, (svg, w, h, border) in kit().items():
        render(svg, UI / f"{name}.png", w, h)
        if border:
            slices.append({"file": f"UI/{name}.png", "border": border})
    slices.append({"file": "Tiles/frame.png", "border": board_frame()})
    tough_crate().save(TILES / "crate_tough.png")
    rays()
    world()
    story()
    (UI / "slices.json").write_text(json.dumps({"items": slices}, indent=1) + "\n")
    print(f"wrote {len(slices)} sliced sprites, icons, backdrops and story art")


if __name__ == "__main__":
    main()
