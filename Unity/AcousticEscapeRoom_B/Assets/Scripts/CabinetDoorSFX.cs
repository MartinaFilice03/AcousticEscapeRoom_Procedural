using System.IO;
using UnityEngine;
using FMODUnity;

// Suono metallico 3D dell'anta, senza aggiungere nuovi eventi in FMOD Studio.
// Applicare questo componente a SorgenteSonora e assegnare Cerniera_Anta.
public class CabinetDoorSFX : MonoBehaviour
{
    [Header("Riferimenti")]
    public Transform hinge;

    [Header("Suono FMOD")]
    [Range(0f, 1f)] public float volume = 0.65f;
    public float minDistance = 0.6f;
    public float maxDistance = 12f;

    private Quaternion closedRotation;
    private float previousAngle;
    private bool wasMoving;

    private FMOD.Sound openingSound;
    private FMOD.Sound closingSound;
    private bool openingLoaded;
    private bool closingLoaded;

    void Start()
    {
        if (hinge == null)
        {
            Debug.LogError("CabinetDoorSFX: assegna Cerniera_Anta al campo Hinge.", this);
            enabled = false;
            return;
        }

        closedRotation = hinge.localRotation;
        previousAngle = 0f;

        string folder = Path.Combine(Application.streamingAssetsPath, "DoorSFX");
        var core = RuntimeManager.CoreSystem;

        FMOD.RESULT openingResult = core.createSound(
            Path.Combine(folder, "Anta_Apertura_Metallo.wav"),
            FMOD.MODE._3D | FMOD.MODE.LOOP_OFF,
            out openingSound);
        openingLoaded = openingResult == FMOD.RESULT.OK;
        if (!openingLoaded)
            Debug.LogError("CabinetDoorSFX: errore audio apertura: " + openingResult, this);

        FMOD.RESULT closingResult = core.createSound(
            Path.Combine(folder, "Anta_Chiusura_Metallo.wav"),
            FMOD.MODE._3D | FMOD.MODE.LOOP_OFF,
            out closingSound);
        closingLoaded = closingResult == FMOD.RESULT.OK;
        if (!closingLoaded)
            Debug.LogError("CabinetDoorSFX: errore audio chiusura: " + closingResult, this);
    }

    void LateUpdate()
    {
        // Lo script CabinetDoor muove la cerniera in Update.
        // Qui rileviamo l'inizio del movimento, senza modificare CabinetDoor.
        float angle = Quaternion.Angle(closedRotation, hinge.localRotation);
        float change = angle - previousAngle;
        bool movingNow = Mathf.Abs(change) > 0.08f;

        if (movingNow && !wasMoving)
            PlayDoorSound(opening: change > 0f);

        wasMoving = movingNow;
        previousAngle = angle;
    }

    private void PlayDoorSound(bool opening)
    {
        if (opening ? !openingLoaded : !closingLoaded)
            return;

        FMOD.Sound sound = opening ? openingSound : closingSound;
        var core = RuntimeManager.CoreSystem;

        FMOD.ChannelGroup master;
        if (core.getMasterChannelGroup(out master) != FMOD.RESULT.OK)
            return;

        FMOD.Channel channel;
        FMOD.RESULT result = core.playSound(sound, master, true, out channel);
        if (result != FMOD.RESULT.OK)
        {
            Debug.LogWarning("CabinetDoorSFX: impossibile riprodurre il suono: " + result, this);
            return;
        }

        Vector3 world = transform.position;
        FMOD.VECTOR position = new FMOD.VECTOR { x = world.x, y = world.y, z = world.z };
        FMOD.VECTOR velocity = new FMOD.VECTOR { x = 0f, y = 0f, z = 0f };

        channel.set3DAttributes(ref position, ref velocity);
        channel.set3DMinMaxDistance(minDistance, maxDistance);
        channel.setVolume(volume);
        channel.setPaused(false);
    }

    void OnDestroy()
    {
        if (openingLoaded)
            openingSound.release();
        if (closingLoaded)
            closingSound.release();
    }
}
