<p align="center"><img src="docs/logo.png" alt="Bloom Blast" width="360"></p>

# Bloom Blast

A tap-blast puzzle game made in Unity 6. A storm wrecked Poppy the bunny's garden. Clear the crates and
boulders it left behind, earn a star for every level you win, and spend the stars to bring the garden
back, one task at a time. Hoot the owl worries the whole way.

<p align="center"><img src="docs/demo.gif" alt="Autoplay recording: home, level start, play, win, garden task" width="300"></p>

*Recorded from the game itself: `-autoplay` plays with the built-in bot and `-capture` saves the frames.*

## The game

- **Tap** a group of 2 or more same-coloured gems to clear it. A group of **4 or more** leaves a
  **rocket** behind, and tapping the rocket clears its whole row or column. Rockets set each other off.
- **Crates** break when you clear gems next to them. **Tough crates** take two hits. **Boulders** only
  crack under a rocket.
- **50 levels in 5 garden areas** (Front Gate, Veggie Beds, Pond, Orchard, Greenhouse). Each area
  brings one new idea and teaches it on a level of its own.
- **Stars buy garden tasks.** Each area has five tasks, and each task changes the garden scene
  (crates become a flower path, a bare tree blooms, a fence goes up).
- **Characters show the stakes.** Poppy gives a tip before each level, cheers you on, and trembles
  when you are down to your last few moves. Hoot fusses about what is left.
- **Game feel:** gems merge into rockets, tiles fall with a bounce, crates burst into particles,
  rockets shake the screen, a sound plays on every action, and a lost level ends on a "so close"
  screen with a one-tap retry.

## How it is built

```
Assets/Scripts/Core     the rules: pure C#, no UnityEngine reference, immutable Board and Game
Assets/Scripts/Client   views only: board animation, UI screens, input, camera
Assets/Editor           generates the theme, scene and player settings from code; builds players
Assets/Tests/EditMode   NUnit tests for Core (run in Unity and on plain .NET)
tools/                  asset fetch, UI kit drawing, logo, and the LevelLab level tuner
```

- **The rules live in one place.** `Board.Tap` returns a `MoveResult` (cleared, damaged, rocket
  spawned, falls, refills) and the view plays it back as animation. The client never re-implements
  a rule.
- **Randomness goes through `IRandom`**, so tests and simulations replay exactly.
- **38 tests** cover groups, rockets and chains, gravity, refill, deadlock rerolls, tough crates, the
  bot and the star meta. The same files run as Unity EditMode tests and under `dotnet test`, so CI
  needs no Unity license. Each guard was checked by breaking it and watching its test fail.
- **The project is generated from code.** `ProjectBuilder.Setup` creates the theme asset, the scene
  and the player settings, so a fresh clone needs no hand-wiring in the editor.

### Levels tuned by simulation

`tools/LevelLab` builds each level from a difficulty curve, then plays it 300 times with the
built-in bot on the real Core rules:

- **Move count:** `moves` is the bot's median moves-to-clear times a slack. Tutorials get the most
  spare moves and area finales the fewest.
- **The curve is a saw-tooth.** Every 5th level is hard, the 10th closes the area, and the next one
  drops back down.
- **Every shipped level is proven beatable.** A layout the bot cannot clear is re-rolled.

| beat | levels | bot win rate |
|---|---|---|
| tutorial | 1, 3, 11, 21 | 92% |
| normal | the rest | 81% |
| hard | 5, 15, 25, 35, 45 | 67% |
| area finale | 10, 20, 30, 40, 50 | 60% |

The full per-level report is in [docs/levels.md](docs/levels.md).

### UI from design tokens

The six screens (home, level start, in game, win, close fail, garden tasks) were designed as
390 x 844 mockups first:
- `tools/make_ui.py` draws the panels, buttons and badges from the mockups' colour tokens and writes
  their 9-slice borders, which `ArtImporter` applies on import.
- Screens are laid out in code with the mockups' own point values.

## Run it

Requires Unity **6000.3.29f1** (Unity 6.3 LTS). Open the folder in Unity Hub and press Play, or work
headless:

```sh
python3 tools/fetch_assets.py      # download the CC0 art and sound packs, copy what the game uses
python3 tools/make_ui.py           # draw the UI kit
UNITY=/Applications/Unity/Hub/Editor/6000.3.29f1/Unity.app/Contents/MacOS/Unity
$UNITY -batchmode -quit -projectPath . -executeMethod BlastPuzzle.Editor.ProjectBuilder.Setup
$UNITY -batchmode -quit -projectPath . -executeMethod BlastPuzzle.Editor.ProjectBuilder.BuildMac
open Builds/macOS/BloomBlast.app

dotnet test tests-dotnet/Core.Tests.csproj           # rules tests, no Unity needed
dotnet run -c Release --project tools/LevelLab       # regenerate and re-tune all 50 levels
```

`BuildIOS` (Xcode project) and `BuildAndroid` (APK) are there too. Player flags for testing:
- `-autoplay` lets the bot play.
- `-reset-progress` starts from a fresh save.
- `-progress 20,0,10` starts at level 21, given as cleared, stars, tasks.
- `-capture <dir>` saves frames.

## Credits

- Art and sounds: [Kenney](https://kenney.nl) (CC0): Puzzle Pack 2, Animal Pack Redux, Foliage
  Pack, Background Elements Redux, Particle Pack, UI Pack, Interface Sounds.
- Font: [Fredoka](https://fonts.google.com/specimen/Fredoka) (SIL Open Font License).
- Game design, code, levels, story and UI: Ceyda Akın.
