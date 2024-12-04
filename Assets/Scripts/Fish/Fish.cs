using UnityEngine;

public class Fish : MonoBehaviour, IFishable
{
    public void GetFish()
    {
        Debug.Log("I'm a fish!");
    }
}
