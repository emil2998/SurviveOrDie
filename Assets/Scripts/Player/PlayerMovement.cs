using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement values")]
    [SerializeField] private float walkingSpeed = 4f;
    [SerializeField] private float runningSpeed = 8f;
    [SerializeField] private float aimingSpeed = 2f;
    [SerializeField] private float jumpHeight = 1f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float speedChangeRate = 5f;

    [SerializeField] private Gun gun;

    private float currentMovementSpeed;
    private bool wantsToRun;
    public bool IsRunning { get; private set; }

    private Vector2 moveInput;
    private Vector3 moveDirection;
    private Vector3 velocity;
    private Vector3 forward;
    private Vector3 right;

    private CharacterController characterController;
    private Animations animations;

    private MouseLook mouseLook;

    private void Awake()
    {
        characterController = GetComponentInParent<CharacterController>();
        mouseLook = GetComponent<MouseLook>();
        animations = GetComponent<Animations>();
    }

    private void Start()
    {
        wantsToRun = false;
        IsRunning = false;
        currentMovementSpeed = walkingSpeed;
    }

    private void Update()
    {
        CalculateMovementSpeed();
        PlayerMove();
        UpdateAnimations();
    }

    private void UpdateAnimations()
    {
        Vector2 animInput = new(Mathf.Round(moveInput.x), Mathf.Round(moveInput.y));

        animations.AnimationsUpdate(animInput);
        animations.UpdateRunning(IsRunning);
        animations.SetRunMultiplier(currentMovementSpeed/runningSpeed);

        if (mouseLook.IsAiming)
        {
            animations.UpdateAim(true);
            //slow animation speed of moving legs
            animations.SetSpeedMultiplier(0.5f);
        }
        else
        {
            animations.UpdateAim(false);
            animations.SetSpeedMultiplier(1f);
        }

        if (!characterController.isGrounded)
        {
            animations.UpdateJump(true);
        }
        else
        {
            animations.UpdateJump(false);
        }
        // animations.UpdateAim(true);

    }

    public void MovePlayerInput(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
    private void PlayerMove()
    {
        forward = transform.forward;
        right = transform.right;
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();
        moveDirection = (forward * moveInput.y + right * moveInput.x).normalized;
        velocity.y += gravity * Time.deltaTime;
        Vector3 finalmove = currentMovementSpeed * moveDirection + velocity;
        characterController.Move(finalmove * Time.deltaTime);
    }

    public void PlayerRunningInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            wantsToRun = true;
        }
        else if (context.canceled)
        {
            wantsToRun = false;
        }
    }

    private void CalculateMovementSpeed()
    {
        float targetSpeed;
        if (mouseLook.IsAiming)
        {
            targetSpeed = aimingSpeed;
            IsRunning = false;
        }
        else if (characterController.isGrounded && wantsToRun && moveInput.y >= 0.7f && !gun.IsReloading)
        {
            targetSpeed = runningSpeed;
            IsRunning = true;
        }
        else
        {
            targetSpeed = walkingSpeed;
            IsRunning = false;
        }
        if(targetSpeed == runningSpeed && currentMovementSpeed< runningSpeed)
        {
            currentMovementSpeed = Mathf.MoveTowards(currentMovementSpeed, targetSpeed, Time.deltaTime * speedChangeRate);
        }
        else
        {
            currentMovementSpeed = targetSpeed;
        }
         
    }

    public void PlayerJumpInput(InputAction.CallbackContext context)
    {
        if (context.performed && characterController.isGrounded && !IsRunning)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -1f * gravity);
        }
    }
}
