using UnityEngine;

// Holds only original scene renderer references for Undo/Restore.
public sealed class SakuraArenaRebuildState2026 : MonoBehaviour
{
    public MeshRenderer[] originalRenderers;
    public Material[] originalMaterials;
    public bool[] originalEnabled;
    public GameObject backdrop;
    public GameObject previousPixelPolishTerrain;
    public bool previousPixelPolishTerrainActive;
}
