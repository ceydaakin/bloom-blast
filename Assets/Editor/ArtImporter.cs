using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace BlastPuzzle.Editor
{
    /// <summary>
    /// Every PNG under Assets/Art imports as a crisp single sprite; no hand-set import settings.
    /// Stretchable shapes (panels, buttons, the board frame) get their 9-slice border from
    /// Assets/Art/UI/slices.json, which tools/make_ui.py writes next to the sprites it draws.
    /// </summary>
    public sealed class ArtImporter : AssetPostprocessor
    {
        const string SlicesPath = "Assets/Art/UI/slices.json";

        [Serializable] sealed class Slice { public string file; public int[] border; }
        [Serializable] sealed class SliceList { public Slice[] items; }

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Art/")) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.spritePixelsPerUnit = 100;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;

            var border = BorderFor(assetPath.Substring("Assets/Art/".Length));
            if (border == null) return;
            importer.spriteBorder = new Vector4(border[0], border[1], border[2], border[3]);
            // A sliced SpriteRenderer needs a full-rect mesh; a tight mesh would cut the stretch region.
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
        }

        static int[] BorderFor(string file)
        {
            if (!File.Exists(SlicesPath)) return null;
            var list = JsonUtility.FromJson<SliceList>(File.ReadAllText(SlicesPath));
            foreach (var slice in list.items)
                if (slice.file == file)
                {
                    if (slice.border == null || slice.border.Length != 4)
                        throw new InvalidOperationException($"{SlicesPath}: {file} needs a 4-number border");
                    return slice.border;
                }
            return null;
        }
    }
}
