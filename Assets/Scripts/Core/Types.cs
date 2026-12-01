using System;

namespace BlastPuzzle.Core
{
    public enum TileKind { Empty, Red, Green, Blue, Yellow, RocketH, RocketV, Crate, Stone }

    public static class TileKinds
    {
        public static bool IsCube(TileKind k) => k >= TileKind.Red && k <= TileKind.Yellow;
        public static bool IsRocket(TileKind k) => k == TileKind.RocketH || k == TileKind.RocketV;
        public static bool IsObstacle(TileKind k) => k == TileKind.Crate || k == TileKind.Stone;

        // Crates break from a blast next to them; stones only from a rocket.
        public static bool BreaksFromBlast(TileKind k) => k == TileKind.Crate;
    }

    /// <summary>Grid coordinate; (0,0) is the bottom-left cell.</summary>
    public readonly struct Cell : IEquatable<Cell>
    {
        public readonly int X;
        public readonly int Y;
        public Cell(int x, int y) { X = x; Y = y; }

        public bool Equals(Cell o) => X == o.X && Y == o.Y;
        public override bool Equals(object obj) => obj is Cell c && Equals(c);
        public override int GetHashCode() => (X * 397) ^ Y;
        public static bool operator ==(Cell a, Cell b) => a.Equals(b);
        public static bool operator !=(Cell a, Cell b) => !a.Equals(b);
        public override string ToString() => $"({X},{Y})";
    }

    public readonly struct Tile
    {
        public readonly TileKind Kind;
        public readonly int Hp;
        public Tile(TileKind kind, int hp = 1) { Kind = kind; Hp = hp; }
        public static readonly Tile Empty = new Tile(TileKind.Empty, 0);
        public bool IsEmpty => Kind == TileKind.Empty;
    }

    public readonly struct Fall : IEquatable<Fall>
    {
        public readonly Cell From;
        public readonly Cell To;
        public Fall(Cell from, Cell to) { From = from; To = to; }
        public bool Equals(Fall o) => From == o.From && To == o.To;
        public override bool Equals(object obj) => obj is Fall f && Equals(f);
        public override int GetHashCode() => From.GetHashCode() * 31 + To.GetHashCode();
        public override string ToString() => $"{From}->{To}";
    }

    public readonly struct Damage
    {
        public readonly Cell Cell;
        public readonly int HpLeft;
        public Damage(Cell cell, int hpLeft) { Cell = cell; HpLeft = hpLeft; }
    }

    public readonly struct Spawn
    {
        public readonly Cell Cell;
        public readonly TileKind Kind;
        public Spawn(Cell cell, TileKind kind) { Cell = cell; Kind = kind; }
    }

    /// <summary>Seam for everything random, so tests and replays are deterministic.</summary>
    public interface IRandom
    {
        TileKind NextCube();
        bool NextIsHorizontal();
    }

    public sealed class SystemRandom : IRandom
    {
        readonly Random _rng;
        public SystemRandom(int seed) { _rng = new Random(seed); }
        public TileKind NextCube() => TileKind.Red + _rng.Next(4);
        public bool NextIsHorizontal() => _rng.Next(2) == 0;
    }
}
