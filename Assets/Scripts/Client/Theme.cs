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

        [Header("Characters (tools/make_characters.py), indexed by CharacterView.Index")]
        public Sprite[] poppyFrames;
        public Sprite[] hootFrames;

        [Header("World")]
        public Sprite backdrop;
        public Sprite cloud1;
        public Sprite cloud2;
        public Sprite treeBare;
        public Sprite treeBloom;
        public Sprite bush;
        public Sprite fence;
        public Sprite[] flowers;

        [Header("Story (tools/make_ui.py)")]
        public Sprite storm;
        public Sprite stormTree;
        public Sprite morning;
        public Sprite sunrise;
        public Sprite rain;
        public Sprite journeyPath;

        [Header("UI kit (tools/make_ui.py, from the design tokens)")]
        public Sprite panel;
        public Sprite card;
        public Sprite tile;
        public Sprite bubble;
        public Sprite bubbleCream;
        public Sprite pill;
        public Sprite button;
        public Sprite pillDark;
        public Sprite pillOutline;
        public Sprite pip;
        public Sprite scene;
        public Sprite shadow;
        public Sprite halo;
        public Sprite disc;
        public Sprite iconPause;
        public Sprite iconBack;
        public Sprite iconClose;
        public Sprite iconCheck;
        public Sprite iconLock;
        public Sprite iconMoves;
        public Sprite rays;
        public Sprite star;
        public Sprite starWhite;
        public Sprite starBig;

        [Header("Fonts (Google Fonts, OFL)")]
        public Font sans;
        public Font sansSemiBold;
        public Font sansBold;
        public Font serif;
        public Font mono;

        [Header("Effects")]
        public Material particleMaterial;

        [Header("Audio")]
        public AudioClip pop;
        public AudioClip rocketSound;
        public AudioClip crateBreak;
        public AudioClip invalid;
        public AudioClip win;
        public AudioClip lose;

        [Header("Colours (design tokens)")]
        public Color sky = new Color32(0xc4, 0xd5, 0xe3, 0xff);
        public Color ink = new Color32(0x2e, 0x20, 0x06, 0xff);
        public Color muted = new Color32(0x6b, 0x64, 0x57, 0xff);
        public Color cream = new Color32(0xfb, 0xf0, 0xdc, 0xff);
        public Color orange = new Color32(0xf3, 0x46, 0x12, 0xff);
        public Color cellLight = new Color32(0xf6, 0xec, 0xd8, 0xff);
        public Color cellDark = new Color32(0xef, 0xe2, 0xc8, 0xff);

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
