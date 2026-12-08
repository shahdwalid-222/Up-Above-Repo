using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fruit : MonoBehaviour
{
    public int damage = 1;
    public float lifeTime = 6f;

    // Start is called before the first frame update

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            FindObjectOfType<PlayerStatsL3>().TakeDamage(damage);
            Destroy(gameObject);
        }
    }


}