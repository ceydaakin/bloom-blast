using System;
using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// Out of moves: shows exactly what was left (the "so close" moment that makes a player retry),
    /// Hoot sighing and Poppy refusing to give up, then Try again (straight back into the level).
    /// </summary>
    public sealed class LoseScreen
    {
        const float PanelWidth = 350f;
        const float TileWidth = 148f;

        readonly Ui _ui;
        readonly RectTransform _layer;

        public LoseScreen(Ui ui)
        {
            _ui = ui;
            _layer = ui.Layer("Lose");
        }

        public void Hide() => _layer.gameObject.SetActive(false);

        public void Show(int number, Goals left, Action onRetry, Action onHome)
        {
            _ui.Clear(_layer);
            _layer.gameObject.SetActive(true);
            var t = _ui.Theme;
            _ui.Shade(_layer, new Color(0.18f, 0.125f, 0.024f, 0.52f));

            var kinds = left.Kinds();
            var rows = (kinds.Count + 1) / 2;
            var hootTop = 140f + rows * 82f + 10f;
            var poppyTop = hootTop + 86f;
            var retryTop = poppyTop + 86f;
            var height = retryTop + 72f + 56f;
            var panel = Ui.Top(_ui.Image(_layer, t.panel, "Panel").rectTransform, 20, 130, PanelWidth, height);

            _ui.LabelIn(panel, $"OUT OF MOVES · LEVEL {number}", 12, t.muted, 0, 28, PanelWidth, 18, TextAnchor.MiddleCenter, Ui.Face.Mono);
            var close = left.Total <= 3;
            _ui.LabelIn(panel, close ? "So close." : "Not this time.", 40, t.ink, 0, 48, PanelWidth, 54, TextAnchor.MiddleCenter, Ui.Face.Serif);

            _ui.LabelIn(panel, "STILL ON THE BOARD", 11, t.muted, 22, 118, 250, 16, TextAnchor.MiddleLeft, Ui.Face.Mono);
            for (var i = 0; i < kinds.Count; i++)
            {
                var (kind, count) = kinds[i];
                var crate = kind == Goals.Kind.Crate;
                var caption = crate ? (count == 1 ? "crate" : "crates") : (count == 1 ? "boulder" : "boulders");
                var width = kinds.Count == 1 ? PanelWidth - 44 : TileWidth;
                var tile = Widgets.GoalTile(_ui, panel, 22 + i % 2 * (TileWidth + 10), 140 + i / 2 * 82, width, crate ? t.crate : t.stone, count, caption);
                if (count > 0) Motion.Add(tile, Motion.Kind.Pulse, 0.8f);
            }

            Widgets.Character(_ui, Ui.In(Ui.New("Hoot", panel), 22, hootTop, 64, 70), Who.Hoot, Mood.Sad);
            var hoot = Ui.In(Ui.New("HootSays", panel), 96, hootTop, 232, 74);
            Widgets.Bubble(_ui, hoot, "Hoot", Lines.HootAfterLoss(left.Crates, left.Stones), 14);
            _ui.PopIn(hoot, 0.4f, 0.4f);

            Widgets.Character(_ui, Ui.In(Ui.New("Poppy", panel), PanelWidth - 78, poppyTop, 56, 67), Who.Poppy, Mood.Talk);
            var poppy = Ui.In(Ui.New("PoppySays", panel), 22, poppyTop, 240, 70);
            Widgets.Bubble(_ui, poppy, "Poppy", "Again! I can feel it.", 14);
            _ui.PopIn(poppy, 0.4f, 1.1f);

            var retry = Widgets.Primary(_ui, panel, "Try again", 28, onRetry);
            Ui.In(retry.rectTransform, 22, retryTop, PanelWidth - 44, 72);
            Motion.Add(retry, Motion.Kind.Pulse, 0.5f);
            Ui.In(Widgets.TextLink(_ui, panel, "Back to home", onHome).rectTransform, 75, retryTop + 78, 200, 44);
            _ui.PopIn(panel);
        }
    }
}
