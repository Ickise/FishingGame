using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
   [SerializeField] private GameObject pauseMenu;
   [SerializeField] private GameObject collectionMenu;
   [SerializeField] private GameObject gameUi;

   public void QuitGame()
   {
      Application.Quit();
   }

   public void PauseGame()
   {
      if (InputManager.instance.isPausing)
      {
         pauseMenu.SetActive(true);
         gameUi.SetActive(false);
         Time.timeScale = 0;
      }
      else
      {
         ResetTimeScale();
         collectionMenu.SetActive(false);
         pauseMenu.SetActive(false);
         gameUi.SetActive(true);
      }
   }

   public void ResetTimeScale()
   {
      Time.timeScale = 1;
   }

   public void ResetGame()
   {
      SceneManager.LoadScene("Game");
   }
}
