using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Visual add-on for Arcane Towers. No edits to ArcaneGame, ArcaneTower, ArcaneUnit,
// scene files or existing materials. Delete PixelPolish2026 folder to uninstall.
[DefaultExecutionOrder(10000)]
public sealed class ArcanePixelPolish2026 : MonoBehaviour
{
    private enum ScreenMode { MainMenu, Countdown, Battle, Pause, Settings, About, Result }

    private static ArcanePixelPolish2026 active;
    private ScreenMode mode = ScreenMode.MainMenu;
    private ScreenMode previousSettingsMode = ScreenMode.MainMenu;
    private ArcaneGame battle;
    private readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
    private readonly List<GameObject> spawnedDecor = new List<GameObject>();
    private GUIStyle textStyle;
    private GUIStyle numberStyle;
    private GUIStyle titleStyle;
    private float countdown;
    private float audioLevel = 0.78f;
    private bool visualsInstalled;
    private bool useNewFloor = false; // Recovery: original terrain only
    private GameObject floorObject;
    private int aiSpeed = 1; // 0 slow, 1 standard, 2 fast. Changes only AI decision interval.
    private FieldInfo aiDelayField;
    private FieldInfo playerDeckField;
    private FieldInfo selectedCardField;
    private readonly Dictionary<MeshRenderer, bool> oldTerrainVisibility = new Dictionary<MeshRenderer, bool>();
    private bool terrainHidden;
    private float lastAiDelay = float.NaN;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoStart()
    {
        if (active != null || GameObject.Find("ArcanePixelPolish2026_Runtime") != null) return;
        if (ArcaneGame.Instance == null) return; // do not activate on unrelated scenes
        var obj = new GameObject("ArcanePixelPolish2026_Runtime");
        obj.AddComponent<ArcanePixelPolish2026>();
    }

    private void Awake()
    {
        if (active != null && active != this) { Destroy(gameObject); return; }
        active = this;
        battle = ArcaneGame.Instance;
        aiDelayField = typeof(ArcaneGame).GetField("aiDelay", BindingFlags.Instance | BindingFlags.NonPublic);
        playerDeckField = typeof(ArcaneGame).GetField("playerDeck", BindingFlags.Instance | BindingFlags.NonPublic);
        selectedCardField = typeof(ArcaneGame).GetField("selected", BindingFlags.Instance | BindingFlags.NonPublic);
        AudioListener.volume = audioLevel;
        foreach (string name in new[] {
            "Surroundings", "ArenaFloor", "MenuLandscape", "TeamBlue", "TeamRed", "TimerFrame", "DeckPanel",
            "CardFrame", "SelectedCard", "MenuPanel", "SmallButton", "BigButton", "ResultPanel",
            "Card_Warrior", "Card_Archer", "Card_Golem", "Card_Drone", "Card_Fireball", "Card_Heal",
            "FinalMenuBright", "FinalDialogBackground", "FinalGreenPanel", "FinalGreenButton" })
        {
            Texture2D tex = Resources.Load<Texture2D>("PixelPolish2026/" + name);
            if (tex != null) { tex.filterMode = FilterMode.Point; tex.wrapMode = TextureWrapMode.Clamp; textures[name] = tex; }
        }
        CreateWorldDecor();
        Time.timeScale = 0f;
        // The old ArcaneGame.OnGUI draws cards/HP even on title and result screens.
        // Temporarily disable its Unity callbacks; re-enable for the real match.
        if (battle != null) battle.enabled = false;
    }

    // Separate visual terrain. Only mesh renderers of old ground/bridges are toggled.
    // Original colliders and all combat scripts are preserved.
    private static readonly string[] OldTerrain = {
        "ArenaGround", "LeftLane", "RightLane", "River", "LeftBridge", "RightBridge", "BridgeRail"
    };

    // SAFETY RECOVERY: never hide original scene meshes or spawn unverified quads.
    // The previous package disabled the arena every time Play started.
    private void CreateWorldDecor()
    {
        if (visualsInstalled) return;
        visualsInstalled = true;
        var abandonedOverlay = GameObject.Find("PP2026_FinalTerrain");
        if (abandonedOverlay != null) floorObject = abandonedOverlay;
        SetTerrain(false);
    }

    private void SetTerrain(bool showNew)
    {
        useNewFloor = false;
        if (floorObject != null) floorObject.SetActive(false);
        foreach (var item in spawnedDecor)
            if (item != null) item.SetActive(false);
        foreach (string name in OldTerrain)
        {
            foreach (GameObject root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
                ToggleRendererRecursive(root.transform, name, false);
        }
        terrainHidden = false;
    }

    private void ToggleRendererRecursive(Transform current, string targetName, bool showNew)
    {
        if (current.name == targetName)
        {
            MeshRenderer renderer = current.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                if (!oldTerrainVisibility.ContainsKey(renderer))
                    oldTerrainVisibility[renderer] = renderer.enabled;
                renderer.enabled = !showNew;
            }
        }
        for (int i = 0; i < current.childCount; i++)
            ToggleRendererRecursive(current.GetChild(i), targetName, showNew);
    }

    private void AddFloor(string name, string textureName, float width, float depth, float height)
    {
        Texture2D texture = Tex(textureName);
        if (texture == null) { Debug.LogWarning("Pixel Polish: missing terrain texture " + textureName); return; }
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Texture");
        if (shader == null) { Debug.LogWarning("Pixel Polish: unlit shader not available"); return; }
        GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = name;
        quad.transform.SetParent(transform, false);
        quad.transform.position = new Vector3(0f, height, 0f);
        quad.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
        quad.transform.localScale = new Vector3(width, depth, 1f);
        Collider collider = quad.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
        var material = new Material(shader);
        material.name = "PixelPolish_Runtime_" + textureName;
        material.mainTexture = texture;
        if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", texture);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", Color.white);
        var rend = quad.GetComponent<MeshRenderer>();
        rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        rend.receiveShadows = false;
        rend.sharedMaterial = material;
        spawnedDecor.Add(quad);
    }

    private Texture2D Tex(string name)
    {
        Texture2D value;
        return textures.TryGetValue(name, out value) ? value : null;
    }

    private void Update()
    {
        if (battle == null) battle = ArcaneGame.Instance;
        if (battle == null) return;
        if (mode == ScreenMode.Countdown)
        {
            countdown -= Time.unscaledDeltaTime;
            if (countdown <= 0f) { mode = ScreenMode.Battle; Time.timeScale = 1f; lastAiDelay = float.NaN; if (battle != null) battle.enabled = true; }
        }
        if (mode == ScreenMode.Battle)
        {
            if (battle.finished) { mode = ScreenMode.Result; Time.timeScale = 0f; battle.enabled = false; }
            else AdjustAiFrequency();
        }
        if (battle != null)
            battle.enabled = (mode == ScreenMode.Battle);
    }

    private void AdjustAiFrequency()
    {
        if (aiDelayField == null || aiSpeed == 1) return;
        try
        {
            float current = (float)aiDelayField.GetValue(battle);
            if (float.IsNaN(lastAiDelay) || current > lastAiDelay + .65f)
            {
                current = aiSpeed == 0 ? 3.7f : 1.05f;
                aiDelayField.SetValue(battle, current);
            }
            lastAiDelay = current;
        }
        catch (Exception) { aiDelayField = null; }
    }

    private void StartBattle()
    {
        if (battle == null) return;
        battle.Restart();
        battle.enabled = false;
        lastAiDelay = float.NaN;
        mode = ScreenMode.Countdown;
        countdown = 3.55f;
        Time.timeScale = 0f;
    }

    private void ContinueBattle() { mode = ScreenMode.Battle; Time.timeScale = battle != null && battle.finished ? 0f : 1f; if (battle != null) battle.enabled = true; }
    private void OpenPause() { mode = ScreenMode.Pause; Time.timeScale = 0f; if (battle != null) battle.enabled = false; }
    private void GoMenu()
    {
        // Do not invoke the old Victory panel or reload the scene here.
        mode = ScreenMode.MainMenu;
        Time.timeScale = 0f;
        if (battle != null) battle.enabled = false;
        GUI.FocusControl(null);
    }
    private void OpenSettings() { previousSettingsMode = mode; mode = ScreenMode.Settings; }

    private void OnGUI()
    {
        if (battle == null || textures.Count == 0) return;
        // Lower GUI.depth is closer to the viewer. This hides the old card and
        // result panels beneath the full-screen menu, without touching ArcaneGame.
        int previousGuiDepth = GUI.depth;
        GUI.depth = -1000;
        SetStyles();
        float w = Screen.width, h = Screen.height;
        if (mode == ScreenMode.Battle)
        {
            DrawBattleHud(w, h);
            if (DrawButton(new Rect(w * .5f + 73f, 7f, 48f, 43f), "II", "SmallButton")) OpenPause();
        }
        else if (mode == ScreenMode.MainMenu) DrawMenu(w, h);
        else if (mode == ScreenMode.Countdown) DrawCountdown(w, h);
        else if (mode == ScreenMode.Pause) DrawPause(w, h);
        else if (mode == ScreenMode.Settings) DrawSettings(w, h);
        else if (mode == ScreenMode.About) DrawAbout(w, h);
        else if (mode == ScreenMode.Result) DrawResult(w, h);

        // No UnityEngine.Input usage: safe with the New Input System setting.
        Event e = Event.current;
        if (e != null && e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
        {
            if (mode == ScreenMode.Battle) OpenPause();
            else if (mode == ScreenMode.Pause) ContinueBattle();
            else if (mode == ScreenMode.Settings) mode = previousSettingsMode;
            else if (mode == ScreenMode.About) GoMenu();
            e.Use();
        }
        GUI.depth = previousGuiDepth;
    }

    private void SetStyles()
    {
        if (textStyle != null) return;
        textStyle = new GUIStyle(GUI.skin.label);
        textStyle.alignment = TextAnchor.MiddleCenter;
        textStyle.fontStyle = FontStyle.Bold;
        textStyle.normal.textColor = new Color(1f, .94f, .82f);
        textStyle.clipping = TextClipping.Clip;
        numberStyle = new GUIStyle(textStyle);
        numberStyle.normal.textColor = Color.white;
        titleStyle = new GUIStyle(textStyle);
        titleStyle.normal.textColor = new Color(1f, .78f, .42f);
    }

    private void Label(Rect rect, string message, int size, bool title = false)
    {
        GUIStyle s = title ? titleStyle : textStyle;
        s.fontSize = Mathf.Clamp(Mathf.RoundToInt(size * Mathf.Clamp(Screen.width / 1080f, .74f, 1.15f)), 9, 64);
        GUI.Label(rect, message, s);
    }

    private void Picture(string name, Rect rect)
    {
        Texture2D tex = Tex(name);
        if (tex != null) GUI.DrawTexture(rect, tex, ScaleMode.StretchToFill, true);
    }

    private static void Tint(Rect r, Color color)
    {
        Color old = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = old;
    }

    private string HpList(ArcaneTower[] towers)
    {
        if (towers == null || towers.Length < 3) return "HP: —";
        return "Л " + Hp(towers[0]) + "   П " + Hp(towers[1]) + "   Ф " + Hp(towers[2]);
    }
    private static string Hp(ArcaneTower t) { return t == null ? "—" : Mathf.Max(0f, t.health).ToString("0"); }

    private static float TeamHpRatio(ArcaneTower[] towers)
    {
        if (towers == null || towers.Length < 3) return 0f;
        float total = 0f;
        for (int i = 0; i < 3; i++) if (towers[i] != null) total += Mathf.Max(0f, towers[i].health);
        return Mathf.Clamp01(total / 6000f); // 1500 + 1500 + 3000
    }

    private void DrawBattleHud(float w, float h)
    {
        float scale = Mathf.Clamp(w / 1080f, .65f, 1.15f);
        float ph = 55f * scale;
        float tw = Mathf.Min(w * .31f, 295f * scale);
        float cx = w * .5f;
        Picture("TeamBlue", new Rect(8, 7, tw, ph));
        Picture("TeamRed", new Rect(w - tw - 8, 7, tw, ph));
        Label(new Rect(15, 8, tw - 15, ph * .44f), "✿ СИНЯ КОМАНДА   " + battle.playerEnergy.ToString("0.0") + "/10", 13);
        Label(new Rect(15, 8 + ph * .42f, tw - 15, ph * .45f), HpList(battle.playerTowers), 11);
        Label(new Rect(w - tw - 1, 8, tw - 15, ph * .44f), "ЧЕРВОНА КОМАНДА ✿", 13);
        Label(new Rect(w - tw - 1, 8 + ph * .42f, tw - 15, ph * .45f), HpList(battle.enemyTowers), 11);
        float leftRatio = TeamHpRatio(battle.playerTowers);
        float rightRatio = TeamHpRatio(battle.enemyTowers);
        Tint(new Rect(17, 7 + ph - 10f, tw - 34f, 5f), new Color(.08f, .08f, .16f, .92f));
        Tint(new Rect(17, 7 + ph - 10f, (tw - 34f) * leftRatio, 5f), new Color(.30f, .77f, 1f, .96f));
        Tint(new Rect(w - tw + 9f, 7 + ph - 10f, tw - 34f, 5f), new Color(.08f, .08f, .16f, .92f));
        Tint(new Rect(w - tw + 9f, 7 + ph - 10f, (tw - 34f) * rightRatio, 5f), new Color(1f, .33f, .45f, .96f));
        Picture("TimerFrame", new Rect(cx - 58f * scale, 5, 116f * scale, 45f * scale));
        int seconds = Mathf.Max(0, Mathf.CeilToInt(battle.timeRemaining));
        Label(new Rect(cx - 58f * scale, 5, 116f * scale, 42f * scale),
              (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00"), 24, true);

        if (battle.finished) return;
        List<ArcaneCard> cards = null;
        try { if (playerDeckField != null) cards = playerDeckField.GetValue(battle) as List<ArcaneCard>; }
        catch (Exception) { playerDeckField = null; }
        if (cards == null || cards.Count < 4) return;
        // Identical card rectangles to original OnGUI; original buttons remain usable.
        float gap = 7f * scale;
        float cw = Mathf.Min(105f * scale, (w - 32f - gap * 3f) / 4f);
        float ch = Mathf.Min(120f * scale, h * .26f);
        float dw = 4f * cw + 3f * gap;
        float startX = cx - dw * .5f;
        float top = h - ch - 5f;
        Picture("DeckPanel", new Rect(startX - 8f, top - 22f * scale, dw + 16f, ch + 28f * scale));
        Label(new Rect(startX, top - 24f * scale, dw, 22f * scale), "✿ ОБЕРИ КАРТУ ✿", 12, true);
        for (int i = 0; i < 4; i++)
        {
            ArcaneCard card = cards[i];
            Rect r = new Rect(startX + i * (cw + gap), top, cw, ch);
            bool affordable = battle.playerEnergy >= ArcaneGame.Costs[(int)card];
            Picture("CardFrame", r);
            Picture("Card_" + card.ToString(), new Rect(r.x + 6f * scale, r.y + 6f * scale,
                r.width - 12f * scale, r.height - 36f * scale));
            if (!affordable) Tint(new Rect(r.x + 5, r.y + 5, r.width - 10, r.height - 10), new Color(0f,0f,0f,.52f));
            Label(new Rect(r.x + 1, r.yMax - 34f * scale, r.width - 2, 17f * scale), ArcaneGame.Names[(int)card], 9);
            Label(new Rect(r.x + 1, r.yMax - 17f * scale, r.width - 2, 16f * scale), "✦ " + ArcaneGame.Costs[(int)card], 12, true);
            if (selectedCardField != null)
            {
                try
                {
                    object activeCard = selectedCardField.GetValue(battle);
                    if (activeCard is ArcaneCard && (ArcaneCard)activeCard == card)
                    {
                        Tint(new Rect(r.x, r.y, r.width, 3f), new Color(1f, .86f, .34f));
                        Tint(new Rect(r.x, r.yMax - 3f, r.width, 3f), new Color(1f, .86f, .34f));
                        Tint(new Rect(r.x, r.y, 3f, r.height), new Color(1f, .86f, .34f));
                        Tint(new Rect(r.xMax - 3f, r.y, 3f, r.height), new Color(1f, .86f, .34f));
                    }
                }
                catch (Exception) { selectedCardField = null; }
            }
            // Never intercept clicks on cards. ArcaneGame's original button rectangles
            // are identical and continue to handle selection and deployment unchanged.
        }
        // Dynamic elixir pips; the core game remains the sole owner of energy.
        float energyWidth = dw;
        float barY = Mathf.Max(57f, top - 44f * scale);
        float pip = (energyWidth - 9f * 3f) / 10f;
        for (int i = 0; i < 10; i++)
        {
            Color c = battle.playerEnergy > i + .5f ? new Color(.8f,.28f,1f,.92f) : new Color(.24f,.18f,.3f,.76f);
            Tint(new Rect(startX + i * (energyWidth / 10f), barY,
                Mathf.Max(3f, energyWidth / 10f - 3), 6f * scale),c);
        }
    }

    private bool DrawButton(Rect r, string caption, string skin = "BigButton")
    {
        Picture(Tex("FinalGreenButton") != null ? "FinalGreenButton" : skin, r);
        Label(r, caption, skin == "BigButton" ? 23 : 17, true);
        return GUI.Button(r, GUIContent.none, GUIStyle.none);
    }

    // Bright sakura garden illustration selected by the user, with real clickable hit areas.
    // The game stays paused and ArcaneGame.OnGUI stays disabled until Play / countdown.
    private void DrawMenu(float w, float h)
    {
        Texture2D bg = Tex("FinalMenuBright");
        if (bg == null)
        {
            // Safe fallback if the resource was not copied into the expected folder.
            DrawMenuFallback(w, h);
            return;
        }
        GUI.DrawTexture(new Rect(0f, 0f, w, h), bg, ScaleMode.ScaleAndCrop, true);
        float scale = Mathf.Max(w / (float)bg.width, h / (float)bg.height);
        float ox = (w - bg.width * scale) * .5f;
        float oy = (h - bg.height * scale) * .5f;
        if (MenuHotspot(new Rect(574f, 346f, 509f, 106f), ox, oy, scale)) StartBattle();
        if (MenuHotspot(new Rect(574f, 452f, 509f, 101f), ox, oy, scale)) OpenSettings();
        if (MenuHotspot(new Rect(574f, 554f, 509f, 101f), ox, oy, scale)) mode = ScreenMode.About;
        if (MenuHotspot(new Rect(574f, 656f, 509f, 100f), ox, oy, scale))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }

    private static bool MenuHotspot(Rect artworkRect, float offsetX, float offsetY, float scale)
    {
        Rect screenRect = new Rect(offsetX + artworkRect.x * scale,
            offsetY + artworkRect.y * scale, artworkRect.width * scale,
            artworkRect.height * scale);
        // Transparent button: the original image is the visual. We keep clicks functional.
        return GUI.Button(screenRect, GUIContent.none, GUIStyle.none);
    }

    private void DrawMenuFallback(float w, float h)
    {
        Tint(new Rect(0f,0f,w,h),new Color(.06f,.045f,.12f,1f));
        Picture("FinalDialogBackground", new Rect(0f, 0f, w, h));
        Tint(new Rect(0,0,w,h),new Color(.10f,.055f,.18f,.50f));
        float pw = Mathf.Min(500f,w*.78f);
        float ph = Mathf.Min(530f,h*.88f);
        Rect panel = new Rect((w-pw)*.5f,(h-ph)*.5f,pw,ph);
        Picture("FinalGreenPanel",panel);
        Label(new Rect(panel.x + 10, panel.y + 22, pw - 20, ph*.23f), "ARCANE TOWERS", 36, true);
        Label(new Rect(panel.x + 20, panel.y + ph*.25f, pw-40, 44f), "✿ САКУРА  •  САМУРАЇ  •  МАГІЯ ✿", 14);
        float bw = Mathf.Min(330f,pw*.74f);
        float bh = Mathf.Min(78f,ph*.17f);
        float bx=panel.center.x-bw*.5f;
        if(DrawButton(new Rect(bx,panel.y+ph*.385f,bw,bh*.82f),"▶  ГРАТИ")) StartBattle();
        if(DrawButton(new Rect(bx,panel.y+ph*.535f,bw,bh*.75f),"⚙ НАЛАШТУВАННЯ","SmallButton")) OpenSettings();
        if(DrawButton(new Rect(bx,panel.y+ph*.685f,bw,bh*.75f),"ПРО ГРУ","SmallButton")) mode = ScreenMode.About;
        if(DrawButton(new Rect(bx,panel.y+ph*.825f,bw,bh*.66f),"ВИХІД","SmallButton"))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }

    private void DrawAbout(float w, float h)
    {
        Tint(new Rect(0f,0f,w,h),new Color(.07f,.04f,.14f,1f));
        Picture("FinalDialogBackground",new Rect(0f,0f,w,h));
        Tint(new Rect(0f,0f,w,h),new Color(.025f,.09f,.05f,.39f));
        float pw=Mathf.Min(540f,w*.86f),ph=Mathf.Min(440f,h*.83f);
        Rect panel=new Rect((w-pw)*.5f,(h-ph)*.5f,pw,ph);
        Picture("FinalGreenPanel",panel);
        Label(new Rect(panel.x+14,panel.y+25,pw-28,55),"ARCANE TOWERS",32,true);
        Label(new Rect(panel.x+25,panel.y+95,pw-50,70),"Японська тактична стратегія\nСамураї • Сакура • Магія",17);
        Label(new Rect(panel.x+25,panel.y+181,pw-50,55),"4 хвилини • 2 дороги • 6 карт",16);
        Label(new Rect(panel.x+25,panel.y+240,pw-50,48),"Знищ головну фортецю противника!",15);
        if(DrawButton(new Rect(panel.x+pw*.20f,panel.y+ph-80f,pw*.60f,51f),"НАЗАД","SmallButton")) GoMenu();
    }

    private void DrawCountdown(float w, float h)
    {
        // Keep the actual arena visible, but conceal the old HUD until START.
        Tint(new Rect(0f,0f,w,h),new Color(.08f,.04f,.15f,.70f));
        Tint(new Rect(0f,0f,w,Mathf.Min(72f,h*.15f)),new Color(.06f,.04f,.11f,.98f));
        Tint(new Rect(0f,h*.77f,w,h*.23f),new Color(.06f,.04f,.11f,.98f));
        string text = countdown > .6f ? Mathf.Clamp(Mathf.CeilToInt(countdown - .55f),1,3).ToString() : "СТАРТ!";
        Label(new Rect(0,h*.35f,w,h*.24f),text,60,true);
    }

    private void DrawPause(float w,float h)
    {
        Picture("FinalDialogBackground", new Rect(0f, 0f, w, h));
        Tint(new Rect(0f,0f,w,h),new Color(.025f,.09f,.05f,.49f));
        float pw=Mathf.Min(w*.82f,465f),ph=Mathf.Min(h*.87f,460f);
        Rect p=new Rect((w-pw)*.5f,(h-ph)*.5f,pw,ph);
        Picture("FinalGreenPanel",p);
        Label(new Rect(p.x,p.y+22,pw,63),"ПАУЗА",31,true);
        float bx=p.x+pw*.18f,bw=pw*.64f,bh=58f;
        if(DrawButton(new Rect(bx,p.y+ph*.29f,bw,bh),"▶ ПРОДОВЖИТИ","SmallButton")) ContinueBattle();
        if(DrawButton(new Rect(bx,p.y+ph*.48f,bw,bh),"НАЛАШТУВАННЯ","SmallButton")) OpenSettings();
        if(DrawButton(new Rect(bx,p.y+ph*.67f,bw,bh),"↻ РЕСТАРТ","SmallButton")) StartBattle();
        if(DrawButton(new Rect(bx,p.y+ph*.84f,bw,bh*.7f),"ДО МЕНЮ","SmallButton")) GoMenu();
    }

    private void DrawSettings(float w,float h)
    {
        Picture("FinalDialogBackground", new Rect(0f, 0f, w, h));
        Tint(new Rect(0f,0f,w,h),new Color(.025f,.09f,.05f,.48f));
        float pw=Mathf.Min(w*.85f,470f),ph=Mathf.Min(h*.87f,430f);
        Rect p=new Rect((w-pw)*.5f,(h-ph)*.5f,pw,ph);
        Picture("FinalGreenPanel",p);
        Label(new Rect(p.x,p.y+20,pw,60),"НАЛАШТУВАННЯ",28,true);
        Label(new Rect(p.x+24,p.y+ph*.25f,pw-48,29),"ЗАГАЛЬНА ГУЧНІСТЬ  " + Mathf.RoundToInt(audioLevel*100f) + "%",17);
        audioLevel=GUI.HorizontalSlider(new Rect(p.x+pw*.14f,p.y+ph*.35f,pw*.72f,30),audioLevel,0f,1f);
        AudioListener.volume=audioLevel;
        Label(new Rect(p.x,p.y+ph*.45f,pw,30),"ШВИДКІСТЬ РІШЕНЬ ШІ",17);
        string[] dif={"ЛЕГКО", "ЗВИЧАЙНО", "ШВИДКО"};
        float g=pw*.27f, gx=p.x+pw*.08f;
        for(int i=0;i<3;i++)
        {
            Rect r=new Rect(gx+i*(g+pw*.015f),p.y+ph*.55f,g,40);
            Picture("FinalGreenButton",r);
            if (aiSpeed==i) Tint(new Rect(r.x+5,r.yMax-5,r.width-10,3), new Color(1f,.85f,.36f,.95f));
            Label(r,dif[i],11);
            if(GUI.Button(r,GUIContent.none,GUIStyle.none)) { aiSpeed=i; lastAiDelay=float.NaN; }
        }
        Label(new Rect(p.x+12,p.y+ph*.69f,pw-24,22),"Режими змінюють частоту ходів, не тактику ШІ",11);
        Label(new Rect(p.x+pw*.17f,p.y+ph*.745f,pw*.66f,40f),
            "АРЕНА: СТАБІЛЬНА ВЕРСІЯ", 12);
        if(DrawButton(new Rect(p.x+pw*.27f,p.y+ph*.865f,pw*.46f,40f),"НАЗАД","SmallButton")) mode=previousSettingsMode;
    }

    private void DrawResult(float w,float h)
    {
        Picture("FinalDialogBackground", new Rect(0f,0f,w,h));
        Tint(new Rect(0f,0f,w,h),new Color(.025f,.09f,.05f,.45f));
        float pw=Mathf.Min(560f,w*.78f),ph=Mathf.Min(395f,h*.75f);
        Rect p=new Rect((w-pw)*.5f,(h-ph)*.5f,pw,ph);
        Picture("FinalGreenPanel",p);
        string result=battle.result;
        string title=result=="VICTORY"?"✿ ПЕРЕМОГА ✿":result=="DEFEAT"?"ПОРАЗКА":"НІЧИЯ";
        Label(new Rect(p.x+20,p.y+ph*.13f,pw-40,ph*.26f),title,39,true);
        Label(new Rect(p.x+20,p.y+ph*.40f,pw-40,36),"ARCANE TOWERS",17);
        float bx=p.x+pw*.17f,bw=pw*.66f;
        if(DrawButton(new Rect(bx,p.y+ph*.59f,bw,60f),"↻ ГРАТИ ЩЕ РАЗ","SmallButton")) StartBattle();
        if(DrawButton(new Rect(bx,p.y+ph*.81f,bw,48f),"ДО МЕНЮ","SmallButton")) GoMenu();
    }

    private void OnDestroy()
    {
        if(active==this) active=null;
        if (battle != null) battle.enabled = true;
        Time.timeScale=1f;
        // All generated quad/material objects are runtime-only; do not alter scene assets.
        foreach (KeyValuePair<MeshRenderer, bool> pair in oldTerrainVisibility)
            if (pair.Key != null) pair.Key.enabled = pair.Value;
        foreach (var obj in spawnedDecor)
        {
            if (obj == null) continue;
            MeshRenderer renderer = obj.GetComponent<MeshRenderer>();
            if (renderer != null && renderer.sharedMaterial != null) Destroy(renderer.sharedMaterial);
            Destroy(obj);
        }
    }
}
