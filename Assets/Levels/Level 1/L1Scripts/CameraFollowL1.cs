using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollowL1 : MonoBehaviour
{
    public Transform Target;
    public float Cameraspeed = 3f;
    public float minX, maxX;
    public float minY, maxY;

    public float offsetX = 7f;
    public bool centerOnTarget = false;

    void Update()
    {
        if (Target != null)
        {
            float targetX = Target.position.x + offsetX;
            if (centerOnTarget == true)
            {
                targetX = Target.position.x;
            }

            Vector2 newCamPosition = Vector2.Lerp(transform.position, new Vector2(targetX, Target.position.y), Time.deltaTime * Cameraspeed);
            float ClampX = Mathf.Clamp(newCamPosition.x, minX, maxX);
            float ClampY = Mathf.Clamp(newCamPosition.y, minY, maxY);
            transform.position = new Vector3(ClampX, ClampY, -10f);
        }
    }
}
