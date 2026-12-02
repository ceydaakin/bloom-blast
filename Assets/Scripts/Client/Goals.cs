using System.Collections.Generic;
using BlastPuzzle.Core;

namespace BlastPuzzle.Client
{
    /// <summary>What is left to clear on a board: crates (tough ones too) and boulders.</summary>
    public readonly struct Goals
    {
        public enum Kind { Crate, Stone }

        public readonly int Crates;
        public readonly int Stones;
        readonly bool _hadCrates;
        readonly bool _hadStones;

        Goals(int crates, int stones, bool hadCrates, bool hadStones)
        {
            Crates = crates;
            Stones = stones;
            _hadCrates = hadCrates;
            _hadStones = hadStones;
        }

        public int Total => Crates + Stones;

        /// <summary>Counts a level's opening board; the kinds it has stay on the goal panel to the end.</summary>
        public static Goals Start(Board board)
        {
            Count(board, out var crates, out var stones);
            return new Goals(crates, stones, crates > 0, stones > 0);
        }

        /// <summary>The same goal kinds, recounted on a later board.</summary>
        public Goals Recount(Board board)
        {
            Count(board, out var crates, out var stones);
            return new Goals(crates, stones, _hadCrates, _hadStones);
        }

        public List<(Kind kind, int count)> Kinds()
        {
            var list = new List<(Kind, int)>();
            if (_hadCrates) list.Add((Kind.Crate, Crates));
            if (_hadStones) list.Add((Kind.Stone, Stones));
            return list;
        }

        static void Count(Board b, out int crates, out int stones)
        {
            crates = stones = 0;
            for (var y = 0; y < b.Height; y++)
                for (var x = 0; x < b.Width; x++)
                {
                    var kind = b.At(new Cell(x, y)).Kind;
                    if (kind == TileKind.Crate) crates++;
                    else if (kind == TileKind.Stone) stones++;
                }
        }
    }
}
