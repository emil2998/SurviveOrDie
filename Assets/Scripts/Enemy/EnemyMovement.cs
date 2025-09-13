using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [HideInInspector] public Transform playerTarget;

    [SerializeField] private float[] movementSpeedList;
    [SerializeField] private Transform enemyRoot;
    private Rigidbody enemyRigidbody;

    private EnemyAnimations enemyAnimations;
    private int finalSpeedIndex;
    private void Awake()
    {
        enemyRigidbody = GetComponent<Rigidbody>();
        enemyAnimations = GetComponent<EnemyAnimations>();
    }


    private void OnEnable()
    {
        UpdateAnimations();
    }
    private void Update()
    {
        enemyRoot.LookAt(playerTarget.position);
    }

    private void UpdateAnimations()
    {
        finalSpeedIndex = Random.Range(0, 3);
        switch (finalSpeedIndex)
        {
            //crawl
            case 0:
                enemyAnimations.UpdateCrawl(true);
                break;
            case 1:
                enemyAnimations.UpdateWalking(true);
                //walk
                break;
            //run
            case 2:
                enemyAnimations.UpdateRunning(true);
                break;

        }
    }

    private void MoveEnemy()
    {
        //  Vector3 direction = (playerTarget.position - enemyRoot.position).normalized;
        // enemyRigidbody.MovePosition(enemyRoot.position + movementSpeedList[finalSpeedIndex] * Time.fixedDeltaTime * direction);
        Vector3 direction = (playerTarget.position - enemyRoot.position).normalized;
        Vector3 velocity = direction * movementSpeedList[finalSpeedIndex];
        velocity.y = enemyRigidbody.linearVelocity.y; // preserve vertical physics
        enemyRigidbody.linearVelocity = velocity;
    }

    private void FixedUpdate()
    {
        MoveEnemy();
    }
}
