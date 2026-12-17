using UnityEngine;

public class CameraZoomController : MonoBehaviour
{
    public float zoomSpeed = 2f;
    public float smoothTime = .15f;
    public float minZoom = 2f;
    public float maxZoom = 10f;

    private Camera cam;
    private float targetZoom;
    private float vel = 0f;

    void Start()
    {
        cam = GetComponent<Camera>();
        targetZoom = cam.orthographicSize;
    }

    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if(scroll != 0)
        {
            targetZoom -= scroll * zoomSpeed;
            targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
        }

        cam.orthographicSize = Mathf.SmoothDamp(cam.orthographicSize, targetZoom, ref vel, smoothTime);
    }
}
