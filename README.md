<p align="center"><img src="docs/logo.png" alt="Bloom Blast" width="380"></p>

<p align="center"><b>A cosy tap-blast puzzle game made in Unity 6.</b><br>
Blast gems, break the storm's crates and boulders, and bring a bunny's garden back to life.</p>

<p align="center">
<a href="https://ceydaakin.github.io/bloom-blast/"><b>▶ Play it in your browser</b></a>
</p>

<p align="center">
<img src="docs/demo.gif" alt="Gameplay: prologue, journey, home, level start, playing, win, garden task" width="300">
</p>

<p align="center">
<a href="#the-story">Story</a> ·
<a href="#how-to-play">How to play</a> ·
<a href="#screens">Screens</a> ·
<a href="#the-garden">The garden</a> ·
<a href="#under-the-hood">Under the hood</a> ·
<a href="#documentation">Docs</a> ·
<a href="#run-it">Run it</a>
</p>

---

## The story

A storm swept through the garden overnight. Crates are piled on the paths, boulders have rolled
into the vegetable beds and the pond is full of waterlogged boxes.

<table>
<tr>
<td width="110" align="center"><img src="Assets/Art/Character/poppy.png" width="88" alt="Poppy"></td>
<td><b>Poppy</b> is the gardener: brave, cheerful and certain that every pile can be cleared.
She gives you a tip before each level, cheers when you make a rocket, and starts to tremble when you
are down to your last few moves.</td>
</tr>
<tr>
<td align="center"><img src="Assets/Art/Character/hoot.png" width="80" alt="Hoot"></td>
<td><b>Hoot</b> is the owl who lives in the old apple tree. He is sure everything will go wrong,
counts every move out loud and is secretly the proudest of all when a task is done.</td>
</tr>
</table>

A short storybook prologue tells this the first time you open the game, and the journey screen
(tap the area card on Home) shows each area's part of the story.

Each level you win earns a star, and each star goes into fixing the garden: clearing the path,
replanting a tree, mending the fence. Five areas, fifty levels, one garden in full bloom at the end.

## How to play

Tap a group of **two or more** touching gems of the same colour to clear it. Clear all the
obstacles before you run out of moves.

| | | |
|:---:|---|---|
| <img src="Assets/Art/Tiles/red.png" width="40"> <img src="Assets/Art/Tiles/green.png" width="40"> <img src="Assets/Art/Tiles/blue.png" width="40"> <img src="Assets/Art/Tiles/yellow.png" width="40"> | **Gems** | Four colours, each with its own shape (heart, circle, diamond, star), so colour-blind players can tell them apart. |
| <img src="Assets/Art/Tiles/rocket.png" width="48"> | **Rocket** | Clear **four or more** gems and a rocket appears where you tapped. Tap it to clear its whole row or column. A rocket that hits another rocket fires it too. |
| <img src="Assets/Art/Tiles/crate.png" width="40"> | **Crate** | Breaks when you clear gems right next to it. |
| <img src="Assets/Art/Tiles/crate_tough.png" width="40"> | **Tough crate** | Soaked in the pond: takes two hits. The first one snaps its straps. |
| <img src="Assets/Art/Tiles/stone.png" width="48"> | **Boulder** | Too heavy for a blast. Only a rocket cracks it. |

Gems fall to fill the gaps and new ones drop in from the top. If the board ever has no move left,
it reshuffles by itself, so you are never stuck.

## Screens

<table>
<tr>
<td align="center"><img src="docs/screens/prologue.png" width="200"><br><b>Prologue</b><br><sub>the night of the storm, in three panels</sub></td>
<td align="center"><img src="docs/screens/journey.png" width="200"><br><b>The story so far</b><br><sub>five areas along the garden path</sub></td>
<td align="center"><img src="docs/screens/task-done.png" width="200"><br><b>Task done</b><br><sub>the garden grows back, Poppy cheers</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/screens/home.png" width="200"><br><b>Home</b><br><sub>the garden, your stars and the next task</sub></td>
<td align="center"><img src="docs/screens/level-start.png" width="200"><br><b>Level start</b><br><sub>goals, moves and Poppy's tip</sub></td>
<td align="center"><img src="docs/screens/in-game.png" width="200"><br><b>In game</b><br><sub>tough crates on level 21</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/screens/win.png" width="200"><br><b>Hooray!</b><br><sub>+1 star to spend in the garden</sub></td>
<td align="center"><img src="docs/screens/close-fail.png" width="200"><br><b>So close!</b><br><sub>what was left, and a one-tap retry</sub></td>
<td align="center"><img src="docs/screens/tasks.png" width="200"><br><b>Garden tasks</b><br><sub>stars become flowers, trees and fences</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/screens/rocket.png" width="200"><br><b>Two moves left</b><br><sub>Poppy worries, a rocket waits</sub></td>
<td align="center"><img src="docs/screens/boulders.png" width="200"><br><b>Veggie Beds</b><br><sub>boulders only crack under rockets</sub></td>
<td align="center"><img src="docs/screens/late-game.png" width="200"><br><b>Greenhouse</b><br><sub>everything at once, level 41</sub></td>
</tr>
</table>

## The garden

The fifty levels are split over five areas. Each area brings **one new idea** and teaches it on a
level of its own, with the tool you need already on the board:

| Area | Levels | What's new | Its five tasks |
|---|---|---|---|
| 🌸 **Front Gate** | 1-10 | crates; your first rocket on level 3 | clear the path, replant the apple tree, plant the flower bed, fix the fence, paint the gate |
| 🥕 **Veggie Beds** | 11-20 | boulders (level 11 hands you two rockets aimed at them) | dig the carrot rows, plant the pear tree, sow the lettuce, build the bean fence, grow the pumpkins |
| 🐸 **Pond** | 21-30 | tough crates | clean the pond edge, plant the willow, bring back the lilies, fence the frog corner, light the lanterns |
| 🍒 **Orchard** | 31-40 | all three together on bigger boards | prune the hedges, plant the cherry tree, sow the wildflowers, mend the orchard fence, set the picnic table |
| 🌻 **Greenhouse** | 41-50 | the toughest mixes | sweep the glass, plant the lemon tree, pot the seedlings, fix the trellis, grow the giant sunflower |

Every area's tasks cost exactly ten stars, one per level, so finishing an area's levels always
finishes its garden. Every 5th level is a harder one and every 10th is the area's big finale, and
then the next level eases off again so you can breathe.

## Under the hood

- **The rules are plain C#** (`Assets/Scripts/Core`): no `UnityEngine` reference, immutable `Board`
  and `Game`, and randomness behind an `IRandom` seam. A tap returns a `MoveResult` describing every
  change, and the Unity side only animates it.
- **39 tests** run both in Unity's Test Runner and on plain .NET (`dotnet test`), so CI checks the
  rules without a Unity license. Each guard was checked by breaking it on purpose and watching its
  test fail.
- **Levels are tuned by simulation.** `tools/LevelLab` plays each level 300 times with the built-in
  bot and sets the move count from the results. The chart shows the saw-tooth it produces: each
  area's hard levels and finale get fewer spare moves, then the next level drops back.

  <p align="center"><img src="docs/difficulty.png" alt="Moves per level and bot win rate per level, coloured by tutorial, normal, hard and finale" width="720"></p>

- **The UI is drawn from design tokens.** The nine screens were designed as phone mockups first.
  `tools/make_ui.py` turns their colours and corner radii into 9-slice sprites, and the screens are
  laid out in code with the mockups' own measurements.
- **The characters are frame-animated.** `tools/make_characters.py` renders Poppy and Hoot in each
  mood (happy, talking, cheering, worried, sad) with blink and glance frames, and `CharacterView`
  flips them and adds a bob, hop, shiver or droop.
- **Everything is generated from code:** the art import settings, the theme, the scene, the player
  settings and the builds. A fresh clone needs no hand-wiring in the editor.

## Documentation

| Doc | What's inside |
|---|---|
| [Game design](docs/game-design.md) | pillars, the core and meta loops, characters, obstacles, difficulty, the research behind it |
| [Architecture](docs/architecture.md) | layers, what happens on one tap, the screen flow, saves |
| [Level design](docs/level-design.md) | how LevelLab builds and tunes the 50 levels, and how to change the curve |
| [Art and UI](docs/art-and-ui.md) | the asset pipeline, the UI kit, the logo, layout rules |
| [Testing](docs/testing.md) | what the tests cover, mutation checks, CI, autoplay recordings |
| [Level report](docs/levels.md) | every level's size, obstacles, moves and bot win rate |

Each code folder has its own README too: [Core](Assets/Scripts/Core/README.md),
[Client](Assets/Scripts/Client/README.md), [Editor](Assets/Editor/README.md),
[Tests](Assets/Tests/README.md), [Resources](Assets/Resources/README.md), [tools](tools/README.md).

## Run it

The quickest way: **[play the web build](https://ceydaakin.github.io/bloom-blast/)** (desktop or
mobile browser, about 13 MB).

To build it yourself, you need **Unity 6000.3.29f1** (Unity 6.3 LTS). Open the folder in Unity Hub
and press **Play**.

Or build from the terminal:

```sh
python3 tools/fetch_assets.py      # download the CC0 art and sound packs, copy what the game uses
python3 tools/make_ui.py           # draw the UI kit
UNITY=/Applications/Unity/Hub/Editor/6000.3.29f1/Unity.app/Contents/MacOS/Unity
$UNITY -batchmode -quit -projectPath . -executeMethod BlastPuzzle.Editor.ProjectBuilder.Setup
$UNITY -batchmode -quit -projectPath . -executeMethod BlastPuzzle.Editor.ProjectBuilder.BuildMac
open Builds/macOS/BloomBlast.app
```

`BuildIOS` (an Xcode project), `BuildAndroid` (an APK) and `BuildWeb` (the browser demo) work the
same way. `tools/publish_web.sh` puts the web build on GitHub Pages. Handy player flags (desktop
builds only; the web build always starts as a normal game):

| Flag | Does |
|---|---|
| `-autoplay` | the built-in bot plays, presses buttons and spends stars |
| `-reset-progress` | start from a fresh save |
| `-progress 20,0,10` | start from a given save: levels cleared, stars, tasks done (here: level 21) |
| `-capture <dir>` `-capture-seconds 45` | save every frame as a PNG (how the GIF above was made) |

## Credits

- Art and sounds by [Kenney](https://kenney.nl), released as CC0: Puzzle Pack 2, Animal Pack Redux,
  Foliage Pack, Background Elements Redux, Particle Pack, UI Pack and Interface Sounds.
- [Fredoka](https://fonts.google.com/specimen/Fredoka) font, SIL Open Font License.
- Game design, code, levels, story and UI by Ceyda Akın.
