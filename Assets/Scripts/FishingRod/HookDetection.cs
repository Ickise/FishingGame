using System.Collections.Generic;
using UnityEngine;

public class HookDetection : MonoBehaviour
{
    [SerializeField] private List<Fish> fishes;

    [SerializeField] private HookMovement _hookMovement; 

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Fish>() != null)
        {
            Fish fish = other.GetComponent<Fish>();
            _hookMovement.isTranslating = true;
            fishes.Add(fish);
            fish.AttachToHook(transform);
        }
    }
}