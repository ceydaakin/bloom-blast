using System;
using System.IO;
using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// `-capture &lt;dir&gt;` saves a numbered PNG every frame step, then quits after `-capture-seconds`
    /// (default 20). Combined with `-autoplay` it records the README GIF without screen-recording rights.
    /// </summary>
    public sealed class DemoCapture : MonoBehaviour
    {
        const float FrameStep = 1f / 15f;

        string _dir;
        float _seconds = 20f;
        float _next;
        int _frame;

        void Awake()
        {
            var args = Environment.GetCommandLineArgs();
            var i = Array.IndexOf(args, "-capture");
            if (i < 0 || i + 1 >= args.Length)
            {
                enabled = false;
                return;
            }
            _dir = args[i + 1];
            Directory.CreateDirectory(_dir);
            var s = Array.IndexOf(args, "-capture-seconds");
            if (s >= 0 && s + 1 < args.Length && float.TryParse(args[s + 1], out var seconds)) _seconds = seconds;
            // Fixed timestep so the recording is smooth however slow the disk writes are.
            Time.captureDeltaTime = FrameStep;
        }

        void Update()
        {
            if (Time.time >= _seconds)
            {
                Application.Quit();
                return;
            }
            if (Time.time < _next) return;
            _next = Time.time + FrameStep;
            ScreenCapture.CaptureScreenshot(Path.Combine(_dir, $"frame_{_frame++:D4}.png"));
        }
    }
}
