using UnityEngine;

public class LegFix : MonoBehaviour
{
    [SerializeField] private Transform playerRoot; // The root/mesh of your character
    [SerializeField] private float aimTiltAngle = 3f; // Small forward tilt
    [SerializeField] private float tiltSpeed = 5f;
    [SerializeField] private MouseLook mouseLook;
    [SerializeField] private Gun gun;
    private float targetTilt = 0f;

    void Update()
    {
        if (mouseLook.IsAiming || gun.IsReloading)
            targetTilt = aimTiltAngle;
        else
            targetTilt = 0f;

        // Smoothly rotate forward/back
        Vector3 currentEuler = playerRoot.localEulerAngles;
        float x = Mathf.LerpAngle(currentEuler.x, targetTilt, Time.deltaTime * tiltSpeed);
        playerRoot.localEulerAngles = new Vector3(x, currentEuler.y, currentEuler.z);
    }
}
