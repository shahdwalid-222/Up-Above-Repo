using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameObject CurrentCheckpoint;

    void Start()
    {
        CurrentCheckpoint = null;
    }

    public void RespawnPlayer()
    {
        CarlControl player = FindObjectOfType<CarlControl>();

        if (player != null && CurrentCheckpoint != null)
        {
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null) rb.velocity = Vector2.zero;

            player.transform.position = CurrentCheckpoint.transform.position;
        }
    }
}