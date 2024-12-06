using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager instance;

    public int playerMoney;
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

    public void AddMoney(int moneyToAdd)
    {
        playerMoney += moneyToAdd;
    }

    public void RemoveMoney(int moneyToRemove)
    {
        playerMoney -= moneyToRemove;
    }
}
