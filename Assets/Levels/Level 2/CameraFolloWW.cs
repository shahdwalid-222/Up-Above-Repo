using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFolloWW : MonoBehaviour
{
      public Transform Player;
        public float Cameraspeed;
        public float minX,maxX; 
        public float minY,maxY;

    // Start is called before the first frame update
    void Start()
    {
       
        
    }

   
    void Update()
    {
        
    }
    
     void FixedUpdate()
    {
        if(Player!=null)
        {
            Vector2 newCamPosition= Vector2.Lerp(transform.position,Player.position,Time.deltaTime*Cameraspeed);
            float ClampX=Mathf.Clamp(newCamPosition.x,minX,maxX);
            float ClampY=Mathf.Clamp(newCamPosition.y,minY,maxY);
            transform.position=new Vector3(ClampX,ClampY,-10f);
        }
    }
}
