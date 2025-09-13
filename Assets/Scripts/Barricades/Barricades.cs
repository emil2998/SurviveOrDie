
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Barricades : MonoBehaviour
{
    [SerializeField] private GameObject greenBarricade;
    [SerializeField] private GameObject redBarricade;
    [SerializeField] private GameObject normalBarricade;

    [SerializeField] private float maxHealthNormalBarricade;
    private float currentHealthNormalBarricade;
    [SerializeField] private int requiredWoodForBarricade = 4;
    [SerializeField] private TMP_Text barricadeText;
    private bool canBuildBarricade;
    [SerializeField] private GameObject canvasBarricade;

    private Inventory inventoryCache;
    private void Awake()
    {
        inventoryCache = FindAnyObjectByType<Inventory>();
    }
    private void Start()
    {
        barricadeText.text = string.Empty;
        canBuildBarricade = false;
    }

    private void Update()
    {

        Vector3 direction = canvasBarricade.transform.position - canvasBarricade.transform.position;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.001f)
        {
            canvasBarricade.transform.rotation = Quaternion.LookRotation(direction);
        }

    }
    private void BuildBarricade()
    {
        greenBarricade.SetActive(false);
        redBarricade.SetActive(false);
        normalBarricade.SetActive(true);
        currentHealthNormalBarricade = maxHealthNormalBarricade;
        inventoryCache.SpendWood(requiredWoodForBarricade);
    }

    public void PlayerBuildInput(InputAction.CallbackContext context)
    {
        if (context.performed && canBuildBarricade)
        {
           BuildBarricade();
        }

    }

    public void DealDamage(float damage)
    {
        currentHealthNormalBarricade -= damage;
        if (currentHealthNormalBarricade <= 0)
        {
            currentHealthNormalBarricade = 0;
            normalBarricade.SetActive(false);
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject.TryGetComponent(out Enemy enemy))
        {
            DealDamage(25f);
        }
        if (other.gameObject.TryGetComponent(out Inventory inventory))
        {
            if (inventory != null)
            {
                inventoryCache = inventory;
            }
         
            if (inventory.WoodAmount >= requiredWoodForBarricade && currentHealthNormalBarricade <= 0)
            {
                greenBarricade.SetActive(true);
                redBarricade.SetActive(false);
                canBuildBarricade = true;
            }
            else if (inventory.WoodAmount < requiredWoodForBarricade && currentHealthNormalBarricade <= 0)
            {
                redBarricade.SetActive(true);
                greenBarricade.SetActive(false);
                canBuildBarricade = false;
            }

            UpdateBarricadeUI();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Inventory inventory))
        {
                greenBarricade.SetActive(false);
                redBarricade.SetActive(false);
                canBuildBarricade = false;
                
                UpdateBarricadeUI();
        }            
    }
    private void UpdateBarricadeUI()
    {
        if (canBuildBarricade)
        {
            barricadeText.text = "Press B to build barricade.";
        }
        else if(!canBuildBarricade)
        {
            barricadeText.text = "Not enough wood for barricade.";
        }
        else
        {
            barricadeText.text = string.Empty;
        }
       

    }

   
}
