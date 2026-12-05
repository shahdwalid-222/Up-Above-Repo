using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class levelmange : MonoBehaviour
{
    public GameObject CurrentCheckpoint;
    // Start is called before the first frame update
    void Start()
    {
        CurrentCheckpoint = null;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RespawnPlayer()
    {
        FindObjectOfType<playercontroller>().transform.position = CurrentCheckpoint.transform.position; 
    }
}
