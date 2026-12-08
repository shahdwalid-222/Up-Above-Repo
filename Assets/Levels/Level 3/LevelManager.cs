using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public Checkpoint3 currentCheckpoint;
    public GameObject CurrentCheckpoint;
    private GameObject player;
    private Vector3 startPosition;

    void Start()
    {
        CurrentCheckpoint = null;
        player = FindObjectOfType<PlayerStats>().gameObject;
        startPosition = player.transform.position;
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