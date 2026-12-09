using System;
using System.Collections.Generic;
using UnityEngine;

// Self-contained first playable build. All gameplay classes use the Arcane prefix
// to avoid conflicts with scripts made during earlier tutorials.
public enum ArcaneCard { Warrior, Archer, Golem, Drone, Fireball, Heal }
public enum ArcaneTeam { Player, Enemy }

public class ArcaneGame : MonoBehaviour
{
    public static ArcaneGame Instance { get; private set; }
    public ArcaneTower[] playerTowers;
    public ArcaneTower[] enemyTowers;
    public Camera arenaCamera;

    public const float MatchSeconds = 240f;
    public float timeRemaining = MatchSeconds;
    public float playerEnergy = 5f;
    public float enemyEnergy = 5f;
    public bool finished;
    public string result = "";
    public readonly List<ArcaneUnit> units = new List<ArcaneUnit>();

    private readonly List<ArcaneCard> playerDeck = new List<ArcaneCard>();
    private readonly List<ArcaneCard> enemyDeck = new List<ArcaneCard>();
    private ArcaneCard? selected;
    private float aiDelay = 2f;
    private GUIStyle headerStyle;
    private GUIStyle smallStyle;
    private static readonly ArcaneCard[] AllCards = (ArcaneCard[])Enum.GetValues(typeof(ArcaneCard));
    public static readonly int[] Costs = { 3, 3, 5, 4, 4, 3 };
    public static readonly string[] Names = { "ВОЇН", "ЛУЧНИК", "ГОЛЕМ", "ДРОН", "ВОГНЯНА КУЛЯ", "ЛІКУВАННЯ" };

    private void Awake()
    {
        Instance = this;
        BeginFreshMatch();
    }

    private void BeginFreshMatch()
    {
        // Never reload the scene by buildIndex: a scene opened in the Editor
        // may have buildIndex == -1, which can break card UI on restart.
        foreach (ArcaneUnit unit in FindObjectsByType<ArcaneUnit>(FindObjectsSortMode.None))
            if (unit != null) Destroy(unit.gameObject);
        units.Clear();
        foreach (ArcaneFx fx in FindObjectsByType<ArcaneFx>(FindObjectsSortMode.None))
            if (fx != null) Destroy(fx.gameObject);

        ResetMatchTowers();
        timeRemaining = MatchSeconds;
        playerEnergy = 5f;
        enemyEnergy = 5f;
        finished = false;
        result = "";
        selected = null;
        aiDelay = 2f;
        playerDeck.Clear();
        enemyDeck.Clear();
        foreach (ArcaneCard c in AllCards)
        {
            playerDeck.Add(c);
            enemyDeck.Add(c);
        }
    }

    private void ResetMatchTowers()
    {
        string[] playerNames = { "PlayerLeftTower", "PlayerRightTower", "PlayerFortress" };
        string[] enemyNames = { "EnemyLeftTower", "EnemyRightTower", "EnemyFortress" };
        playerTowers = ResetSide(playerNames, ArcaneTeam.Player, playerTowers);
        enemyTowers = ResetSide(enemyNames, ArcaneTeam.Enemy, enemyTowers);
        if (arenaCamera == null) arenaCamera = Camera.main;
    }

    private ArcaneTower[] ResetSide(string[] names, ArcaneTeam side, ArcaneTower[] previous)
    {
        ArcaneTower[] resultTowers = new ArcaneTower[3];
        for (int i = 0; i < resultTowers.Length; i++)
        {
            GameObject obj = GameObject.Find(names[i]);
            ArcaneTower tower = obj != null ? obj.GetComponent<ArcaneTower>() : null;
            if (tower == null && previous != null && previous.Length > i) tower = previous[i];
            if (tower == null)
            {
                Debug.LogError("Arcane Towers: tower missing: " + names[i]);
                continue;
            }
            tower.gameObject.SetActive(true);
            foreach (Transform child in tower.transform) child.gameObject.SetActive(true);
            foreach (Renderer r in tower.GetComponentsInChildren<Renderer>(true)) r.enabled = true;
            foreach (Collider c in tower.GetComponentsInChildren<Collider>(true)) c.enabled = true;
            tower.Setup(side, i == 2, i);
            resultTowers[i] = tower;
        }
        return resultTowers;
    }

    private void Update()
    {
        if (finished) return;
        timeRemaining = Mathf.Max(0, timeRemaining - Time.deltaTime);
        float regeneration = timeRemaining <= 60f ? 1f : 0.5f;
        playerEnergy = Mathf.Min(10f, playerEnergy + regeneration * Time.deltaTime);
        enemyEnergy = Mathf.Min(10f, enemyEnergy + regeneration * Time.deltaTime);
        if (timeRemaining <= 0f) { FinishOnTime(); return; }
        aiDelay -= Time.deltaTime;
        if (aiDelay <= 0f) { aiDelay = UnityEngine.Random.Range(1.5f, 3.1f); TakeAiTurn(); }
    }

    public ArcaneTower GetLaneTower(ArcaneTeam team, int lane)
    {
        ArcaneTower[] a = team == ArcaneTeam.Player ? playerTowers : enemyTowers;
        return a[lane];
    }

    public ArcaneTower GetFortress(ArcaneTeam team)
    {
        ArcaneTower[] a = team == ArcaneTeam.Player ? playerTowers : enemyTowers;
        return a[2];
    }

    public static ArcaneTeam Opponent(ArcaneTeam team) => team == ArcaneTeam.Player ? ArcaneTeam.Enemy : ArcaneTeam.Player;

    private bool PlayCard(ArcaneTeam team, ArcaneCard card, Vector3 where)
    {
        if (finished) return false;
        List<ArcaneCard> deck = team == ArcaneTeam.Player ? playerDeck : enemyDeck;
        int index = deck.IndexOf(card);
        int cost = Costs[(int)card];
        float energy = team == ArcaneTeam.Player ? playerEnergy : enemyEnergy;
        if (index < 0 || index >= 4 || energy + 0.0001f < cost) return false;
        bool spell = card == ArcaneCard.Fireball || card == ArcaneCard.Heal;
        if (!spell)
        {
            // Regular deployment stays on your own side. Destroying an enemy
            // lane tower unlocks a small forward deployment zone IN THAT LANE.
            // The same rule applies to the AI to keep matches fair.
            if (!CanDeployUnit(team, where)) return false;
            int lane = where.x < 0f ? 0 : 1;
            bool forward = IsForwardDeploy(team, where);
            where.x = lane == 0 ? -5f : 5f;
            if (forward)
                where.z = team == ArcaneTeam.Player
                    ? Mathf.Clamp(where.z, 2.5f, 7.5f)
                    : Mathf.Clamp(where.z, -7.5f, -2.5f);
            else
                where.z = team == ArcaneTeam.Player
                    ? Mathf.Clamp(where.z, -12f, -2.5f)
                    : Mathf.Clamp(where.z, 2.5f, 12f);
            SpawnUnit(team, card, where);
        }
        else ApplySpell(team, card, where);

        if (team == ArcaneTeam.Player) playerEnergy -= cost; else enemyEnergy -= cost;
        deck.RemoveAt(index);
        deck.Add(card);
        ArcaneSound.Play(0);
        return true;
    }

    // World coordinates: player starts at negative Z, enemy at positive Z.
    private static bool IsForwardDeploy(ArcaneTeam team, Vector3 where)
    {
        return team == ArcaneTeam.Player ? where.z > -1.1f : where.z < 1.1f;
    }

    private bool CanDeployUnit(ArcaneTeam team, Vector3 where)
    {
        if (!IsForwardDeploy(team, where)) return true;

        // Do not place units on the river, outside the conquered lane,
        // or right on top of the enemy fortress/tower.
        bool validZ = team == ArcaneTeam.Player
            ? where.z >= 2.5f && where.z <= 7.5f
            : where.z <= -2.5f && where.z >= -7.5f;
        if (!validZ) return false;

        int lane = where.x < 0f ? 0 : 1;
        float laneX = lane == 0 ? -5f : 5f;
        if (Mathf.Abs(where.x - laneX) > 2.2f) return false;

        ArcaneTower occupiedTower = GetLaneTower(Opponent(team), lane);
        return occupiedTower != null && !occupiedTower.Alive;
    }

    private void SpawnUnit(ArcaneTeam team, ArcaneCard card, Vector3 position)
    {
        GameObject root = new GameObject(team + "_" + card);
        root.transform.position = new Vector3(position.x, 0f, position.z);
        ArcaneUnit u = root.AddComponent<ArcaneUnit>();
        u.Setup(team, card);
        units.Add(u);
    }

    private void ApplySpell(ArcaneTeam team, ArcaneCard card, Vector3 point)
    {
        const float radius = 3.0f;
        if (card == ArcaneCard.Fireball)
        {
            foreach (ArcaneUnit u in units.ToArray())
                if (u && u.team != team && Vector3.Distance(u.transform.position, point) <= radius) u.TakeDamage(380f);
            ArcaneTower[] targets = team == ArcaneTeam.Player ? enemyTowers : playerTowers;
            foreach (ArcaneTower t in targets)
                if (t && t.Alive && Vector3.Distance(t.transform.position, point) <= radius) t.TakeDamage(230f);
            ArcaneFx.Burst(point, new Color(1f, 0.38f, 0.07f), 3f);
        }
        else
        {
            foreach (ArcaneUnit u in units.ToArray())
                if (u && u.team == team && Vector3.Distance(u.transform.position, point) <= radius) u.Heal(300f);
            ArcaneFx.Burst(point, new Color(0.25f, 1f, 0.45f), 3f);
        }
        ArcaneSound.Play(2);
    }

    private void TakeAiTurn()
    {
        if (finished) return;
        var playable = new List<ArcaneCard>();
        for (int i = 0; i < 4; i++)
            if (Costs[(int)enemyDeck[i]] <= enemyEnergy) playable.Add(enemyDeck[i]);
        if (playable.Count == 0) return;

        int threatenedLane = -1;
        foreach (ArcaneUnit u in units)
            if (u && u.team == ArcaneTeam.Player && u.transform.position.z > 2.5f)
            { threatenedLane = u.transform.position.x < 0 ? 0 : 1; break; }
        // Defend a threatened lane; otherwise diversify attacks while still
        // occasionally favouring the weaker enemy tower.
        int lane;
        if (threatenedLane >= 0)
        {
            lane = threatenedLane;
        }
        else
        {
            lane = UnityEngine.Random.value < 0.5f ? 0 : 1;
            ArcaneTower left = playerTowers[0];
            ArcaneTower right = playerTowers[1];
            // 35% tactical preference, 65% free lane choice.
            // Avoid a permanent preference when tower HP is tied.
            if (left.Alive && right.Alive && Mathf.Abs(left.health - right.health) > 10f && UnityEngine.Random.value < 0.35f)
                lane = left.health < right.health ? 0 : 1;
        }
        Vector3 position = new Vector3(lane == 0 ? -5f : 5f, 0, UnityEngine.Random.Range(4f, 7f));

        ArcaneCard choice = playable[UnityEngine.Random.Range(0, playable.Count)];
        if (playable.Contains(ArcaneCard.Fireball))
        {
            int cluster = 0;
            foreach (ArcaneUnit u in units)
                if (u && u.team == ArcaneTeam.Player && u.transform.position.z > -4f) cluster++;
            if (cluster >= 2)
            {
                choice = ArcaneCard.Fireball;
                foreach (ArcaneUnit u in units)
                    if (u && u.team == ArcaneTeam.Player) { position = u.transform.position; break; }
            }
        }
        if (choice == ArcaneCard.Heal)
        {
            ArcaneUnit hurt = null;
            foreach (ArcaneUnit u in units)
                if (u && u.team == ArcaneTeam.Enemy && u.health < u.maxHealth * 0.7f) { hurt = u; break; }
            if (hurt != null) position = hurt.transform.position;
            else
            {
                foreach (ArcaneCard c in playable)
                    if (c != ArcaneCard.Heal && c != ArcaneCard.Fireball) { choice = c; break; }
            }
        }
        if (choice == ArcaneCard.Fireball && position.z > 0f)
        {
            position = new Vector3(lane == 0 ? -5f : 5f, 0f, -7f);
        }
        PlayCard(ArcaneTeam.Enemy, choice, position);
    }

    public void FortressDestroyed(ArcaneTeam loser)
    {
        EndMatch(loser == ArcaneTeam.Enemy ? "VICTORY" : "DEFEAT");
    }

    private void FinishOnTime()
    {
        int playerLost = 0, enemyLost = 0;
        float playerHp = 0f, enemyHp = 0f;
        foreach (ArcaneTower t in playerTowers) { if (!t.Alive) playerLost++; playerHp += t.health; }
        foreach (ArcaneTower t in enemyTowers) { if (!t.Alive) enemyLost++; enemyHp += t.health; }
        if (enemyLost != playerLost) EndMatch(enemyLost > playerLost ? "VICTORY" : "DEFEAT");
        else if (Mathf.Abs(playerHp - enemyHp) > 0.01f) EndMatch(playerHp > enemyHp ? "VICTORY" : "DEFEAT");
        else EndMatch("DRAW");
    }

    private void EndMatch(string outcome)
    {
        if (finished) return;
        finished = true;
        result = outcome;
        selected = null;
        ArcaneSound.Play(outcome == "VICTORY" ? 3 : 4);
    }

    public void Restart()
    {
        BeginFreshMatch();
    }

    // Sakura UI visual layer. Original game state, card logic and Restart are preserved.
    private void OnGUI()
    {
        if (headerStyle == null)
        {
            headerStyle = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            headerStyle.normal.textColor = new Color(1f, .94f, .76f);
            smallStyle = new GUIStyle(GUI.skin.label) { fontSize = 13, alignment = TextAnchor.MiddleCenter };
            smallStyle.normal.textColor = Color.white;
        }

        float sw = Screen.width;
        float sh = Screen.height;
        float mid = sw * .5f;
        float uiScale = Mathf.Clamp(sw / 1080f, .65f, 1.15f);
        float panelH = 55f * uiScale;
        int remaining = Mathf.Max(0, Mathf.CeilToInt(timeRemaining));
        int minutes = remaining / 60;
        int seconds = remaining % 60;

        SakuraPanel(new Rect(8, 7, Mathf.Min(sw * .31f, 295f * uiScale), panelH), new Color(.16f, .26f, .32f, .96f));
        SakuraPanel(new Rect(sw - Mathf.Min(sw * .31f, 295f * uiScale) - 8, 7, Mathf.Min(sw * .31f, 295f * uiScale), panelH), new Color(.44f, .20f, .29f, .96f));
        SakuraText(new Rect(11, 8, Mathf.Min(sw * .31f, 295f * uiScale) - 6, panelH * .43f), "СИНЯ КОМАНДА  ⚡ " + playerEnergy.ToString("0.0") + "/10", 12, true);
        SakuraText(new Rect(11, 9 + panelH * .40f, Mathf.Min(sw * .31f, 295f * uiScale) - 6, panelH * .52f), TowerSummary(playerTowers), 11, false);
        SakuraText(new Rect(sw - Mathf.Min(sw * .31f, 295f * uiScale) - 5, 8, Mathf.Min(sw * .31f, 295f * uiScale) - 6, panelH * .43f), "ЧЕРВОНА КОМАНДА  ⚡ " + enemyEnergy.ToString("0.0") + "/10", 12, true);
        SakuraText(new Rect(sw - Mathf.Min(sw * .31f, 295f * uiScale) - 5, 9 + panelH * .40f, Mathf.Min(sw * .31f, 295f * uiScale) - 6, panelH * .52f), TowerSummary(enemyTowers), 11, false);

        SakuraPanel(new Rect(mid - 58f * uiScale, 5, 116f * uiScale, 45f * uiScale), new Color(.15f, .20f, .30f, .98f));
        SakuraText(new Rect(mid - 55f * uiScale, 6, 110f * uiScale, 42f * uiScale), minutes.ToString("00") + ":" + seconds.ToString("00"), 24, true);

        if (!finished)
        {
            if (playerDeck == null || playerDeck.Count < 4)
            {
                SakuraText(new Rect(0, sh - 80, sw, 35), "Колода ще не готова", 16, false);
                return;
            }
            float cardGap = 7f * uiScale;
            float cardW = Mathf.Min(105f * uiScale, (sw - 32f - cardGap * 3f) / 4f);
            float cardH = Mathf.Min(120f * uiScale, sh * .26f);
            float deckW = 4f * cardW + 3f * cardGap;
            float startX = mid - deckW * .5f;
            float deckY = sh - cardH - 5f;
            SakuraPanel(new Rect(startX - 8, deckY - 22f * uiScale, deckW + 16, cardH + 28f * uiScale), new Color(.15f, .20f, .28f, .90f));
            SakuraText(new Rect(startX, deckY - 22f * uiScale, deckW, 22f * uiScale),
                selected.HasValue ? "ОБРАНО: " + Names[(int)selected.Value] + " — натисни на поле" : "ОБЕРИ КАРТКУ", 12, true);
            for (int i = 0; i < 4; i++)
            {
                ArcaneCard c = playerDeck[i];
                Rect r = new Rect(startX + i * (cardW + cardGap), deckY, cardW, cardH);
                bool affordable = playerEnergy >= Costs[(int)c];
                bool isSelected = selected.HasValue && selected.Value == c;
                SakuraPanel(r, isSelected ? new Color(.44f, .35f, .17f, 1f) : new Color(.13f, .20f, .29f, .97f));
                Texture2D picture = Resources.Load<Texture2D>("ArcaneSakuraUI/" + c.ToString());
                if (picture != null)
                {
                    Rect art = new Rect(r.x + 5, r.y + 5, r.width - 10, Mathf.Max(20, r.height - 39f * uiScale));
                    GUI.DrawTexture(art, picture, ScaleMode.ScaleToFit, true);
                }
                SakuraText(new Rect(r.x + 3, r.yMax - 34f * uiScale, r.width - 6, 17f * uiScale), Names[(int)c], 10, true);
                SakuraText(new Rect(r.x + 3, r.yMax - 19f * uiScale, r.width - 6, 17f * uiScale), "⚡ " + Costs[(int)c], 12, true);
                if (!affordable) SakuraTint(r, new Color(.08f, .10f, .13f, .53f));
                if (isSelected) SakuraOutline(r, new Color(1f, .84f, .39f));
                GUI.enabled = affordable;
                if (GUI.Button(r, GUIContent.none, GUIStyle.none)) selected = c;
                GUI.enabled = true;
            }

            bool leftOpen = enemyTowers != null && enemyTowers.Length > 0 && enemyTowers[0] != null && !enemyTowers[0].Alive;
            bool rightOpen = enemyTowers != null && enemyTowers.Length > 1 && enemyTowers[1] != null && !enemyTowers[1].Alive;
            if (leftOpen || rightOpen)
                SakuraText(new Rect(mid - 170, 53, 340, 26),
                    leftOpen && rightOpen ? "Висадка за обома мостами відкрита" :
                    (leftOpen ? "Висадка за лівим мостом відкрита" : "Висадка за правим мостом відкрита"), 12, true);

            Event e = Event.current;
            if (selected.HasValue && arenaCamera != null && e.type == EventType.MouseDown && e.button == 0 &&
                e.mousePosition.y > 55f && e.mousePosition.y < deckY - 5f)
            {
                Ray ray = arenaCamera.ScreenPointToRay(new Vector3(e.mousePosition.x, sh - e.mousePosition.y, 0));
                Plane ground = new Plane(Vector3.up, Vector3.zero);
                float distance;
                if (ground.Raycast(ray, out distance))
                {
                    Vector3 at = ray.GetPoint(distance);
                    if (Mathf.Abs(at.x) <= 8.8f && Mathf.Abs(at.z) <= 14.8f && PlayCard(ArcaneTeam.Player, selected.Value, at))
                        selected = null;
                }
                e.Use();
            }
        }
        else
        {
            Rect finishPanel = new Rect(mid - Mathf.Min(190, sw * .45f), sh * .38f, Mathf.Min(380, sw * .9f), 162);
            SakuraPanel(finishPanel, new Color(.16f, .20f, .31f, .98f));
            SakuraText(new Rect(finishPanel.x + 5, finishPanel.y + 18, finishPanel.width - 10, 58), result, 23, true);
            if (GUI.Button(new Rect(mid - 92, finishPanel.y + 100, 184, 42), "ГРАТИ ЗНОВУ")) Restart();
        }
    }

    private static Texture2D sakuraPixel;
    private static Texture2D SakuraPixel
    {
        get
        {
            if (sakuraPixel == null)
            {
                sakuraPixel = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                sakuraPixel.SetPixel(0, 0, Color.white);
                sakuraPixel.Apply();
            }
            return sakuraPixel;
        }
    }
    private static void SakuraTint(Rect r, Color c)
    {
        Color old = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, SakuraPixel);
        GUI.color = old;
    }
    private static void SakuraOutline(Rect r, Color c)
    {
        SakuraTint(new Rect(r.x, r.y, r.width, 3), c);
        SakuraTint(new Rect(r.x, r.yMax - 3, r.width, 3), c);
        SakuraTint(new Rect(r.x, r.y, 3, r.height), c);
        SakuraTint(new Rect(r.xMax - 3, r.y, 3, r.height), c);
    }
    private static void SakuraPanel(Rect r, Color fill)
    {
        SakuraTint(r, new Color(.88f, .73f, .53f, 1f));
        SakuraTint(new Rect(r.x + 2, r.y + 2, r.width - 4, r.height - 4), fill);
    }
    private static void SakuraText(Rect r, string message, int size, bool bold)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.alignment = TextAnchor.MiddleCenter;
        style.fontSize = Mathf.Max(8, Mathf.RoundToInt(size * Mathf.Clamp(Screen.width / 1000f, .72f, 1.1f)));
        style.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        style.normal.textColor = new Color(1f, .95f, .84f);
        style.clipping = TextClipping.Clip;
        GUI.Label(r, message, style);
    }

    private string TowerSummary(ArcaneTower[] towers)
    {
        return $"Л {towers[0].health:0}   П {towers[1].health:0}   Ф {towers[2].health:0}";
    }
}



public class ArcaneUnit : MonoBehaviour
{
    public ArcaneTeam team;
    public ArcaneCard card;
    public float maxHealth;
    public float health;
    public bool Alive => health > 0f;
    private float damage, range, speed, detect, attackCooldown = 0f;
    private bool flying, buildingsOnly, airAttack;
    private int lane;
    private Transform art;
    private float step;

    public void Setup(ArcaneTeam owner, ArcaneCard unitCard)
    {
        team = owner; card = unitCard; lane = transform.position.x < 0 ? 0 : 1;
        switch (card)
        {
            case ArcaneCard.Warrior: maxHealth = 600; damage = 110; range = 1.5f; speed = 2.6f; detect = 4f; break;
            case ArcaneCard.Archer: maxHealth = 360; damage = 85; range = 5f; speed = 2.1f; detect = 7f; airAttack = true; break;
            case ArcaneCard.Golem: maxHealth = 1800; damage = 155; range = 1.7f; speed = 1.3f; detect = 5f; buildingsOnly = true; break;
            case ArcaneCard.Drone: maxHealth = 290; damage = 100; range = 3f; speed = 3.1f; detect = 6f; flying = true; airAttack = true; break;
        }
        health = maxHealth;
        GameObject visual = GameObject.CreatePrimitive(flying ? PrimitiveType.Sphere : card == ArcaneCard.Golem ? PrimitiveType.Cube : PrimitiveType.Capsule);
        visual.name = "Visual";
        visual.transform.SetParent(transform, false);
        visual.transform.localPosition = new Vector3(0, flying ? 1.8f : card == ArcaneCard.Golem ? .9f : .72f, 0);
        visual.transform.localScale = card == ArcaneCard.Golem ? new Vector3(1.25f, 1.7f, 1.25f) :
            flying ? new Vector3(.8f, .35f, .8f) : new Vector3(.7f, .7f, .7f);
        Collider col = visual.GetComponent<Collider>(); if (col) Destroy(col);
        Color color = team == ArcaneTeam.Player ? new Color(.18f, .67f, 1f) : new Color(1f, .30f, .25f);
        if (card == ArcaneCard.Golem) color = team == ArcaneTeam.Player ? new Color(.2f, .5f, .85f) : new Color(.8f, .35f, .3f);
        if (card == ArcaneCard.Archer) color = team == ArcaneTeam.Player ? new Color(.45f, 1f, .75f) : new Color(1f, .65f, .5f);
        visual.GetComponent<Renderer>().sharedMaterial = ArcaneFx.Material(color);
        art = visual.transform;
    }

    private void Update()
    {
        ArcaneGame game = ArcaneGame.Instance;
        if (!Alive || game == null || game.finished) return;
        step += Time.deltaTime * (flying ? 9f : 12f);
        Vector3 offset = art.localPosition;
        offset.y = (flying ? 1.8f : card == ArcaneCard.Golem ? .9f : .72f) + Mathf.Sin(step) * .07f;
        art.localPosition = offset;
        attackCooldown -= Time.deltaTime;

        ArcaneUnit targetUnit = null;
        float nearest = detect;
        if (!buildingsOnly)
            foreach (ArcaneUnit u in game.units)
            {
                if (!u || u == this || !u.Alive || u.team == team || (u.flying && !airAttack)) continue;
                float d = FlatDistance(transform.position, u.transform.position);
                if (d < nearest) { nearest = d; targetUnit = u; }
            }
        if (targetUnit)
        {
            FightOrMove(targetUnit.transform.position, range, () => targetUnit.TakeDamage(damage));
            return;
        }
        ArcaneTeam enemy = ArcaneGame.Opponent(team);
        ArcaneTower targetTower = game.GetLaneTower(enemy, lane);
        if (!targetTower.Alive) targetTower = game.GetFortress(enemy);
        if (targetTower.Alive)
        {
            // Waypoint keeps each unit near its lane when crossing the river.
            float bridgeX = lane == 0 ? -5f : 5f;
            if (team == ArcaneTeam.Player && transform.position.z < -1.2f && targetTower.transform.position.z > 1.2f)
            {
                FightOrMove(new Vector3(bridgeX, 0, 1.5f), .2f, null);
                return;
            }
            if (team == ArcaneTeam.Enemy && transform.position.z > 1.2f && targetTower.transform.position.z < -1.2f)
            {
                FightOrMove(new Vector3(bridgeX, 0, -1.5f), .2f, null);
                return;
            }
            FightOrMove(targetTower.transform.position, range + (targetTower.fortress ? 1.3f : .9f), () => targetTower.TakeDamage(damage));
        }
    }

    private void FightOrMove(Vector3 target, float distance, Action hit)
    {
        Vector3 dir = target - transform.position; dir.y = 0;
        if (dir.magnitude <= distance)
        {
            if (hit != null && attackCooldown <= 0f)
            {
                hit(); attackCooldown = card == ArcaneCard.Golem ? 1.7f : 1.05f;
                ArcaneFx.Shot(transform.position + Vector3.up, target + Vector3.up, team);
                ArcaneSound.Play(1);
            }
            return;
        }
        transform.position += dir.normalized * Mathf.Min(speed * Time.deltaTime, dir.magnitude - distance);
        if (dir.sqrMagnitude > .001f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 9f);
    }

    private static float FlatDistance(Vector3 a, Vector3 b) { a.y = b.y = 0; return Vector3.Distance(a, b); }
    public void TakeDamage(float amount)
    {
        if (!Alive) return;
        health = Mathf.Max(0f, health - amount);
        if (!Alive)
        {
            ArcaneFx.Burst(transform.position + Vector3.up * .7f, Color.yellow, .7f);
            ArcaneGame.Instance.units.Remove(this);
            Destroy(gameObject);
        }
    }
    public void Heal(float amount) { if (Alive) health = Mathf.Min(maxHealth, health + amount); }
}

public class ArcaneFx : MonoBehaviour
{
    private Vector3 start, end;
    private float life, total;
    private bool projectile;
    public static Material Material(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        if (!shader) shader = Shader.Find("Sprites/Default");
        var m = new Material(shader);
        m.color = color;
        return m;
    }
    public static void Shot(Vector3 from, Vector3 to, ArcaneTeam team)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        g.name = "MagicShot";
        Destroy(g.GetComponent<Collider>());
        g.transform.position = from;
        g.transform.localScale = Vector3.one * .26f;
        g.GetComponent<Renderer>().sharedMaterial = Material(team == ArcaneTeam.Player ? Color.cyan : new Color(1f, .36f, .2f));
        ArcaneFx fx = g.AddComponent<ArcaneFx>(); fx.start = from; fx.end = to; fx.total = fx.life = .2f; fx.projectile = true;
    }
    public static void Burst(Vector3 at, Color color, float size)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        g.name = "MagicBurst"; Destroy(g.GetComponent<Collider>());
        g.transform.position = at + Vector3.up * .35f;
        g.GetComponent<Renderer>().sharedMaterial = Material(color);
        ArcaneFx fx = g.AddComponent<ArcaneFx>(); fx.total = fx.life = .42f; fx.end = Vector3.one * size;
    }
    private void Update()
    {
        life -= Time.deltaTime;
        float t = 1f - Mathf.Clamp01(life / total);
        if (projectile) transform.position = Vector3.Lerp(start, end, t);
        else transform.localScale = Vector3.Lerp(Vector3.one * .15f, end, t);
        if (life <= 0f) Destroy(gameObject);
    }
}

public class ArcaneSound : MonoBehaviour
{
    private static AudioSource source;
    private static AudioClip[] clips;
    private void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.volume = .16f;
        clips = new AudioClip[5];
        float[] pitches = { 560f, 240f, 130f, 720f, 190f };
        for (int i = 0; i < clips.Length; i++) clips[i] = MakeTone(pitches[i], i == 3 ? .45f : .16f);
    }
    private static AudioClip MakeTone(float frequency, float seconds)
    {
        const int sampleRate = 22050;
        int length = Mathf.RoundToInt(sampleRate * seconds);
        float[] samples = new float[length];
        for (int i = 0; i < length; i++)
        {
            float t = i / (float)sampleRate;
            float fade = Mathf.Sin(Mathf.PI * i / Mathf.Max(1, length - 1));
            samples[i] = Mathf.Sin(t * frequency * Mathf.PI * 2f) * fade * .7f;
        }
        AudioClip c = AudioClip.Create("ArcaneTone", length, 1, sampleRate, false);
        c.SetData(samples, 0);
        return c;
    }
    public static void Play(int index)
    {
        if (source && clips != null && index >= 0 && index < clips.Length) source.PlayOneShot(clips[index]);
    }
}
