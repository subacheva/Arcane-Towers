using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Self-contained visual/audio add-on. Does not modify gameplay classes or HP.
[DisallowMultipleComponent]
public sealed class SakuraCombatV2 : MonoBehaviour
{
    private readonly Dictionary<int, float> lastHp = new Dictionary<int, float>();
    private readonly HashSet<int> seenUnits = new HashSet<int>();
    private readonly Dictionary<int, Vector3> previousPositions = new Dictionary<int, Vector3>();
    private readonly Dictionary<int, float> attackGlowAt = new Dictionary<int, float>();
    private AudioSource audioSource;
    private AudioClip[] clips;
    private float nextCheck;
    private float nextPetals;
    private bool wasFinished;
    private bool muted;
    private Texture2D pixel;
    private GUIStyle headingStyle;
    private GUIStyle detailStyle;

    private static float ReadFloat(object source, string name, float fallback)
    {
        if (source == null) return fallback;
        var t = source.GetType();
        var f = t.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (f != null)
        {
            object v = f.GetValue(source);
            if (v is float) return (float)v;
            if (v is int) return (int)v;
        }
        var p = t.GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (p != null)
        {
            object v = p.GetValue(source, null);
            if (v is float) return (float)v;
            if (v is int) return (int)v;
        }
        return fallback;
    }

    private static int StableKey(UnityEngine.Object obj) { return obj == null ? 0 : obj.GetHashCode(); }

    private void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = 0.12f;
        clips = new AudioClip[] { Tone("sakura_hit", 320f, .09f), Tone("sakura_spawn", 560f, .18f), Tone("sakura_burst", 160f, .32f) };
        pixel = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        pixel.SetPixel(0, 0, Color.white); pixel.Apply();
    }

    private AudioClip Tone(string name, float frequency, float seconds)
    {
        const int sampleRate = 22050;
        int count = Mathf.Max(32, Mathf.FloorToInt(seconds * sampleRate));
        float[] data = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = Mathf.Pow(1f - (float)i / count, 2f);
            data[i] = Mathf.Sin(2f * Mathf.PI * (frequency * t + t * t * 180f)) * envelope * .13f;
        }
        AudioClip clip = AudioClip.Create(name, count, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private void Sound(int index)
    {
        if (muted || audioSource == null || clips == null) return;
        audioSource.PlayOneShot(clips[Mathf.Clamp(index, 0, clips.Length - 1)]);
    }

    private void Update()
    {
        ArcaneGame game = ArcaneGame.Instance;
        if (game == null) return;
        if (Time.time >= nextCheck)
        {
            nextCheck = Time.time + .11f;
            ObserveUnits();
            ObserveTowers(game.playerTowers);
            ObserveTowers(game.enemyTowers);
        }
        if (Time.time >= nextPetals)
        {
            nextPetals = Time.time + UnityEngine.Random.Range(.4f, .9f);
            Vector3 pos = new Vector3(UnityEngine.Random.Range(-8.5f, 8.5f), 1.2f, UnityEngine.Random.Range(-12f, 12f));
            Burst(pos, new Color(1f, .55f, .8f), 3, .3f, .65f);
        }
        if (game.finished && !wasFinished) { Sound(2); wasFinished = true; }
        if (!game.finished && wasFinished) { lastHp.Clear(); seenUnits.Clear(); previousPositions.Clear(); wasFinished = false; }
    }

    private void ObserveUnits()
    {
        ArcaneUnit[] units = FindObjectsByType<ArcaneUnit>(FindObjectsInactive.Exclude);
        foreach (ArcaneUnit unit in units)
        {
            if (unit == null) continue;
            int key = StableKey(unit);
            if (seenUnits.Add(key))
            {
                Burst(unit.transform.position + Vector3.up * .4f, new Color(.55f, .35f, 1f), 12, .8f, .6f);
                Sound(1);
            }
            float hp = ReadFloat(unit, "health", -1f);
            float oldHp;
            if (hp >= 0f && lastHp.TryGetValue(key, out oldHp) && hp < oldHp - .05f)
            {
                Burst(unit.transform.position + Vector3.up * .45f, new Color(1f, .77f, .28f), 5, .38f, .24f);
                Sound(0);
                if (hp <= 0f) Burst(unit.transform.position, new Color(1f, .4f, .73f), 16, 1.1f, .8f);
            }
            if (hp >= 0f) lastHp[key] = hp;
            Vector3 oldPosition;
            if (previousPositions.TryGetValue(key, out oldPosition))
            {
                float movement = (unit.transform.position - oldPosition).sqrMagnitude;
                if (movement > .001f && movement < 4f && Time.time > ReadGlow(key))
                {
                    attackGlowAt[key] = Time.time + .55f;
                    Burst(unit.transform.position + Vector3.up * .15f, new Color(.6f, .8f, 1f), 2, .16f, .18f);
                }
            }
            previousPositions[key] = unit.transform.position;
        }
    }

    private float ReadGlow(int key) { float t; return attackGlowAt.TryGetValue(key, out t) ? t : 0f; }

    private void ObserveTowers(ArcaneTower[] towers)
    {
        if (towers == null) return;
        foreach (ArcaneTower tower in towers)
        {
            if (tower == null) continue;
            int key = StableKey(tower);
            float hp = tower.health;
            float old;
            if (lastHp.TryGetValue(key, out old) && hp < old - .1f)
            {
                Burst(tower.transform.position + Vector3.up * .7f, new Color(1f, .7f, .25f), 12, 1.0f, .5f);
                Sound(0);
                if (hp <= 0f)
                {
                    Burst(tower.transform.position + Vector3.up * .8f, new Color(1f, .45f, .75f), 48, 2.5f, 1.5f);
                    Sound(2);
                }
            }
            lastHp[key] = hp;
        }
    }

    private void Burst(Vector3 center, Color color, int count, float speed, float lifetime)
    {
        GameObject go = new GameObject("SakuraVFX_Transient");
        go.transform.position = center;
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        // Unity 6.6 may auto-start a newly added ParticleSystem before configuration.
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.loop = false;
        main.playOnAwake = false;
        main.duration = .1f;
        main.startLifetime = lifetime;
        main.startSpeed = speed;
        main.startSize = .10f;
        main.startColor = color;
        main.maxParticles = 80;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = ps.emission;
        emission.enabled = false;
        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = .16f;
        var velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.y = new ParticleSystem.MinMaxCurve(.1f);
        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        // Unity's built-in default particle shader/material is used if present.
        ps.Play();
        ps.Emit(count);
        Destroy(go, lifetime + .4f);
    }

    // The match result panel is owned by ArcaneGame.OnGUI.
    // Keep this legacy method inert to prevent duplicate result UI.
    private void DisabledLegacyResultPanel()
    {
        ArcaneGame game = ArcaneGame.Instance;
        if (game == null || !game.finished) return;
        if (headingStyle == null)
        {
            headingStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 28, fontStyle = FontStyle.Bold };
            headingStyle.normal.textColor = new Color(1f, .85f, .55f);
            detailStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 16 };
            detailStyle.normal.textColor = Color.white;
        }
        float w = Mathf.Min(410f, Screen.width - 20f);
        Rect area = new Rect((Screen.width - w) / 2f, Screen.height * .33f, w, 175f);
        Color prev = GUI.color;
        GUI.color = new Color(.08f, .09f, .18f, .94f); GUI.DrawTexture(area, pixel);
        GUI.color = new Color(.96f, .74f, .47f); GUI.Box(area, GUIContent.none);
        GUI.color = prev;
        GUI.Label(new Rect(area.x + 8f, area.y + 15f, w - 16f, 45f), "✿ ARCANE TOWERS ✿", headingStyle);
        GUI.Label(new Rect(area.x + 8f, area.y + 60f, w - 16f, 35f), game.result ?? "Бій завершено", detailStyle);
        if (GUI.Button(new Rect(area.x + 75f, area.y + 110f, w - 150f, 42f), "↻  ЗІГРАТИ ЗНОВУ"))
        {
            MethodInfo restart = typeof(ArcaneGame).GetMethod("Restart", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance, null, Type.EmptyTypes, null);
            if (restart != null) { restart.Invoke(game, null); lastHp.Clear(); seenUnits.Clear(); previousPositions.Clear(); wasFinished = false; }
        }
    }

    private void OnDestroy() { if (pixel != null) Destroy(pixel); }
}
