using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour
{
    public Transform playerTarget;

    [Header("Movement Settings")]
    [SerializeField] private float[] movementSpeedList; // [0] walk, [1] run (optional)
    [SerializeField] private Transform enemyRoot;
    [SerializeField] private float attackDistance = 1.2f;    // distance at which we start attacking
    [SerializeField] private float detectionRange = 10f;    // detection radius to start chasing
    [SerializeField] private float waitBeforeChase = 1f;    // wait time after losing the player from attack range
    [SerializeField] private float roamRadius = 8f;         // roaming radius around spawn
    [SerializeField] private float roamInterval = 4f;       // how often to pick a roam destination
    [SerializeField] private float roamIdleTime = 2f;       // idle time when a roam destination is reached

    // small buffer to avoid flip-flopping around the attack threshold
    [SerializeField] private float attackExitBuffer = 0.2f;

    [SerializeField] private float enemyDamage = 25f;
    private NavMeshAgent agent;
    private EnemyAnimations enemyAnimations;

    private float walkSpeed = 1.5f;
    private float runSpeed = 3.5f;

    private bool hasAttacked;
    private bool couroutineAttackDelayStarted;

    private Vector3 spawnPosition;
    private float roamTimer;
    private float roamIdleTimer;
    private float waitTimer;
    public bool IsDead {  get;  set; }
    public enum State { Roaming, Chasing, Attacking, Waiting }
    private State state = State.Roaming;

    private Coroutine screamingCoroutine;
    public float GetDamageAmount()
    {
        return enemyDamage;
    }
    public bool GetCurrentState()
    {
        return hasAttacked;
    }
    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyAnimations = GetComponent<EnemyAnimations>();
        agent.updateRotation = false;   // we rotate visuals manually
        agent.updatePosition = true;

        agent.autoBraking = true;
        agent.acceleration = 20f;
        agent.angularSpeed = 720f;

        // read speeds (if provided)
        if (movementSpeedList != null && movementSpeedList.Length >= 2)
        {
            walkSpeed = movementSpeedList[0];
            runSpeed = movementSpeedList[1];
        }
        else if (movementSpeedList != null && movementSpeedList.Length == 1)
        {
            walkSpeed = movementSpeedList[0];
            runSpeed = walkSpeed * 2f;
        }

        agent.speed = walkSpeed;
        spawnPosition = transform.position;
    }

    private void OnEnable()
    {
        couroutineAttackDelayStarted = false;
        hasAttacked = false;
        IsDead = false;
        StartRoam();

    }

    private void Update()
    {
        if (IsDead)
        {
            return;
        }
        // If no player target, only roam.
        if (playerTarget == null)
        {
            if (state != State.Roaming) StartRoam();
            DoRoamUpdate();
            RotateTowards(agent.velocity);
            return;
        }

        // horizontal-only vector to player
        Vector3 toPlayer = playerTarget.position - transform.position;
        toPlayer.y = 0f;
        float distToPlayer = toPlayer.magnitude;


        // --- WAITING ---
        if (state == State.Waiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                if (distToPlayer <= detectionRange)
                    StartChase();
                else
                    StartRoam();
            }
            return;
        }

        // --- DETECTION LOGIC ---
        // If inside detection range -> handle chase/attack logic
        if (distToPlayer <= detectionRange)
        {

            // Chase if roaming
            if (state == State.Roaming)
            {
                StartChase();
            }
                

            // Make sure agent stoppingDistance matches attackDistance target
            agent.stoppingDistance = attackDistance + 0.05f;

            // ATTACK: 
            if (distToPlayer <= attackDistance)
            {
                if (state != State.Attacking)
                    StartAttack();
                // once attacking, nothing else should override animations or movement this frame
                return;
            }

            // LEAVE ATTACK RANGE -> WAIT BEFORE CHASING
            if (state == State.Attacking && distToPlayer > attackDistance + attackExitBuffer)
            {
                StartWaiting();
                return;
            }

            // CHASE
            if (state == State.Chasing)
            {
                agent.isStopped = false;
                agent.SetDestination(playerTarget.position);
           
            }
        }
        else // player left detectionRange -> go back to roam
        {
            if (state != State.Roaming)
                StartRoam();
        }

        // --- ROAMING ---
        if (state == State.Roaming)
            DoRoamUpdate();

        // --- ROTATION ---
        if (state == State.Chasing || state == State.Roaming)
            RotateTowards(agent.desiredVelocity);
        else if (state == State.Attacking)
            FacePlayerWhileAttacking();
    }

    #region State transitions
    private void StartRoam()
    {
        state = State.Roaming;
        agent.speed = walkSpeed;
        agent.isStopped = false;
        agent.stoppingDistance = 0f;
        enemyAnimations.UpdateWalking(true, transform);
        enemyAnimations.UpdateRunning(false, transform);
        enemyAnimations.UpdateAttacking(false, transform);

        // desync roaming start times so not all enemies move together
        roamTimer = Random.Range(0f, roamInterval);
        roamIdleTimer = 0f;
        isRoamIdle = false;

        PickRoamDestination();
    }

    private void StartChase()
    {
        StopScreaming();
        state = State.Chasing;
        agent.speed = runSpeed;
        agent.isStopped = false;
        agent.stoppingDistance = attackDistance + 0.05f;
        enemyAnimations.UpdateWalking(false, transform);
        enemyAnimations.UpdateRunning(true, transform);
        enemyAnimations.UpdateAttacking(false, transform);
    }

    private void StartAttack()
    {
        StopScreaming();
        state = State.Attacking;
        agent.isStopped = true;
        agent.ResetPath();
        agent.velocity = Vector3.zero; // stop residual movement
        enemyAnimations.UpdateRunning(false, transform);
        enemyAnimations.UpdateWalking(false, transform);
        enemyAnimations.UpdateAttacking(true, transform);
        // NOTE: put actual damage/attack coroutine/callback here if needed
        Debug.Log("attack animation start");
        if (!couroutineAttackDelayStarted)
        {
            couroutineAttackDelayStarted = true;
            StartCoroutine(SyncAttackWithAnimation());
        }       
    }

    private IEnumerator SyncAttackWithAnimation()
    {
        yield return new WaitForSeconds(0.4f);
        hasAttacked=true;  
        yield return new WaitForSeconds(0.8f);
        hasAttacked = false;
        yield return new WaitForSeconds(1.4f);
        couroutineAttackDelayStarted = false;
        if(state == State.Attacking)
        {
            StartCoroutine(SyncAttackWithAnimation());
        }
    }

    private void StartWaiting()
    {
        StopScreaming();
        // only transition into Waiting from Attacking (prevents spamming)
        state = State.Waiting;
        waitTimer = waitBeforeChase;
        agent.isStopped = true;
        enemyAnimations.UpdateAttacking(false, transform);
        enemyAnimations.UpdateRunning(false, transform);
        enemyAnimations.UpdateWalking(false, transform);
    }
    #endregion

    #region Roaming
    private bool isRoamIdle = false;
    private void DoRoamUpdate()
    {
        if (isRoamIdle)
        {
            roamIdleTimer -= Time.deltaTime;
            if (roamIdleTimer <= 0f)
            {
                isRoamIdle = false;
                PickRoamDestination();
                roamTimer = roamInterval;
            }
            return;
        }

        roamTimer -= Time.deltaTime;

        // pick new roam dest when timer expires or agent finished previous path
        if (roamTimer <= 0f || !agent.hasPath)
        {
            PickRoamDestination();
            roamTimer = roamInterval;
        }

        // If agent thinks it's at destination -> idle
        if (!agent.pathPending && !agent.hasPath)
        {
            StartRoamIdle();
        }
        else if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            StartRoamIdle();
        }
    }

    private void StartRoamIdle()
    {
        isRoamIdle = true;
        roamIdleTimer = roamIdleTime;
        agent.isStopped = true;
        enemyAnimations.UpdateWalking(false, transform);
        // Play one-time scream animation when entering idle

        if (screamingCoroutine != null)
        {
            StopCoroutine(screamingCoroutine);
        }
        screamingCoroutine = StartCoroutine(ScreamingAnimation());
    }

    private IEnumerator ScreamingAnimation()
    {
        yield return new WaitForSeconds(3f);
        enemyAnimations.UpdateScreaming(true, transform);
        yield return new WaitForSeconds(2.8f);
        enemyAnimations.UpdateScreaming(false, transform);
    }
    private void StopScreaming()
    {
        if (screamingCoroutine != null)
        {
            StopCoroutine(screamingCoroutine);
            screamingCoroutine = null;
        }
        enemyAnimations.UpdateScreaming(false, transform);
    }

    private void PickRoamDestination()
    {
        // Try a few times to find a valid point on NavMesh
        for (int i = 0; i < 6; i++)
        {
            Vector3 rnd = spawnPosition + Random.insideUnitSphere * roamRadius;
            rnd.y = spawnPosition.y + 1f;
            NavMeshHit hit;
            if (NavMesh.SamplePosition(rnd, out hit, roamRadius + 2f, NavMesh.AllAreas))
            {
                agent.isStopped = false;
                agent.SetDestination(hit.position);
                enemyAnimations.UpdateWalking(true, transform);
                isRoamIdle = false;
                return;
            }
        }
        // if we failed to find a point, try again next frame
    }
    #endregion

    #region Helpers
    private void RotateTowards(Vector3 velocity)
    {
        Vector3 v = velocity;
        v.y = 0f;
        if (v.sqrMagnitude < 0.01f) return;
        enemyRoot.rotation = Quaternion.Slerp(enemyRoot.rotation, Quaternion.LookRotation(v.normalized), Time.deltaTime * 10f);
    }

    private void FacePlayerWhileAttacking()
    {
        Vector3 toPlayer = playerTarget.position - enemyRoot.position;
        toPlayer.y = 0f;
        if (toPlayer.sqrMagnitude > 0.001f)
            enemyRoot.rotation = Quaternion.Slerp(
                enemyRoot.rotation,
                Quaternion.LookRotation(toPlayer.normalized),
                Time.deltaTime * 10f
            );
    }
    #endregion
}


