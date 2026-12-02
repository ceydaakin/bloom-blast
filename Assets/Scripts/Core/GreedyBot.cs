using System.Collections.Generic;

namespace BlastPuzzle.Core
{
    /// <summary>
    /// Greedy player: fires a rocket if there is one, else taps the group that hits the most crates
    /// (bigger groups win ties, since four or more make a rocket). While boulders remain it builds
    /// rockets first and lines them up with the boulders, as a player does once they learn that only
    /// rockets crack boulders. Drives `-autoplay` and the LevelLab simulator that tunes each level.
    /// </summary>
    public static class GreedyBot
    {
        const int RocketScore = 1000;
        const int CrateWeight = 10;
        const int RocketBuildBonus = 100;   // beats any crate count a single group can touch
        const int AimWeight = 20;           // per boulder in the rocket's row or column

        public static bool TryPickMove(Board board, out Cell best)
        {
            best = default;
            var bestScore = 0;
            var scored = new HashSet<Cell>();
            var stones = Stones(board);
            for (var y = 0; y < board.Height; y++)
                for (var x = 0; x < board.Width; x++)
                {
                    var c = new Cell(x, y);
                    var kind = board.At(c).Kind;
                    int score;
                    var tap = c;
                    if (kind == TileKind.RocketH) score = RocketScore + AimWeight * InRow(stones, c);
                    else if (kind == TileKind.RocketV) score = RocketScore + AimWeight * InColumn(stones, c);
                    else if (TileKinds.IsCube(kind) && !scored.Contains(c)) score = Score(board, c, scored, stones, out tap);
                    else continue;
                    if (score <= bestScore) continue;
                    bestScore = score;
                    best = tap;
                }
            return bestScore > 0;
        }

        static List<Cell> Stones(Board board)
        {
            var stones = new List<Cell>();
            for (var y = 0; y < board.Height; y++)
                for (var x = 0; x < board.Width; x++)
                    if (board.At(new Cell(x, y)).Kind == TileKind.Stone) stones.Add(new Cell(x, y));
            return stones;
        }

        static int InRow(List<Cell> stones, Cell c) => stones.FindAll(s => s.Y == c.Y).Count;
        static int InColumn(List<Cell> stones, Cell c) => stones.FindAll(s => s.X == c.X).Count;

        // Scores a group and picks the cell to tap: the rocket appears where the player taps, so aim it.
        static int Score(Board board, Cell start, HashSet<Cell> scored, List<Cell> stones, out Cell tap)
        {
            tap = start;
            var group = board.GroupAt(start);
            foreach (var c in group) scored.Add(c);
            if (group.Count < Board.MinGroup) return 0;
            var crates = new HashSet<Cell>();
            foreach (var c in group)
                foreach (var n in new[] { new Cell(c.X + 1, c.Y), new Cell(c.X - 1, c.Y), new Cell(c.X, c.Y + 1), new Cell(c.X, c.Y - 1) })
                    if (board.Contains(n) && board.At(n).Kind == TileKind.Crate) crates.Add(n);

            var rocketBonus = 0;
            if (stones.Count > 0 && group.Count >= Board.RocketGroup)
            {
                var bestAim = -1;
                foreach (var c in group)
                {
                    var aim = InRow(stones, c) + InColumn(stones, c);
                    if (aim <= bestAim) continue;
                    bestAim = aim;
                    tap = c;
                }
                rocketBonus = RocketBuildBonus + AimWeight * bestAim;
            }
            return rocketBonus + crates.Count * CrateWeight + group.Count;
        }
    }
}
