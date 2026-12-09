#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class SakuraSeamlessWorldInstaller2026
{
    private const string Folder = "Assets/ArcaneTowers/SakuraSeamlessWorld2026";
    private const string RootName = "SakuraSeamlessWorld2026_Backdrop";

    [MenuItem("Arcane Towers/Final Sakura Background/01 Install Behind Arena")]
    public static void Install()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        { EditorUtility.DisplayDialog("Sakura Background", "Зупини Play перед встановленням.", "OK"); return; }
        if (SceneManager.GetActiveScene().name != "BattleArena_Sakura")
        { EditorUtility.DisplayDialog("Sakura Background", "Відкрий сцену BattleArena_Sakura.", "OK"); return; }
        Camera cam = Camera.main;
        if (cam == null) cam = Object.FindFirstObjectByType<Camera>();
        if (cam == null || !cam.orthographic)
        { EditorUtility.DisplayDialog("Sakura Background", "Не знайдено ортографічну Main Camera.", "OK"); return; }
        Texture2D image=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "/Art/ReferenceGarden_NoUI_NoTowers.png");
        if (image == null)
        { EditorUtility.DisplayDialog("Sakura Background", "Не знайдено арт із ZIP. Перевір скопійовану папку.", "OK"); return; }
        GameObject old = GameObject.Find(RootName);
        if (old != null)
        { EditorUtility.DisplayDialog("Sakura Background", "Фон уже встановлено. Перевір Play або використай 02 Restore.", "OK"); return; }

        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Texture");
        if (shader == null)
        { EditorUtility.DisplayDialog("Sakura Background", "Не знайдено Unlit Shader; сцена не змінена.", "OK"); return; }
        string mpath=Folder + "/Materials/ReferenceGarden_NoUI.mat";
        Material mat=AssetDatabase.LoadAssetAtPath<Material>(mpath);
        if (mat == null)
        {
            mat = new Material(shader) { name="ReferenceGarden_NoUI" };
            AssetDatabase.CreateAsset(mat,mpath);
        }
        if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap",image);
        if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex",image);
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor",Color.white);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color",Color.white);
        EditorUtility.SetDirty(mat);

        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Undo.RegisterCreatedObjectUndo(go,"Install Sakura world backdrop");
        go.name=RootName;
        go.transform.SetParent(cam.transform,false);
        var renderer = go.GetComponent<MeshRenderer>();
        renderer.sharedMaterial=mat;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        var collider=go.GetComponent<Collider>();
        if (collider!=null) Undo.DestroyObjectImmediate(collider);
        var manager=Undo.AddComponent<SakuraSeamlessWorld2026>(go);
        manager.battleCamera=cam;

        // Obsolete horizontal quad from earlier packs can cover the camera backdrop.
        GameObject prevOutside=GameObject.Find("Sakura2026_Outside_Arena");
        if (prevOutside!=null)
        {
            manager.previousOutsideQuad=prevOutside;
            manager.previousOutsideQuadActive=prevOutside.activeSelf;
            Undo.RecordObject(prevOutside,"Hide old landscape quad");
            prevOutside.SetActive(false);
        }
        GameObject prevPixel=GameObject.Find("PP2026_FinalTerrain");
        if (prevPixel!=null)
        {
            manager.previousPixelQuad=prevPixel;
            manager.previousPixelQuadActive=prevPixel.activeSelf;
            Undo.RecordObject(prevPixel,"Hide outdated flat overlay");
            prevPixel.SetActive(false);
        }
        // Never touch ArenaGround, lanes, river, bridges, units, towers, camera size or HUD.
        EditorUtility.SetDirty(go);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("Sakura Background", "Суцільний фон розміщено ПОЗАДУ живої арени. Натисни Ctrl+S і Play. Якщо потрібно, є 02 Restore.", "OK");
    }

    [MenuItem("Arcane Towers/Final Sakura Background/02 Restore Previous Background")]
    public static void Restore()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        { EditorUtility.DisplayDialog("Sakura Background","Зупини Play.","OK"); return; }
        GameObject go=GameObject.Find(RootName);
        if (go==null)
        { EditorUtility.DisplayDialog("Sakura Background","Новий фон не встановлено.","OK"); return; }
        var manager=go.GetComponent<SakuraSeamlessWorld2026>();
        if (manager!=null)
        {
            if(manager.previousOutsideQuad!=null)
            {
                Undo.RecordObject(manager.previousOutsideQuad,"Restore previous backdrop");
                manager.previousOutsideQuad.SetActive(manager.previousOutsideQuadActive);
            }
            if(manager.previousPixelQuad!=null)
            {
                Undo.RecordObject(manager.previousPixelQuad,"Restore previous flat backdrop");
                manager.previousPixelQuad.SetActive(manager.previousPixelQuadActive);
            }
        }
        Undo.DestroyObjectImmediate(go);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("Sakura Background","Попереднє оформлення відновлено. Ctrl+S.","OK");
    }
}
#endif
