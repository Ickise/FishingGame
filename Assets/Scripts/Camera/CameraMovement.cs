using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;

    private float time;

    private void Update()
    {
        time += Time.deltaTime * 0.5f;
        mainCamera.transform.position = new Vector3(mainCamera.transform.position.x,    mainCamera.transform.position.y - time, mainCamera.transform.position.z);
    }
}
