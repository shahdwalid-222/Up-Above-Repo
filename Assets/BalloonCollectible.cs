using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BalloonCollectible : MonoBehaviour
{
    public AudioClip balloon;
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player")
        {
            PlayerStats.score++;
            AudioScript.Instance.PlayMusicSFX(balloon);
            Debug.Log("Score: " + PlayerStats.score);
            Destroy(gameObject);
        }


    }
    void Start()
    {
        
    }

    void Update()
    {
        
    }

}
