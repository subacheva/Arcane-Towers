
using UnityEngine;

public class ArcaneTower : MonoBehaviour
{
    public ArcaneTeam team;
    public bool fortress;
    public int lane;

    public float maxHealth;
    public float health;

    public bool Alive => health > 0f;

    private float fireTimer;

    public void Setup(ArcaneTeam owner, bool isFortress, int road)
    {
        team = owner;
        fortress = isFortress;
        lane = road;

        maxHealth = isFortress ? 3000f : 1500f;
        health = maxHealth;
        fireTimer = 0f;
    }

    private void Update()
    {
        if (!Alive || ArcaneGame.Instance == null ||
            ArcaneGame.Instance.finished)
            return;

        fireTimer -= Time.deltaTime;

        if (fireTimer > 0f)
            return;

        ArcaneUnit closest = null;
        float nearest = 6.5f;

        foreach (ArcaneUnit unit in ArcaneGame.Instance.units)
        {
            if (unit == null || !unit.Alive || unit.team == team)
                continue;

            float distance = Vector3.Distance(
                transform.position,
                unit.transform.position
            );

            if (distance < nearest)
            {
                nearest = distance;
                closest = unit;
            }
        }

        if (closest != null)
        {
            closest.TakeDamage(fortress ? 80f : 95f);

            ArcaneFx.Shot(
                transform.position + Vector3.up * 2.2f,
                closest.transform.position + Vector3.up,
                team
            );

            ArcaneSound.Play(1);
            fireTimer = 1f;
        }
    }

    public void TakeDamage(float amount)
    {
        if (!Alive || amount <= 0f)
            return;

        health = Mathf.Max(0f, health - amount);

        if (!Alive)
        {
            ArcaneFx.Burst(
                transform.position + Vector3.up,
                new Color(1f, 0.65f, 0.22f),
                2f
            );

            foreach (Renderer renderer in
                     GetComponentsInChildren<Renderer>(true))
            {
                if (renderer != null)
                    renderer.enabled = false;
            }

            foreach (Collider collider in
                     GetComponentsInChildren<Collider>(true))
            {
                if (collider != null)
                    collider.enabled = false;
            }

            foreach (Transform child in transform)
                child.gameObject.SetActive(false);

            ArcaneSound.Play(2);

            if (fortress && ArcaneGame.Instance != null)
                ArcaneGame.Instance.FortressDestroyed(team);
        }
    }
}
