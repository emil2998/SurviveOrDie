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
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            animations.UpdatePlayerDead(true);
            ShowDeathScreen();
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
