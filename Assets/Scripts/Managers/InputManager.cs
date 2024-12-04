using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager instance;

    public Vector3 worldPosition { get; set; }

    [SerializeField] private Camera mainCamera;

    [SerializeField] private UnityEvent onClick;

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

    public void LaunchFishingRod(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            onClick.Invoke();
        }
    }

    public void MousePosition(InputAction.CallbackContext context)
    {
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(context.ReadValue<Vector2>());
        mousePosition.z = 0f;

        worldPosition = mousePosition;
    }
}