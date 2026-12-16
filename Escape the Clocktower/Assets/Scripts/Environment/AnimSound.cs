using UnityEngine;

// lets an animation clip play a sound effect with an animation event
public class AnimSound : MonoBehaviour
{
    public float volume = 1f;

    public void PlaySound(string clipName)
    {
        SFX.Play(clipName, transform.position, volume);
    }
}
