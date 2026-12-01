using System.Collections.Generic;
using BlastPuzzle.Core;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// Demo bot for `-autoplay`: fires a rocket if there is one, else taps the group that breaks the most
    /// crates (bigger groups win ties, since four or more make a rocket).
    /// </summary>
    public static class AutoPlayer
    {
        const int RocketScore = 1000;
        const int CrateWeight = 10;

        public static bool TryPickMove(Board board, out Cell best)
        {
            best = default;
            var bestScore = 0;
            var scored = new HashSet<Cell>();
            for (var y = 0; y < board.Height; y++)
                for (var x = 0; x < board.Width; x++)
                {
                    var c = new Cell(x, y);
                    var kind = board.At(c).Kind;
                    int score;
                    if (TileKinds.IsRocket(kind)) score = RocketScore;
                    else if (TileKinds.IsCube(kind) && !scored.Contains(c)) score = Score(board, c, scored);
                    else continue;
                    if (score <= bestScore) continue;
                    bestScore = score;
                    best = c;
                }
            return bestScore > 0;
        }

        static int Score(Board board, Cell start, HashSet<Cell> scored)
        {
            var group = board.GroupAt(start);
            foreach (var c in group) scored.Add(c);
            if (group.Count < Board.MinGroup) return 0;
            var crates = new HashSet<Cell>();
            foreach (var c in group)
                foreach (var n in new[] { new Cell(c.X + 1, c.Y), new Cell(c.X - 1, c.Y), new Cell(c.X, c.Y + 1), new Cell(c.X, c.Y - 1) })
                    if (board.Contains(n) && board.At(n).Kind == TileKind.Crate) crates.Add(n);
            return crates.Count * CrateWeight + group.Count;
        }
    }
}
