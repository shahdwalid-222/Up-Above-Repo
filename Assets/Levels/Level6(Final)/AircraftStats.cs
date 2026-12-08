using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class AircraftStats : MonoBehaviour
{
    private Animator anim;
    public int health,maxHealth= 5;
    public bool deathStarted = false;
    public Image Healtbar;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        health = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        Healtbar.fillAmount = (float)health / maxHealth ;
    }

    public void TakeDamage(int damage){
        health -= damage;

        if (health > 0)
        {
            GetComponent<AircraftController>().UpdateDifficulty();
            anim.SetTrigger("Hit");
        }
        else
        {
            health = 0;
            deathStarted = true;

            GetComponent<AircraftController>().StopCombat();

            anim.SetBool("Dead", true);
        }
    }

    public void DestroyAircraft(){Destroy(gameObject);}

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "ReflectedFireball" && !deathStarted){
            TakeDamage(1);
            Destroy(other.gameObject);
            }
    }
}
