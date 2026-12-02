using System;
using BlastPuzzle.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// Garden tasks: the area under its sky with Hoot fretting, its five tasks in order and what each
    /// costs. The next task is the one orange button; the rest are done or locked.
    /// </summary>
    public sealed class TasksScreen
    {
        const float HeaderHeight = 252f;

        readonly Ui _ui;
        readonly RectTransform _layer;

        public TasksScreen(Ui ui)
        {
            _ui = ui;
            _layer = ui.Layer("Tasks");
        }

        public void Hide() => _layer.gameObject.SetActive(false);

        /// <param name="onTask">called with the cost when the player taps the next task's button</param>
        public void Show(GardenBook book, Garden garden, string hootLine, Action<int> onTask, Action onBack)
        {
            _ui.Clear(_layer);
            _layer.gameObject.SetActive(true);
            var t = _ui.Theme;
            Widgets.Page(_ui, _layer, t.cream);

            var (areaIndex, _) = book.Locate(garden.TasksDone);
            var area = book.areas[areaIndex];
            var first = book.FirstTaskOf(areaIndex);
            var doneHere = Mathf.Clamp(garden.TasksDone - first, 0, area.tasks.Length);

            var header = Ui.Top(Ui.New("Header", _layer), 0, 0, Ui.DesignWidth, HeaderHeight);
            header.gameObject.AddComponent<RectMask2D>();
            var sky = _ui.Image(header, t.scene, "Sky");
            sky.preserveAspect = false;
            Ui.Stretch(sky.rectTransform);
            var finished = doneHere == area.tasks.Length;
            Widgets.Character(_ui, Ui.In(Ui.New("Hoot", header), 262, 136, 88, 97), Who.Hoot, finished ? Mood.Happy : Mood.Worried);

            Ui.Top(Widgets.IconButton(_ui, _layer, t.iconBack, onBack).rectTransform, 16, 20, 44, 44);
            Widgets.StarPill(_ui, _layer, Ui.DesignWidth - 20, 20, garden.Stars, alignRight: true);
            _ui.LabelIn(header, $"AREA {areaIndex + 1} OF {book.areas.Length}", 12, t.muted, 20, 80, 200, 18, TextAnchor.MiddleLeft, Ui.Face.Mono);
            _ui.LabelIn(header, area.name, 40, t.ink, 20, 98, 300, 48, TextAnchor.MiddleLeft, Ui.Face.Serif);
            var bubble = Ui.In(Ui.New("HootSays", header), 20, 154, 232, 74);
            Widgets.Bubble(_ui, bubble, "Hoot", hootLine, 14, cream: true);
            _ui.PopIn(bubble, 0.35f, 0.2f);

            Ui.Top(_ui.Label(_layer, "TASKS", 11, t.muted, TextAnchor.MiddleLeft, Ui.Face.Mono).rectTransform, 20, 270, 120, 18);
            var count = _ui.Label(_layer, $"{doneHere} of {area.tasks.Length} done", 14, t.muted, TextAnchor.MiddleRight);
            Ui.Top(count.rectTransform, 190, 270, 180, 18);
            var pips = Ui.Top(Ui.New("Pips", _layer), 20, 294, 350, 8);
            Widgets.Pips(_ui, pips, 0, 0, 350, doneHere, area.tasks.Length, t.ink);

            for (var i = 0; i < area.tasks.Length; i++)
                TaskRow(area.tasks[i], i, 318 + i * 78, first + i, garden, onTask);
        }

        void TaskRow(GardenTask task, int number, float y, int index, Garden garden, Action<int> onTask)
        {
            var t = _ui.Theme;
            var done = index < garden.TasksDone;
            var next = index == garden.TasksDone;
            var row = Ui.Top(_ui.Image(_layer, next ? t.card : done ? t.tile : t.pillOutline, "Task").rectTransform, 20, y, 350, 68);
            _ui.LabelIn(row, (number + 1).ToString("00"), 12, t.muted, 16, 0, 24, 68, TextAnchor.MiddleLeft, Ui.Face.Mono);
            _ui.LabelIn(row, task.name, 17, done ? t.muted : t.ink, 46, 0, 186, 68, TextAnchor.MiddleLeft,
                next ? Ui.Face.SemiBold : Ui.Face.Regular);

            if (done)
            {
                var chip = Ui.In(_ui.Image(row, t.tile, "Done").rectTransform, 246, 16, 92, 36);
                Ui.In(_ui.Image(chip, t.iconCheck, "Check").rectTransform, 12, 10, 16, 16);
                _ui.LabelIn(chip, "Done", 14, t.ink, 34, 0, 56, 36, TextAnchor.MiddleLeft, Ui.Face.SemiBold);
            }
            else if (next)
            {
                var button = _ui.Button(row, t.button, () => onTask(task.cost), "Plant");
                Ui.In(button.rectTransform, 232, 8, 108, 50);
                _ui.LabelIn(button.transform, "Plant", 17, Color.white, 14, 0, 50, 46, TextAnchor.MiddleLeft, Ui.Face.Bold);
                Ui.In(_ui.Image(button.transform, t.starWhite, "Star").rectTransform, 66, 15, 16, 16);
                _ui.LabelIn(button.transform, task.cost.ToString(), 17, Color.white, 84, 0, 20, 46, TextAnchor.MiddleLeft, Ui.Face.Bold);
                if (garden.CanAfford(task.cost)) Motion.Add(button, Motion.Kind.Pulse, 1.2f);
            }
            else
            {
                var chip = Ui.In(_ui.Image(row, t.pillOutline, "Locked").rectTransform, 238, 16, 100, 36);
                Ui.In(_ui.Image(chip, t.iconLock, "Lock").rectTransform, 12, 11, 14, 14);
                _ui.LabelIn(chip, task.cost == 1 ? "1 star" : $"{task.cost} stars", 14, t.muted, 32, 0, 66, 36, TextAnchor.MiddleLeft);
            }
        }
    }
}
