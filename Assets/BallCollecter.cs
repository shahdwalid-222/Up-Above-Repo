using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallCollecter : MonoBehaviour
{
    private SpriteRenderer sr;
    public Sprite ballcollected;
    public AudioClip ballSound;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            sr.sprite = ballcollected;
            Destroy(gameObject, 0.2f);
        }
            if(other.tag == "Player")
        {
            PlayerStats.score1++;
            AudioScript.Instance.PlayMusicSFX(ballSound);
            Debug.Log("Score: " + PlayerStats.score1);
        }
    }
}