using UnityEngine;
using UnityEngine.EventSystems;

// put on a button: clicks and hover ticks for menus
public class UISound : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public void OnPointerEnter(PointerEventData e) { Play("ui_hover", 0.5f); }
    public void OnPointerClick(PointerEventData e) { Play("ui_click", 0.9f); }

    public static void Click() { Play("ui_click", 0.9f); }

    static void Play(string name, float volume)
    {
        var clip = SFX.Get(name);
        if (clip == null) return;
        var cam = Camera.main;
        Vector3 pos = cam != null ? cam.transform.position : Vector3.zero;
        AudioSource.PlayClipAtPoint(clip, pos, volume * Settings.Effects);
    }
}
