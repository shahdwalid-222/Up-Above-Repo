using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdL1 : MonoBehaviour
{
    public float maxSpeed = 4f;
    public int damage = 1;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;

    public float attackTime = 0.8f;
    private bool isAttacking = false;
    private Rigidbody2D houseRB;

    private float timer = 0f;
    public float lifeTime = 12f;

    private bool hasHit = false;

    public float maxUpDownSpeed = 2f;
    public float changeDirectionTime = 1f;
    private float upDownSpeed = 0f;
    private float directionTimer = 0f;

    public float skyTop = 4.5f;
    public float skyBottom = -4.8f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        sr.flipX = true;
        anim = GetComponent<Animator>();
        houseRB = FindObjectOfType<HouseControllerL1>().GetComponent<Rigidbody2D>();
        upDownSpeed = Random.Range(-maxUpDownSpeed, maxUpDownSpeed);
    }

    void Update()
    {
        if (isAttacking == true)
        {
            rb.velocity = houseRB.velocity;
        }
        else
        {
            directionTimer = directionTimer + Time.deltaTime;
            if (directionTimer >= changeDirectionTime)
            {
                directionTimer = 0f;
                upDownSpeed = Random.Range(-maxUpDownSpeed, maxUpDownSpeed);
            }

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

    void Attack()
    {
        isAttacking = true;
        anim.SetBool("Attack", true);
        Object.Destroy(gameObject, attackTime);
    }
}
