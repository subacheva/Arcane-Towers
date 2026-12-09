using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using ArcaneTowers.SakuraArt;

public static class ApplySakuraEnvironment
{
    private const string Base = "Assets/ArcaneTowers/SakuraArt/Textures/";
    private const string Materials = "Assets/ArcaneTowers/SakuraArt/GeneratedMaterials";

    [MenuItem("Arcane Towers/Sakura Art/Apply Environment To Open Scene")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Sakura Art", "Stop Play mode first.", "OK");
            return;
        }
        if (GameObject.Find("ArenaGround") == null || GameObject.Find("River") == null)
        {
            EditorUtility.DisplayDialog("Sakura Art", "Open BattleArena_Auto before applying this art pack.", "OK");
            return;
        }
        if (!AssetDatabase.IsValidFolder(Materials)) AssetDatabase.CreateFolder("Assets/ArcaneTowers/SakuraArt", "GeneratedMaterials");
        ApplyMaterial("ArenaGround", "GrassTile");
        ApplyMaterial("LeftLane", "StonePath");
        ApplyMaterial("RightLane", "StonePath");
        ApplyMaterial("River", "MagicWater0");
        ApplyMaterial("LeftBridge", "BridgeWood");
        ApplyMaterial("RightBridge", "BridgeWood");
        var previous = GameObject.Find("SakuraDecorations_Auto");
        if (previous != null) Object.DestroyImmediate(previous);
        var root = new GameObject("SakuraDecorations_Auto");
        // World XZ ground sprites are rotated to face the orthographic camera above the arena.
        for (int side = -1; side <= 1; side += 2)
            for (int j = 0; j < 5; j++)
                AddSprite(root, "SakuraTree", "SakuraTop", new Vector3(side * 8.1f, .37f, -12f + j * 6f), 1.35f);
        for (int side = -1; side <= 1; side += 2)
            for (int j = 0; j < 3; j++)
                AddSprite(root, "Lantern", "LanternTop", new Vector3(side * 7.1f, .42f, -8f + j * 8f), .8f);
        AddSprite(root, "Torii_Player", "ToriiTop", new Vector3(0, .42f, -14.1f), 1.1f);
        AddSprite(root, "Torii_Enemy", "ToriiTop", new Vector3(0, .42f, 14.1f), 1.1f);
        for (int i = 0; i < 6; i++)
        {
            float x = -7f + i * 2.8f;
            // Keep koi between bridge crossings; no collision or gameplay effect.
            var koi = AddSprite(root, "Koi_" + i, "Koi" + (i % 4), new Vector3(x, .26f, i % 2 == 0 ? -0.72f : .7f), .74f);
            var drift = koi.AddComponent<KoiDrift>();
            drift.phase = i * 1.37f;
            drift.range = .45f;
            drift.speed = .5f + (i % 3) * .1f;
        }
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Sakura Art", "Environment applied! Save with Ctrl+S. Your game mechanics were not changed.", "OK");
    }
    private static GameObject AddSprite(GameObject root, string name, string textureName, Vector3 position, float scale)
    {
        var texturePath = Base + textureName + ".png";
        var importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
        if (importer != null && (importer.textureType != TextureImporterType.Sprite || importer.filterMode != FilterMode.Point))
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 32f;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
        var go = new GameObject(name);
        go.transform.SetParent(root.transform, false);
        go.transform.position = position;
        go.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
        go.transform.localScale = Vector3.one * scale;
        var r = go.AddComponent<SpriteRenderer>();
        r.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(texturePath);
        r.sortingOrder = 10;
        return go;
    }
    private static void ApplyMaterial(string name, string texName)
    {
        var go = GameObject.Find(name);
        if (go == null) return;
        var renderer = go.GetComponent<Renderer>();
        if (renderer == null) return;
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(Base + texName + ".png");
        if (texture == null) return;
        var importer = AssetImporter.GetAtPath(Base + texName + ".png") as TextureImporter;
        if (importer != null && (importer.filterMode != FilterMode.Point || importer.wrapMode != TextureWrapMode.Repeat))
        {
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
        string matPath = Materials + "/" + texName + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            mat = new Material(shader);
            mat.name = texName;
            AssetDatabase.CreateAsset(mat, matPath);
        }
        mat.mainTexture = texture;
        mat.color = Color.white;
        renderer.sharedMaterial = mat;
        EditorUtility.SetDirty(renderer);
    }
}
