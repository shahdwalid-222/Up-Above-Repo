using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

// Cutscene scene (same idea as IntroVideoL1 in Level 1).
// When the video ends, the next scene loads. Pressing Enter two times skips the cutscene.
public class CutsceneVideo : MonoBehaviour
{
    public VideoPlayer videoPlayer; // the VideoPlayer on the Main Camera
    public int nextScene = 0;       // scene number to load after the cutscene (Build Settings)

    private int enterPresses = 0;   // how many times Enter was pressed

    void Start()
    {
        // loopPointReached is the VideoPlayer's "the video finished" event
        videoPlayer.loopPointReached += VideoFinished;
    }

    void Update()
    {
        // Enter (Return) or the Enter on the number pad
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
