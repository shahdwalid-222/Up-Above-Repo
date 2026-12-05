using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpiderTrigger : MonoBehaviour
{
    // Drag your Spider game object here in the Inspector
    public SpiderEnemy spider; 

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (spider != null)
            {
                spider.ActivateSpider();
            }
            // Optional: Destroy the trigger so it only happens once
            Destroy(gameObject); 
        }
    }
}