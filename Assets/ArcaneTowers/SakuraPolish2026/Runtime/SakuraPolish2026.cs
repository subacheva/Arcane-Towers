using System.Collections.Generic;
using UnityEngine;

// Separate, removable presentation layer. The game's combat, cards and scene are untouched.
namespace ArcaneTowers.VisualPolish
{
    [DefaultExecutionOrder(21000)]
    public sealed class SakuraPolish2026 : MonoBehaviour
    {
        private const string ResourcesRoot = "SakuraPolish2026/VFX/";
        private readonly Dictionary<string, Sprite[]> sequences = new Dictionary<string, Sprite[]>();
        private readonly HashSet<ArcaneFx> decoratedFx = new HashSet<ArcaneFx>();
        private readonly Dictionary<ArcaneUnit, float> unitHealth = new Dictionary<ArcaneUnit, float>();
        private readonly Dictionary<ArcaneUnit, Vector3> unitPositions = new Dictionary<ArcaneUnit, Vector3>();
        private readonly Dictionary<ArcaneUnit, float> nextFootstep = new Dictionary<ArcaneUnit, float>();
        private readonly Dictionary<ArcaneTower, float> towerHealth = new Dictionary<ArcaneTower, float>();
        private float nextScan;
        private bool wasFinished;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void LaunchInArcaneArena()
        {
            if (ArcaneGame.Instance == null) return;
            if (FindFirstObjectByType<SakuraPolish2026>() != null) return;
            new GameObject("__SakuraPolish2026_VisualOnly").AddComponent<SakuraPolish2026>();
        }

        private void Awake()
        {
            string[] names = { "Fire", "Heal", "ShotBlue", "ShotRed", "Hit", "Petal", "Dust" };
            foreach (string name in names)
            {
                Sprite[] frames = new Sprite[8];
                for (int i = 0; i < frames.Length; i++)
                    frames[i] = Resources.Load<Sprite>(ResourcesRoot + name + "_" + i.ToString("00"));
                // Do not replace any original effects if artwork was not imported correctly.
                if (frames[0] != null && frames[7] != null)
                    sequences[name] = frames;
                else
                    Debug.LogWarning("Sakura Polish: missing sprite sequence " + name + ". Original effects remain visible.");
            }
            AudioClip music = Resources.Load<AudioClip>("SakuraPolish2026/Audio/SakuraAmbient");
            if (music != null)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();
                source.clip = music;
                source.loop = true;
                source.playOnAwake = false;
                source.spatialBlend = 0f;
                source.volume = 0.06f;
                source.Play();
            }
        }

        private void Update()
        {
            ArcaneGame game = ArcaneGame.Instance;
            if (game == null) return;
            if (Time.time < nextScan) return;
            nextScan = Time.time + 0.08f;

            foreach (ArcaneFx fx in FindObjectsByType<ArcaneFx>(FindObjectsInactive.Exclude))
            {
                if (fx == null) continue;
                if (decoratedFx.Add(fx)) DecorateFx(fx);
                Transform oldVisual = fx.transform.Find("SakuraSpellArt");
                if (oldVisual != null)
                {
                    SpriteRenderer oldSprite = oldVisual.GetComponent<SpriteRenderer>();
                    if (oldSprite != null && fx.transform.Find("__SakuraPolishSprite") != null)
                        oldSprite.enabled = false;
                }
            }

            foreach (ArcaneUnit unit in FindObjectsByType<ArcaneUnit>(FindObjectsInactive.Exclude))
            {
                if (unit == null || !unit.Alive) continue;
                float previousHp;
                if (unitHealth.TryGetValue(unit, out previousHp) && unit.health < previousHp - 0.5f)
                    SpawnAt("Hit", unit.transform.position + Vector3.up * 1.55f, 1.25f, 20f);
                unitHealth[unit] = unit.health;

                Vector3 oldPosition;
                if (unitPositions.TryGetValue(unit, out oldPosition) && unit.card != ArcaneCard.Drone)
                {
                    float move = (unit.transform.position - oldPosition).magnitude;
                    float next;
                    nextFootstep.TryGetValue(unit, out next);
                    if (move > 0.025f && move < 0.65f && Time.time >= next)
                    {
                        SpawnAt("Dust", unit.transform.position + Vector3.up * 0.05f, 0.8f, 16f);
                        nextFootstep[unit] = Time.time + 0.39f;
                    }
                }
                unitPositions[unit] = unit.transform.position;
            }

            ObserveTowers(game.playerTowers);
            ObserveTowers(game.enemyTowers);
            if (game.finished && !wasFinished)
            {
                wasFinished = true;
                SpawnAt("Petal", new Vector3(0f, 2.2f, 0f), 5.0f, 10f);
                SpawnAt("Petal", new Vector3(-5f, 2.2f, 0f), 3.0f, 10f);
                SpawnAt("Petal", new Vector3(5f, 2.2f, 0f), 3.0f, 10f);
            }
            if (!game.finished) wasFinished = false;
            decoratedFx.RemoveWhere(fx => fx == null);
        }

        private void ObserveTowers(ArcaneTower[] towers)
        {
            if (towers == null) return;
            foreach (ArcaneTower tower in towers)
            {
                if (tower == null) continue;
                float previous;
                if (towerHealth.TryGetValue(tower, out previous) && tower.health < previous - 1f)
                {
                    SpawnAt("Hit", tower.transform.position + Vector3.up * 2.0f, 1.8f, 20f);
                    if (!tower.Alive)
                    {
                        SpawnAt("Fire", tower.transform.position + Vector3.up * 1.5f, 3.5f, 15f);
                        SpawnAt("Petal", tower.transform.position + Vector3.up * 1.75f, 3.5f, 12f);
                    }
                }
                towerHealth[tower] = tower.health;
            }
        }

        private void DecorateFx(ArcaneFx fx)
        {
            bool shot = fx.gameObject.name == "MagicShot";
            if (!shot && fx.gameObject.name != "MagicBurst") return;
            string key;
            float size;
            if (shot)
            {
                Renderer original = fx.GetComponent<Renderer>();
                Color color = original != null && original.sharedMaterial != null ? original.sharedMaterial.color : Color.cyan;
                key = color.r > color.b * 1.35f ? "ShotRed" : "ShotBlue";
                size = 1.4f;
            }
            else
            {
                Renderer original = fx.GetComponent<Renderer>();
                Color color = original != null && original.sharedMaterial != null ? original.sharedMaterial.color : Color.red;
                key = color.g > color.r * 1.35f ? "Heal" : "Fire";
                size = key == "Heal" ? 2.7f : 3.2f;
            }
            Sprite[] frames;
            if (!sequences.TryGetValue(key, out frames)) return;
            GameObject child = new GameObject("__SakuraPolishSprite");
            child.transform.SetParent(fx.transform, false);
            child.transform.localPosition = Vector3.zero;
            child.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            child.transform.localScale = Vector3.one * size;
            SpriteRenderer renderer = child.AddComponent<SpriteRenderer>();
            renderer.sortingOrder = 300;
            renderer.sprite = frames[0];
            SakuraPolishFrame2026 anim = child.AddComponent<SakuraPolishFrame2026>();
            anim.Configure(frames, shot ? 36f : 20f, false, size);
            Renderer previous = fx.GetComponent<Renderer>();
            if (previous != null) previous.enabled = false;
        }

        private void SpawnAt(string key, Vector3 position, float scale, float fps)
        {
            Sprite[] frames;
            if (!sequences.TryGetValue(key, out frames)) return;
            GameObject go = new GameObject("SakuraPolishFX_" + key);
            go.transform.position = position;
            go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            go.transform.localScale = Vector3.one * scale;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = frames[0];
            sr.sortingOrder = 305;
            go.AddComponent<SakuraPolishFrame2026>().Configure(frames, fps, true, scale);
        }
    }

    // Frame animation is applied ONLY to temporary graphic objects.
    public sealed class SakuraPolishFrame2026 : MonoBehaviour
    {
        private Sprite[] frames;
        private SpriteRenderer renderer;
        private float fps;
        private float elapsed;
        private bool destroyWhenDone;
        private float worldScale = 1f;

        public void Configure(Sprite[] images, float framesPerSecond, bool selfDestroy, float size)
        {
            frames = images;
            fps = Mathf.Max(1f, framesPerSecond);
            destroyWhenDone = selfDestroy;
            worldScale = size;
            renderer = GetComponent<SpriteRenderer>();
        }

        private void LateUpdate()
        {
            if (transform.parent != null)
            {
                Vector3 parentScale = transform.parent.lossyScale;
                transform.localScale = new Vector3(worldScale / Mathf.Max(0.001f, Mathf.Abs(parentScale.x)),
                    worldScale / Mathf.Max(0.001f, Mathf.Abs(parentScale.y)),
                    worldScale / Mathf.Max(0.001f, Mathf.Abs(parentScale.z)));
            }
            if (frames == null || frames.Length == 0 || renderer == null) return;
            elapsed += Time.deltaTime;
            int index = Mathf.FloorToInt(elapsed * fps);
            if (index >= frames.Length)
            {
                if (destroyWhenDone) Destroy(gameObject);
                else renderer.sprite = frames[frames.Length - 1];
                return;
            }
            renderer.sprite = frames[index];
        }
    }
}
