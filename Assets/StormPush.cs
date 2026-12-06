using System.Collections; 
using System.Collections.Generic;
using UnityEngine;

public class StormPush : EnemyController4
{
    public Transform player; // Reference to the player's Transform (assign Carl in the Inspector)

    void FixedUpdate() 
    {
        if (player == null) return; // Exit early if no player Transform is assigned

        transform.position = Vector3.MoveTowards( transform.position, player.position, maxSpeed * Time.deltaTime); 

        if (sr != null) 
        {
            if (player.position.x > transform.position.x) // True if the player is to the right of this object
            {
                sr.flipX = false; // Face right (flip if your default sprite faces left)
            }
            else if (player.position.x < transform.position.x) // True if the player is to the left of this object
            {
                sr.flipX = true; // Flip horizontally to face left
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            FindObjectOfType<PlayerStats>().TakeDamage(damage);
        }
        else if (other.tag == "Wall")
        {
            Flip();
        }
    }
}