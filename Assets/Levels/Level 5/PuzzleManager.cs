using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager instance;

    public int totalPieces = 5;
    public TMP_Text counterText;
    public TMP_Text messageText; 
    public GameObject messagePanel;  
    public GameObject puzzlePanel;      
    public GameObject[] panelPieces; 
    public AudioSource sfxSource;       
    public AudioClip collectClip;  
    private bool[] collected;
    private int count = 0;
    public float messageDuration = 5f; 

    void Awake()
    {
        instance = this;
        collected = new bool[totalPieces];
    }
    // Start is called before the first frame update
    void Start()
    {
        if (puzzlePanel != null) puzzlePanel.SetActive(false);
        if (messageText != null) messageText.text = "";
        if (messagePanel != null) messagePanel.SetActive(false);

        // hide all pieces in the panel until they are collected
        foreach (GameObject p in panelPieces)
        {
            if (p != null) p.SetActive(false);
        }
        UpdateCounter();
    }

    public void Collect(int index)
{
    count++;

    if (sfxSource != null && collectClip != null) sfxSource.PlayOneShot(collectClip);
    UpdateCounter();
}

    public bool AllCollected()
    {
        return count >= totalPieces;
    }

    public void TryOpenPuzzle()
{
    if (AllCollected())
    {
        if (messageText != null) messageText.text = "";
        if (messagePanel != null) messagePanel.SetActive(false);

        // show the 5 pieces inside the panel
        foreach (GameObject p in panelPieces)
        {
            if (p != null) p.SetActive(true);
        }

        if (puzzlePanel != null) puzzlePanel.SetActive(true);
    }
    else
    {
        ShowMessage("Collect all the puzzle pieces to solve the puzzle and cross the waterfall! (" + count + "/" + totalPieces + ")");
    }
}

    public void ShowMessage(string msg)
     {
    if (messagePanel != null) messagePanel.SetActive(true);
    if (messageText != null) messageText.text = msg;
     }
    

    void ClearMessage()
    {
        if (messageText != null) messageText.text = "";
        if (messagePanel != null) messagePanel.SetActive(false);
    }

   void UpdateCounter()
{
    if (counterText != null)
        counterText.text = count + "/" + totalPieces;
}

    // Update is called once per frame
    void Update()
    {
        
    }
}
