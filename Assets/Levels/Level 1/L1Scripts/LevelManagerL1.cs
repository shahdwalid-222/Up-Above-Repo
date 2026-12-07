using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Lab 5 LevelManager. CurrentCheckpoint starts as the StartPoint object,
// so before any checkpoint the house goes back to the start of the scene.
public class LevelManagerL1 : MonoBehaviour
{
    public GameObject CurrentCheckpoint;

    public void RespawnPlayer()
    {
        FindObjectOfType<HouseControllerL1>().transform.position = CurrentCheckpoint.transform.position;
    }
}
