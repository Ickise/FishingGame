using UnityEngine;

public class HookDetection : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<IFishable>() != null)
        {
        }
    }
}