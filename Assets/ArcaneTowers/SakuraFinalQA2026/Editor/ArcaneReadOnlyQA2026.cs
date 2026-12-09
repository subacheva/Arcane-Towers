#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ArcaneTowers.FinalQA2026
{
    public static class ArcaneReadOnlyQA2026
    {
        // READ ONLY: no Restart, no mutation of the scene or gameplay state.
        [MenuItem("Arcane Towers/Final QA/Run Read-Only Checks")]
        public static void Run()
        {
            int passed = 0, warned = 0, failed = 0;
            var messages = new List<string>();
            Action<bool, string> check = (ok, msg) =>
            {
                messages.Add((ok ? "OK  " : "FAIL  ") + msg);
                if (ok) passed++; else failed++;
            };
            Action<string> warning = msg => { messages.Add("CHECK MANUALLY  " + msg); warned++; };
            check(ArcaneGame.MatchSeconds == 240f, "4-minute match length (240 s)");
            int[] expectedCosts = { 3, 3, 5, 4, 4, 3 };
            bool costs = ArcaneGame.Costs.Length == expectedCosts.Length;
            for (int i = 0; costs && i < expectedCosts.Length; i++)
                if (ArcaneGame.Costs[i] != expectedCosts[i]) costs = false;
            check(costs, "6 card energy costs: 3 / 3 / 5 / 4 / 4 / 3");
            check(ArcaneGame.Names.Length == 6, "6 card names available");
            string basePath = "Assets/ArcaneTowers/";
            check(AssetDatabase.IsValidFolder(basePath + "SakuraMotion2026/Resources"), "Motion sprites present");
            check(AssetDatabase.IsValidFolder(basePath + "SakuraPolish2026/Resources"), "Magic visual sprites present");
            check(AssetDatabase.IsValidFolder(basePath + "SakuraAudio2026/Resources"), "Combat sounds present");
            string[] mp3Guids = AssetDatabase.FindAssets("t:AudioClip", new[] { basePath + "SakuraAudio2026/Resources/SakuraAudio2026/UserMusic" });
            if (mp3Guids.Length == 0) warning("Japan Asia Music MP3 missing (download once from Pixabay)");
            else check(true, "User-selected soundtrack imported");
            ArcaneGame game = UnityEngine.Object.FindFirstObjectByType<ArcaneGame>(FindObjectsInactive.Include);
            check(game != null, "ArcaneGame available in open scene");
            if (game != null)
            {
                bool towerRefs = game.playerTowers != null && game.enemyTowers != null &&
                    game.playerTowers.Length == 3 && game.enemyTowers.Length == 3;
                check(towerRefs, "Three tower references for each team");
                if (towerRefs)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        if (game.playerTowers[i] == null || game.enemyTowers[i] == null)
                        {
                            check(false, "Tower reference #" + i + " missing");
                            continue;
                        }
                        check(true, "Tower #" + i + " references valid");
                    }
                }
                if (EditorApplication.isPlaying)
                {
                    check(game.playerEnergy >= -0.01f && game.playerEnergy <= 10.01f &&
                          game.enemyEnergy >= -0.01f && game.enemyEnergy <= 10.01f,
                          "Energy of both teams in 0-10 range");
                    check(game.timeRemaining >= -0.01f && game.timeRemaining <= ArcaneGame.MatchSeconds + .01f,
                        "Timer in valid range");
                    FieldInfo p = typeof(ArcaneGame).GetField("playerDeck", BindingFlags.Instance | BindingFlags.NonPublic);
                    FieldInfo e = typeof(ArcaneGame).GetField("enemyDeck", BindingFlags.Instance | BindingFlags.NonPublic);
                    var playerDeck = p == null ? null : p.GetValue(game) as System.Collections.ICollection;
                    var enemyDeck = e == null ? null : e.GetValue(game) as System.Collections.ICollection;
                    check(playerDeck != null && enemyDeck != null && playerDeck.Count == 6 && enemyDeck.Count == 6,
                        "Both decks contain 6 cards after setup / restart");
                    warning("Complete one full battle; test Victory, Defeat, Draw and Restart manually");
                }
                else warning("Press Play and rerun QA to check timer, energy and deck at runtime");
            }
            warning("Forward deployment after destroyed lane tower requires a live gameplay test");
            warning("AI, attack targeting, spell damage/healing, sound volumes and build require gameplay tests");
            string report = "ARCANE TOWERS - READ ONLY QA\n" +
                "Pass=" + passed + "  Fail=" + failed + "  Manual=" + warned + "\n\n" +
                string.Join("\n", messages);
            Debug.Log(report);
            EditorUtility.DisplayDialog("Arcane Towers — Final QA", report.Length > 2500 ? report.Substring(0,2500) : report, "OK");
        }
    }
}
#endif
