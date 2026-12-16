using UnityEngine;

// touching this knocks the player back to a checkpoint (and can cost time)
// needs a trigger collider (and a kinematic rigidbody if it moves)
public class HazardZone : MonoBehaviour
{
    public float timePenalty = 30f;
    public Transform sendTo;                 // leave empty to use the last checkpoint
    public string message = "";              // leave empty for the default message
    public bool needsPower = false;          // pendulum doesn't hurt while it's stopped
    [Header("Push instead of reset (pistons)")]
    public float pushForce = 0f;             // > 0 shoves the player along this object's blue (forward) axis
    public float pushTime = 0.4f;

    void OnTriggerEnter(Collider other)
    {
        if (needsPower && ClockMechanism.Power < 0.5f) return;
        var player = other.GetComponent<PlayerController>();
        if (player == null || GameManager.Instance == null) return;

        if (pushForce > 0f)
        {
            Vector3 dir = transform.forward; dir.y = 0f;
            player.Push(dir.normalized * pushForce + Vector3.up * 4f, pushTime);
            SFX.Play("hit", transform.position, 0.8f);
            PlayerController.Shake(0.1f, 0.3f);
            return;
        }
        GameManager.Instance.HitHazard(timePenalty, sendTo, message);
    }
}
