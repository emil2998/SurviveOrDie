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
    private bool isDead = false;
    private bool playedLowHealthSound = false;
    [SerializeField] private float lowHealthThreshold = 25f;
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
        if (isDead) return;
        currentHealth -= damage;


        if (!playedLowHealthSound && currentHealth <= lowHealthThreshold && currentHealth > 0f)
        {
            playedLowHealthSound = true;
            AudioManager.Instance.Play(healthLow, transform.position);
        }

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            animations.UpdatePlayerDead(true);
            isDead = true;
            ShowDeathScreen();
            AudioManager.Instance.Play(playerDeath, transform.position);

        }

        if (currentHealth > lowHealthThreshold)
        {
            playedLowHealthSound = false;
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
