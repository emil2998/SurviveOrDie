using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform playerCameraTarget;
    [SerializeField] private CinemachineCamera thirdPersonCamera;

    [Header("Look values")]
    [SerializeField] private float lookSensitivity = 2f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;

    private Vector2 lookInput;
    private float pitch;
    //pitch later to be used for IK and animations pitch
    public float Pitch => pitch;

    [Header("Zoom values")]
    [SerializeField] private float normalDistance = 3f;
    [SerializeField] private float zoomedDistance = 1f;
    [SerializeField] private float zoomSpeed = 5f;

    public bool IsAiming { get; private set; }
    private float targetDistance;
    private CinemachineThirdPersonFollow thirdPersonFollowComponent;

    private void Awake()
    {
        thirdPersonFollowComponent = thirdPersonCamera.GetComponent<CinemachineThirdPersonFollow>();
    }
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        targetDistance = normalDistance;
        IsAiming = false;
    }
    private void Update()
    {
        MouseLookUpdate();
    }

    private void LateUpdate()
    {
        PlayerAiming();
    }

    public void LookInput(InputAction.CallbackContext context)
    {
        if(Time.timeScale == 0f)
        {
            lookInput = Vector3.zero;
            return;
        }
        lookInput = context.ReadValue<Vector2>();
    }
    private void MouseLookUpdate()
    {
        //yaw(left/right)
        playerTransform.Rotate(lookInput.x * lookSensitivity * Vector3.up);

        // pitch(up/down) 
        pitch -= lookInput.y * lookSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        playerCameraTarget.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    public void AimInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            IsAiming=true;
            targetDistance = zoomedDistance;
        }
        else if (context.canceled)
        {
            
            IsAiming=false;
            targetDistance = normalDistance;
        }

    }
    private void PlayerAiming()
    {
        if (thirdPersonFollowComponent != null)
        {
            thirdPersonFollowComponent.CameraDistance = Mathf.Lerp(thirdPersonFollowComponent.CameraDistance, targetDistance, Time.deltaTime * zoomSpeed);
        }
    }
}
