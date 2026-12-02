# Art and UI

Every image in the game is either a CC0 sprite from [Kenney](https://kenney.nl) or drawn by a script
in `tools/`. Nothing is hand-placed in the editor, so the whole look can be rebuilt from a clean
clone with three commands.

```sh
python3 tools/fetch_assets.py   # Kenney packs -> Assets/Art (tiles, characters, world, sounds) + Fredoka
python3 tools/make_ui.py        # UI kit -> Assets/Art/UI (+ slices.json), tough crate, board frame, rays
python3 tools/make_logo.py      # logo and app icon -> docs/ and Assets/Art/UI
```

## Art direction

A soft, sunny storybook garden: rounded shapes, warm brown outlines instead of black, cream panels,
and gems that read by shape as well as colour.

| Token | Value | Used for |
|---|---|---|
| ink | `#5a3a26` | all text, outlines and borders |
| ink soft | `#8a6a52` | small captions ("AREA 1 OF 5", "GOALS") |
| cream | `#fff8ec` | panels and cards, with a `#c9a27e` drop shadow |
| green | `#9ad66a` to `#6fb641`, edge `#3e7a26` | the main action (Play, Continue, Try again) |
| pink | `#ffb3c9` to `#e5668f`, edge `#8a3553` | moves and level titles |
| yellow | `#ffe066` to `#f5b623`, edge `#b37d0e` | anything that costs stars |
| purple | `#b9a9d9` to `#7f6bb3` | the "Out of moves" ribbon |
| sky | `#cdebfa` | camera background |
| soil | `#d9b98f` | board cells, inside a `#b98f6b` wooden frame |

Each colour has one job: green means go, pink is about moves, yellow means stars.

## The UI kit

<p align="center"><img src="ui-kit.png" alt="Panels, buttons, badges, ribbons, icons, the board frame and the tough crate" width="640"></p>

`tools/make_ui.py` draws each shape from the tokens above:

- Shapes are rounded boxes with a 3-4 point ink border and a solid drop shadow underneath (the
  "depth" look of the mockups).
- They are drawn at **3x** the design's point size and supersampled 4x for smooth edges.
- For every stretchable sprite it writes the **9-slice border** to `Assets/Art/UI/slices.json`.
  `Assets/Editor/ArtImporter.cs` reads that file on import, sets each sprite's border and gives it
  a full-rect mesh. A panel then stretches to any size while its corners and shadow stay crisp.
- The client sets `Image.pixelsPerUnitMultiplier = 3`, so one sprite pixel equals a third of a
  design point.

The same script draws the **tough crate** (the normal crate with two iron straps and rivets, so it
reads as "stronger" at a glance), the **wooden board frame** (sliced by a `SpriteRenderer` around
the board) and the **sun rays** behind the win star.

## Screens and layout

The six screens were first designed as 390 x 844 point phone mockups. The code uses the mockups'
own numbers:

- The canvas reference size is 390 x 844. On screens wider than the design (most phones), the
  scaler matches height; on narrower ones, it matches width.
- `Ui.Top(rect, x, y, w, h)` places a box on a 390-point column centred on the screen, measured
  from the top. `Ui.Bottom` measures from the bottom. A screen can be checked against its mockup
  number by number.
- HUD bands are fixed (132 points at the top, 128 at the bottom). The camera fits the board into
  the space between them (`GameController.FitCameraToBoard`).

Motion is small and constant (`Client/Motion.cs`): the characters bob, call-to-action buttons
pulse, the win rays turn slowly, and worried Poppy trembles. Panels pop in with an ease-out-back
curve, and pressed buttons dip.

## Kenney sprites used

| Pack | Used for |
|---|---|
| Puzzle Pack 2 | the four gems (heart, circle, diamond, star), the rocket, the crate, the board cell |
| Animal Pack Redux | Poppy (rabbit) and Hoot (owl) |
| Foliage Pack | the boulder, flowers, bare and blooming trees, the bush |
| Background Elements Redux | the hills background, clouds, the fence |
| Particle Pack | the star used for every particle burst (spark and smoke are fetched but not used yet) |
| UI Pack | the star icon |
| Interface Sounds | pop, rocket, crate, invalid tap, win and lose sounds |

`fetch_assets.py` reads Kenney's download link from each asset page (the same request the
site's download button makes), caches the zips in `.cache/kenney` and copies only the files listed
in its `PACKS` table. Run `python3 tools/fetch_assets.py --list` to see everything in each pack
when picking a new sprite.

## Logo and icon

`tools/make_logo.py` builds the logo as SVG:
- "Bloom" sits in pink and "Blast" in gold, with petals and a leaf, and Poppy's head on the side.
- The Fredoka letters are turned into outline paths with fontTools, so the SVG renders the same
  everywhere without the font installed.
- `rsvg-convert` renders the PNGs: the README logo, the in-game title and the 1024 x 1024 app icon.
