#!/usr/bin/env python3
"""Render Poppy and Hoot's animation frames from their SVG drawings.

tools/characters/<name>.svg.template is the character as drawn for the design canvas. Each mood
fills its holes (brows, mouth, eyes, arms or eyelids), then every mood gets the same small set of
frames that Assets/Scripts/Client/CharacterView.cs flips between:

    open       the resting face
    blink      eyes shut (Poppy's eyes squash; Hoot's lids come down)
    look_l/r   pupils glance left or right
    shut       mouth closed (only for talking moods, to flap the mouth)

Output: Assets/Art/Character/<name>_<mood>_<frame>.png at 2 px per SVG unit, plus <name>.png (the
resting face) for the README and docs. The shadow under each character is drawn by the client.

Usage: python3 tools/make_characters.py   (needs rsvg-convert)
"""
import subprocess
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
TEMPLATES = ROOT / "tools" / "characters"
OUT = ROOT / "Assets" / "Art" / "Character"
PX_PER_UNIT = 2

POPPY_OPEN_MOUTH = "M89 150 Q100 170 111 150 Q100 155 89 150 Z"
POPPY_SMILE = "M90 150 Q95 157 100 150 Q105 157 110 150"

# Mood values copied from the canvas components (Poppy.dc.html, Hoot.dc.html renderVals).
POPPY = {
    "happy": {"browL": "M64 96 Q76 90 88 95", "browR": "M112 95 Q124 90 136 96",
              "mouth": POPPY_SMILE, "mouthFill": "none", "eyeRy": 17, "up": False},
    "talk": {"browL": "M64 95 Q76 89 88 94", "browR": "M112 94 Q124 89 136 95",
             "mouth": POPPY_OPEN_MOUTH, "mouthFill": "#7A2E22", "eyeRy": 17, "up": False},
    "cheer": {"browL": "M64 92 Q76 83 88 90", "browR": "M112 90 Q124 83 136 92",
              "mouth": POPPY_OPEN_MOUTH, "mouthFill": "#7A2E22", "eyeRy": 18, "up": True},
    "worried": {"browL": "M64 100 Q76 95 88 89", "browR": "M112 89 Q124 95 136 100",
                "mouth": "M91 156 Q95 151 100 155 Q105 159 109 154", "mouthFill": "none", "eyeRy": 15, "up": False},
}
HOOT = {
    "worried": {"browL": "M44 80 Q66 74 92 64", "browR": "M108 64 Q134 74 156 80", "lidY": 62, "pupil": 6},
    "happy": {"browL": "M46 72 Q68 60 92 68", "browR": "M108 68 Q132 60 154 72", "lidY": 54, "pupil": 8.5},
    "sad": {"browL": "M44 84 Q66 76 92 66", "browR": "M108 66 Q134 76 156 84", "lidY": 72, "pupil": 7},
}
TALKING = {"talk", "cheer"}


def fill(template: str, values: dict) -> str:
    for key, value in values.items():
        template = template.replace("{{" + key + "}}", str(value))
    return template


def glance(svg: str, dx: float) -> str:
    return svg.replace('<g class="pup">', f'<g class="pup" transform="translate({dx} {-abs(dx) * 0.3})">')


def poppy_frames(template: str, mood: str, f: dict) -> dict:
    up = f["up"]
    values = {
        "cls": "", "w": 200 * PX_PER_UNIT, "h": 240 * PX_PER_UNIT,
        "browL": f["browL"], "browR": f["browR"], "mouth": f["mouth"], "mouthFill": f["mouthFill"],
        "eyeRy": f["eyeRy"],
        "armL": "rotate(140 68 184)" if up else "rotate(18 68 184)",
        "armR": "rotate(-140 132 184)" if up else "rotate(-18 132 184)",
    }
    svg = fill(template, values)
    # Blink: squash each eye to a line around its own centre.
    blink = svg
    for cx in (76, 124):
        blink = blink.replace('<g class="eye">', f'<g class="eye" transform="translate({cx} 120) scale(1 0.08) translate({-cx} -120)">', 1)
    frames = {"open": svg, "blink": blink, "look_l": glance(svg, -3), "look_r": glance(svg, 3)}
    if mood in TALKING:
        frames["shut"] = fill(template, {**values, "mouth": POPPY_SMILE, "mouthFill": "none"})
    return frames


def hoot_frames(template: str, mood: str, f: dict) -> dict:
    values = {"cls": "", "w": 200 * PX_PER_UNIT, "h": 220 * PX_PER_UNIT, **f}
    svg = fill(template, values)
    return {
        "open": svg,
        "blink": fill(template, {**values, "lidY": 104}),   # a lid centred on the eye covers it
        "look_l": glance(svg, -3),
        "look_r": glance(svg, 3),
    }


def render(svg: str, out: Path) -> None:
    if "{{" in svg:
        raise ValueError(f"{out.name}: unfilled hole in the template")
    subprocess.run(["rsvg-convert", "-o", str(out)], input=svg.encode(), check=True)


def main() -> None:
    OUT.mkdir(parents=True, exist_ok=True)
    count = 0
    for name, moods, frames_for, rest in (("poppy", POPPY, poppy_frames, "happy"), ("hoot", HOOT, hoot_frames, "worried")):
        template = (TEMPLATES / f"{name}.svg.template").read_text()
        for mood, values in moods.items():
            for frame, svg in frames_for(template, mood, values).items():
                render(svg, OUT / f"{name}_{mood}_{frame}.png")
                count += 1
                if mood == rest and frame == "open":
                    render(svg, OUT / f"{name}.png")
    print(f"wrote {count} character frames")


if __name__ == "__main__":
    main()
