using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
   [SerializeField] private GameObject pauseMenu;

   public void QuitGame()
   {
      Application.Quit();
   }

   public void PauseGame()
   {
      if (InputManager.instance.isPausing)
      {
         pauseMenu.SetActive(true);
         Time.timeScale = 0;
      }
      else
      {
         ResetTimeScale();
         pauseMenu.SetActive(false);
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
