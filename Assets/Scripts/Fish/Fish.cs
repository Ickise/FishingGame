using UnityEngine;

public class Fish : MonoBehaviour
{
    [SerializeField] private float swingSpeed = 50f;
    [SerializeField] private float maxSwingAmount = 100f;
    [SerializeField] private float yOffsetAttach = -0.1f;
    [SerializeField] private float smoothTime = 0.1f;
    [SerializeField] private float minXArea = -8f;
    [SerializeField] private float maxXArea = 8f;

   // [SerializeField] private FishData fishData;
        
    private bool isCaught;
    private bool isMaxXArea;

    private float defaultRotationZ;
    private float currentSpeed = 50f;
    private float direction = 1f;

    private Vector3 previousMousePosition;
    private Vector3 currentPosition;
    private Vector3 velocity;

    private void Start()
    {
        defaultRotationZ = transform.rotation.eulerAngles.z;
        previousMousePosition = InputManager.instance.worldPosition;
    }

    private void Update()
    {
        currentPosition = transform.position;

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
        transform.SetParent(hook);
        isCaught = true;
        transform.localPosition = new Vector3(0, hook.childCount * yOffsetAttach, 0);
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

        if (currentPosition.x >= maxXArea)
        {
            direction = -1f;
        }
        else if (currentPosition.x <= minXArea)
        {
            direction = 1f;
        }

        transform.position = currentPosition;
    }
}