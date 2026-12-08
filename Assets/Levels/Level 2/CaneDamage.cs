using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CaneDamage : MonoBehaviour
{
  

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") || other.GetComponent<EnemyController>() != null || other.GetComponent<SnakeEnemy>() != null || other.GetComponent<SpiderEnemy>() != null)
        {

            Destroy(other.gameObject);
            
            Debug.Log("Cane hit enemy: " + other.name);
        }
    }
}