using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    public float speed=12f;
    [HideInInspector] public float direction=1f;
    void Start()
    {
        GetComponent<Rigidbody2D>().velocity = new Vector2(direction * speed, 0f);
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        
    }

   void OnTriggerEnter2D(Collider2D other)
{
    Debug.Log("Ball touched: " + other.name);

    jumpFish fish = other.GetComponent<jumpFish>();

    if (fish != null)
    {
        fish.Hit();            
        Destroy(gameObject);   
    }
    else if (other.CompareTag("Enemy"))
    {
        Destroy(other.gameObject);
        Destroy(gameObject);
    }
}
}
