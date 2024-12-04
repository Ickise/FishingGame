using UnityEngine;

public class HookMovement : MonoBehaviour
{
    [SerializeField] private float minXArea = -8f;
    [SerializeField] private float maxXArea = 8f;
    [SerializeField] private float fallSpeed = 50f;
    [SerializeField] private float smoothTime = 0.1f;
    [SerializeField] private float transitionFallSpeed = 10f;
    [SerializeField] private float transitionDuration = 0.5f;

    [SerializeField] private int maxDepth = -5;

    private Vector3 velocity;

    private bool isDescending = true;
    private bool isTranslating;

    private float transitionTimer;
    private float currentSpeed = 50f;

    private void Update()
    {
        HookFollowMouseMovement();
        LimitArea();
    }

    private void LimitArea()
    {
        float clampedX = Mathf.Clamp(transform.position.x, minXArea, maxXArea);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }

    private void HookFollowMouseMovement()
    {
        if (IsToDeep() && !isTranslating)
        {
            isTranslating = true;
            transitionTimer = 0f;
        }

        if (isTranslating)
        {
            transitionTimer += Time.deltaTime / transitionDuration;
            currentSpeed = Mathf.Lerp(fallSpeed, transitionFallSpeed, transitionTimer);

            if (transitionTimer >= 1f)
            {
                isTranslating = false;
                currentSpeed = fallSpeed;
                isDescending = false;
            }
        }

        Vector3 targetPosition = isDescending
            ? new Vector3(InputManager.instance.worldPosition.x,
                transform.position.y - currentSpeed * Time.deltaTime, 0)
            : new Vector3(InputManager.instance.worldPosition.x,
                transform.position.y + currentSpeed * Time.deltaTime, 0);

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }

    private bool IsToDeep()
    {
        return transform.position.y <= maxDepth;
    }
}