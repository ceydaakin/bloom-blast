using System;
using BlastPuzzle.Core;
using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// Design screen 1, Home: star count, logo, the current area's progress, the garden with Poppy and
    /// Hoot, one big "Level N" button and the next star task. One obvious action, one optional one.
    /// </summary>
    public sealed class HomeScreen
    {
        readonly Ui _ui;
        readonly RectTransform _layer;

        public HomeScreen(Ui ui)
        {
            _ui = ui;
            _layer = ui.Layer("Home");
        }

        public void Hide() => _layer.gameObject.SetActive(false);

        public void Show(GardenBook book, Garden garden, int levelCount, Action onPlay, Action onTasks)
        {
            _ui.Clear(_layer);
            _layer.gameObject.SetActive(true);
            var t = _ui.Theme;

            Widgets.StarPill(_ui, _layer, 16, 18, garden.Stars);
            Ui.Top(_ui.Image(_layer, t.logo, "Logo").rectTransform, 45, 70, 300, 150);

            var (areaIndex, doneInArea) = book.Locate(garden.TasksDone);
            var area = book.areas[areaIndex];
            AreaCard(area, areaIndex, book.areas.Length, doneInArea);

            var scene = Ui.Top(Ui.New("Garden", _layer), 0, 336, Ui.DesignWidth, 232);
            GardenScene.Build(_ui, scene, doneInArea);

            var poppy = Ui.Top(Widgets.Character(_ui, _layer, t.poppy, "Poppy").rectTransform, 112, 452, 112, 112);
            Motion.Add(poppy, Motion.Kind.Bob);
            Ui.Top(Widgets.Character(_ui, _layer, t.hoot, "Hoot").rectTransform, 238, 482, 84, 84);
            var bubble = Ui.Top(Ui.New("HootSays", _layer), 196, 384, 178, 86);
            Widgets.Bubble(_ui, bubble, Lines.HootAtHome(book, garden, levelCount), 15);

            var allCleared = garden.Cleared >= levelCount;
            var playText = allCleared ? "Play again" : $"Level {garden.Cleared + 1}";
            var play = Widgets.GreenButton(_ui, _layer, playText, 40, onPlay);
            Ui.Bottom(play.rectTransform, 24, 176, 342, 86);
            Motion.Add(play, Motion.Kind.Pulse, 0.6f);

            var task = book.Task(garden.TasksDone);
            if (task != null) TaskButton(task, garden.CanAfford(task.cost), onTasks);
        }

        void AreaCard(GardenArea area, int index, int areaCount, int done)
        {
            var t = _ui.Theme;
            var card = Ui.Top(_ui.Image(_layer, t.card, "Area").rectTransform, 70, 236, 250, 108);
            Ui.InCentre(_ui.Label(card, $"AREA {index + 1} OF {areaCount}", 14, t.inkSoft).rectTransform, 10, 230, 18);
            Ui.InCentre(_ui.Label(card, area.name, 24, t.ink).rectTransform, 27, 230, 32);
            var track = Ui.In(_ui.Image(card, t.track, "Track").rectTransform, 18, 62, 214, 16);
            var fraction = done / (float)area.tasks.Length;
            if (fraction > 0f) Ui.In(_ui.Image(track, t.trackFill, "Fill").rectTransform, 2, 2, 210 * fraction, 12);
            Ui.InCentre(_ui.Label(card, $"{done} of {area.tasks.Length} tasks done", 14, t.ink).rectTransform, 80, 230, 18);
        }

        void TaskButton(GardenTask task, bool affordable, Action onTasks)
        {
            var t = _ui.Theme;
            var button = _ui.Button(_layer, t.buttonYellow, onTasks, "Task");
            Ui.Bottom(button.rectTransform, 24, 112, 342, 54);
            var name = _ui.Label(button.transform, task.name, 22, t.ink, TextAnchor.MiddleRight);
            Ui.In(name.rectTransform, 10, 0, 240, 50);
            Ui.In(_ui.Image(button.transform, t.star, "Star").rectTransform, 258, 12, 26, 26);
            Ui.In(_ui.Label(button.transform, task.cost.ToString(), 22, t.ink, TextAnchor.MiddleLeft).rectTransform, 288, 0, 40, 50);
            if (affordable) Motion.Add(button, Motion.Kind.Pulse, 1.2f);
        }
    }
}
