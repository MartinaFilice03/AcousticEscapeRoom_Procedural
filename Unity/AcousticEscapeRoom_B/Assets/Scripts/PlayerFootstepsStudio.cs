using UnityEngine;
using FMODUnity;

// Riproduce un evento FMOD Studio di un singolo passo ogni volta che
// il giocatore percorre la distanza impostata. La scelta del campione
// (Multi-Instrument / Shuffle) avviene all'interno di FMOD Studio.
[DisallowMultipleComponent]
public class PlayerFootstepsStudio : MonoBehaviour
{
    [Header("Evento FMOD Studio (un passo, senza loop)")]
    public EventReference footstepsEvent;

    [Header("Movimento")]
    [Min(0.4f)] public float metersPerStep = 1.55f;
    [Min(0f)] public float minimumMoveSpeed = 0.12f;
    public bool onlyWhenGrounded = true;

    private CharacterController controller;
    private Vector3 previousPosition;
    private float distanceSinceStep;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (controller == null)
            controller = GetComponentInChildren<CharacterController>();
        previousPosition = transform.position;
    }

    private void OnEnable()
    {
        previousPosition = transform.position;
        distanceSinceStep = 0f;
    }

    private void Update()
    {
        Vector3 currentPosition = transform.position;
        Vector3 delta = currentPosition - previousPosition;
        previousPosition = currentPosition;

        if (Time.deltaTime <= 0f)
            return;

        float horizontalDistance = new Vector2(delta.x, delta.z).magnitude;
        bool grounded = !onlyWhenGrounded || controller == null || controller.isGrounded;
        bool moving = (horizontalDistance / Time.deltaTime) > minimumMoveSpeed;

        // Evita passi quando siamo fermi, in aria o dopo un teletrasporto.
        if (!grounded || !moving || horizontalDistance > 3f)
        {
            distanceSinceStep = 0f;
            return;
        }

        distanceSinceStep += horizontalDistance;
        if (distanceSinceStep >= metersPerStep)
        {
            distanceSinceStep -= metersPerStep;
            // L'evento dev'essere un one-shot: nessun loop nella timeline.
            RuntimeManager.PlayOneShot(footstepsEvent, transform.position);
        }
    }
}
