using UnityEngine;

// looping background sound (wind, ticking, machinery). follows the ambience volume setting
[RequireComponent(typeof(AudioSource))]
public class AmbientSound : MonoBehaviour
{
    public float volume = 0.5f;
    public bool needsPower = false;     // only audible once the tower mechanism is running

    AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.loop = true;
        if (!source.isPlaying) source.Play();
    }

    void Update()
    {
        float p = needsPower ? ClockMechanism.Power : 1f;
        source.volume = volume * p * Settings.Ambience;
    }
}
