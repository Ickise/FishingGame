using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour, ISubscribers
{
    public static InputManager instance;

    public Vector3 worldPosition { get; set; }

    public bool isSlicing;

    [SerializeField] private Camera mainCamera;

    [SerializeField] private UnityEvent onStart;
    [SerializeField] private UnityEvent onLaunch;

    private bool hasLaunched;

    private void Awake()
    {
        PreInitialize();
    }

    private void PreInitialize()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(instance.gameObject);
        }
    }

    private void OnEnable()
    {
        EventManager.instance.Attach(this);
    }

    private void OnDisable()
    {
        EventManager.instance.Detach(this);
    }

    public void LaunchFishingRod(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            onStart.Invoke();
        }
    }

    public void SliceFish(InputAction.CallbackContext context)
    {
        if (context.performed && hasLaunched)
        {
            isSlicing = context.performed;
            Debug.Log("yes");
        }
    }

    public void MousePosition(InputAction.CallbackContext context)
    {
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(context.ReadValue<Vector2>());
        mousePosition.z = 0f;

        worldPosition = mousePosition;
    }

    public void UpdateSubscriber(EventManager.EventActions eventActions, object data)
    {
        if (eventActions == EventManager.EventActions.LaunchFish)
        {
            onStart = new UnityEvent();
            hasLaunched = true;
        }
    }
}