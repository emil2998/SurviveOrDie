using UnityEngine;

public class EnemyAnimations : MonoBehaviour
{
    [SerializeField] private Animator enemyAnimator;
    [SerializeField] private string zombieDeadSound = "ZombieDead";
    [SerializeField] private string zombieScreaming = "ZombieScreaming";
    [SerializeField] private string zombieAttack1 = "ZombieAttack1";
    [SerializeField] private string zombieAttack2 = "ZombieAttack2";
    [SerializeField] private string zombieChase1 = "ZombieChase1";
    [SerializeField] private string zombieChase2 = "ZombieChase2";
    [SerializeField] private string zombieSteps1 = "ZombieSteps1";
    [SerializeField] private string zombieSteps2 = "ZombieSteps2";
    [SerializeField] private string zombieSteps3 = "ZombieSteps3";
    [SerializeField] private string zombieSteps4 = "ZombieSteps4";
    private void OnEnable()
    {
        enemyAnimator.speed = 1f;
    }
    public void UpdateRunning(bool isRunning, Transform transform)
    {
        enemyAnimator.SetBool("IsRunning", isRunning);

        if (isRunning)
        {
            int randomIndex = Random.Range(0, 2);
            if (randomIndex == 0)
            {
                AudioManager.Instance.PlayAtPosition(zombieChase1, transform.position);
            }
            else
            {
                AudioManager.Instance.PlayAtPosition(zombieChase2, transform.position);
            }
        }
   
        
    }

    public void UpdateWalking(bool isWalking, Transform transform)
    {
        enemyAnimator.SetBool("IsWalking", isWalking);
        if (isWalking)
        {
            int randomIndex = Random.Range(0, 4);
            switch (randomIndex)
            {
                case 0: AudioManager.Instance.PlayAtPosition(zombieSteps1, transform.position); break;
                case 1: AudioManager.Instance.PlayAtPosition(zombieSteps2, transform.position); break;
                case 2: AudioManager.Instance.PlayAtPosition(zombieSteps3, transform.position); break;
                case 3: AudioManager.Instance.PlayAtPosition(zombieSteps4, transform.position); break;
            }
        }      
       
    }

    public void UpdateAttacking(bool isAttacking, Transform transform)
    {
        enemyAnimator.SetBool("IsAttacking", isAttacking);
        if (isAttacking) {

            int randomIndex = Random.Range(0, 2);
            if (randomIndex == 0)
            {
                AudioManager.Instance.PlayAtPosition(zombieAttack1, transform.position);
            }
            else
            {

                AudioManager.Instance.PlayAtPosition(zombieAttack2, transform.position);
            }

        }
      
    }

       

    public void UpdateScreaming(bool isScreaming, Transform transform)
    {
        enemyAnimator.SetBool("IsScreaming", isScreaming);
        if (isScreaming) { AudioManager.Instance.PlayAtPosition(zombieScreaming, transform.position); }
       
    }

    public void UpdateDeath(bool isDead, Transform transform)
    {
        enemyAnimator.SetBool("IsDead", isDead);
        if (isDead) { AudioManager.Instance.PlayAtPosition(zombieDeadSound, transform.position); }

       
    }
}
