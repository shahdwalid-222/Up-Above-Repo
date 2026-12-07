using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingSandSlow : MonoBehaviour
{
    public float slowAmount;

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            float moveInput = Input.GetAxisRaw("Horizontal");

            // Only slow Carl while he is actively trying to move horizontally
            if (moveInput != 0f)
            {
                float counterDirX = -Mathf.Sign(moveInput);
                other.transform.position += new Vector3(counterDirX * slowAmount * Time.fixedDeltaTime, 0f, 0f);
            }
        }
    }
}