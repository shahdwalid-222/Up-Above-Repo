using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HouseControllerL1 : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float slowSpeed = 1.5f;

    public KeyCode L;
    public KeyCode R;
    public KeyCode U;
    public KeyCode D;

    public bool canMove = true;

    public bool isWobbling = false;
    public float wobbleTime = 0f;
    public float wobbleDuration = 1.5f;

    public bool stormMode = false;
    public float acceleration = 4f;
    public float sinkSpeed = 0.8f;
    public float stormWobbleDelay = 6f;
    private float stormTime = 0f;

    private Rigidbody2D rb;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        rb.gravityScale = 0f;
    }

    void Update()
    {
        float speed = moveSpeed;

        if (isWobbling == true)
        {
            speed = slowSpeed;
            wobbleTime = wobbleTime + Time.deltaTime;
            if (wobbleTime >= wobbleDuration)
            {
                isWobbling = false;
                wobbleTime = 0f;
                anim.SetBool("Wobble", false);
            }
        }

        float moveX = 0f;
        float moveY = 0f;

        if (canMove == true)
        {
            if (Input.GetKey(L))
            {
                moveX = -speed;
            }
            if (Input.GetKey(R))
            {
                moveX = speed;
            }
            if (Input.GetKey(U))
            {
                moveY = speed;
            }
            if (Input.GetKey(D))
            {
                moveY = -speed;
            }
        }

        if (isWobbling == true)
        {
            moveX = -moveX;
            moveY = -moveY;
        }

        float animX = moveX;
        float animY = moveY;

        if (stormMode == true)
        {
            if (canMove == true)
            {
                moveY = moveY - sinkSpeed;

                stormTime = stormTime + Time.deltaTime;
                if (stormTime >= stormWobbleDelay)
                {
                    stormTime = 0f;
                    StartWobble();
                }
            }

            float newX = Mathf.MoveTowards(rb.velocity.x, moveX, acceleration * Time.deltaTime);
            float newY = Mathf.MoveTowards(rb.velocity.y, moveY, acceleration * Time.deltaTime);
            rb.velocity = new Vector2(newX, newY);
        }
        else
        {
            rb.velocity = new Vector2(moveX, moveY);
        }

        anim.SetFloat("MoveX", animX);
        anim.SetFloat("MoveY", animY);
    }

    public void StartWobble()
    {
        isWobbling = true;
        wobbleTime = 0f;
        anim.SetBool("Wobble", true);
    }
}
