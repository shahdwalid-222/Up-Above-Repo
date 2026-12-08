using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraZoomL1 : MonoBehaviour
{
    public Camera Cam;
    public float TargetZoom = 5f;
    public float ZoomSpeed = 3f;

    void Update()
    {
        Cam.orthographicSize = Mathf.Lerp(Cam.orthographicSize, TargetZoom, Time.deltaTime * ZoomSpeed);
    }
}
