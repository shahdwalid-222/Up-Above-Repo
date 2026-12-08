using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController4 : MonoBehaviour
{
    public float maxSpeed;
    public int damage;
    public SpriteRenderer sr;
    public int health;

    // Start is called before the first frame update
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }
    public void EnemyTakeDamage(int damage)
    {
    // enemy taking damage from whatever ability
    health -= damage;

    if (health <= 0)
    {
        health = 0;
    }

    // if enemy is dead
    if (health == 0)
    {
        Debug.Log("Enemy Finished");
        Destroy(gameObject);
    }
    }
    // If true turn to false, if false turn to true
    public void Flip()
    {
        sr.flipX = !sr.flipX;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" )
        {
            if (damage != 0)
            {
            FindObjectOfType<PlayerStats>().TakeDamage(damage);
            }
            Flip();
        }
        else if (other.tag == "Wall")
        {
            Flip();
        }
    }
}