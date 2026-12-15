using UnityEngine;
using UnityEditor;
using System.IO;

public class SoupIconGenerator
{
    [MenuItem("Tools/Generate Soup Icon")]
    public static void GenerateIcon()
    {
        GameObject prefab = Selection.activeObject as GameObject;

        if (prefab == null)
        {
            Debug.LogError("Please select a soup prefab.");
            return;
        }

        Texture2D preview = AssetPreview.GetAssetPreview(prefab);

        if (preview == null)
        {
            Debug.LogWarning("Preview is loading. Try again.");
            return;
        }

        Texture2D transparent = new Texture2D(
            preview.width,
            preview.height,
            TextureFormat.RGBA32,
            false
        );

        Color background = preview.GetPixel(0, 0);

        for (int y = 0; y < preview.height; y++)
        {
            for (int x = 0; x < preview.width; x++)
            {
                Color pixel = preview.GetPixel(x, y);

                float difference =
                    Mathf.Abs(pixel.r - background.r) +
                    Mathf.Abs(pixel.g - background.g) +
                    Mathf.Abs(pixel.b - background.b);

                if (difference < 0.08f)
                {
                    pixel.a = 0;
                }

                transparent.SetPixel(x, y, pixel);
            }
        }

        transparent.Apply();

        string folder = "Assets/UI/SoupIcons";
        Directory.CreateDirectory(folder);

        string path = folder + "/" + prefab.name + ".png";

        File.WriteAllBytes(path, transparent.EncodeToPNG());

        AssetDatabase.Refresh();

        TextureImporter importer =
            AssetImporter.GetAtPath(path) as TextureImporter;

        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency = true;
            importer.textureCompression =
                TextureImporterCompression.Uncompressed;

            importer.SaveAndReimport();
        }

        Object.DestroyImmediate(transparent);

        Debug.Log("Soup icon generated: " + path);
    }
}