using System;
using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// Level cleared: "Hooray!", the star popping into its disc, what the win was worth, Poppy cheering
    /// her line, then Continue (to the garden tasks when a task is affordable) and a way home.
    /// </summary>
    public sealed class WinScreen
    {
        readonly Ui _ui;
        readonly RectTransform _layer;

        public WinScreen(Ui ui)
        {
            _ui = ui;
            _layer = ui.Layer("Win");
        }

        public void Hide() => _layer.gameObject.SetActive(false);

        /// <param name="onHome">null when Continue already goes home (then the text link is left out)</param>
        public void Show(int number, bool earnedStar, string outro, int movesLeft, int cleared, Action onContinue, Action onHome)
        {
            _ui.Clear(_layer);
            _layer.gameObject.SetActive(true);
            var t = _ui.Theme;

            var rays = Ui.Top(_ui.Image(_layer, t.rays, "Rays").rectTransform, -15, 68, 420, 420);
            Motion.Add(rays, Motion.Kind.Spin, 0.6f);
            var label = _ui.Label(_layer, $"LEVEL {number} CLEARED", 12, t.muted, TextAnchor.MiddleCenter, Ui.Face.Mono);
            Ui.Top(label.rectTransform, 0, 72, Ui.DesignWidth, 18);
            var title = _ui.Label(_layer, "Hooray!", 52, t.ink, TextAnchor.MiddleCenter, Ui.Face.Serif);
            Ui.Top(title.rectTransform, 0, 94, Ui.DesignWidth, 62);
            var halo = Ui.Top(_ui.Image(_layer, t.halo, "Halo").rectTransform, 81, 174, 228, 228);
            Motion.Add(halo, Motion.Kind.Spin, 1.6f);
            var disc = Ui.Top(_ui.Image(_layer, t.disc, "Disc").rectTransform, 95, 188, 200, 200);
            var star = Ui.In(_ui.Image(disc, t.starBig, "Star").rectTransform, 34, 34, 132, 132);
            _ui.PopIn(star, 0.6f, 0.2f);

            var reward = earnedStar ? "+1 star for the garden" : "Already restored";
            var pillWidth = earnedStar ? 228f : 180f;
            var pill = Ui.Top(_ui.Image(_layer, t.pillDark, "Reward").rectTransform, (Ui.DesignWidth - pillWidth) / 2f, 404, pillWidth, 40);
            Ui.Stretch(_ui.Label(pill, reward, 18, t.cream, TextAnchor.MiddleCenter, Ui.Face.SemiBold).rectTransform);

            Stat("MOVES LEFT", movesLeft.ToString(), 20);
            Stat("CLEARED", cleared.ToString(), 200);

            Widgets.Character(_ui, Ui.Top(Ui.New("Poppy", _layer), 22, 548, 96, 115), Who.Poppy, Mood.Cheer);
            var bubble = Ui.Top(Ui.New("PoppySays", _layer), 122, 572, 248, 92);
            Widgets.Bubble(_ui, bubble, "Poppy", outro, 15, cream: true);
            _ui.PopIn(bubble, 0.4f, 0.9f);

            var go = Widgets.Primary(_ui, _layer, "Continue", 28, onContinue);
            Ui.Bottom(go.rectTransform, 20, onHome != null ? 84 : 40, 350, 72);
            Motion.Add(go, Motion.Kind.Pulse, 0.5f);
            if (onHome != null) Ui.Bottom(Widgets.TextLink(_ui, _layer, "Back to home", onHome).rectTransform, 95, 34, 200, 44);
        }

        void Stat(string caption, string value, float x)
        {
            var t = _ui.Theme;
            var card = Ui.Top(_ui.Image(_layer, t.card, caption).rectTransform, x, 466, 170, 72);
            _ui.LabelIn(card, caption, 11, t.muted, 16, 12, 150, 16, TextAnchor.MiddleLeft, Ui.Face.Mono);
            _ui.LabelIn(card, value, 30, t.ink, 16, 28, 150, 36, TextAnchor.MiddleLeft, Ui.Face.Serif);
        }
    }
}
