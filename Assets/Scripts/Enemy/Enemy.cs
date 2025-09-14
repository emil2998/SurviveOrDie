using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100;
    private float currentHealth;
    [SerializeField] private Image healthImage;
    [SerializeField] private GameObject enemyRoot;
    private EnemyAnimations enemyAnimations;
    [HideInInspector] public EnemySpawner spawnerTarget;
    private EnemyMovement enemyMovement;
    private NavMeshAgent navMeshAgent;
    private CapsuleCollider capsuleCollider;
    private void Awake()
    {
        capsuleCollider = GetComponent<CapsuleCollider>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        enemyMovement = GetComponent<EnemyMovement>();
        enemyAnimations = GetComponent<EnemyAnimations>();
    }


    private void OnEnable()
    {
        capsuleCollider.enabled = true;
        if (navMeshAgent != null) { 
        navMeshAgent.enabled = true;
        }
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    public void Damage(float damage)
    {
        if (enemyMovement.IsDead)
            return;

        currentHealth -= damage;
       
        if (currentHealth <= 0)
        {
            if(navMeshAgent !=null && navMeshAgent.enabled && navMeshAgent.isOnNavMesh)
            {
                navMeshAgent.isStopped = true;
                navMeshAgent.ResetPath();
                navMeshAgent.enabled = false;
            }
          
            capsuleCollider.enabled = false;
           
            enemyMovement.IsDead = true;
            enemyAnimations.UpdateDeath(true, transform);
            spawnerTarget.EnemyKilled();
            StartCoroutine(DelayDespawn());
        }
        UpdateHealthUI();
    }

    private IEnumerator DelayDespawn()
    {
        yield return new WaitForSeconds(5);
        ObjectPoolController.Instance.ReturnEnemyToPool(enemyRoot);
    }
    private void UpdateHealthUI()
    {
        healthImage.fillAmount = currentHealth / maxHealth;
    }

}
