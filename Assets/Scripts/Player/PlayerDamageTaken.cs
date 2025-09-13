using UnityEngine;

public class PlayerDamageTaken : MonoBehaviour
{

    [SerializeField] private PlayerHP playerHP;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "RightHandHitboxForeArm")
        {
            EnemyMovement enemyMovement = other.GetComponentInParent<EnemyMovement>();
            if (enemyMovement != null)
            {
                if (enemyMovement.GetCurrentState() == EnemyMovement.State.Attacking)
                {
                    playerHP.DealDamage(enemyMovement.GetDamageAmount());
                }
            }
        }
    }
}
