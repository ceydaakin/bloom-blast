using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// The garden map: one patch per level along a winding path. A patch shows a bare tree until its
    /// level is won, then a leafy tree with flowers. Poppy waits on the next patch to play.
    /// </summary>
    public sealed class MapView : MonoBehaviour
    {
        const float Spacing = 2.1f;      // vertical distance between patches
        const float Sway = 1.5f;         // horizontal zig-zag of the path
        const float PoppySize = 1.4f;

        Theme _theme;
        readonly List<Patch> _patches = new List<Patch>();
        Transform _poppy;

        sealed class Patch
        {
            public Vector3 Position;
            public SpriteRenderer Tree;
            public SpriteRenderer Node;
            public Transform Flowers;
        }

        public float Height(int count) => (count - 1) * Spacing;

        public void Build(Theme theme, int patchCount)
        {
            _theme = theme;
            var path = new GameObject("Path").transform;
            path.SetParent(transform, false);
            for (var i = 0; i < patchCount; i++)
            {
                var pos = new Vector3((i % 2 == 0 ? -1 : 1) * Sway * (i == 0 ? 0.3f : 1f), i * Spacing - Height(patchCount) / 2f, 0f);
                if (i > 0) DrawPathDots(path, _patches[i - 1].Position, pos);

                var patch = new Patch { Position = pos };
                patch.Node = Make("Node", theme.node, pos, 1.0f, 2);
                // Tree on the outer side of the zig-zag, away from the path dots.
                var side = pos.x < 0f ? -1.35f : 1.35f;
                patch.Tree = Make("Tree", theme.treeBare, pos + new Vector3(side, 0.6f, 0f), 1.9f, 1);
                Make("Bush", theme.bush, pos + new Vector3(side * 0.55f, -0.55f, 0f), 1.2f, 1);
                patch.Flowers = new GameObject("Flowers").transform;
                patch.Flowers.SetParent(transform, false);
                patch.Flowers.localPosition = pos;
                for (var f = 0; f < 3; f++)
                {
                    var flower = Make("Flower", theme.flowers[(i + f) % theme.flowers.Length],
                        new Vector3(side * 0.45f + (f - 1) * 0.42f, -0.62f + (f % 2) * 0.12f, 0f), 0.7f, 3);
                    flower.transform.SetParent(patch.Flowers, false);
                }
                _patches.Add(patch);
            }
            _poppy = Make("Poppy", theme.poppy, Vector3.zero, PoppySize, 6).transform;
        }

        /// <summary>Shows patches before `cleared` as restored and puts Poppy on patch `current`.</summary>
        public void Show(int cleared, int current)
        {
            for (var i = 0; i < _patches.Count; i++)
            {
                var done = i < cleared;
                _patches[i].Tree.sprite = done ? _theme.treeBloom : _theme.treeBare;
                _patches[i].Flowers.gameObject.SetActive(done);
                _patches[i].Node.color = i == current ? Color.white : done ? new Color(1f, 1f, 1f, 0.9f) : new Color(0.75f, 0.75f, 0.75f, 0.8f);
            }
            _poppy.localPosition = _patches[current].Position + new Vector3(0f, 0.65f, 0f);
        }

        public Vector3 PatchPosition(int index) => transform.TransformPoint(_patches[index].Position);

        /// <summary>The patch just won comes alive: tree swaps to leafy, flowers pop up, Poppy hops on.</summary>
        public IEnumerator Bloom(int patch, int next)
        {
            var p = _patches[patch];
            p.Tree.sprite = _theme.treeBloom;
            var treeScale = p.Tree.transform.localScale;
            yield return Tween.Run(0.35f, Tween.OutBack, k => p.Tree.transform.localScale = treeScale * Mathf.Lerp(0.6f, 1f, k));
            p.Flowers.gameObject.SetActive(true);
            yield return Tween.Run(0.4f, Tween.OutBack, k => p.Flowers.localScale = Vector3.one * k);
            if (next == patch) yield break;

            var from = _poppy.localPosition;
            var to = _patches[next].Position + new Vector3(0f, 0.65f, 0f);
            yield return Tween.Run(0.6f, Tween.Linear, k =>
                _poppy.localPosition = Vector3.Lerp(from, to, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 1.2f);
            _patches[next].Node.color = Color.white;
        }

        void Update()
        {
            // Poppy bobs gently so the map never looks frozen.
            if (_poppy == null) return;
            var s = PoppySize / _theme.poppy.bounds.size.x;
            _poppy.localScale = new Vector3(s, s * (1f + Mathf.Sin(Time.time * 4f) * 0.04f), 1f);
        }

        void DrawPathDots(Transform parent, Vector3 from, Vector3 to)
        {
            const int dots = 5;
            for (var d = 1; d < dots; d++)
            {
                var dot = Make("Dot", _theme.node, Vector3.Lerp(from, to, d / (float)dots), 0.22f, 1);
                dot.transform.SetParent(parent, false);
                dot.color = new Color(1f, 0.95f, 0.75f, 0.9f);
            }
        }

        SpriteRenderer Make(string name, Sprite sprite, Vector3 local, float size, int order)
        {
            var sr = new GameObject(name).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform, false);
            sr.transform.localPosition = local;
            sr.sprite = sprite;
            sr.sortingOrder = order;
            var s = size / Mathf.Max(sprite.bounds.size.x, sprite.bounds.size.y);
            sr.transform.localScale = new Vector3(s, s, 1f);
            return sr;
        }
    }
}
