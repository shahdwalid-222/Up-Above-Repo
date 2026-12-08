using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class damageTest : MonoBehaviour
{
    public AudioClip Damagesound;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    // Trigger contact (used by Level 4)
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player"){
            FindObjectOfType<PlayerStats>().TakeDamage(1);
            AudioScript.Instance.PlayMusicSFX(Damagesound);
        }
    }

    // Physical contact (used by Level 2)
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
