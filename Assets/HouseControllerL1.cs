using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HouseControllerL1 : MonoBehaviour
{
    public float moveSpeed = 5f;  // normal flying speed
    public float slowSpeed = 1.5f; // speed while the house is wobbling

    public KeyCode L; // left movement button
    public KeyCode R; // right movement button
    public KeyCode U; // up movement button
    public KeyCode D; // down movement button

    public bool canMove = true; // false while Russell is talking

    // Wobble = a bird hit the house body (same timer idea as immunity in Lab 6)
    public bool isWobbling = false;
    public float wobbleTime = 0f;
    public float wobbleDuration = 1.5f;

    // Storm (Scene 2 only): tick stormMode in the Inspector
    public bool stormMode = false;
    public float acceleration = 4f;       // small = heavy: the house speeds up and slows down slowly
    public float sinkSpeed = 0.8f;        // the house slowly sinks unless you hold Up
    public float stormWobbleDelay = 6f;   // the storm makes the house wobble every few seconds
    private float stormTime = 0f;

    private Rigidbody2D rb;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        rb.gravityScale = 0f; // the house floats, so no gravity
    }

    void Update()
    {
        float speed = moveSpeed;

        if (isWobbling == true)
        {
            speed = slowSpeed; // very slow movement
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

        // Hard controls: while wobbling the keys work the opposite way
        if (isWobbling == true)
        {
            moveX = -moveX;
            moveY = -moveY;
        }

        // remember the key direction for the animations (before the storm changes it)
        float animX = moveX;
        float animY = moveY;

        if (stormMode == true)
        {
            if (canMove == true)
            {
                moveY = moveY - sinkSpeed; // heavy house sinks

                // storm wobble every few seconds (timer like Lab 6)
                stormTime = stormTime + Time.deltaTime;
                if (stormTime >= stormWobbleDelay)
                {
                    stormTime = 0f;
                    StartWobble();
                }
            }

            // Heavy: move the speed slowly towards the wanted speed (MoveTowards from Lab 5)
            float newX = Mathf.MoveTowards(rb.velocity.x, moveX, acceleration * Time.deltaTime);
            float newY = Mathf.MoveTowards(rb.velocity.y, moveY, acceleration * Time.deltaTime);
            rb.velocity = new Vector2(newX, newY);
        }
        else
        {
            rb.velocity = new Vector2(moveX, moveY);
        }

        // The Animator switches HI / HR / HL / HU / HD when these go past 0.5 or -0.5
        anim.SetFloat("MoveX", animX);
        anim.SetFloat("MoveY", animY);
    }

    // Called by a bird when it hits the house body
    public void StartWobble()
    {
        isWobbling = true;
        wobbleTime = 0f;
        anim.SetBool("Wobble", true);
    }
}
