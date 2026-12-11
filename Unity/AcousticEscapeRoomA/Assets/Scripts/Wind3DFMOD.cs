using System.IO;
using UnityEngine;
using FMODUnity;

// Riproduce vento esterno come sorgente FMOD 3D, senza usare Unity Audio Source.
public class Wind3DFMOD : MonoBehaviour
{
    [Range(0f, 1f)] public float volume = 0.18f;
    [Min(0.1f)] public float minDistance = 2f;
    [Min(0.2f)] public float maxDistance = 16f;
    public bool variableGusts = true;

    private FMOD.Sound sound;
    private FMOD.Channel channel;
    private bool started;

    void Start()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "Ambience", "Vento_Esterno.wav");
        if (!File.Exists(path))
        {
            Debug.LogError("Wind3DFMOD: file non trovato: " + path, this);
            return;
        }

        FMOD.RESULT result = RuntimeManager.CoreSystem.createSound(
            path, FMOD.MODE._3D | FMOD.MODE.LOOP_NORMAL | FMOD.MODE.CREATESTREAM, out sound);
        if (result != FMOD.RESULT.OK)
        {
            Debug.LogError("Wind3DFMOD: caricamento vento fallito: " + result, this);
            return;
        }

        sound.set3DMinMaxDistance(minDistance, Mathf.Max(minDistance + 0.1f, maxDistance));
        // In pausa per assegnare posizione e volume prima di rendere udibile il vento.
        result = RuntimeManager.CoreSystem.playSound(sound, default(FMOD.ChannelGroup), true, out channel);
        if (result != FMOD.RESULT.OK)
        {
            Debug.LogError("Wind3DFMOD: riproduzione vento fallita: " + result, this);
            sound.release();
            return;
        }

        FMOD.VECTOR pos = ToFMOD(transform.position);
        FMOD.VECTOR vel = new FMOD.VECTOR();
        channel.set3DAttributes(ref pos, ref vel);
        channel.setVolume(volume);
        channel.setPaused(false);
        started = true;
    }

    void Update()
    {
        if (!started || !channel.hasHandle()) return;
        FMOD.VECTOR pos = ToFMOD(transform.position);
        FMOD.VECTOR vel = new FMOD.VECTOR();
        channel.set3DAttributes(ref pos, ref vel);
        float gust = variableGusts ? Mathf.Lerp(0.72f, 1f, Mathf.PerlinNoise(Time.time * 0.17f, 0.37f)) : 1f;
        channel.setVolume(volume * gust);
    }

    void OnDestroy()
    {
        if (channel.hasHandle()) channel.stop();
        if (sound.hasHandle()) sound.release();
    }

    private static FMOD.VECTOR ToFMOD(Vector3 p)
    {
        return new FMOD.VECTOR { x = p.x, y = p.y, z = p.z };
    }
}
