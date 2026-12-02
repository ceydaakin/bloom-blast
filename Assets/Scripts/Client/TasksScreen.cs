using System;
using BlastPuzzle.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// Design screen 6, Garden tasks: the area scene, its five tasks in order and what each costs.
    /// Spending stars on the next task restores a piece of the scene right away; Hoot says what is left.
    /// </summary>
    public sealed class TasksScreen
    {
        static readonly Color SceneTint = new Color32(0xbf, 0xe6, 0xc8, 0xff);
        static readonly Color Grass = new Color32(0x7c, 0xc0, 0x4b, 0xff);

        readonly Ui _ui;
        readonly RectTransform _layer;

        public TasksScreen(Ui ui)
        {
            _ui = ui;
            _layer = ui.Layer("Tasks");
        }

        public void Hide() => _layer.gameObject.SetActive(false);

        /// <param name="onTask">called with the cost when the player taps the next task's star button</param>
        public void Show(GardenBook book, Garden garden, string hootLine, int justDone, Action<int> onTask, Action onBack)
        {
            _ui.Clear(_layer);
            _layer.gameObject.SetActive(true);
            var t = _ui.Theme;

            // The area being restored; once its last task is done, keep showing it in full bloom.
            var showing = justDone >= 0 ? justDone : garden.TasksDone;
            var (areaIndex, _) = book.Locate(showing);
            var area = book.areas[areaIndex];
            var first = 0;
            for (var a = 0; a < areaIndex; a++) first += book.areas[a].tasks.Length;
            var doneHere = Mathf.Clamp(garden.TasksDone - first, 0, area.tasks.Length);

            var back = Widgets.IconButton(_ui, _layer, t.iconBack, onBack);
            Ui.Top(back.rectTransform, 16, 18, 48, 52);
            var title = _ui.Label(_layer, area.name, 26, Color.white);
            Ui.Ink(title, t.ink, 2f, 3f);
            Ui.Top(title.rectTransform, 70, 22, 220, 40);
            Widgets.StarPill(_ui, _layer, 290, 18, garden.Stars);

            var card = Ui.Top(_ui.Image(_layer, t.card, "Scene").rectTransform, 16, 86, 358, 250);
            card.GetComponent<Image>().color = SceneTint;
            var inner = Ui.In(Ui.New("Inner", card), 4, 4, 350, 236);
            inner.gameObject.AddComponent<RectMask2D>();
            var grass = _ui.Image(inner, null, "Grass");
            grass.color = Grass;
            var g = grass.rectTransform;
            g.anchorMin = Vector2.zero;
            g.anchorMax = new Vector2(1f, 0f);
            g.pivot = new Vector2(0.5f, 0f);
            g.sizeDelta = new Vector2(0, 26);
            var sceneBox = Ui.In(Ui.New("Props", inner), 0, 0, 350, 236);
            GardenScene.Build(_ui, sceneBox, doneHere, justDone >= 0 ? justDone - first : -1);
            Ui.In(Widgets.Character(_ui, inner, t.poppy, "Poppy").rectTransform, 150, 130, 76, 76);

            for (var i = 0; i < area.tasks.Length; i++)
                TaskRow(area.tasks[i], 356 + i * 60, first + i, garden, onTask);

            Ui.Bottom(Widgets.Character(_ui, _layer, t.hoot, "Hoot").rectTransform, 16, 26, 64, 64);
            Widgets.Bubble(_ui, Ui.Bottom(Ui.New("HootSays", _layer), 86, 26, 288, 66), hootLine, 15);
        }

        void TaskRow(GardenTask task, float y, int index, Garden garden, Action<int> onTask)
        {
            var t = _ui.Theme;
            var row = Ui.Top(_ui.Image(_layer, t.card, "Task").rectTransform, 16, y, 358, 52);
            Ui.In(_ui.Label(row, task.name, 19, t.ink, TextAnchor.MiddleLeft).rectTransform, 14, 0, 240, 48);

            if (index < garden.TasksDone)
            {
                Ui.In(_ui.Image(row, t.iconCheck, "Check").rectTransform, 262, 13, 22, 22);
                Ui.In(_ui.Label(row, "Done", 17, t.greenDark, TextAnchor.MiddleLeft).rectTransform, 288, 0, 60, 48);
                return;
            }

            var isNext = index == garden.TasksDone;
            var button = isNext
                ? _ui.Button(row, t.buttonYellow, () => onTask(task.cost), "Cost")
                : _ui.Image(row, t.buttonYellow, "Cost");
            Ui.In(button.rectTransform, 262, 2, 86, 48);
            Ui.In(_ui.Image(button.transform, t.star, "Star").rectTransform, 14, 10, 24, 24);
            Ui.In(_ui.Label(button.transform, task.cost.ToString(), 20, t.ink, TextAnchor.MiddleLeft).rectTransform, 44, 0, 36, 44);
            if (!isNext) button.color = new Color(1f, 1f, 1f, 0.45f);
            else if (garden.CanAfford(task.cost)) Motion.Add(button, Motion.Kind.Pulse, 1.2f);
        }
    }
}
