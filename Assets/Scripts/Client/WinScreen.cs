using System;
using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>Design screen 4, Win: "Hooray!", the star earned (rays behind it), Poppy and Hoot, Continue.</summary>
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

        public void Show(int number, bool earnedStar, string outro, Action onContinue)
        {
            _ui.Clear(_layer);
            _layer.gameObject.SetActive(true);
            var t = _ui.Theme;
            _ui.Shade(_layer, new Color(1f, 0.96f, 0.84f, 0.85f));

            var rays = _ui.Image(_layer, t.rays, "Rays").rectTransform;
            rays.anchorMin = rays.anchorMax = new Vector2(0.5f, 1f);
            rays.pivot = new Vector2(0.5f, 0.5f);
            rays.sizeDelta = new Vector2(640, 640);
            rays.anchoredPosition = new Vector2(0, -280);
            Motion.Add(rays, Motion.Kind.Spin);

            var title = _ui.Label(_layer, "Hooray!", 52, t.starYellow);
            Ui.Ink(title, t.ink, 3f, 4f);
            Ui.Top(title.rectTransform, 0, 66, Ui.DesignWidth, 70);
            Ui.Top(_ui.Label(_layer, $"Level {number} complete", 22, t.ink).rectTransform, 0, 140, Ui.DesignWidth, 30);

            var star = Ui.Top(_ui.Image(_layer, t.star, "Star").rectTransform, 115, 196, 160, 160);
            _ui.PopIn(star, 0.5f);
            var reward = earnedStar ? "+1 star" : "Already restored";
            Ui.Top(_ui.Label(_layer, reward, 26, t.ink).rectTransform, 0, 364, Ui.DesignWidth, 36);

            var poppy = Ui.Top(Widgets.Character(_ui, _layer, t.poppy, "Poppy").rectTransform, 62, 440, 130, 130);
            poppy.localRotation = Quaternion.Euler(0, 0, 6);
            Motion.Add(poppy, Motion.Kind.Bob, 2f);
            var hoot = Ui.Top(Widgets.Character(_ui, _layer, t.hoot, "Hoot").rectTransform, 210, 470, 100, 100);
            hoot.localRotation = Quaternion.Euler(0, 0, -5);

            var bubble = Ui.Top(Ui.New("PoppySays", _layer), 30, 600, 330, 78);
            Widgets.Bubble(_ui, bubble, outro, 17).alignment = TextAnchor.MiddleCenter;

            var go = Widgets.GreenButton(_ui, _layer, "Continue", 34, onContinue);
            Ui.Bottom(go.rectTransform, 24, 56, 342, 80);
            Motion.Add(go, Motion.Kind.Pulse, 0.6f);
        }
    }
}
