using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KevinEscape : MonoBehaviour
{
    public Transform player;          // Carl
    public Transform[] points;        // branch points, bottom to top
    public float moveSpeed = 5f;
    public float jumpHeight = 1f;
    public float escapeDistance = 2f; // vertical distance that scares Kevin

    private Animator anim;
    private SpriteRenderer sr;
    private int nextPoint = 0;
    private bool jumping = false;
    private bool goingUp = false;
    private Vector3 peak, landing;

    void Start()
    {
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        if (!jumping)
        {
            if (nextPoint < points.Length &&
                    player.position.y > transform.position.y - escapeDistance)
            {
                landing = points[nextPoint].position;
                landing.z = 0f;
                peak = landing + new Vector3(0f, jumpHeight, 0f);
                nextPoint++;
                
                Debug.Log("Kevin jumping to point " + nextPoint + " at " + landing);

                jumping = true;
                goingUp = true;
                sr.flipX = landing.x > transform.position.x;
            }
        }
        else
        {
            Vector3 goal = goingUp ? peak : landing;
            transform.position = Vector3.MoveTowards(transform.position, goal, moveSpeed * Time.deltaTime);

            if (transform.position == goal)
            {
                if (goingUp) goingUp = false;
                else
                {
                    jumping = false;
                    Debug.Log("Kevin landed at " + transform.position);
                }            
                }
        }

        anim.SetBool("Grounded", !jumping);
        anim.SetFloat("Height", goingUp ? 1f : -1f);
    }
}