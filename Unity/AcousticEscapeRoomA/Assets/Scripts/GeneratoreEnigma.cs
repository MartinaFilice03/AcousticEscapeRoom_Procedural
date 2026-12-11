
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using FMODUnity;

public class GeneratoreEnigma : MonoBehaviour
{
    public Transform player;
    public Transform ventolaPivot;
    public TMP_Text testoGeneratore;
    public StudioEventEmitter emitterMotore;

    public float distanzaInterazione = 3f;
    public float durataAvvio = 6f;

    private string codiceInserito = "";
    private bool inserimentoAttivo = false;
    private bool avviato = false;
    private float regime = 0f;

    public bool AvvioCompletato =>
        avviato && regime >= 1f;

    void Start()
    {
        if (player == null && Camera.main != null)
            player = Camera.main.transform;

        if (emitterMotore == null)
            emitterMotore = GetComponent<StudioEventEmitter>();

        if (testoGeneratore != null)
            testoGeneratore.gameObject.SetActive(false);
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;

        
        bool vicino = player != null &&
            Vector3.Distance(player.position, transform.position)
            <= distanzaInterazione;

        bool guardaGeneratore = false;

        if (Camera.main != null)
        {
            Vector3 direzione =
                transform.position - Camera.main.transform.position;

            direzione.y = 0f;

            Vector3 avanti = Camera.main.transform.forward;
            avanti.y = 0f;

            if (direzione.sqrMagnitude > 0.001f &&
                avanti.sqrMagnitude > 0.001f)
            {
                guardaGeneratore = Vector3.Dot(
                    avanti.normalized,
                    direzione.normalized
                ) > 0.85f;
            }
        }

        vicino = vicino && guardaGeneratore;


        if (!avviato && kb != null && vicino &&
            kb.gKey.wasPressedThisFrame)
        {
            inserimentoAttivo = !inserimentoAttivo;
            codiceInserito = "";
        }

        if (inserimentoAttivo && !vicino)
        {
            inserimentoAttivo = false;
            codiceInserito = "";
        }

        if (inserimentoAttivo && kb != null)
        {
            LeggiCodice(kb);
        }

        if (avviato)
        {
            regime = Mathf.MoveTowards(
                regime,
                1f,
                Time.deltaTime / Mathf.Max(0.1f, durataAvvio)
            );

            if (ventolaPivot != null)
            {
                float velocita = Mathf.Lerp(70f, 900f, regime);

                ventolaPivot.Rotate(
                    Vector3.forward,
                    velocita * Time.deltaTime,
                    Space.Self
                );
            }

            if (emitterMotore != null && emitterMotore.IsPlaying())
            {
                emitterMotore.SetParameter("RegimeMotore", regime);

                emitterMotore.EventInstance.setPitch(
                    Mathf.Lerp(0.6f, 1.4f, regime)
                );

                emitterMotore.EventInstance.setVolume(
                    Mathf.Lerp(0.2f, 0.8f, regime)
                );
            }
        }

        AggiornaTesto(vicino);
    }

    void LeggiCodice(Keyboard kb)
    {
        if (kb.digit0Key.wasPressedThisFrame || kb.numpad0Key.wasPressedThisFrame) Aggiungi("0");
        if (kb.digit1Key.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame) Aggiungi("1");
        if (kb.digit2Key.wasPressedThisFrame || kb.numpad2Key.wasPressedThisFrame) Aggiungi("2");
        if (kb.digit3Key.wasPressedThisFrame || kb.numpad3Key.wasPressedThisFrame) Aggiungi("3");
        if (kb.digit4Key.wasPressedThisFrame || kb.numpad4Key.wasPressedThisFrame) Aggiungi("4");
        if (kb.digit5Key.wasPressedThisFrame || kb.numpad5Key.wasPressedThisFrame) Aggiungi("5");
        if (kb.digit6Key.wasPressedThisFrame || kb.numpad6Key.wasPressedThisFrame) Aggiungi("6");
        if (kb.digit7Key.wasPressedThisFrame || kb.numpad7Key.wasPressedThisFrame) Aggiungi("7");
        if (kb.digit8Key.wasPressedThisFrame || kb.numpad8Key.wasPressedThisFrame) Aggiungi("8");
        if (kb.digit9Key.wasPressedThisFrame || kb.numpad9Key.wasPressedThisFrame) Aggiungi("9");

        if (kb.backspaceKey.wasPressedThisFrame &&
            codiceInserito.Length > 0)
        {
            codiceInserito = codiceInserito.Substring(
                0, codiceInserito.Length - 1
            );
        }

        if (kb.enterKey.wasPressedThisFrame ||
            kb.numpadEnterKey.wasPressedThisFrame)
        {
            if (codiceInserito == "314")
            {
                avviato = true;
                inserimentoAttivo = false;

                if (emitterMotore != null)
                    emitterMotore.Play();

                Debug.Log("Codice corretto: generatore avviato!");
            }
            else
            {
                Debug.Log("Codice errato!");
                codiceInserito = "";
            }
        }
    }

    void Aggiungi(string cifra)
    {
        if (codiceInserito.Length < 3)
            codiceInserito += cifra;
    }

    void AggiornaTesto(bool vicino)
    {
        if (testoGeneratore == null)
            return;

        testoGeneratore.gameObject.SetActive(vicino);

        if (!vicino)
            return;

        if (avviato)
        {
            testoGeneratore.text = AvvioCompletato
                ? "Generatore acceso!"
                : "Avvio generatore: " +
                  Mathf.RoundToInt(regime * 100f) + "%";
        }
        else if (inserimentoAttivo)
        {
            testoGeneratore.text =
                "Codice: " + codiceInserito +
                "\nInvio: conferma | G: esci";
        }
        else
        {
            testoGeneratore.text =
                "Premi G per inserire il codice";
        }
    }
}