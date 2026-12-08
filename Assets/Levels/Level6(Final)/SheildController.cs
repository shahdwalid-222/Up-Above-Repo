using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SheildController : MonoBehaviour
{
    private Animator anim;  
    public float reflectSpeed;

    void Awake(){
        anim = GetComponent<Animator>();
    }
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Fireball"){
            other.GetComponent<Rigidbody2D>().velocity = new Vector2(reflectSpeed, 0);
            
            other.GetComponent<SpriteRenderer>().flipX = true;

            other.tag = "ReflectedFireball";

            anim.SetTrigger("Defend");

        }
    }

    public void EndShield(){
        GetComponent<Collider2D>().enabled = false;

        anim.SetTrigger("End");
    }

    public void DisableShield(){gameObject.SetActive(false);}
}
