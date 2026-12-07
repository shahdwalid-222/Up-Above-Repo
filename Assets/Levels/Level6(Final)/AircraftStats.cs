using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class AircraftStats : MonoBehaviour
{
    private Animator anim;
    public float health;
    public Image Healtbar;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        health = 5f;
    }

    // Update is called once per frame
    void Update()
    {
        Healtbar.fillAmount = health/5f;
    }

    public void Destroy(){Destroy(gameObject);}

     void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "ReflectedFireball" && health > 0){
            health--;
            Destroy(other.gameObject);
            if (health > 0){
                    anim.SetTrigger("Hit");
                }
            else{
                anim.SetBool("Dead", true);
                }
            }
    }
}
