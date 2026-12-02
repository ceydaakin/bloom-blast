using System.Linq;
using BlastPuzzle.Core;
using NUnit.Framework;

namespace BlastPuzzle.Tests
{
    // Boards are written top row first, the way they look on screen.
    // r g b y = cubes, H V = rockets, c = crate, s = stone.
    public class BoardTests
    {
        static Board B(params string[] rows) => BoardText.Parse(rows);

        [Test]
        public void Tapping_a_lone_cube_is_not_a_move()
        {
            var board = B("rg",
                          "gr");
            var result = board.Tap(new Cell(0, 0), new FixedRandom());
            Assert.IsFalse(result.Valid);
            Assert.AreSame(board, result.Next);
        }

        [Test]
        public void Tapping_a_pair_clears_it_and_refills_from_the_top()
        {
            var board = B("gb",
                          "rr");
            var result = board.Tap(new Cell(0, 0), new FixedRandom(TileKind.Yellow));
            Assert.IsTrue(result.Valid);
            CollectionAssert.AreEquivalent(new[] { new Cell(0, 0), new Cell(1, 0) }, result.Cleared);
            Assert.AreEqual(new[] { "yy", "gb" }, BoardText.Format(result.Next));
        }

        [Test]
        public void Group_search_follows_edges_not_diagonals()
        {
            var board = B("rgr",
                          "rgg",
                          "grr");
            var group = board.GroupAt(new Cell(1, 0));
            CollectionAssert.AreEquivalent(new[] { new Cell(1, 0), new Cell(2, 0) }, group);
        }

        [Test]
        public void Group_of_four_leaves_a_rocket_where_the_player_tapped()
        {
            var board = B("bg",
                          "rr",
                          "rr");
            var result = board.Tap(new Cell(1, 0), new FixedRandom(TileKind.Yellow) { Horizontal = false });
            Assert.AreEqual(new Cell(1, 0), result.RocketSpawned);
            Assert.AreEqual(TileKind.RocketV, result.Next.At(new Cell(1, 0)).Kind);
        }

        [Test]
        public void New_rocket_falls_into_the_cleared_cell_below_it()
        {
            // Tapping the top of the red block makes the rocket there; the cell under it was cleared,
            // so the rocket falls. The view reads the rocket's kind where it lands (BoardView.Play).
            var board = B("bg",
                          "rr",
                          "rr");
            var result = board.Tap(new Cell(1, 1), new FixedRandom(TileKind.Yellow) { Horizontal = false });
            Assert.AreEqual(new Cell(1, 1), result.RocketSpawned);
            CollectionAssert.Contains(result.Falls, new Fall(new Cell(1, 1), new Cell(1, 0)));
            Assert.AreEqual(TileKind.RocketV, result.Next.At(new Cell(1, 0)).Kind);
        }

        [Test]
        public void Horizontal_rocket_clears_its_row_and_damages_obstacles_in_it()
        {
            var board = B("gbg",
                          "rHc");
            var result = board.Tap(new Cell(1, 0), new FixedRandom(TileKind.Yellow));
            Assert.IsTrue(result.Valid);
            CollectionAssert.Contains(result.Cleared, new Cell(0, 0));
            CollectionAssert.Contains(result.Cleared, new Cell(1, 0));
            Assert.AreEqual(1, result.Damaged.Count(d => d.Cell == new Cell(2, 0) && d.HpLeft == 0));
        }

        [Test]
        public void Rocket_hit_by_a_rocket_fires_too()
        {
            var board = B("gbg",
                          "HrV",
                          "gbr");
            var result = board.Tap(new Cell(0, 1), new FixedRandom(TileKind.Yellow));
            // H clears the middle row, which reaches V; V then clears its own column.
            CollectionAssert.Contains(result.Cleared, new Cell(2, 2));
            CollectionAssert.Contains(result.Cleared, new Cell(2, 0));
            CollectionAssert.DoesNotContain(result.Cleared, new Cell(0, 2));
        }

        [Test]
        public void Blast_damages_adjacent_crates_but_not_stones()
        {
            var board = B("cs",
                          "rr");
            var result = board.Tap(new Cell(0, 0), new FixedRandom(TileKind.Yellow));
            Assert.AreEqual(1, result.Damaged.Count);
            Assert.AreEqual(new Cell(0, 1), result.Damaged[0].Cell);
            Assert.AreEqual(TileKind.Stone, result.Next.At(new Cell(1, 0)).Kind);
        }

        [Test]
        public void Rocket_breaks_stones()
        {
            var board = B("gg",
                          "Hs");
            var result = board.Tap(new Cell(0, 0), new FixedRandom(TileKind.Yellow));
            Assert.AreEqual(0, result.Next.ObstacleCount);
        }

        [Test]
        public void Tiles_fall_into_cleared_cells_before_refill()
        {
            var board = B("c",
                          "g",
                          "r",
                          "r");
            var result = board.Tap(new Cell(0, 0), new FixedRandom(TileKind.Blue));
            Assert.AreEqual(new[] { "b", "b", "c", "g" }, BoardText.Format(result.Next));
            CollectionAssert.Contains(result.Falls, new Fall(new Cell(0, 2), new Cell(0, 0)));
        }

        [Test]
        public void Tapping_an_obstacle_is_not_a_move()
        {
            var board = B("c", "s");
            Assert.IsFalse(board.Tap(new Cell(0, 0), new FixedRandom()).Valid);
            Assert.IsFalse(board.Tap(new Cell(0, 1), new FixedRandom()).Valid);
        }

        [Test]
        public void Tap_does_not_change_the_original_board()
        {
            var board = B("rr");
            board.Tap(new Cell(0, 0), new FixedRandom(TileKind.Blue));
            Assert.AreEqual(new[] { "rr" }, BoardText.Format(board));
        }
    }
}
