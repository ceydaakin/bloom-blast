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
        public Sprite crateTough;
        public Sprite stone;
        public Sprite cell;
        public Sprite frame;

        [Header("World")]
        public Sprite poppy;
        public Sprite hoot;
        public Sprite background;
        public Sprite cloud1;
        public Sprite cloud2;
        public Sprite treeBare;
        public Sprite treeBloom;
        public Sprite bush;
        public Sprite fence;
        public Sprite[] flowers;

        [Header("UI kit (tools/make_ui.py, from the design tokens)")]
        public Sprite panel;
        public Sprite card;
        public Sprite goalTile;
        public Sprite bubble;
        public Sprite buttonGreen;
        public Sprite buttonYellow;
        public Sprite badgePink;
        public Sprite ribbonPink;
        public Sprite ribbonPurple;
        public Sprite track;
        public Sprite trackFill;
        public Sprite closeButton;
        public Sprite iconPause;
        public Sprite iconBack;
        public Sprite iconClose;
        public Sprite iconCheck;
        public Sprite rays;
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
        public Color sky = new Color32(0xcd, 0xeb, 0xfa, 0xff);
        public Color cellTint = new Color32(0xd9, 0xb9, 0x8f, 0xff);
        public Color ink = new Color32(0x5a, 0x3a, 0x26, 0xff);
        public Color inkSoft = new Color32(0x8a, 0x6a, 0x52, 0xff);
        public Color greenDark = new Color32(0x3e, 0x7a, 0x26, 0xff);
        public Color pinkDark = new Color32(0x8a, 0x35, 0x53, 0xff);
        public Color purpleDark = new Color32(0x4a, 0x3b, 0x78, 0xff);
        public Color starYellow = new Color32(0xff, 0xd2, 0x3f, 0xff);

        public Sprite SpriteFor(Tile tile) =>
            tile.Kind == TileKind.Crate && tile.Hp > 1 ? crateTough : SpriteFor(tile.Kind);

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
