// Unity 2D Editor Script for SpriteSheet Online (atlas-unity.json)
// Place in Assets/Editor/SpriteSheetOnlineImporter.cs (requires com.unity.2d.sprite).
// Full guide: https://spritesheetonline.com/guides/unity-godot-phaser-sprite-sheet-import?utm_source=github.com
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

public static class SpriteSheetOnlineImporter
{
    [Serializable] private class AtlasFile { public int pixelsPerUnit; public SpriteEntry[] sprites; }
    [Serializable] private class SpriteEntry { public string name; public RectData rect; public PivotData pivot; }
    [Serializable] private class RectData { public float x, y, width, height; }
    [Serializable] private class PivotData { public float x, y; }

    [MenuItem("Assets/SpriteSheet Online/Apply atlas-unity.json")]
    public static void ApplyAtlasFromSelection()
    {
        var tex = Selection.activeObject as Texture2D;
        if (tex == null) { Debug.LogError("Select spritesheet.png first."); return; }

        var texPath = AssetDatabase.GetAssetPath(tex);
        var jsonPath = Path.Combine(Path.GetDirectoryName(texPath)!, "atlas-unity.json");
        if (!File.Exists(jsonPath)) { Debug.LogError("Missing atlas-unity.json next to texture."); return; }

        var atlas = JsonUtility.FromJson<AtlasFile>(File.ReadAllText(jsonPath));
        var importer = (TextureImporter)AssetImporter.GetAtPath(texPath);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = atlas.pixelsPerUnit > 0 ? atlas.pixelsPerUnit : 100;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;

        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
        provider.InitSpriteEditorDataProvider();

        provider.SetSpriteRects(atlas.sprites.Select(s => new SpriteRect
        {
            name = s.name,
            rect = new Rect(s.rect.x, s.rect.y, s.rect.width, s.rect.height),
            alignment = SpriteAlignment.Custom,
            pivot = new Vector2(s.pivot.x, s.pivot.y),
            spriteID = GUID.Generate()
        }).ToArray());

        provider.Apply();
        importer.SaveAndReimport();
        Debug.Log($"Sliced {atlas.sprites.Length} frames with bottom-center pivots.");
    }
}
