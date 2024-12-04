using UnityEngine;

public class Fish : MonoBehaviour
{
    [SerializeField] private float swingSpeed = 50f;
    [SerializeField] private float maxSwingAmount = 100f;
    [SerializeField] private float yOffsetAttach = -0.5f;

    private bool isCaught;

    private float defaultRotationZ;

    private Vector3 previousMousePosition;

    private void Start()
    {
        defaultRotationZ = transform.rotation.eulerAngles.z;
        previousMousePosition = InputManager.instance.worldPosition;
    }

    private void Update()
    {
        if (isCaught)
        {
            ReactToMouseMovement();
        }
    }

    public void AttachToHook(Transform hook)
    {
        transform.SetParent(hook);
        isCaught = true;
        transform.localPosition = new Vector3(0, yOffsetAttach, 0);
    }

    private void ReactToMouseMovement()
    {
        Vector3 currentMousePosition = InputManager.instance.worldPosition;
        float mouseSpeedX = currentMousePosition.x - previousMousePosition.x;
        previousMousePosition = currentMousePosition;

        float swingAngle = Mathf.Clamp(mouseSpeedX * swingSpeed, -maxSwingAmount, maxSwingAmount);

        transform.localEulerAngles = new Vector3(0, 0, defaultRotationZ - swingAngle);
    }
}