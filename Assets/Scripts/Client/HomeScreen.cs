using System;
using BlastPuzzle.Core;
using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// Home: stars, the title, the current area (tap it for the garden journey), Poppy and Hoot in the
    /// garden, then the next star task and one big Play. One obvious action, one optional one.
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

        public void Show(GardenBook book, Garden garden, int levelCount, Action onPlay, Action onTasks, Action onJourney)
        {
            _ui.Clear(_layer);
            _layer.gameObject.SetActive(true);
            var t = _ui.Theme;

            Widgets.StarPill(_ui, _layer, 20, 20, garden.Stars);
            var title = _ui.Label(_layer, "Bloom <color=#F34612>Blast</color>", 48, t.ink, TextAnchor.MiddleCenter, Ui.Face.Serif);
            Ui.Top(title.rectTransform, 0, 78, Ui.DesignWidth, 60);

            var (areaIndex, doneInArea) = book.Locate(garden.TasksDone);
            AreaCard(book.areas[areaIndex], areaIndex, book.areas.Length, doneInArea, onJourney);

            // The garden first, so Hoot's bubble and the characters stand in front of its trees.
            var scene = Ui.Top(Ui.New("Garden", _layer), 20, 450, 350, 120);
            GardenScene.Build(_ui, scene, doneInArea);
            var bubble = Ui.Top(Ui.New("HootSays", _layer), 120, 276, 250, 104);
            Widgets.Bubble(_ui, bubble, "Hoot", Lines.HootAtHome(book, garden, levelCount), 14, cream: true);
            _ui.PopIn(bubble, 0.4f, 0.3f);
            Widgets.Character(_ui, Ui.Top(Ui.New("Poppy", _layer), 92, 398, 130, 156), Who.Poppy, Mood.Happy);
            Widgets.Character(_ui, Ui.Top(Ui.New("Hoot", _layer), 238, 420, 120, 132), Who.Hoot, Mood.Happy);

            var allCleared = garden.Cleared >= levelCount;
            var play = _ui.Button(_layer, t.button, onPlay, "Play");
            Ui.Bottom(play.rectTransform, 20, 34, 350, 80);
            _ui.LabelIn(play.transform, "PLAY", 12, Color.white, 0, 12, 350, 18, TextAnchor.MiddleCenter, Ui.Face.Mono);
            _ui.LabelIn(play.transform, allCleared ? "Play again" : $"Level {garden.Cleared + 1}", 30, Color.white,
                0, 30, 350, 38, TextAnchor.MiddleCenter, Ui.Face.Bold);
            Motion.Add(play, Motion.Kind.Pulse, 0.5f);

            var task = book.Task(garden.TasksDone);
            if (task != null) TaskCard(task, garden.CanAfford(task.cost), onTasks);
        }

        void AreaCard(GardenArea area, int index, int areaCount, int done, Action onJourney)
        {
            var t = _ui.Theme;
            var card = _ui.Button(_layer, t.card, onJourney, "Area").rectTransform;
            Ui.Top(card, 20, 156, 350, 100);
            _ui.LabelIn(card, $"AREA {index + 1} OF {areaCount}", 12, t.muted, 20, 14, 200, 18, TextAnchor.MiddleLeft, Ui.Face.Mono);
            _ui.LabelIn(card, $"{done} of {area.tasks.Length} tasks", 13, t.muted, 180, 14, 150, 18, TextAnchor.MiddleRight);
            _ui.LabelIn(card, area.name, 26, t.ink, 20, 34, 310, 32, TextAnchor.MiddleLeft, Ui.Face.SemiBold);
            Widgets.Pips(_ui, card, 20, 76, 310, done, area.tasks.Length, t.ink);
        }

        void TaskCard(GardenTask task, bool affordable, Action onTasks)
        {
            var t = _ui.Theme;
            var card = _ui.Button(_layer, t.card, onTasks, "Task");
            Ui.Bottom(card.rectTransform, 20, 126, 350, 70);
            var icon = Ui.In(_ui.Image(card.transform, t.tile, "IconBox").rectTransform, 14, 12, 44, 44);
            Ui.In(_ui.Image(icon, t.crate, "Crate").rectTransform, 7, 7, 30, 30);
            var box = (RectTransform)card.transform;
            _ui.LabelIn(box, "NEXT TASK", 11, t.muted, 72, 14, 190, 16, TextAnchor.MiddleLeft, Ui.Face.Mono);
            _ui.LabelIn(box, task.name, 17, t.ink, 72, 30, 200, 24, TextAnchor.MiddleLeft, Ui.Face.SemiBold);
            var cost = Widgets.CostPill(_ui, box, 274, 12, task.cost);
            if (affordable) Motion.Add(cost, Motion.Kind.Pulse, 1.4f);
        }
    }
}
