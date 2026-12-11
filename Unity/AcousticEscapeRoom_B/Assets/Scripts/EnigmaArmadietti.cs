using UnityEngine;
using TMPro;

public class EnigmaArmadietti : MonoBehaviour
{
    public Transform cernieraCorretta;
    public TMP_Text messaggioEnigma;
    public Camera cameraGiocatore;

    public float angoloCompletamento = 60f;
    public float distanzaMessaggio = 3f;

    private Quaternion rotazioneIniziale;
    private bool completato = false;

    void Start()
    {
        if (cernieraCorretta == null)
        {
            Debug.LogError("Manca la cerniera dell'armadietto 3!");
            enabled = false;
            return;
        }

        if (cameraGiocatore == null)
            cameraGiocatore = Camera.main;

        rotazioneIniziale = cernieraCorretta.localRotation;

        if (messaggioEnigma != null)
            messaggioEnigma.gameObject.SetActive(false);
    }

    void Update()
    {
        // Controlla quando viene aperto l'armadietto 3
        if (!completato)
        {
            float apertura = Quaternion.Angle(
                rotazioneIniziale,
                cernieraCorretta.localRotation
            );

            if (apertura >= angoloCompletamento)
            {
                completato = true;

                if (messaggioEnigma != null)
                {
                    messaggioEnigma.text =
                        "Enigma 1 completato!\n" +
                        "Hai trovato la sorgente sonora.\n" +
                        "Vai alla radio.";
                }
            }
        }

        // Mostra il messaggio soltanto vicino all'armadietto
        if (messaggioEnigma != null)
        {
            bool vicino = cameraGiocatore != null &&
                Vector3.Distance(
                    cameraGiocatore.transform.position,
                    cernieraCorretta.position
                ) <= distanzaMessaggio;

            messaggioEnigma.gameObject.SetActive(
                completato && vicino
            );
        }
    }
}