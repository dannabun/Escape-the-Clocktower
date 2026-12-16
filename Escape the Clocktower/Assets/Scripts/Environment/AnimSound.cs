using UnityEngine;

// lets an animation clip play a sound effect with an animation event
public class AnimSound : MonoBehaviour
{
    public float volume = 1f;

    public void PlaySound(string clipName)
    {
        // play it where the listener is so it's always heard (the ending camera is far from the player)
        var ear = FindAnyObjectByType<AudioListener>();
        SFX.Play(clipName, ear != null ? ear.transform.position : transform.position, volume);
    }
}
