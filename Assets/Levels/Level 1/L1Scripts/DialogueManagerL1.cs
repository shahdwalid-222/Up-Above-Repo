using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// The Lab 9 Dialogue Manager, plus: camera zoom on the house, house stands still, and a Skip button
public class DialogueManagerL1 : MonoBehaviour
{
    public TextMeshProUGUI textDisplay;  // the text inside the dialogue box
    private string[] dialogueSentences;  // all the sentences Russell will say
    private int index = 0;               // which sentence we are on
    public float typingSpeed = 0.02f;    // typewriter speed
    public GameObject continueButton;    // the Next button
    public GameObject dialogueBox;       // the panel (Russell's photo is inside it)
    public Rigidbody2D playerRB;         // the house's Rigidbody2D

    public HouseControllerL1 house;      // to stop the house moving (idle animation)
    public CameraFollowL1 cameraFollow;  // to put the house in the middle of the camera
    public CameraZoomL1 cameraZoom;      // to zoom in on the house
    public float talkZoom = 3f;          // camera size while talking
    public float normalZoom = 5f;        // camera size while playing

    public bool isTalking = false;

    // Used by LevelEndL1: load the next scene when Russell finishes talking
    public bool loadSceneAtEnd = false;
    public int nextScene = 0;

    // Awake runs before every Start (Lab 7), so the box is hidden before
    // StartDialogueL1 opens it at the beginning of the level
    void Awake()
    {
        dialogueBox.SetActive(false);
        continueButton.SetActive(false);
    }

    // Press P to skip the dialogue (same as clicking the Skip button)
    void Update()
    {
        if (isTalking == true && Input.GetKeyDown(KeyCode.P))
        {
            SkipDialogue();
        }
    }

    public void SetSentences(string[] sentences)
    {
        this.dialogueSentences = sentences;
    }

    public IEnumerator TypeDialogue()
    {
        dialogueBox.SetActive(true); // shows the box (and Russell's photo slides in)
        isTalking = true;
        house.canMove = false; // house stays still in its idle animation
        playerRB.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY;
        cameraZoom.TargetZoom = talkZoom;
        cameraFollow.centerOnTarget = true;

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

    // The Skip button: stop typing and close the dialogue straight away
    public void SkipDialogue()
    {
        StopAllCoroutines();
        continueButton.SetActive(false);
        EndDialogue();
    }

    // This is the "else" part of the lab's NextSentence, moved into its own function
    // so both Next and Skip can use it
    public void EndDialogue()
    {
        textDisplay.text = "";
        dialogueBox.SetActive(false);
        this.dialogueSentences = null;
        index = 0;
        playerRB.constraints = RigidbodyConstraints2D.None;
        playerRB.constraints = RigidbodyConstraints2D.FreezeRotation;
        house.canMove = true;
        cameraZoom.TargetZoom = normalZoom;
        cameraFollow.centerOnTarget = false;
        isTalking = false;

        if (loadSceneAtEnd == true)
        {
            SceneManager.LoadScene(nextScene);
        }
    }
}
