using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pointcheck : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player")
        FindObjectOfType<levelmange>().CurrentCheckpoint=this.gameObject;
    }
}
