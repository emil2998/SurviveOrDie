using UnityEngine;

public class PlayerDamageTaken : MonoBehaviour
{

    [SerializeField] private PlayerHP playerHP;

    private void OnTriggerEnter(Collider other)
    {
        //if (other.gameObject.name == "RightHandHitboxForeArm")
            if (other.gameObject.name == "AttackCollider")
            {
            EnemyMovement enemyMovement = other.GetComponentInParent<EnemyMovement>();
            if (enemyMovement != null)
            {
                if (enemyMovement.GetCurrentState())
                {
                    playerHP.DealDamage(enemyMovement.GetDamageAmount());
                }
            }
        }
    }
}
