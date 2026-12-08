using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackGround : MonoBehaviour
{


    public Transform cam;

    public float parallaxX, parallaxY;

    private Vector3 startPosition;
    private Vector3 cameraStartPosition;
    
    // Start is called before the first frame update
    void Start()
    {
        startPosition = transform.localPosition;

        cameraStartPosition = cam.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void LateUpdate()
    {
        Vector3 distance = cam.position - cameraStartPosition;

        transform.localPosition = new Vector3(Mathf.Clamp(startPosition.x - distance.x * parallaxX, -5f, 5f),
                                            Mathf.Clamp(startPosition.y - distance.y * parallaxY, -0.5f, 0.5f),startPosition.z);
    }
}