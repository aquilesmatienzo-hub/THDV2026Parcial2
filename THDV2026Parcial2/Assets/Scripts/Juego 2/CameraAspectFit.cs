
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraAspectFit : MonoBehaviour
{
    [SerializeField] private float referenceAspect = 16f / 9f;

    private Camera cam;
    private float originalSize;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        originalSize = cam.orthographicSize;
    }

    private void LateUpdate()
    {
        float currentAspect = (float)Screen.width / Screen.height;

        if (currentAspect < referenceAspect)
        {
            cam.orthographicSize =
                originalSize * referenceAspect / currentAspect;
        }
        else
        {
            cam.orthographicSize = originalSize;
        }
    }
}
