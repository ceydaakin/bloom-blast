using UnityEngine;
using UnityEngine.UI;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// Screen-space UI built in code: the level bar (moves and goals), Poppy's speech bubble, the map
    /// title and the end-of-level banner. No buttons: a tap anywhere continues, so no input module is needed.
    /// </summary>
    public sealed class Hud : MonoBehaviour
    {
        Theme _theme;
        GameObject _levelBar;
        Text _level;
        Text _moves;
        Text _crates;
        Text _stones;
        GameObject _story;
        Text _storyText;
        Image _storyPoppy;
        GameObject _title;
        Text _hint;
        GameObject _banner;
        Text _bannerTitle;

        public void Build(Theme theme)
        {
            _theme = theme;
            var canvasGo = new GameObject("Hud", typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(transform, false);
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            var root = (RectTransform)canvasGo.transform;

            // Level bar: a bubble panel across the top.
            _levelBar = Panel(root, "LevelBar", new Vector2(0.5f, 1f), new Vector2(0, -150), new Vector2(980, 230)).gameObject;
            _level = MakeText(_levelBar.transform, 50, new Vector2(0.5f, 1f), new Vector2(0, -50), _theme.text);
            _moves = MakeText(_levelBar.transform, 84, new Vector2(0.5f, 0.5f), new Vector2(-220, -25), _theme.text);
            _crates = MakeGoal(_levelBar.transform, theme.crate, new Vector2(170, -25));
            _stones = MakeGoal(_levelBar.transform, theme.stone, new Vector2(350, -25));

            // Poppy's speech bubble along the bottom.
            _story = new GameObject("Story", typeof(RectTransform));
            _story.transform.SetParent(root, false);
            var storyRect = (RectTransform)_story.transform;
            storyRect.anchorMin = storyRect.anchorMax = new Vector2(0.5f, 0f);
            storyRect.anchoredPosition = new Vector2(0, 260);
            storyRect.sizeDelta = new Vector2(1000, 360);
            var bubble = Panel(storyRect, "Bubble", new Vector2(0.5f, 0.5f), new Vector2(110, 0), new Vector2(760, 330));
            _storyText = MakeText(bubble, 44, new Vector2(0.5f, 0.5f), new Vector2(0, 10), _theme.text);
            _storyText.rectTransform.sizeDelta = new Vector2(680, 250);
            _storyText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _storyText.verticalOverflow = VerticalWrapMode.Overflow;
            var tap = MakeText(bubble, 32, new Vector2(1f, 0f), new Vector2(-120, 40), new Color(0.6f, 0.45f, 0.35f));
            tap.text = "tap!";
            _storyPoppy = MakeImage(storyRect, theme.poppy, new Vector2(0.5f, 0.5f), new Vector2(-400, -10), new Vector2(260, 260));

            // Map title and hint.
            _title = MakeImage(root, theme.logo, new Vector2(0.5f, 1f), new Vector2(0, -230), new Vector2(860, 400)).gameObject;
            _hint = MakeText(root, 54, new Vector2(0.5f, 0f), new Vector2(0, 140), Color.white);
            _hint.gameObject.AddComponent<Outline>().effectColor = _theme.text;

            // Banner for "garden restored" / "out of moves".
            _banner = new GameObject("Banner", typeof(Image));
            _banner.transform.SetParent(root, false);
            var shade = _banner.GetComponent<Image>();
            shade.color = new Color(0f, 0f, 0f, 0.35f);
            shade.rectTransform.anchorMin = Vector2.zero;
            shade.rectTransform.anchorMax = Vector2.one;
            shade.rectTransform.offsetMin = shade.rectTransform.offsetMax = Vector2.zero;
            var card = Panel(_banner.transform, "Card", new Vector2(0.5f, 0.5f), new Vector2(0, 250), new Vector2(860, 260));
            _bannerTitle = MakeText(card, 76, new Vector2(0.5f, 0.5f), Vector2.zero, _theme.text);
            _banner.SetActive(false);

            ShowMap(false);
            HideStory();
        }

        public void ShowMap(bool on)
        {
            _title.SetActive(on);
            _hint.gameObject.SetActive(on);
            _levelBar.SetActive(!on);
        }

        public void SetHint(string text) => _hint.text = text;
        public void SetLevel(int number, string patch) => _level.text = $"Level {number} · {patch}";
        public void SetMoves(int moves) => _moves.text = $"{moves}";

        public void SetGoals(int crates, int stones)
        {
            _crates.text = $"{crates}";
            _stones.text = $"{stones}";
        }

        public void ShowStory(string line)
        {
            _storyText.text = line;
            _story.SetActive(true);
            StartCoroutine(Tween.Run(0.3f, Tween.OutBack, k => _story.transform.localScale = Vector3.one * k));
        }

        public void HideStory() => _story.SetActive(false);

        /// <summary>Poppy hops while she talks (and when she cheers).</summary>
        void Update()
        {
            if (_story.activeSelf)
                _storyPoppy.rectTransform.anchoredPosition = new Vector2(-400, -10 + Mathf.Abs(Mathf.Sin(Time.time * 5f)) * 22f);
        }

        public void ShowBanner(string title)
        {
            _bannerTitle.text = title;
            _banner.SetActive(true);
        }

        public void HideBanner() => _banner.SetActive(false);

        RectTransform Panel(Transform parent, string name, Vector2 anchor, Vector2 offset, Vector2 size)
        {
            var image = MakeImage(parent, _theme.bubble, anchor, offset, size);
            image.name = name;
            image.type = Image.Type.Sliced;
            image.preserveAspect = false;
            image.pixelsPerUnitMultiplier = 0.4f;   // thicker rounded corners at this canvas scale
            return image.rectTransform;
        }

        static Image MakeImage(Transform parent, Sprite sprite, Vector2 anchor, Vector2 offset, Vector2 size)
        {
            var image = new GameObject("Image", typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(parent, false);
            image.sprite = sprite;
            image.preserveAspect = true;
            var r = image.rectTransform;
            r.anchorMin = r.anchorMax = anchor;
            r.sizeDelta = size;
            r.anchoredPosition = offset;
            return image;
        }

        Text MakeText(Transform parent, int size, Vector2 anchor, Vector2 offset, Color colour)
        {
            var text = new GameObject("Text", typeof(Text)).GetComponent<Text>();
            text.transform.SetParent(parent, false);
            text.font = _theme.font;
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = colour;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            var rect = text.rectTransform;
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = new Vector2(900, size * 1.5f);
            rect.anchoredPosition = offset;
            return text;
        }

        Text MakeGoal(Transform parent, Sprite icon, Vector2 offset)
        {
            MakeImage(parent, icon, new Vector2(0.5f, 0.5f), offset + new Vector2(-45, 0), new Vector2(90, 90));
            var text = MakeText(parent, 60, new Vector2(0.5f, 0.5f), offset + new Vector2(55, 0), _theme.text);
            text.rectTransform.sizeDelta = new Vector2(110, 90);
            text.alignment = TextAnchor.MiddleLeft;
            return text;
        }
    }
}
