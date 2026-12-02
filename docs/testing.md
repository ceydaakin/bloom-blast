# Testing

Three kinds of checks, from fastest to slowest:

| Check | Runs | Proves |
|---|---|---|
| **Unit tests** (39) | `dotnet test` in about 1 s, or Unity's Test Runner | the rules and the star economy |
| **Level simulation** | `dotnet run --project tools/LevelLab` in about 10 s | every level is beatable, and how hard it is |
| **Autoplay recording** | the built player with `-autoplay -capture` | the real game flows from screen to screen |

## Unit tests

The tests live in `Assets/Tests/EditMode` and test only `Assets/Scripts/Core`. Because Core has no
`UnityEngine` reference, the same files compile in two places:

- in Unity as an EditMode test assembly (`BlastPuzzle.Tests.EditMode.asmdef`);
- on plain .NET 8 through `tests-dotnet/Core.Tests.csproj`, which includes both folders' `.cs`
  files and pins C# 9 to match Unity.

```sh
dotnet test tests-dotnet/Core.Tests.csproj
# or in Unity, headless:
Unity -batchmode -projectPath . -runTests -testPlatform EditMode -testResults results.xml
```

What they cover:

| File | Covers |
|---|---|
| `BoardTests.cs` | groups (edges only, not diagonals), lone cubes and obstacles are not moves, rocket spawn on the tapped cell, a rocket clearing its row, rocket chains, crates breaking from blasts but stones not, rockets breaking stones, gravity before refill, the original board staying unchanged |
| `GameTests.cs` | valid taps spend a move and invalid ones don't, win on the last obstacle, loss on the last move, finished games ignore taps, `?` cells need a random source, stuck boards reroll and keep their obstacles |
| `BotAndToughCrateTests.cs` | tough crates take two hits and round-trip through level text, the bot's choices (rocket first, crate-breaking groups, rocket-building while boulders remain, firing the rocket aimed at a boulder, reporting a stuck board) |
| `GardenTests.cs` | a first win earns a star and a replay doesn't, tasks spend stars and need enough of them, saves round-trip, unreadable saves start fresh |

Randomness is injected: `FixedRandom` hands out a scripted sequence of colours and rocket
directions, so a test states exactly which gems fall in.

## Proving a guard can fail

A green test can pass for the wrong reason. Each rule's test was checked by breaking the rule on
purpose and making sure the test then fails, for example:
- making crates immune to blasts;
- dropping the bot's rocket-building bonus or its rocket-aiming weight to 0.

This caught two tests that passed even with the rule removed:
- In one, the bot's preferred group also touched a crate.
- In the other, scan order alone picked the right rocket.

Both boards were redesigned until the test depended on the rule.

## Continuous integration

`.github/workflows/tests.yml` runs `dotnet test` on every push and pull request on Ubuntu with the
.NET 8 SDK. It needs no Unity install or license, because the rules don't depend on Unity.

## Autoplay and recordings

The player accepts flags that make it test and film itself:

```sh
Builds/macOS/BloomBlast.app/Contents/MacOS/"Bloom Blast" \
  -autoplay -reset-progress -capture /tmp/frames -capture-seconds 48
```

- `-autoplay` uses `GreedyBot` for moves and presses the same buttons a player would. It opens
  the level, taps Play, spends stars on tasks when it can afford them, continues after a win and
  retries after a loss.
- `-capture` saves a PNG every 1/15 s of game time (`Time.captureDeltaTime`), so the recording is
  smooth however slow the disk is. It quits after `-capture-seconds`.
- `-progress 20,0,10` starts from a given save to film later areas.

The README GIF is made from these frames with ffmpeg:

```sh
ffmpeg -framerate 15 -start_number 14 -i /tmp/frames/frame_%04d.png \
  -vf "fps=12,scale=300:-1:flags=lanczos,split[a][b];[a]palettegen=max_colors=128[p];[b][p]paletteuse=dither=bayer:bayer_scale=4" \
  docs/demo.gif
```

The web build is checked the same way a player would use it. It is served locally
(`python3 -m http.server` in `Builds/Web`) and driven with Playwright: real clicks on Level, Play and
the board, with screenshots after each move. That pass caught two bugs the desktop recordings
missed:
- The web build started in autoplay. The flags are now read only on desktop (`LaunchFlags`).
- A rocket that fell with gravity was drawn as a gem. `BoardView` now reads the rocket where it
  lands, and `New_rocket_falls_into_the_cleared_cell_below_it` pins the Core side.

Frames before 14 are the Unity splash fading out. On macOS the display must be awake for the
player to render: a locked or sleeping screen stalls the capture at frame 1. Run
`caffeinate -u -d` alongside it.
