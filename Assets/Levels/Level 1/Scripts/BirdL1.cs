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

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        sr.flipX = true; // the sprite looks right, so flip it to look left
        anim = GetComponent<Animator>();
        houseRB = FindObjectOfType<HouseControllerL1>().GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (isAttacking == true)
        {
            rb.velocity = houseRB.velocity; // stay on the house while attacking
        }
        else
        {
            rb.velocity = new Vector2(-maxSpeed, 0f);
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
