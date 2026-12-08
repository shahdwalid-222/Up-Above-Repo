using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Pause : MonoBehaviour
{
    public GameObject pausePanel;       
    public TMP_Text muteLabel;           
    public string quitSceneName = "";  
    private bool isPaused = false;
    private bool isMuted = false; 
    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
       if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Resume();
            else PauseGame();
        } 
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;                 // freezes the game
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;                 // game runs again
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    public void Quit()
    {
        Time.timeScale = 1f;                 // always reset before leaving

        if (!string.IsNullOrEmpty(quitSceneName))
        {
            SceneManager.LoadScene(quitSceneName);
        }
        else
        {
    #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
    #else
            Application.Quit();
   #endif
        }
    }

    // Mute button (click again to unmute)
    public void ToggleMute()
    {
        isMuted = !isMuted;
        AudioListener.volume = isMuted ? 0f : 1f;

        if (muteLabel != null)
            muteLabel.text = isMuted ? "Unmute" : "Mute";
    }

}
