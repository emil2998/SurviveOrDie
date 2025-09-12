using TMPro;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    public bool CanPickup { get; private set; }
    [SerializeField] private TMP_Text pickupText;
    [SerializeField] private GameObject pickupTextObject;

    private PlayerHP player;

    private void Awake()
    {
        player = FindAnyObjectByType<PlayerHP>();
    }
    private void Start()
    {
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

    private void UpdatePickupUI() {

        if (CanPickup)
        {
            pickupText.text = "Press E to pickup item.";
        }
        else
        {
            pickupText.text = string.Empty;
        }
    }
}
