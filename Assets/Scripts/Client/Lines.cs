using BlastPuzzle.Core;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// What Poppy and Hoot say outside the level scripts. Poppy is brave, Hoot worries: the character
    /// carries the stakes (few moves left, a task within reach) instead of a number on its own.
    /// </summary>
    public static class Lines
    {
        public static string HootAtHome(GardenBook book, Garden garden, int levelCount)
        {
            var next = book.Task(garden.TasksDone);
            if (next == null) return "Hoo! The whole garden is in bloom. I never doubted you. Well, maybe once.";
            if (garden.CanAfford(next.cost)) return $"Hoo! We have {Stars(garden.Stars)}. Let's {Lower(next.name)}!";
            if (garden.Cleared >= levelCount) return "Hoo... we're out of levels and stars. How did that happen?";
            var (a, i) = book.Locate(garden.TasksDone);
            var area = book.areas[a];
            var left = area.tasks.Length - i;
            var then = string.IsNullOrEmpty(area.next) ? "" : $" Then {area.next}!";
            return left == 1
                ? $"One more task and the {area.name.ToLowerInvariant()} is done.{then}"
                : $"{left} more tasks and the {area.name.ToLowerInvariant()} is done.{then}";
        }

        /// <summary>Hoot right after a task: proud of the area when it is finished, otherwise pretending he never worried.</summary>
        public static string HootAfterTask(GardenBook book, Garden garden, int area)
        {
            if (garden.TasksDone >= book.TaskCount) return "Hoo! The whole garden is in bloom. I never doubted you. Well, maybe once.";
            var (now, _) = book.Locate(garden.TasksDone);
            if (now != area)
                return $"Hoo! The {book.areas[area].name.ToLowerInvariant()} is restored! Poppy is doing a happy dance.";
            return AfterTask[garden.TasksDone % AfterTask.Length];
        }

        static readonly string[] AfterTask =
        {
            "Hoo... it actually looks nice. Not that I was worried.",
            "I didn't even flinch. Much.",
            "Hoo, look at that! I knew we could. Mostly.",
            "Another one done. My feathers have almost stopped shaking.",
            "Hoo! Even I have to admit, that's lovely.",
        };

        public static string HootNeedsStars(int need) =>
            need == 1 ? "Hoo, one more star! Win a level to earn it." : $"Hoo, {need} more stars! Win levels to earn them.";

        /// <summary>Poppy's reaction during a level; null keeps the current line.</summary>
        public static string PoppyInGame(Game game, MoveResult last, int goalsLeft)
        {
            if (game.Status != GameStatus.Playing) return null;
            var rocketOnBoard = HasRocket(game.Board);
            if (game.MovesLeft <= 5)
                return rocketOnBoard
                    ? $"Only {goalsLeft} left and {Moves(game.MovesLeft)}... Fire that rocket!"
                    : $"Only {goalsLeft} left and {Moves(game.MovesLeft)}... We can do it!";
            if (last.RocketSpawned.HasValue) return "Ooh, a rocket! Tap it!";
            if (goalsLeft <= 3) return "Almost there!";
            return null;
        }

        public static bool IsWorried(Game game) => game.Status == GameStatus.Playing && game.MovesLeft <= 5;

        public static string HootAfterLoss(int crates, int stones)
        {
            var left = crates + stones;
            if (left == 1) return crates == 1 ? "Hoo... one crate!" : "Hoo... one boulder!";
            return $"Hoo... only {left} left!";
        }

        static string Stars(int n) => n == 1 ? "1 star" : $"{n} stars";

        static string Moves(int n) => n == 1 ? "1 move" : $"{n} moves";

        static string Lower(string s) => string.IsNullOrEmpty(s) ? s : char.ToLowerInvariant(s[0]) + s.Substring(1);

        static bool HasRocket(Board b)
        {
            for (var y = 0; y < b.Height; y++)
                for (var x = 0; x < b.Width; x++)
                    if (TileKinds.IsRocket(b.At(new Cell(x, y)).Kind)) return true;
            return false;
        }
    }
}
