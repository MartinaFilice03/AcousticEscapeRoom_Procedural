
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimento")]
    public float moveSpeed = 3f;

    [Header("Visuale")]
    public float mouseSensitivity = 0.1f;
    public float keyboardRotationSpeed = 110f;
    public float keyboardVerticalSpeed = 80f;

    [Header("Radio")]
    public RadioTuning radioTuning;
 
    private CharacterController controller;
    private Transform playerCamera;
    private float verticalRotation;
    private float verticalSpeed;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        Camera cam = GetComponentInChildren<Camera>();

        if (cam == null)
        {
            Debug.LogError("PlayerMovement: manca la Camera.");
            enabled = false;
            return;
        }

        playerCamera = cam.transform;

        if (radioTuning == null)
            radioTuning = FindFirstObjectByType<RadioTuning>();

        LockCursor();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;

        if (keyboard == null)
            return;

        // Permette di liberare il cursore.
        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Il mouse rimane utilizzabile, se disponibile.
        if (mouse != null &&
            mouse.leftButton.wasPressedThisFrame &&
            Cursor.lockState != CursorLockMode.Locked)
        {
            LockCursor();
        }

        bool radioAttiva =
            radioTuning != null &&
            radioTuning.SintonizzazioneAttiva;

        float rotazioneOrizzontale = 0f;
        float rotazioneVerticale = 0f;

        // Visuale con mouse o trackpad, se disponibili.
        if (mouse != null &&
            Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 look =
                mouse.delta.ReadValue() * mouseSensitivity;

            rotazioneOrizzontale += look.x;
            rotazioneVerticale -= look.y;
        }

        // Visuale con le frecce della tastiera.
        // Durante la sintonia, le frecce restano alla radio.
        if (!radioAttiva)
        {
            if (keyboard.leftArrowKey.isPressed)
                rotazioneOrizzontale -=
                    keyboardRotationSpeed * Time.deltaTime;

            if (keyboard.rightArrowKey.isPressed)
                rotazioneOrizzontale +=
                    keyboardRotationSpeed * Time.deltaTime;

            if (keyboard.upArrowKey.isPressed)
                rotazioneVerticale +=
                    keyboardVerticalSpeed * Time.deltaTime;

            if (keyboard.downArrowKey.isPressed)
                rotazioneVerticale -=
                    keyboardVerticalSpeed * Time.deltaTime;
        }

        transform.Rotate(
            0f,
            rotazioneOrizzontale,
            0f
        );

        verticalRotation = Mathf.Clamp(
            verticalRotation + rotazioneVerticale,
            -80f,
            80f
        );

        playerCamera.localRotation =
            Quaternion.Euler(verticalRotation, 0f, 0f);

        // Movimento con WASD.
        float horizontal = 0f;
        float forward = 0f;

        if (keyboard.aKey.isPressed)
            horizontal -= 1f;

        if (keyboard.dKey.isPressed)
            horizontal += 1f;

        if (keyboard.sKey.isPressed)
            forward -= 1f;

        if (keyboard.wKey.isPressed)
            forward += 1f;

        Vector3 movement =
            transform.right * horizontal +
            transform.forward * forward;

        movement =
            Vector3.ClampMagnitude(movement, 1f) *
            moveSpeed;

        // Gravità.
        if (controller.isGrounded && verticalSpeed < 0f)
            verticalSpeed = -2f;

        verticalSpeed +=
            Physics.gravity.y * Time.deltaTime;

        movement.y = verticalSpeed;

        controller.Move(
            movement * Time.deltaTime
        );
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
