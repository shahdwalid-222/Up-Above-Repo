using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public Checkpoint currentCheckpoint;   // starts empty, then updated
    private GameObject player;
    private Vector3 startPosition;

    void Start()
    {
        player = FindObjectOfType<PlayerStats>().gameObject;
        startPosition = player.transform.position;   // used before any checkpoint
    }

    public void RespawnPlayer()
    {
        if (player == null) return;

        Vector3 target = (currentCheckpoint != null)
            ? currentCheckpoint.transform.position
            : startPosition;

                target.z = player.transform.position.z;   
                player.transform.position = target;
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null) rb.velocity = Vector2.zero;
    }
}