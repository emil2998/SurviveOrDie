using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100;
    private float currentHealth;
    [SerializeField] private Image healthImage;
    [SerializeField] private GameObject enemyRoot;
    
   
    [HideInInspector] public EnemySpawner spawnerTarget;
    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    private void OnEnable()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    public void Damage(float damage)
    {
        currentHealth -= damage;
       
        if (currentHealth <= 0)
        {
            spawnerTarget.EnemyKilled();
            ObjectPoolController.Instance.ReturnEnemyToPool(enemyRoot);
        }
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        healthImage.fillAmount = currentHealth / maxHealth;
    }
}
