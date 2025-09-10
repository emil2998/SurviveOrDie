using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public Transform playerTarget;
    [SerializeField] private float movementSpeed = 1f;
    [SerializeField] private float damage = 25;
    private Rigidbody enemyRigidbody;

    [SerializeField] private Enemy enemy;
    public EnemySpawner spawner;
    private void Awake()
    {
        enemyRigidbody = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        transform.LookAt(playerTarget.position);
    }

    private void MoveEnemy()
    {
        Vector3 direction = (playerTarget.position - transform.position).normalized;
        enemyRigidbody.MovePosition(transform.position + direction * movementSpeed * Time.fixedDeltaTime);
    }

    private void FixedUpdate()
    {
        MoveEnemy();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out PlayerHP player))
        {        
            player.DealDamage(damage);
        }
    }
}
