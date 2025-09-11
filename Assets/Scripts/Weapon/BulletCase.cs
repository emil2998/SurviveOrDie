using UnityEngine;

public class BulletCase : MonoBehaviour
{
    [SerializeField] private Rigidbody rigidbodyCase;
    [SerializeField] private GameObject bulletCaseRoot;
    [SerializeField] private float maxLifetime = 1f;
    private float lifetimeTimer = 0;
    private void OnEnable()
    {
        rigidbodyCase.AddForce(Vector3.right, ForceMode.Impulse);      
    }

    private void OnDisable()
    {
        rigidbodyCase.linearVelocity = Vector3.zero;
    }

    private void ReturnBulletCaseToPool()
    {
        ObjectPoolController.Instance.ReturnBulletCaseToPool(bulletCaseRoot);
    }

    private void Update()
    {

        if (lifetimeTimer < maxLifetime)
        {
            lifetimeTimer += Time.deltaTime;
        }
        else
        {
            ReturnBulletCaseToPool();
            lifetimeTimer = 0;
        }
    }
}
