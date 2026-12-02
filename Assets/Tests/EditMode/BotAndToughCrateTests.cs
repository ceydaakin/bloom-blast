using BlastPuzzle.Core;
using NUnit.Framework;

namespace BlastPuzzle.Tests
{
    public class BotAndToughCrateTests
    {
        [Test]
        public void Tough_crate_takes_two_hits()
        {
            var board = BoardText.Parse("C.",
                                        "rr");
            var once = board.Tap(new Cell(0, 0), new FixedRandom(TileKind.Green)).Next;
            Assert.AreEqual(TileKind.Crate, FindKind(once, TileKind.Crate));
            Assert.AreEqual(1, once.ObstacleCount);
        }

        [Test]
        public void Tough_crate_round_trips_through_text()
        {
            Assert.AreEqual(new[] { "Cc" }, BoardText.Format(BoardText.Parse("Cc")));
        }

        [Test]
        public void Bot_prefers_a_rocket()
        {
            var board = BoardText.Parse("rrrg",
                                        "bbbH");
            Assert.IsTrue(GreedyBot.TryPickMove(board, out var move));
            Assert.AreEqual(new Cell(3, 0), move);
        }

        [Test]
        public void Bot_prefers_the_group_that_breaks_crates()
        {
            // Blue pair touches the crate; the bigger red group does not.
            var board = BoardText.Parse("rrrg",
                                        "gbbc");
            Assert.IsTrue(GreedyBot.TryPickMove(board, out var move));
            Assert.AreEqual(TileKind.Blue, board.At(move).Kind);
        }

        [Test]
        public void Bot_builds_a_rocket_while_boulders_remain()
        {
            // The blue pair breaks two crates, but only a rocket can reach the boulder: take the red four.
            var board = BoardText.Parse("rrrrg",
                                        "gyygy",
                                        "cbbcs");
            Assert.IsTrue(GreedyBot.TryPickMove(board, out var move));
            Assert.AreEqual(TileKind.Red, board.At(move).Kind);
        }

        [Test]
        public void Bot_fires_the_rocket_lined_up_with_a_boulder()
        {
            // The vertical rocket shares a column with the boulder; the horizontal one, scanned first, does not.
            var board = BoardText.Parse("gbVr",
                                        "Hgrb",
                                        "rgsb");
            Assert.IsTrue(GreedyBot.TryPickMove(board, out var move));
            Assert.AreEqual(new Cell(2, 2), move);
        }

        [Test]
        public void Bot_reports_no_move_on_a_stuck_board()
        {
            Assert.IsFalse(GreedyBot.TryPickMove(BoardText.Parse("rg", "gc"), out _));
        }

        static TileKind FindKind(Board b, TileKind kind)
        {
            for (var y = 0; y < b.Height; y++)
                for (var x = 0; x < b.Width; x++)
                    if (b.At(new Cell(x, y)).Kind == kind) return kind;
            return TileKind.Empty;
        }
    }
}
