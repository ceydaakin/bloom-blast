using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>Idle life for UI pieces: a character's bob, a call-to-action's pulse, the win rays' spin.</summary>
    public sealed class Motion : MonoBehaviour
    {
        public enum Kind { Bob, Pulse, Spin, Worry }

        public Kind kind;
        public float amount = 1f;
        float _phase;
        Vector2 _home;
        RectTransform _rect;

        public static Motion Add(Component target, Kind kind, float amount = 1f)
        {
            var m = target.gameObject.AddComponent<Motion>();
            m.kind = kind;
            m.amount = amount;
            return m;
        }

        void OnEnable()
        {
            _rect = (RectTransform)transform;
            _home = _rect.anchoredPosition;
            _phase = Random.value * 10f;
        }

        void Update()
        {
            var t = Time.time + _phase;
            switch (kind)
            {
                case Kind.Bob:
                    _rect.anchoredPosition = _home + new Vector2(0f, Mathf.Abs(Mathf.Sin(t * 3f)) * 6f * amount);
                    break;
                case Kind.Pulse:
                    transform.localScale = Vector3.one * (1f + 0.04f * amount * Mathf.Sin(Time.time * 4f));
                    break;
                case Kind.Spin:
                    transform.localRotation = Quaternion.Euler(0f, 0f, -Time.time * 12f * amount);
                    break;
                case Kind.Worry:
                    transform.localRotation = Quaternion.Euler(0f, 0f, -8f + Mathf.Sin(t * 18f) * 3f * amount);
                    break;
            }
        }
    }
}
