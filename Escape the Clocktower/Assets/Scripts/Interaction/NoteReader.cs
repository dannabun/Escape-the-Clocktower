using UnityEngine;

public class NoteReader : Interactable
{
    public string title = "Note";
    [TextArea(4, 12)] public string body;
    public Texture page;
    public Texture printedPage;     // same page typed out, for the printed notes setting    // optional picture of the real thing (ticket, journal pages...) shown instead of the text

    public override void Interact(PlayerInteract player)
    {
        SFX.Play("note_open", transform.position, 0.8f);
        HUD.Instance.ShowNote(title, body, Settings.PrintedNotes && printedPage != null ? printedPage : page);
    }
}
