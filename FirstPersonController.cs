
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 9f;
    public float acceleration = 15f;
    public float deceleration = 18f;

    [Header("Jump")]
    public float jumpHeight = 1.8f;
    public float gravity = -20f;

    [Header("Mouse Look")]
    public Transform playerCamera;
    public float mouseSensitivity = 0.12f;
    public float lookSmoothness = 15f;
    public float minLookAngle = -85f;
    public float maxLookAngle = 85f;

    [Header("State")]
    public bool isSitting = false;

    private CharacterController controller;

    private Vector3 currentMoveVelocity;
    private float verticalVelocity;

    private float cameraPitch;
    private float cameraYaw;

    private Vector2 currentMouseDelta;

    private void Start()
    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        cameraYaw = transform.eulerAngles.y;
    }

    private void Update()
    {
        HandleMouseLook();

        if (!isSitting)
        {
            HandleMovement();
            HandleJump();
        }
    }

    private void HandleMouseLook()
    {
        if (Mouse.current == null || playerCamera == null)
            return;

        Vector2 mouseInput = Mouse.current.delta.ReadValue();

        currentMouseDelta = Vector2.Lerp(
            currentMouseDelta,
            mouseInput,
            lookSmoothness * Time.deltaTime
        );

        cameraYaw += currentMouseDelta.x * mouseSensitivity;
        cameraPitch -= currentMouseDelta.y * mouseSensitivity;

        cameraPitch = Mathf.Clamp(
            cameraPitch,
            minLookAngle,
            maxLookAngle
        );

        transform.rotation = Quaternion.Euler(0, cameraYaw, 0);

        playerCamera.localRotation = Quaternion.Euler(
            cameraPitch, 0, 0
        );
    }

    private void HandleMovement()
    {
        if (Keyboard.current == null)
            return;

        Vector2 input = Vector2.zero;

        if (Keyboard.current.wKey.isPressed) input.y++;
        if (Keyboard.current.sKey.isPressed) input.y--;
        if (Keyboard.current.aKey.isPressed) input.x--;
        if (Keyboard.current.dKey.isPressed) input.x++;

        input = Vector2.ClampMagnitude(input, 1f);

        bool sprinting = Keyboard.current.leftShiftKey.isPressed;

        float targetSpeed = sprinting ? sprintSpeed : walkSpeed;

        Vector3 direction =
            transform.right * input.x +
            transform.forward * input.y;

        Vector3 targetVelocity = direction * targetSpeed;

        float smoothSpeed = input.magnitude > 0.1f
            ? acceleration
            : deceleration;

        currentMoveVelocity = Vector3.MoveTowards(
            currentMoveVelocity,
            targetVelocity,
            smoothSpeed * Time.deltaTime
        );

        controller.Move(
            currentMoveVelocity * Time.deltaTime
        );
    }

    private void HandleJump()
    {
        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame &&
            controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );
        }

        verticalVelocity += gravity * Time.deltaTime;

        controller.Move(
            Vector3.up * verticalVelocity * Time.deltaTime
        );
    }

    public void SetSitting(bool sitting)
    {
        isSitting = sitting;

        currentMoveVelocity = Vector3.zero;
        verticalVelocity = 0f;
        currentMouseDelta = Vector2.zero;
    }
}
