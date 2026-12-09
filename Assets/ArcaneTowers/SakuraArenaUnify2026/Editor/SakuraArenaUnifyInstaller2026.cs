#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Removes duplicated decorative sprites from the LIVE scene. Doesn't touch
// cards, towers, units, terrain meshes, background texture, camera or scripts.
public static class SakuraArenaUnifyInstaller2026
{
    private const string StateName = "SakuraArenaUnify2026_Changes";
    private const string DecorationsName = "SakuraDecorations_Auto";
    private const string BackdropName = "SakuraSeamlessWorld2026_Backdrop";

    [MenuItem("Arcane Towers/Arena Cleanup/01 Remove Duplicate Decorations")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Arcane Towers", "Спочатку зупини Play.", "OK");
            return;
        }
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.name.StartsWith("BattleArena_Sakura"))
        {
            EditorUtility.DisplayDialog("Arcane Towers", "Відкрий сцену BattleArena_Sakura, потім повтори.", "OK");
            return;
        }
        if (FindSceneObject(StateName) != null)
        {
            EditorUtility.DisplayDialog("Arcane Towers", "Це виправлення вже застосоване. Натисни Ctrl+S і Play.", "OK");
            return;
        }
        GameObject backdrop = FindSceneObject(BackdropName);
        if (backdrop == null)
        {
            EditorUtility.DisplayDialog("Arcane Towers", "Не знайдено активний SakuraSeamlessWorld2026_Backdrop. Спочатку потрібен робочий фон; сцену не змінено.", "OK");
            return;
        }

        var touched = new List<GameObject>();
        var oldStates = new List<bool>();
        GameObject decorationRoot = FindSceneObject(DecorationsName);
        int trees = 0;
        int lamps = 0;
        if (decorationRoot != null)
        {
            foreach (Transform t in decorationRoot.GetComponentsInChildren<Transform>(true))
            {
                if (t == decorationRoot.transform) continue;
                if (t.name == "SakuraTree")
                {
                    Add(t.gameObject, touched, oldStates);
                    trees++;
                }
                else if (t.name == "Lantern")
                {
                    Add(t.gameObject, touched, oldStates);
                    lamps++;
                }
            }
        }

        // These older *decorative* quads may sit behind the new background,
        // making the battlefield look like overlapping scenes.
        foreach (string oldName in new[] { "Sakura2026_Outside_Arena", "PP2026_FinalTerrain" })
        {
            GameObject old = FindSceneObject(oldName);
            if (old != null && old.activeSelf) Add(old, touched, oldStates);
        }

        if (touched.Count == 0)
        {
            EditorUtility.DisplayDialog("Arcane Towers", "Не знайдено дубльованих декорацій. Нічого не змінено.", "OK");
            return;
        }

        var stateObject = new GameObject(StateName);
        Undo.RegisterCreatedObjectUndo(stateObject, "Arena cleanup backup");
        var state = Undo.AddComponent<SakuraArenaUnifyState2026>(stateObject);
        state.objects = touched.ToArray();
        state.originalActiveStates = oldStates.ToArray();
        EditorUtility.SetDirty(state);

        for (int i = 0; i < touched.Count; i++)
        {
            if (touched[i] == null) continue;
            Undo.RecordObject(touched[i], "Remove duplicate Sakura decorations");
            touched[i].SetActive(false);
            EditorUtility.SetDirty(touched[i]);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorUtility.DisplayDialog("Arcane Towers", "Прибрано зайвий декор: " + trees + " сакур і " + lamps + " ліхтарів, а також активні старі фонові накладки.\nЖива арена, матеріали, башти, карти й персонажі не змінені.\nНатисни Ctrl+S, потім Play. Відкат — команда 02.", "OK");
    }

    [MenuItem("Arcane Towers/Arena Cleanup/02 Restore Original Decorations")]
    public static void Restore()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Arcane Towers", "Спочатку зупини Play.", "OK");
            return;
        }
        GameObject marker = FindSceneObject(StateName);
        if (marker == null)
        {
            EditorUtility.DisplayDialog("Arcane Towers", "Це виправлення ще не застосоване.", "OK");
            return;
        }
        var state = marker.GetComponent<SakuraArenaUnifyState2026>();
        if (state != null && state.objects != null && state.originalActiveStates != null)
        {
            int count = Mathf.Min(state.objects.Length, state.originalActiveStates.Length);
            for (int i = 0; i < count; i++)
            {
                var go = state.objects[i];
                if (go == null) continue;
                Undo.RecordObject(go, "Restore Sakura decorations");
                go.SetActive(state.originalActiveStates[i]);
                EditorUtility.SetDirty(go);
            }
        }
        Undo.DestroyObjectImmediate(marker);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("Arcane Towers", "Повернуто попередній декор. Збережи сцену Ctrl+S.", "OK");
    }

    private static void Add(GameObject go, List<GameObject> list, List<bool> states)
    {
        if (go == null || list.Contains(go)) return;
        list.Add(go);
        states.Add(go.activeSelf);
    }

    private static GameObject FindSceneObject(string exactName)
    {
        Scene active = SceneManager.GetActiveScene();
        if (!active.IsValid()) return null;
        foreach (GameObject root in active.GetRootGameObjects())
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == exactName) return t.gameObject;
        }
        return null;
    }
}
#endif
