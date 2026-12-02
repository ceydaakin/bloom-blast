using System;
using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// Player flags for QA and recordings (-autoplay, -reset-progress, -progress, -capture). A browser
    /// build never takes flags: the web demo must always start as a normal game for a real player.
    /// </summary>
    public static class LaunchFlags
    {
        static readonly string[] Args = Read();

        static string[] Read()
        {
            if (Application.platform == RuntimePlatform.WebGLPlayer) return Array.Empty<string>();
            return Environment.GetCommandLineArgs();
        }

        public static bool Has(string flag) => Array.IndexOf(Args, flag) >= 0;

        /// <summary>The value after `flag`, or null when the flag or its value is missing.</summary>
        public static string Value(string flag)
        {
            var i = Array.IndexOf(Args, flag);
            return i >= 0 && i + 1 < Args.Length ? Args[i + 1] : null;
        }
    }
}
