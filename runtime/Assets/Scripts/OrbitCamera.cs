using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    private Vector3 target;

    private float distance;
    private float initialDistance;
    private float minDistance;
    private float maxDistance;

    private float yaw = 145f;
    private float pitch = 15f;

    public void Initialize(Bounds bounds)
    {
        target = bounds.center;

        float size = Mathf.Max(bounds.size.magnitude, 0.1f);

        initialDistance = size * 1.5f;
        distance = initialDistance;

        minDistance = size * 0.15f;
        maxDistance = size * 5f;

        UpdateCamera();

        Debug.Log("ORBIT_CAMERA_READY");
    }

    private void LateUpdate()
    {
        if (Input.GetMouseButton(0))
        {
            yaw += Input.GetAxis("Mouse X") * 4f;
            pitch -= Input.GetAxis("Mouse Y") * 4f;

            pitch = Mathf.Clamp(pitch, -80f, 80f);
        }

        float scroll = Input.GetAxis("Mouse ScrollWheel");

        distance *= Mathf.Exp(-scroll * 2f);

        distance = Mathf.Clamp(
            distance, minDistance, maxDistance);

        if (Input.GetKeyDown(KeyCode.R))
        {
            yaw = 145f;
            pitch = 15f;
            distance = initialDistance;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
            Application.Quit(0);

        UpdateCamera();
    }

    private void UpdateCamera()
    {
        Quaternion rotation =
            Quaternion.Euler(pitch, yaw, 0f);

        transform.position =
            target + rotation *
            new Vector3(0f, 0f, -distance);

        transform.LookAt(target);
    }
}
