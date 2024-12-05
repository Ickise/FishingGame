using UnityEngine;

public class HookMovement : MonoBehaviour, ISubscribers
{
    [SerializeField] private float minXArea = -8f;
    [SerializeField] private float maxXArea = 8f;
    [SerializeField] private float fallSpeed = 50f;
    [SerializeField] private float smoothTime = 0.1f;
    [SerializeField] private float transitionFallSpeed = 10f;
    [SerializeField] private float transitionDuration = 0.5f;

    [SerializeField] private int maxDepth = -5;

    private float currentSpeed = 50f;
    private float transitionTimer;
    private float lastXPosition;

    private bool isDescending = true;
    private bool isTranslating;
    private bool hasLaunched;

    private Vector3 velocity;
    private Vector3 currentPosition;
    
    private void OnEnable()
    {
        EventManager.instance.Attach(this);
    }

    private void OnDisable()
    {
        EventManager.instance.Detach(this);
    }
    
    private void Start()
    {
        currentPosition = transform.position;
    }

    private void Update()
    {
        currentPosition = transform.position;
        HookFollowMouseMovement();
        LimitArea();

        if (IsOnSurface() && !hasLaunched)
        {
            EventManager.instance.NotifySubscribers(EventManager.EventActions.LaunchFish);
        }
    }

    private void LimitArea()
    {
        float clampedX = Mathf.Clamp(transform.position.x, minXArea, maxXArea);
        currentPosition = new Vector3(clampedX, currentPosition.y, currentPosition.z);
        transform.position = currentPosition;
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
                currentPosition.y - currentSpeed * Time.deltaTime, 0)
            : new Vector3(InputManager.instance.worldPosition.x,
                currentPosition.y + currentSpeed * Time.deltaTime, 0);

        currentPosition = Vector3.SmoothDamp(currentPosition, targetPosition, ref velocity, smoothTime);
        
        transform.position = currentPosition;
    }

    private bool IsToDeep()
    {
        return  currentPosition.y <= maxDepth;
    }

    private bool IsOnSurface()
    {
        return currentPosition.y >= 0;
    }

    public void UpdateSubscriber(EventManager.EventActions eventActions, object data)
    {
        if (eventActions == EventManager.EventActions.CaughtFish)
        {
            isTranslating = true;
        }
        if (eventActions == EventManager.EventActions.LaunchFish)
        {
            hasLaunched = true;
        }
    }
}