using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// The prologue, a storybook page in three panels, shown before a brand new garden's first Home:
    /// the storm at night, Hoot's despair the morning after, and Poppy's promise that each win earns a
    /// star and each star fixes one thing. That promise is the game's core loop, told as story.
    /// </summary>
    public sealed class PrologueScreen
    {
        const float PanelWidth = 358f, PanelHeight = 196f;

        readonly Ui _ui;
        readonly RectTransform _layer;

        public PrologueScreen(Ui ui)
        {
            _ui = ui;
            _layer = ui.Layer("Prologue");
        }

        public void Hide() => _layer.gameObject.SetActive(false);

        public void Show(Action onDone)
        {
            _ui.Clear(_layer);
            _layer.gameObject.SetActive(true);
            var t = _ui.Theme;
            Widgets.Page(_ui, _layer, t.cream);

            Ui.Top(_ui.Label(_layer, "PROLOGUE", 12, t.muted, TextAnchor.MiddleLeft, Ui.Face.Mono).rectTransform, 20, 28, 200, 18);
            Ui.Top(_ui.Label(_layer, "The night of the storm", 30, t.ink, TextAnchor.MiddleLeft, Ui.Face.Serif).rectTransform, 20, 46, 350, 44);

            Storm(Panel(112, t.storm));
            Morning(Panel(318, t.morning));
            Promise(Panel(524, t.sunrise));

            var go = Widgets.Primary(_ui, _layer, "Let's fix the garden", 26, onDone);
            Ui.Bottom(go.rectTransform, 20, 34, 350, 72);
            Motion.Add(go, Motion.Kind.Pulse, 0.5f);
        }

        RectTransform Panel(float y, Sprite backdrop)
        {
            var frame = Ui.Top(_ui.Image(_layer, _ui.Theme.card, "Panel").rectTransform, 16, y, PanelWidth, PanelHeight);
            var inner = Ui.In(Ui.New("Inner", frame), 1, 1, PanelWidth - 2, PanelHeight - 5);
            inner.gameObject.AddComponent<RectMask2D>();
            var bg = _ui.Image(inner, backdrop, "Backdrop");
            bg.preserveAspect = false;
            Ui.Stretch(bg.rectTransform);
            return inner;
        }

        void Storm(RectTransform panel)
        {
            var t = _ui.Theme;
            var tree = Ui.In(_ui.Image(panel, t.stormTree, "Tree").rectTransform, 32, 52, 88, 104);
            Motion.Add(tree, Motion.Kind.Sway, 1.3f);
            var fx = panel.gameObject.AddComponent<StormFx>();
            fx.crates = new[]
            {
                Ui.In(_ui.Image(panel, t.crate, "Crate").rectTransform, -40, 70, 30, 30),
                Ui.In(_ui.Image(panel, t.crate, "Crate").rectTransform, -40, 112, 24, 24),
            };
            fx.rain = new[] { Rain(panel), Rain(panel) };
            var flash = _ui.Image(panel, null, "Flash");
            Ui.Stretch(flash.rectTransform);
            flash.color = Color.clear;
            fx.flash = flash;
            fx.width = PanelWidth;
            fx.height = PanelHeight;
            var caption = Ui.In(Ui.New("Caption", panel), 12, PanelHeight - 58, PanelWidth - 26, 44);
            var label = Widgets.Bubble(_ui, caption, null, "A storm swept through the garden overnight.", 15, cream: true);
            label.transform.parent.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.94f);
        }

        /// <summary>A sheet of rain a little wider than the panel, so its slant never shows an edge.</summary>
        RectTransform Rain(RectTransform panel)
        {
            var rain = _ui.Image(panel, _ui.Theme.rain, "Rain");
            rain.preserveAspect = false;
            return Ui.In(rain.rectTransform, -60, 0, PanelWidth + 120, PanelHeight);
        }

        void Morning(RectTransform panel)
        {
            var t = _ui.Theme;
            Ui.In(_ui.Image(panel, t.crate, "Crate").rectTransform, 36, 96, 32, 32).localRotation = Quaternion.Euler(0, 0, 12);
            Ui.In(_ui.Image(panel, t.crate, "Crate").rectTransform, 20, 124, 38, 38);
            Ui.In(_ui.Image(panel, t.crate, "Crate").rectTransform, 54, 130, 34, 34);
            Ui.In(_ui.Image(panel, t.stone, "Stone").rectTransform, 92, 136, 30, 30);
            Widgets.Character(_ui, Ui.In(Ui.New("Hoot", panel), 250, 82, 92, 101), Who.Hoot, Mood.Worried);
            var bubble = Ui.In(Ui.New("HootSays", panel), 12, 12, 230, 74);
            Widgets.Bubble(_ui, bubble, "Hoot", "Hoo! Crates on the path, rocks in the beds, boxes in the pond. It's ruined!", 14);
            _ui.PopIn(bubble, 0.4f, 0.6f);
        }

        void Promise(RectTransform panel)
        {
            var t = _ui.Theme;
            var rays = Ui.In(_ui.Image(panel, t.rays, "Rays").rectTransform, -80, -70, 300, 300);
            Motion.Add(rays, Motion.Kind.Spin, 0.5f);
            Widgets.Character(_ui, Ui.In(Ui.New("Poppy", panel), 14, 56, 112, 134), Who.Poppy, Mood.Cheer);
            var bubble = Ui.In(Ui.New("PoppySays", panel), 136, 20, 208, 98);
            Widgets.Bubble(_ui, bubble, "Poppy",
                "Nothing is ruined, Hoot. Every level we win earns a star, and every star fixes one thing.", 14);
            _ui.PopIn(bubble, 0.4f, 1.2f);
        }

        /// <summary>The storm panel's weather: falling rain, lightning flashes, crates tumbling past.</summary>
        sealed class StormFx : MonoBehaviour
        {
            public RectTransform[] crates;
            public RectTransform[] rain;
            public Image flash;
            public float width, height;

            void Update()
            {
                var time = Time.time;
                for (var i = 0; i < rain.Length; i++)
                {
                    var fall = (time * 240f + i * height) % (height * 2f) - height;
                    rain[i].anchoredPosition = new Vector2(-60f - fall * 0.3f, -fall);
                }
                // Two quick flashes every five seconds, like the canvas's keyframes.
                var k = time % 5f / 5f;
                var on = k > 0.86f && k < 0.88f || k > 0.90f && k < 0.92f;
                flash.color = new Color(0.99f, 0.96f, 0.92f, on ? 0.55f : 0f);
                for (var i = 0; i < crates.Length; i++)
                {
                    var period = i == 0 ? 2.6f : 3.4f;
                    var p = (time + i * 1.1f) % period / period;
                    var c = crates[i];
                    c.anchoredPosition = new Vector2(-40f + (width + 80f) * p, -(i == 0 ? 70f : 112f) - 40f * p + 30f * Mathf.Sin(p * Mathf.PI));
                    c.localRotation = Quaternion.Euler(0f, 0f, -540f * p);
                }
            }
        }
    }
}
