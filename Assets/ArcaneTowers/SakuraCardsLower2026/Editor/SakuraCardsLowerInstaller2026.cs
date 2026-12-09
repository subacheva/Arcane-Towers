#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

// Moves the visible card panel and the actual clickable cards together.
// Edits only 4 layout numbers, with automatic backups outside Assets.
public static class SakuraCardsLowerInstaller2026
{
    private static readonly string GamePath = "Assets/ArcaneTowers/Scripts/Runtime/ArcaneGame.cs";
    private static readonly string UiPath = "Assets/ArcaneTowers/PixelPolish2026/Runtime/ArcanePixelPolish2026.cs";
    private static readonly string GameSizeOld = "float cardH = Mathf.Min(128f * uiScale, sh * .27f);";
    private static readonly string GameSizeNew = "float cardH = Mathf.Min(120f * uiScale, sh * .26f);";
    private static readonly string GamePosOld = "float deckY = sh - cardH - 9f;";
    private static readonly string GamePosNew = "float deckY = sh - cardH - 5f;";
    private static readonly string UiSizeOld = "float ch = Mathf.Min(128f * scale, h * .27f);";
    private static readonly string UiSizeNew = "float ch = Mathf.Min(120f * scale, h * .26f);";
    private static readonly string UiPosOld = "float top = h - ch - 9f;";
    private static readonly string UiPosNew = "float top = h - ch - 5f;";

    [MenuItem("Arcane Towers/UI Fix 02/Lower Card Panel (Safe)")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Arcane Towers", "Зупини Play спочатку.", "OK"); return;
        }
        string game = Path.GetFullPath(GamePath), ui = Path.GetFullPath(UiPath);
        if (!File.Exists(game) || !File.Exists(ui))
        {
            EditorUtility.DisplayDialog("Arcane Towers", "Не знайдено ArcaneGame.cs або ArcanePixelPolish2026.cs. Нічого не змінено.", "OK"); return;
        }
        string g = File.ReadAllText(game), u = File.ReadAllText(ui);
        bool done = g.Contains(GameSizeNew) && g.Contains(GamePosNew) && u.Contains(UiSizeNew) && u.Contains(UiPosNew);
        if (done) { EditorUtility.DisplayDialog("Arcane Towers", "Панель уже опущено.", "OK"); return; }
        if (!g.Contains(GameSizeOld) || !g.Contains(GamePosOld) || !u.Contains(UiSizeOld) || !u.Contains(UiPosOld))
        {
            EditorUtility.DisplayDialog("Arcane Towers", "Код відрізняється від очікуваного. Безпечне виправлення зупинено без змін.", "OK"); return;
        }
        string root = Directory.GetParent(Application.dataPath).FullName;
        string folder = Path.Combine(root, "SakuraUI_Backups_2026");
        Directory.CreateDirectory(folder);
        string gameBackup = Path.Combine(folder, "ArcaneGame_BEFORE_UI2.cs.txt");
        string uiBackup = Path.Combine(folder, "ArcanePixelPolish_BEFORE_UI2.cs.txt");
        if (!File.Exists(gameBackup)) File.Copy(game, gameBackup);
        if (!File.Exists(uiBackup)) File.Copy(ui, uiBackup);
        File.WriteAllText(game, g.Replace(GameSizeOld, GameSizeNew).Replace(GamePosOld, GamePosNew));
        File.WriteAllText(ui, u.Replace(UiSizeOld, UiSizeNew).Replace(UiPosOld, UiPosNew));
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Arcane Towers", "Панель карток трохи опущена. Кліки теж зсунуті. Резервні копії збережено в SakuraUI_Backups_2026 (поза Assets).", "OK");
    }

    [MenuItem("Arcane Towers/UI Fix 02/Restore Previous Card Panel")]
    public static void Restore()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        string root = Directory.GetParent(Application.dataPath).FullName;
        string folder = Path.Combine(root, "SakuraUI_Backups_2026");
        string oldGame = Path.Combine(folder, "ArcaneGame_BEFORE_UI2.cs.txt");
        string oldUi = Path.Combine(folder, "ArcanePixelPolish_BEFORE_UI2.cs.txt");
        if (!File.Exists(oldGame) || !File.Exists(oldUi))
        {
            EditorUtility.DisplayDialog("Arcane Towers", "Резервні копії UI2 не знайдено.", "OK"); return;
        }
        File.Copy(oldGame, Path.GetFullPath(GamePath), true);
        File.Copy(oldUi, Path.GetFullPath(UiPath), true);
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Arcane Towers", "Попередній розмір карток відновлено.", "OK");
    }
}
#endif
