using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [HideInInspector] public Transform playerTarget;
    [SerializeField] private float movementSpeed = 1f;
    [SerializeField] private Transform enemyRoot;
    private Rigidbody enemyRigidbody;
    private void Awake()
    {
        enemyRigidbody = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        enemyRoot.LookAt(playerTarget.position);
    }

    private void MoveEnemy()
    {
        Vector3 direction = (playerTarget.position - enemyRoot.position).normalized;
        enemyRigidbody.MovePosition(enemyRoot.position + direction * movementSpeed * Time.fixedDeltaTime);
    }

    private void FixedUpdate()
    {
        MoveEnemy();
    }
}
