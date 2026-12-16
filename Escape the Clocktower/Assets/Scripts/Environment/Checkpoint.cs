using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Transform spawnPoint;
    [TextArea] public string enterMessage = "";   // shown the first time the player walks in
    bool shown;

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerController>() != null && GameManager.Instance != null)
        {
            GameManager.Instance.respawnPoint = spawnPoint != null ? spawnPoint : transform;
            if (!shown && enterMessage != "")
            {
                shown = true;
                HUD.Instance.ShowMessage(enterMessage, 6f);
            }
        }
    }
}
