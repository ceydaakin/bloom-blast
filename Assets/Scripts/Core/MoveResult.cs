using System.Collections.Generic;

namespace BlastPuzzle.Core
{
    /// <summary>
    /// Everything one tap changed, in the order the view should animate it:
    /// clear and damage, then the rocket appears, then falls, then refills.
    /// </summary>
    public sealed class MoveResult
    {
        public readonly bool Valid;
        public readonly Board Next;
        public readonly IReadOnlyList<Cell> Cleared;
        public readonly IReadOnlyList<Damage> Damaged;
        public readonly Cell? RocketSpawned;
        public readonly IReadOnlyList<Fall> Falls;
        public readonly IReadOnlyList<Spawn> Spawned;

        static readonly Cell[] NoCells = new Cell[0];

        public MoveResult(Board next, IReadOnlyList<Cell> cleared, IReadOnlyList<Damage> damaged,
            Cell? rocketSpawned, IReadOnlyList<Fall> falls, IReadOnlyList<Spawn> spawned)
        {
            Valid = true;
            Next = next;
            Cleared = cleared;
            Damaged = damaged;
            RocketSpawned = rocketSpawned;
            Falls = falls;
            Spawned = spawned;
        }

        MoveResult(Board unchanged)
        {
            Valid = false;
            Next = unchanged;
            Cleared = NoCells;
            Damaged = new Damage[0];
            Falls = new Fall[0];
            Spawned = new Spawn[0];
        }

        public static MoveResult Invalid(Board board) => new MoveResult(board);
    }
}
