using System;
using BlastPuzzle.Core;
using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// The story so far: the five areas along a winding path, each with its story beat. Finished areas
    /// say so, the current one glows orange, later ones show their levels. Opened from Home's area card.
    /// </summary>
    public sealed class JourneyScreen
    {
        const float RowStep = 128f;
        const float ListTop = 104f;

        readonly Ui _ui;
        readonly RectTransform _layer;

        public JourneyScreen(Ui ui)
        {
            _ui = ui;
            _layer = ui.Layer("Journey");
        }

        public void Hide() => _layer.gameObject.SetActive(false);

        public void Show(GardenBook book, Garden garden, Action onBack, Action onPrologue)
        {
            _ui.Clear(_layer);
            _layer.gameObject.SetActive(true);
            var t = _ui.Theme;
            Widgets.Page(_ui, _layer, t.cream);

            Ui.Top(Widgets.IconButton(_ui, _layer, t.iconBack, onBack).rectTransform, 16, 20, 44, 44);
            Ui.Top(_ui.Label(_layer, "THE STORY SO FAR", 11, t.muted, TextAnchor.MiddleLeft, Ui.Face.Mono).rectTransform, 72, 22, 200, 16);
            Ui.Top(_ui.Label(_layer, "The garden", 30, t.ink, TextAnchor.MiddleLeft, Ui.Face.Serif).rectTransform, 72, 36, 200, 34);
            var prologue = _ui.Button(_layer, t.pill, onPrologue, "Prologue");
            Ui.Top(prologue.rectTransform, 262, 22, 108, 44);
            _ui.LabelIn(prologue.transform, "Prologue", 14, t.ink, 0, 0, 108, 42, TextAnchor.MiddleCenter, Ui.Face.SemiBold);

            Ui.Top(_ui.Image(_layer, t.journeyPath, "Path").rectTransform, 0, ListTop - 4, Ui.DesignWidth, 620);

            var (current, _) = book.Locate(garden.TasksDone);
            var allDone = garden.TasksDone >= book.TaskCount;
            for (var i = 0; i < book.areas.Length; i++)
            {
                var state = allDone || i < current ? AreaState.Done : i == current ? AreaState.Now : AreaState.Later;
                AreaRow(book, garden, i, state);
            }

            var hoot = Ui.Bottom(Ui.New("Hoot", _layer), 292, 26, 80, 88);
            Widgets.Character(_ui, hoot, Who.Hoot, allDone ? Mood.Happy : Mood.Worried);
            var line = allDone ? "All five places, all in bloom. Hoo, I may cry." : "Five places, fifty levels. Hoo, I'm counting every one.";
            Widgets.Bubble(_ui, Ui.Bottom(Ui.New("HootSays", _layer), 20, 34, 262, 66), "Hoot", line, 14, cream: true);
        }

        enum AreaState { Done, Now, Later }

        void AreaRow(GardenBook book, Garden garden, int index, AreaState state)
        {
            var t = _ui.Theme;
            var area = book.areas[index];
            var right = index % 2 == 1;
            var y = ListTop + index * RowStep;
            var now = state == AreaState.Now;

            var node = Ui.Top(_ui.Image(_layer, now ? t.button : t.pill, "Node").rectTransform, right ? 326 : 16, y, 48, 48);
            _ui.LabelIn(node, (index + 1).ToString(), 22, now ? Color.white : state == AreaState.Done ? t.ink : t.muted,
                0, 0, 48, 46, TextAnchor.MiddleCenter, Ui.Face.Serif);
            if (now) Motion.Add(node, Motion.Kind.Pulse, 1.2f);

            var card = _ui.Image(_layer, now ? t.card : t.tile, "Area");
            Ui.Top(card.rectTransform, right ? 124 : 76, y, 190, 104);
            if (state == AreaState.Later) card.color = new Color(1f, 1f, 1f, 0.7f);
            var first = book.FirstTaskOf(index);
            var done = Mathf.Clamp(garden.TasksDone - first, 0, area.tasks.Length);
            var from = index * GardenBook.LevelsPerArea + 1;
            var tag = state == AreaState.Done ? "RESTORED"
                : now ? $"NOW · {done} OF {area.tasks.Length}"
                : $"LEVELS {from}–{from + GardenBook.LevelsPerArea - 1}";
            _ui.LabelIn(card.transform, area.name, 17, t.ink, 14, 10, 170, 22, TextAnchor.MiddleLeft, Ui.Face.SemiBold);
            _ui.LabelIn(card.transform, tag, 10, now ? t.orange : t.muted, 14, 32, 170, 14, TextAnchor.MiddleLeft, Ui.Face.Mono);
            var beat = _ui.LabelIn(card.transform, area.beat, 13, t.muted, 14, 50, 166, 50, TextAnchor.UpperLeft);
            beat.color = state == AreaState.Later ? new Color(t.muted.r, t.muted.g, t.muted.b, 0.8f) : t.muted;
        }
    }
}
