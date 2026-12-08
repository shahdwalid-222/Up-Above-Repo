using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollowLvL6 : MonoBehaviour
{

    public Transform House,Aircraft;
    public float CameraSpeed;
    public bool followAircraft = false;
    public float minX,maxX,minY,maxY;
    public float normalSize = 5,combatSize = 7,zoomSpeed = 2;
    private Camera cam;


    // Start is called before the first frame update
    void Start()
    {
        cam = GetComponent<Camera>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void LateUpdate(){
        if (House == null)
            return;

        Vector2 targetPosition = House.position;
        float targetSize = normalSize;

        if(followAircraft && Aircraft != null){
            targetPosition =(House.position + Aircraft.position) / 2;
            targetSize = combatSize;}

            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize,targetSize,zoomSpeed * Time.deltaTime);

            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;
            
            
            float ClampY = Mathf.Clamp(targetPosition.y,minY + halfHeight, maxY - halfHeight);
            float ClampX = Mathf.Clamp(targetPosition.x,minX + halfWidth, maxX - halfWidth);
    
            Vector3 Target = new Vector3(ClampX,ClampY,-10f);
    
            transform.position = Vector3.Lerp(transform.position,Target,CameraSpeed * Time.deltaTime);
        }

}
