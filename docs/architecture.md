# Architecture

## Layers

```mermaid
flowchart LR
    subgraph Core["Core (pure C#, no UnityEngine)"]
        Board --> MoveResult
        Game --> Board
        Garden
        GreedyBot --> Board
        BoardText --> Board
    end
    subgraph Client["Client (Unity)"]
        GameController --> Screens["Prologue / Home / Journey / LevelStart / GameHud / Win / Lose / Tasks / TaskDone"]
        GameController --> BoardView
        Screens --> Ui["Ui kit + Widgets"]
    end
    subgraph Editor
        ProjectBuilder
        ArtImporter
    end
    Tests["EditMode tests"] --> Core
    LevelLab["tools/LevelLab"] --> Core
    Client --> Core
    Editor --> Client
```

| Layer | Folder | Owns | May use |
|---|---|---|---|
| **Core** | `Assets/Scripts/Core` | every game rule: groups, rockets, damage, gravity, refill, win/lose, deadlock rescue, the star economy, the bot | nothing but the .NET base library (`noEngineReferences` in its asmdef) |
| **Client** | `Assets/Scripts/Client` | drawing, animation, sound, input, screens, camera, saving | Core, `UnityEngine.UI`, the Input System |
| **Editor** | `Assets/Editor` | import settings, generating the theme, scene and player settings, builds | Client (to fill the `Theme`) |
| **Tests** | `Assets/Tests/EditMode` | NUnit tests of Core | Core only |
| **Tools** | `tools/` | asset fetching, UI sprite drawing, the logo, level generation and tuning | Core (LevelLab compiles the same source files) |

**The rule:** a game rule lives in Core only. The Client never decides whether a tap is valid, what
breaks or who won. It asks Core and animates the answer. That is why the same rules can run in the
editor, in the player, in `dotnet test` and in a 15,000-game simulation.

## One tap, end to end

```mermaid
sequenceDiagram
    participant P as Player
    participant GC as GameController
    participant G as Core.Game
    participant B as Core.Board
    participant V as BoardView
    participant H as GameHud
    P->>GC: tap (screen point)
    GC->>GC: Ui.TryTap? (buttons first)
    GC->>V: TryGetCell(world point)
    GC->>G: Tap(cell, rng)
    G->>B: Tap(cell, rng)
    B-->>G: MoveResult (cleared, damaged, rocket, falls, spawns, next board)
    G-->>GC: TapOutcome (new Game, MoveResult)
    GC->>H: SetMoves
    GC->>V: Play(MoveResult) (merge, pop, damage, fall, refill)
    GC->>H: SetGoals + Poppy's line
    GC->>GC: Won? Lost? next screen
```

`MoveResult` is the contract between the rules and the view. It lists:

- `Cleared`: the cells emptied, either the group or everything a rocket hit.
- `Damaged`: obstacles hit, with the HP each has left (0 means it breaks).
- `RocketSpawned`: the cell where a new rocket appears, if any.
- `Falls`: tiles moving down. They are listed bottom-up per column, so the view always moves a tile
  into a free cell.
- `Spawned`: the new gems dropping in from the top.
- `Next`: the board after the move.

The view plays these in order and keeps no state of its own about the rules. If Core rerolls a
stuck board after the move, the controller sees that `Game.Board` differs from `MoveResult.Next`
and redraws.

## Immutability and the random seam

- `Board`, `Game` and `Garden` never change after they are built. `Tap` and `DoTask` return new
  objects. A test can hold the "before" board and compare, and the view gets `before` for free to
  colour its particles.
- Everything random (refill colours, rocket direction) goes through `IRandom`. Tests use
  `FixedRandom` to script exact outcomes, and LevelLab seeds each run, so any simulated game can be
  replayed.

## Screen flow

```mermaid
stateDiagram-v2
    [*] --> Prologue: fresh garden, first launch
    [*] --> Home
    Prologue --> Home: Let's fix the garden
    Home --> LevelStart: Level N
    Home --> Journey: area card
    Journey --> Prologue: Prologue (returns to the journey)
    Journey --> Home: back
    Home --> Tasks: next task card
    Tasks --> TaskDone: Plant (spend stars)
    TaskDone --> Home: Keep going
    Tasks --> Home: back
    LevelStart --> Playing: Play
    LevelStart --> Home: close
    Playing --> Won: all obstacles cleared
    Playing --> Lost: out of moves
    Playing --> Home: pause
    Won --> Tasks: Continue, a task is affordable
    Won --> Home: Continue (+1 star on a first win)
    Lost --> Playing: Try again (no popup)
    Lost --> Home: back to the garden
```

- `GameController` is the only class that knows the flow. Each screen is a small class with
  `Show(...)` and `Hide()`. It rebuilds its layer from the data it is given and reports button taps
  through callbacks, so screens hold no game state.
- Buttons don't use Unity's EventSystem. `Ui` keeps a list of button rects, and the controller
  hit-tests each tap against them first (topmost first) before treating it as a board tap. While
  a move animates, taps are ignored.
- Autoplay (`-autoplay`) drives the same callbacks a player would press, so recordings show the
  real flow.

## Saves

`PlayerPrefs` key `bloom-blast.garden` holds `cleared,stars,tasks`, for example `12,3,4`.
`Garden.Load` treats anything unreadable as a fresh start: a missing key, the old single-number
save from the first version, or negative numbers. The player flag `-progress 20,0,10` loads a given
save for QA.

## Data files

| File | Read by | Holds |
|---|---|---|
| `Assets/Resources/Levels/level_NN.json` | `LevelData.LoadAll` | board rows, moves, the hard flag, Poppy's intro and outro |
| `Assets/Resources/garden.json` | `GardenBook.Load` | the 5 areas, their tasks and star costs |
| `Assets/Art/UI/slices.json` | `ArtImporter` | the 9-slice border of every stretchable UI sprite |

Formats are described in [Assets/Resources/README.md](../Assets/Resources/README.md).

## Why build the scene from code

`ProjectBuilder.Setup` creates the `Theme` asset (every sprite, sound and colour), the scene (a
camera and a `GameController`) and the player settings. The scene file is regenerated rather than
hand-edited, so the project can be rebuilt headless in CI, and a reskin means changing art and
the theme, not code.
