using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NpcDialogue_L2 : MonoBehaviour
{
    public Dialogue_L2 dialogueManager;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            string[] dialogue = {
                "Russell: Wilderness Explorer Russell reportingfor duty, Mr. Carl!",
                "Carl: Well, keep your eyes sharp, Russell. This place looks dangerous.",
                "Russell: Don't worry, I've got my compass ready!",
                "Russell: Be careful of traps ahead, use your cane to defeat enemies, and collect all the balloons!",
                "Carl: Got it, Russell. Stay close and keep your eyes open."
            };

            dialogueManager.SetSentences(dialogue);
            dialogueManager.StartCoroutine(dialogueManager.TypeDialogue());
            
            // Destroy the collider so the dialogue doesn't re-trigger
            Destroy(GetComponent<BoxCollider2D>(), 0.1f);
        }
    }
}