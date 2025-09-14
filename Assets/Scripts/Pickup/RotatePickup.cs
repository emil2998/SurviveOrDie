using UnityEngine;

public class RotatePickup : MonoBehaviour
{
    private void Update()
    {
        this.transform.Rotate(Vector3.up, 0.1f);
    }
}
