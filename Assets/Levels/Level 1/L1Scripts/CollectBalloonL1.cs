using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectBalloonL1 : MonoBehaviour
{
    private bool collected = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected == false && (other.tag == "Player" || other.tag == "HouseBalloons"))
        {
            collected = true;
            FindObjectOfType<BalloonStatsL1>().AddBalloon();
            Destroy(gameObject);
        }
    }
}
