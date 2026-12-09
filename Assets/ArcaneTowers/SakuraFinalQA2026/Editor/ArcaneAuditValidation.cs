using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Integration audit only: never saves scenes or changes gameplay source files.
[InitializeOnLoad]
public static class ArcaneAuditValidation
{
    const string Running = "ArcaneAuditRunning";
    static double start;
    static int frame;
    static readonly List<string> results = new List<string>();
    static ArcaneUnit moving;
    static Vector3 initial;
    static ArcaneUnit fighter, target;
    static int errors;
    static bool prepared;
    static ArcanePixelPolish2026 menu;
    static ArcaneAuditValidation()
    {
        if (SessionState.GetBool(Running, false)) EditorApplication.update += Tick;
    }
    static void Check(bool ok, string message)
    {
        results.Add((ok ? "PASS " : "FAIL ") + message);
        if (!ok) errors++;
        Debug.Log("ARCANE_AUDIT " + results.Last());
    }
    static object Call(object obj, string name, params object[] args)
    {
        return obj.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).Invoke(obj, args);
    }
    public static void Run()
    {
        results.Clear(); errors = 0; frame = 0; prepared = false;
        Directory.CreateDirectory("Audit");
        try
        {
            foreach (string path in AssetDatabase.FindAssets("t:Scene", new[] { "Assets" }).Select(AssetDatabase.GUIDToAssetPath))
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                int missing = 0;
                foreach (var root in scene.GetRootGameObjects())
                foreach (var tr in root.GetComponentsInChildren<Transform>(true))
                {
                    missing += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(tr.gameObject);
                    foreach (var component in tr.GetComponents<Component>())
                    {
                        if (component == null) continue;
                        var property = new SerializedObject(component).GetIterator();
                        while (property.Next(true))
                            if (property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue == null && !property.objectReferenceEntityIdValue.Equals(Activator.CreateInstance(property.objectReferenceEntityIdValue.GetType())))
                                Check(false, "Missing serialized reference " + path + ":" + tr.name + ":" + property.propertyPath);
                    }
                }
                Check(missing == 0, "Scene " + path + ": Missing Scripts=" + missing);
                foreach (string dep in AssetDatabase.GetDependencies(path, true))
                    Check(File.Exists(dep) || dep.StartsWith("Packages/"), "Dependency exists " + dep);
            }
            EditorSceneManager.OpenScene("Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity", OpenSceneMode.Single);
            File.WriteAllLines("Audit/editmode_integration.txt", results);
            var guidLines = new List<string>();
            foreach (var file in Directory.GetFiles("Assets", "*", SearchOption.AllDirectories).Concat(Directory.GetFiles("ProjectSettings", "*", SearchOption.AllDirectories)))
            {
                if (!new[]{".unity",".asset",".mat",".prefab",".controller",".anim"}.Contains(Path.GetExtension(file))) continue;
                foreach (System.Text.RegularExpressions.Match match in System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(file), @"guid: ([0-9a-f]{32})"))
                {
                    var id = match.Groups[1].Value;
                    if (id == new string('0',32) || id.StartsWith("0000000000000000")) continue;
                    if (string.IsNullOrEmpty(AssetDatabase.GUIDToAssetPath(id))) guidLines.Add(file + " => " + id);
                }
            }
            File.WriteAllLines("Audit/unresolved_guids_unity.txt",guidLines.Distinct());
            SessionState.SetInt("ArcaneAuditEditErrors",errors);
            SessionState.SetBool(Running, true);
            start = EditorApplication.timeSinceStartup;
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
            EditorApplication.isPlaying = true;
        }
        catch (Exception ex) { Debug.LogException(ex); File.WriteAllText("Audit/validation_exception.txt", ex.ToString()); EditorApplication.Exit(1); }
    }
    static void Tick()
    {
        if (!SessionState.GetBool(Running, false)) return;
        if (start == 0) start = EditorApplication.timeSinceStartup;
        if (EditorApplication.timeSinceStartup - start > 90) { Check(false, "Play Mode timeout"); Finish(); return; }
        if (!EditorApplication.isPlaying || EditorApplication.isCompiling) return;
        try
        {
            frame++;
            var g = ArcaneGame.Instance;
            if (frame == 30)
            {
                Check(g != null, "Final scene ArcaneGame initialized");
                Check(g.playerTowers.Length == 3 && g.enemyTowers.Length == 3 && g.playerTowers.All(t => t != null) && g.enemyTowers.All(t => t != null), "Six valid tower references");
                menu = UnityEngine.Object.FindFirstObjectByType<ArcanePixelPolish2026>();
                Check(menu != null && !g.enabled && Time.timeScale == 0, "Main menu pauses game before Play");
                Check(Resources.LoadAll<AudioClip>("SakuraAudio2026/UserMusic").Length > 0, "Japanese music imported");
                Check(Resources.LoadAll<AudioClip>("SakuraAudio2026/UserSFX").Length >= 4, "Four user battle sounds imported");
                if (menu != null) Call(menu,"StartBattle");
                return;
            }
            if (frame > 30 && !prepared && g != null && g.enabled && Time.timeScale > 0)
            {
                prepared = true;
                Check(true,"Play action completes countdown and enables battle");
                if (menu != null) menu.enabled = false;
                g.Restart();
                foreach (ArcaneCard card in new[] {ArcaneCard.Warrior, ArcaneCard.Archer, ArcaneCard.Golem, ArcaneCard.Drone})
                {
                    g.playerEnergy = 10;
                    Check((bool)Call(g, "PlayCard", ArcaneTeam.Player, card, new Vector3(-5,0,-8)), "Deploy card " + card);
                }
                Check(g.units.Count == 4, "Four original unit types spawned");
                moving = g.units[0]; initial = moving.transform.position;
                var enemy = new GameObject("AuditEnemy").AddComponent<ArcaneUnit>();
                enemy.transform.position = new Vector3(5,0,5); enemy.Setup(ArcaneTeam.Enemy, ArcaneCard.Golem); g.units.Add(enemy);
                var enemyArcher = new GameObject("AuditEnemyArcher").AddComponent<ArcaneUnit>();
                enemyArcher.transform.position = new Vector3(5,0,10); enemyArcher.Setup(ArcaneTeam.Enemy, ArcaneCard.Archer); g.units.Add(enemyArcher);
                float hp = enemy.health;
                g.playerEnergy = 10;
                Check((bool)Call(g,"PlayCard",ArcaneTeam.Player,ArcaneCard.Fireball,enemy.transform.position) && enemy.health < hp, "Fireball damages enemy");
                moving.TakeDamage(100); hp = moving.health; g.playerEnergy = 10;
                Check((bool)Call(g,"PlayCard",ArcaneTeam.Player,ArcaneCard.Heal,moving.transform.position) && moving.health > hp, "Heal restores ally HP");
                fighter = new GameObject("AuditFighter").AddComponent<ArcaneUnit>(); fighter.transform.position = new Vector3(5,0,-5); fighter.Setup(ArcaneTeam.Player,ArcaneCard.Warrior);g.units.Add(fighter);
                target = new GameObject("AuditTarget").AddComponent<ArcaneUnit>();target.transform.position = new Vector3(5,0,-4); target.Setup(ArcaneTeam.Enemy,ArcaneCard.Warrior);g.units.Add(target);
            }
            if (prepared && Time.timeSinceLevelLoad > 4)
            {
                Check(moving != null && Vector3.Distance(initial,moving.transform.position) > .1f,"Units move toward lane targets");
                foreach (ArcaneTeam team in new[]{ArcaneTeam.Player,ArcaneTeam.Enemy})
                {
                    var archer = g.units.FirstOrDefault(u=>u && u.card==ArcaneCard.Archer && u.team==team);
                    var art = archer ? archer.transform.Find("SakuraUnitArt") : null;
                    var sr = art ? art.GetComponent<SpriteRenderer>() : null;
                    var expected = Resources.Load<Texture2D>("SakuraArcherLegs_Auto/"+(team==ArcaneTeam.Player?"Ally":"Enemy"));
                    Check(sr && sr.sprite && sr.sprite.texture==expected && art.GetComponent<SakuraUnitMotion>()!=null,"Latest archer art and animation for "+team);
                }
                Check(target == null || target.health < target.maxHealth,"Target selection and melee damage");
                Check(g.timeRemaining < 240 && g.playerEnergy >= 0 && g.playerEnergy <= 10,"Timer advances; energy in range");
                int before = g.units.Count(u=>u && u.team==ArcaneTeam.Enemy);g.enemyEnergy=10;Call(g,"TakeAiTurn");
                Check(g.enemyEnergy < 10 || g.units.Count(u=>u && u.team==ArcaneTeam.Enemy)>before,"AI plays an affordable card");
                g.enemyTowers[2].TakeDamage(99999);Check(g.finished && g.result=="VICTORY","Enemy fortress destruction => victory");
                g.Restart();g.playerTowers[2].TakeDamage(99999);Check(g.finished && g.result=="DEFEAT","Player fortress destruction => defeat");
                g.Restart();Call(g,"FinishOnTime");Check(g.finished && g.result=="DRAW","Equal towers at timeout => draw");
                g.Restart();Check(!g.finished && g.timeRemaining==240 && g.units.Count==0 && g.playerTowers.All(t=>t.Alive) && g.enemyTowers.All(t=>t.Alive),"Restart restores playable state");
                Finish();
            }
        }
        catch(Exception ex){Check(false,ex.ToString());Finish();}
    }
    static void Finish()
    {
        SessionState.SetBool(Running,false);EditorApplication.update-=Tick;
        File.WriteAllLines("Audit/playmode_integration.txt",results);
        EditorApplication.Exit(errors==0 && SessionState.GetInt("ArcaneAuditEditErrors",0)==0?0:1);
    }
}
