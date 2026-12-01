using BlastPuzzle.Core;
using NUnit.Framework;

namespace BlastPuzzle.Tests
{
    public class GameTests
    {
        [Test]
        public void Valid_move_spends_one_move_invalid_move_spends_none()
        {
            var game = new Game(BoardText.Parse("rg", "rc"), moves: 5);
            var invalid = game.Tap(new Cell(1, 1), new FixedRandom(TileKind.Yellow));
            Assert.AreEqual(5, invalid.Game.MovesLeft);
            var valid = game.Tap(new Cell(0, 0), new FixedRandom(TileKind.Yellow));
            Assert.AreEqual(4, valid.Game.MovesLeft);
        }

        [Test]
        public void Clearing_the_last_obstacle_wins()
        {
            var game = new Game(BoardText.Parse("c", "r", "r"), moves: 1);
            var after = game.Tap(new Cell(0, 0), new FixedRandom(TileKind.Yellow)).Game;
            Assert.AreEqual(GameStatus.Won, after.Status);
        }

        [Test]
        public void Running_out_of_moves_with_obstacles_left_loses()
        {
            var game = new Game(BoardText.Parse("s", "r", "r"), moves: 1);
            var after = game.Tap(new Cell(0, 0), new FixedRandom(TileKind.Yellow)).Game;
            Assert.AreEqual(GameStatus.Lost, after.Status);
        }

        [Test]
        public void Finished_game_ignores_taps()
        {
            var game = new Game(BoardText.Parse("s", "r", "r"), moves: 1);
            var lost = game.Tap(new Cell(0, 0), new FixedRandom(TileKind.Yellow)).Game;
            Assert.IsFalse(lost.Tap(new Cell(0, 0), new FixedRandom(TileKind.Yellow)).Move.Valid);
        }
    }
}

namespace BlastPuzzle.Tests
{
    public class DeadlockAndLevelTests
    {
        [Test]
        public void Question_mark_in_a_level_becomes_a_random_cube()
        {
            var board = BoardText.Parse(new[] { "?c" }, new FixedRandom(TileKind.Blue));
            Assert.AreEqual(new[] { "bc" }, BoardText.Format(board));
        }

        [Test]
        public void Question_mark_without_a_random_source_is_rejected()
        {
            Assert.Throws<System.ArgumentException>(() => BoardText.Parse("?c"));
        }

        [Test]
        public void Board_without_a_pair_or_rocket_has_no_move()
        {
            Assert.IsFalse(BoardText.Parse("rg", "gc").HasMove);
            Assert.IsTrue(BoardText.Parse("rg", "rc").HasMove);
            Assert.IsTrue(BoardText.Parse("rg", "Hc").HasMove);
        }

        [Test]
        public void Stuck_board_rerolls_its_cubes_and_keeps_obstacles()
        {
            var stuck = BoardText.Parse("rg", "gc");
            var rerolled = stuck.RerollCubes(new FixedRandom(TileKind.Yellow));
            Assert.AreEqual(new[] { "yy", "yc" }, BoardText.Format(rerolled));
        }

        [Test]
        public void Game_rerolls_when_a_move_leaves_no_moves()
        {
            // Clearing the red pair breaks the crate; the refill b, g, r leaves "grs / bgs":
            // no pair, no rocket, stones still there. The game must reroll into a playable board.
            var game = new Game(BoardText.Parse("rcs",
                                                "rgs"), moves: 5);
            var rng = new FixedRandom(TileKind.Blue, TileKind.Green, TileKind.Red);
            var after = game.Tap(new Cell(0, 0), rng).Game;
            Assert.AreEqual(GameStatus.Playing, after.Status);
            Assert.IsTrue(after.Board.HasMove);
            Assert.AreEqual(2, after.Board.ObstacleCount);
        }
    }
}
