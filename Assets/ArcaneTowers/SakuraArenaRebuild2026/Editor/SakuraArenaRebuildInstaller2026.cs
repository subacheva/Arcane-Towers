#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

// Creates and assigns safe replacement MATERIALS to already-working scene meshes.
// Does not disable battlefield renderers and does not alter ANY unit/collider/gameplay logic.
public static class SakuraArenaRebuildInstaller2026
{
    private const string Base = "Assets/ArcaneTowers/SakuraArenaRebuild2026";
    private const string StateName = "SakuraArenaRebuild2026_State";
    private static readonly string[] Names = {"ArenaGround", "LeftLane", "RightLane", "River", "LeftBridge", "RightBridge"};
    private static readonly string[] Art = {"Ground", "Path", "Path", "Water", "Bridge", "Bridge"};

    [MenuItem("Arcane Towers/Sakura Arena Rebuild/01 Apply Beautiful Terrain")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        { EditorUtility.DisplayDialog("Sakura Arena", "Зупини Play перед встановленням.", "OK"); return; }
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "BattleArena_Sakura")
        { EditorUtility.DisplayDialog("Sakura Arena", "Відкрий BattleArena_Sakura.", "OK"); return; }
        List<MeshRenderer> renderers = new List<MeshRenderer>();
        foreach (string name in Names)
        {
            GameObject go = GameObject.Find(name);
            if (go == null || go.GetComponent<MeshRenderer>() == null)
            { EditorUtility.DisplayDialog("Sakura Arena", "Не знайшов об'єкт " + name + ". Нічого не змінено.", "OK"); return; }
            renderers.Add(go.GetComponent<MeshRenderer>());
        }
        GameObject root = GameObject.Find(StateName);
        if (root != null && root.GetComponent<SakuraArenaRebuildState2026>() != null)
        { EditorUtility.DisplayDialog("Sakura Arena", "Нові матеріали вже встановлено. Можна перевірити Play.", "OK"); return; }

        Material[] newMats = new Material[Names.Length];
        for (int i=0; i<Names.Length; i++)
        {
            newMats[i] = GetMaterial(Art[i], renderers[i].sharedMaterial);
            if (newMats[i] == null)
            { EditorUtility.DisplayDialog("Sakura Arena", "Не вдалось підготувати матеріал " + Art[i] + ". Сцену не змінено.", "OK"); return; }
        }

        root = new GameObject(StateName);
        Undo.RegisterCreatedObjectUndo(root, "Sakura Arena Rebuild");
        var state = Undo.AddComponent<SakuraArenaRebuildState2026>(root);
        state.originalRenderers = renderers.ToArray();
        state.originalMaterials = new Material[renderers.Count];
        state.originalEnabled = new bool[renderers.Count];
        for(int i=0; i<renderers.Count; i++)
        {
            MeshRenderer renderer = renderers[i];
            state.originalMaterials[i] = renderer.sharedMaterial;
            state.originalEnabled[i] = renderer.enabled;
            Undo.RecordObject(renderer, "New Sakura material");
            renderer.sharedMaterial = newMats[i];
            renderer.enabled = true; // crucial: never disappear on Play
            EditorUtility.SetDirty(renderer);
        }
        // Disable any OLD broken flat quad backdrop; remember its state for restoration.
        GameObject oldOverlay = GameObject.Find("PP2026_FinalTerrain");
        if (oldOverlay != null)
        {
            state.previousPixelPolishTerrain=oldOverlay;
            state.previousPixelPolishTerrainActive=oldOverlay.activeSelf;
            Undo.RecordObject(oldOverlay, "Hide broken old quad");
            oldOverlay.SetActive(false);
        }
        // Background is separate and BELOW the entire existing playable terrain.
        state.backdrop = CreateBackdrop(root);
        EditorUtility.SetDirty(state);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorUtility.DisplayDialog("Sakura Arena", "Нова арена встановлена на реальні об'єкти землі, дороги, води і мостів. Ctrl+S, потім Play. Для відкату є Restore Old Terrain.", "OK");
    }

    private static Material GetMaterial(string artName, Material current)
    {
        string texturePath=Base+"/Art/"+artName+".png";
        Texture2D texture=AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        if (texture==null) return null;
        TextureImporter importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
        if (importer != null && (importer.filterMode != FilterMode.Point || importer.mipmapEnabled || importer.textureCompression != TextureImporterCompression.Uncompressed))
        {
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
            texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        }
        string folder=Base+"/Materials";
        if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder(Base,"Materials");
        string materialPath=folder+"/Sakura2026_"+artName+".mat";
        Material mat=AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (mat==null)
        {
            Shader sh=Shader.Find("Universal Render Pipeline/Unlit");
            if(sh==null) sh=Shader.Find("Universal Render Pipeline/Lit");
            if(sh==null && current!=null) sh=current.shader;
            if(sh==null) return null;
            mat=new Material(sh); mat.name="Sakura2026_"+artName;
            AssetDatabase.CreateAsset(mat,materialPath);
        }
        if(mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap",texture);
        if(mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex",texture);
        if(mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor",Color.white);
        if(mat.HasProperty("_Color")) mat.SetColor("_Color",Color.white);
        mat.mainTexture=texture;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static GameObject CreateBackdrop(GameObject parent)
    {
        Material backdrop=GetMaterial("Backdrop",null);
        if(backdrop==null) return null;
        GameObject quad=GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name="Sakura2026_Outside_Arena";
        Undo.RegisterCreatedObjectUndo(quad,"Sakura backdrop");
        quad.transform.SetParent(parent.transform,false);
        quad.transform.position=new Vector3(0f,-0.90f,0f);
        quad.transform.rotation=Quaternion.Euler(-90f,0f,0f);
        quad.transform.localScale=new Vector3(70f,45f,1f);
        MeshRenderer renderer=quad.GetComponent<MeshRenderer>();
        renderer.sharedMaterial=backdrop;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        Collider col=quad.GetComponent<Collider>();
        if(col!=null) Undo.DestroyObjectImmediate(col);
        return quad;
    }

    [MenuItem("Arcane Towers/Sakura Arena Rebuild/02 Restore Old Terrain")]
    public static void Restore()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        GameObject root=GameObject.Find(StateName);
        if(root==null) { EditorUtility.DisplayDialog("Sakura Arena","Нове оформлення не встановлене.","OK"); return; }
        var state=root.GetComponent<SakuraArenaRebuildState2026>();
        if(state!=null && state.originalRenderers!=null)
        {
            for(int i=0; i<state.originalRenderers.Length; i++)
            {
                MeshRenderer mesh=state.originalRenderers[i];
                if(mesh==null) continue;
                Undo.RecordObject(mesh,"Restore original terrain");
                if (state.originalMaterials!=null && i<state.originalMaterials.Length)
                    mesh.sharedMaterial=state.originalMaterials[i];
                if (state.originalEnabled!=null && i<state.originalEnabled.Length)
                    mesh.enabled=state.originalEnabled[i];
                EditorUtility.SetDirty(mesh);
            }
            if(state.previousPixelPolishTerrain!=null)
            {
                Undo.RecordObject(state.previousPixelPolishTerrain,"Restore old backdrop state");
                state.previousPixelPolishTerrain.SetActive(state.previousPixelPolishTerrainActive);
            }
        }
        Undo.DestroyObjectImmediate(root);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("Sakura Arena","Старі матеріали повернулися. Натисни Ctrl+S.","OK");
    }
}
#endif
