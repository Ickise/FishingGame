using UnityEngine;

public class HookMovement : MonoBehaviour
{
    [SerializeField] private float minXArea = -8f;
    [SerializeField] private float maxXArea = 8f;
    [SerializeField] private float fallSpeed = 50f;
    [SerializeField] private float smoothTime = 0.1f;

    private Vector3 velocity;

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
        Vector3 targetPosition = new Vector3(InputManager.instance.worldPosition.x,
            transform.position.y - fallSpeed * Time.deltaTime, 0);

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }
}