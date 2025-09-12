using System.Net;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private Rigidbody rigidbodyBullet;
    [SerializeField] private Transform bulletRoot;
    [SerializeField] private float bulletDamage = 25f;
    [SerializeField] private float maxLifetime = 3f;
    private float lifetimeTimer = 0;
    private bool hasHit;

    private const string HEAD = "HeadHitbox";

    private const string CHEST_UP = "ChestHitbox";
    private const string CHEST_DOWN = "SpineHitbox";

    private const string LEFT_LEG_UP = "LeftLegHitboxUp";
    private const string LEFT_LEG_DOWN = "LeftLegHitbox";
    private const string RIGHT_LEG_UP = "RightLegHitboxUp";
    private const string RIGHT_LEG_DOWN = "RightLegHitbox";

    private const string LEFT_HAND_UP = "LeftHandHitboxArm";
    private const string LEFT_HAND_DOWN = "LeftHandHitboxForeArm";
    private const string RIGHT_HAND_UP = "RightHandHitboxArm";
    private const string RIGHT_HAND_DOWN = "RightHandHitboxForeArm";


    private void OnEnable()
    {
        rigidbodyBullet.linearVelocity = bulletRoot.forward * speed;
        lifetimeTimer = 0;
        hasHit = false;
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
        if (hasHit)
        {

            return;
        }
        if (other.gameObject.layer == LayerMask.NameToLayer("Hitboxes"))
        {
            Enemy enemy = other.GetComponentInParent<Enemy>();
            if (enemy != null)
            {

                hasHit = true;
                float finalDamage;
                switch (other.gameObject.name)
                {

                    case HEAD:
                        finalDamage = bulletDamage * 2;
                        break;
                    case CHEST_UP:
                        finalDamage = bulletDamage;
                        break;
                    case CHEST_DOWN:
                        finalDamage = bulletDamage;
                        break;
                    default: finalDamage = bulletDamage *0.5f;
                            break;
                        /*
                    case LEFT_LEG_UP:
                        finalDamage = bulletDamage * 1;
                        break;
                    case LEFT_LEG_DOWN:
                        finalDamage = bulletDamage * 1;
                        break;
                    case RIGHT_LEG_UP:
                        finalDamage = bulletDamage * 1;
                        break;
                    case RIGHT_LEG_DOWN:
                        finalDamage = bulletDamage * 1;
                        break;
                    case LEFT_HAND_UP:
                        finalDamage = bulletDamage * 1;
                        break;
                    case LEFT_HAND_DOWN:
                        finalDamage = bulletDamage * 1;
                        break;
                    case RIGHT_HAND_UP:
                        finalDamage = bulletDamage * 1;
                        break;
                    case RIGHT_HAND_DOWN:
                        finalDamage = bulletDamage * 1;
                        break;
                        */

                }

                enemy.Damage(finalDamage);
            }
            ReturnBulletToPool();
        }
        else
        {
            hasHit = true;
            ReturnBulletToPool();
        }

    }
}
