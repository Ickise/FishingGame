using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    public static EventManager instance;
    
    public enum EventActions
    {
        CaughtFish,
        LaunchFish,
        SliceFish,
        EndSlice,
    }

    private List<ISubscribers> subscribers;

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
            Destroy(instance.gameObject);
        }
        
        subscribers = new List<ISubscribers>();
    }
    
    public void Attach(ISubscribers subscriber)
    {
        subscribers.Add(subscriber);
    }

    public void Detach(ISubscribers subscriber)
    {
        subscribers.Remove(subscriber);
    }

    public void NotifySubscribers(EventActions eventActions, object data = null)
    {
        foreach (var subscriber in subscribers.ToList())
        {
            subscriber.UpdateSubscriber(eventActions, data);
        }
    }
}