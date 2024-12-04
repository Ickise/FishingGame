using UnityEngine;

public class HookMovement : MonoBehaviour
{
    [SerializeField] private float minXArea = -8f;
    [SerializeField] private float maxXArea = 8f;
    [SerializeField] private float fallSpeed = 50f;
    [SerializeField] private float smoothTime = 0.1f;

    [SerializeField] private int maxDepth = 5;

    private Vector3 velocity;

    private bool isDescending = true;

    private void Update()
    {
        HookFollowMouse();
        LimitArea();
    }

    private void LimitArea()
    {
        float clampedX = Mathf.Clamp(transform.position.x, minXArea, maxXArea);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }

    private void HookFollowMouse()
    {
        if (IsToDeep() && isDescending)
        {
            isDescending = false;
        }

        Vector3 targetPosition = isDescending
            ? new Vector3(InputManager.instance.worldPosition.x,
                transform.position.y - fallSpeed * Time.deltaTime, 0)
            : new Vector3(InputManager.instance.worldPosition.x,
                transform.position.y + fallSpeed * Time.deltaTime, 0);

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }

    private bool IsToDeep()
    {
        return transform.position.y <= maxDepth;
    }
}