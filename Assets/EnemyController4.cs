using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController4 : MonoBehaviour
{
    public float maxSpeed;
    public int damage;
    public SpriteRenderer sr;
    public int health;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }
    public void EnemyTakeDamage(int damage)
    {
    health -= damage;

    if (health <= 0)
    {
        health = 0;
    }

    if (health == 0)
    {
        Debug.Log("Enemy Finished");
        Destroy(gameObject);
    }
    }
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