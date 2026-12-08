using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCDialogue : MonoBehaviour
{
    public DialogueManager3 dialogueManager; 

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player") 
        {

            string[] dialogue = { "Carl: Finally i have caught you, you must be really scared to climb all this distance",
                                  "Kevin: Ohh, i thought you were one of the bad people",
                                  "Carl: NO, i was trying to help you. you looked lost and searching for someone",
                                  "Kevin: Yes i was looking for my children",
                                  "Kevin: There are bad people trying to kidnap me and my kids",
                                  "Carl: Ohh no we will help you find them",
                                  "Kevin: OMG really thank you",}; 

            dialogueManager.SetSentences(dialogue); 
            dialogueManager.StartCoroutine(dialogueManager.TypeDialogue()); 

            Destroy(GetComponent<BoxCollider2D>(), 5f); 
        }
    }
}