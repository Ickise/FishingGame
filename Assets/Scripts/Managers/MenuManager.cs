using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Menu GameObjects")] [SerializeField]
    private GameObject pauseMenu;

    [SerializeField] private GameObject collectionMenu;
    [SerializeField] private GameObject gameUi;

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void PauseGame(bool isPaused)
    {
        if (isPaused)
        {
            pauseMenu.SetActive(true);
            collectionMenu.SetActive(false);
            gameUi.SetActive(false);
            Time.timeScale = 0;
        }
        else
        {
            ResumeGame();
        }
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        collectionMenu.SetActive(false);
        gameUi.SetActive(true);
        Time.timeScale = 1;
    }

    public void ResetGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ToggleCollectionMenu()
    {
        bool isCollectionActive = collectionMenu.activeSelf;
        collectionMenu.SetActive(!isCollectionActive);
        pauseMenu.SetActive(isCollectionActive);
    }
}