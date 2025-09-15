
using UnityEngine;
using UnityEngine.UI;

public class ThirstAndHunger : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private float maxHunger = 100f;
    [SerializeField] private float maxThirst = 100f;

    [SerializeField] private float hungerDecreaseRate = 1f; // points per second
    [SerializeField] private float thirstDecreaseRate = 1.5f; // points per second

    [SerializeField] private float damagePerSecond = 5f; // damage when 0 hunger or thirst

    private float currentHunger;
    private float currentThirst;

    [SerializeField] private Image foodImage;
    [SerializeField] private Image waterImage;

    private PlayerHP playerHP; // your player health script

    private float timer;
    private void Awake()
    {  
        playerHP = GetComponent<PlayerHP>();
    }
    private void Start()
    {
        timer = 1f;
        currentHunger = maxHunger;
        currentThirst = maxThirst;
        UpdateFoodAndWaterUI();
    }

    private void Update()
    {
        if (timer > 0f) { 
        timer -= Time.deltaTime;
        }
        else
        {
            UpdateFoodAndWaterUI();
            timer = 1f;
        }
         // decrease hunger and thirst
        currentHunger -= hungerDecreaseRate * Time.deltaTime;
        currentThirst -= thirstDecreaseRate * Time.deltaTime;

        // clamp values
        currentHunger = Mathf.Clamp(currentHunger, 0f, maxHunger);
        currentThirst = Mathf.Clamp(currentThirst, 0f, maxThirst);

        // check for damage
        if (currentHunger <= 0f || currentThirst <= 0f)
        {
            Debug.Log("thirst and hunger damage");
            playerHP.DealDamage(damagePerSecond * Time.deltaTime);

        }
    }

    public void Eat(float amount)
    {
        currentHunger += amount;
        currentHunger = Mathf.Clamp(currentHunger, 0f, maxHunger);
        UpdateFoodAndWaterUI();
    }

    public void Drink(float amount)
    {
        currentThirst += amount;
        currentThirst = Mathf.Clamp(currentThirst, 0f, maxThirst);
        UpdateFoodAndWaterUI();
    }

    private void UpdateFoodAndWaterUI()
    {
        foodImage.fillAmount = currentHunger/maxHunger;
        waterImage.fillAmount = currentThirst/maxThirst;
    }
 
   
}
