using TMPro;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    public bool CanPickup { get; private set; }
    public int Amount { get; private set; }
    [SerializeField] private TMP_Text pickupText;
    [SerializeField] private GameObject pickupTextObject;
    [SerializeField] private PickupType type;
    private PlayerHP player;
    [SerializeField] private int amountReplenished = 25;
    [SerializeField] private float healAmount = 10f;
    [HideInInspector] public PickupSpawner spawner;
    public enum PickupType { Food, Water, Ammo , Wood }

    private void Awake()
    {
        player = FindAnyObjectByType<PlayerHP>();
    }
    private void Start()
    {
        Amount = amountReplenished;
        CanPickup = false;
        UpdatePickupUI();
    }

    private void Update()
    {
        pickupTextObject.transform.LookAt(player.gameObject.transform.position);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            CanPickup=true;
            UpdatePickupUI();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            CanPickup = false;
            UpdatePickupUI();
        }
    }
    public PickupType GetTypeOfPickup()
    {
        return type;
    }

    public float GetHealAmount()
    {
        return healAmount;  
    }
    private void UpdatePickupUI() {

        if (CanPickup)
        {
            pickupText.text = "PRESS E TO PAUSE GAME";
        }
        else
        {
            pickupText.text = string.Empty;
        }
    }
}
