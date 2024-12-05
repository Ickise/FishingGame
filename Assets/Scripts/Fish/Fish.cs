using UnityEngine;

public class Fish : MonoBehaviour, ISubscribers
{
    [SerializeField, Header("Animation")] private float swingSpeed = 50f;
    [SerializeField] private float yOffsetAttach = -0.1f;
    [SerializeField] private float maxSwingAmount = 100f;
    [SerializeField, Header("Movement")] private float smoothTime = 0.1f;
    [SerializeField] private float minXArea = -8f;
    [SerializeField] private float maxXArea = 8f;
    [SerializeField] private float minYArea = 0f;
    [SerializeField] private float maxYArea = 5f;
    [SerializeField, Header("Projection")] private float launchForce = 20f;
    [SerializeField] private float torqueForce = 300f;
    [SerializeField] private float burstForceVariation = 0.2f;

    private bool isCaught;
    private bool isLaunch;
    private bool isMaxXArea;

    private float defaultRotationZ;
    private float currentSpeed = 50f;
    private float direction = 1f;

    private Vector3 previousMousePosition;
    private Vector3 currentPosition;
    private Vector3 velocity;

    private Rigidbody2D fishRigidbody2D;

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
        defaultRotationZ = transform.rotation.eulerAngles.z;
        previousMousePosition = InputManager.instance.worldPosition;
        fishRigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        currentPosition = transform.position;
        LimitArea();
        if (isLaunch) return;

        if (isCaught)
        {
            ReactToMouseMovement();
        }
        else
        {
            BasicMovement();
        }
    }

    public void AttachToHook(Transform hook)
    {
        if (isLaunch) return;
        transform.SetParent(hook);
        isCaught = true;
        transform.localPosition = new Vector3(0, hook.childCount * yOffsetAttach, 0);
        fishRigidbody2D.isKinematic = true;
    }

    private void ReactToMouseMovement()
    {
        Vector3 currentMousePosition = InputManager.instance.worldPosition;
        float mouseSpeedX = currentMousePosition.x - previousMousePosition.x;
        previousMousePosition = currentMousePosition;

        float swingAngle = Mathf.Clamp(mouseSpeedX * swingSpeed, -maxSwingAmount, maxSwingAmount);

        transform.localEulerAngles = new Vector3(0, 0, defaultRotationZ - swingAngle);
    }

    private void BasicMovement()
    {
        Vector3 targetPosition = new Vector3(
            currentPosition.x + direction * currentSpeed * Time.deltaTime,
            currentPosition.y,
            0
        );

        currentPosition = Vector3.SmoothDamp(currentPosition, targetPosition, ref velocity, smoothTime);

        transform.position = currentPosition;
    }

    private void LimitArea()
    {
        if (currentPosition.x >= maxXArea)
        {
            direction = -1f;
        }
        else if (currentPosition.x <= minXArea)
        {
            direction = 1f;
        }

        if (isLaunch)
        {
            float clampedX = Mathf.Clamp(transform.position.x, minXArea, maxXArea);
            float clampedY = Mathf.Clamp(transform.position.y, minYArea, maxYArea);
            currentPosition = new Vector3(clampedX, clampedY, currentPosition.z);
            transform.position = currentPosition;
        }
    }

    private void LaunchFishes()
    {
        if (fishRigidbody2D != null)
        {
            fishRigidbody2D.isKinematic = false;
            var force = Random.insideUnitCircle + Vector2.up; // *burstUpwardsInfluence
            float strength = launchForce + Random.Range(-burstForceVariation, burstForceVariation);
            fishRigidbody2D.AddForce(force.normalized * strength, ForceMode2D.Impulse);
            fishRigidbody2D.AddTorque(force.magnitude * 100);
        }

        transform.SetParent(null);
    }

    public void UpdateSubscriber(EventManager.EventActions eventActions, object data)
    {
        if (eventActions == EventManager.EventActions.LaunchFish && isCaught)
        {
            isLaunch = true;
            LaunchFishes();
        }
    }
}