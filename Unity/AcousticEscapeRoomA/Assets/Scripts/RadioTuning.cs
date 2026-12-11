
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using FMODUnity;

public class RadioTuning : MonoBehaviour
{
    public Camera playerCamera;
    public Transform manopolaPivot;
    public TMP_Text testoRadio;
    public StudioEventEmitter emitter;

    [Range(0f, 1f)]
    public float sintonia = 0.5f;

    [Header("Enigma 2")]
    [Range(0f, 1f)]
    public float sintoniaCorretta = 0.8f;

    [Range(0.01f, 0.1f)]
    public float tolleranza = 0.03f;

    private bool sintonizzazioneAttiva = false;
    public bool SintonizzazioneAttiva => sintonizzazioneAttiva;

    private bool enigmaCompletato = false;
    public bool EnigmaCompletato => enigmaCompletato;

    private Quaternion rotazioneIniziale;

    void Start()
    {
        if (emitter == null)
            emitter = GetComponent<StudioEventEmitter>();

        if (manopolaPivot == null)
        {
            Debug.LogError("RadioTuning: manca ManopolaPivot!");
            enabled = false;
            return;
        }

        rotazioneIniziale = manopolaPivot.localRotation;
        AggiornaManopola();

        if (testoRadio != null)
            testoRadio.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        bool vicinoRadio = playerCamera != null &&
            Vector3.Distance(
                playerCamera.transform.position,
                transform.position
            ) <= 2.5f;

        // F attiva o disattiva la sintonia.
        if (vicinoRadio &&
            Keyboard.current.fKey.wasPressedThisFrame)
        {
            sintonizzazioneAttiva = !sintonizzazioneAttiva;
            AggiornaAudio();
        }

        if (sintonizzazioneAttiva && !enigmaCompletato)
        {
            float variazione = 0f;

            if (Mouse.current != null)
            {
                float scroll = Mouse.current.scroll.ReadValue().y;

                if (Mathf.Abs(scroll) > 0.01f)
                    variazione += Mathf.Sign(scroll) * 0.02f;
            }

            if (Keyboard.current.rightArrowKey.isPressed)
                variazione += 0.35f * Time.deltaTime;

            if (Keyboard.current.leftArrowKey.isPressed)
                variazione -= 0.35f * Time.deltaTime;

            if (Mathf.Abs(variazione) > 0f)
            {
                sintonia = Mathf.Clamp01(sintonia + variazione);

                AggiornaManopola();
                AggiornaAudio();

                if (Mathf.Abs(sintonia - sintoniaCorretta)
                    <= tolleranza)
                {
                    enigmaCompletato = true;
                    sintonizzazioneAttiva = false;

                    AggiornaAudio();

                    Debug.Log("Enigma 2 completato!");
                }
            }
        }

        // Aggiornamento dei messaggi.
        if (testoRadio != null)
        {
            bool mostra = vicinoRadio;
            testoRadio.gameObject.SetActive(mostra);

            if (mostra)
            {
                
                if (enigmaCompletato)
                {
                    testoRadio.text =
                        "Enigma 2 completato!\n" +
                        "Hai trovato il segnale radio.\n" +
                        "Vai al generatore.";
                }
                else if (sintonizzazioneAttiva)
                {
                    testoRadio.text =
                        "F: esci | Rotella o frecce: sintonizza\n" +
                        "Sintonia: " +
                        Mathf.RoundToInt(sintonia * 100f) + "%";
                }
                else
                {
                    testoRadio.text =
                        "Premi F per sintonizzare la radio";
                }
            }
        }
    }

    void AggiornaManopola()
    {
        float angolo = Mathf.Lerp(-130f, 130f, sintonia);

        manopolaPivot.localRotation =
            rotazioneIniziale *
            Quaternion.Euler(0f, 0f, angolo);
    }

    void AggiornaAudio()
    {
        if (emitter != null && emitter.IsPlaying())
        {
            emitter.SetParameter("SintoniaRadio", sintonia);
        }
    }
}