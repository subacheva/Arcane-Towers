using System;
using System.Collections.Generic;
using UnityEngine;

// Visual-only add-on. Never changes ArcaneGame, ArcaneTower, unit HP,
// colliders, animations in the original project, cards or AI.
namespace ArcaneTowers.SakuraMotion
{
    [DefaultExecutionOrder(31500)]
    [DisallowMultipleComponent]
    public sealed class SakuraMotionDirector2026 : MonoBehaviour
    {
        private const string UnitPath = "SakuraMotion2026/Units/";
        private const string EffectPath = "SakuraMotion2026/Effects/";

        private sealed class UnitView
        {
            public ArcaneUnit unit;
            public ArcaneTeam team;
            public SpriteRenderer renderer;
            public Sprite original;
            public Sprite[] walk;
            public Vector3 lastPosition;
            public Vector3 renderPosition;
            public float previousHp;
            public float walkingUntil;
            public float attackUntil;
            public float hitUntil;
            public float phase;
            public float stepFxAt;
            public Transform shadow;
        }

        private readonly Dictionary<ArcaneUnit, UnitView> tracked = new Dictionary<ArcaneUnit, UnitView>();
        private readonly HashSet<ArcaneFx> observedShots = new HashSet<ArcaneFx>();
        private readonly Dictionary<string, Sprite[]> effects = new Dictionary<string, Sprite[]>();
        private readonly Dictionary<string, Sprite[]> walks = new Dictionary<string, Sprite[]>();
        private readonly List<ArcaneUnit> expired = new List<ArcaneUnit>();
        private float nextDiscover;
        private float nextFxScan;
        private Sprite shadowSprite;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AddToExistingBattle()
        {
            if (ArcaneGame.Instance == null) return;
            if (FindFirstObjectByType<SakuraMotionDirector2026>() != null) return;
            new GameObject("__SakuraMotion2026_VisualOnly").AddComponent<SakuraMotionDirector2026>();
        }

        private static Sprite[] LoadFrames(string path, int count)
        {
            Sprite[] result = new Sprite[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = Resources.Load<Sprite>(path + "_" + i.ToString("00"));
                if (result[i] == null) return null;
            }
            return result;
        }

        private void Awake()
        {
            string[] kinds = { "SlashBlue", "SlashRed", "ArrowBlue", "ArrowRed",
                "SmashBlue", "SmashRed", "SpiritBlue", "SpiritRed", "DeathBlue", "DeathRed", "Dust" };
            foreach (string kind in kinds)
            {
                Sprite[] sequence = LoadFrames(EffectPath + kind, 6);
                if (sequence != null) effects[kind] = sequence;
            }
            string[] units = { "WarriorBlue", "WarriorRed", "GolemBlue", "GolemRed", "DroneBlue", "DroneRed" };
            foreach (string variant in units)
            {
                Sprite[] sequence = LoadFrames(UnitPath + variant + "_Walk", 4);
                if (sequence != null) walks[variant] = sequence;
            }
            shadowSprite = Resources.Load<Sprite>(EffectPath + "GroundShadow");
        }

        private void LateUpdate()
        {
            ArcaneGame game = ArcaneGame.Instance;
            if (game == null) return;
            if (Time.time >= nextDiscover)
            {
                nextDiscover = Time.time + .10f;
                DiscoverUnits();
            }
            if (Time.time >= nextFxScan)
            {
                nextFxScan = Time.time + .035f;
                ObserveAttacks();
            }
            UpdateUnits(game.finished);
        }

        private void DiscoverUnits()
        {
            foreach (ArcaneUnit unit in FindObjectsByType<ArcaneUnit>(FindObjectsInactive.Exclude))
            {
                if (unit == null || !unit.Alive || tracked.ContainsKey(unit)) continue;
                Transform art = unit.transform.Find("SakuraUnitArt");
                if (art == null) continue;
                SpriteRenderer sr = art.GetComponent<SpriteRenderer>();
                if (sr == null || sr.sprite == null) continue;
                string variant = unit.card.ToString() + (unit.team == ArcaneTeam.Player ? "Blue" : "Red");
                Sprite[] walkingFrames = null;
                // Archer's currently working full-body sprite is NEVER swapped.
                if (unit.card != ArcaneCard.Archer) walks.TryGetValue(variant, out walkingFrames);
                var view = new UnitView
                {
                    unit = unit, team = unit.team, renderer = sr, original = sr.sprite, walk = walkingFrames,
                    lastPosition = unit.transform.position, renderPosition = unit.transform.position,
                    previousHp = unit.health, phase = UnityEngine.Random.Range(0f, 6f)
                };
                if (shadowSprite != null) view.shadow = MakeShadow(unit);
                tracked.Add(unit, view);
            }
        }

        private Transform MakeShadow(ArcaneUnit unit)
        {
            GameObject go = new GameObject("__SakuraMotionGroundShadow");
            Transform t = go.transform;
            t.SetParent(unit.transform, false);
            t.localPosition = new Vector3(0f, .045f, 0f);
            t.localRotation = Quaternion.Euler(90f, 0f, 0f);
            float s = unit.card == ArcaneCard.Golem ? 1.35f : unit.card == ArcaneCard.Drone ? .62f : 0.85f;
            t.localScale = new Vector3(s, s * .52f, 1f);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = shadowSprite;
            sr.sortingOrder = 5;
            sr.color = new Color(1f, 1f, 1f, unit.card == ArcaneCard.Drone ? .42f : .63f);
            return t;
        }

        private void ObserveAttacks()
        {
            foreach (ArcaneFx fx in FindObjectsByType<ArcaneFx>(FindObjectsInactive.Exclude))
            {
                if (fx == null || fx.gameObject.name != "MagicShot" || !observedShots.Add(fx)) continue;
                // Each real attack produces a MagicShot. A tower fires from y=2.2,
                // whereas units fire from y=1.0. Only tag the latter as a unit attack.
                if (fx.transform.position.y > 1.65f) continue;
                UnitView closest = null;
                float best = 2.35f * 2.35f;
                foreach (UnitView view in tracked.Values)
                {
                    if (view.unit == null || !view.unit.Alive) continue;
                    float dx = view.unit.transform.position.x - fx.transform.position.x;
                    float dz = view.unit.transform.position.z - fx.transform.position.z;
                    float d2 = dx * dx + dz * dz;
                    if (d2 >= best) continue;
                    best = d2;
                    closest = view;
                }
                if (closest == null) continue;
                closest.attackUntil = Time.time + .34f;
                string family = closest.unit.card == ArcaneCard.Warrior ? "Slash" :
                    closest.unit.card == ArcaneCard.Archer ? "Arrow" :
                    closest.unit.card == ArcaneCard.Golem ? "Smash" : "Spirit";
                string color = closest.unit.team == ArcaneTeam.Player ? "Blue" : "Red";
                float size = closest.unit.card == ArcaneCard.Golem ? 2.35f :
                    closest.unit.card == ArcaneCard.Drone ? 1.55f : 1.75f;
                float ahead = closest.unit.team == ArcaneTeam.Player ? .60f : -.60f;
                SpawnEffect(family + color, closest.unit.transform.position + new Vector3(0f, 1.82f, ahead), size);
            }
            observedShots.RemoveWhere(fx => fx == null);
        }

        private void UpdateUnits(bool finished)
        {
            expired.Clear();
            foreach (KeyValuePair<ArcaneUnit, UnitView> entry in tracked)
            {
                ArcaneUnit unit = entry.Key;
                UnitView view = entry.Value;
                if (unit == null || !unit.Alive || view.renderer == null)
                {
                    // The original combat system destroys defeated units immediately.
                    // A separate short-lived animation makes the defeat visible.
                    string team = view.team == ArcaneTeam.Player ? "Blue" : "Red";
                    SpawnEffect("Death" + team, view.renderPosition + Vector3.up * 1.30f, 2.0f);
                    expired.Add(unit);
                    continue;
                }

                Vector3 world = unit.transform.position;
                float delta = (world - view.lastPosition).magnitude;
                view.lastPosition = world;
                view.renderPosition = world;
                if (delta > .0012f && delta < .52f) view.walkingUntil = Time.time + .15f;
                bool walking = !finished && Time.time < view.walkingUntil;
                float pace = unit.card == ArcaneCard.Golem ? 6f : unit.card == ArcaneCard.Drone ? 11f : 9f;
                view.phase += Time.deltaTime * (walking ? pace : 2f);
                float step = Mathf.Sin(view.phase);
                if (unit.health < view.previousHp - .02f) view.hitUntil = Time.time + .25f;
                view.previousHp = unit.health;
                bool attacking = !finished && Time.time < view.attackUntil;
                bool hurt = !finished && Time.time < view.hitUntil;

                // Existing scripts set the base pose in LateUpdate. Our late-order
                // visual-only additions do not alter the root or any colliders.
                Transform art = view.renderer.transform;
                Vector3 basePos = art.localPosition;
                Vector3 baseScale = art.localScale;
                Vector3 baseEuler = art.localEulerAngles;
                float bob = walking ? Mathf.Abs(step) * .055f : Mathf.Sin(view.phase) * .014f;
                float lean = walking ? step * 2.4f : 0f;
                if (unit.card == ArcaneCard.Drone) { bob += Mathf.Sin(Time.time * 4.5f) * .08f; lean *= 1.7f; }
                if (attacking) { bob += .055f; lean += Mathf.Sin((view.attackUntil - Time.time) * 25f) * 7f; }
                if (hurt) lean += Mathf.Sin(Time.time * 65f) * 6f;
                art.localPosition = basePos + new Vector3(walking ? step * .022f : 0f, bob, 0f);
                art.localRotation = Quaternion.Euler(baseEuler.x, baseEuler.y, baseEuler.z + lean);
                // Keep the exact width and height assigned by the active archer mod.
                float stretch = attacking ? .09f : walking ? .035f * Mathf.Abs(step) : 0f;
                art.localScale = new Vector3(baseScale.x * (1f + stretch), baseScale.y * (1f - stretch * .38f), baseScale.z);

                // Sprite sheet is deliberately not used for Archer: no changes to
                // her working proportions, front/back image or sprite importer.
                if (view.walk != null && view.walk.Length > 0)
                {
                    int frame = Mathf.FloorToInt(view.phase / (2f * Mathf.PI) * 4f) % view.walk.Length;
                    if (frame < 0) frame += view.walk.Length;
                    view.renderer.sprite = walking ? view.walk[frame] : view.original;
                }

                if (view.shadow != null)
                {
                    float shadowPulse = walking ? .95f + .045f * Mathf.Abs(step) : 1f;
                    float baseShadow = unit.card == ArcaneCard.Golem ? 1.35f : unit.card == ArcaneCard.Drone ? .62f : .85f;
                    view.shadow.localScale = new Vector3(baseShadow * shadowPulse, baseShadow * .50f, 1f);
                }
                if (walking && unit.card == ArcaneCard.Golem && Time.time >= view.stepFxAt)
                {
                    view.stepFxAt = Time.time + .49f;
                    SpawnEffect("Dust", world + Vector3.up * .12f, 1.15f);
                }
            }
            foreach (ArcaneUnit key in expired) tracked.Remove(key);
        }

        private void SpawnEffect(string name, Vector3 position, float scale)
        {
            Sprite[] sequence;
            if (!effects.TryGetValue(name, out sequence)) return;
            GameObject go = new GameObject("__SakuraMotionFX_" + name);
            go.transform.position = position;
            go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            go.transform.localScale = Vector3.one * scale;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sequence[0];
            sr.sortingOrder = 335;
            go.AddComponent<SakuraMotionFx2026>().Configure(sequence, 21f);
        }

        private void OnDestroy()
        {
            foreach (UnitView view in tracked.Values)
            {
                if (view.renderer != null && view.original != null) view.renderer.sprite = view.original;
            }
        }
    }
}
