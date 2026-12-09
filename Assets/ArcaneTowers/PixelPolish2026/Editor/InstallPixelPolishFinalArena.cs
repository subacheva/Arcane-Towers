#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

// One-click scene art installation. The original gameplay objects and
// colliders are never removed. Undo and Restore Old Arena are supported.
public static class InstallPixelPolishFinalArena
{
    private const string Folder = "Assets/ArcaneTowers/PixelPolish2026";
    private const string RootName = "PP2026_FinalTerrain";
    private static readonly string[] GroundNames = {
        "ArenaGround", "LeftLane", "RightLane", "River", "LeftBridge", "RightBridge", "BridgeRail"
    };

    [MenuItem("Arcane Towers/Pixel Polish/Apply Final Arena To Scene")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Pixel Polish", "Зупини Play перед зміною сцени.", "OK");
            return;
        }
        if (!SceneManager.GetActiveScene().name.Contains("BattleArena_Sakura"))
        {
            EditorUtility.DisplayDialog("Pixel Polish", "Спочатку відкрий BattleArena_Sakura. Нічого не змінено.", "OK");
            return;
        }
        Texture2D arena = AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "/Resources/PixelPolish2026/ArenaFloor.png");
        Texture2D background = AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "/Resources/PixelPolish2026/Surroundings.png");
        if (arena == null || background == null)
        {
            EditorUtility.DisplayDialog("Pixel Polish", "Зображення арени не знайдено. Перевір папку PixelPolish2026.", "OK");
            return;
        }
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Texture");
        if (shader == null)
        {
            EditorUtility.DisplayDialog("Pixel Polish", "Не знайшов Unlit shader. Жодних змін.", "OK");
            return;
        }
        PrepareTexture(arena);
        PrepareTexture(background);
        arena = AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "/Resources/PixelPolish2026/ArenaFloor.png");
        background = AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "/Resources/PixelPolish2026/Surroundings.png");
        Material terrainMaterial = GetMaterial("PixelPolish_Terrain", shader, arena);
        Material backdropMaterial = GetMaterial("PixelPolish_Backdrop", shader, background);
        if (terrainMaterial == null || backdropMaterial == null) return;

        GameObject root = GameObject.Find(RootName);
        if (root == null)
        {
            root = new GameObject(RootName);
            Undo.RegisterCreatedObjectUndo(root, "Pixel Polish Final Arena");
        }
        AddOrUpdateQuad(root, "BeautifulArena_2Lanes", terrainMaterial, new Vector3(0f, 0.405f, 0f), new Vector3(18f, 30f, 1f));
        AddOrUpdateQuad(root, "SakuraNightBackdrop", backdropMaterial, new Vector3(0f, -0.44f, 0f), new Vector3(72f, 54f, 1f));
        ToggleOriginalSceneMeshes(false);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("Pixel Polish", "Готово. Сцена тепер має нову арену. Натисни Ctrl+S, потім Play. Для відкату є Restore Old Arena.", "OK");
    }

    [MenuItem("Arcane Towers/Pixel Polish/Restore Old Arena")]
    public static void Restore()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        GameObject root = GameObject.Find(RootName);
        if (root != null) Undo.DestroyObjectImmediate(root);
        ToggleOriginalSceneMeshes(true);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("Pixel Polish", "Старе покриття арени повернуто. Ctrl+S для збереження.", "OK");
    }

    private static void PrepareTexture(Texture2D texture)
    {
        var importer = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(texture)) as TextureImporter;
        if (importer == null) return;
        if (importer.textureType == TextureImporterType.Default && importer.filterMode == FilterMode.Point &&
            importer.textureCompression == TextureImporterCompression.Uncompressed && !importer.mipmapEnabled) return;
        importer.textureType = TextureImporterType.Default;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.SaveAndReimport();
    }

    private static Material GetMaterial(string name, Shader shader, Texture2D image)
    {
        string folder = Folder + "/Materials";
        if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder(Folder, "Materials");
        string path = folder + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = shader;
        material.mainTexture = image;
        if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", image);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", Color.white);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void AddOrUpdateQuad(GameObject parent, string name, Material material, Vector3 position, Vector3 size)
    {
        Transform found = parent.transform.Find(name);
        GameObject go = found != null ? found.gameObject : GameObject.CreatePrimitive(PrimitiveType.Quad);
        if (found == null)
        {
            go.name = name;
            Undo.RegisterCreatedObjectUndo(go, "Pixel Polish Quad");
            go.transform.SetParent(parent.transform, false);
        }
        Undo.RecordObject(go.transform, "Pixel Polish Transform");
        go.transform.position = position;
        go.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
        go.transform.localScale = size;
        Collider collider = go.GetComponent<Collider>();
        if (collider != null) Undo.DestroyObjectImmediate(collider);
        MeshRenderer renderer = go.GetComponent<MeshRenderer>();
        Undo.RecordObject(renderer, "Pixel Polish Material");
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.enabled = true;
    }

    private static void ToggleOriginalSceneMeshes(bool visible)
    {
        foreach (string name in GroundNames)
        {
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
                ToggleRecursive(root.transform, name, visible);
        }
    }

    private static void ToggleRecursive(Transform transform, string name, bool visible)
    {
        if (transform.name == name)
        {
            MeshRenderer renderer = transform.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                Undo.RecordObject(renderer, "Toggle old terrain mesh");
                renderer.enabled = visible;
                EditorUtility.SetDirty(renderer);
            }
        }
        for (int i = 0; i < transform.childCount; i++) ToggleRecursive(transform.GetChild(i), name, visible);
    }
}
#endif
