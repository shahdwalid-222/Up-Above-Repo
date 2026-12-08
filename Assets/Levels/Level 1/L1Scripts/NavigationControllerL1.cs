using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Lab 8 NavigationController for the Intro screen, the Game Over screen and the Level Complete screen
// Scene numbers in Build Settings:
// 0 Intro screen, 1 Level1Scene1, 2 L1GameOver, 3 Level1Scene2, 4 Level Completed screen, 5 IntroVideo,
// 6 Level 2, 7 prescene level3, 8 Level 3, 9 Level 4 (Canyon), 10 BossFightscene, 11 Level 5, 12 Level6,
// 13 Cutscene L1-L2, 14 Cutscene L5-L6, 15 Final Cutscene, 16 End Screen
// (the Level Completed screen's Level2 Scene is set to 13 so Level 1 -> cutscene -> Level 2)
public class NavigationControllerL1 : MonoBehaviour
{
    public int introScene = 0;  // scene number of the Intro screen
    public int level1Scene = 1; // scene number of Level1Scene1
    public int videoScene = 5;  // scene number of the "More About The Game" video
    public int level2Scene = 6; // scene number of Level 2 (set it when Level 2 is added)

    // Every level sets this before it loads the Level Completed screen (scene 4),
    // so the Next button knows which level comes after it. -1 means "Level 1 just finished".
    public static int nextLevel = -1;

    public void onClickStart()
    {
        nextLevel = -1;
        SceneManager.LoadScene(level1Scene); // Intro screen Play button: start Level 1
    }

    public void onClickMoreInfo()
    {
        SceneManager.LoadScene(videoScene); // Intro screen "More About The Game" button: play the video
    }

    public void onClickRestart()
    {
        nextLevel = -1;
        SceneManager.LoadScene(level1Scene); // play Scene 1 again
    }

    public void onClickLevel2()
    {
        // Level Completed screen Next button: go to the next level
        if (nextLevel == -1)
        {
            SceneManager.LoadScene(level2Scene); // Level 1 finished: go to Level 2
        }
        else
        {
            SceneManager.LoadScene(nextLevel);
        }
    }

    public void onClickQuit()
    {
        nextLevel = -1;
        SceneManager.LoadScene(introScene); // every Quit button goes back to the Intro screen
    }

    public void onClickExitGame()
    {
        // End screen Quit button: close the whole game
        // (Application.Quit is not in the labs: it closes the built game, it does nothing inside the Unity editor)
        Application.Quit();
    }
}
