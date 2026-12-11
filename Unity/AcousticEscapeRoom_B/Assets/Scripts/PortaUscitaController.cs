
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using FMODUnity;

public class PortaUscitaController : MonoBehaviour
{
    [Header("Collegamenti")]
    public GeneratoreEnigma generatore;
    public Transform portaPivot;
    public Camera cameraGiocatore;
    public TMP_Text testoPorta;
    public StudioEventEmitter emitterSerratura;

    [Header("Apertura")]
    public float distanzaInterazione = 2.5f;
    public float angoloApertura = 90f;
    public float velocitaApertura = 90f;

    private Quaternion rotazioneChiusa;
    private bool sbloccata = false;
    private bool aperturaRichiesta = false;

    void Start()
    {
        if (portaPivot == null)
            portaPivot = transform;

        if (cameraGiocatore == null)
            cameraGiocatore = Camera.main;

        if (generatore == null || cameraGiocatore == null)
        {
            Debug.LogError(
                "PortaUscitaController: manca Generatore o Camera."
            );
            enabled = false;
            return;
        }

        rotazioneChiusa = portaPivot.localRotation;

        if (testoPorta != null)
            testoPorta.gameObject.SetActive(false);
    }

    void Update()
    {
        // La serratura si sblocca quando
        // il generatore raggiunge il regime massimo.
        if (!sbloccata && generatore.AvvioCompletato)
        {
            sbloccata = true;

            if (emitterSerratura != null)
                emitterSerratura.Play();

            Debug.Log("Serratura della porta sbloccata!");
        }

        bool vicino = Vector3.Distance(
            cameraGiocatore.transform.position,
            portaPivot.position
        ) <= distanzaInterazione;

        // Il giocatore apre la porta premendo E.
        if (vicino && sbloccata && !aperturaRichiesta &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            aperturaRichiesta = true;
        }

        Quaternion rotazioneAperta =
            rotazioneChiusa *
            Quaternion.Euler(0f, angoloApertura, 0f);

        if (aperturaRichiesta)
        {
            portaPivot.localRotation = Quaternion.RotateTowards(
                portaPivot.localRotation,
                rotazioneAperta,
                velocitaApertura * Time.deltaTime
            );
        }

        bool apertaCompletamente =
            aperturaRichiesta &&
            Quaternion.Angle(
                portaPivot.localRotation,
                rotazioneAperta
            ) < 1f;

        // Messaggi sullo schermo
        if (testoPorta != null)
        {
            bool mostra = vicino || apertaCompletamente;
            testoPorta.gameObject.SetActive(mostra);

            if (mostra)
            {
                if (apertaCompletamente)
                    testoPorta.text =
                        "Porta aperta! Raggiungi l'uscita.";
                else if (!sbloccata)
                    testoPorta.text =
                        "Porta bloccata. Avvia il generatore.";
                else if (!aperturaRichiesta)
                    testoPorta.text =
                        "Serratura sbloccata! Premi E per aprire.";
                else
                    testoPorta.text = "Apertura porta...";
            }
        }
    }
}