using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;

    [SerializeField] private Transform hookTransform;

    private void Update()
    {
        CameraFollowHookMovement();
    }

    private void CameraFollowHookMovement()
    {
        mainCamera.transform.position = new Vector3(mainCamera.transform.position.x, hookTransform.position.y,
            mainCamera.transform.position.z);
    }
}