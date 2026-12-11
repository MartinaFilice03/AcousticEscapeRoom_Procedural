using System.IO;
using UnityEngine;
using FMODUnity;

public class AmbientRainFMOD : MonoBehaviour
{
    [Range(0f, 1f)]
    public float volume = 0.16f;

    private FMOD.Sound rainSound;
    private FMOD.Channel rainChannel;

    void Start()
    {
        string path = Path.Combine(Application.streamingAssetsPath,
                                   "Ambience", "Pioggia_Leggera.wav");
        if (!File.Exists(path))
        {
            Debug.LogError("AmbientRainFMOD: file non trovato: " + path);
            return;
        }

        FMOD.RESULT result = RuntimeManager.CoreSystem.createSound(
            path, FMOD.MODE._2D | FMOD.MODE.LOOP_NORMAL | FMOD.MODE.CREATESTREAM,
            out rainSound);
        if (result != FMOD.RESULT.OK)
        {
            Debug.LogError("AmbientRainFMOD: caricamento: " + result);
            return;
        }

        FMOD.ChannelGroup masterGroup;
        result = RuntimeManager.CoreSystem.getMasterChannelGroup(out masterGroup);
        if (result != FMOD.RESULT.OK)
        {
            Debug.LogError("AmbientRainFMOD: master group: " + result);
            rainSound.release();
            rainSound = default(FMOD.Sound);
            return;
        }

        result = RuntimeManager.CoreSystem.playSound(
            rainSound, masterGroup, true, out rainChannel);
        if (result != FMOD.RESULT.OK)
        {
            Debug.LogError("AmbientRainFMOD: riproduzione: " + result);
            rainSound.release();
            rainSound = default(FMOD.Sound);
            return;
        }
        rainChannel.setVolume(volume);
        rainChannel.setPaused(false);
    }

    void Update()
    {
        if (rainChannel.hasHandle())
            rainChannel.setVolume(volume);
        rainChannel.setPaused(false);
    }

    void OnDestroy()
    {
        if (rainChannel.hasHandle())
            rainChannel.stop();
        if (rainSound.hasHandle())
            rainSound.release();
    }
}
