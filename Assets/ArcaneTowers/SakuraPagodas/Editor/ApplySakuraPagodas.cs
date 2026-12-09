using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ApplySakuraPagodas
{
    const string Folder = "Assets/ArcaneTowers/SakuraPagodas/Sprites/";
    static readonly string[] Names = {
        "PlayerLeftTower", "PlayerRightTower", "PlayerFortress",
        "EnemyLeftTower", "EnemyRightTower", "EnemyFortress"
    };

    [MenuItem("Arcane Towers/Sakura Pagodas/Apply To Open Scene")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Sakura Pagodas", "Stop Play first.", "OK");
            return;
        }
        // Validate EVERYTHING before touching the scene.
        foreach (string name in Names)
        {
            GameObject obj = GameObject.Find(name);
            if (!obj || !obj.GetComponent<ArcaneTower>())
            {
                EditorUtility.DisplayDialog("Sakura Pagodas", "Tower missing or ArcaneTower not loaded: " + name + ". No changes made.", "OK");
                return;
            }
            string path = SpritePath(name);
            if (!(AssetImporter.GetAtPath(path) is TextureImporter))
            {
                EditorUtility.DisplayDialog("Sakura Pagodas", "Sprite missing: " + path + ". No changes made.", "OK");
                return;
            }
        }
        foreach (string name in Names)
        {
            string path = SpritePath(name);
            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer.textureType != TextureImporterType.Sprite ||
                importer.spritePixelsPerUnit != 180 ||
                importer.filterMode != FilterMode.Point)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 180;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
        }
        int count = 0;
        foreach (string name in Names)
        {
            GameObject obj = GameObject.Find(name);
            Undo.RegisterFullObjectHierarchyUndo(obj, "Apply Sakura Pagodas");
            // Re-running the menu command updates the same sprite, no duplicates.
            Transform child = obj.transform.Find("SakuraPagodaArt");
            GameObject art;
            if (!child)
            {
                art = new GameObject("SakuraPagodaArt");
                Undo.RegisterCreatedObjectUndo(art, "Create Sakura Pagoda");
                art.transform.SetParent(obj.transform, false);
            }
            else art = child.gameObject;

            bool fortress = name.Contains("Fortress");
            art.transform.localPosition = new Vector3(0f, fortress ? 1.5f : 1.25f, 0f);
            art.transform.localRotation = Quaternion.identity;
            art.transform.localScale = Vector3.one;
            art.SetActive(true);
            var spriteRenderer = art.GetComponent<SpriteRenderer>();
            if (!spriteRenderer) spriteRenderer = Undo.AddComponent<SpriteRenderer>(art);
            spriteRenderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath(name));
            spriteRenderer.sortingOrder = 80;
            spriteRenderer.enabled = true;

            var controller = obj.GetComponent<SakuraPagodaAppearance>();
            if (!controller) controller = Undo.AddComponent<SakuraPagodaAppearance>(obj);
            controller.pagoda = spriteRenderer;
            EditorUtility.SetDirty(controller);
            // Hide visual meshes ONLY; don't disable tower objects, colliders or scripts.
            foreach (var renderer in obj.GetComponentsInChildren<MeshRenderer>(true))
            {
                Undo.RecordObject(renderer, "Hide Old Tower Mesh");
                renderer.enabled = false;
            }
            EditorUtility.SetDirty(obj);
            count++;
        }
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("Sakura Pagodas", "Applied " + count + " pagodas. Ctrl+S to save. Then test Play and Restart.", "OK");
    }

    static string SpritePath(string name)
    {
        string color = name.StartsWith("Player") ? "Blue" : "Red";
        string type = name.Contains("Fortress") ? "Fortress" : "Tower";
        return Folder + color + type + ".png";
    }
}
