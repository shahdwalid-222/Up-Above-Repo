using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VisionBlockerL1 : MonoBehaviour
{
    public GameObject blocker;
    public DialogueManagerL1 dialogueManager;

    public float blockDelay = 10f;
    public float blockDuration = 2f;
    private float blockTime = 0f;
    private bool isBlocking = false;

    void Start()
    {
        blocker.SetActive(false);
    }

    void Update()
    {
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
