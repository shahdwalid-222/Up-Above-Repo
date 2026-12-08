using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class DialogueManager3 : MonoBehaviour
{
    public int nextScene = 9;      // Level 4 (Canyon) in Build Settings
    public int completedScene = 4; // Level Completed screen
    public TextMeshProUGUI textDisplay;
    private string[] dialogueSentences;
    private int index = 0;
    public float typingSpeed;
    public GameObject continueButton;
    public GameObject dialogueBox;
    public Rigidbody2D playerRB;

    void Start()
    {
        dialogueBox.SetActive(false);
        continueButton.SetActive(false);
    }

    public void SetSentences(string[] sentences)
    {
        this.dialogueSentences = sentences;
    }

    public IEnumerator TypeDialogue()
    {
        dialogueBox.SetActive(true);
        isTalking = true;
        playerRB.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY;

        foreach (char letter in dialogueSentences[index].ToCharArray())
        {
            textDisplay.text += letter;

            yield return new WaitForSeconds(typingSpeed);

            if (textDisplay.text == dialogueSentences[index])
            {
                continueButton.SetActive(true);
            }
        }
    }

    public void NextSentence()
    {
        Debug.Log("Inside NextSentence");
        continueButton.SetActive(false);
        if (index < dialogueSentences.Length - 1)
        {
            index++;
            textDisplay.text = "";
            StartCoroutine(TypeDialogue());
        }
        else
        {
            // talk with Kevin finished: Level 3 is complete
            NavigationControllerL1.nextLevel = nextScene;
            SceneManager.LoadScene(completedScene);
        }


    }

    public bool isTalking = false;

    // Press P to skip the dialogue (same as Level 1)
    void Update()
    {
        if (isTalking == true && Input.GetKeyDown(KeyCode.P))
        {
            SkipDialogue();
        }
    }

    // Skip: stop typing and do what the end of the dialogue does (Level 3 complete)
    public void SkipDialogue()
    {
        StopAllCoroutines();
        isTalking = false;
        NavigationControllerL1.nextLevel = nextScene;
        SceneManager.LoadScene(completedScene);
    }
}