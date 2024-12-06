using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour, ISubscribers
{
    public static GameManager instance;

    [Header("Game Settings")] [SerializeField]
    private int maxFishCaught = 100;

    [Header("Managers")] [SerializeField] private UiManager uiManager;
    [SerializeField] private ResourceManager resourceManager;
    [SerializeField] private CollectionManager collectionManager;
    [SerializeField] private MenuManager menuManager;

    private int fishCaught;
    [SerializeField] private List<Fish> caughtFishes = new List<Fish>();

    [SerializeField] private GameObject fishRod;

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
    
    private void OnEnable()
    {
        EventManager.instance.Attach(this);
    }

    private void OnDisable()
    {
        EventManager.instance.Detach(this);
    }

    private void Start()
    {
        InitializeGame();
    }

    private void InitializeGame()
    {
        fishCaught = 0;
        caughtFishes.Clear();
        Time.timeScale = 1f;

        uiManager.UpdateFishCount(fishCaught);
        uiManager.UpdatePlayerMoney();
        fishRod.SetActive(false);
    }

    public void AddFish(Fish fish)
    {
        if (!caughtFishes.Contains(fish))
        {
            caughtFishes.Add(fish);
            fishCaught++;
            uiManager.UpdateFishCount(fishCaught);
        }
    }

    public void RemoveFish(Fish fish)
    {
        caughtFishes.Remove(fish);
        fishCaught--;
        uiManager.UpdateFishCount(fishCaught);

        if (caughtFishes.Count == 0)
        {
            EventManager.instance.NotifySubscribers(EventManager.EventActions.EndSlice);
        }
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
            Time.timeScale = 0f;
            menuManager.PauseGame(true);
        }
        else
        {
            Time.timeScale = 1f;
            menuManager.PauseGame(false);
        }
    }

    private void EndGame()
    {
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public int FishesCount()
    {
        return caughtFishes.Count;
    }

    public void UpdateSubscriber(EventManager.EventActions eventActions, object data)
    {
        if (eventActions == EventManager.EventActions.LaunchFish)
        {
            fishRod.SetActive(false);
        }

        if (eventActions == EventManager.EventActions.EndSlice)
        {
            fishRod.SetActive(true);
        }
    }
}