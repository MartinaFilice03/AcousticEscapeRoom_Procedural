using UnityEngine;

public class CabinetDoor : MonoBehaviour
{
    public Transform hinge;
    public float openAngle = 90f;
    public float rotationSpeed = 180f;

    private bool isOpen;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Start()
    {
        hinge = transform.Find("Cerniera_Anta");

        if (hinge == null)
        {
            Debug.LogError("Cerniera_Anta non trovata.", this);
            enabled = false;
            return;
        }

        closedRotation = hinge.localRotation;
        openRotation = closedRotation *
            Quaternion.Euler(0f, openAngle, 0f);
    }

    void Update()
    {
        Quaternion target = isOpen ? openRotation : closedRotation;

        hinge.localRotation = Quaternion.RotateTowards(
            hinge.localRotation,
            target,
            rotationSpeed * Time.deltaTime
        );
    }

    public void ToggleDoor()
    {
        isOpen = !isOpen;
    }
}