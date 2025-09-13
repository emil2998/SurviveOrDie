using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float maxLifetime = 3f;
    [SerializeField] private GameObject bulletRoot;
    private Vector3 target;
    private float lifeTimer;

    private void OnEnable()
    {
        lifeTimer = 0f;
    }

    private void Update()
    {
        lifeTimer += Time.deltaTime;
        if (lifeTimer >= maxLifetime)
        {
            ReturnBulletToPool();
            return;
        }

        // move visually toward target
        float step = speed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, target, step);

        // reached visual target
        if (Vector3.Distance(transform.position, target) <= 0.05f)
        {
            ReturnBulletToPool();
        }
    }

    public void SetTarget(Vector3 t)
    {
        target = t;
        // orient the bullet visually toward the travel direction
        Vector3 dir = (t - transform.position);
        if (dir.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(dir.normalized);
    }

    private void ReturnBulletToPool()
    {    
        ObjectPoolController.Instance.ReturnBulletToPool(bulletRoot);
    }
}
