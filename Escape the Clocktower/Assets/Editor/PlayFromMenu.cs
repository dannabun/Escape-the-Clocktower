using UnityEditor;
using UnityEditor.SceneManagement;

// play button always starts from the main menu like the build does
[InitializeOnLoad]
public static class PlayFromMenu
{
    static PlayFromMenu()
    {
        EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/MainMenu.unity");
    }
}
