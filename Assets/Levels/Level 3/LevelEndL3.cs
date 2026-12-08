using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelEndL3 : MonoBehaviour
{
    public int nextScene = 8;
    public bool showCompleted = false;
    public int completedScene = 4;

    private bool used = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" && used == false)
        {
            used = true;
            if (showCompleted == true)
            {
                NavigationControllerL1.nextLevel = nextScene;
                SceneManager.LoadScene(completedScene);
            }
            else
            {
                SceneManager.LoadScene(nextScene);
            }
        }
    }
}
