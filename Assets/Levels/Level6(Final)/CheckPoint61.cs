using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckPoint61 : MonoBehaviour
{

    public LevelManagerLvL6 levelManager;

    void Start()
    {
        
    }

    void Update()
    {
        
    }
   
   
    void OnTriggerEnter2D(Collider2D other){
        if (other.tag == "Player" && !levelManager.bossStarted){
            levelManager.CurrentCheckpoint = gameObject;
            levelManager.BossEntrance();
        }
    }
}
