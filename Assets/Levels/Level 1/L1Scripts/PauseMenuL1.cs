using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Pause menu for Level 1: the pause button (top right) opens a menu with Resume, Quit and Mute.
// Put this on the Canvas, like the NavigationController in Lab 8.
// Not in the labs:
//  - Time.timeScale: 0 freezes the game (physics, Time.deltaTime, WaitForSeconds), 1 is normal speed
//  - AudioListener.volume: the volume of ALL sounds in the game, 0 = silent, 1 = normal.
//    It stays the same when a new scene loads, so the game stays muted until you unmute it.
public class PauseMenuL1 : MonoBehaviour
{
    public GameObject pauseMenu;    // the dark panel with the three buttons
    public GameObject pauseButton;  // the round pause button in the top right corner
    public TextMeshProUGUI muteText; // the text on the Mute button ("Mute" or "Unmute")
    public int introScene = 0;      // scene number of the Intro screen in Build Settings

    void Start()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f; // make sure the game is not frozen when the level starts
        UpdateMuteText();
    }

    public void PauseGame()
    {
        pauseMenu.SetActive(true);
        pauseButton.SetActive(false);
        Time.timeScale = 0f; // freeze the game
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        pauseButton.SetActive(true);
        Time.timeScale = 1f; // back to normal speed
    }

    public void QuitToIntro()
    {
        Time.timeScale = 1f; // unfreeze first, or the next scene would start frozen
        SceneManager.LoadScene(introScene);
    }

    public void ToggleMute()
    {
        if (AudioListener.volume == 0f)
        {
            AudioListener.volume = 1f; // sound on
        }
        else
        {
            AudioListener.volume = 0f; // sound off
        }
        UpdateMuteText();
    }

    void UpdateMuteText()
    {
        if (AudioListener.volume == 0f)
        {
            muteText.text = "Unmute";
        }
        else
        {
            muteText.text = "Mute";
        }
    }
}
