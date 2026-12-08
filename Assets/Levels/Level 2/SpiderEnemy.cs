using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpiderEnemy : EnemyController
{
    public float moveDistance = 3f;
    public float speed = 3f;
    private Vector3 startPos;
    private bool isActivated = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        startPos = transform.position; 
    }

    void Update()
    {
        if (isActivated)
        {
            float yOffset = Mathf.PingPong(Time.time * speed, moveDistance);
            transform.position = new Vector3(startPos.x, startPos.y - yOffset, startPos.z);
        }
    }

    public void ActivateSpider()
    {
        isActivated = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            FindObjectOfType<PlayerStats>().TakeDamage(damage);
        }
    }
}