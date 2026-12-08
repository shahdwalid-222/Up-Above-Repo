using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class CutsceneVideo : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public int nextScene = 0;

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
                LoadNextScene();
            }
        }
    }

    void VideoFinished(VideoPlayer vp)
    {
        LoadNextScene();
    }

    void LoadNextScene()
    {
        SceneManager.LoadScene(nextScene);
    }
}
