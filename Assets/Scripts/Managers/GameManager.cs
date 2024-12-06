using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Game States")] public bool isGameRunning;
    public bool isGamePaused;

    [Header("Game Settings")] [SerializeField]
    private int maxFishCaught = 100;

    [Header("Managers")] [SerializeField] private UiManager uiManager;
    [SerializeField] private ResourceManager resourceManager;
    [SerializeField] private CollectionManager collectionManager;
    [SerializeField] private MenuManager menuManager;

    private int fishCaught;
    [SerializeField] private List<Fish> caughtFishes = new List<Fish>();

    private void Awake()
    {
        PreInitialize();
    }

    private void PreInitialize()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        InitializeGame();
    }

    private void InitializeGame()
    {
        isGameRunning = true;
        isGamePaused = false;
        fishCaught = 0;
        caughtFishes.Clear();
        Time.timeScale = 1f;

        uiManager.UpdateFishCount(fishCaught);
        uiManager.UpdatePlayerMoney();
    }

    public void AddFish(Fish fish)
    {
        if (caughtFishes.Contains(fish)) return;
        caughtFishes.Add(fish);
        fishCaught++;
        uiManager.UpdateFishCount(fishCaught);
    }

    public void RemoveFish(Fish fish)
    {
        caughtFishes.Remove(fish);
        fishCaught--;
        uiManager.UpdateFishCount(fishCaught);
    }

    public void AddMoney(int amount)
    {
        resourceManager.AddMoney(amount);
        uiManager.UpdatePlayerMoney();
    }

    public void UnlockFish(FishData fishData)
    {
        collectionManager.UnlockFish(fishData);
    }

    public void PauseGame(bool isPaused)
    {
        if (isPaused)
        {
            isGamePaused = true;
            Time.timeScale = 0f;
            menuManager.PauseGame(true);
        }
        else
        {
            isGamePaused = false;
            Time.timeScale = 1f;
            menuManager.PauseGame(false);
        }
    }

    private void EndGame()
    {
        isGameRunning = false;
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}