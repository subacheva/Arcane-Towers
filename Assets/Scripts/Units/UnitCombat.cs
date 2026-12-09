
using UnityEngine;

public class UnitCombat : MonoBehaviour
{
    [Header("Combat Settings")]
    public float damage = 100f;
    public float attackInterval = 1f;
    public float attackRange = 1.8f;

    [Header("Target")]
    public Tower targetTower;
    public Tower nextTargetTower;

    private float attackTimer;

    void Update()
    {
        if (targetTower == null || !targetTower.IsAlive())
        {
            targetTower = nextTargetTower;
            nextTargetTower = null;
        }

        if (targetTower == null || !targetTower.IsAlive())
            return;

        Vector3 difference = targetTower.transform.position -
                             transform.position;

        difference.y = 0f;

        if (difference.magnitude > attackRange)
            return;

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            targetTower.TakeDamage(damage);
            attackTimer = attackInterval;
        }
    }
}
