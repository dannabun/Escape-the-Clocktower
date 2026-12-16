using UnityEngine;

// called from animation events on the piston clips
// Hiss = steam puff right before it fires so the player gets a warning
// Slam = ram hits the end of its stroke
public class PistonFX : MonoBehaviour
{
    public ParticleSystem steam;
    public float volume = 1f;

    public void Hiss()
    {
        if (steam != null) steam.Play();
        SFX.Play("steam_hiss", transform.position + Vector3.up, volume);
    }

    public void Slam()
    {
        SFX.Play("piston_slam", transform.position + Vector3.up, volume);
    }
}
