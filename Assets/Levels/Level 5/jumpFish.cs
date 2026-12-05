using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class jumpFish : EnemyControl
{
    public float jumpForce = 12f;     
    public float waitTime = 2f;       
    public float startDelay = 0f;     
    public float respawnTime = 3f; 

    private Rigidbody2D rb;
    private SpriteRenderer fishSprite;
    private Collider2D[] cols;
    private float startY;             
    private float gravity;
    private float timer;
    private bool waiting = true;
    private bool hidden = false;

    // Start is called before the first frame update
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        fishSprite = GetComponent<SpriteRenderer>();
        cols = GetComponents<Collider2D>();
        startY = transform.position.y;
        gravity = rb.gravityScale;    
        timer = -startDelay;
        rb.gravityScale = 0f;
        rb.velocity = Vector2.zero;
    }
 
    public void Hit()
    {
        if (hidden) return;

        hidden = true;
        timer = 0f;
        waiting = true;

        fishSprite.enabled = false;
        foreach (Collider2D c in cols) c.enabled = false;

        rb.velocity = Vector2.zero;
        rb.gravityScale = 0f;
        transform.position = new Vector3(transform.position.x, startY, transform.position.z);
        transform.rotation = Quaternion.identity;
    }

    // Update is called once per frame
    void Update()
    {
        if (hidden)
        {
            timer += Time.deltaTime;
            if (timer >= respawnTime)
            {
                hidden = false;
                fishSprite.enabled = true;
                foreach (Collider2D c in cols) c.enabled = true;
                timer = 0f;
                waiting = true;
            }
            return;
        }

        if (waiting)
        {
            timer += Time.deltaTime;
            if (timer >= waitTime)
            {
                waiting = false;
                rb.gravityScale = gravity;
                rb.velocity = new Vector2(0f, jumpForce);
            }
        }
        else if (transform.position.y <= startY && rb.velocity.y < 0f)
        {
            // landed back in the water: stop and wait for the next jump
            transform.position = new Vector3(transform.position.x, startY, transform.position.z);
            rb.velocity = Vector2.zero;
            rb.gravityScale = 0f;
            timer = 0f;
            waiting = true;
        }

        // point the fish along its movement (nose up while rising, down while falling)
        if (!waiting)
        {
            float angle = Mathf.Atan2(rb.velocity.y, 1f) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
        else
        {
            transform.rotation = Quaternion.identity;
        }
    }
    
}
