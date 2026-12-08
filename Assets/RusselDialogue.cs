using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RusselDialogue : MonoBehaviour
{
    private SpriteRenderer sr;
    public DialogueManager dialogueManager;
    public string[] dialogue;

     void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.enabled = false;
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            if (sr != null)
            {
                sr.enabled = true;
            }

            dialogueManager.SetSentences(dialogue);
            dialogueManager.StartCoroutine(dialogueManager.TypeDialogue());

            Destroy(GetComponent<BoxCollider2D>(), 5f);
            
    }
   
}
}