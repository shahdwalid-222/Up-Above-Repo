using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Invisible trigger at the end of a scene (like EntrytoLevel2 in Lab 7).
// Scene 1: loads Scene 2 straight away.
// Scene 2: Russell says we have to land, then the Level 1 Completed screen loads.
public class LevelEndL1 : MonoBehaviour
{
    public int nextScene = 2;             // scene number in Build Settings
    public bool russellTalksFirst = false;
    public DialogueManagerL1 dialogueManager;

    private bool used = false; // only trigger once

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" && used == false)
        {
            used = true;

            if (russellTalksFirst == true)
            {
                string[] dialogue = { "Russell: Mr. Fredricksen! The storm is too strong, the balloons can't hold much longer!",
                                      "Russell: I can see the ground down there. We have to land!",
                                      "Russell: Hold on tight, we're going down!" };

                dialogueManager.loadSceneAtEnd = true; // when the dialogue ends, go to nextScene
                dialogueManager.nextScene = nextScene;
                dialogueManager.SetSentences(dialogue);
                dialogueManager.StartCoroutine(dialogueManager.TypeDialogue());
            }
            else
            {
                SceneManager.LoadScene(nextScene);
            }
        }
    }
}
