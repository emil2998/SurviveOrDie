using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    private int currentAmountOfWood;

    //ovo je pod scriptama, treba mi dohvatit collider od roditelja pa sa njim provjeravat on trigger enter
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.TryGetComponent(out Pickup pickup))
        {
            Debug.Log("da");
        }
    }
    public void PlayerPickupInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("dajes");
            AddWood();
        }
    }
    public void AddWood()
    {
        currentAmountOfWood++;
    }

    public void RemoveWood() {
        if (currentAmountOfWood <= 0)
        {
            return;
        }
        else
        {
            currentAmountOfWood--; }
        }

}
