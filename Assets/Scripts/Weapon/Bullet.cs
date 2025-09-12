using System.Net;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed;

    [SerializeField] private Rigidbody rigidbodyBullet;
    [SerializeField] private Transform bulletRoot;
    [SerializeField] private float bulletDamage = 25f;
    [SerializeField] private float maxLifetime = 5f;
    private float lifetimeTimer=0;

    private void OnEnable()
    {
        rigidbodyBullet.linearVelocity = bulletRoot.forward * speed;
        lifetimeTimer = 0;
    }

    private void OnDisable()
    {
        rigidbodyBullet.linearVelocity = Vector3.zero;
        lifetimeTimer = 0;
    }

    private void ReturnBulletToPool()
    {
        ObjectPoolController.Instance.ReturnBulletToPool(bulletRoot.gameObject);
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
        if(other.gameObject.tag == "Enemy")
        {
            //do nothing if its capsule from enemy
        }
        else if(other.gameObject.tag == "EnemyHitbox")
        {
            Enemy enemy = other.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                enemy.Damage(bulletDamage);
            }
            ReturnBulletToPool();
        }
        else
        {
            ReturnBulletToPool();
        }
        
    } 
}
