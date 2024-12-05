using System.Collections.Generic;
using UnityEngine;

public class CollectionManager : MonoBehaviour, ISubscribers
{
    [SerializeField] private List<FishData> fishDatasCollection = new List<FishData>();

    private void OnEnable()
    {
        EventManager.instance.Attach(this);
    }

    private void OnDisable()
    {
        EventManager.instance.Detach(this);
    }

    public void UpdateSubscriber(EventManager.EventActions eventAction, object data)
    {
        if (eventAction == EventManager.EventActions.CaughtFish)
        {
            FishData fishData = data as FishData;
            
            if (fishData != null && !fishDatasCollection.Contains(fishData))
            {
                fishDatasCollection.Add(fishData);
                fishData.isCollected = true;
                UpdateUI(fishData);
            }
        }
    }
    
    private void UpdateUI(FishData fishData)
    {
        Debug.Log($"Poisson ajouté à la collection: {fishData.FishName}");
    }
}