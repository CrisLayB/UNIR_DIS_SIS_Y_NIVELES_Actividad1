using UnityEngine;

public class UIButtonAction : MonoBehaviour
{   
    public void LoadScene(string sceneToLoad)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneToLoad);
    }

    public void OnApplicationQuit()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        // Quit in Ejecutable Game
        #else
            Application.Quit();
        #endif
    }
}
