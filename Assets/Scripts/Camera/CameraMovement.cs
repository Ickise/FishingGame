using UnityEngine;

public class CameraMovement : MonoBehaviour, ISubscribers
{
    [Header("References")] [SerializeField]
    private Camera mainCamera;

    [SerializeField] private Transform hookTransform;

    [Header("Settings")] [SerializeField] private float yPositionOffset = 3f;
    [SerializeField] private float newSize = 10f;
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeMagnitude = 1f;
    [SerializeField] private float smoothTime = 0.1f;

    private Vector3 initialPosition;

    private Vector3 velocity;
    private float originalSize;

    private bool isFollowingHook = true;
    private bool isFollowingHookWithOffset;
    private bool isShaking;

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
        initialPosition = transform.position;
        originalSize = mainCamera.orthographicSize;
    }

    private void Update()
    {
        /* if (isShaking)
         {
             CameraShake();
         }*/
        if (isFollowingHook)
        {
            FollowHook();
        }
        else
        {
            AdjustCameraPosition(newSize);
        }
    }

    private void FollowHook()
    {
        Vector3 targetTransform = new Vector3(mainCamera.transform.position.x, isFollowingHookWithOffset
            ? hookTransform.position.y + yPositionOffset
            : hookTransform.position.y - yPositionOffset, mainCamera.transform.position.z);

        mainCamera.transform.position =
            Vector3.SmoothDamp(mainCamera.transform.position, targetTransform, ref velocity, smoothTime);
    }

    private void AdjustCameraPosition(float newSize)
    {
        mainCamera.orthographicSize = Mathf.Lerp(mainCamera.orthographicSize, newSize, Time.deltaTime * 2f);
        mainCamera.transform.position =
            Vector3.Lerp(mainCamera.transform.position, initialPosition, Time.deltaTime * 2f);
    }

    private void CameraShake()
    {
        float offsetX = Random.Range(-shakeMagnitude, shakeMagnitude);
        float offsetY = Random.Range(-shakeMagnitude, shakeMagnitude);

        mainCamera.transform.position = new Vector3(
            initialPosition.x + offsetX,
            0 + offsetY,
            initialPosition.z
        );

        shakeDuration -= Time.deltaTime;

        if (shakeDuration <= 0f)
        {
            isShaking = false;
            mainCamera.transform.position = initialPosition;
        }
    }

    private void TriggerCameraShake()
    {
        isShaking = true;
    }

    public void UpdateSubscriber(EventManager.EventActions eventActions, object data)
    {
        if (eventActions == EventManager.EventActions.CaughtFish)
        {
            isFollowingHookWithOffset = true;
        }

        if (eventActions == EventManager.EventActions.LaunchFish)
        {
            isFollowingHook = false;
            TriggerCameraShake();
        }

        if (eventActions == EventManager.EventActions.EndSlice)
        {
            ResetCameraPositionAndSize();
        }
    }

    private void ResetCameraPositionAndSize()
    {
        mainCamera.transform.position = initialPosition;

        mainCamera.orthographicSize = originalSize;
        isFollowingHook = true;
        isFollowingHookWithOffset = false;
        isShaking = false;
        shakeDuration = 0.2f;
    }
}