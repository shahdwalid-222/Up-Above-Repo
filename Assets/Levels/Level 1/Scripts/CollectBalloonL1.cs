using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Lab 7 item pickup: a floating balloon bunch the house can collect
public class CollectBalloonL1 : MonoBehaviour
{
    // The house has 2 colliders (house + balloons), so make sure we only count once
    private bool collected = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected == false && (other.tag == "Player" || other.tag == "HouseBalloons"))
        {
            collected = true;
            // AddBalloon only adds 1 if the counter is below 10
            FindObjectOfType<BalloonStatsL1>().AddBalloon();
            Destroy(gameObject);
        }
    }
}
