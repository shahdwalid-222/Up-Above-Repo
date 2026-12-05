using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RusselDialogue : MonoBehaviour
{
    private SpriteRenderer sr;
    public DialogueManager dialogueManager; //a variable that stores the Dialogue script that is attached to the Dialogue Manager gameObject
    //This can be used as a more elegant alternative to FindObjectOfType<Dialogue>()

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
        if (other.tag == "Player") //if the player is the one that triggers the collider
        {
            if (sr != null)
            {
                sr.enabled = true;
            }
            string[] dialogue = {"Mr. Fredricksen! Collect tennis balls as much as you can, you will need them.", "Also Cacti will cost you health, stay away from them." };

            dialogueManager.SetSentences(dialogue); //set the sentences array in the Dialogue script to above array
            dialogueManager.StartCoroutine(dialogueManager.TypeDialogue()); //start the coroutine of TypeDialogue(), which in turn starts the dialogue

            Destroy(GetComponent<BoxCollider2D>(), 5f); //destroys the Russel's triggered box collider
            
    }
   
}
}