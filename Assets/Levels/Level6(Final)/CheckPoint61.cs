using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckPoint61 : MonoBehaviour
{

    public LevelManagerLvL6 levelManager;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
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
