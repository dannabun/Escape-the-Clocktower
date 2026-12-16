using UnityEngine;

// player settings, saved between sessions with PlayerPrefs
public static class Settings
{
    public static float Master
    {
        get { return PlayerPrefs.GetFloat("master", 1f); }
        set { PlayerPrefs.SetFloat("master", value); AudioListener.volume = value; }
    }

    public static float Effects
    {
        get { return PlayerPrefs.GetFloat("effects", 1f); }
        set { PlayerPrefs.SetFloat("effects", value); }
    }

    public static float Ambience
    {
        get { return PlayerPrefs.GetFloat("ambience", 0.8f); }
        set { PlayerPrefs.SetFloat("ambience", value); }
    }

    public static float Sensitivity
    {
        get { return PlayerPrefs.GetFloat("sensitivity", 1f); }
        set { PlayerPrefs.SetFloat("sensitivity", value); }
    }

    // "language" option for the notes: Cross's handwriting or a printed copy
    public static bool PrintedNotes
    {
        get { return PlayerPrefs.GetInt("printedNotes", 0) == 1; }
        set { PlayerPrefs.SetInt("printedNotes", value ? 1 : 0); }
    }

    [RuntimeInitializeOnLoadMethod]
    static void Apply()
    {
        AudioListener.volume = Master;
    }
}
