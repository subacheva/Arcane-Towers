using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class InstallSakuraGraphics
{
    private const string Path = "Assets/ArcaneTowers/SakuraGraphics/Resources/";

    [MenuItem("Arcane Towers/Sakura Graphics/Install Unit Sprites (Safe)")]
    public static void Install()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Sakura Graphics", "Stop Play first.", "OK");
            return;
        }
        ArcaneGame game = Object.FindFirstObjectByType<ArcaneGame>();
        if (!game)
        {
            EditorUtility.DisplayDialog("Sakura Graphics", "ArcaneGame not found in the open scene. Nothing changed.", "OK");
            return;
        }
        // Archers use the final full-body Ally/Enemy artwork, never legacy sprites.
        foreach (string side in new[] { "Ally", "Enemy" })
        {
            string archerPath = "Assets/ArcaneTowers/SakuraArcherLegs_Auto/Resources/SakuraArcherLegs_Auto/" + side + ".png";
            if (AssetImporter.GetAtPath(archerPath) == null)
            {
                EditorUtility.DisplayDialog("Sakura Graphics", "Missing final archer PNG: " + archerPath + ". No scene changes.", "OK");
                return;
            }
        }
        string[] names = {"Warrior", "Golem", "Drone"};
        foreach (string n in names)
        foreach (string team in new [] {"Blue", "Red"})
        {
            string path = Path + "SakuraUnits/" + n + team + ".png";
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                EditorUtility.DisplayDialog("Sakura Graphics", "Missing PNG: " + path + ". No scene changes.", "OK");
                return;
            }
            ImportSprite(importer);
        }
        string[] effectNames = {"Fireburst", "Healing", "Slash", "MagicShot", "Spawn", "Petals"};
        foreach (string n in effectNames)
        {
            TextureImporter importer = AssetImporter.GetAtPath(Path + "SakuraEffects/" + n + ".png") as TextureImporter;
            if (importer != null) ImportSprite(importer);
        }
        if (!game.GetComponent<SakuraUnitsVisualController>())
            Undo.AddComponent<SakuraUnitsVisualController>(game.gameObject);
        EditorUtility.SetDirty(game.gameObject);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("Sakura Graphics", "Installed visual-only unit sprites. Press Ctrl+S, then Play. Original gameplay scripts were not changed.", "OK");
    }

    [MenuItem("Arcane Towers/Sakura Graphics/Remove Unit Sprites")]
    public static void Remove()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        ArcaneGame game = Object.FindFirstObjectByType<ArcaneGame>();
        if (game)
        {
            SakuraUnitsVisualController c = game.GetComponent<SakuraUnitsVisualController>();
            if (c) Undo.DestroyObjectImmediate(c);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }
    }
    private static void ImportSprite(TextureImporter importer)
    {
        if (importer.textureType == TextureImporterType.Sprite && importer.spritePixelsPerUnit == 55
            && importer.filterMode == FilterMode.Point && !importer.mipmapEnabled) return;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 55;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }
}
