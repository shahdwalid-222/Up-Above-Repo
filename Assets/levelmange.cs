using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class levelmange : MonoBehaviour
{
    public GameObject CurrentCheckpoint;
    private Vector3 startPosition;
    void Start()
    {
       playercontroller p = FindObjectOfType<playercontroller>();
       if (p != null) startPosition = p.transform.position;
    }

    void Update()
    {
        
    }

    public void RespawnPlayer()
    {
        playercontroller p = FindObjectOfType<playercontroller>();
    if (p == null) return;

    Vector3 target = (CurrentCheckpoint != null)
        ? CurrentCheckpoint.transform.position
        : startPosition;

    p.transform.position = target;

    Rigidbody2D rb = p.GetComponent<Rigidbody2D>();
    if (rb != null) rb.velocity = Vector2.zero;
    }
}
