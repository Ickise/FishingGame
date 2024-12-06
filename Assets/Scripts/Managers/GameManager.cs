using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour, ISubscribers
{
    [SerializeField] private CameraMovement cameraMovement;
    [SerializeField] private HookMovement hookMovement;
    [SerializeField] private HookDetection hookDetection;

    private List<Fish> caughtFishes = new List<Fish>();
    private bool isPhaseSliceActive = false;

    private void OnEnable()
    {
        EventManager.instance.Attach(this);
    }

    private void OnDisable()
    {
        EventManager.instance.Detach(this);
    }

    public void UpdateSubscriber(EventManager.EventActions eventActions, object data)
    {
        switch (eventActions)
        {
            case EventManager.EventActions.CaughtFish:
                HandleCaughtFish(data as Fish);
                break;

            case EventManager.EventActions.LaunchFish:
                StartSlicePhase();
                break;

            case EventManager.EventActions.SliceFish:
                HandleSlicedFish(data as Fish);
                break;

            case EventManager.EventActions.EndSlice:
                EndSlicePhase();
                break;
        }
    }

    private void HandleCaughtFish(Fish fish)
    {
        if (fish == null) return;

        caughtFishes.Add(fish);
        fish.AttachToHook(hookDetection.transform);

        UiManager.instance.UpdateFishCount(caughtFishes.Count);
    }

    private void StartSlicePhase()
    {
        isPhaseSliceActive = true;

        // cameraMovement.StartSliceCamera();
    }

    private void HandleSlicedFish(Fish fish)
    {
        if (fish == null) return;

        caughtFishes.Remove(fish);
        UiManager.instance.UpdateFishCount(caughtFishes.Count);

        if (caughtFishes.Count == 0 && isPhaseSliceActive)
        {
            EventManager.instance.NotifySubscribers(EventManager.EventActions.EndSlice);
        }
    }

    private void EndSlicePhase()
    {
        isPhaseSliceActive = false;
        cameraMovement.ResetCamera();
        caughtFishes.Clear();

        PrepareNewGame();
    }

    private void PrepareNewGame()
    {
        //hookMovement.ResetHook();
      //  UiManager.instance.ResetGameUI();
    }
}
