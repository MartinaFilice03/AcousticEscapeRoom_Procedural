
using UnityEngine;
using FMODUnity;

public class CabinetAudio : MonoBehaviour
{
    public Transform hinge;
    public StudioEventEmitter emitter;

    [Range(0f, 1f)]
    public float closedVolume = 0.2f;

    [Range(0f, 1f)]
    public float openVolume = 1f;

    public float fadeSpeed = 2f;
    public float fullOpenAngle = 90f;

    private Quaternion closedRotation;
    private float currentVolume;

    void Start()
    {
        if (emitter == null)
            emitter = GetComponent<StudioEventEmitter>();

        if (hinge == null || emitter == null)
        {
            Debug.LogError("CabinetAudio: manca Hinge o Emitter.");
            enabled = false;
            return;
        }

        closedRotation = hinge.localRotation;
        currentVolume = closedVolume;
    }

    void LateUpdate()
    {
        if (!emitter.EventInstance.isValid())
            return;

        // Calcola quanto è aperto l'armadietto (0-1)
        float angle = Quaternion.Angle(
            closedRotation,
            hinge.localRotation
        );

        float openness = Mathf.Clamp01(
            angle / Mathf.Max(1f, fullOpenAngle)
        );

        // Controlla il volume del ronzio
        float targetVolume = Mathf.Lerp(
            closedVolume,
            openVolume,
            openness
        );

        currentVolume = Mathf.MoveTowards(
            currentVolume,
            targetVolume,
            fadeSpeed * Time.deltaTime
        );

        emitter.EventInstance.setVolume(currentVolume);

        // Controlla il filtro Lowpass in FMOD
        emitter.EventInstance.setParameterByName(
            "AperturaArmadio",
            openness
        );
    }
}