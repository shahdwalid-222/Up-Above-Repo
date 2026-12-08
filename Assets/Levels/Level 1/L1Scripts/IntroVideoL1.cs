using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class IntroVideoL1 : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public int level1Scene = 1;

    private int enterPresses = 0;

    void Start()
    {
        videoPlayer.loopPointReached += VideoFinished;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            enterPresses = enterPresses + 1;
            if (enterPresses >= 2)
            {
                StartLevel1();
            }
        }
    }

    void VideoFinished(VideoPlayer vp)
    {
        StartLevel1();
    }

    void StartLevel1()
    {
        SceneManager.LoadScene(level1Scene);
    }
}
