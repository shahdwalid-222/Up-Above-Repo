using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Dialogue_L2 : MonoBehaviour
{
 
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
        dialogueSentences = sentences;
    }

    public IEnumerator TypeDialogue()
    {
        dialogueBox.SetActive(true);
        isTalking = true;
        playerRB.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY;

        textDisplay.text = ""; // Clear previous text
        foreach (char letter in dialogueSentences[index].ToCharArray())
        {
            textDisplay.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
    }

    public bool isTalking = false;

    void Update()
    {
        // Press P to skip the dialogue (same as Level 1)
        if (isTalking == true && Input.GetKeyDown(KeyCode.P))
        {
            SkipDialogue();
            return;
        }

        // Enable continue button once the current sentence is fully typed out
        if (dialogueSentences != null && index < dialogueSentences.Length)
        {
            if (textDisplay.text == dialogueSentences[index])
            {
                continueButton.SetActive(true);
            }
        }
    }

    public void NextSentence()
    {
        continueButton.SetActive(false);
        if (index < dialogueSentences.Length - 1)
        {
            index++;
            textDisplay.text = "";
            StartCoroutine(TypeDialogue());
        }
        else
        {
            EndDialogue();
        }
    }

    // Skip: stop typing and close the dialogue straight away
    public void SkipDialogue()
    {
        StopAllCoroutines();
        continueButton.SetActive(false);
        EndDialogue();
    }

    public void EndDialogue()
    {
        textDisplay.text = "";
        dialogueBox.SetActive(false);
        dialogueSentences = null;
        index = 0;
        playerRB.constraints = RigidbodyConstraints2D.None;
        playerRB.constraints = RigidbodyConstraints2D.FreezeRotation;
        isTalking = false;
    }
}