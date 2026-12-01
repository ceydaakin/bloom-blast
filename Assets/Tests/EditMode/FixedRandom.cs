using BlastPuzzle.Core;

namespace BlastPuzzle.Tests
{
    // Deterministic seam for refill colour and rocket direction: returns the given cubes in a loop.
    public sealed class FixedRandom : IRandom
    {
        readonly TileKind[] _cubes;
        int _next;
        public bool Horizontal { get; set; } = true;

        public FixedRandom(params TileKind[] cubes)
        {
            _cubes = cubes.Length > 0 ? cubes : new[] { TileKind.Red };
        }

        public TileKind NextCube() => _cubes[_next++ % _cubes.Length];
        public bool NextIsHorizontal() => Horizontal;
    }
}
