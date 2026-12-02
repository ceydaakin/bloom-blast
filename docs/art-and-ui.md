# Art and UI

Every image in the game is either a CC0 sprite from [Kenney](https://kenney.nl) or drawn by a script
in `tools/`. Nothing is hand-placed in the editor, so the whole look can be rebuilt from a clean
clone with three commands.

```sh
python3 tools/fetch_assets.py       # Kenney packs -> Assets/Art (tiles, world, sounds) + fonts
python3 tools/make_ui.py            # UI kit, sky, story panels -> Assets/Art (+ slices.json)
python3 tools/make_characters.py    # Poppy and Hoot animation frames -> Assets/Art/Character
python3 tools/make_logo.py          # logo and app icon -> docs/ and Assets/Art/UI
```

## Art direction

A warm storybook garden at dawn: cream paper, dark ink text, one orange accent, soft sand outlines
and a pale sky fading to blue. The palette and type come from the team's design system.

| Token | Value | Used for |
|---|---|---|
| ink | `#2E2006` | text, icons, the dark reward pill |
| muted | `#6B6457` | captions in DM Mono ("AREA 1 OF 5", "GOALS") |
| sand | `#D3C4A9` | outlines and the board tray |
| cream / panel | `#FBF0DC` / `#FDF6EA` | pages, cards and bubbles |
| orange | `#F34612`, ring `#C9380B`, depth `#A8300A` | the one main action, low moves, the current area |
| cells | `#F6ECD8` / `#EFE2C8` | the checkered board |
| sky | `#F7F0DE` to `#C4D5E3` to `#86A9C9` | the backdrop behind every screen |

Orange means "this is what to do next"; everything else stays quiet.

Type: **Young Serif** for titles, **DM Sans** (Regular, SemiBold, Bold) for body and buttons,
**DM Mono** for small labels. All are OFL fonts fetched from google/fonts by `fetch_assets.py`
(variable fonts are cut to static instances with fontTools); licences sit in `Assets/Art/UI/Licenses`.

## The UI kit

<p align="center"><img src="ui-kit.png" alt="Panels, cards, bubbles, pills, the orange button, stars, icons, rays, Poppy, Hoot and the tough crate" width="640"></p>

`tools/make_ui.py` draws each shape from the tokens above:

- Shapes are rounded boxes with a thin sand ring and, for cards and the button, a solid "depth"
  edge underneath.
- They are drawn at **3x** the design's point size and supersampled 4x for smooth edges.
- For every stretchable sprite it writes the **9-slice border** to `Assets/Art/UI/slices.json`.
  `Assets/Editor/ArtImporter.cs` reads that file on import, sets each sprite's border and gives it
  a full-rect mesh. A panel then stretches to any size while its corners and shadow stay crisp.
- The client sets `Image.pixelsPerUnitMultiplier = 3`, so one sprite pixel equals a third of a
  design point.

The same script draws the **tough crate** (the normal crate with two iron straps and rivets, so it
reads as "stronger" at a glance), the **wooden board frame** (sliced by a `SpriteRenderer` around
the board) and the **sun rays** behind the win star. It also paints the sky backdrop, the garden
scene behind the tasks header, and the prologue's storm, morning and sunrise panels plus the
journey path (`Assets/Art/Story`).

## Characters

`tools/make_characters.py` renders Poppy and Hoot from SVG templates in `tools/characters/`:
one set of frames per mood (Poppy: happy, talk, cheer, worried; Hoot: happy, worried, sad), each
with open, blink, look-left and look-right frames, plus a mouth-shut frame for talking and cheering.
`Client/CharacterView.cs` blinks every few seconds, glances now and then, flaps the mouth while
talking, and moves the body by mood: a bob, a cheering hop, a worried shiver or a sad droop.

## Screens and layout

The nine screens were first designed as 390 x 844 point phone mockups. The code uses the mockups'
own numbers:

- The canvas reference size is 390 x 844. On screens wider than the design (most phones), the
  scaler matches height; on narrower ones, it matches width.
- `Ui.Top(rect, x, y, w, h)` places a box on a 390-point column centred on the screen, measured
  from the top. `Ui.Bottom` measures from the bottom. A screen can be checked against its mockup
  number by number.
- HUD bands are fixed (132 points at the top, 140 at the bottom). The camera fits the board into
  the space between them (`GameController.FitCameraToBoard`).

Motion is small and constant (`Client/Motion.cs`): call-to-action buttons pulse, the win rays
turn slowly and the storm tree sways; the characters animate themselves (see above). Panels pop in with an ease-out-back
curve, and pressed buttons dip.

## Kenney sprites used

| Pack | Used for |
|---|---|
| Puzzle Pack 2 | the four gems (heart, circle, diamond, star), the rocket, the crate, the board cell |
| Foliage Pack | the boulder, flowers, bare and blooming trees, the bush |
| Background Elements Redux | clouds, the fence |
| Particle Pack | the star used for every particle burst (spark and smoke are fetched but not used yet) |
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
