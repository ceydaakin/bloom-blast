using UnityEngine;
using UnityEngine.UI;

namespace BlastPuzzle.Client
{
    /// <summary>Pieces several screens share: the star counter, speech bubbles, goal tiles, big buttons.</summary>
    public static class Widgets
    {
        /// <summary>The cream pill with a star and the star count (top corner of Home and Tasks).</summary>
        public static Text StarPill(Ui ui, RectTransform parent, float x, float y, int stars)
        {
            var pill = Ui.Top(ui.Image(parent, ui.Theme.card, "Stars").rectTransform, x, y, 84, 42);
            Ui.In(ui.Image(pill, ui.Theme.star, "Star").rectTransform, 7, 6, 28, 28);
            var label = ui.Label(pill, stars.ToString(), 22, ui.Theme.ink, TextAnchor.MiddleLeft);
            Ui.In(label.rectTransform, 40, 0, 40, 38);
            return label;
        }

        /// <summary>A white speech bubble with wrapped text.</summary>
        public static Text Bubble(Ui ui, RectTransform box, string line, int size)
        {
            var bubble = ui.Image(box, ui.Theme.bubble, "Bubble");
            Ui.Stretch(bubble.rectTransform);
            var label = ui.FillLabel(bubble.transform, line, size, ui.Theme.ink, 10f);
            label.alignment = TextAnchor.MiddleLeft;
            return label;
        }

        /// <summary>A goal tile: obstacle icon over its count, or a green "Done" once it is zero.</summary>
        public static void GoalTile(Ui ui, RectTransform parent, float x, float y, float w, float h, Sprite icon, int count)
        {
            var tile = Ui.In(ui.Image(parent, ui.Theme.goalTile, "Goal").rectTransform, x, y, w, h);
            var image = ui.Image(tile, icon, "Icon");
            Ui.InCentre(image.rectTransform, 10, 50, 50);
            var done = count == 0;
            if (done) image.color = new Color(1f, 1f, 1f, 0.45f);
            var label = ui.Label(tile, done ? "Done" : count.ToString(), done ? 22 : 28, done ? ui.Theme.greenDark : ui.Theme.ink);
            Ui.InCentre(label.rectTransform, 60, w, h - 64);
        }

        /// <summary>A green call-to-action with a white, ink-dropped label (Play, Continue, Try again).</summary>
        public static Image GreenButton(Ui ui, RectTransform parent, string text, int size, System.Action onTap)
        {
            var button = ui.Button(parent, ui.Theme.buttonGreen, onTap, text);
            var label = ui.FillLabel(button.transform, text, size, Color.white, 0f, 7f);
            Ui.Ink(label, ui.Theme.greenDark, 1.5f, 3f);
            return button;
        }

        /// <summary>A square cream icon button (pause, back).</summary>
        public static Image IconButton(Ui ui, RectTransform parent, Sprite icon, System.Action onTap)
        {
            var button = ui.Button(parent, ui.Theme.card, onTap, "IconButton");
            var image = ui.Image(button.transform, icon, "Icon");
            var r = image.rectTransform;
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
            r.sizeDelta = new Vector2(22, 22);
            r.anchoredPosition = new Vector2(0, 2);
            return button;
        }

        /// <summary>A ribbon title that sits on a panel's top edge ("Level 8", "Out of moves").</summary>
        public static void Ribbon(Ui ui, RectTransform panel, Sprite sprite, string text, Color edge, float width)
        {
            var ribbon = ui.Image(panel, sprite, "Ribbon").rectTransform;
            Ui.InCentre(ribbon, -30, width, 56);
            var label = ui.FillLabel(ribbon, text, 28, Color.white, 4f);
            Ui.Ink(label, edge, 1.5f, 3f);
        }

        /// <summary>A character portrait that keeps the sprite's shape.</summary>
        public static Image Character(Ui ui, RectTransform parent, Sprite sprite, string name)
        {
            var image = ui.Image(parent, sprite, name);
            image.preserveAspect = true;
            return image;
        }
    }
}
