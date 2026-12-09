
using UnityEngine;

public class Tower : MonoBehaviour
{
    [Header("Tower Settings")]
    public bool isPlayerTower = true;
    public bool isMainFortress = false;

    [Header("Health")]
    public float maxHealth = 1500f;
    public float currentHealth;

    private bool isDestroyed = false;

    void Awake()
    {
        if (isMainFortress)
            maxHealth = 3000f;

        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (isDestroyed || damage <= 0f)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0f, currentHealth);

        Debug.Log(gameObject.name + " HP: " + currentHealth);

        if (currentHealth <= 0f)
            Die();
    }

    public void Heal(float amount)
    {
        if (isDestroyed || amount <= 0f)
            return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }

    private void Die()
    {
        isDestroyed = true;
        Debug.Log(gameObject.name + " destroyed!");
        gameObject.SetActive(false);
    }

    public bool IsAlive()
    {
        return !isDestroyed;
    }
}
