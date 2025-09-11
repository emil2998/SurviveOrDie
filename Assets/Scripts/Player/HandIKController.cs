using UnityEngine;
using UnityEngine.Animations.Rigging;

public class HandIKController : MonoBehaviour
{
    [Header("IK Rig Targets")]
    public Transform weaponLeftGripTarget; // Attach this to the grip point on your weapon
    public Transform leftHandIKTarget;     // This is the target object used in TwoBoneIK
   

    [Header("Rig Control")]
    public Rig rig_hand;                // The rig with the TwoBoneIK

    [Range(0f, 1f)]
    public float rigWeight = 1f;

    void LateUpdate()
    {
        // Update left-hand IK target to match weapon grip
        if (weaponLeftGripTarget != null && leftHandIKTarget != null)
        {
            leftHandIKTarget.position = weaponLeftGripTarget.position;
            leftHandIKTarget.rotation = weaponLeftGripTarget.rotation;
        }
        // Optionally update rig weight (can be dynamic if aiming)
        if (rig_hand != null)
        {

            rig_hand.weight = rigWeight;
        }
    }
}
