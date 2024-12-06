using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CollectionManager : MonoBehaviour
{
    public static CollectionManager instance;

    [SerializeField] private List<FishData> fishCollection;

    [SerializeField] private GameObject fishCardPrefab;

    [SerializeField] private Transform cardParent;

    private Image fishImage;

    private TextMeshProUGUI fishName;
    private TextMeshProUGUI fishValue;

    private void Awake()
    {
        PreInitialize();
    }

    private void OnEnable()
    {
        RefreshCollection();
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
    }
    
    private void PopulateCollection()
    {
        foreach (FishData fish in fishCollection)
        {
            GameObject card = Instantiate(fishCardPrefab, cardParent);
            
            fishImage = card.transform.GetChild(1).GetComponentInChildren<Image>();

            fishName = card.transform.GetChild(2).GetComponentInChildren<TextMeshProUGUI>();
            fishValue = card.transform.GetChild(3).GetComponentInChildren<TextMeshProUGUI>();

            if (fish.isCollected)
            {
                fishImage.sprite = fish.FishSprite;
                fishName.text = fish.FishName;
                fishValue.text = $"{fish.FishValue} €";
            }
            else
            {
                fishImage.sprite = fish.ShadowSprite;
                fishName.text = "???";
                fishValue.text = "???";
            }
        }
    }

    public void UnlockFish(FishData newFish)
    {
        if (!newFish.isCollected)
        {
            newFish.isCollected = true;
            PopulateCollection();
        }
    }

    private void RefreshCollection()
    {
        foreach (Transform child in cardParent)
        {
            Destroy(child.gameObject);
        }

        PopulateCollection();
    }
}