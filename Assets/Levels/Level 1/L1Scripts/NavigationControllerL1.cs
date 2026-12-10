using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NavigationControllerL1 : MonoBehaviour
{
    public int introScene = 0;
    public int level1Scene = 1;
    public int videoScene = 5;
    public int level2Scene = 6;
    public static int LastLevel =1;
    public static int nextLevel = -1;

    public void onClickStart()
    {
        nextLevel = -1;
        SceneManager.LoadScene(level1Scene);
    }

    public void onClickMoreInfo()
    {
        SceneManager.LoadScene(videoScene);
    }

    public void onClickRestart()
    {
       SceneManager.LoadScene(LastLevel);
    }

    public void onClickLevel2()
    {
        if (nextLevel == -1)
        {
            SceneManager.LoadScene(level2Scene);
        }
        else
        {
            SceneManager.LoadScene(nextLevel);
        }
    }

    public void onClickQuit()
    {
        nextLevel = -1;
        SceneManager.LoadScene(introScene);
    }

    public void onClickExitGame()
    {
        Application.Quit();
    }
}
