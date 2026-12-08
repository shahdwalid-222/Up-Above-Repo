using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class DialogueManagerL1 : MonoBehaviour
{
    public TextMeshProUGUI textDisplay;
    private string[] dialogueSentences;
    private int index = 0;
    public float typingSpeed = 0.02f;
    public GameObject continueButton;
    public GameObject dialogueBox;
    public Rigidbody2D playerRB;

    public HouseControllerL1 house;
    public CameraFollowL1 cameraFollow;
    public CameraZoomL1 cameraZoom;
    public float talkZoom = 3f;
    public float normalZoom = 5f;

    public bool isTalking = false;

    public bool loadSceneAtEnd = false;
    public int nextScene = 0;

    void Awake()
    {
        dialogueBox.SetActive(false);
        continueButton.SetActive(false);
    }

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
        dialogueBox.SetActive(true);
        isTalking = true;
        house.canMove = false;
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
