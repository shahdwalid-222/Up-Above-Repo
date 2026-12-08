using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Invisible trigger at the end of Level 2 (like LevelEndL1 / EntrytoLevel2 in Lab 7).
// Put it on an empty GameObject with a BoxCollider2D (Is Trigger ticked) at the end of the level.
public class LevelEndL2 : MonoBehaviour
{
    public int nextScene = 7;      // prescene level3 in Build Settings
    public int completedScene = 4; // Level Completed screen

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            NavigationControllerL1.nextLevel = nextScene;
            SceneManager.LoadScene(completedScene);
        }
    }
}
