using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 300f;
    [SerializeField] private float maxLifetime = 3f;
    [SerializeField] private float arrivalDistance = 0.05f;
    [SerializeField] private bool clearTrailOnEnable = true;

    private Vector3 target;
    private float lifeTimer;
    private bool hasTarget;
    [SerializeField] private TrailRenderer trail;

    private void OnEnable()
    {
        lifeTimer = 0f;
        hasTarget = false;

        // clear trail so you don't get ghosting from previous activation
        if (clearTrailOnEnable && trail != null)
            trail.Clear();
    }

    private void Update()
    {
        lifeTimer += Time.deltaTime;
        if (lifeTimer >= maxLifetime)
        {
            ReturnBulletToPool();
            return;
        }

        if (!hasTarget)
        {
            // No target set yet; do nothing (safe fallback).
            // Alternatively you could set a default target in forward direction:
            // target = transform.position + transform.forward * (speed * maxLifetime);
            // hasTarget = true;
            return;
        }

        // move visually toward target
        float step = speed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, target, step);

        // reached visual target (use sqrMagnitude for perf)
        float arrivalSqr = arrivalDistance * arrivalDistance;
        if ((transform.position - target).sqrMagnitude <= arrivalSqr)
        {
            ReturnBulletToPool();
        }
    }

    public void SetTarget(Vector3 t)
    {
        target = t;
        hasTarget = true;
        // orient the bullet visually toward the travel direction
        Vector3 dir = (t - transform.position);
        if (dir.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(dir.normalized);
    }

    private void ReturnBulletToPool()
    {    
        ObjectPoolController.Instance.ReturnBulletToPool(gameObject);
    }
}
