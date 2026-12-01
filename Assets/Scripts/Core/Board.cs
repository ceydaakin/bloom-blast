using System.Collections.Generic;

namespace BlastPuzzle.Core
{
    /// <summary>
    /// Immutable game board. Tap returns a new board plus the list of changes, so the view can
    /// animate them and the logic can be unit-tested without Unity.
    /// </summary>
    public sealed class Board
    {
        public const int MinGroup = 2;
        public const int RocketGroup = 4;

        public readonly int Width;
        public readonly int Height;
        readonly Tile[] _tiles;

        public Board(int width, int height, Tile[] tiles)
        {
            Width = width;
            Height = height;
            _tiles = (Tile[])tiles.Clone();
        }

        public Tile At(Cell c) => _tiles[c.Y * Width + c.X];
        public bool Contains(Cell c) => c.X >= 0 && c.Y >= 0 && c.X < Width && c.Y < Height;

        public int ObstacleCount
        {
            get
            {
                var n = 0;
                foreach (var t in _tiles) if (TileKinds.IsObstacle(t.Kind)) n++;
                return n;
            }
        }

        /// <summary>True when some tap is valid: a rocket, or two touching cubes of one colour.</summary>
        public bool HasMove
        {
            get
            {
                for (var y = 0; y < Height; y++)
                    for (var x = 0; x < Width; x++)
                    {
                        var c = new Cell(x, y);
                        var k = At(c).Kind;
                        if (TileKinds.IsRocket(k)) return true;
                        if (!TileKinds.IsCube(k)) continue;
                        foreach (var n in Neighbours(c)) if (At(n).Kind == k) return true;
                    }
                return false;
            }
        }

        /// <summary>New colours for every cube; rockets and obstacles stay where they are.</summary>
        public Board RerollCubes(IRandom rng)
        {
            var tiles = (Tile[])_tiles.Clone();
            for (var i = 0; i < tiles.Length; i++)
                if (TileKinds.IsCube(tiles[i].Kind)) tiles[i] = new Tile(rng.NextCube());
            return new Board(Width, Height, tiles);
        }

        /// <summary>Paints one cube the colour of a touching cube, so the board has a move. Unchanged if impossible.</summary>
        public Board ForcePair()
        {
            for (var i = 0; i < _tiles.Length; i++)
            {
                if (!TileKinds.IsCube(_tiles[i].Kind)) continue;
                foreach (var n in Neighbours(new Cell(i % Width, i / Width)))
                {
                    if (!TileKinds.IsCube(At(n).Kind)) continue;
                    var tiles = (Tile[])_tiles.Clone();
                    tiles[Index(n)] = _tiles[i];
                    return new Board(Width, Height, tiles);
                }
            }
            return this;
        }

        /// <summary>Same-colour cubes connected through edges (flood fill). Empty for non-cubes.</summary>
        public List<Cell> GroupAt(Cell start)
        {
            var group = new List<Cell>();
            var kind = At(start).Kind;
            if (!TileKinds.IsCube(kind)) return group;

            var seen = new HashSet<Cell> { start };
            var queue = new Queue<Cell>();
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                var c = queue.Dequeue();
                group.Add(c);
                foreach (var n in Neighbours(c))
                    if (At(n).Kind == kind && seen.Add(n)) queue.Enqueue(n);
            }
            return group;
        }

        public MoveResult Tap(Cell cell, IRandom rng)
        {
            if (!Contains(cell)) return MoveResult.Invalid(this);
            var kind = At(cell).Kind;

            var cleared = new List<Cell>();
            var hits = new List<Cell>();
            Cell? rocket = null;

            if (TileKinds.IsCube(kind))
            {
                var group = GroupAt(cell);
                if (group.Count < MinGroup) return MoveResult.Invalid(this);
                cleared.AddRange(group);
                hits.AddRange(BlastNeighbours(group));
                if (group.Count >= RocketGroup) rocket = cell;
            }
            else if (TileKinds.IsRocket(kind))
            {
                FireRockets(cell, cleared, hits);
            }
            else
            {
                return MoveResult.Invalid(this);
            }

            var tiles = (Tile[])_tiles.Clone();
            foreach (var c in cleared) tiles[Index(c)] = Tile.Empty;

            var damaged = new List<Damage>();
            foreach (var c in hits)
            {
                var t = tiles[Index(c)];
                var hp = t.Hp - 1;
                tiles[Index(c)] = hp > 0 ? new Tile(t.Kind, hp) : Tile.Empty;
                damaged.Add(new Damage(c, hp));
            }

            if (rocket.HasValue)
                tiles[Index(rocket.Value)] = new Tile(rng.NextIsHorizontal() ? TileKind.RocketH : TileKind.RocketV);

            var falls = ApplyGravity(tiles);
            var spawned = Refill(tiles, rng);
            return new MoveResult(new Board(Width, Height, tiles), cleared, damaged, rocket, falls, spawned);
        }

        // Crates touching the group take one hit each, however many group cells touch them.
        List<Cell> BlastNeighbours(List<Cell> group)
        {
            var hit = new HashSet<Cell>();
            var result = new List<Cell>();
            foreach (var c in group)
                foreach (var n in Neighbours(c))
                    if (TileKinds.BreaksFromBlast(At(n).Kind) && hit.Add(n)) result.Add(n);
            return result;
        }

        // A rocket clears its whole row or column. Rockets in that line fire as well (chain).
        void FireRockets(Cell start, List<Cell> cleared, List<Cell> hits)
        {
            var clearedSet = new HashSet<Cell>();
            var hitSet = new HashSet<Cell>();
            var queue = new Queue<Cell>();
            queue.Enqueue(start);
            clearedSet.Add(start);
            cleared.Add(start);

            while (queue.Count > 0)
            {
                var r = queue.Dequeue();
                foreach (var c in Line(r, At(r).Kind == TileKind.RocketH))
                {
                    var k = At(c).Kind;
                    if (TileKinds.IsObstacle(k))
                    {
                        if (hitSet.Add(c)) hits.Add(c);
                    }
                    else if (!TileKinds.IsCube(k) && !TileKinds.IsRocket(k))
                    {
                        continue;
                    }
                    else if (clearedSet.Add(c))
                    {
                        cleared.Add(c);
                        if (TileKinds.IsRocket(k)) queue.Enqueue(c);
                    }
                }
            }
        }

        IEnumerable<Cell> Line(Cell from, bool horizontal)
        {
            if (horizontal) for (var x = 0; x < Width; x++) yield return new Cell(x, from.Y);
            else for (var y = 0; y < Height; y++) yield return new Cell(from.X, y);
        }

        List<Fall> ApplyGravity(Tile[] tiles)
        {
            var falls = new List<Fall>();
            for (var x = 0; x < Width; x++)
            {
                var write = 0;
                for (var y = 0; y < Height; y++)
                {
                    var t = tiles[y * Width + x];
                    if (t.IsEmpty) continue;
                    if (y != write)
                    {
                        tiles[write * Width + x] = t;
                        tiles[y * Width + x] = Tile.Empty;
                        falls.Add(new Fall(new Cell(x, y), new Cell(x, write)));
                    }
                    write++;
                }
            }
            return falls;
        }

        List<Spawn> Refill(Tile[] tiles, IRandom rng)
        {
            var spawned = new List<Spawn>();
            for (var x = 0; x < Width; x++)
                for (var y = 0; y < Height; y++)
                {
                    if (!tiles[y * Width + x].IsEmpty) continue;
                    var kind = rng.NextCube();
                    tiles[y * Width + x] = new Tile(kind);
                    spawned.Add(new Spawn(new Cell(x, y), kind));
                }
            return spawned;
        }

        IEnumerable<Cell> Neighbours(Cell c)
        {
            var n = new[] { new Cell(c.X + 1, c.Y), new Cell(c.X - 1, c.Y), new Cell(c.X, c.Y + 1), new Cell(c.X, c.Y - 1) };
            foreach (var x in n) if (Contains(x)) yield return x;
        }

        int Index(Cell c) => c.Y * Width + c.X;
    }
}
