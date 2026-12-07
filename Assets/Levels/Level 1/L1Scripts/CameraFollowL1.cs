using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Lab 4 CameraFollow, plus offsetX so the house stays on the LEFT of the screen
public class CameraFollowL1 : MonoBehaviour
{
    public Transform Target;
    public float Cameraspeed = 3f;
    public float minX, maxX;
    public float minY, maxY;

    public float offsetX = 7f;           // camera looks this far in front of the house
    public bool centerOnTarget = false;  // true while Russell is talking

    // Update (every frame) instead of FixedUpdate, so the camera moves smoothly with the house
    // (the house Rigidbody2D has Interpolate turned on in the Inspector)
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
