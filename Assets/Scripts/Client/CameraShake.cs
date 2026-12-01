using System.Collections;
using UnityEngine;

namespace BlastPuzzle.Client
{
    public sealed class CameraShake : MonoBehaviour
    {
        Vector3 _rest;
        Coroutine _running;

        void Awake() => _rest = transform.localPosition;

        public void Shake(float time, float strength)
        {
            if (_running != null) StopCoroutine(_running);
            _running = StartCoroutine(Run(time, strength));
        }

        IEnumerator Run(float time, float strength)
        {
            yield return Tween.Run(time, Tween.Linear,
                k => transform.localPosition = _rest + (Vector3)(Random.insideUnitCircle * strength * (1f - k)));
            transform.localPosition = _rest;
            _running = null;
        }
    }
}
