using System.Collections;
using UnityEngine;

// Opens a door. If an Animator is set it plays the door's "Open" animation (made in the Animation window),
// otherwise it just swings this object around its hinge.
public class DoorOpen : MonoBehaviour
{
    public bool isLocked = true;
    public float openAngle = 90f;
    public float openTime = 1.2f;
    public AudioSource openSound;
    public Animator animator;   // optional: needs "Open" and "Rattle" triggers

    bool isOpen = false;
    public bool IsOpen { get { return isOpen; } }

    Quaternion closedRot;
    Quaternion openRot;

    void Start()
    {
        closedRot = transform.localRotation;
        openRot = closedRot * Quaternion.Euler(0, openAngle, 0);
    }

    public void Unlock()
    {
        isLocked = false;
    }

    // call this from the interact script / puzzle when the player uses the door
    public void TryOpen()
    {
        if (isLocked || isOpen) return;

        isOpen = true;
        if (openSound != null) openSound.Play();
        else SFX.Play("door_open", transform.position);
        if (animator != null) animator.SetTrigger("Open");
        else StartCoroutine(Swing());
    }

    // little shake when the player tries a locked door
    public void Rattle()
    {
        if (animator != null && !isOpen) animator.SetTrigger("Rattle");
    }

    // for puzzles that open the door on their own
    public void UnlockAndOpen()
    {
        Unlock();
        TryOpen();
    }

    IEnumerator Swing()
    {
        float t = 0;
        while (t < openTime)
        {
            t += Time.deltaTime;
            float p = Mathf.SmoothStep(0, 1, t / openTime);
            transform.localRotation = Quaternion.Slerp(closedRot, openRot, p);
            yield return null;
        }
        transform.localRotation = openRot;
    }
}
