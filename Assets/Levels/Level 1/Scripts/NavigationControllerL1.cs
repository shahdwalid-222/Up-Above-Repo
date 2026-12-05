using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Lab 8 NavigationController for the Level 1 Game Over screen
public class NavigationControllerL1 : MonoBehaviour
{
    public int level1Scene = 0; // scene number of Level1Scene1 in Build Settings

    public void onClickRestart()
    {
        SceneManager.LoadScene(level1Scene); // play Scene 1 again
    }

    public int level2Scene = 4; // scene number of Level 2 in Build Settings (set it when Level 2 is added)

    public void onClickLevel2()
    {
        SceneManager.LoadScene(level2Scene); // go to Level 2
    }

    public void onClickQuit()
    {
        Application.Quit(); // exit the game build
    }
}
