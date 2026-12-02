using System;
using System.Collections.Generic;

namespace BlastPuzzle.Core
{
    /// <summary>
    /// One character per tile, rows listed top first (as on screen). Used by level JSON and tests.
    /// r g b y = cubes, H V = rockets, c = crate, C = tough crate (2 hits), s = stone, . = empty,
    /// ? = random cube (levels only).
    /// </summary>
    public static class BoardText
    {
        static readonly Dictionary<char, TileKind> Kinds = new Dictionary<char, TileKind>
        {
            ['r'] = TileKind.Red, ['g'] = TileKind.Green, ['b'] = TileKind.Blue, ['y'] = TileKind.Yellow,
            ['H'] = TileKind.RocketH, ['V'] = TileKind.RocketV,
            ['c'] = TileKind.Crate, ['s'] = TileKind.Stone, ['.'] = TileKind.Empty,
        };

        const char ToughCrate = 'C';

        public static Board Parse(params string[] rows) => Parse(rows, null);

        public static Board Parse(string[] rows, IRandom rng)
        {
            if (rows == null || rows.Length == 0) throw new ArgumentException("Board needs at least one row.");
            var width = rows[0].Length;
            var height = rows.Length;
            var tiles = new Tile[width * height];
            for (var r = 0; r < height; r++)
            {
                if (rows[r].Length != width)
                    throw new ArgumentException($"Row {r} has {rows[r].Length} tiles, expected {width}.");
                var y = height - 1 - r;
                for (var x = 0; x < width; x++)
                {
                    var symbol = rows[r][x];
                    if (symbol == '?')
                    {
                        if (rng == null) throw new ArgumentException("'?' needs a random source.");
                        tiles[y * width + x] = new Tile(rng.NextCube());
                        continue;
                    }
                    if (symbol == ToughCrate)
                    {
                        tiles[y * width + x] = new Tile(TileKind.Crate, 2);
                        continue;
                    }
                    if (!Kinds.TryGetValue(symbol, out var kind))
                        throw new ArgumentException($"Unknown tile '{rows[r][x]}' at row {r}, column {x}.");
                    tiles[y * width + x] = kind == TileKind.Empty ? Tile.Empty : new Tile(kind);
                }
            }
            return new Board(width, height, tiles);
        }

        public static string[] Format(Board board)
        {
            var rows = new string[board.Height];
            for (var r = 0; r < board.Height; r++)
            {
                var chars = new char[board.Width];
                for (var x = 0; x < board.Width; x++)
                {
                    var tile = board.At(new Cell(x, board.Height - 1 - r));
                    chars[x] = tile.Kind == TileKind.Crate && tile.Hp > 1 ? ToughCrate : Symbol(tile.Kind);
                }
                rows[r] = new string(chars);
            }
            return rows;
        }

        static char Symbol(TileKind kind)
        {
            foreach (var pair in Kinds) if (pair.Value == kind) return pair.Key;
            throw new ArgumentOutOfRangeException(nameof(kind), kind, null);
        }
    }
}
