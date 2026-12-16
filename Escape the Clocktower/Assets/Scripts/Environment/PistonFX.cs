using UnityEngine;

// the piston clips call these with animation events:
// Hiss = the relief valve blows a jet of steam just before it fires (your warning)
// Slam = the ram hits the end of its stroke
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
