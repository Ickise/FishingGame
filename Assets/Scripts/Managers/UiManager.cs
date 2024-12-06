using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UiManager : MonoBehaviour
{
    public static UiManager instance;

    [SerializeField] private TextMeshProUGUI fishCountText;
    [SerializeField] private TextMeshProUGUI playerMoneyText;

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
    }

    public void UpdateFishCount(int fishListCount)
    {
        fishCountText.text = "Fish Count:" + fishListCount;
    }
    
    public void UpdatePlayerMoney()
    {
        playerMoneyText.text = ResourceManager.instance.playerMoney + "€";
    }
}