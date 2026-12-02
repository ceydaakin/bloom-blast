# Game design

Bloom Blast is a short-session tap-blast puzzle game with a garden-restoration meta loop. This
page explains what the game is trying to make the player feel, and why each system is the way it is.

## Pillars

1. **One tap, one satisfying result.** Every tap that counts gets a pop, a sound and particles.
   Bigger groups feel bigger: four or more gems merge into a rocket, and a rocket shakes the screen.
2. **Every win changes something you can see.** A star is not a score. It turns straight into a
   restored piece of the garden.
3. **The characters carry the stakes.** The game doesn't just show "3 moves". Poppy says "Only 2
   left and 3 moves... Fire that rocket!" and trembles, and Hoot worries for you.
4. **Learn one thing at a time.** Each area brings a single new idea, taught on a level of its own
   with the answer already on the board.
5. **Losing should make you want to try again.** The fail screen shows how close you were, and
   retrying takes one tap.

## Core loop (one level)

```
look at the board -> pick a group -> tap -> pop, fall, refill -> goals and moves update -> Poppy reacts
        ^                                                                                    |
        +------------------------------------ until the goals are cleared or moves run out -+
```

- **Goal:** clear every obstacle (crates, tough crates, boulders). Gems are the tool, not the goal.
- **Limit:** a move budget. Only valid taps spend a move; tapping a lone gem or an obstacle costs
  nothing.
- **Rockets:** a group of four or more leaves a rocket on the cell you tapped, so the tap position
  is itself a choice. Tapping a rocket fires it along its row (horizontal) or column (vertical),
  damaging everything in that line. A rocket hit by a rocket fires too, which makes chains.
- **No dead ends:** if a board has no valid move, its gems are re-coloured (obstacles stay put),
  and if ten re-colours fail, one gem is painted to make a pair. The player never gets stuck.

## Obstacles

| Obstacle | Breaks from | Why it exists |
|---|---|---|
| Crate | a blast next to it, or a rocket | the basic goal: teaches "clear near the target" |
| Tough crate | two hits (straps first, then the box) | makes the player plan for a second blast |
| Boulder | rockets only | turns rocket-making from a bonus into a plan |

## Meta loop (the garden)

```
win a level -> +1 star -> spend stars on the next garden task -> the scene changes -> next level
```

- The **first** win of a level earns one star. Replays give nothing, so the economy can't be farmed.
- Tasks are done **in order**, five per area, costing 1, 2, 2, 2 and 3 stars. That's ten per area,
  the same as the area's level count, so the garden can always be finished with the levels that
  ship. The loader refuses a `garden.json` whose tasks cost more stars than there are levels.
- Each task swaps a "storm" prop for a restored one in the area scene: crates turn into a flower
  path, a bare tree blooms, a boulder gives way to a fence.
- Home always shows **one big action** (Level N) and **one optional action** (the next task and
  its cost). The task button pulses when you can afford it.

## Characters

| | Role | Where they speak |
|---|---|---|
| **Poppy** (bunny) | the hopeful hero | the tip on level start, reactions in game, the win line, "Again! I can feel it." on a loss |
| **Hoot** (owl) | the worried sidekick | the prologue, home ("2 more tasks and the front gate is done"), the journey, garden tasks, task done, the loss ("Hoo... one crate!") |

In-game reactions come from the game state (`Client/Lines.cs`):
- When a rocket is made, Poppy says "Ooh, a rocket! Tap it!"
- When three or fewer goals are left, she says "Almost there!"
- With five or fewer moves left she says "Only N left and M moves...". She adds "Fire that rocket!"
  when one is on the board, and she switches to her worried frames and shivers.

The 50 level tips and win lines are in `tools/LevelLab/story.json`. Each area has its own small
story beat: the gate, the scarecrow, the frogs, the picnic and the giant sunflower.

The story is told in three places. A storybook **prologue** (the storm, Hoot's despair the morning
after, Poppy's promise that every win earns a star and every star fixes one thing) opens a brand
new garden, so the core loop is introduced as story. The **journey** screen shows each area's beat
along a path (`beat` in `garden.json`). And each bought task gets a **task done** moment: the piece
pops back into the scene, Poppy cheers and Hoot pretends he never worried (`done` in `garden.json`).

## Difficulty

The full method is in [level-design.md](level-design.md). In short:

- **Teach, then test.** Levels 1, 3, 11 and 21 are tutorials with the most spare moves.
- **Saw-tooth.** Inside each area, level 5 is hard and level 10 is the finale (the fewest spare
  moves), and the next level drops back down. This rhythm of tension and release is the standard
  pattern in modern match-3 games.
- **Measured, not guessed.** Every level is simulated 300 times. The bot wins about 92% of
  tutorials, 81% of normal levels, 67% of hard levels and 60% of finales.

## Research basis

Before the screens were designed, the leading games in the genre (Royal Match, Royal Kingdom) were
studied for their patterns:

| Pattern | How Bloom Blast uses it |
|---|---|
| one win = one star, stars buy area tasks | the garden meta loop above |
| the character shows the stakes | Poppy's worried state and lines, Hoot's commentary |
| fast retry, no popups on the way back in | Try again goes straight to the board |
| "close fail" framing on the lose screen | "So close!" plus the exact obstacles that were left |
| goals and moves at the top, big and bold | the pink moves badge and the goal panel |
| one new obstacle per chapter, taught alone | one idea per area, with tutorial levels |
| a saw-tooth difficulty curve | hard level 5 and finale level 10 in each area |

What was deliberately **not** taken: the royal and castle theme, character names, items, boosters,
lives, coins and ads. Bloom Blast's world, story, characters and art direction are its own, and its
art comes from CC0 packs.

## Not in this version

- A settings screen (sound on or off). The design has a gear button; the game doesn't have it yet.
- Boosters, lives and an in-game currency. With no coins there is nothing to buy, so the lose
  screen has no "+5 moves" offer.
- More obstacle types (for example ones that spread or move).
