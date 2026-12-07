using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Scene 2 storm: every 10 seconds a dark storm overlay covers the screen for 2 seconds
// (SetActive from Lab 9 + the timer idea from Lab 6)
public class VisionBlockerL1 : MonoBehaviour
{
    public GameObject blocker;          // the full-screen dark storm image on the Canvas
    public DialogueManagerL1 dialogueManager;

    public float blockDelay = 10f;      // time between storms
    public float blockDuration = 2f;    // how long the player can't see
    private float blockTime = 0f;
    private bool isBlocking = false;

    void Start()
    {
        blocker.SetActive(false);
    }

    void Update()
    {
        // No storm overlay while Russell is talking
        if (dialogueManager.isTalking == true)
        {
            blocker.SetActive(false);
            isBlocking = false;
            blockTime = 0f;
        }
        else
        {
            blockTime = blockTime + Time.deltaTime;

            if (isBlocking == false && blockTime >= blockDelay)
            {
                blocker.SetActive(true);
                isBlocking = true;
                blockTime = 0f;
            }
            else if (isBlocking == true && blockTime >= blockDuration)
            {
                blocker.SetActive(false);
                isBlocking = false;
                blockTime = 0f;
            }
        }
    }
}
