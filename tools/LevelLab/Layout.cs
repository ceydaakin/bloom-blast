using System;
using System.Collections.Generic;

namespace BlastPuzzle.LevelLab
{
    /// <summary>
    /// Turns a LevelSpec into BoardText rows. Obstacles sit in the lower part of the board and are mirrored
    /// left to right (symmetric layouts read as designed, not random); stones go lowest, so the player
    /// has to bring rockets down to them.
    /// </summary>
    public static class Layout
    {
        const double ObstacleZone = 0.65;   // obstacles only in the bottom 65% of rows

        public static string[] Build(LevelSpec spec, Random rnd)
        {
            var grid = new char[spec.Height, spec.Width];   // [row from bottom, column]
            for (var y = 0; y < spec.Height; y++)
                for (var x = 0; x < spec.Width; x++)
                    grid[y, x] = '?';

            var zoneTop = Math.Max(2, (int)(spec.Height * ObstacleZone));
            Place(grid, spec.Stones, 's', 0, Math.Max(1, zoneTop / 2), rnd);
            Place(grid, spec.ToughCrates, 'C', 0, zoneTop, rnd);
            Place(grid, spec.Crates, 'c', 0, zoneTop, rnd);
            PlaceRockets(grid, spec.Rockets, zoneTop, rnd);

            var rows = new string[spec.Height];
            for (var r = 0; r < spec.Height; r++)
            {
                var y = spec.Height - 1 - r;
                var chars = new char[spec.Width];
                for (var x = 0; x < spec.Width; x++) chars[x] = grid[y, x];
                rows[r] = new string(chars);
            }
            return rows;
        }

        // Places `count` tiles as mirrored pairs (plus the centre column on odd widths) in rows [yMin, yMax).
        static void Place(char[,] grid, int count, char tile, int yMin, int yMax, Random rnd)
        {
            var width = grid.GetLength(1);
            var free = new List<(int y, int x)>();
            for (var y = yMin; y < yMax; y++)
                for (var x = 0; x <= (width - 1) / 2; x++)
                    if (grid[y, x] == '?') free.Add((y, x));
            Shuffle(free, rnd);

            var placed = 0;
            foreach (var (y, x) in free)
            {
                if (placed >= count) break;
                var mirror = width - 1 - x;
                var cost = mirror == x ? 1 : 2;
                if (placed + cost > count && cost == 2 && count - placed == 1) continue;   // look for a centre cell
                grid[y, x] = tile;
                grid[y, mirror] = tile;
                placed += cost;
            }
        }

        // Teaching rockets stand upright in a boulder's column (or a crate's, on a board without
        // boulders), so the first tap shows what a rocket does.
        static void PlaceRockets(char[,] grid, int count, int zoneTop, Random rnd)
        {
            var height = grid.GetLength(0);
            var width = grid.GetLength(1);
            var stoneColumns = ColumnsWith(grid, 's');
            if (stoneColumns.Count == 0) stoneColumns = ColumnsWith(grid, 'c');

            for (var i = 0; i < count; i++)
            {
                for (var tries = 0; tries < 100; tries++)
                {
                    var y = rnd.Next(zoneTop, height);
                    var aimed = stoneColumns.Count > 0;
                    var x = aimed ? stoneColumns[i % stoneColumns.Count] : rnd.Next(width);
                    if (grid[y, x] != '?') continue;
                    grid[y, x] = aimed || i % 2 == 1 ? 'V' : 'H';
                    break;
                }
            }
        }

        static List<int> ColumnsWith(char[,] grid, char tile)
        {
            var columns = new List<int>();
            for (var x = 0; x < grid.GetLength(1); x++)
                for (var y = 0; y < grid.GetLength(0); y++)
                    if (grid[y, x] == tile) { columns.Add(x); break; }
            return columns;
        }

        static void Shuffle<T>(IList<T> list, Random rnd)
        {
            for (var i = list.Count - 1; i > 0; i--)
            {
                var j = rnd.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
