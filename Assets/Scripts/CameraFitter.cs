using UnityEngine;

public class CameraFitter : MonoBehaviour
{
    public Transform environmentRoot; // parent of all environment objects
    public float padding = 1.1f;      // extra space around edges

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        cam.orthographic = true;
        FitCamera();
    }

    void FitCamera()
    {
        // Calculate bounds of environment
        Bounds bounds = new Bounds(environmentRoot.position, Vector3.zero);
        foreach (Renderer r in environmentRoot.GetComponentsInChildren<Renderer>())
        {
            bounds.Encapsulate(r.bounds);
        }

        // Move camera to look at center
        Vector3 camPos = bounds.center;
        camPos.y = transform.position.y; // keep height
        transform.position = camPos;

        // Aspect ratio (width / height)
        float aspect = (float)Screen.width / Screen.height;

        // Required size to fit both width and height
        float sizeY = bounds.size.z / 2f;
        float sizeX = (bounds.size.x / 2f) / aspect;

        cam.orthographicSize = Mathf.Max(sizeX, sizeY) * padding;
    }
}
