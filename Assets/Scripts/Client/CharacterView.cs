using UnityEngine;
using UnityEngine.UI;

namespace BlastPuzzle.Client
{
    public enum Who { Poppy, Hoot }

    /// <summary>Poppy has happy, talk, cheer and worried; Hoot has happy, worried and sad.</summary>
    public enum Mood { Happy, Talk, Cheer, Worried, Sad }

    /// <summary>
    /// Poppy or Hoot, alive: blinks, glances around, talks, and moves the way the mood feels (a soft
    /// bob, a squashy hop, a nervous shiver, a sad droop). Frames come from tools/make_characters.py;
    /// the motion follows the design canvas's characters.css keyframes.
    /// </summary>
    public sealed class CharacterView : MonoBehaviour
    {
        public enum Frame { Open, Blink, LookLeft, LookRight, Shut }

        public static readonly string[] MoodNames = { "happy", "talk", "cheer", "worried", "sad" };
        public static readonly string[] FrameNames = { "open", "blink", "look_l", "look_r", "shut" };
        const int FrameCount = 5;

        const float BlinkEvery = 4.6f, BlinkFor = 0.12f;
        const float LookEvery = 7f;
        const float TalkStep = 0.18f;

        Sprite[] _frames;
        Image _body;
        RectTransform _bodyRect;
        RectTransform _shadow;
        Mood _mood;
        float _unit;     // design points per SVG unit, so motion scales with the character's size
        float _phase;

        public static int Index(Mood mood, Frame frame) => (int)mood * FrameCount + (int)frame;

        /// <summary>Builds the character into `box` (bottom-centred): its height is the box height.</summary>
        public static CharacterView Create(Ui ui, RectTransform box, Who who, Mood mood)
        {
            var shadow = ui.Image(box, ui.Theme.shadow, "Shadow").rectTransform;
            shadow.anchorMin = shadow.anchorMax = new Vector2(0.5f, 0f);
            shadow.pivot = new Vector2(0.5f, 0.5f);

            var body = ui.Image(box, null, who.ToString());
            body.preserveAspect = true;
            var r = body.rectTransform;
            r.anchorMin = new Vector2(0f, 0f);
            r.anchorMax = new Vector2(1f, 1f);
            r.offsetMin = r.offsetMax = Vector2.zero;
            r.pivot = new Vector2(0.5f, 0f);

            var view = box.gameObject.AddComponent<CharacterView>();
            view._frames = who == Who.Poppy ? ui.Theme.poppyFrames : ui.Theme.hootFrames;
            view._body = body;
            view._bodyRect = r;
            view._shadow = shadow;
            view._unit = box.rect.height / (who == Who.Poppy ? 240f : 220f);
            shadow.sizeDelta = new Vector2(box.rect.width * 0.5f, 8f * view._unit);
            shadow.anchoredPosition = new Vector2(0f, 4f * view._unit);
            view._phase = Random.value * 10f;
            view.Set(mood);
            return view;
        }

        public Mood Mood => _mood;

        public void Set(Mood mood)
        {
            _mood = Has(mood, Frame.Open) ? mood : Fallback();
            _body.sprite = SpriteFor(Frame.Open);
        }

        Mood Fallback() => Has(Mood.Happy, Frame.Open) ? Mood.Happy : Mood.Worried;

        bool Has(Mood mood, Frame frame)
        {
            var i = Index(mood, frame);
            return _frames != null && i < _frames.Length && _frames[i] != null;
        }

        Sprite SpriteFor(Frame frame) => Has(_mood, frame) ? _frames[Index(_mood, frame)] : _frames[Index(_mood, Frame.Open)];

        void Update()
        {
            var t = Time.time + _phase;
            _body.sprite = SpriteFor(PickFrame(t));
            Move(t);
        }

        Frame PickFrame(float t)
        {
            if (t % BlinkEvery < BlinkFor) return Frame.Blink;
            if (_mood == Mood.Talk && Mathf.FloorToInt(t / TalkStep) % 2 == 1) return Frame.Shut;
            var look = t % LookEvery / LookEvery;
            if (look > 0.36f && look < 0.55f) return Frame.LookRight;
            if (look > 0.61f && look < 0.80f) return Frame.LookLeft;
            return Frame.Open;
        }

        void Move(float t)
        {
            var lift = 0f;
            var squash = Vector2.one;
            var tilt = 0f;
            var x = 0f;
            switch (_mood)
            {
                case Mood.Cheer:
                    Hop(t % 1.6f / 1.6f, out lift, out squash, out tilt);
                    break;
                case Mood.Worried:
                    x = Mathf.Sin(t * 36f) * 1.2f;
                    tilt = Mathf.Sin(t * 36f) * 0.6f;
                    break;
                case Mood.Sad:
                    var droop = Mathf.Sin(Mathf.Clamp01(t % 3.4f / 3.4f / 0.45f) * Mathf.PI * 0.5f);
                    if (t % 3.4f / 3.4f > 0.6f) droop = Mathf.Cos((t % 3.4f / 3.4f - 0.6f) / 0.4f * Mathf.PI * 0.5f);
                    tilt = 5f * droop;
                    lift = -2f * droop;
                    break;
                default:
                    var b = (1f - Mathf.Cos(t / 2.6f * Mathf.PI * 2f)) / 2f;
                    lift = 5f * b;
                    squash = new Vector2(1f - 0.02f * b, 1f + 0.025f * b);
                    break;
            }
            _bodyRect.anchoredPosition = new Vector2(x * _unit, lift * _unit);
            _bodyRect.localScale = new Vector3(squash.x, squash.y, 1f);
            _bodyRect.localRotation = Quaternion.Euler(0f, 0f, tilt);
            var shrink = 1f - Mathf.Clamp01(lift / 22f) * 0.4f;
            _shadow.localScale = new Vector3(shrink, 1f, 1f);
        }

        /// <summary>The canvas's ch-hop keyframes: crouch, jump, land with a squash, rest.</summary>
        static void Hop(float k, out float lift, out Vector2 squash, out float tilt)
        {
            tilt = 0f;
            if (k < 0.10f) { var u = k / 0.10f; lift = 0f; squash = Vector2.Lerp(Vector2.one, new Vector2(1.08f, 0.9f), u); }
            else if (k < 0.30f) { var u = Tween.OutQuad((k - 0.10f) / 0.20f); lift = 22f * u; squash = Vector2.Lerp(new Vector2(1.08f, 0.9f), new Vector2(0.94f, 1.07f), u); }
            else if (k < 0.48f) { var u = Tween.InQuad((k - 0.30f) / 0.18f); lift = 22f * (1f - u); squash = Vector2.Lerp(new Vector2(0.94f, 1.07f), new Vector2(1.06f, 0.94f), u); }
            else if (k < 0.60f) { var u = (k - 0.48f) / 0.12f; lift = 0f; squash = Vector2.Lerp(new Vector2(1.06f, 0.94f), Vector2.one, u); }
            else { lift = 0f; squash = Vector2.one; }
        }
    }
}
