using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour, ISubscribers
{
    public static InputManager instance;

    public Vector3 worldPosition { get; set; }

    public bool isSlicing;
    
    public bool isPausing;

    [SerializeField] private Camera mainCamera;

    [SerializeField] private GameObject fishRod;

    private bool hasLaunched;
    
    public bool firstGame;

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
        if (context.started && !firstGame)
        {
            fishRod.SetActive(true);
            firstGame = true;
        }
    }

    public void SliceFish(InputAction.CallbackContext context)
    {
        if (hasLaunched)
        {
            isSlicing = context.performed;
        }
    }

    public void MousePosition(InputAction.CallbackContext context)
    {
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(context.ReadValue<Vector2>());
        mousePosition.z = 0f;

        worldPosition = mousePosition;
    }

    public void PauseGame(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isPausing = !isPausing;
            GameManager.instance.PauseGame(isPausing);
        }
    }

    public void UpdateSubscriber(EventManager.EventActions eventActions, object data)
    {
        if (eventActions == EventManager.EventActions.LaunchFish)
        {
            hasLaunched = true;
        }
        if (eventActions == EventManager.EventActions.EndSlice)
        {
            hasLaunched = false;
            isSlicing = false;
        }
    }
}