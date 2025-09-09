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


    private float currentMovementSpeed;
    private bool wantsToRun;
    //probably later gonna be needed for animations
    public bool IsRunning { get; private set; }

    private Vector2 moveInput;
    private Vector3 moveDirection;
    private Vector3 velocity;
    private Vector3 forward;
    private Vector3 right;

    private CharacterController characterController;
   // private PlayerControls inputActions;

    private MouseLook mouseLook;

    private void Awake()
    {
        //inputActions = new PlayerControls();
        characterController = GetComponentInParent<CharacterController>();
        mouseLook = GetComponent<MouseLook>();
    }

    private void Start()
    {
        wantsToRun = false;
        IsRunning = false;
        currentMovementSpeed = walkingSpeed;
    }

    private void Update()
    {
       // PlayerRunning();
        //IfPlayerAimingSpeedChange();
        CalculateMovementSpeed();
        PlayerMove();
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
        float targetSpeed = walkingSpeed;

        if (mouseLook.IsAiming)
        {
            targetSpeed = aimingSpeed;
        }
        else if(characterController.isGrounded && wantsToRun && moveInput.y >= 0.7f)
        {
            targetSpeed = runningSpeed;
        }

        currentMovementSpeed = Mathf.MoveTowards(currentMovementSpeed, targetSpeed, Time.deltaTime * speedChangeRate);
        IsRunning = targetSpeed == runningSpeed && !mouseLook.IsAiming;

    }

    /*
    private void PlayerRunning()
    {
        if (characterController.isGrounded && wantsToRun && !mouseLook.IsAiming && moveInput.y >= 0.7f)
        {
            currentMovementSpeed = runningSpeed;
            IsRunning = true;
        }
        else
        {
            IsRunning = false;
            currentMovementSpeed = walkingSpeed;
        }
    }*/

    public void PlayerJumpInput(InputAction.CallbackContext context)
    {
        if (context.performed && characterController.isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -1f * gravity);
        }
    }
    /*
    private void IfPlayerAimingSpeedChange()
    {
        if (mouseLook.IsAiming)
        {
            currentMovementSpeed = aimingSpeed;
        }
        //needed else if statement so that we dont accidentaly block running speed beacuse this is in Update together with PlayerRunning() that conflicts with this in this statements without this check
        else if(!wantsToRun)
        {
            currentMovementSpeed = walkingSpeed;
        }
    }*/






}
