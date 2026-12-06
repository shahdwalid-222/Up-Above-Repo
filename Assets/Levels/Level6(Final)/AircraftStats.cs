using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class AircraftStats : MonoBehaviour
{

    public float health;
    public Image Healtbar;
    // Start is called before the first frame update
    void Start()
    {
        health = 5f;
    }

    // Update is called once per frame
    void Update()
    {
        Healtbar.fillAmount = health/5f;
        if(health <= 0){
            Destroy(gameObject);
        }
    }
     void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "ReflectedFireball"){
            health--;
            Destroy(other.gameObject);
        }
    }
}
