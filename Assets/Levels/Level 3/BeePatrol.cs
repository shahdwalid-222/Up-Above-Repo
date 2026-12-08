using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeePatrol : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float maxSpeed = 2f;
    public int damage = 1;
    private Transform target;

    void Start()
    {
        target = pointB;
    }

    void FixedUpdate()
    {
        transform.position = Vector3.MoveTowards(transform.position, target.position,
                                                 maxSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            if (target == pointB)
            {
                target = pointA;
            }
            else
            {
                target = pointB;
            }
            Flip();
        }
    }

    void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x = scale.x * -1;
        transform.localScale = scale;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            FindObjectOfType<PlayerStats>().TakeDamage(damage);
        }
    }
}