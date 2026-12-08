using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StormPush : EnemyController4
{
    public Transform player;
    public float pushForce = 3f;

    [Header("Storm Offset & Limits")]
    public float followOffset = 1.8f;
    public Transform leftWall;
    public Transform rightWall;

    void FixedUpdate()
    {
        if (player == null) return;

        float sideSign = (transform.position.x <= player.position.x) ? 1f : -1f;
        float targetX = player.position.x - (sideSign * followOffset);

        if (leftWall != null && rightWall != null)
        {
            float minX = Mathf.Min(leftWall.position.x, rightWall.position.x);
            float maxX = Mathf.Max(leftWall.position.x, rightWall.position.x);
            targetX = Mathf.Clamp(targetX, minX, maxX);
        }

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

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            float moveInput = Input.GetAxisRaw("Horizontal");
            float pushDirX;

            if (moveInput != 0f)
            {
                pushDirX = -Mathf.Sign(moveInput);
            }
            else
            {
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