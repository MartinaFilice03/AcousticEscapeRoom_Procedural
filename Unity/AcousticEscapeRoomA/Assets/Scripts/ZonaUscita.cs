
using UnityEngine;
using TMPro;
using FMODUnity;

public class ZonaUscita : MonoBehaviour
{
    [Header("Collegamenti")]
    public GeneratoreEnigma generatore;
    public PortaUscitaController porta;
    public TMP_Text messaggioVittoria;
    public TMP_Text testoPorta;

    [Header("Fine del gioco")]
    public PlayerMovement scriptMovimento;
    public PlayerFootstepsStudio scriptPassi;
    public StudioEventEmitter emitterPassi;

    private Quaternion rotazionePortaChiusa;
    private bool completata = false;

    void Start()
    {
        if (messaggioVittoria != null)
            messaggioVittoria.gameObject.SetActive(false);

        if (porta != null && porta.portaPivot != null)
        {
            rotazionePortaChiusa =
                porta.portaPivot.localRotation;
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (completata)
            return;

        CharacterController giocatore =
            other.GetComponentInParent<CharacterController>();

        if (giocatore == null)
            return;

        if (generatore == null ||
            porta == null ||
            porta.portaPivot == null)
            return;


        if (!generatore.AvvioCompletato)
            return;

        float angoloPorta = Quaternion.Angle(
            rotazionePortaChiusa,
            porta.portaPivot.localRotation
        );

        // Aspetta che la porta sia quasi del tutto aperta.
        if (angoloPorta <
            Mathf.Abs(porta.angoloApertura) - 1f)
            return;

        completata = true;

        Debug.Log("Acoustic Escape Room completata!");

        // Ferma il movimento.
        if (scriptMovimento != null)
            scriptMovimento.enabled = false;

        // Ferma la generazione dei passi.
        if (scriptPassi != null)
            scriptPassi.enabled = false;

        // Interrompe un eventuale evento FMOD dei passi.
        if (emitterPassi != null)
            emitterPassi.Stop();

        porta.enabled = false;

        if (testoPorta != null)
            testoPorta.gameObject.SetActive(false);

        if (messaggioVittoria != null)
        {
            messaggioVittoria.text =
                "Congratulazioni!\n" +
                "Hai completato l'Acoustic Escape Room!";

            messaggioVittoria.gameObject.SetActive(true);
        }
    }
}