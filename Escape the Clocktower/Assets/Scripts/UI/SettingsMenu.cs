using UnityEngine;
using UnityEngine.UI;

// the settings page (main menu and pause menu both use it)
public class SettingsMenu : MonoBehaviour
{
    public Slider master;
    public Slider effects;
    public Slider ambience;
    public Slider sensitivity;
    public Toggle fullscreen;
    public Text languageLabel;
    public GameObject returnTo;     // the menu to show again when you press back

    void Awake()
    {
        master.onValueChanged.AddListener(v => Settings.Master = v);
        effects.onValueChanged.AddListener(v => { Settings.Effects = v; });
        ambience.onValueChanged.AddListener(v => Settings.Ambience = v);
        sensitivity.onValueChanged.AddListener(v => Settings.Sensitivity = v);
        fullscreen.onValueChanged.AddListener(v => Screen.fullScreen = v);
    }

    void OnEnable()
    {
        master.SetValueWithoutNotify(Settings.Master);
        effects.SetValueWithoutNotify(Settings.Effects);
        ambience.SetValueWithoutNotify(Settings.Ambience);
        sensitivity.SetValueWithoutNotify(Settings.Sensitivity);
        fullscreen.SetIsOnWithoutNotify(Screen.fullScreen);
        RefreshLanguage();
    }

    public void SwitchLanguage()
    {
        Settings.PrintedNotes = !Settings.PrintedNotes;
        RefreshLanguage();
        UISound.Click();
    }

    void RefreshLanguage()
    {
        languageLabel.text = Settings.PrintedNotes ? "English - printed notes" : "English - handwritten notes";
    }

    public void Back()
    {
        PlayerPrefs.Save();
        UISound.Click();
        gameObject.SetActive(false);
        if (returnTo != null) returnTo.SetActive(true);
    }
}
