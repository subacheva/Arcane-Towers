using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class InstallSakuraUI
{
    private const string Target = "Assets/ArcaneTowers/Scripts/Runtime/ArcaneGame.cs";
    private const string Patch = "Assets/ArcaneTowers/SakuraUI/Editor/OnGUIReplacement.txt";
    private const string Backup = "Library/ArcaneSakuraUI_ArcaneGame_Backup.cs.txt";
    private const string Tag = "// Sakura UI visual layer.";

    [MenuItem("Arcane Towers/Sakura UI/Install Japanese Card UI")]
    private static void Install()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Sakura UI", "Спочатку зупини Play.", "OK");
            return;
        }
        if (!File.Exists(Target) || !File.Exists(Patch))
        {
            EditorUtility.DisplayDialog("Sakura UI", "Не знайдено ArcaneGame.cs або файлу оформлення. Змін немає.", "OK");
            return;
        }
        string source = File.ReadAllText(Target, Encoding.UTF8);
        if (source.Contains(Tag))
        {
            EditorUtility.DisplayDialog("Sakura UI", "Інтерфейс уже встановлений.", "OK");
            return;
        }
        string[] required = { "private void OnGUI()", "private string TowerSummary(", "playerDeck", "selected", "playerEnergy", "enemyEnergy", "arenaCamera", "PlayCard(", "Names[", "Costs[", "Restart()" };
        foreach (string token in required)
        {
            if (!source.Contains(token))
            {
                EditorUtility.DisplayDialog("Sakura UI", "Поточний ArcaneGame.cs відрізняється від очікуваного (немає " + token + "). Нічого не змінено.", "OK");
                return;
            }
        }
        int start = source.IndexOf("    private void OnGUI()", StringComparison.Ordinal);
        int end = source.IndexOf("    private string TowerSummary(", StringComparison.Ordinal);
        if (start < 0 || end <= start || !source.Substring(start, end - start).Contains("GUI.Button"))
        {
            EditorUtility.DisplayDialog("Sakura UI", "Не вдалось безпечно визначити блок OnGUI. Нічого не змінено.", "OK");
            return;
        }
        if (File.Exists(Backup))
        {
            EditorUtility.DisplayDialog("Sakura UI", "Резервний файл уже існує. Спочатку скористайся Restore, щоб не перезаписати початковий код.", "OK");
            return;
        }
        if (!EditorUtility.DisplayDialog("Sakura UI", "Змінити тільки оформлення OnGUI? Оригінал ArcaneGame.cs буде збережено для відновлення.", "Встановити", "Скасувати"))
            return;
        Directory.CreateDirectory(Path.GetDirectoryName(Backup));
        File.WriteAllText(Backup, source, new UTF8Encoding(false));
        string replacement = File.ReadAllText(Patch, Encoding.UTF8);
        File.WriteAllText(Target, source.Substring(0, start) + replacement + source.Substring(end), new UTF8Encoding(false));
        AssetDatabase.Refresh();
        Debug.Log("Sakura UI installed. Backup saved at " + Backup);
        EditorUtility.DisplayDialog("Sakura UI", "Готово. Перевір Console і Play. Відновлення: Arcane Towers → Sakura UI → Restore Previous UI.", "OK");
    }

    [MenuItem("Arcane Towers/Sakura UI/Restore Previous UI")]
    private static void Restore()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (!File.Exists(Backup))
        {
            EditorUtility.DisplayDialog("Sakura UI", "Резервної версії немає.", "OK");
            return;
        }
        if (!EditorUtility.DisplayDialog("Sakura UI", "Повернути попередній ArcaneGame.cs?", "Повернути", "Скасувати")) return;
        File.WriteAllText(Target, File.ReadAllText(Backup, Encoding.UTF8), new UTF8Encoding(false));
        File.Delete(Backup);
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Sakura UI", "Попередній інтерфейс повернуто.", "OK");
    }
}
