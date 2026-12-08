using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpiderEnemy : EnemyController
{
    public float moveDistance = 3f; // How far down and up the spider travels
    public float speed = 3f;        // Speed of the up-and-down movement
    private Vector3 startPos;
    private bool isActivated = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        // Record the initial position where the spider hangs in its web
        startPos = transform.position; 
    }

    void Update()
    {
        if (isActivated)
        {
            // Mathf.PingPong creates a smooth looping back-and-forth / up-and-down motion
            float yOffset = Mathf.PingPong(Time.time * speed, moveDistance);
            transform.position = new Vector3(startPos.x, startPos.y - yOffset, startPos.z);
        }
    }

    // Called by the trigger point when the player passes by
    public void ActivateSpider()
    {
        isActivated = true;
    }

    // Override trigger behavior so it hurts the player on touch without flipping away from a wall
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            FindObjectOfType<PlayerStats>().TakeDamage(damage);
        }
    }
}