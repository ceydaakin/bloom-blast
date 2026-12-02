using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>Idle life for UI pieces: a call-to-action's pulse, the win rays' spin, a swaying tree.
    /// Characters have their own CharacterView.</summary>
    public sealed class Motion : MonoBehaviour
    {
        public enum Kind { Pulse, Spin, Sway }

        public Kind kind;
        public float amount = 1f;
        float _phase;
        Vector2 _home;
        RectTransform _rect;

        public static Motion Add(Component target, Kind kind, float amount = 1f)
        {
            if (target.transform is RectTransform r) Ui.CentrePivot(r);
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
                case Kind.Pulse:
                    transform.localScale = Vector3.one * (1f + 0.04f * amount * Mathf.Sin(Time.time * 4f));
                    break;
                case Kind.Spin:
                    transform.localRotation = Quaternion.Euler(0f, 0f, -Time.time * 12f * amount);
                    break;
                case Kind.Sway:
                    transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 4.5f) * 5.5f * amount);
                    break;
            }
        }
    }
}
