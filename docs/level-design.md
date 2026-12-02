# Level design

All 50 levels are generated and tuned by `tools/LevelLab`, a small .NET console app that compiles
the game's own Core rules. Nothing about difficulty is guessed: every number in a level file comes
from a simulation.

```sh
dotnet run -c Release --project tools/LevelLab   # about 10 seconds: writes 50 levels + docs/levels.md
python3 tools/plot_levels.py                     # redraws docs/difficulty.png from the report
```

<p align="center"><img src="difficulty.png" alt="Moves per level and bot win rate, by beat" width="720"></p>

## The pipeline

```mermaid
flowchart LR
    Curve["Curve.For(n)<br>size, obstacles, beat, slack"] --> Layout["Layout.Build<br>rows with ? c C s H V"]
    Layout --> Sim["300 simulated games<br>GreedyBot on Core rules"]
    Sim -->|"cleared in under 97% of runs"| Layout
    Sim --> Moves["moves = median x slack"]
    Moves --> Files["level_NN.json + docs/levels.md"]
    Story["story.json<br>Poppy's lines"] --> Files
```

1. **Curve** (`Curve.cs`) decides, for level *n*:
   - the board size;
   - how many crates, tough crates and boulders it has;
   - how many rockets are pre-placed;
   - its *beat* (tutorial, normal, hard or finale), which sets its slack.
2. **Layout** (`Layout.cs`) places them:
   - Obstacles go in the bottom 65% of the board and are mirrored left to right. Symmetric layouts
     read as designed, not random.
   - Boulders go lowest, so the player has to bring rockets down to them.
   - Tutorial rockets stand upright in a boulder's column (or a crate's), so the very first tap
     shows what a rocket does.
   - Every other cell is `?`, a random gem chosen at play time.
3. **Simulation** (`Program.cs`) plays the layout 300 times with different seeds:
   - The player is `GreedyBot` (in Core, also used by `-autoplay`).
   - A run that hasn't won after 250 moves counts as stuck.
   - If fewer than 97% of runs clear the board, the layout is re-rolled. Every shipped level is
     proven beatable.
4. **Moves** = the bot's **median** moves-to-clear × the beat's **slack**, rounded up. The report
   then measures the bot's win rate at exactly that move count, counting stuck runs as losses.

## The curve

| Beat | Which levels | Slack | Bot win rate (avg) |
|---|---|---|---|
| Tutorial | 1, 3, 11, 21 | 2.5 | 92% |
| Normal | the rest | 1.7 at level 1, down to 1.3 at level 50 | 81% |
| Hard | 5, 15, 25, 35, 45 | 1.15 | 67% |
| Area finale | 10, 20, 30, 40, 50 | 1.05 | 60% |

Hard levels and finales also get 2 and 3 extra obstacles. Board sizes and obstacle mixes by area:

| Area | Board | Obstacles |
|---|---|---|
| 1 Front Gate | 6x7, then 7x8 from level 4 | crates (level 1 has only 6) |
| 2 Veggie Beds | 7x8, then 7x9 from level 16 | crates + 2-5 boulders |
| 3 Pond | 7x9 | crates + tough crates + 2 boulders |
| 4 Orchard | 8x9 | all three |
| 5 Greenhouse | 8x10 | all three, more of each |

No board is more than 42% obstacles, so there are always gems to match.

## Why median × slack (and not a percentile)

The first version set moves at a high percentile of the bot's results, for example "the move count
the bot beats 90% of the time". On boulder levels the bot's results had a long tail (median 17
moves, 97th percentile 65), so the percentile handed out 49-65 moves for levels a player clears in
about 20.

Two fixes:

- **A better bot.** While boulders remain, `GreedyBot` builds rockets first and taps the cell of the
  group that lines the new rocket up with a boulder. Then it fires the rocket that is aligned. This
  is what a player does once they learn that only rockets crack boulders, and it shortened the
  tail.
- **Median × slack.** The median is stable, and the slack is a readable design knob per beat. The
  win rate is reported rather than targeted, so it shows what the knob does.

## The bot

`Core/GreedyBot.cs` scores every possible tap:

| Tap | Score |
|---|---|
| a rocket | 1000 + 20 per boulder in its row (H) or column (V) |
| a group of 4+ while boulders remain | 100 + 20 per boulder in line with the best cell + the crate and size score below |
| any group | 10 per crate touching the group + the group size |

It's deliberately simple and doesn't look ahead. That makes it a fair stand-in for a casual player,
not an expert, so the moves it needs are on the generous side.

## Changing the levels

- **Difficulty:** edit the constants at the top of `Curve.cs` (slack per beat, obstacle growth,
  board sizes), re-run LevelLab and check `docs/levels.md` and the chart.
- **Story lines:** edit `tools/LevelLab/story.json` (one entry per level) and re-run.
- **A hand-made level:** write a `level_NN.json` yourself. Note that LevelLab rewrites all 50 files
  on every run, so keep hand-made levels out of its range or add them to the generator.

The board text format is in [Assets/Resources/README.md](../Assets/Resources/README.md).
