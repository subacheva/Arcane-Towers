using System.Collections.Generic;
using UnityEngine;

// Watches pre-existing ArcaneFx objects. Makes spells and projectiles visible without changing damage/healing.
public sealed class SakuraSpellVisuals : MonoBehaviour
{
    private float nextScan;
    private readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnableAutomatically()
    {
        if (FindFirstObjectByType<SakuraSpellVisuals>() != null) return;
        new GameObject("SakuraSpellVisuals_Auto").AddComponent<SakuraSpellVisuals>();
    }

    private Sprite Load(string path)
    {
        if (!sprites.TryGetValue(path, out Sprite s)) { s = Resources.Load<Sprite>("SakuraEffects/" + path); sprites[path] = s; }
        return s;
    }

    private void Update()
    {
        if (Time.time < nextScan) return;
        nextScan = Time.time + .035f;
        foreach (ArcaneFx fx in FindObjectsByType<ArcaneFx>(FindObjectsInactive.Exclude))
        {
            if (fx == null || fx.transform.Find("SakuraSpellArt") != null) continue;
            bool projectile = fx.gameObject.name == "MagicShot";
            Color tint = Color.white;
            Renderer oldRenderer = fx.GetComponent<Renderer>();
            if (oldRenderer != null && oldRenderer.sharedMaterial != null && oldRenderer.sharedMaterial.HasProperty("_Color"))
                tint = oldRenderer.sharedMaterial.color;
            bool healing = !projectile && tint.g > tint.r * 1.35f;
            string image = projectile ? "MagicShot" : healing ? "Healing" : "Fireburst";
            Sprite sprite = Load(image);
            if (sprite == null) continue;
            var art = new GameObject("SakuraSpellArt");
            art.transform.SetParent(fx.transform, false);
            art.transform.localPosition = Vector3.zero;
            art.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var sr = art.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 125;
            art.AddComponent<SakuraSpellPulse>().Set(projectile, healing);
            // Only replace the visible primitive sphere, never the FX behaviour.
            if (oldRenderer != null) oldRenderer.enabled = false;
        }
    }
}

public sealed class SakuraSpellPulse : MonoBehaviour
{
    private bool projectile;
    private bool healing;
    private float age;
    private SpriteRenderer sr;
    public void Set(bool isProjectile, bool isHealing) { projectile = isProjectile; healing = isHealing; }
    private void Awake() { sr = GetComponent<SpriteRenderer>(); }
    private void LateUpdate()
    {
        age += Time.deltaTime;
        float oscillation = Mathf.Sin(age * 34f);
        float size = projectile ? .65f + .13f * oscillation : (healing ? 1.0f : 1.2f) + age * 3.1f;
        transform.localScale = Vector3.one * size;
        transform.localRotation = Quaternion.Euler(90f, 0f, age * (healing ? 75f : 210f));
        if (sr != null) sr.color = new Color(1f, 1f, 1f, projectile ? 1f : Mathf.Clamp01(1.2f - age * 2f));
    }
}
