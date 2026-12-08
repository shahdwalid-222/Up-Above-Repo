using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelEndL2 : MonoBehaviour
{
    public int nextScene = 7;
    public int completedScene = 4;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            NavigationControllerL1.nextLevel = nextScene;
            SceneManager.LoadScene(completedScene);
        }
    }
}
