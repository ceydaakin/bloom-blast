using System;

namespace BlastPuzzle.LevelLab
{
    public enum Beat { Normal, Teach, Hard, Finale }

    public sealed class LevelSpec
    {
        public int Area;          // 0-based garden area, ten levels each
        public int Width;
        public int Height;
        public int Crates;
        public int ToughCrates;
        public int Stones;
        public int Rockets;       // placed on the board at the start (used to teach)
        public Beat Beat;
        public double Slack;      // moves = the bot's median moves-to-clear x Slack
        public bool Hard => Beat == Beat.Hard || Beat == Beat.Finale;
    }

    /// <summary>
    /// The difficulty curve for 50 levels in 5 areas of 10. Each area brings one new idea, taught on a
    /// level of its own with the tool to beat it already on the board (level 1 is a tutorial too):
    ///   area 1 (1-10)  crates, rocket taught on 3      area 2 (11-20) boulders, taught on 11
    ///   area 3 (21-30) tough crates, taught on 21       areas 4-5 (31-50) mixes on bigger boards
    /// Inside an area difficulty is a saw-tooth: every 5th level is hard and the 10th is the area finale,
    /// then the next level drops back down (the pattern Royal Match and other match-3 games publish).
    /// </summary>
    public static class Curve
    {
        public const int LevelsPerArea = 10;
        public const int RocketTeach = 3;
        public const int StonesFrom = 11;
        public const int ToughCratesFrom = 21;

        // Spare moves over the bot's median. A teaching level is a gift, normal levels tighten over the
        // game, a hard level is near the median and a finale sits just above it.
        const double TeachSlack = 2.5;
        const double FirstSlack = 1.7;
        const double LastSlack = 1.3;
        const double HardSlack = 1.15;
        const double FinaleSlack = 1.05;
        const double MaxObstacleShare = 0.42;
        const int FirstLevelCrates = 6;   // the very first level is a gentle "tap here" lesson

        public static LevelSpec For(int n)
        {
            var area = (n - 1) / LevelsPerArea;
            var i = (n - 1) % LevelsPerArea + 1;   // 1..10 inside the area
            var beat = n == 1 || n == RocketTeach || n == StonesFrom || n == ToughCratesFrom ? Beat.Teach
                : i == LevelsPerArea ? Beat.Finale
                : i == 5 ? Beat.Hard
                : Beat.Normal;
            var (width, height) = Size(area, i);
            var extra = beat == Beat.Finale ? 3 : beat == Beat.Hard ? 2 : 0;

            var spec = new LevelSpec { Area = area, Width = width, Height = height, Beat = beat };
            switch (area)
            {
                case 0:
                    spec.Crates = n == 1 ? FirstLevelCrates : (int)Math.Round(8 + i * 0.8) + extra;
                    spec.Rockets = n == RocketTeach ? 1 : 0;
                    break;
                case 1:
                    spec.Crates = (int)Math.Round(5 + i * 0.4) + extra;
                    spec.Stones = n == StonesFrom ? 2 : (int)Math.Round(2 + i * 0.25) + extra / 2;
                    spec.Rockets = n == StonesFrom ? 2 : 0;
                    break;
                case 2:
                    spec.ToughCrates = n == ToughCratesFrom ? 4 : (int)Math.Round(2 + i * 0.3) + extra / 2;
                    spec.Crates = n == ToughCratesFrom ? 2 : (int)Math.Round(5 + i * 0.3) + extra;
                    spec.Stones = n == ToughCratesFrom ? 0 : 2;
                    break;
                default:
                    var step = (area - 3) * LevelsPerArea + i;   // 1..20 across the last two areas
                    spec.Crates = (int)Math.Round(7 + step * 0.3) + extra;
                    spec.ToughCrates = (int)Math.Round(3 + step * 0.15) + extra / 2;
                    spec.Stones = (int)Math.Round(3 + step * 0.15) + extra / 2;
                    break;
            }

            var progress = (n - 1) / 49.0;
            spec.Slack = beat switch
            {
                Beat.Teach => TeachSlack,
                Beat.Hard => HardSlack,
                Beat.Finale => FinaleSlack,
                _ => FirstSlack - (FirstSlack - LastSlack) * progress,
            };

            // Never bury more than MaxObstacleShare of the board, or there is nothing left to match.
            var cap = (int)(width * height * MaxObstacleShare);
            while (spec.Crates + spec.ToughCrates + spec.Stones > cap)
            {
                if (spec.Crates >= spec.Stones && spec.Crates >= spec.ToughCrates) spec.Crates--;
                else if (spec.Stones >= spec.ToughCrates) spec.Stones--;
                else spec.ToughCrates--;
            }
            return spec;
        }

        static (int width, int height) Size(int area, int i) => area switch
        {
            0 => i <= 3 ? (6, 7) : (7, 8),
            1 => i <= 5 ? (7, 8) : (7, 9),
            2 => (7, 9),
            3 => (8, 9),
            _ => (8, 10),
        };
    }
}
