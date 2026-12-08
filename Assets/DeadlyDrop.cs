using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadlyDrop : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }
    void OnTriggerEnter2D(Collider2D other)
{
    if (other.tag == "Player")
    //if the collider of the object whose name is Sonic GameObjects touches the spike collider
    {
        FindObjectOfType<LevelManager>().RespawnPlayer();
        //go to the Level Manager script, and execute the Respawn Player function
    }
}   
    // Update is called once per frame
    void Update()
    {
        
    }
}
