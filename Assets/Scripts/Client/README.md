# Client: the Unity side

Draws, animates, plays sounds, reads taps and runs the screen flow. It holds **no game rules**: it
asks [Core](../Core/README.md) and shows the answer.

## Flow and world

| File | What it is |
|---|---|
| `GameController.cs` | the entry point and the only class that knows the screen flow (Home, Level start, Playing, Win or Lose, Tasks). It also runs autoplay, saves and the camera fit |
| `BoardView.cs` | draws a `Board` with sprites and plays a `MoveResult`: gems merging into a rocket, pops, crate damage, bouncy falls, refills, particles, a mask so new gems appear from the top edge, and the wooden frame |
| `Backdrop.cs` | the hills background (cover-fit to the camera) and drifting clouds |
| `CameraShake.cs` | a short shake when a rocket fires |
| `PointerInput.cs` | one tap per frame from mouse or touch, whichever input backend the project uses |
| `Tween.cs` | tiny coroutine tweens and easing curves (no DOTween) |
| `DemoCapture.cs` | `-capture <dir>`: saves frames for the README GIF |
| `LaunchFlags.cs` | reads the QA flags (`-autoplay`, `-progress`, ...). It ignores them in the browser, so the web demo always starts as a normal game |

## Screens (built in code from the design mockups)

| File | Screen |
|---|---|
| `HomeScreen.cs` | stars, logo, area progress, the garden with Poppy and Hoot, Level N, the next task |
| `LevelStartScreen.cs` | goals, moves, Poppy's tip, Play |
| `GameHud.cs` | moves badge, goals panel, Poppy's reactions, pause |
| `WinScreen.cs` | Hooray!, the star and rays, Poppy's win line, Continue |
| `LoseScreen.cs` | Out of moves, what was left, Hoot and Poppy, Try again |
| `TasksScreen.cs` | the area scene, its five tasks and their star costs, Hoot's commentary |

Shared pieces:
- `Ui.cs`: the canvas, layout helpers on the design's 390 x 844 point grid, button hit-testing and
  the pop-in effect.
- `Widgets.cs`: the star pill, speech bubbles, goal tiles, green buttons, ribbons.
- `Motion.cs`: bob, pulse, spin and worry.
- `GardenScene.cs`: the area diorama. Each task swaps a storm prop for a restored one.

## Data and words

| File | What it is |
|---|---|
| `Theme.cs` | a ScriptableObject holding every sprite, sound and colour token, filled by `ProjectBuilder` |
| `LevelData.cs` | loads `Resources/Levels/level_NN.json` |
| `GardenBook.cs` | loads `Resources/garden.json` and refuses one whose tasks cost more stars than there are levels |
| `Goals.cs` | counts what's left on a board (crates including tough ones, boulders) |
| `Lines.cs` | what Poppy and Hoot say, based on the game state |

## Adding a screen

1. Make a class with a constructor that calls `ui.Layer("Name")`, plus `Show(...)` and `Hide()`.
2. In `Show`, call `_ui.Clear(_layer)` first, then build with `Ui.Top` / `Ui.Bottom` / `Ui.In`
   using the mockup's point values. Pass callbacks for buttons and keep no game state.
3. Create it in `GameController.Awake`, hide it in `HideAll`, and add a phase if it changes the flow.
