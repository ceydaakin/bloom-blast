using System;

namespace BlastPuzzle.Core
{
    /// <summary>
    /// The meta game: levels cleared, stars to spend and garden tasks done. The first win of a level
    /// earns one star; garden tasks are done in order and each costs stars (Royal Match's star loop,
    /// so every win visibly restores something). Immutable; saved as "cleared,stars,tasks".
    /// </summary>
    public sealed class Garden
    {
        public readonly int Cleared;
        public readonly int Stars;
        public readonly int TasksDone;

        public static readonly Garden New = new Garden(0, 0, 0);

        public Garden(int cleared, int stars, int tasksDone)
        {
            if (cleared < 0 || stars < 0 || tasksDone < 0) throw new ArgumentOutOfRangeException(nameof(cleared), "Progress cannot be negative.");
            Cleared = cleared;
            Stars = stars;
            TasksDone = tasksDone;
        }

        /// <summary>Records a win. Only the next new level earns a star; a replay changes nothing.</summary>
        public Garden Win(int levelIndex) =>
            levelIndex == Cleared ? new Garden(Cleared + 1, Stars + 1, TasksDone) : this;

        public bool CanAfford(int cost) => cost > 0 && Stars >= cost;

        public Garden DoTask(int cost)
        {
            if (!CanAfford(cost)) throw new InvalidOperationException($"A task costing {cost} needs {cost} stars, have {Stars}.");
            return new Garden(Cleared, Stars - cost, TasksDone + 1);
        }

        public string Save() => $"{Cleared},{Stars},{TasksDone}";

        /// <summary>Reads a saved garden; anything unreadable (first launch, an old save) starts fresh.</summary>
        public static Garden Load(string text)
        {
            var parts = (text ?? "").Split(',');
            if (parts.Length != 3) return New;
            if (!int.TryParse(parts[0], out var cleared) || !int.TryParse(parts[1], out var stars) ||
                !int.TryParse(parts[2], out var tasks) || cleared < 0 || stars < 0 || tasks < 0)
                return New;
            return new Garden(cleared, stars, tasks);
        }
    }
}
