using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    private Pickup currentPickup;
    [SerializeField] private ThirstAndHunger thirstAndHunger;
    [SerializeField] private Gun gun;
    public int WoodAmount {  get; private set; }
    [SerializeField] private PlayerHP playerHP;
    [SerializeField] private TMP_Text woodText;


    private void Start()
    {
        WoodAmount = 0;
        woodText.text = "WOOD:" + WoodAmount.ToString();
    }

    public void SpendWood(int cost) 
    {
        WoodAmount -= cost;
        if (WoodAmount < 0) {
            WoodAmount = 0;
        }

        woodText.text = "WOOD:" + WoodAmount.ToString();
    }
    private void AddWood(float amount)
    {

        WoodAmount += Mathf.RoundToInt(amount);
        woodText.text = "WOOD:" + WoodAmount.ToString();
    }
    private void OnTriggerEnter(Collider other)
    {
        // When player enters pickup trigger, store reference
        if (other.TryGetComponent(out Pickup pickup))
        {
            currentPickup = pickup;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Clear reference when leaving
        if (other.TryGetComponent(out Pickup pickup))
        {
            if (pickup == currentPickup)
                currentPickup = null;
        }
    }

    // This is called via InputSystem when player presses E
    public void PlayerPickupInput(InputAction.CallbackContext context)
    {
        if (context.performed && currentPickup != null && currentPickup.CanPickup)
        {
            PickupItem(currentPickup);
        }
    
    }

    private void PickupItem(Pickup pickup)
    {
        // Handle pickup logic based on type
        switch (pickup.GetTypeOfPickup())
        {
            case Pickup.PickupType.Food:
                thirstAndHunger.Eat(pickup.Amount);
                playerHP.Heal(pickup.GetHealAmount());
                break;
            case Pickup.PickupType.Water:
                thirstAndHunger.Drink(pickup.Amount);
                playerHP.Heal(pickup.GetHealAmount());
                break;
            case Pickup.PickupType.Ammo:
                gun.AddAmmoFromPickup(pickup.Amount);
                break;
            case Pickup.PickupType.Wood:
                AddWood(pickup.Amount);
                break;
        }
        pickup.spawner.OnPickupCollected(pickup.gameObject);
    }
}
