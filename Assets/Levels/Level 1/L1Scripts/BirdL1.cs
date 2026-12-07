using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Like the enemies from Lab 6: flies left on its own and hurts the house
public class BirdL1 : MonoBehaviour
{
    public float maxSpeed = 4f; // how fast the bird flies to the left
    public int damage = 1;      // balloons popped by one bird

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;

    public float attackTime = 0.8f;  // how long the attack animation plays before the bird disappears
    private bool isAttacking = false;
    private Rigidbody2D houseRB;     // so the bird moves with the house while attacking

    // Destroy the bird after a few seconds so it doesn't fly forever (Lab 9 bullet)
    private float timer = 0f;
    public float lifeTime = 12f;

    private bool hasHit = false; // so one bird only hits once

    // Random up/down movement, so the birds don't all fly in straight lines
    public float maxUpDownSpeed = 2f;       // fastest the bird moves up or down
    public float changeDirectionTime = 1f;  // pick a new up/down speed every second
    private float upDownSpeed = 0f;
    private float directionTimer = 0f;

    // The bird turns around before it leaves the sky
    public float skyTop = 4.5f;
    public float skyBottom = -4.8f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        sr.flipX = true; // the sprite looks right, so flip it to look left
        anim = GetComponent<Animator>();
        houseRB = FindObjectOfType<HouseControllerL1>().GetComponent<Rigidbody2D>();
        upDownSpeed = Random.Range(-maxUpDownSpeed, maxUpDownSpeed); // random start direction
    }

    void Update()
    {
        if (isAttacking == true)
        {
            rb.velocity = houseRB.velocity; // stay on the house while attacking
        }
        else
        {
            // Every second, choose a new random up/down speed
            directionTimer = directionTimer + Time.deltaTime;
            if (directionTimer >= changeDirectionTime)
            {
                directionTimer = 0f;
                upDownSpeed = Random.Range(-maxUpDownSpeed, maxUpDownSpeed);
            }

            // Too high: go down. Too low: go up.
            if (transform.position.y > skyTop && upDownSpeed > 0f)
            {
                upDownSpeed = -upDownSpeed;
            }
            if (transform.position.y < skyBottom && upDownSpeed < 0f)
            {
                upDownSpeed = -upDownSpeed;
            }

            rb.velocity = new Vector2(-maxSpeed, upDownSpeed);
        }

        timer = timer + Time.deltaTime;
        if (timer >= lifeTime)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Birds don't hurt the house while Russell is talking
        if (hasHit == false && FindObjectOfType<HouseControllerL1>().canMove == true)
        {
            if (other.tag == "HouseBalloons")
            {
                hasHit = true;
                FindObjectOfType<BalloonStatsL1>().LoseBalloon(damage);
                Attack();
            }
            else if (other.tag == "Player")
            {
                hasHit = true;
                FindObjectOfType<HouseControllerL1>().StartWobble();
                Attack();
            }
        }
    }

    // Play the attack animation, then remove the bird (like BrickBreak in Lab 5)
    void Attack()
    {
        isAttacking = true;
        anim.SetBool("Attack", true);
        Object.Destroy(gameObject, attackTime);
    }
}
