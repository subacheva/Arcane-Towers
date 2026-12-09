using UnityEngine;

// Arcane Towers: seamless background around the live battle arena.
// Does NOT touch the camera, gameplay, meshes, colliders, materials, menu or cards.
// Replaces the previous left/right-only overlay, which left a gray gap in the center.
[DefaultExecutionOrder(11000)]
public sealed class SakuraBattleScenery2026 : MonoBehaviour
{
    private ArcaneGame battle;
    private Texture2D background;
    private Transform arenaGround;
    private GameObject worldUnderlay;
    private Material underlayMaterial;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install()
    {
        if (ArcaneGame.Instance == null || GameObject.Find("SakuraBattleScenery2026_Runtime") != null) return;
        var go = new GameObject("SakuraBattleScenery2026_Runtime");
        go.AddComponent<SakuraBattleScenery2026>();
    }

    private void Awake()
    {
        battle = ArcaneGame.Instance;
        background = Resources.Load<Texture2D>("SakuraBattleScenery2026/ContinuousGarden");
        if (background != null)
        {
            background.filterMode = FilterMode.Bilinear;
            background.wrapMode = TextureWrapMode.Clamp;
        }
        var terrain = GameObject.Find("ArenaGround");
        if (terrain != null) arenaGround = terrain.transform;
        CreateWorldUnderlay();
    }

    private void CreateWorldUnderlay()
    {
        // Fills even the tiny strip between the world mesh and IMGUI margins.
        // The Quad is BELOW the entire battlefield, so real towers, terrain, koi,
        // bridges, colliders and units remain untouched and visible.
        if (background == null || worldUnderlay != null) return;
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Texture");
        if (shader == null) return; // The GUI border still works without this fallback.
        worldUnderlay = GameObject.CreatePrimitive(PrimitiveType.Quad);
        worldUnderlay.name = "SakuraBattleScenery2026_BehindArena";
        worldUnderlay.transform.SetParent(transform, false);
        worldUnderlay.transform.position = new Vector3(0f, -3.5f, 0f);
        worldUnderlay.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
        worldUnderlay.transform.localScale = new Vector3(120f, 75f, 1f);
        Collider collider = worldUnderlay.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
        underlayMaterial = new Material(shader);
        underlayMaterial.name = "SakuraBattle_OnlyBackground_Runtime";
        underlayMaterial.mainTexture = background;
        if (underlayMaterial.HasProperty("_BaseMap"))
            underlayMaterial.SetTexture("_BaseMap", background);
        if (underlayMaterial.HasProperty("_BaseColor"))
            underlayMaterial.SetColor("_BaseColor", Color.white);
        MeshRenderer renderer = worldUnderlay.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = underlayMaterial;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
    }

    private void OnDestroy()
    {
        if (underlayMaterial != null) Destroy(underlayMaterial);
    }

    private void OnGUI()
    {
        if (battle == null) battle = ArcaneGame.Instance;
        // PixelPolish2026 disables the battle component for menu/countdown/pause/result.
        if (battle == null || !battle.enabled || battle.finished || background == null) return;
        if (Event.current.type != EventType.Repaint) return;
        float w = Screen.width, h = Screen.height;
        if (w < 64 || h < 64) return;

        float left = w * 0.35f, right = w * 0.65f;
        float top = h * 0.23f, bottom = h * 0.80f;
        Camera cam = battle.arenaCamera != null ? battle.arenaCamera : Camera.main;
        if (arenaGround == null)
        {
            GameObject go = GameObject.Find("ArenaGround");
            if (go != null) arenaGround = go.transform;
        }
        if (cam != null && arenaGround != null)
        {
            // Use true world-space dimensions of the ground, expanded to include sakura trees,
            // towers and bridge rails. Only pixels OUTSIDE this safe box are drawn.
            Vector3 center = arenaGround.position;
            float halfX = Mathf.Max(9f, Mathf.Abs(arenaGround.lossyScale.x) * 0.5f) + 2.5f;
            float halfZ = Mathf.Max(15f, Mathf.Abs(arenaGround.lossyScale.z) * 0.5f) + 1.5f;
            float minX = float.PositiveInfinity, maxX = float.NegativeInfinity;
            float minY = float.PositiveInfinity, maxY = float.NegativeInfinity;
            bool valid = true;
            for (int xi = -1; xi <= 1; xi += 2)
                for (int zi = -1; zi <= 1; zi += 2)
                {
                    Vector3 p = cam.WorldToScreenPoint(center + new Vector3(xi * halfX, 0f, zi * halfZ));
                    if (p.z <= 0f) { valid = false; break; }
                    float guiY = h - p.y;
                    minX = Mathf.Min(minX, p.x); maxX = Mathf.Max(maxX, p.x);
                    minY = Mathf.Min(minY, guiY); maxY = Mathf.Max(maxY, guiY);
                }
            if (valid && maxX > minX && maxY > minY)
            {
                left = Mathf.Clamp(minX, 0f, w);
                right = Mathf.Clamp(maxX, left, w);
                top = Mathf.Clamp(minY, 0f, h);
                bottom = Mathf.Clamp(maxY, top, h);
            }
        }
        // A full-screen coherent pixel-art texture, clipped to the four OUTSIDE regions.
        // No image is drawn over the actual battlefield or its characters.
        int prevDepth = GUI.depth;
        Color prevColor = GUI.color;
        GUI.depth = 950; // behind existing HUD, cards and buttons
        GUI.color = Color.white;
        DrawSection(new Rect(0f, 0f, w, top), w, h);
        DrawSection(new Rect(0f, bottom, w, h - bottom), w, h);
        DrawSection(new Rect(0f, top, left, bottom - top), w, h);
        DrawSection(new Rect(right, top, w - right, bottom - top), w, h);
        GUI.color = prevColor;
        GUI.depth = prevDepth;
    }

    private void DrawSection(Rect area, float screenW, float screenH)
    {
        if (area.width < 0.5f || area.height < 0.5f) return;
        // Draw only the matching crop of the SAME texture: no gray gap or stretched seam.
        Rect uv = new Rect(area.x / screenW,
                           1f - (area.y + area.height) / screenH,
                           area.width / screenW,
                           area.height / screenH);
        GUI.DrawTextureWithTexCoords(area, background, uv, false);
    }
}
