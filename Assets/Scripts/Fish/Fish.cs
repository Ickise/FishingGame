using UnityEngine;

public class Fish : MonoBehaviour, ISubscribers
{
    [Header("Animation Settings")] [SerializeField]
    private float yOffsetAttach = -0.1f;

    [SerializeField] private float vibrationSpeed = 8f;

    [SerializeField] private float vibrationAmount = 0.1f;

    [Header("Movement Settings")] [SerializeField]
    private float smoothTime = 0.1f;

    [SerializeField] private float minXArea = -8f;
    [SerializeField] private float maxXArea = 8f;
    [SerializeField] private float minYArea = -10f;
    [SerializeField] private float maxYArea = 5f;

    [Header("Launch Settings")] [SerializeField]
    private float launchForce = 20f;

    [SerializeField] private float torqueForce = 20f;
    [SerializeField] private float burstForceVariation = 0.2f;
    [SerializeField] private float currentSpeed = 20f;

    [SerializeField] private FishData fishData;

    private bool isCaught;
    private bool isLaunched;
    private bool isSliced;
    private float direction = 1f;
    private float defaultRotationZ;


    private Vector3 currentPosition;
    private Vector3 velocity;

    private Rigidbody2D fishRigidbody2D;

    private int currentSlices;
    private int numberOfSlice => fishData.RequiredSlices;

    private bool isBeingSliced;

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
        Initialize();
    }

    private void Initialize()
    {
        defaultRotationZ = transform.rotation.eulerAngles.z;
        fishRigidbody2D = GetComponent<Rigidbody2D>();

        //fishData.isCollected = false; // ne pas oublier de l'enlever
    }

    private void Update()
    {
        currentPosition = transform.position;

        LimitMovementArea();

        if (isLaunched)
        {
            CheckMouseSlice();
            CheckOutOfBoundsWithMargin();
            return;
        }

        if (isCaught)
            HandleMouseSwing();
        else
            HandleBasicMovement();
    }

    public void AttachToHook(Transform hook)
    {
        if (isLaunched) return;

        transform.SetParent(hook);
        isCaught = true;

        transform.localPosition = new Vector3(0, hook.childCount * yOffsetAttach, 0);

        fishRigidbody2D.isKinematic = true;
    }

    private void HandleMouseSwing()
    {
        float vibration = Mathf.Sin(Time.time * vibrationSpeed) * vibrationAmount;
        transform.eulerAngles = new Vector3(0, transform.eulerAngles.y, defaultRotationZ + vibration);
    }

    private void HandleBasicMovement()
    {
        Vector3 targetPosition = new Vector3(
            currentPosition.x + direction * currentSpeed * Time.deltaTime,
            currentPosition.y,
            0
        );

        currentPosition = Vector3.SmoothDamp(currentPosition, targetPosition, ref velocity, smoothTime);

        transform.eulerAngles = new Vector3(0f, direction == 1 ? 180f : 0f, 0f);
        transform.position = currentPosition;
    }

    private void LimitMovementArea()
    {
        if (currentPosition.x >= maxXArea)
            direction = -1f;
        else if (currentPosition.x <= minXArea)
            direction = 1f;

        if (isLaunched)
        {
            float clampedX = Mathf.Clamp(currentPosition.x, minXArea, maxXArea);
            float clampedY = Mathf.Clamp(currentPosition.y, minYArea, maxYArea);
            currentPosition = new Vector3(clampedX, clampedY, 0);
        }

        transform.position = currentPosition;
    }

    private void LaunchFish()
    {
        fishRigidbody2D.isKinematic = false;

        Vector2 randomForce = Random.insideUnitCircle + Vector2.up;
        float strength = launchForce + Random.Range(-burstForceVariation, burstForceVariation);

        fishRigidbody2D.AddForce(randomForce.normalized * strength, ForceMode2D.Impulse);
        fishRigidbody2D.AddTorque(Random.Range(-torqueForce, torqueForce) * 100);
        transform.SetParent(null);
        Debug.Log("random force:" + randomForce);
        Debug.Log("strength:" + strength);
        Debug.Log(fishRigidbody2D.isKinematic);
        Debug.Log("normalized:" + randomForce.normalized);
        Debug.Log("oui:" + randomForce.normalized * strength);
        Debug.Log("torque:" + Random.Range(-torqueForce, torqueForce) * 100);
    }

    private void CheckMouseSlice()
    {
        if (InputManager.instance.isSlicing)
        {
            Vector3 mousePosition = InputManager.instance.worldPosition;
            Collider2D hit = Physics2D.OverlapPoint(mousePosition);

            if (hit != null && hit.gameObject == gameObject)
            {
                if (isBeingSliced) return;
                RegisterSlice();
            }
            else
            {
                isBeingSliced = false;
            }
        }
    }


    private void RegisterSlice()
    {
        currentSlices++;

        //Debug.Log($"Poisson touché {currentSlices}/{numberOfSlice}");

        if (currentSlices >= numberOfSlice)
        {
            isSliced = true;
            DestroyFish();
        }

        isBeingSliced = true;
    }


    private void CheckOutOfBoundsWithMargin()
    {
        if (transform.position.y <= minYArea)
        {
            DestroyFish();
        }
    }

    private void DestroyFish()
    {
        GameManager.instance.RemoveFish(this);
        EventManager.instance.NotifySubscribers(EventManager.EventActions.SliceFish, this);
        Destroy(gameObject);
    }

    public void UpdateSubscriber(EventManager.EventActions eventActions, object data)
    {
        if (eventActions == EventManager.EventActions.LaunchFish && isCaught)
        {
            isLaunched = true;
            LaunchFish();
        }

        if (eventActions == EventManager.EventActions.SliceFish && isSliced)
        {
            GameManager.instance.AddMoney(fishData.FishValue);
            GameManager.instance.UnlockFish(fishData);
        }
    }
}