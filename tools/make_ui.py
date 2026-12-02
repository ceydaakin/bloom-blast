#!/usr/bin/env python3
"""Draw the UI kit from the design tokens (cream panels, brown ink, chunky depth shadows).

Every shape is drawn at 3x the design's point size, supersampled 4x for smooth edges, and written with
its 9-slice border to Assets/Art/UI/slices.json, which ArtImporter applies on import. Also draws the
tough (two-hit) crate from the normal crate tile.

Usage: python3 tools/make_ui.py
"""
import json
from pathlib import Path

from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parent.parent
UI = ROOT / "Assets" / "Art" / "UI"
TILES = ROOT / "Assets" / "Art" / "Tiles"
SCALE = 3          # sprite pixels per design point (Image.pixelsPerUnitMultiplier in the client)
SS = 4             # supersampling factor

INK = "#5a3a26"
CREAM = "#fff8ec"


def hex_rgb(h):
    h = h.lstrip("#")
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))


def gradient(size, top, bottom):
    w, h = size
    img = Image.new("RGBA", size)
    t, b = hex_rgb(top), hex_rgb(bottom)
    px = img.load()
    for y in range(h):
        k = y / max(1, h - 1)
        c = tuple(round(t[i] + (b[i] - t[i]) * k) for i in range(3)) + (255,)
        for x in range(w):
            px[x, y] = c
    return img


def rounded(w, h, radius, fill_top, fill_bottom=None, border=0, border_colour=INK, shadow=0,
            shadow_colour=None, ring=0, ring_colour=None):
    """A rounded box with an ink border and a solid drop shadow below (the design's box-shadow 0 Npx 0)."""
    s = SCALE * SS
    W, H = w * s, (h + shadow) * s
    r, bw, sh, rg = radius * s, border * s, shadow * s, ring * s
    img = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    if shadow:
        d.rounded_rectangle([0, sh, W - 1, H - 1], r, fill=shadow_colour)
    d.rounded_rectangle([0, 0, W - 1, h * s - 1], r, fill=border_colour if border else fill_top)
    inner = [bw, bw, W - 1 - bw, h * s - 1 - bw]
    mask = Image.new("L", (W, H), 0)
    ImageDraw.Draw(mask).rounded_rectangle(inner, max(1, r - bw), fill=255)
    fill = gradient((W, H), fill_top, fill_bottom or fill_top)
    img.paste(fill, (0, 0), mask)
    if ring:
        ImageDraw.Draw(img).rounded_rectangle(inner, max(1, r - bw), outline=ring_colour, width=rg)
    return img.resize((W // SS, H // SS), Image.LANCZOS)


def circle(d_pt, fill, border, border_colour=INK):
    s = SCALE * SS
    D, bw = d_pt * s, border * s
    img = Image.new("RGBA", (D, D), (0, 0, 0, 0))
    dr = ImageDraw.Draw(img)
    dr.ellipse([0, 0, D - 1, D - 1], fill=border_colour)
    dr.ellipse([bw, bw, D - 1 - bw, D - 1 - bw], fill=fill)
    return img.resize((D // SS, D // SS), Image.LANCZOS)


def icon(kind, size_pt, colour):
    s = SCALE * SS
    N = size_pt * s
    img = Image.new("RGBA", (N, N), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    w = int(N * 0.15)
    if kind == "pause":
        d.rounded_rectangle([N * 0.15, N * 0.1, N * 0.4, N * 0.9], w // 2, fill=colour)
        d.rounded_rectangle([N * 0.6, N * 0.1, N * 0.85, N * 0.9], w // 2, fill=colour)
    elif kind == "back":
        d.line([(N * 0.65, N * 0.18), (N * 0.32, N * 0.5), (N * 0.65, N * 0.82)], fill=colour, width=w, joint="curve")
    elif kind == "close":
        d.line([(N * 0.2, N * 0.2), (N * 0.8, N * 0.8)], fill=colour, width=w)
        d.line([(N * 0.8, N * 0.2), (N * 0.2, N * 0.8)], fill=colour, width=w)
    elif kind == "check":
        d.line([(N * 0.16, N * 0.52), (N * 0.4, N * 0.76), (N * 0.85, N * 0.25)], fill=colour, width=w, joint="curve")
    return img.resize((N // SS, N // SS), Image.LANCZOS)


# name: (image, 9-slice border in sprite pixels: left, bottom, right, top)
def kit():
    def box(w, h, radius, shadow, **kw):
        img = rounded(w, h, radius, shadow=shadow, **kw)
        side = (radius + 4) * SCALE
        return img, [side, side + shadow * SCALE, side, side]

    return {
        "panel": box(64, 64, 22, 6, fill_top=CREAM, border=4, shadow_colour="#c9a27e"),
        "card": box(56, 56, 18, 4, fill_top=CREAM, border=3, shadow_colour="#c9a27e"),
        "goal_tile": box(56, 56, 18, 0, fill_top="#f5e7d2", border=3),
        "bubble": box(48, 48, 16, 0, fill_top="#ffffff", border=3),
        "btn_green": box(64, 64, 24, 7, fill_top="#9ad66a", fill_bottom="#6fb641", border=4,
                         border_colour="#3e7a26", shadow_colour="#3e7a26"),
        "btn_yellow": box(48, 48, 16, 4, fill_top="#ffe066", fill_bottom="#f5b623", border=3,
                          shadow_colour="#b37d0e"),
        "badge_pink": box(64, 64, 22, 5, fill_top="#ffb3c9", fill_bottom="#e5668f", border=4,
                          shadow_colour="#8a3553"),
        "ribbon_pink": box(52, 52, 18, 0, fill_top="#ffb3c9", fill_bottom="#e5668f", border=4),
        "ribbon_purple": box(52, 52, 18, 0, fill_top="#b9a9d9", fill_bottom="#7f6bb3", border=4),
        "track": box(20, 14, 7, 0, fill_top="#ecdcc6", border=2),
        "track_fill": box(14, 10, 5, 0, fill_top="#7cc04b", border=0),
        "close": (circle(48, "#e5668f", 4), None),
        "icon_pause": (icon("pause", 22, INK), None),
        "icon_back": (icon("back", 22, INK), None),
        "icon_close": (icon("close", 22, "#ffffff"), None),
        "icon_check": (icon("check", 22, "#3e7a26"), None),
    }


def board_frame():
    """The wooden board frame, sliced by a SpriteRenderer: 100 px = 1 board cell, so it is drawn small."""
    global SCALE
    saved, SCALE = SCALE, 1
    img = rounded(100, 100, 30, fill_top="#b98f6b", border=8, ring=6, ring_colour="#d4ae86")
    SCALE = saved
    return img, [40, 40, 40, 40]


def rays():
    """Soft sun rays behind the win star (the design's repeating conic gradient), fading at the rim."""
    import math
    n = 256 * SS
    img = Image.new("RGBA", (n, n), (0, 0, 0, 0))
    px = img.load()
    c = n / 2
    for y in range(n):
        for x in range(n):
            dx, dy = x - c, y - c
            r = math.hypot(dx, dy) / c
            if r > 1:
                continue
            angle = (math.degrees(math.atan2(dy, dx)) + 360) % 20
            if angle < 10:
                px[x, y] = (255, 230, 140, int(150 * (1 - r) ** 0.8))
    return img.resize((256, 256), Image.LANCZOS)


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
    for name, (img, border) in kit().items():
        img.save(UI / f"{name}.png")
        if border:
            slices.append({"file": f"UI/{name}.png", "border": border})
    frame, border = board_frame()
    frame.save(TILES / "frame.png")
    slices.append({"file": "Tiles/frame.png", "border": border})
    tough_crate().save(TILES / "crate_tough.png")
    rays().save(UI / "rays.png")
    (UI / "slices.json").write_text(json.dumps({"items": slices}, indent=1) + "\n")
    print(f"wrote {len(slices)} sliced sprites and the tough crate")


if __name__ == "__main__":
    main()
