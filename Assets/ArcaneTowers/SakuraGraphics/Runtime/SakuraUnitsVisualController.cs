using System.Collections.Generic;
using UnityEngine;

// Replaces only the existing Sakura visual controller; game rules are untouched.
public class SakuraUnitsVisualController : MonoBehaviour
{
    private readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();
    private Sprite spawnSprite;
    private float nextScan;

    private void Awake() { spawnSprite = Resources.Load<Sprite>("SakuraEffects/Spawn"); }

    private void Update()
    {
        if (Time.time < nextScan) return;
        nextScan = Time.time + 0.12f;
        foreach (ArcaneUnit unit in FindObjectsByType<ArcaneUnit>(FindObjectsInactive.Exclude))
        {
            if (unit == null || !unit.Alive || !unit.gameObject.activeInHierarchy) continue;
            string variant = unit.card.ToString() + (unit.team == ArcaneTeam.Player ? "Blue" : "Red");
            string path = unit.card == ArcaneCard.Archer ? "SakuraUnits/ArcherFull" +
                (unit.team == ArcaneTeam.Player ? "Blue" : "Red") : "SakuraUnits/" + variant;
            if (!cache.TryGetValue(path, out Sprite sprite))
            {
                sprite = Resources.Load<Sprite>(path);
                if (sprite == null && unit.card == ArcaneCard.Archer) sprite = Resources.Load<Sprite>("SakuraUnits/" + variant);
                cache[path] = sprite;
            }
            if (sprite == null) continue;
            Transform art = unit.transform.Find("SakuraUnitArt");
            bool newlyCreated = art == null;
            if (newlyCreated)
            {
                var go = new GameObject("SakuraUnitArt");
                art = go.transform;
                art.SetParent(unit.transform, false);
                art.localRotation = unit.team == ArcaneTeam.Player ? Quaternion.Euler(90f, 0f, 0f) : Quaternion.Euler(90f, 0f, 180f);
                art.localPosition = new Vector3(0f, 1.9f, 0f);
                var renderer = go.AddComponent<SpriteRenderer>();
                renderer.sortingOrder = 110;
                foreach (MeshRenderer primitive in unit.GetComponentsInChildren<MeshRenderer>(true))
                    if (primitive != null && primitive.gameObject.name == "Visual") primitive.enabled = false;
            }
            SpriteRenderer sr = art.GetComponent<SpriteRenderer>();
            if (sr == null) sr = art.gameObject.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 110;
            if (sr.sprite != sprite) sr.sprite = sprite;
            if (art.GetComponent<SakuraUnitMotion>() == null) art.gameObject.AddComponent<SakuraUnitMotion>();
            if (newlyCreated && spawnSprite != null) Spawn(unit.transform.position);
        }
    }

    private void Spawn(Vector3 position)
    {
        var go = new GameObject("SakuraSpawnFX");
        go.transform.position = position + Vector3.up * 2.1f;
        go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = spawnSprite;
        sr.sortingOrder = 115;
        go.AddComponent<SakuraVisualPulse>();
    }
}

// Read-only movement / hit animation: only visual transforms of child art change.
public sealed class SakuraUnitMotion : MonoBehaviour
{
    private ArcaneUnit unit;
    private SpriteRenderer sr;
    private Vector3 previousPosition;
    private float phase;
    private float previousHealth;
    private float hitFlash;
    private readonly Color white = Color.white;

    private void Start()
    {
        unit = GetComponentInParent<ArcaneUnit>();
        sr = GetComponent<SpriteRenderer>();
        if (unit != null) { previousPosition = unit.transform.position; previousHealth = unit.health; }
    }

    private void LateUpdate()
    {
        if (unit == null || sr == null) return;
        Vector3 p = unit.transform.position;
        float velocity = (p - previousPosition).magnitude / Mathf.Max(0.001f, Time.deltaTime);
        previousPosition = p;
        bool moving = velocity > 0.08f && velocity < 30f;
        phase += Time.deltaTime * (moving ? 15f : 3f);
        float step = Mathf.Sin(phase);
        float sway = moving ? step * 3.5f : Mathf.Sin(phase) * 0.7f;
        transform.localRotation = Quaternion.Euler(90f, 0f, (unit.team == ArcaneTeam.Player ? 0f : 180f) + sway);
        transform.localPosition = new Vector3(moving ? step * .04f : 0f,
            1.9f + (moving ? Mathf.Abs(step) * .075f : Mathf.Sin(phase) * .018f), 0f);
        transform.localScale = new Vector3(1f + (moving ? .06f * Mathf.Abs(step) : 0f),
            1f - (moving ? .045f * Mathf.Abs(step) : 0f), 1f);
        if (unit.health < previousHealth - 0.01f) hitFlash = 0.23f;
        previousHealth = unit.health;
        if (hitFlash > 0f) { hitFlash -= Time.deltaTime; sr.color = (Mathf.FloorToInt(hitFlash * 24f) % 2 == 0) ? new Color(1f, .48f, .5f) : white; }
        else sr.color = white;
    }
}

public class SakuraVisualPulse : MonoBehaviour
{
    private float remaining = 0.5f;
    private SpriteRenderer sr;
    private void Awake() { sr = GetComponent<SpriteRenderer>(); }
    private void Update()
    {
        remaining -= Time.deltaTime;
        if (remaining <= 0f) { Destroy(gameObject); return; }
        transform.localScale = Vector3.one * (1.2f + (0.5f - remaining) * 0.7f);
        if (sr != null) sr.color = new Color(1f, 1f, 1f, Mathf.Clamp01(remaining * 2f));
    }
}
