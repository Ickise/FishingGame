using UnityEngine;

public class FishingRodManager : MonoBehaviour
{
    [SerializeField] private FishingRod _fishingRod;
    
    public void EnableFishingRod()
    {
        if (InputManager.instance.launchGame)
        {
            _fishingRod.enabled = true;
        }
    }
}
