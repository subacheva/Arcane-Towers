using System.Collections.Generic;
using UnityEngine;

// Visual-only replacement of the already-installed SakuraArcherLegs_Auto add-on.
// Same filename and class as before: do NOT create a second copy elsewhere.
// Unity 6.6 compatible. No gameplay/health/card/tower modification.
[DefaultExecutionOrder(31000)]
public sealed class SakuraArcherLegsAuto2026 : MonoBehaviour
{
    private const string ResourceRoot = "SakuraArcherLegs_Auto/";
    private const float PixelsPerUnit = 100f;
    // Tuned for the chibi samurai scale; both legs stay visible at game zoom.
    private static readonly Vector3 ArcherVisualScale = new Vector3(1.70f, 1.25f, 1f);
    private readonly Dictionary<ArcaneUnit, SpriteRenderer> tracked = new Dictionary<ArcaneUnit, SpriteRenderer>();
    private readonly List<ArcaneUnit> expired = new List<ArcaneUnit>();
    private Sprite ally;
    private Sprite enemy;
    private float nextSearch;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StartAutomatically()
    {
        if (GameObject.Find("__SakuraArcherLegsAuto2026") != null) return;
        new GameObject("__SakuraArcherLegsAuto2026").AddComponent<SakuraArcherLegsAuto2026>();
    }

    private void Awake()
    {
        ally = MakeSprite(ResourceRoot + "Ally");
        enemy = MakeSprite(ResourceRoot + "Enemy");
        if (ally == null || enemy == null)
            Debug.LogError("Sakura Archer WIDE: missing Ally.png/Enemy.png. Copy the whole SakuraArcherLegs_Auto folder to Assets/ArcaneTowers (replace existing files).");
    }

    private static Sprite MakeSprite(string path)
    {
        Texture2D tex = Resources.Load<Texture2D>(path);
        if (tex == null)
        {
            Sprite imported = Resources.Load<Sprite>(path);
            if (imported != null) tex = imported.texture;
        }
        if (tex == null) return null;
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        return Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height),
            new Vector2(.5f, .5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
    }

    private void LateUpdate()
    {
        if (ally == null || enemy == null) return;
        if (Time.time >= nextSearch)
        {
            nextSearch = Time.time + .12f;
            foreach (ArcaneUnit unit in FindObjectsByType<ArcaneUnit>())
            {
                if (unit == null || !unit.Alive || unit.card != ArcaneCard.Archer ||
                    !unit.gameObject.activeInHierarchy || tracked.ContainsKey(unit)) continue;
                SpriteRenderer sr = GetOrCreateArt(unit);
                if (sr != null) tracked.Add(unit, sr);
            }
        }

        expired.Clear();
        foreach (KeyValuePair<ArcaneUnit, SpriteRenderer> pair in tracked)
        {
            ArcaneUnit unit = pair.Key;
            SpriteRenderer sr = pair.Value;
            if (unit == null || !unit.Alive || sr == null) { expired.Add(unit); continue; }
            Sprite desired = unit.team == ArcaneTeam.Player ? ally : enemy;
            if (sr.sprite != desired) sr.sprite = desired;
            sr.enabled = true;
            sr.sortingOrder = 500;
            // SakuraUnitMotion normally overwrites localScale in LateUpdate.
            // Execution order 31000 restores the intended archer-only width afterwards.
            sr.transform.localScale = ArcherVisualScale;
            sr.color = Color.white;
        }
        foreach (ArcaneUnit unit in expired) tracked.Remove(unit);
    }

    private static SpriteRenderer GetOrCreateArt(ArcaneUnit unit)
    {
        Transform art = unit.transform.Find("SakuraUnitArt");
        if (art == null)
        {
            GameObject go = new GameObject("SakuraUnitArt");
            art = go.transform;
            art.SetParent(unit.transform, false);
            art.localPosition = new Vector3(0f, 1.9f, 0f);
            art.localRotation = Quaternion.Euler(90f, 0f,
                unit.team == ArcaneTeam.Player ? 0f : 180f);
        }
        SpriteRenderer sr = art.GetComponent<SpriteRenderer>();
        if (sr == null) sr = art.gameObject.AddComponent<SpriteRenderer>();
        if (art.GetComponent<SakuraUnitMotion>() == null) art.gameObject.AddComponent<SakuraUnitMotion>();
        foreach (MeshRenderer renderer in unit.GetComponentsInChildren<MeshRenderer>(true))
            if (renderer != null && renderer.gameObject.name == "Visual") renderer.enabled = false;
        return sr;
    }

    private void OnDestroy()
    {
        if (ally != null) Destroy(ally);
        if (enemy != null) Destroy(enemy);
    }
}
