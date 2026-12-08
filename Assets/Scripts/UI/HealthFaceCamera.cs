using UnityEngine;

public class HealthFaceCamera : MonoBehaviour
{
    private Camera mainCamera;
    void Start()
    {
        // Get the main camera in the scene
        mainCamera = Camera.main;
    }

    void Update()
    {
        // Make the health bar face the camera
        transform.LookAt(mainCamera.transform);
    }
}
