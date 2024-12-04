using UnityEngine;

public class HookMovement : MonoBehaviour
{
    [SerializeField] private float minXArea;
    [SerializeField] private float maxXArea;

    [SerializeField] private float fallSpeed = 50f;
    [SerializeField] private float smoothTime = 0.2f;

    [SerializeField] private Rigidbody2D hookRigidbody;

    private Vector3 velocity;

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