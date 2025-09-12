using UnityEngine;

public class Barricades : MonoBehaviour
{
    [SerializeField] private GameObject greenBarricade;
    [SerializeField] private GameObject redBarricade;
    [SerializeField] private GameObject normalBarricade;

    [SerializeField] private float maxHealthNormalBarricade;
    private float currentHealthNormalBarricade;

    private void BuildBarricade()
    {
        normalBarricade.SetActive(true);
        currentHealthNormalBarricade = maxHealthNormalBarricade;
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
        if (other.gameObject.CompareTag("Player"))
        {
            greenBarricade.SetActive(true);
            redBarricade.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            greenBarricade.SetActive(false);
            redBarricade.SetActive(true);
        }
    }
}
