# tools

Scripts that build the game's content. Run them from the repo root.

| Tool | Run | Makes |
|---|---|---|
| `fetch_assets.py` | `python3 tools/fetch_assets.py` (`--list` to browse the packs) | downloads the Kenney CC0 packs into `.cache/kenney` and copies the sprites and sounds the game uses into `Assets/Art`, plus a static Fredoka Bold font |
| `make_ui.py` | `python3 tools/make_ui.py` | the UI kit (panels, buttons, badges, ribbons, icons), `slices.json`, the tough crate, the board frame and the win rays ([art-and-ui.md](../docs/art-and-ui.md)) |
| `make_logo.py` | `python3 tools/make_logo.py` | the logo and app icon as SVG and PNG (needs `rsvg-convert` and `fontTools`) |
| `LevelLab/` | `dotnet run -c Release --project tools/LevelLab` | all 50 `level_NN.json` files and `docs/levels.md`, tuned by 300 simulated games per level ([level-design.md](../docs/level-design.md)) |
| `publish_web.sh` | `tools/publish_web.sh` (after `ProjectBuilder.BuildWeb`) | pushes `Builds/Web` to the `gh-pages` branch, served at https://ceydaakin.github.io/bloom-blast/ |
| `plot_levels.py` | `python3 tools/plot_levels.py` | `docs/difficulty.png` from the level report (needs matplotlib) |

LevelLab compiles the game's own `Assets/Scripts/Core` files, so the simulation always plays by
the shipped rules. Its parts:
- `Curve.cs`: the difficulty curve.
- `Layout.cs`: where obstacles and tutorial rockets go.
- `Program.cs`: simulation, tuning and the report.
- `story.json`: Poppy's 50 tips and win lines.
