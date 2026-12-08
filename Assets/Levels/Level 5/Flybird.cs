using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flybird : EnemyControl
{
    public float waveHeight = 1f;   
    public float waveSpeed = 2f; 
    private Rigidbody2D rb;
    // Start is called before the first frame update
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        rb.gravityScale = 0f;  
    }
    void FixedUpdate()
    {
        
        float dirX = sr.flipX ? -1f : 1f;

        
        float velY = Mathf.Cos(Time.time * waveSpeed) * waveHeight * waveSpeed;

        rb.velocity = new Vector2(dirX * maxSpeed, velY);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
