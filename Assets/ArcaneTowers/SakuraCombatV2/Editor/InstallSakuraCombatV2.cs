#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class InstallSakuraCombatV2
{
    [MenuItem("Arcane Towers/Sakura Combat V2/Install To Open Scene")]
    public static void Install()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Sakura Combat V2", "Спочатку вимкніть Play Mode.", "OK");
            return;
        }
        ArcaneGame game = Object.FindFirstObjectByType<ArcaneGame>(FindObjectsInactive.Include);
        if (game == null)
        {
            EditorUtility.DisplayDialog("Sakura Combat V2", "Не знайдено ArcaneGame. Відкрийте BattleArena_Sakura.", "OK");
            return;
        }
        if (game.GetComponent<SakuraCombatV2>() == null)
            Undo.AddComponent<SakuraCombatV2>(game.gameObject);
        EditorUtility.SetDirty(game.gameObject);
        EditorSceneManager.MarkSceneDirty(game.gameObject.scene);
        EditorUtility.DisplayDialog("Sakura Combat V2", "Ефекти, звуки й екран завершення додано. Збережіть сцену Ctrl+S.", "OK");
    }

    [MenuItem("Arcane Towers/Sakura Combat V2/Remove From Open Scene")]
    public static void Remove()
    {
        if (EditorApplication.isPlaying) return;
        SakuraCombatV2[] items = Object.FindObjectsByType<SakuraCombatV2>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (SakuraCombatV2 item in items)
        {
            EditorSceneManager.MarkSceneDirty(item.gameObject.scene);
            Undo.DestroyObjectImmediate(item);
        }
        EditorUtility.DisplayDialog("Sakura Combat V2", "Ефекти видалено зі сцени. Ctrl+S для збереження.", "OK");
    }
}
#endif
