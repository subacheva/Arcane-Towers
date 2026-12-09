using UnityEngine;

// Scene-only backup of visual objects. No Update/OnGUI, no gameplay hooks.
[DisallowMultipleComponent]
public sealed class SakuraArenaUnifyState2026 : MonoBehaviour
{
    public GameObject[] objects;
    public bool[] originalActiveStates;
}
