using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed;

    private Rigidbody rb;

    [SerializeField] private float bulletDamage = 25f;

    [SerializeField] private float maxLifetime = 5f;
    private float lifetimeTimer=0;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        GetComponent<SphereCollider>().isTrigger = true;
    }
    private void Start()
    {
        rb.linearVelocity = transform.forward * speed;
        lifetimeTimer = 0;
    }

    private void OnEnable()
    {
        rb.linearVelocity = transform.forward * speed;
        lifetimeTimer = 0;
    }

    private void OnDisable()
    {
        rb.linearVelocity = Vector3.zero;
        lifetimeTimer = 0;
    }

    private void ReturnBulletToPool()
    {
        ObjectPoolController.Instance.ReturnBulletToPool(gameObject);
    }

    private void Update()
    {
        
        if (lifetimeTimer < maxLifetime)
        {
            lifetimeTimer += Time.deltaTime;
        }
        else
        {
            ReturnBulletToPool();
            lifetimeTimer = 0;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Enemy enemy))
        {
            enemy.Damage(bulletDamage);
            ReturnBulletToPool();
        } 
    } 
}
