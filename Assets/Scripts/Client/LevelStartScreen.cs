using System;
using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>Design screen 2, Level start: what to clear, how many moves, Poppy's tip, Play.</summary>
    public sealed class LevelStartScreen
    {
        readonly Ui _ui;
        readonly RectTransform _layer;

        public LevelStartScreen(Ui ui)
        {
            _ui = ui;
            _layer = ui.Layer("LevelStart");
        }

        public void Hide() => _layer.gameObject.SetActive(false);

        public void Show(int number, string area, Goals goals, int moves, string tip, Action onPlay, Action onClose)
        {
            _ui.Clear(_layer);
            _layer.gameObject.SetActive(true);
            var t = _ui.Theme;
            _ui.Shade(_layer, new Color(0.16f, 0.1f, 0.06f, 0.45f));

            var panel = Ui.Top(_ui.Image(_layer, t.panel, "Panel").rectTransform, 22, 150, 346, 486);
            Widgets.Ribbon(_ui, panel, t.ribbonPink, $"Level {number}", t.pinkDark, 170);
            Ui.InCentre(_ui.Label(panel, area.ToUpperInvariant(), 15, t.inkSoft).rectTransform, 48, 300, 20);
            Ui.InCentre(_ui.Label(panel, "Clear these to win", 22, t.ink).rectTransform, 70, 300, 30);
            GoalRow(panel, goals, 112, 120, 110);

            var movesLabel = _ui.Label(panel, $"<color=#e5668f>{moves}</color> moves", 22, t.ink);
            movesLabel.supportRichText = true;
            Ui.InCentre(movesLabel.rectTransform, 234, 300, 30);

            Ui.In(Widgets.Character(_ui, panel, t.poppy, "Poppy").rectTransform, 22, 290, 66, 66);
            Widgets.Bubble(_ui, Ui.In(Ui.New("Tip", panel), 94, 274, 228, 98), tip, 14);

            var play = Widgets.GreenButton(_ui, panel, "Play", 34, onPlay);
            Ui.In(play.rectTransform, 22, 386, 302, 80);
            Motion.Add(play, Motion.Kind.Pulse, 0.6f);

            var close = _ui.Button(_layer, t.closeButton, onClose, "Close");
            Ui.Top(close.rectTransform, 328, 126, 46, 46);
            var x = _ui.Image(close.transform, t.iconClose, "X").rectTransform;
            x.anchorMin = x.anchorMax = x.pivot = new Vector2(0.5f, 0.5f);
            x.sizeDelta = new Vector2(20, 20);
            _ui.PopIn(panel);
        }

        /// <summary>One tile per obstacle kind the level has, centred in the panel.</summary>
        void GoalRow(RectTransform panel, Goals goals, float y, float w, float h)
        {
            var t = _ui.Theme;
            var kinds = goals.Kinds();
            const float gap = 14f;
            var x = (346 - (kinds.Count * w + (kinds.Count - 1) * gap)) / 2f;
            foreach (var (icon, count) in kinds)
            {
                Widgets.GoalTile(_ui, panel, x, y, w, h, icon == Goals.Kind.Crate ? t.crate : t.stone, count);
                x += w + gap;
            }
        }
    }
}
