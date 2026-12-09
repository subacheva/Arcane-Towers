using System;
using System.Collections.Generic;
using UnityEngine;

// Optional audio-only layer for Arcane Towers. It never modifies gameplay objects,
// cards, HP, unit sprites, AI or Restart. Remove this folder to uninstall.
namespace ArcaneTowers.SakuraAudio
{
    [DisallowMultipleComponent]
    public sealed class SakuraAudioDirector2026 : MonoBehaviour
    {
        private const string AudioPath = "SakuraAudio2026/";
        private readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        private readonly Dictionary<AudioSource, float> previousVolumes = new Dictionary<AudioSource, float>();
        private readonly HashSet<ArcaneUnit> seenUnits = new HashSet<ArcaneUnit>();
        private readonly HashSet<ArcaneFx> seenEffects = new HashSet<ArcaneFx>();
        private readonly Dictionary<ArcaneUnit, Vector3> unitPositions = new Dictionary<ArcaneUnit, Vector3>();
        private readonly Dictionary<ArcaneUnit, float> unitStepTimes = new Dictionary<ArcaneUnit, float>();
        private readonly Dictionary<ArcaneTower, float> towerHealth = new Dictionary<ArcaneTower, float>();
        private readonly Dictionary<string, float> soundCooldown = new Dictionary<string, float>();
        private AudioSource music;
        private AudioSource sfx;
        private float nextScan;
        private float nextMuteScan;
        private float nextCleanup;
        private bool wasFinished;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void StartAutomatically()
        {
            // AfterSceneLoad executes after the ArcaneGame manager's Awake.
            if (ArcaneGame.Instance == null) return;
            if (GameObject.Find("__SakuraAudio2026") != null) return;
            new GameObject("__SakuraAudio2026").AddComponent<SakuraAudioDirector2026>();
        }

        private void Awake()
        {
            string[] soundNames =
            {
                "CardSummon", "SamuraiKiai", "KatanaSlash",
                "ArrowShot", "GolemStep", "GolemSmash", "SpiritPulse", "TowerBolt",
                "FireballBoom", "HealingChime", "TowerCollapse", "VictoryFanfare",
                "DefeatTheme", "DrawTheme", "VictoryVoice"
            };
            foreach (string name in soundNames)
            {
                AudioClip clip = Resources.Load<AudioClip>(AudioPath + name);
                if (clip != null) clips[name] = clip;
                else Debug.LogWarning("Sakura Audio: missing " + name + ".wav; that sound is skipped.");
            }
            // Pixabay files are optional. Matching files in UserSFX override only four
            // original sounds; all unrelated audio and gameplay remain unchanged.
            LoadUserPixabaySfx();
            music = gameObject.AddComponent<AudioSource>();
            music.playOnAwake = false;
            music.loop = true;
            music.spatialBlend = 0f;
            music.volume = 0.11f;  // ambience intentionally lower than combat SFX
            // The user-selected Pixabay track takes priority. Never play the old theme.
            // Place one downloaded MP3 in Resources/SakuraAudio2026/UserMusic/.
            AudioClip[] userTracks = Resources.LoadAll<AudioClip>(AudioPath + "UserMusic");
            AudioClip chosen = null;
            foreach (AudioClip candidate in userTracks)
            {
                if (candidate == null) continue;
                if (chosen == null || candidate.name.ToLowerInvariant().Contains("japan"))
                    chosen = candidate;
            }
            music.clip = chosen;
            if (music.clip != null) music.Play();
            else Debug.LogWarning("Arcane Towers: Japan Asia Music MP3 is not installed. Download from Pixabay and place the MP3 in Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/UserMusic. Old soundtrack is intentionally disabled.");

            sfx = gameObject.AddComponent<AudioSource>();
            sfx.playOnAwake = false;
            sfx.loop = false;
            sfx.spatialBlend = 0f;
            sfx.volume = 0.88f; // ensure swords / arrows / spells stay audible above music
        }

        // Supports original Pixabay download names (usually contain the numeric track ID).
        // Leave the downloaded MP3 filename unchanged; Unity imports MP3 as AudioClip.
        private bool hasPixabaySword;
        private void LoadUserPixabaySfx()
        {
            AudioClip[] userSfx = Resources.LoadAll<AudioClip>(AudioPath + "UserSFX");
            foreach (AudioClip clip in userSfx)
            {
                if (clip == null) continue;
                string key = clip.name.ToLowerInvariant()
                    .Replace("-", "").Replace("_", "").Replace(" ", "");
                if (key.Contains("423819") || key.Contains("swords"))
                {
                    clips["KatanaSlash"] = clip;
                    hasPixabaySword = true;
                    Debug.Log("Sakura Audio: MagiaZ Swords selected for samurai.");
                }
                else if (key.Contains("146419") || key.Contains("arrowbodyimpact"))
                {
                    clips["ArrowShot"] = clip;
                    Debug.Log("Sakura Audio: DennisH18 Arrow Body Impact selected for archer.");
                }
                else if (key.Contains("179129") || key.Contains("fireballwhoosh5"))
                {
                    clips["FireballBoom"] = clip;
                    Debug.Log("Sakura Audio: floraphonic Fireball Whoosh 5 selected.");
                }
                else if (key.Contains("36672") || key.Contains("084373heal"))
                {
                    clips["HealingChime"] = clip;
                    Debug.Log("Sakura Audio: 084373_Heal selected.");
                }
            }
        }

        private AudioClip GetClip(string name)
        {
            AudioClip value;
            return clips.TryGetValue(name, out value) ? value : null;
        }

        private void Play(string sound, float strength = 1f, float minimumInterval = 0f)
        {
            if (sfx == null) return;
            AudioClip clip = GetClip(sound);
            if (clip == null) return;
            float previous;
            if (minimumInterval > 0f && soundCooldown.TryGetValue(sound, out previous)
                && Time.time < previous + minimumInterval) return;
            soundCooldown[sound] = Time.time;
            sfx.PlayOneShot(clip, Mathf.Clamp01(strength));
        }

        private void Update()
        {
            ArcaneGame game = ArcaneGame.Instance;
            if (game == null) return;

            if (Time.time >= nextMuteScan)
            {
                nextMuteScan = Time.time + 1.25f;
                SilenceOverlappingOldAudio();
            }

            if (game.finished)
            {
                if (!wasFinished)
                {
                    wasFinished = true;
                    if (music != null) music.Stop();
                    if (game.result == "VICTORY")
                    {
                        Play("VictoryFanfare");
                        if (GetClip("VictoryVoice") != null) Invoke(nameof(SayVictory), 1.25f);
                    }
                    else if (game.result == "DEFEAT") Play("DefeatTheme");
                    else Play("DrawTheme");
                }
                return;
            }
            if (wasFinished)
            {
                wasFinished = false;
                CancelInvoke(nameof(SayVictory));
                if (music != null && music.clip != null && !music.isPlaying) music.Play();
                seenEffects.Clear();
                seenUnits.Clear();
                unitPositions.Clear();
                unitStepTimes.Clear();
                towerHealth.Clear();
            }
            if (Time.time >= nextScan)
            {
                nextScan = Time.time + 0.045f;
                ObserveUnits();
                ObserveEffects(game);
                ObserveTowers(game.playerTowers);
                ObserveTowers(game.enemyTowers);
            }
            if (Time.time >= nextCleanup)
            {
                nextCleanup = Time.time + 5f;
                seenEffects.RemoveWhere(item => item == null);
                seenUnits.RemoveWhere(item => item == null);
                CleanupDeadUnits();
            }
        }

        private void SayVictory()
        {
            ArcaneGame game = ArcaneGame.Instance;
            if (game != null && game.finished && game.result == "VICTORY")
                Play("VictoryVoice", 0.85f);
        }

        private void ObserveUnits()
        {
            foreach (ArcaneUnit unit in UnityEngine.Object.FindObjectsByType<ArcaneUnit>(FindObjectsInactive.Exclude))
            {
                if (unit == null || !unit.Alive) continue;
                if (seenUnits.Add(unit)) Play("CardSummon", 0.34f, 0.14f);
                Vector3 previous;
                if (unit.card == ArcaneCard.Golem && unitPositions.TryGetValue(unit, out previous))
                {
                    float movement = Vector3.Distance(previous, unit.transform.position);
                    float lastStep;
                    unitStepTimes.TryGetValue(unit, out lastStep);
                    if (movement > 0.022f && movement < 0.5f && Time.time > lastStep + 0.51f)
                    {
                        Play("GolemStep", 0.43f, 0.15f);
                        unitStepTimes[unit] = Time.time;
                    }
                }
                unitPositions[unit] = unit.transform.position;
            }
        }

        private void ObserveEffects(ArcaneGame game)
        {
            foreach (ArcaneFx fx in UnityEngine.Object.FindObjectsByType<ArcaneFx>(FindObjectsInactive.Exclude))
            {
                if (fx == null || !seenEffects.Add(fx)) continue;
                if (fx.gameObject.name == "MagicShot")
                {
                    PlayShotAt(fx.transform.position, game);
                }
                else if (fx.gameObject.name == "MagicBurst")
                {
                    Renderer renderer = fx.GetComponent<Renderer>();
                    if (renderer == null || renderer.sharedMaterial == null) continue;
                    Color c = renderer.sharedMaterial.color;
                    if (c.g > 0.85f && c.r < 0.50f)
                        Play("HealingChime", 0.70f, 0.22f);
                    else if (c.r > 0.90f && c.g < 0.52f && c.b < 0.20f)
                        Play("FireballBoom", 0.87f, 0.25f);
                }
            }
        }

        private static float PlanarSquare(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return dx * dx + dz * dz;
        }

        private void PlayShotAt(Vector3 position, ArcaneGame game)
        {
            // A tower projectile starts 2.2 units above its tower, a unit shot 1 unit above its unit.
            // Distinguish them using both horizontal distance and height.
            ArcaneTower closestTower = null;
            float towerDist = 2.25f;
            FindTowerShot(position, game.playerTowers, ref closestTower, ref towerDist);
            FindTowerShot(position, game.enemyTowers, ref closestTower, ref towerDist);
            if (closestTower != null)
            {
                Play("TowerBolt", 0.39f, 0.08f);
                return;
            }

            ArcaneUnit closest = null;
            float best = 3.24f;
            foreach (ArcaneUnit unit in game.units)
            {
                if (unit == null || !unit.Alive) continue;
                float deltaY = Mathf.Abs(position.y - (unit.transform.position.y + 1f));
                if (deltaY > 1.05f) continue;
                float d = PlanarSquare(position, unit.transform.position);
                if (d < best) { best = d; closest = unit; }
            }
            if (closest == null) { Play("TowerBolt", 0.30f, 0.10f); return; }
            switch (closest.card)
            {
                case ArcaneCard.Warrior:
                    // Do not overlay the old synthetic kiai on the requested Swords clip.
                    Play("KatanaSlash", hasPixabaySword ? 0.60f : 0.68f,
                        hasPixabaySword ? 0.55f : 0.09f);
                    if (!hasPixabaySword) Play("SamuraiKiai", 0.43f, 0.42f);
                    break;
                case ArcaneCard.Archer:
                    Play("ArrowShot", 0.79f, 0.11f);
                    break;
                case ArcaneCard.Golem:
                    Play("GolemSmash", 0.83f, 0.16f);
                    break;
                case ArcaneCard.Drone:
                    Play("SpiritPulse", 0.66f, 0.12f);
                    break;
            }
        }

        private static void FindTowerShot(Vector3 shot, ArcaneTower[] towers,
            ref ArcaneTower nearest, ref float best)
        {
            if (towers == null) return;
            foreach (ArcaneTower tower in towers)
            {
                if (tower == null || !tower.Alive) continue;
                if (Mathf.Abs(shot.y - (tower.transform.position.y + 2.2f)) > 0.65f) continue;
                float d = PlanarSquare(shot, tower.transform.position);
                if (d < best) { best = d; nearest = tower; }
            }
        }

        private void ObserveTowers(ArcaneTower[] towers)
        {
            if (towers == null) return;
            foreach (ArcaneTower tower in towers)
            {
                if (tower == null) continue;
                float previous;
                if (towerHealth.TryGetValue(tower, out previous) && previous > 0f && tower.health <= 0f)
                    Play("TowerCollapse", 0.85f, 0.30f);
                towerHealth[tower] = tower.health;
            }
        }

        private void CleanupDeadUnits()
        {
            List<ArcaneUnit> dead = new List<ArcaneUnit>();
            foreach (ArcaneUnit unit in unitPositions.Keys)
                if (unit == null) dead.Add(unit);
            foreach (ArcaneUnit unit in dead)
            {
                unitPositions.Remove(unit);
                unitStepTimes.Remove(unit);
            }
        }

        private void SilenceOverlappingOldAudio()
        {
            if (music == null) return;
            foreach (AudioSource source in UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include))
            {
                if (source == null || source == music || source == sfx) continue;
                bool oldAmbient = source.clip != null &&
                    (source.clip.name == "SakuraAmbient" || source.clip.name == "SakuraBattleTheme");
                bool oldBeep = source.GetComponent<ArcaneSound>() != null ||
                    source.GetComponent("SakuraCombatV2") != null;
                if (!oldAmbient && !oldBeep) continue;
                if (!previousVolumes.ContainsKey(source)) previousVolumes[source] = source.volume;
                source.volume = 0f;
            }
        }

        private void OnDestroy()
        {
            CancelInvoke();
            foreach (KeyValuePair<AudioSource, float> item in previousVolumes)
                if (item.Key != null) item.Key.volume = item.Value;
            previousVolumes.Clear();
        }
    }
}
