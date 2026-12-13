using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public ButtonManager pm;
    public bool isPaused;

    [Header("Scene Routing Settings")]
    [Tooltip("Type the exact name of your main gameplay puzzle level scene here (Case-sensitive!).")]
    [SerializeField] private string gameplaySceneName = "Tutorial";

    public void LoadMainMenuScene()
    {
        print("Exiting to Main Menu...");
        SceneManager.LoadScene("MainMenu");
    }

    public void TogglePause()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isPaused = !isPaused;
            pm.pauseMenu.SetActive(isPaused);
        }
    }
    private void Update()
    {
        TogglePause();
    }
    public void Unpause()
    {
        print("Resuming...");
        pm.pauseMenu.SetActive(false);
    }

    public void LoadSceneByIndex(int index)
    {
        SceneManager.LoadScene(index);
    }

    public void LoadNextScene()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
    }

    public void QuitGameApplication()
    {
        print("Quit Button Pressed! Closing the application...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}