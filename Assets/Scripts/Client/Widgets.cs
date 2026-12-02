using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlastPuzzle.Client
{
    /// <summary>Pieces several screens share: the star pill, speech bubbles, goal tiles, buttons, pips.</summary>
    public static class Widgets
    {
        /// <summary>The cream pill with a star, the count and STAR(S) (top of Home and Tasks). Returns its width.</summary>
        public static float StarPill(Ui ui, RectTransform parent, float x, float y, int stars, bool alignRight = false)
        {
            var t = ui.Theme;
            var word = stars == 1 ? "STAR" : "STARS";
            var width = 64f + stars.ToString().Length * 11f + word.Length * 7f;
            var pill = Ui.Top(ui.Image(parent, t.pill, "Stars").rectTransform, alignRight ? x - width : x, y, width, 44);
            Ui.In(ui.Image(pill, t.star, "Star").rectTransform, 10, 9, 26, 26);
            ui.LabelIn(pill, stars.ToString(), 20, t.ink, 40, 0, 40, 42, TextAnchor.MiddleLeft, Ui.Face.Serif)
                .horizontalOverflow = HorizontalWrapMode.Overflow;
            ui.LabelIn(pill, word, 11, t.muted, width - 14 - word.Length * 7.5f, 1, 60, 42, TextAnchor.MiddleLeft, Ui.Face.Mono);
            return width;
        }

        /// <summary>A speech bubble with "Name: line" (the name in bold, like the canvas).</summary>
        public static Text Bubble(Ui ui, RectTransform box, string who, string line, int size, bool cream = false)
        {
            var bubble = ui.Image(box, cream ? ui.Theme.bubbleCream : ui.Theme.bubble, "Bubble");
            Ui.Stretch(bubble.rectTransform);
            var label = ui.FillLabel(bubble.transform, Say(who, line), size, ui.Theme.ink, 12f);
            label.alignment = TextAnchor.MiddleLeft;
            return label;
        }

        public static string Say(string who, string line) => string.IsNullOrEmpty(who) ? line : $"<b>{who}:</b> {line}";

        /// <summary>A goal tile: icon, a big count and a caption, or a tick and "Done" once it is zero.</summary>
        public static RectTransform GoalTile(Ui ui, RectTransform parent, float x, float y, float w, Sprite icon, int count, string caption)
        {
            var t = ui.Theme;
            var tile = Ui.In(ui.Image(parent, t.tile, "Goal").rectTransform, x, y, w, 72);
            var image = ui.Image(tile, icon, "Icon");
            Ui.In(image.rectTransform, 14, 14, 44, 44);
            var done = count == 0;
            if (done)
            {
                image.color = new Color(1f, 1f, 1f, 0.45f);
                var tick = Ui.In(ui.Image(tile, t.pillDark, "Tick").rectTransform, 44, 42, 22, 22);
                var check = Ui.In(ui.Image(tick, t.iconCheck, "Check").rectTransform, 4, 4, 14, 14);
                check.GetComponent<Image>().color = t.cream;
            }
            ui.LabelIn(tile, done ? "Done" : count.ToString(), 28, t.ink, 70, 10, w - 74, 32, TextAnchor.MiddleLeft, Ui.Face.Serif);
            ui.LabelIn(tile, caption, 13, t.muted, 70, 42, w - 74, 20);
            return tile;
        }

        /// <summary>The moves goal: a dark square with a stopwatch, then the number.</summary>
        public static void MovesTile(Ui ui, RectTransform parent, float x, float y, float w, int moves)
        {
            var t = ui.Theme;
            var tile = Ui.In(ui.Image(parent, t.tile, "Moves").rectTransform, x, y, w, 72);
            var square = Ui.In(ui.Image(tile, t.pillDark, "Clock").rectTransform, 14, 14, 44, 44);
            Ui.In(ui.Image(square, t.iconMoves, "Icon").rectTransform, 11, 11, 22, 22);
            ui.LabelIn(tile, moves.ToString(), 28, t.ink, 70, 10, w - 74, 32, TextAnchor.MiddleLeft, Ui.Face.Serif);
            ui.LabelIn(tile, "moves", 13, t.muted, 70, 42, w - 74, 20);
        }

        /// <summary>The orange call to action (Play, Continue, Try again): the one next step on a screen.</summary>
        public static Image Primary(Ui ui, RectTransform parent, string text, int size, Action onTap)
        {
            var button = ui.Button(parent, ui.Theme.button, onTap, text);
            ui.FillLabel(button.transform, text, size, Color.white, 0f, 5f, Ui.Face.Bold);
            return button;
        }

        /// <summary>The plain text way out under a primary button ("Back to home").</summary>
        public static Image TextLink(Ui ui, RectTransform parent, string text, Action onTap)
        {
            var link = ui.Button(parent, null, onTap, text);
            link.color = Color.clear;
            Ui.Stretch(ui.Label(link.transform, text, 16, ui.Theme.ink, TextAnchor.MiddleCenter, Ui.Face.SemiBold).rectTransform);
            return link;
        }

        /// <summary>A round cream icon button (pause, back, close).</summary>
        public static Image IconButton(Ui ui, RectTransform parent, Sprite icon, Action onTap)
        {
            var button = ui.Button(parent, ui.Theme.pill, onTap, "IconButton");
            var image = ui.Image(button.transform, icon, "Icon");
            var r = image.rectTransform;
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
            r.sizeDelta = new Vector2(20, 20);
            r.anchoredPosition = new Vector2(0, 1.5f);
            return button;
        }

        /// <summary>A row of progress pips: done ones in `doneColour`, the rest a faint sand.</summary>
        public static void Pips(Ui ui, RectTransform parent, float x, float y, float w, int done, int total, Color doneColour)
        {
            const float gap = 6f;
            var each = (w - gap * (total - 1)) / total;
            for (var i = 0; i < total; i++)
            {
                var pip = ui.Image(parent, ui.Theme.pip, "Pip");
                Ui.In(pip.rectTransform, x + i * (each + gap), y, each, 8);
                pip.color = i < done ? doneColour : new Color(0.357f, 0.263f, 0.082f, 0.12f);
            }
        }

        /// <summary>A star and a number on a dark pill: what a task costs.</summary>
        public static RectTransform CostPill(Ui ui, RectTransform parent, float x, float y, int cost)
        {
            var t = ui.Theme;
            var pill = Ui.In(ui.Image(parent, t.pillDark, "Cost").rectTransform, x, y, 62, 44);
            Ui.In(ui.Image(pill, t.star, "Star").rectTransform, 12, 13, 18, 18);
            ui.LabelIn(pill, cost.ToString(), 16, t.cream, 34, 0, 24, 44, TextAnchor.MiddleLeft, Ui.Face.SemiBold);
            return pill;
        }

        /// <summary>A character standing in a box placed with Ui.Top/In/Bottom (height = the box height).</summary>
        public static CharacterView Character(Ui ui, RectTransform box, Who who, Mood mood) =>
            CharacterView.Create(ui, box, who, mood);

        /// <summary>A full-screen colour behind a screen (cream pages).</summary>
        public static void Page(Ui ui, RectTransform layer, Color colour) => ui.Shade(layer, colour);
    }
}
