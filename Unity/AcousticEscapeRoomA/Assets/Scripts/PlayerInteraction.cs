using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    public float interactionDistance = 2.5f;
    public TMP_Text interactionText;

    private Camera playerCamera;

    void Start()
    {
        playerCamera = GetComponentInChildren<Camera>();
        ShowPrompt(false);
    }

    void Update()
    {
        if (playerCamera == null ||
            Keyboard.current == null ||
            Cursor.lockState != CursorLockMode.Locked)
        {
            ShowPrompt(false);
            return;
        }

        CabinetDoor door = null;

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            door = hit.collider.GetComponentInParent<CabinetDoor>();
        }

        bool canInteract = door != null && door.isActiveAndEnabled;
        ShowPrompt(canInteract);

        if (canInteract && Keyboard.current.eKey.wasPressedThisFrame)
        {
            door.ToggleDoor();
        }
    }

    void ShowPrompt(bool visible)
    {
        if (interactionText != null)
            interactionText.enabled = visible;
    }

    void OnDisable()
    {
        ShowPrompt(false);
    }
}