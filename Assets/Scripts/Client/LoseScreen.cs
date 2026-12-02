using System;
using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// Design screen 5, Close fail: shows how little was left (the "so close" moment that makes a
    /// player retry), Hoot and Poppy, and Try again, which skips the level popup to restart fast.
    /// </summary>
    public sealed class LoseScreen
    {
        readonly Ui _ui;
        readonly RectTransform _layer;

        public LoseScreen(Ui ui)
        {
            _ui = ui;
            _layer = ui.Layer("Lose");
        }

        public void Hide() => _layer.gameObject.SetActive(false);

        public void Show(Goals left, Action onRetry, Action onHome)
        {
            _ui.Clear(_layer);
            _layer.gameObject.SetActive(true);
            var t = _ui.Theme;
            _ui.Shade(_layer, new Color(0.16f, 0.1f, 0.06f, 0.5f));

            var panel = Ui.Top(_ui.Image(_layer, t.panel, "Panel").rectTransform, 22, 170, 346, 440);
            Widgets.Ribbon(_ui, panel, t.ribbonPurple, "Out of moves", t.purpleDark, 230);
            var close = left.Total <= 3;
            Ui.InCentre(_ui.Label(panel, close ? "So close!" : "Not this time!", 24, t.ink).rectTransform, 50, 300, 32);
            Ui.InCentre(_ui.Label(panel, "Only this was left on the board", 16, t.inkSoft).rectTransform, 84, 300, 22);

            var kinds = left.Kinds();
            const float w = 110f, gap = 14f;
            var x = (346 - (kinds.Count * w + (kinds.Count - 1) * gap)) / 2f;
            foreach (var (kind, count) in kinds)
            {
                Widgets.GoalTile(_ui, panel, x, 116, w, 96, kind == Goals.Kind.Crate ? t.crate : t.stone, count);
                x += w + gap;
            }

            Ui.In(Widgets.Character(_ui, panel, t.hoot, "Hoot").rectTransform, 12, 242, 56, 56);
            Widgets.Bubble(_ui, Ui.In(Ui.New("HootSays", panel), 70, 232, 100, 70), Lines.HootAfterLoss(left.Crates, left.Stones), 14);
            Widgets.Bubble(_ui, Ui.In(Ui.New("PoppySays", panel), 176, 232, 100, 70), "Again! I can feel it.", 14);
            Ui.In(Widgets.Character(_ui, panel, t.poppy, "Poppy").rectTransform, 278, 242, 56, 56);

            var retry = Widgets.GreenButton(_ui, panel, "Try again", 32, onRetry);
            Ui.In(retry.rectTransform, 22, 318, 302, 76);
            Motion.Add(retry, Motion.Kind.Pulse, 0.6f);

            var home = _ui.Button(panel, null, onHome, "Home");
            home.color = Color.clear;
            Ui.In(home.rectTransform, 73, 398, 200, 34);
            Ui.Stretch(_ui.Label(home.transform, "Back to the garden", 18, t.ink).rectTransform);
            _ui.PopIn(panel);
        }
    }
}
