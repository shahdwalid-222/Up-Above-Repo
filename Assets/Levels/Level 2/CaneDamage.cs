using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CaneDamage : MonoBehaviour
{
  

    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the hitbox touched an enemy (you can check by tag or component)
        if (other.CompareTag("Enemy") || other.GetComponent<EnemyController>() != null || other.GetComponent<SnakeEnemy>() != null || other.GetComponent<SpiderEnemy>() != null)
        {
            // Option A: If your enemies have a TakeDamage method, call it:
            // other.GetComponent<EnemyController>()?.TakeDamage(attackDamage);

            // Option B: If you just want them to be destroyed immediately when hit by Carl's cane:
            Destroy(other.gameObject);
            
            Debug.Log("Cane hit enemy: " + other.name);
        }
    }
}