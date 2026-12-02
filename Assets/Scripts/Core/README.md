# Core: the game rules

Plain C# with **no `UnityEngine` reference** (`noEngineReferences` in `BlastPuzzle.Core.asmdef`).
Everything here runs in Unity, in `dotnet test` and inside the LevelLab simulator unchanged.

| File | What it is |
|---|---|
| `Types.cs` | `TileKind` (4 gem colours, 2 rocket directions, crate, stone), `Tile` (kind + HP), `Cell`, the `Fall` / `Damage` / `Spawn` records, and the `IRandom` seam with `SystemRandom` |
| `Board.cs` | the immutable board. `Tap` clears a group or fires a rocket, applies damage, gravity and refill, and returns a `MoveResult`. It also has `GroupAt` (flood fill), `HasMove`, `RerollCubes` and `ForcePair` for deadlocks |
| `MoveResult.cs` | everything one tap changed, in the order the view animates it |
| `Game.cs` | a level in progress: board, moves left, `Playing` / `Won` / `Lost`. Only valid taps spend a move, and a stuck board is rescued before the player sees it |
| `BoardText.cs` | the text format for boards, used by level files and tests (see [Resources](../../Resources/README.md)) |
| `GreedyBot.cs` | the simple player behind `-autoplay` and LevelLab (scoring in [level-design.md](../../../docs/level-design.md#the-bot)) |
| `Garden.cs` | the star economy: `Win` (+1 star on a first clear), `DoTask` (spend stars), `Save` / `Load` |

## Rules of a tap

1. A tap on a **rocket** fires it. Every tile in its row (H) or column (V) is hit, and another
   rocket in that line fires too, through a queue, so chains resolve in order.
2. A tap on a **gem** finds its group. A group of fewer than 2 is not a move.
3. Every **crate** touching the group takes one hit, however many of the group's gems touch it.
   **Stones** ignore blasts. A rocket hits every obstacle in its line once. A tough crate has 2 HP.
4. A group of 4 or more leaves a **rocket** on the tapped cell, pointing a random direction.
5. Tiles **fall** into the gaps, column by column, then new gems **spawn** from the top.
6. `Game` counts the move, checks win (no obstacles left) and loss (no moves left), and if the new
   board has no valid move, rerolls the gem colours (up to 10 times) and then forces a pair.

## Conventions

- **Immutable:** nothing is mutated after construction. `Tap`, `DoTask` and `Win` return new objects.
- **Deterministic:** all randomness goes through `IRandom`, so a seed or a `FixedRandom` replays a game exactly.
- `(0,0)` is the **bottom-left** cell. Board text lists rows **top first**, as they look on screen.
