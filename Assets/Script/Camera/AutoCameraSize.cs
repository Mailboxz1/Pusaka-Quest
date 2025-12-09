using UnityEngine;

public class AutoCameraSize : MonoBehaviour
{
    public float referenceHeight = 1080f; // resolusi kerja kamu
    public float referenceOrthographicSize = 5f; // orthographic size saat edit

    void Start()
    {
        float currentAspect = (float)Screen.height / Screen.width;
        float referenceAspect = referenceHeight / 1920f; // 1920x1080 base

        Camera cam = GetComponent<Camera>();
        cam.orthographicSize = referenceOrthographicSize * (referenceAspect / currentAspect);
    }
}
