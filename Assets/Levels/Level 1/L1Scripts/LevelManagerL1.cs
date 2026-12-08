using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManagerL1 : MonoBehaviour
{
    public GameObject CurrentCheckpoint;

    public void RespawnPlayer()
    {
        FindObjectOfType<HouseControllerL1>().transform.position = CurrentCheckpoint.transform.position;
    }
}
