using UnityEditor;

namespace BlastPuzzle.Editor
{
    /// <summary>Every PNG under Assets/Art imports as a crisp single sprite; no hand-set import settings.</summary>
    public sealed class ArtImporter : AssetPostprocessor
    {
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
            // The speech bubble and board frame stretch: keep their rounded corners (9-slice).
            if (assetPath.EndsWith("UI/bubble.png")) importer.spriteBorder = new UnityEngine.Vector4(16, 16, 16, 16);
        }
    }
}
