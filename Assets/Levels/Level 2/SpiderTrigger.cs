using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpiderTrigger : MonoBehaviour
{
    public SpiderEnemy spider; 

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (spider != null)
            {
                spider.ActivateSpider();
            }
            Destroy(gameObject); 
        }
    }
}