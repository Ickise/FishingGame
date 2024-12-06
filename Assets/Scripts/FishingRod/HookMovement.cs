using Unity.VisualScripting;
using UnityEngine;

public class HookMovement : MonoBehaviour, ISubscribers
{
    [Header("Movement Settings")] [SerializeField]
    private float minXPosition = -8f;

    [SerializeField] private float maxXPosition = 8f;
    [SerializeField] private float descendSpeed = 50f;
    [SerializeField] private float ascendSpeed = 10f;
    [SerializeField] private float smoothTime = 0.1f;
    [SerializeField] private float transitionDuration = 0.5f;
    [SerializeField] private float surfaceValue = 0f;
    [SerializeField] private int maxDepth = -5;

    private Vector3 velocity;
    private float currentSpeed;
    private float transitionTimer = 0f;
    private bool isDescending = true;
    private bool isTransitioning;
    private bool hasLaunched;
    private bool isOnSurface;

    private Vector3 currentPosition;
    private Vector3 initialPosition;

    private bool IsTooDeep() => currentPosition.y <= maxDepth;

    private void OnEnable()
    {
        ResetParameters();
        EventManager.instance.Attach(this);
    }

    private void OnDisable()
    {
        EventManager.instance.Detach(this);
    }

    private void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        initialPosition = transform.position;
        currentPosition = transform.position;
        currentSpeed = descendSpeed;
    }

    private void Update()
    {
        currentPosition = transform.position;
        IsOnSurface();

        if (!hasLaunched)
        {
            FollowMouse();
            LimitHorizontalMovement();

            if (isOnSurface)
            {
                TriggerLaunch();
            }
        }
    }

    private void FollowMouse()
    {
        if (IsTooDeep() && !isTransitioning)
        {
            StartTransition();
        }

        if (isTransitioning)
        {
            HandleTransition();
        }

        Vector3 targetPosition = new Vector3(
            InputManager.instance.worldPosition.x,
            currentPosition.y + (isDescending ? -currentSpeed : currentSpeed) * Time.deltaTime,
            0
        );

        currentPosition = Vector3.SmoothDamp(currentPosition, targetPosition, ref velocity, smoothTime);
        transform.position = currentPosition;
    }

    private void LimitHorizontalMovement()
    {
        float clampedX = Mathf.Clamp(currentPosition.x, minXPosition, maxXPosition);
        currentPosition = new Vector3(clampedX, currentPosition.y, currentPosition.z);
        transform.position = currentPosition;
    }

    private void StartTransition()
    {
        isTransitioning = true;
        transitionTimer = 0f;
    }

    private void HandleTransition()
    {
        transitionTimer += Time.deltaTime / transitionDuration;
        currentSpeed = Mathf.Lerp(descendSpeed, ascendSpeed, transitionTimer);

        if (transitionTimer >= 1f)
        {
            EndTransition();
        }
    }

    private void EndTransition()
    {
        isTransitioning = false;
        currentSpeed = descendSpeed;
        isDescending = false;
        isOnSurface = false;
    }

    private void TriggerLaunch()
    {
        EventManager.instance.NotifySubscribers(EventManager.EventActions.LaunchFish);
        hasLaunched = true;
    }

    private void IsOnSurface()
    {
        if (currentPosition.y >= surfaceValue && GameManager.instance.FishesCount() != 0)
        {
            isOnSurface = true;
        }
        else
        {
            isOnSurface = false;
        }
    }

    private void ResetParameters()
    {
        hasLaunched = false;
        isTransitioning = false;
        isOnSurface = false;
        isDescending = true;
        currentSpeed = descendSpeed;
        transform.position = initialPosition;
        currentPosition = transform.position;
        transitionTimer = 0f;
    }

    public void UpdateSubscriber(EventManager.EventActions eventActions, object data)
    {
        if (eventActions == EventManager.EventActions.CaughtFish)
        {
            isTransitioning = true;
        }
    }
}