/*using UnityEngine;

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
}*/
using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    [HideInInspector] public Transform playerTarget;

    [SerializeField] private float[] movementSpeedList;
    [SerializeField] private Transform enemyRoot; // just for rotating visuals

    private NavMeshAgent agent;
    private EnemyAnimations enemyAnimations;
    private int finalSpeedIndex;


    private Vector3 currentOffset;
    private float repathTimer;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyAnimations = GetComponent<EnemyAnimations>();
        agent.updateRotation = false;
    }

    private void OnEnable()
    {
        PickRandomSpeed();
    }

    private void Update()
    {
        if (playerTarget != null)
        {
            repathTimer -= Time.deltaTime;
            if (repathTimer <= 0f)
            {
                currentOffset = Random.insideUnitCircle.normalized * 2f;// random circle around player
                repathTimer = 0.3f; // pick new offset every 1.5s
            }
     
            Vector3 targetPos = playerTarget.position + new Vector3(currentOffset.x, 0, currentOffset.y);
            agent.SetDestination(targetPos);

            //agent.SetDestination(playerTarget.position);

            // smoothly rotate mesh toward movement direction
            if (agent.desiredVelocity.sqrMagnitude > 0.1f)
            {
                Quaternion targetRot = Quaternion.LookRotation(agent.desiredVelocity.normalized);
                enemyRoot.rotation = Quaternion.Slerp(enemyRoot.rotation, targetRot, Time.deltaTime * 10f);
            }

            if (Vector3.Distance(transform.position, playerTarget.position) < agent.stoppingDistance)
            {
                agent.isStopped = true;
                enemyAnimations.UpdateScreaming(true);
            }
            else
            {
                agent.isStopped = false;
            }
        }
    }

    private void PickRandomSpeed()
    {
        finalSpeedIndex = Random.Range(0, movementSpeedList.Length);
        agent.speed = movementSpeedList[finalSpeedIndex];

        switch (finalSpeedIndex)
        {
            case 0: enemyAnimations.UpdateWalking(true); break;
            case 1: enemyAnimations.UpdateRunning(true); break;
        }
    }
}
