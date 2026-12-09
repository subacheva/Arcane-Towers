using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class RepairSakuraTowerState
{
    [MenuItem("Arcane Towers/Sakura Art/Repair Towers And Gameplay References")]
    public static void Repair()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Repair Sakura Scene", "Stop Play mode before repairing the scene.", "OK");
            return;
        }
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.name.Contains("Sakura"))
        {
            if (!EditorUtility.DisplayDialog("Repair Sakura Scene", "Current scene is not named Sakura. Proceed anyway?", "Repair", "Cancel")) return;
        }
        ArcaneGame game = Object.FindFirstObjectByType<ArcaneGame>();
        if (game == null)
        {
            EditorUtility.DisplayDialog("Repair Sakura Scene", "ArcaneGameManager / ArcaneGame not found. Open BattleArena_Sakura scene.", "OK");
            return;
        }
        string[] player = { "PlayerLeftTower", "PlayerRightTower", "PlayerFortress" };
        string[] enemy = { "EnemyLeftTower", "EnemyRightTower", "EnemyFortress" };
        ArcaneTower[] p = new ArcaneTower[3];
        ArcaneTower[] e = new ArcaneTower[3];
        for (int i = 0; i < 3; i++)
        {
            p[i] = FindTower(player[i]);
            e[i] = FindTower(enemy[i]);
            if (p[i] == null || e[i] == null)
            {
                EditorUtility.DisplayDialog("Repair Sakura Scene", "Could not find all six towers. Check Hierarchy names; no changes were applied.", "OK");
                return;
            }
        }
        Undo.RecordObject(game, "Repair Sakura game references");
        game.playerTowers = p;
        game.enemyTowers = e;
        if (game.arenaCamera == null) game.arenaCamera = Camera.main;
        game.timeRemaining = 240f;
        game.playerEnergy = 5f;
        game.enemyEnergy = 5f;
        game.finished = false;
        game.result = "";
        EditorUtility.SetDirty(game);
        for (int i = 0; i < 3; i++)
        {
            ResetTower(p[i], ArcaneTeam.Player, i);
            ResetTower(e[i], ArcaneTeam.Enemy, i);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Sakura tower repair completed: 6 towers restored, health 1500/1500/3000 per side, ArcaneGame references repaired.");
        EditorUtility.DisplayDialog("Repair Sakura Scene", "Restored HP for all 6 towers and reconnected them to ArcaneGameManager. Scene saved. Press Play to test.", "OK");
    }

    private static ArcaneTower FindTower(string objectName)
    {
        GameObject go = GameObject.Find(objectName);
        return go == null ? null : go.GetComponent<ArcaneTower>();
    }

    private static void ResetTower(ArcaneTower tower, ArcaneTeam team, int index)
    {
        Undo.RecordObject(tower, "Restore Sakura tower HP");
        tower.Setup(team, index == 2, index);
        foreach (Renderer r in tower.GetComponentsInChildren<Renderer>(true))
            if (r != null) { Undo.RecordObject(r, "Restore tower visuals"); r.enabled = true; EditorUtility.SetDirty(r); }
        foreach (Collider c in tower.GetComponentsInChildren<Collider>(true))
            if (c != null) { Undo.RecordObject(c, "Restore tower collider"); c.enabled = true; EditorUtility.SetDirty(c); }
        EditorUtility.SetDirty(tower);
    }
}
