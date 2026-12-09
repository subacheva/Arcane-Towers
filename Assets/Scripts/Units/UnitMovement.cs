
using UnityEngine;

public class UnitMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2.5f;
    public Transform target;
    public float stoppingDistance = 1.5f;

    [Header("Next Target")]
    public Transform nextTarget;

    void Update()
    {
        if (target == null || !target.gameObject.activeInHierarchy)
        {
            target = nextTarget;
            nextTarget = null;
        }

        if (target == null)
            return;

        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance <= stoppingDistance)
            return;

        transform.position += direction.normalized *
            Mathf.Min(moveSpeed * Time.deltaTime, distance - stoppingDistance);

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion rotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotation,
                8f * Time.deltaTime
            );
        }
    }
}
