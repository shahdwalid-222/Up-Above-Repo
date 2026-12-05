using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Lab 5 Checkpoint + Lab 9 NPC dialogue.
// Only the FIRST checkpoint has Russell's dialogue (tick isFirstCheckpoint on it).
public class CheckpointL1 : MonoBehaviour
{
    public bool isFirstCheckpoint = false;
    public DialogueManagerL1 dialogueManager;
    public GameObject pressLText; // "Press L to hear Russell again"

    private bool taken = false;        // has the house already taken this checkpoint?
    private bool playerInside = false; // is the house inside the checkpoint right now?
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (playerInside == true && isFirstCheckpoint == true && taken == true && dialogueManager.isTalking == false)
        {
            if (Input.GetKeyDown(KeyCode.L))
            {
                pressLText.SetActive(false);
                RussellTalks();
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            FindObjectOfType<LevelManagerL1>().CurrentCheckpoint = this.gameObject;
            playerInside = true;

            if (taken == false)
            {
                taken = true;
                anim.SetBool("Taken", true); // the checkpoint starts glowing
                if (isFirstCheckpoint == true)
                {
                    RussellTalks();
                }
            }
            else if (isFirstCheckpoint == true)
            {
                pressLText.SetActive(true); // came back in: offer to replay
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            playerInside = false;
            if (isFirstCheckpoint == true)
            {
                pressLText.SetActive(false);
            }
        }
    }

    void RussellTalks()
    {
        string[] dialogue = { "Russell: I got the checkpoint, Mr. Fredricksen! I think that's worth a Wilderness Explorer badge!",
                              "Russell: Now if we lose all our balloons, we come back right here instead of the start.",
                              "Russell: Come back inside this checkpoint and press L if you want to hear me again!" };

        dialogueManager.SetSentences(dialogue);
        dialogueManager.StartCoroutine(dialogueManager.TypeDialogue());
    }
}
