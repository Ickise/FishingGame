using UnityEngine;
using UnityEngine.InputSystem;

public class FishingRod : MonoBehaviour
{
    [SerializeField] private float minXArea;
    [SerializeField] private float minYArea;
    [SerializeField] private float maxXArea;
    [SerializeField] private float maxYArea;

    private Transform hookTransform;

    private void Awake()
    {
        hookTransform = transform;
    }

    private void Update()
    {
        HookFollowMouse();
        LimitArea();
    }

    private void LimitArea()
    {
        if (hookTransform.position.x >= maxXArea ||  hookTransform.position.x <= minXArea) // condition pas forcément utile
        {
            hookTransform.position = new Vector3(Mathf.Clamp(hookTransform.position.x, minXArea, maxXArea), hookTransform.position.y, 0) ;
        }
    }

    private void HookFollowMouse()
    {
        hookTransform.position = InputManager.instance.worldPosition;
    }
}