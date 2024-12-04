using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;

    [SerializeField] private Transform hookTransform;

    [SerializeField] private float yPositionOffset = 3f;

    private void Update()
    {
        CameraFollowHookMovement();
    }

    private void CameraFollowHookMovement()
    {
        mainCamera.transform.position = new Vector3(mainCamera.transform.position.x,
            hookTransform.position.y - yPositionOffset,
            mainCamera.transform.position.z);
    }
}