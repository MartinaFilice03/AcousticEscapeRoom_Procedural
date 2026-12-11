using System.Collections.Generic;
using System.IO;
using UnityEngine;
using FMODUnity;

// Passi in prima persona: sei campioni, ordine mescolato senza ripetizioni
// immediate e velocita' dei passi legata alla distanza percorsa.
// Richiede FMOD for Unity e i WAV in Assets/StreamingAssets/Footsteps.
public class PlayerFootstepsFMOD : MonoBehaviour
{
    [Header("Movimento")]
    [Min(0.4f)] public float metersPerStep = 1.55f;
    [Min(0f)] public float minimumMoveSpeed = 0.12f;
    public bool onlyWhenGrounded = true;

    [Header("Audio")]
    [Range(0f, 1f)] public float volume = 0.48f;
    [Range(0f, 0.3f)] public float volumeVariation = 0.07f;
    [Range(0f, 0.2f)] public float pitchVariation = 0.05f;

    private const int SampleCount = 6;
    private readonly FMOD.Sound[] samples = new FMOD.Sound[SampleCount];
    private readonly bool[] loaded = new bool[SampleCount];
    private readonly List<int> bag = new List<int>();
    private FMOD.ChannelGroup masterGroup;
    private CharacterController controller;
    private Vector3 previousPosition;
    private float distanceSinceStep;
    private int previousSample = -1;
    private int bagPosition;

    private void Start()
    {
        previousPosition = transform.position;
        controller = GetComponent<CharacterController>();
        if (controller == null)
            controller = GetComponentInChildren<CharacterController>();

        FMOD.RESULT result = RuntimeManager.CoreSystem.getMasterChannelGroup(out masterGroup);
        if (result != FMOD.RESULT.OK)
        {
            Debug.LogError("PlayerFootstepsFMOD: master audio non disponibile: " + result, this);
            enabled = false;
            return;
        }

        string dir = Path.Combine(Application.streamingAssetsPath, "Footsteps");
        for (int i = 0; i < SampleCount; i++)
        {
            string path = Path.Combine(dir, "Passo_" + (i + 1).ToString("00") + ".wav");
            result = RuntimeManager.CoreSystem.createSound(
                path, FMOD.MODE._2D | FMOD.MODE.LOOP_OFF | FMOD.MODE.CREATESAMPLE,
                out samples[i]);

            if (result == FMOD.RESULT.OK)
            {
                loaded[i] = true;
                bag.Add(i);
            }
            else
            {
                Debug.LogError("PlayerFootstepsFMOD: impossibile aprire " + path + " (" + result + ")", this);
            }
        }

        if (bag.Count == 0)
        {
            enabled = false;
            return;
        }
        ShuffleBag();
    }

    private void Update()
    {
        Vector3 currentPosition = transform.position;
        Vector3 delta = currentPosition - previousPosition;
        previousPosition = currentPosition;
        float horizontalDistance = new Vector2(delta.x, delta.z).magnitude;

        // Non riprodurre passi quando il personaggio e' fermo, in aria
        // oppure quando viene spostato bruscamente (teletrasporto).
        bool grounded = !onlyWhenGrounded || controller == null || controller.isGrounded;
        bool moving = Time.deltaTime > 0f &&
                      horizontalDistance / Time.deltaTime > minimumMoveSpeed;
        if (!grounded || !moving || horizontalDistance > 3f)
        {
            distanceSinceStep = 0f;
            return;
        }

        distanceSinceStep += horizontalDistance;
        if (distanceSinceStep >= metersPerStep)
        {
            distanceSinceStep -= metersPerStep;
            PlayStep();
        }
    }

    private void ShuffleBag()
    {
        // Fisher-Yates: ogni campione viene riprodotto una volta per ciclo.
        for (int i = bag.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = bag[i];
            bag[i] = bag[j];
            bag[j] = temp;
        }

        if (bag.Count > 1 && bag[0] == previousSample)
        {
            int swapIndex = Random.Range(1, bag.Count);
            int temp = bag[0];
            bag[0] = bag[swapIndex];
            bag[swapIndex] = temp;
        }
        bagPosition = 0;
    }

    private void PlayStep()
    {
        if (bagPosition >= bag.Count)
            ShuffleBag();

        int index = bag[bagPosition++];
        previousSample = index;
        if (!loaded[index]) return;

        FMOD.Channel channel;
        FMOD.RESULT result = RuntimeManager.CoreSystem.playSound(samples[index], masterGroup, true, out channel);
        if (result != FMOD.RESULT.OK)
        {
            Debug.LogWarning("PlayerFootstepsFMOD: errore riproduzione: " + result, this);
            return;
        }

        channel.setVolume(Mathf.Clamp01(volume + Random.Range(-volumeVariation, volumeVariation)));
        channel.setPitch(1f + Random.Range(-pitchVariation, pitchVariation));
        channel.setPaused(false);
    }

    private void OnDestroy()
    {
        for (int i = 0; i < SampleCount; i++)
        {
            if (loaded[i])
                samples[i].release();
        }
    }
}
