using System;
using BlastPuzzle.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// The moment a task is bought: that piece of the garden comes back in the scene (its new props pop
    /// in), Poppy cheers, Hoot pretends he never worried, and the next task or area is shown.
    /// </summary>
    public sealed class TaskDoneScreen
    {
        readonly Ui _ui;
        readonly RectTransform _layer;

        public TaskDoneScreen(Ui ui)
        {
            _ui = ui;
            _layer = ui.Layer("TaskDone");
        }

        public void Hide() => _layer.gameObject.SetActive(false);

        /// <param name="taskIndex">the task just done (0-based, across areas)</param>
        public void Show(GardenBook book, Garden garden, int taskIndex, int levelCount, string hootLine, Action onContinue)
        {
            _ui.Clear(_layer);
            _layer.gameObject.SetActive(true);
            var t = _ui.Theme;
            Widgets.Page(_ui, _layer, t.cream);

            var (areaIndex, inArea) = book.Locate(taskIndex);
            var area = book.areas[areaIndex];
            var task = area.tasks[inArea];

            Ui.Top(_ui.Label(_layer, $"{area.name.ToUpperInvariant()} · TASK {inArea + 1} OF {area.tasks.Length}", 12, t.muted,
                TextAnchor.MiddleCenter, Ui.Face.Mono).rectTransform, 0, 40, Ui.DesignWidth, 18);
            var headline = _ui.Label(_layer, task.done, 34, t.ink, TextAnchor.MiddleCenter, Ui.Face.Serif);
            Ui.Top(headline.rectTransform, 20, 62, 350, 48);
            // Done lines vary in length ("Wildflowers everywhere!"): shrink to one line rather than wrap into the label.
            headline.horizontalOverflow = HorizontalWrapMode.Wrap;
            headline.verticalOverflow = VerticalWrapMode.Truncate;
            headline.resizeTextForBestFit = true;
            headline.resizeTextMinSize = 20;
            headline.resizeTextMaxSize = 34;

            var card = Ui.Top(_ui.Image(_layer, t.card, "Scene").rectTransform, 16, 122, 358, 330);
            var inner = Ui.In(Ui.New("Inner", card), 1, 1, 356, 324);
            inner.gameObject.AddComponent<RectMask2D>();
            var sky = _ui.Image(inner, t.scene, "Sky");
            sky.preserveAspect = false;
            Ui.Stretch(sky.rectTransform);
            GardenScene.Build(_ui, Ui.In(Ui.New("Props", inner), 0, 196, 356, 120), inArea + 1, inArea);
            Widgets.Character(_ui, Ui.In(Ui.New("Poppy", inner), 60, 150, 100, 120), Who.Poppy, Mood.Cheer);
            Widgets.Character(_ui, Ui.In(Ui.New("Hoot", inner), 206, 164, 96, 106), Who.Hoot, Mood.Happy);

            var bubble = Ui.Top(Ui.New("HootSays", _layer), 20, 470, 350, 76);
            Widgets.Bubble(_ui, bubble, "Hoot", hootLine, 16, cream: true);
            _ui.PopIn(bubble, 0.4f, 1.0f);

            var doneHere = Mathf.Min(inArea + 1, area.tasks.Length);
            Ui.Top(_ui.Label(_layer, area.name.ToUpperInvariant(), 11, t.muted, TextAnchor.MiddleLeft, Ui.Face.Mono).rectTransform, 20, 566, 200, 16);
            Ui.Top(_ui.Label(_layer, $"{doneHere} of {area.tasks.Length} done", 14, t.muted, TextAnchor.MiddleRight).rectTransform, 190, 566, 180, 16);
            Widgets.Pips(_ui, Ui.Top(Ui.New("Pips", _layer), 20, 588, 350, 8), 0, 0, 350, doneHere, area.tasks.Length, t.orange);
            NextRow(book, garden);

            var go = _ui.Button(_layer, t.button, onContinue, "KeepGoing");
            Ui.Bottom(go.rectTransform, 20, 34, 350, 76);
            _ui.LabelIn(go.transform, "Keep going", 26, Color.white, 0, 10, 350, 34, TextAnchor.MiddleCenter, Ui.Face.Bold);
            var stars = garden.Stars == 1 ? "1 star left" : $"{garden.Stars} stars left";
            var level = garden.Cleared >= levelCount ? "every level cleared" : $"Level {garden.Cleared + 1} next";
            _ui.LabelIn(go.transform, $"{stars} · {level}", 13, Color.white, 0, 44, 350, 18, TextAnchor.MiddleCenter);
            Motion.Add(go, Motion.Kind.Pulse, 0.5f);
        }

        /// <summary>What comes next: the next task and its cost, the next area, or the end of the story.</summary>
        void NextRow(GardenBook book, Garden garden)
        {
            var t = _ui.Theme;
            var row = Ui.Top(_ui.Image(_layer, t.tile, "Next").rectTransform, 20, 612, 350, 50);
            var next = book.Task(garden.TasksDone);
            if (next == null)
            {
                _ui.LabelIn(row, "The whole garden is in bloom.", 16, t.ink, 14, 0, 320, 50, TextAnchor.MiddleLeft, Ui.Face.SemiBold);
                return;
            }
            var (nextArea, inArea) = book.Locate(garden.TasksDone);
            var newArea = inArea == 0;
            _ui.LabelIn(row, newArea ? "NEXT AREA" : "NEXT", 11, t.muted, 14, 0, 80, 50, TextAnchor.MiddleLeft, Ui.Face.Mono);
            _ui.LabelIn(row, newArea ? book.areas[nextArea].name : next.name, 16, t.ink, newArea ? 96 : 60, 0, 220, 50,
                TextAnchor.MiddleLeft, Ui.Face.SemiBold);
            if (newArea) return;
            Ui.In(_ui.Image(row, t.star, "Star").rectTransform, 306, 16, 18, 18);
            _ui.LabelIn(row, next.cost.ToString(), 15, t.muted, 326, 0, 20, 50, TextAnchor.MiddleLeft);
        }
    }
}
