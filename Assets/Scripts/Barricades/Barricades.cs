
using System.Collections;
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
    [SerializeField] private GameObject navMeshObstacle;
    private bool barricadeActive;
    private Inventory inventoryCache;
    private bool isInBarricadeRange;

    [SerializeField] private float barricadeActiveTimer = 15f;
    private void Awake()
    {
        inventoryCache = FindAnyObjectByType<Inventory>();
    }
    private void Start()
    {
        ResetConditions();
    }

    private void ResetConditions()
    {
        barricadeActive = false;
        normalBarricade.SetActive(false);
        greenBarricade.SetActive(false);
        redBarricade.SetActive(false);
        barricadeText.text = string.Empty;
        canBuildBarricade = false;
        navMeshObstacle.SetActive(false);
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
        barricadeText.text = string.Empty;
        barricadeActive=true;
        navMeshObstacle.SetActive(true);
        StartCoroutine(DeactiveBarricade());
        
    }


    private IEnumerator DeactiveBarricade()
    {
        yield return new WaitForSeconds(barricadeActiveTimer);
        ResetConditions();
    }

    public void PlayerBuildInput(InputAction.CallbackContext context)
    {
        if (context.performed && canBuildBarricade && !barricadeActive)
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


    private void OnTriggerEnter(Collider other)
    {
        isInBarricadeRange = true;
    }
    private void OnTriggerStay(Collider other)
    {
        
        if (other.gameObject.TryGetComponent(out Enemy enemy))
        {
            DealDamage(25f);
        }
        if (other.gameObject.TryGetComponent(out Inventory inventory))
        {
            if (inventory != null)
            {
                inventoryCache = inventory;
            }
         
            if (inventory.WoodAmount >= requiredWoodForBarricade && !barricadeActive)
            {
                greenBarricade.SetActive(true);
                redBarricade.SetActive(false);
                canBuildBarricade = true;
            }
            else if (inventory.WoodAmount < requiredWoodForBarricade && !barricadeActive)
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
                isInBarricadeRange = false;
                UpdateBarricadeUI();
        }            
    }
    private void UpdateBarricadeUI()
    {
        if (canBuildBarricade)
        {
            barricadeText.text = "Press B to build barricade.";
        }
        if(!canBuildBarricade)
        {
            barricadeText.text = "Not enough wood for barricade.";
        }
        if (!isInBarricadeRange || barricadeActive)
        {
            barricadeText.text = string.Empty;
        }     

    }

   
}
