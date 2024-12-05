using System.Collections.Generic;
using UnityEngine;

public class HookDetection : MonoBehaviour, ISubscribers
{
    [SerializeField] private List<Fish> fishes;
    
    private Fish fish;
    
    private void OnEnable()
    {
        EventManager.instance.Attach(this);
    }

    private void OnDisable()
    {
        EventManager.instance.Detach(this);
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Fish>() != null)
        {
            fish = other.GetComponent<Fish>();
            EventManager.instance.NotifySubscribers(EventManager.EventActions.CaughtFish);
        }
    }

    public void UpdateSubscriber(EventManager.EventActions eventActions, object data)
    {
        if (eventActions == EventManager.EventActions.CaughtFish)
        {
            fishes.Add(fish);
            fish.AttachToHook(transform);
        }
        
        if (eventActions == EventManager.EventActions.LaunchFish)
        {
            fishes.Clear();
        }
    }
}