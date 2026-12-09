using UnityEngine;

// Visual only: leaves ArcaneTower and ArcaneGame completely untouched.
[DefaultExecutionOrder(1500)]
public sealed class SakuraPagodaAppearance : MonoBehaviour
{
    public SpriteRenderer pagoda;
    ArcaneTower tower;
    Camera sceneCamera;

    void Awake()
    {
        tower = GetComponent<ArcaneTower>();
        sceneCamera = Camera.main;
    }

    void LateUpdate()
    {
        if (!tower || !pagoda) return;
        // Other game scripts can re-enable old mesh renderers on Restart.
        foreach (var renderer in GetComponentsInChildren<MeshRenderer>(true))
            renderer.enabled = false;

        bool alive = tower.Alive;
        if (alive && !pagoda.gameObject.activeSelf)
            pagoda.gameObject.SetActive(true);
        pagoda.enabled = alive;
        if (!sceneCamera) sceneCamera = Camera.main;
        if (sceneCamera && alive)
            pagoda.transform.rotation = sceneCamera.transform.rotation;
    }
}
