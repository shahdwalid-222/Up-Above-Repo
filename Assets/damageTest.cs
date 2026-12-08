using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class damageTest : MonoBehaviour
{
    public AudioClip Damagesound;

    void Start()
    {

    }

    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player"){
            FindObjectOfType<PlayerStats>().TakeDamage(1);
            AudioScript.Instance.PlayMusicSFX(Damagesound);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (AudioScript.Instance != null && Damagesound != null)
            {
                AudioScript.Instance.PlayMusicSFX(Damagesound);
            }

            FindObjectOfType<PlayerStats>().TakeDamage(1);
        }
    }
}
