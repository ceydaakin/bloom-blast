using System;
using System.Linq;
using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>One level file in Resources/Levels. Rows use the BoardText symbols, top row first.</summary>
    [Serializable]
    public sealed class LevelData
    {
        public string intro;   // Poppy's tip on the level start popup
        public string outro;   // what Poppy says after a win
        public bool hard;      // every 5th level and each area finale (tools/LevelLab Curve)
        public int moves;
        public string[] rows;

        public static LevelData[] LoadAll()
        {
            var files = Resources.LoadAll<TextAsset>("Levels").OrderBy(f => f.name, StringComparer.Ordinal).ToArray();
            if (files.Length == 0) throw new InvalidOperationException("No level files in Resources/Levels.");
            return files.Select(Parse).ToArray();
        }

        static LevelData Parse(TextAsset file)
        {
            var level = JsonUtility.FromJson<LevelData>(file.text);
            if (level == null || level.moves <= 0 || level.rows == null || level.rows.Length == 0)
                throw new InvalidOperationException($"Level {file.name} needs \"moves\" > 0 and at least one row.");
            return level;
        }
    }
}
