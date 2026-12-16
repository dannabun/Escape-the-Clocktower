using UnityEditor;
using UnityEditor.SceneManagement;

// Pressing Play in the editor always starts from the main menu, like the real build.
[InitializeOnLoad]
public static class PlayFromMenu
{
    static PlayFromMenu()
    {
        EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/MainMenu.unity");
    }
}
