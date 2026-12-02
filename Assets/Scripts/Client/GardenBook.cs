using System;
using UnityEngine;

namespace BlastPuzzle.Client
{
    [Serializable]
    public sealed class GardenTask
    {
        public string name;
        public int cost;
        public string done;   // the headline once it is restored ("The path is clear!")
    }

    [Serializable]
    public sealed class GardenArea
    {
        public string name;
        public string next;   // what Hoot says comes after this area ("" for the last one)
        public string beat;   // the area's story in one line, on the garden journey
        public GardenTask[] tasks;
    }

    /// <summary>
    /// The garden's areas and their star tasks, from Resources/garden.json. Tasks are done in order
    /// across areas; Core.Garden only counts how many are done and checks the stars.
    /// </summary>
    [Serializable]
    public sealed class GardenBook
    {
        public const int LevelsPerArea = 10;   // matches tools/LevelLab Curve.LevelsPerArea

        public GardenArea[] areas;

        public int TaskCount { get; private set; }

        public static GardenBook Load(int levelCount)
        {
            var file = Resources.Load<TextAsset>("garden");
            if (file == null) throw new InvalidOperationException("Missing Resources/garden.json.");
            var book = JsonUtility.FromJson<GardenBook>(file.text);
            if (book?.areas == null || book.areas.Length == 0) throw new InvalidOperationException("garden.json has no areas.");
            var stars = 0;
            foreach (var area in book.areas)
            {
                if (area.tasks == null || area.tasks.Length == 0) throw new InvalidOperationException($"Area {area.name} has no tasks.");
                if (string.IsNullOrEmpty(area.beat)) throw new InvalidOperationException($"Area {area.name} has no story beat.");
                foreach (var task in area.tasks)
                {
                    if (task.cost <= 0) throw new InvalidOperationException($"Task {task.name} must cost at least one star.");
                    if (string.IsNullOrEmpty(task.done)) throw new InvalidOperationException($"Task {task.name} has no done line.");
                    stars += task.cost;
                }
                book.TaskCount += area.tasks.Length;
            }
            // One star per level: the garden must be finishable with the levels that ship.
            if (stars > levelCount) throw new InvalidOperationException($"Tasks cost {stars} stars but there are only {levelCount} levels.");
            return book;
        }

        /// <summary>The area holding task number `taskIndex` (0-based, across areas), and its place there.</summary>
        public (int area, int index) Locate(int taskIndex)
        {
            for (var a = 0; a < areas.Length; a++)
            {
                if (taskIndex < areas[a].tasks.Length) return (a, taskIndex);
                taskIndex -= areas[a].tasks.Length;
            }
            return (areas.Length - 1, areas[areas.Length - 1].tasks.Length);   // everything done
        }

        /// <summary>The index (across areas) of an area's first task.</summary>
        public int FirstTaskOf(int area)
        {
            var first = 0;
            for (var a = 0; a < area; a++) first += areas[a].tasks.Length;
            return first;
        }

        public GardenTask Task(int taskIndex)
        {
            var (a, i) = Locate(taskIndex);
            return i < areas[a].tasks.Length ? areas[a].tasks[i] : null;
        }

        public string AreaOfLevel(int levelIndex) => areas[Mathf.Min(levelIndex / LevelsPerArea, areas.Length - 1)].name;
    }
}
