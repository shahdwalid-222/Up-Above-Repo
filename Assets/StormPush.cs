using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StormPush : EnemyController4
{
    public Transform player; // Reference to Carl's Transform (assign Carl in the Inspector)
    public float pushForce = 3f; // Push strength (keep below Carl's speed of 7 so he can still move)

    [Header("Storm Offset & Limits")]
    public float followOffset = 1.8f; // Distance behind Carl so the storm stays a step behind instead of on top
    public Transform leftWall;          // Assign left wall (e.g., Wall or Wall (2))
    public Transform rightWall;         // Assign right wall (e.g., Wall or Wall (2))

    void FixedUpdate()
    {
        if (player == null) return;

        // Place target a step behind Carl based on which side the storm is on
        float sideSign = (transform.position.x <= player.position.x) ? 1f : -1f;
        float targetX = player.position.x - (sideSign * followOffset);

        if (leftWall != null && rightWall != null)
        {
            float minX = Mathf.Min(leftWall.position.x, rightWall.position.x);
            float maxX = Mathf.Max(leftWall.position.x, rightWall.position.x);
            targetX = Mathf.Clamp(targetX, minX, maxX);
        }

        // Keep Y strictly constant so the storm never moves vertically even if Carl jumps
        Vector3 targetPos = new Vector3(targetX, transform.position.y, transform.position.z);
        Vector3 nextPos = Vector3.MoveTowards(transform.position, targetPos, maxSpeed * Time.deltaTime);

        if (leftWall != null && rightWall != null)
        {
            float minX = Mathf.Min(leftWall.position.x, rightWall.position.x);
            float maxX = Mathf.Max(leftWall.position.x, rightWall.position.x);
            nextPos.x = Mathf.Clamp(nextPos.x, minX, maxX);
        }

        nextPos.y = transform.position.y;
        transform.position = nextPos;

        if (sr != null)
        {
            if (nextPos.x > transform.position.x + 0.001f)
            {
                sr.flipX = false;
            }
            else if (nextPos.x < transform.position.x - 0.001f)
            {
                sr.flipX = true;
            }
        }
    }

    // Pushes Carl even when idle, and pushes opposite to his input when moving (no damage)
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            float moveInput = Input.GetAxisRaw("Horizontal");
            float pushDirX;

            if (moveInput != 0f)
            {
                // Push opposite to the movement direction Carl is pressing
                pushDirX = -Mathf.Sign(moveInput);
            }
            else
            {
                // If Carl is standing still, push him away from the storm center horizontally
                pushDirX = (other.transform.position.x >= transform.position.x) ? 1f : -1f;
            }

            other.transform.position += new Vector3(pushDirX * pushForce * Time.fixedDeltaTime, 0f, 0f);
        }
        else if (other.tag == "Wall")
        {
            Flip();
        }
    }
}