using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntroDialogueL3 : MonoBehaviour
{
    public DialogueManagerPREL3 dialogueManager;    

    IEnumerator Start()
    {
        yield return new WaitForSeconds(0.1f);

        string[] dialogue = { "Carl: look at that bird.",
                              "Russel: WOW! its so bueatiful.",
                              "Russel: Do you know this bird is really rare and almost extinct.",
                              "Carl: Hmm really, she looks lost or looking for someone.",
                              "Russel: Should we go and talk to her",
                              "Carl: Do we have too",
                              "Russel: YESS she looks sad.",
                              "Carl: fine lets go",
                              "Russel: Oh no its flying away!, go after her.",}; 

        dialogueManager.SetSentences(dialogue);
        dialogueManager.StartCoroutine(dialogueManager.TypeDialogue());
    }
}