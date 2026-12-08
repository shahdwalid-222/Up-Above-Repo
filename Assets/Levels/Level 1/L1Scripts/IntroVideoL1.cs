using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

// "More About The Game" video scene.
// When the video ends, Level 1 starts. Pressing Enter two times skips the video.
// (VideoPlayer is not in the labs: it is Unity's component for playing a video file.)
public class IntroVideoL1 : MonoBehaviour
{
    public VideoPlayer videoPlayer; // the VideoPlayer on the Main Camera
    public int level1Scene = 1;     // scene number of Level1Scene1 in Build Settings

    private int enterPresses = 0;   // how many times Enter was pressed

    void Start()
    {
        // loopPointReached is the VideoPlayer's "the video finished" event:
        // when it happens, Unity calls our VideoFinished function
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
