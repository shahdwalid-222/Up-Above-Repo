using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TennisBallProjectile : MonoBehaviour
{
    public int damage = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        EnemyController4 enemy = other.GetComponentInParent<EnemyController4>();
        if (enemy != null)
        {
            enemy.EnemyTakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        if (other.tag == "Enemy")
        {
            BlackDogBoss boss = other.GetComponent<BlackDogBoss>();
            if (boss == null)
            {
                boss = other.GetComponentInParent<BlackDogBoss>();
            }

            if (boss != null)
            {
                boss.EnemyTakeDamage(damage);
            }

            Destroy(gameObject);
        }
        else if (other.tag != "Player")
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        EnemyController4 enemy = collision.gameObject.GetComponentInParent<EnemyController4>();
        if (enemy != null)
        {
            enemy.EnemyTakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        if (collision.gameObject.tag == "Enemy")
        {
            BlackDogBoss boss = collision.gameObject.GetComponent<BlackDogBoss>();
            if (boss == null)
            {
                boss = collision.gameObject.GetComponentInParent<BlackDogBoss>();
            }

            if (boss != null)
            {
                boss.EnemyTakeDamage(damage);
            }

            Destroy(gameObject);
        }
        else if (collision.gameObject.tag != "Player")
        {
            Destroy(gameObject);
        }
    }
}
