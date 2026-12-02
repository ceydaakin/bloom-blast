using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>The garden behind everything: the sky and sand hills (tools/make_ui.py) covering the camera, and two drifting clouds.</summary>
    public sealed class Backdrop : MonoBehaviour
    {
        const float CloudSpeed = 0.25f;

        Camera _camera;
        SpriteRenderer _background;
        Transform[] _clouds;

        public void Build(Theme theme, Camera camera)
        {
            _camera = camera;
            _background = Make("Background", theme.backdrop, -20);
            _clouds = new[] { Make("Cloud", theme.cloud1, -19).transform, Make("Cloud", theme.cloud2, -19).transform };
            Fit();
        }

        /// <summary>Call after the camera's size or position changes.</summary>
        public void Fit()
        {
            var h = _camera.orthographicSize * 2f;
            var w = h * _camera.aspect;
            var size = _background.sprite.bounds.size;
            var scale = Mathf.Max(w / size.x, h / size.y);   // cover, like CSS background-size: cover
            var centre = _camera.transform.position;
            transform.position = new Vector3(centre.x, centre.y, 0f);
            _background.transform.localScale = new Vector3(scale, scale, 1f);
            for (var i = 0; i < _clouds.Length; i++)
            {
                _clouds[i].localPosition = new Vector3(-w * 0.3f + i * w * 0.55f, h * (0.38f - i * 0.08f), 0f);
                _clouds[i].localScale = Vector3.one * scale * 0.8f;
            }
        }

        void Update()
        {
            if (_clouds == null) return;
            var halfWidth = _camera.orthographicSize * _camera.aspect + 2f;
            foreach (var cloud in _clouds)
            {
                var p = cloud.localPosition;
                p.x += CloudSpeed * Time.deltaTime;
                if (p.x > halfWidth) p.x = -halfWidth;
                cloud.localPosition = p;
            }
        }

        SpriteRenderer Make(string name, Sprite sprite, int order)
        {
            var sr = new GameObject(name).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform, false);
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }
    }
}
