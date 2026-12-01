using BlastPuzzle.Core;
using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>All art, sound and colours in one asset, so a reskin never touches code.</summary>
    [CreateAssetMenu(menuName = "Blast Puzzle/Theme")]
    public sealed class Theme : ScriptableObject
    {
        [Header("Tiles")]
        public Sprite red;
        public Sprite green;
        public Sprite blue;
        public Sprite yellow;
        public Sprite rocket;
        public Sprite crate;
        public Sprite stone;
        public Sprite cell;

        [Header("World")]
        public Sprite poppy;
        public Sprite background;
        public Sprite cloud1;
        public Sprite cloud2;
        public Sprite treeBare;
        public Sprite treeBloom;
        public Sprite bush;
        public Sprite[] flowers;

        [Header("UI")]
        public Sprite bubble;
        public Sprite node;
        public Sprite star;
        public Sprite logo;
        public Font font;

        [Header("Effects")]
        public Material particleMaterial;

        [Header("Audio")]
        public AudioClip pop;
        public AudioClip rocketSound;
        public AudioClip crateBreak;
        public AudioClip invalid;
        public AudioClip win;
        public AudioClip lose;

        [Header("Colours")]
        public Color sky = new Color(0.82f, 0.93f, 0.98f);
        public Color cellTint = new Color(0.72f, 0.56f, 0.42f, 0.92f);   // warm soil
        public Color text = new Color(0.33f, 0.22f, 0.15f);

        public Sprite SpriteFor(TileKind kind)
        {
            switch (kind)
            {
                case TileKind.Red: return red;
                case TileKind.Green: return green;
                case TileKind.Blue: return blue;
                case TileKind.Yellow: return yellow;
                case TileKind.RocketH:
                case TileKind.RocketV: return rocket;
                case TileKind.Crate: return crate;
                case TileKind.Stone: return stone;
                default: return null;
            }
        }

        public static Color ParticleColour(TileKind kind)
        {
            switch (kind)
            {
                case TileKind.Red: return new Color(0.95f, 0.3f, 0.3f);
                case TileKind.Green: return new Color(0.55f, 0.85f, 0.25f);
                case TileKind.Blue: return new Color(0.25f, 0.7f, 1f);
                case TileKind.Yellow: return new Color(1f, 0.85f, 0.2f);
                case TileKind.Crate: return new Color(0.95f, 0.55f, 0.2f);
                case TileKind.Stone: return new Color(0.85f, 0.85f, 0.85f);
                default: return new Color(1f, 0.6f, 0.85f);
            }
        }
    }
}
