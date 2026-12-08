using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public Checkpoint3 currentCheckpoint;    // set by Checkpoint3 (Level 3, Level 4)
    public GameObject CurrentCheckpoint;     // set by CheckPoint2 (Level 2)
    private GameObject player;
    private Vector3 startPosition;

    void Start()
    {
        CurrentCheckpoint = null;
        player = FindObjectOfType<PlayerStats>().gameObject;
        startPosition = player.transform.position;   // used before any checkpoint
    }

    public void RespawnPlayer()
    {
        if (player == null) return;

        Vector3 target = startPosition;
        if (currentCheckpoint != null) target = currentCheckpoint.transform.position;
        else if (CurrentCheckpoint != null) target = CurrentCheckpoint.transform.position;

                target.z = player.transform.position.z;   
                player.transform.position = target;
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null) rb.velocity = Vector2.zero;
    }
}