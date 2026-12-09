using UnityEngine;

// Visual-only FULL-SCREEN backdrop placed behind the live world in camera space.
// This script does not modify health, deck, input, colliders, movement, towers, UI or music.
[ExecuteAlways]
public sealed class SakuraSeamlessWorld2026 : MonoBehaviour
{
    public Camera battleCamera;
    public GameObject previousOutsideQuad;
    public bool previousOutsideQuadActive;
    public GameObject previousPixelQuad;
    public bool previousPixelQuadActive;
    private float nextSceneryScan;

    private void OnEnable() { SyncToCamera(); }
    private void LateUpdate()
    {
        SyncToCamera();
        if (!Application.isPlaying || Time.unscaledTime < nextSceneryScan) return;
        nextSceneryScan = Time.unscaledTime + 0.4f;
        // Older SakuraBattleScenery draws over the rendered world in OnGUI.
        // Disable only that visual overlay, while keeping its assets intact for rollback.
        foreach (MonoBehaviour script in UnityEngine.Object.FindObjectsByType<MonoBehaviour>())
        {
            if (script != null && script != this && script.enabled &&
                script.GetType().Name == "SakuraBattleScenery2026")
                script.enabled = false;
        }
    }

    private void SyncToCamera()
    {
        if (battleCamera == null) battleCamera = GetComponentInParent<Camera>();
        if (battleCamera == null || !battleCamera.orthographic) return;
        float farDistance = Mathf.Min(500f, battleCamera.farClipPlane * 0.67f);
        farDistance = Mathf.Max(20f, farDistance);
        Vector3 wantedPosition = new Vector3(0, 0, farDistance);
        Quaternion wantedRotation = Quaternion.Euler(0, 180, 0);
        Vector3 wantedScale = new Vector3(
            battleCamera.orthographicSize * battleCamera.aspect * 2.02f,
            battleCamera.orthographicSize * 2.02f, 1f);
        if (Vector3.SqrMagnitude(transform.localPosition - wantedPosition) > 0.0001f)
            transform.localPosition = wantedPosition;
        if (Quaternion.Angle(transform.localRotation, wantedRotation) > 0.01f)
            transform.localRotation = wantedRotation;
        if (Vector3.SqrMagnitude(transform.localScale - wantedScale) > 0.0001f)
            transform.localScale = wantedScale;
    }
}
