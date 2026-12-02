using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// The current area as a little diorama. Each of the area's five tasks swaps a "storm" prop for a
    /// restored one (crates become a path of flowers, a bare tree blooms, a fence goes up), so every
    /// star spent changes the picture. Sizes are fractions of the box, so the same scene fits the
    /// home screen and the task card.
    /// </summary>
    public static class GardenScene
    {
        // One prop: shown while the task is not done (before) or once it is (after).
        // x, y: centre and bottom as fractions of the box; w: width as a fraction of the box width.
        readonly struct Prop
        {
            public readonly int Task;
            public readonly bool After;
            public readonly int Art;
            public readonly float X, Y, W;
            public Prop(int task, bool after, int art, float x, float y, float w)
            {
                Task = task; After = after; Art = art; X = x; Y = y; W = w;
            }
        }

        const int Crate = 0, Stone = 1, TreeBare = 2, TreeBloom = 3, Bush = 4, Fence = 5, FlowerA = 6, FlowerB = 7, FlowerC = 8;

        static readonly Prop[] Props =
        {
            // task 0: clear the storm's crates -> a flower path
            new Prop(0, false, Crate, 0.42f, 0.06f, 0.10f), new Prop(0, false, Crate, 0.53f, 0.04f, 0.09f),
            new Prop(0, true, FlowerA, 0.40f, 0.05f, 0.08f), new Prop(0, true, FlowerB, 0.50f, 0.04f, 0.07f),
            new Prop(0, true, FlowerC, 0.60f, 0.05f, 0.08f),
            // task 1: the big tree blooms
            new Prop(1, false, TreeBare, 0.17f, 0.10f, 0.26f), new Prop(1, true, TreeBloom, 0.17f, 0.10f, 0.32f),
            // task 2: a flower bed
            new Prop(2, true, FlowerB, 0.08f, 0.04f, 0.09f), new Prop(2, true, FlowerC, 0.17f, 0.03f, 0.09f),
            new Prop(2, true, FlowerA, 0.26f, 0.04f, 0.09f),
            // task 3: a boulder gives way to a fence
            new Prop(3, false, Stone, 0.86f, 0.06f, 0.16f), new Prop(3, true, Fence, 0.78f, 0.06f, 0.20f),
            new Prop(3, true, Fence, 0.95f, 0.06f, 0.20f),
            // task 4: the far tree blooms and a bush fills the corner
            new Prop(4, false, TreeBare, 0.80f, 0.14f, 0.17f), new Prop(4, true, TreeBloom, 0.80f, 0.14f, 0.22f),
            new Prop(4, true, Bush, 0.66f, 0.05f, 0.20f),
        };

        /// <summary>Fills `box` with the scene for `done` finished tasks; `popTask`'s new props pop in.</summary>
        public static void Build(Ui ui, RectTransform box, int done, int popTask = -1)
        {
            for (var i = box.childCount - 1; i >= 0; i--) Object.Destroy(box.GetChild(i).gameObject);
            var art = Art(ui.Theme);
            var size = box.rect.size;
            foreach (var p in Props)
            {
                var isDone = p.Task < done;
                if (p.After != isDone) continue;
                var sprite = art[p.Art];
                var image = ui.Image(box, sprite, "Prop");
                var w = p.W * size.x;
                var h = w * sprite.rect.height / sprite.rect.width;
                // Tall, thin art (the bare tree is 35 x 134) would tower over the screen: cap it at the box height.
                if (h > size.y)
                {
                    w *= size.y / h;
                    h = size.y;
                }
                var r = image.rectTransform;
                r.anchorMin = r.anchorMax = new Vector2(p.X, p.Y);
                r.pivot = new Vector2(0.5f, 0f);
                r.sizeDelta = new Vector2(w, h);
                r.anchoredPosition = Vector2.zero;
                if (p.Task == popTask) ui.PopIn(r, 0.45f);
            }
        }

        static List<Sprite> Art(Theme t) => new List<Sprite>
        {
            t.crate, t.stone, t.treeBare, t.treeBloom, t.bush, t.fence, t.flowers[0], t.flowers[1], t.flowers[2],
        };
    }
}
