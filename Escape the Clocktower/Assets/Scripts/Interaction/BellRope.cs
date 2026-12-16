using UnityEngine;

// the bell rope in the lantern room. pulling it rings the bell early = you win.
// it stays hooked up out of reach until the weights puzzle lowers it (door = the rope's DoorOpen/Animator)
public class BellRope : Interactable
{
    public DoorOpen lowered;
    public Animator bell;            // optional: "Ring" trigger swings the bell
    public string notReadyMessage = "The rope is lashed up at the headstock, out of reach.";

    bool rung;

    public override string GetPrompt(PlayerInteract player)
    {
        if (rung) return "";
        if (lowered != null && !lowered.IsOpen) return "";
        return prompt;
    }

    public override void Interact(PlayerInteract player)
    {
        if (rung || GameManager.Instance == null) return;
        if (lowered != null && !lowered.IsOpen)
        {
            HUD.Instance.ShowMessage(notReadyMessage);
            return;
        }
        rung = true;
        if (bell != null) bell.SetTrigger("Ring");
        SFX.Play("bell_toll", transform.position, 1f);
        PlayerController.Shake(0.2f, 2f);
        GameManager.Instance.Win();
    }
}
