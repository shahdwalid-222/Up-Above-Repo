using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossSceneTransition : MonoBehaviour
{
    public string BossFightscene;

    void Start()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
           
        AudioScript.Instance.PlayMusic(AudioScript.Instance.Dogmusic);
        SceneManager.LoadScene(BossFightscene);
        }
    }

    void Update()
    {
        
    }
}