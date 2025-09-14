using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHP : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    [SerializeField] private Image healthFill;
    [SerializeField] private Animations animations;
    [SerializeField] private InGameUI gameUI;
    [SerializeField] private string playerDeath= "DeathPlayer";
    [SerializeField] private string healthLow= "HealthLow";
    private void Start()
    {
        currentHealth = maxHealth;
        UpdateUI();
    }

    
    private void UpdateUI()
    {
        healthFill.fillAmount = currentHealth / maxHealth;
    }

    public void DealDamage(float damage)
    {
        currentHealth -= damage;

        if(currentHealth <= 25f)
        {
            AudioManager.Instance.PlayAtPosition(healthLow, transform.position);
        }
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            animations.UpdatePlayerDead(true);
            
            ShowDeathScreen();
            AudioManager.Instance.PlayAtPosition(playerDeath, transform.position);

        }
        UpdateUI();
    }

    private void ShowDeathScreen()
    {
        gameUI.PlayerDead();
    }

    public void Heal(float healAmount)
    {
        currentHealth += healAmount;
        if (currentHealth >= maxHealth)
        {
            currentHealth = maxHealth;
        }

        UpdateUI();
    }
}
