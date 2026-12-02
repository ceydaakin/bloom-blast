#!/usr/bin/env python3
"""Draw docs/difficulty.png from the LevelLab report (docs/levels.md).

Two panels on one shared level axis (never a dual y-axis): moves per level on top, the bot's measured
win rate below. Colour marks the level's beat, in a fixed categorical order validated for colour-blind
separation. The table in docs/levels.md is the accessible view of the same numbers.

Usage: python3 tools/plot_levels.py   (after `dotnet run -c Release --project tools/LevelLab`)
"""
from pathlib import Path

import matplotlib

matplotlib.use("Agg")
import matplotlib.pyplot as plt  # noqa: E402

ROOT = Path(__file__).resolve().parent.parent
REPORT = ROOT / "docs" / "levels.md"
OUT = ROOT / "docs" / "difficulty.png"

BEATS = {  # fixed order: slot 1..4 of the reference categorical palette
    "Teach": ("Tutorial", "#257de0"),
    "Normal": ("Normal", "#f47230"),
    "Hard": ("Hard", "#00b894"),
    "Finale": ("Area finale", "#f2a600"),
}
AREAS = ["Front Gate", "Veggie Beds", "Pond", "Orchard", "Greenhouse"]
INK, INK_SOFT, GRID = "#2b2b2b", "#666666", "#e7e7e7"


def read_report():
    rows = []
    for line in REPORT.read_text().splitlines():
        cells = [c.strip() for c in line.strip().strip("|").split("|")]
        if len(cells) != 12 or not cells[0].isdigit():
            continue
        rows.append({"n": int(cells[0]), "beat": cells[2], "moves": int(cells[10]),
                     "win": float(cells[11].rstrip("% ").strip()) })
    if len(rows) != 50:
        raise SystemExit(f"expected 50 levels in {REPORT}, found {len(rows)}")
    return rows


def style(ax):
    for side in ("top", "right"):
        ax.spines[side].set_visible(False)
    for side in ("left", "bottom"):
        ax.spines[side].set_color(GRID)
    ax.tick_params(colors=INK_SOFT, labelsize=9, length=0)
    ax.grid(axis="y", color=GRID, linewidth=0.8)
    ax.set_axisbelow(True)


def main():
    rows = read_report()
    xs = [r["n"] for r in rows]
    colours = [BEATS[r["beat"]][1] for r in rows]
    plt.rcParams["font.family"] = ["Helvetica Neue", "Arial", "DejaVu Sans"]
    fig, (top, bottom) = plt.subplots(2, 1, figsize=(10, 5.6), sharex=True, dpi=200,
                                      gridspec_kw={"height_ratios": [1.15, 1], "hspace": 0.28})
    fig.patch.set_facecolor("#ffffff")

    top.bar(xs, [r["moves"] for r in rows], width=0.72, color=colours, linewidth=0)
    top.set_title("Moves per level", loc="left", color=INK, fontsize=11, fontweight="bold", pad=24)
    bottom.scatter(xs, [r["win"] for r in rows], s=34, c=colours, edgecolors="#ffffff", linewidths=1.5, zorder=3)
    bottom.set_title("Bot win rate at that move count (300 runs per level)", loc="left", color=INK,
                     fontsize=11, fontweight="bold")
    bottom.set_ylim(40, 100)
    bottom.yaxis.set_major_formatter(matplotlib.ticker.FuncFormatter(lambda v, _: f"{v:.0f}%"))
    bottom.set_xticks([1, 10, 20, 30, 40, 50])
    bottom.set_xlabel("Level", color=INK_SOFT, fontsize=9)

    for ax in (top, bottom):
        style(ax)
        for edge in (10.5, 20.5, 30.5, 40.5):
            ax.axvline(edge, color="#c8c8c8", linewidth=0.8, linestyle=(0, (3, 3)))
    for i, name in enumerate(AREAS):
        top.text(i * 10 + 5.5, top.get_ylim()[1] * 1.0, name, ha="center", va="bottom",
                 color=INK_SOFT, fontsize=9)

    handles = [plt.Line2D([], [], marker="s", linestyle="", markersize=8, color=c, label=l)
               for l, c in BEATS.values()]
    fig.legend(handles=handles, loc="upper right", ncol=4, frameon=False, fontsize=9,
               labelcolor=INK, bbox_to_anchor=(0.99, 1.0))
    fig.savefig(OUT, bbox_inches="tight", facecolor=fig.get_facecolor())
    print(f"wrote {OUT.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
