using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow6 : MonoBehaviour
{

    public Transform House,Aircraft;
    public float CameraSpeed;

    public float minX,maxX,minY,maxY;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void LateUpdate(){
        if(House != null && Aircraft != null){
           float ClampY =  Mathf.Clamp((House.position.y + Aircraft.position.y) / 2,minY, maxY);
           float ClampX =  Mathf.Clamp((House.position.x + Aircraft.position.x) / 2,minX, maxX);
           
           Vector3 Target = new Vector3(ClampX,ClampY,-10f);
                                         
        transform.position = Vector3.Lerp(transform.position,Target,CameraSpeed * Time.deltaTime);
        }
}
}
