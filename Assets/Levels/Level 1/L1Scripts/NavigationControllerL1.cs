using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Lab 8 NavigationController for the Intro screen, the Game Over screen and the Level Complete screen
// Scene numbers in Build Settings:
// 0 Intro screen, 1 Level1Scene1, 2 L1GameOver, 3 Level1Scene2, 4 L1Complete, 5 IntroVideo, 6 Level 2
public class NavigationControllerL1 : MonoBehaviour
{
    public int introScene = 0;  // scene number of the Intro screen
    public int level1Scene = 1; // scene number of Level1Scene1
    public int videoScene = 5;  // scene number of the "More About The Game" video
    public int level2Scene = 6; // scene number of Level 2 (set it when Level 2 is added)

    public void onClickStart()
    {
        SceneManager.LoadScene(level1Scene); // Intro screen Play button: start Level 1
    }

    public void onClickMoreInfo()
    {
        SceneManager.LoadScene(videoScene); // Intro screen "More About The Game" button: play the video
    }

    public void onClickRestart()
    {
        SceneManager.LoadScene(level1Scene); // play Scene 1 again
    }

    public void onClickLevel2()
    {
        SceneManager.LoadScene(level2Scene); // go to Level 2
    }

    public void onClickQuit()
    {
        SceneManager.LoadScene(introScene); // every Quit button goes back to the Intro screen
    }
}
