using UnityEngine;

public class SequenzaEnigmi : MonoBehaviour
{
    [Header("Riferimenti")]
    public Transform cernieraArmadietto3;
    public RadioTuning radio;
    public GeneratoreEnigma generatore;

    [Header("Enigma 1")]
    public float angoloMinimoApertura = 60f;

    private Quaternion rotazioneIniziale;
    private bool enigma1Completato = false;
    private bool enigma2Completato = false;

    void Awake()
    {
        if (cernieraArmadietto3 == null ||
            radio == null ||
            generatore == null)
        {
            Debug.LogError(
                "SequenzaEnigmi: mancano dei riferimenti!"
            );

            enabled = false;
            return;
        }

        rotazioneIniziale = cernieraArmadietto3.localRotation;

        // All'inizio radio e generatore non sono utilizzabili
        radio.enabled = false;
        generatore.enabled = false;
    }

    void Update()
    {
        // ENIGMA 1: apertura dell'armadietto 3
        if (!enigma1Completato)
        {
            float apertura = Quaternion.Angle(
                rotazioneIniziale,
                cernieraArmadietto3.localRotation
            );

            if (apertura >= angoloMinimoApertura)
            {
                enigma1Completato = true;

                radio.enabled = true;

                Debug.Log(
                    "Enigma 1 completato! Radio sbloccata."
                );
            }
        }

        // ENIGMA 2: frequenza corretta della radio
        if (enigma1Completato &&
            !enigma2Completato &&
            radio.EnigmaCompletato)
        {
            enigma2Completato = true;

            generatore.enabled = true;

            Debug.Log(
                "Enigma 2 completato! Generatore sbloccato."
            );
        }
    }
}