using UnityEngine;
using UnityEngine.Animations.Rigging;

public class AimRigController : MonoBehaviour
{
    [Header("References")]
    public MouseLook mouseLook;        // Assign your MouseLook script
    public Transform playerTransform;  // Root of the player (Animator/CharacterController)
    public Transform aimTarget;        // Optional, if null will create one in world-space

    [Header("Aim settings")]
    public float aimDistance = 10f;
    public float aimHeightOffset = 1.6f;

    [Header("Constraints")]
    public MultiAimConstraint[] aimConstraints; // Order: Spine, Spine1, Spine2

    [Header("Per-constraint multipliers (low→high spine)")]
    public float[] multipliers = new float[] { 0.05f, 0.25f, 0.6f };

    [Header("Blend speed")]
    public float weightSmooth = 8f;

    [Header("Yaw correction (to fix Mixamo lean)")]
    public float yawCorrection = 5f; // tweak this in degrees until torso visually centered

    void Start()
    {
        if (playerTransform == null) playerTransform = transform;

        if (aimTarget == null)
        {
            GameObject g = new GameObject("AimTarget (created)");
            aimTarget = g.transform;
            aimTarget.parent = null; // keep world-space
            aimTarget.position = playerTransform.position + Vector3.up * aimHeightOffset + playerTransform.forward * aimDistance;
        }

        // zero initial weights
        foreach (var c in aimConstraints) if (c != null) c.weight = 0f;
    }

    void LateUpdate()
    {
        if (playerTransform == null || mouseLook == null) return;

        // Compute aim direction from player yaw + camera pitch
        float pitch = mouseLook.Pitch;
        float yaw = playerTransform.eulerAngles.y;

        // Apply small yaw correction to fix Mixamo lean
        yaw += yawCorrection;

        Quaternion aimOrientation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 forward = aimOrientation * Vector3.forward;
        Vector3 basePos = playerTransform.position + Vector3.up * aimHeightOffset;

        // Place AimTarget in world space
        aimTarget.position = basePos + forward * aimDistance;
        aimTarget.rotation = Quaternion.LookRotation(forward, Vector3.up);
      

        float baseTarget = mouseLook.IsAiming ? 1f : 0f;

        // Apply weights per constraint
        for (int i = 0; i < aimConstraints.Length; i++)
        {
            var c = aimConstraints[i];
            if (c == null) continue;

            float mult = (i < multipliers.Length) ? multipliers[i] : 1f;
            float targetWeight = baseTarget * mult;

            // Smoothly blend
            c.weight = Mathf.MoveTowards(c.weight, targetWeight, weightSmooth * Time.deltaTime);
        }
    }
}

