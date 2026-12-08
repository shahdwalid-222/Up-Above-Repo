using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Russell talks as soon as the scene starts (same idea as NPCDialogue in Lab 9,
// but started in Start() instead of OnTriggerEnter2D)
public class StartDialogueL1 : MonoBehaviour
{
    public DialogueManagerL1 dialogueManager;
    public int sceneNumber = 1; // 1 = Scene 1 lines, 2 = Scene 2 (storm) lines

    void Start()
    {
        if (sceneNumber == 2)
        {
            string[] dialogue = { "Russell: Carl, look at those clouds! A strong storm is hitting us right now!",
                                  "Russell: The wind is pushing us around. The house feels so heavy, it's slower and keeps sinking. Hold W to stay up!",
                                  "Russell: The storm will shake the house too, so get ready to steer when it wobbles.",
                                  "Russell: Sometimes the clouds will cover everything and we won't see a thing! Just keep flying, it only lasts a moment.",
                                  "Russell: Birds are still out here and the balloons still count. Let's get through this storm!" };

            dialogueManager.SetSentences(dialogue);
        }
        else
        {
            string[] dialogue = { "Russell: Wilderness Explorer Russell reporting for duty! We're flying,Carl!",
                                  "Russell: Steer the house with W A S D. W goes up, S goes down, A goes left and D goes right.",
                                  "Russell: Watch out for the birds! If one hits our balloons, one pops and the counter goes down.",
                                  "Russell: If a bird hits the house itself, it wobbles. Then it gets really slow and hard to steer for a moment!",
                                  "Russell: Grab the floating balloons to get back up to 10. If we reach 0, we go back to the last checkpoint.",
                                  "Russell: We only get 3 tries, so fly carefully. Let's go!" };

            dialogueManager.SetSentences(dialogue);
        }

        dialogueManager.StartCoroutine(dialogueManager.TypeDialogue());
    }
}
