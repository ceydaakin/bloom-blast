using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// The UI kit, built in code from the design mockups (390 x 844 points). Positions use the
    /// design's own numbers: a 390-point column centred on screen, measured from the top or the bottom.
    /// Buttons are hit-tested here from PointerInput taps, so no EventSystem or input module is needed.
    /// </summary>
    public sealed class Ui : MonoBehaviour
    {
        public const float DesignWidth = 390f;
        public const float DesignHeight = 844f;
        const float SpriteScale = 3f;   // tools/make_ui.py draws at 3 sprite pixels per design point

        readonly List<(RectTransform rect, Action onTap)> _buttons = new List<(RectTransform, Action)>();

        public Theme Theme { get; private set; }
        public RectTransform Root { get; private set; }

        public static Ui Create(Theme theme, Transform parent)
        {
            var go = new GameObject("Ui", typeof(Canvas), typeof(CanvasScaler));
            go.transform.SetParent(parent, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(DesignWidth, DesignHeight);
            // Wider than the design (most screens): keep the full height. Narrower: keep the full width.
            var aspect = Screen.width / (float)Screen.height;
            scaler.matchWidthOrHeight = aspect >= DesignWidth / DesignHeight ? 1f : 0f;
            var ui = go.AddComponent<Ui>();
            ui.Theme = theme;
            ui.Root = (RectTransform)go.transform;
            return ui;
        }

        // ---- layout -------------------------------------------------------------------------------

        /// <summary>A full-screen layer; each screen builds into its own and hides it with SetActive.</summary>
        public RectTransform Layer(string name)
        {
            var r = New(name, Root);
            Stretch(r);
            return r;
        }

        /// <summary>Places r on the design column: x from its left edge, y down from the screen top.</summary>
        public static RectTransform Top(RectTransform r, float x, float y, float w, float h)
        {
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 1f);
            r.pivot = new Vector2(0f, 1f);
            r.sizeDelta = new Vector2(w, h);
            r.anchoredPosition = new Vector2(x - DesignWidth / 2f, -y);
            return r;
        }

        /// <summary>Like Top, but y is the distance from the screen bottom to the box's bottom edge.</summary>
        public static RectTransform Bottom(RectTransform r, float x, float y, float w, float h)
        {
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 0f);
            r.pivot = new Vector2(0f, 0f);
            r.sizeDelta = new Vector2(w, h);
            r.anchoredPosition = new Vector2(x - DesignWidth / 2f, y);
            return r;
        }

        /// <summary>Places r inside a parent box: x, y from the parent's top-left corner.</summary>
        public static RectTransform In(RectTransform r, float x, float y, float w, float h)
        {
            r.anchorMin = r.anchorMax = new Vector2(0f, 1f);
            r.pivot = new Vector2(0f, 1f);
            r.sizeDelta = new Vector2(w, h);
            r.anchoredPosition = new Vector2(x, -y);
            return r;
        }

        /// <summary>Centres r horizontally in its parent, y from the parent's top.</summary>
        public static RectTransform InCentre(RectTransform r, float y, float w, float h)
        {
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 1f);
            r.pivot = new Vector2(0.5f, 1f);
            r.sizeDelta = new Vector2(w, h);
            r.anchoredPosition = new Vector2(0f, -y);
            return r;
        }

        public static RectTransform Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
            return r;
        }

        // ---- widgets ------------------------------------------------------------------------------

        public static RectTransform New(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        /// <summary>An image; sliced sprites (panels, buttons) keep their corners at any size.</summary>
        public Image Image(Transform parent, Sprite sprite, string name = "Image")
        {
            var image = New(name, parent).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            if (sprite != null && sprite.border != Vector4.zero)
            {
                image.type = UnityEngine.UI.Image.Type.Sliced;
                image.pixelsPerUnitMultiplier = SpriteScale;
            }
            else
            {
                image.preserveAspect = true;
            }
            return image;
        }

        /// <summary>A plain colour rectangle (dim overlays).</summary>
        public Image Shade(Transform parent, Color colour)
        {
            var image = Image(parent, null, "Shade");
            image.color = colour;
            Stretch(image.rectTransform);
            return image;
        }

        public Text Label(Transform parent, string text, int size, Color colour, TextAnchor align = TextAnchor.MiddleCenter)
        {
            var label = New("Label", parent).gameObject.AddComponent<Text>();
            label.font = Theme.font;
            label.text = text;
            label.fontSize = size;
            label.color = colour;
            label.alignment = align;
            label.raycastTarget = false;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.lineSpacing = 0.95f;
            return label;
        }

        /// <summary>White title text with an ink edge and a drop below (the design's text-shadow).</summary>
        public static void Ink(Text label, Color edge, float width = 2f, float drop = 3f)
        {
            var outline = label.gameObject.AddComponent<Outline>();
            outline.effectColor = edge;
            outline.effectDistance = new Vector2(width, width);
            var shadow = label.gameObject.AddComponent<Shadow>();
            shadow.effectColor = edge;
            shadow.effectDistance = new Vector2(0f, -drop);
        }

        /// <summary>A label filling its parent, inset from the edges.</summary>
        public Text FillLabel(Transform parent, string text, int size, Color colour, float inset = 0f, float dropForShadow = 0f)
        {
            var label = Label(parent, text, size, colour);
            var r = Stretch(label.rectTransform);
            r.offsetMin = new Vector2(inset, inset + dropForShadow);
            r.offsetMax = new Vector2(-inset, -inset);
            return label;
        }

        /// <summary>A tappable sprite; put its label inside with FillLabel.</summary>
        public Image Button(Transform parent, Sprite sprite, Action onTap, string name = "Button")
        {
            var image = Image(parent, sprite, name);
            _buttons.Add((image.rectTransform, onTap));
            return image;
        }

        /// <summary>Destroys a layer's contents and forgets their buttons (screens rebuild on each show).</summary>
        public void Clear(RectTransform layer)
        {
            _buttons.RemoveAll(b => b.rect == null || b.rect.IsChildOf(layer));
            for (var i = layer.childCount - 1; i >= 0; i--) Destroy(layer.GetChild(i).gameObject);
        }

        /// <summary>Runs the topmost visible button under the tap. Returns false if the tap hit none.</summary>
        public bool TryTap(Vector2 screen)
        {
            for (var i = _buttons.Count - 1; i >= 0; i--)
            {
                var (rect, onTap) = _buttons[i];
                if (rect == null || !rect.gameObject.activeInHierarchy) continue;
                if (!RectTransformUtility.RectangleContainsScreenPoint(rect, screen, null)) continue;
                StartCoroutine(Press(rect));
                onTap();
                return true;
            }
            return false;
        }

        static IEnumerator Press(RectTransform rect)
        {
            yield return Tween.Run(0.15f, Tween.Linear, k =>
            {
                if (rect != null) rect.localScale = Vector3.one * (1f - 0.08f * Mathf.Sin(k * Mathf.PI));
            });
        }

        /// <summary>Pops a widget in: the scale overshoots and settles (easeOutBack).</summary>
        public void PopIn(Transform t, float time = 0.3f)
        {
            // Grow from the middle, not the corner the layout pivots on.
            if (t is RectTransform r && r.pivot != new Vector2(0.5f, 0.5f))
            {
                var shift = (new Vector2(0.5f, 0.5f) - r.pivot) * r.rect.size;
                r.pivot = new Vector2(0.5f, 0.5f);
                r.anchoredPosition += shift;
            }
            t.localScale = Vector3.zero;
            StartCoroutine(Tween.Run(time, Tween.OutBack, k => t.localScale = Vector3.one * k));
        }
    }
}
