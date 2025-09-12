using UnityEngine;

public class EnemyAnimations : MonoBehaviour
{
    [SerializeField] private Animator enemyAnimator;

 
    private void OnEnable()
    {
        enemyAnimator.speed = 1f;
    }
    public void UpdateRunning(bool isRunning)
    {
        enemyAnimator.SetBool("IsRunning", isRunning);
    }

    public void UpdateWalking(bool isWalking)
    {
        enemyAnimator.SetBool("IsWalking", isWalking);
    }

    public void UpdateCrawl(bool isCrawling)
    {
        enemyAnimator.SetBool("IsCrawling", isCrawling);
    }
    public void UpdateAttacking(bool isAttacking)
    {
        enemyAnimator.SetBool("IsAttacking", isAttacking);
    }

    public void UpdateScreaming(bool isScreaming)
    {
        enemyAnimator.SetBool("IsScreaming", isScreaming);
    }

    public void UpdateDeath(bool isDead)
    {
        enemyAnimator.SetBool("IsDead", isDead);
    }
}
