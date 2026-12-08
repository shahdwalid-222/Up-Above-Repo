using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelEndL1 : MonoBehaviour
{
    public int nextScene = 3;
    public bool russellTalksFirst = false;
    public DialogueManagerL1 dialogueManager;

    private bool used = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" && used == false)
        {
            used = true;

            if (russellTalksFirst == true)
            {
                string[] dialogue = { "Russell: Mr. Carl! The storm is too strong, the balloons can't hold much longer!",
                                      "Russell: I can see the ground down there. We have to land!",
                                      "Russell: Hold on tight, we're going down!" };

                dialogueManager.loadSceneAtEnd = true;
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
